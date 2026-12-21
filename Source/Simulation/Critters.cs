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
    private readonly Dictionary<string, (MapState Map, int Count, Cell? Hotel, int Age)> hotels = [];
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
        context.State.Critters.RemoveAll(critter => !context.IsLive(critter) || !Abroad(context, context.Catalog.Critters.First(known => known.Id == critter.Kind), context.State.AreaOf(critter))
            || Spent(context, context.State.AreaOf(critter)));

        foreach (string area in players.Select(context.State.AreaOf).Distinct())
        {
            Cell? hotel = Hotel(context, area);
            int share = hotel is null ? room : room + lodged;
            int left = (hotel is null ? daily : daily + lodgedDaily) - context.State.Netted.GetValueOrDefault(Place(area));

            // They turn up one a moment, until an area has its share.
            if (context.State.Critters.Count(critter => context.State.AreaOf(critter) == area) < Math.Min(share, left))
            {
                Release(context, area, hotel);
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
        string area = context.State.AreaOf(player);

        if (Spent(context, area))
        {
            return;
        }

        if (!player.Inventory.HasRoom(info))
        {
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        context.State.Critters.Remove(caught);
        context.State.Netted[Place(area)] = context.State.Netted.GetValueOrDefault(Place(area)) + Math.Max(1, (info.Price + shareWorth - 1) / shareWorth);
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

    private bool Abroad(ISimContext context, CritterInfo info, string area)
    {
        bool dry = Place(area) is "mine" or "seacave" or "skyholm";

        // Rain sends everything under a leaf, though it is always dry underground and above the clouds.
        return info.Maps.Contains(Place(area)) && info.Seasons.Contains(context.State.World.Season)
            && info.Phases.Contains(context.State.Phase)
            && (info.From == 0 || (context.State.Minutes >= info.From && context.State.Minutes < info.To))
            && (dry || context.State.World.Weather is not (Weather.Rain or Weather.Storm));
    }

    private bool Spent(ISimContext context, string area)
    {
        int netted = context.State.Netted.GetValueOrDefault(Place(area));
        return netted >= daily && (netted >= daily + lodgedDaily || Hotel(context, area) is null);
    }

    private Cell? Hotel(ISimContext context, string area)
    {
        if (context.State.ZoneOf(area) is not { } zone)
        {
            return null;
        }

        int count = zone.Map.Objects.Count;

        // The count alone misses one thing swapped for another within a step, so the scan is made again now and then.
        if (hotels.TryGetValue(area, out (MapState Map, int Count, Cell? Hotel, int Age) known) && ReferenceEquals(known.Map, zone.Map) && known.Count == count && known.Age < 600
            && (known.Hotel is not { } stands || zone.Map.ObjectAt(stands) is { Kind: ObjectKind.Placed, Item: "bug_hotel" }))
        {
            hotels[area] = known with { Age = known.Age + 1 };
            return known.Hotel;
        }

        Cell? found = null;

        foreach ((int index, MapObject thing) in zone.Objects)
        {
            if (thing is { Kind: ObjectKind.Placed, Item: "bug_hotel" })
            {
                found = zone.Map.CellAt(index);
                break;
            }
        }

        hotels[area] = (zone.Map, count, found, 0);
        return found;
    }

    // Half of those that come out where a hotel stands come out round it.
    private void Release(ISimContext context, string area, Cell? hotel)
    {
        List<CritterInfo> abroad = [.. context.Catalog.Critters.Where(info => Abroad(context, info, area))];

        if (abroad.Count == 0 || context.State.ZoneOf(area) is not { } zone)
        {
            return;
        }

        MapState map = zone.Map;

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
            Cell? picked = home is { } by
                ? new Cell(Math.Clamp(by.X + context.Random.Next(-homely, homely + 1), 1, map.Width - 2), Math.Clamp(by.Y + context.Random.Next(-homely, homely + 1), 1, map.Height - 2))
                : zone.Pick(context.Random, 1);

            if (picked is { } cell && !map.IsBlocked(cell))
            {
                context.State.Critters.Add(new CritterState { Id = context.State.World.NextId++, Kind = kind.Id, Map = map.Id, X = cell.X + 0.5f, Y = cell.Y + 0.5f });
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

        float x = Math.Clamp(critter.X + (critter.DriftX * seconds), 1, map.Width - 1);
        float y = Math.Clamp(critter.Y + (critter.DriftY * seconds), 1, map.Height - 1);

        // An insect belongs to the area it came out in, so it turns back at the border rather than being counted out of its season there.
        if (map.AreaAt(x, y) != map.AreaAt(critter.X, critter.Y))
        {
            critter.DriftSeconds = 0;
            return;
        }

        critter.X = x;
        critter.Y = y;
    }

    private string Place(string map)
        => map.StartsWith("mine", StringComparison.Ordinal) ? "mine" : map;

    private float Distance(float x, float y, float otherX, float otherY)
        => MathF.Sqrt(((x - otherX) * (x - otherX)) + ((y - otherY) * (y - otherY)));
}
