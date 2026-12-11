namespace Markwardt.TownSim;

/// <summary>The insects that come and go about the valley, and the netting of them.</summary>
internal interface ICritters
{
    /// <summary>Brings insects out, moves them about and lets them go.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Sweeps a net over a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who swings.</param>
    /// <param name="target">The tile.</param>
    void Net(ISimContext context, PlayerState player, Cell target);
}

/// <inheritdoc />
internal sealed class Critters(ISkills skills) : ICritters
{
    private readonly int room = 4;

    // Each place only has so many to give in a day, or netting would be money for nothing; a dear insect uses up more of it.
    private readonly int daily = 10;

    private readonly int shareWorth = 50;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        List<PlayerState> players = [.. context.Active];
        context.State.Critters.RemoveAll(critter => !players.Any(player => player.Map == critter.Map) || !Abroad(context, context.Catalog.Critters.First(known => known.Id == critter.Kind), critter.Map)
            || context.State.Netted.GetValueOrDefault(Place(critter.Map)) >= daily);

        foreach (string map in players.Select(player => player.Map).Distinct())
        {
            // On average one more turns up every few seconds, until a map has its share.
            if (context.State.Critters.Count(critter => critter.Map == map) < Math.Min(room, daily - context.State.Netted.GetValueOrDefault(Place(map))) && context.Random.NextSingle() < seconds * 0.4f)
            {
                Release(context, map);
            }
        }

        foreach (CritterState critter in context.State.Critters)
        {
            Drift(context, critter, players, seconds);
        }
    }

    /// <inheritdoc />
    public void Net(ISimContext context, PlayerState player, Cell target)
    {
        float x = target.X + 0.5f;
        float y = target.Y + 0.5f;
        CritterState? caught = context.State.Critters
            .Where(critter => critter.Map == player.Map && Distance(critter.X, critter.Y, x, y) < 1.3f)
            .MinBy(critter => Distance(critter.X, critter.Y, x, y));

        if (caught is null)
        {
            return;
        }

        ItemInfo info = context.Catalog.Items[caught.Kind];

        // Several dear insects can be out at once, so what is left of the day is checked at the net as well as when they come.
        if (context.State.Netted.GetValueOrDefault(Place(player.Map)) >= daily)
        {
            return;
        }

        if (!player.Inventory.HasRoom(info))
        {
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        context.State.Critters.Remove(caught);
        context.State.Netted[Place(player.Map)] = context.State.Netted.GetValueOrDefault(Place(player.Map)) + Math.Max(1, (info.Price + shareWorth - 1) / shareWorth);
        context.Give(player, caught.Kind);
        context.State.World.Count("bugs");
        skills.Practice(context, player, SkillKind.Foraging, 5);
        context.Sound("catch", player.Map, caught.X, caught.Y);

        if (context.State.World.Insects.Add(caught.Kind))
        {
            context.State.World.Count("insect_kinds");
            context.Announce($"{player.Name} netted the valley's first {info.Name.ToLowerInvariant()}! ({context.State.World.Insects.Count}/{context.Catalog.Critters.Count})");
        }
        else
        {
            context.Toast(player.Id, $"You netted a {info.Name.ToLowerInvariant()}.");
        }
    }

    private bool Abroad(ISimContext context, CritterInfo info, string map)
    {
        bool mine = Place(map) == "mine";

        // Rain sends everything under a leaf, though it is always dry down the mine.
        return info.Maps.Contains(Place(map)) && info.Seasons.Contains(context.State.World.Season)
            && context.State.Minutes >= info.From && context.State.Minutes < info.Until
            && (mine || context.State.World.Weather is not (Weather.Rain or Weather.Storm));
    }

    private void Release(ISimContext context, string map)
    {
        List<CritterInfo> abroad = [.. context.Catalog.Critters.Where(info => Abroad(context, info, map))];

        if (abroad.Count == 0 || !context.State.Maps.TryGetValue(map, out MapState? area))
        {
            return;
        }

        int roll = context.Random.Next(abroad.Sum(info => info.Weight));
        CritterInfo kind = abroad[0];

        foreach (CritterInfo info in abroad)
        {
            if (roll < info.Weight)
            {
                kind = info;
                break;
            }

            roll -= info.Weight;
        }

        for (int attempt = 0; attempt < 20; attempt++)
        {
            Cell cell = new(context.Random.Next(1, area.Width - 1), context.Random.Next(1, area.Height - 1));

            if (!area.IsBlocked(cell))
            {
                context.State.Critters.Add(new CritterState { Id = context.State.World.NextId++, Kind = kind.Id, Map = map, X = cell.X + 0.5f, Y = cell.Y + 0.5f });
                return;
            }
        }
    }

    private void Drift(ISimContext context, CritterState critter, List<PlayerState> players, float seconds)
    {
        if (!context.State.Maps.TryGetValue(critter.Map, out MapState? map))
        {
            return;
        }

        critter.DriftSeconds -= seconds;

        // Someone walking up sends it off; someone standing still does not trouble it.
        PlayerState? near = players.FirstOrDefault(player => player.Map == critter.Map && player.Moving && Distance(player.X, player.Y, critter.X, critter.Y) < 1.5f);

        if (near is not null)
        {
            float away = MathF.Max(0.01f, Distance(near.X, near.Y, critter.X, critter.Y));
            critter.DriftX = (critter.X - near.X) / away * 2.5f;
            critter.DriftY = (critter.Y - near.Y) / away * 2.5f;
            critter.DriftSeconds = 0.5f;
        }
        else if (critter.DriftSeconds <= 0)
        {
            critter.DriftSeconds = 0.6f + (context.Random.NextSingle() * 1.5f);
            critter.DriftX = context.Random.Next(-1, 2) * 0.8f;
            critter.DriftY = context.Random.Next(-1, 2) * 0.8f;
        }

        critter.X = Math.Clamp(critter.X + (critter.DriftX * seconds), 1, map.Width - 1);
        critter.Y = Math.Clamp(critter.Y + (critter.DriftY * seconds), 1, map.Height - 1);
    }

    private string Place(string map)
        => map.StartsWith("mine", StringComparison.Ordinal) ? "mine" : map;

    private float Distance(float x, float y, float otherX, float otherY)
        => MathF.Sqrt(((x - otherX) * (x - otherX)) + ((y - otherY) * (y - otherY)));
}
