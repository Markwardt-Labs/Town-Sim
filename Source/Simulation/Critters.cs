namespace Markwardt.TownSim;

/// <summary>The insects that come and go about the valley, and the netting of them.</summary>
internal interface ICritters
{
    /// <summary>Brings insects out as a part of the day begins, moves them about and lets them stay until it ends.</summary>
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

    // What a bug hotel adds to a place: more abroad at once and more to net in a day, however many are built.
    private readonly int lodged = 2;
    private readonly int lodgedDaily = 5;
    private readonly int homely = 3;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        List<PlayerState> players = [.. context.Active];
        context.State.Critters.RemoveAll(critter => !players.Any(player => player.Map == critter.Map) || !Abroad(context, context.Catalog.Critters.First(known => known.Id == critter.Kind), critter.Map)
            || Spent(context, critter.Map));

        foreach (string map in players.Select(player => player.Map).Distinct())
        {
            Cell? hotel = Hotel(context, map);
            int share = hotel is null ? room : room + lodged;
            int left = (hotel is null ? daily : daily + lodgedDaily) - context.State.Netted.GetValueOrDefault(Place(map));

            // They turn up one a moment, until a map has its share.
            if (context.State.Critters.Count(critter => critter.Map == map) < Math.Min(share, left))
            {
                Release(context, map, hotel);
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
        if (Spent(context, player.Map))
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
            context.Toast(player.Id, $"You netted {info.Name.ToLowerInvariant().WithArticle}.");
        }
    }

    private bool Abroad(ISimContext context, CritterInfo info, string map)
    {
        bool dry = Place(map) is "mine" or "seacave" or "skyholm";

        // Rain sends everything under a leaf, though it is always dry underground and above the clouds.
        return info.Maps.Contains(Place(map)) && info.Seasons.Contains(context.State.World.Season)
            && info.Phases.Contains(context.State.Phase)
            && (dry || context.State.World.Weather is not (Weather.Rain or Weather.Storm));
    }

    private bool Spent(ISimContext context, string map)
    {
        int netted = context.State.Netted.GetValueOrDefault(Place(map));
        return netted >= daily && (netted >= daily + lodgedDaily || Hotel(context, map) is null);
    }

    private Cell? Hotel(ISimContext context, string map)
    {
        if (!context.State.Maps.TryGetValue(map, out MapState? area))
        {
            return null;
        }

        foreach ((int index, MapObject found) in area.Objects)
        {
            if (found is { Kind: ObjectKind.Placed, Item: "bug_hotel" })
            {
                return area.CellAt(index);
            }
        }

        return null;
    }

    // Half of those that come out where a hotel stands come out round it.
    private void Release(ISimContext context, string map, Cell? hotel)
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

        Cell? home = hotel is not null && context.Random.Next(2) == 0 ? hotel : null;

        for (int attempt = 0; attempt < 20; attempt++)
        {
            Cell cell = home is { } by
                ? new(Math.Clamp(by.X + context.Random.Next(-homely, homely + 1), 1, area.Width - 2), Math.Clamp(by.Y + context.Random.Next(-homely, homely + 1), 1, area.Height - 2))
                : new(context.Random.Next(1, area.Width - 1), context.Random.Next(1, area.Height - 1));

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
