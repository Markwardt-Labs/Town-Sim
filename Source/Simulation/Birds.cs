namespace Markwardt.TownSim;

/// <summary>The birds that come to feeders, to be watched.</summary>
internal interface IBirds
{
    /// <summary>Lets birds come to the feeders where farmers are; they stay until the day moves on.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">How long has passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Does what interacting with a feeder does: fills it, or watches the bird on it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The feeder's tile.</param>
    /// <param name="feeder">The feeder.</param>
    void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject feeder);

    /// <summary>Tells whether something is food for some bird, and so can go in a feeder.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <returns>Whether any bird eats it.</returns>
    bool IsFood(ISimContext context, string item);
}

/// <inheritdoc />
internal sealed class Birds(ISkills skills) : IBirds
{
    private readonly int capacity = 10;

    // Each part of the day only brings so many, so that a row of feeders is no business, and the morning cannot use up what the evening's owl comes on.
    private readonly int visits = 4;

    private readonly int bathReach = 5;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        GameState state = context.State;
        state.Birds.RemoveAll(bird => bird.Phase != state.Phase
            || state.Maps[bird.Map].ObjectAt(new Cell(bird.X, bird.Y)) is not { Item: "bird_feeder" });

        if (state.World.BirdDay != state.World.Day || state.World.BirdPhase != state.Phase)
        {
            state.World.BirdDay = state.World.Day;
            state.World.BirdPhase = state.Phase;
            state.World.BirdVisits = 0;
        }

        foreach (string area in context.Active.Select(state.AreaOf).Distinct())
        {
            if (state.World.BirdVisits >= visits || context.Random.NextSingle() >= seconds * 0.5f || state.ZoneOf(area) is not { } zone)
            {
                continue;
            }

            Visit(context, zone);
        }
    }

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject feeder)
    {
        BirdState? bird = context.State.Birds.FirstOrDefault(perched => perched.Map == map.Id && perched.X == target.X && perched.Y == target.Y);
        string? held = player.Held;

        // A bird that has not been watched comes first, and food in hand is no reason to miss it.
        if (bird is { Watched: false })
        {
            Watch(context, player, bird);
            return;
        }

        if (held is not null && IsFood(context, held))
        {
            Fill(context, player, map, target, feeder, held);
            return;
        }

        if (bird is not null)
        {
            Watch(context, player, bird);
            return;
        }

        if (feeder.Yield > 0 && feeder.Text is { } food)
        {
            context.Read(player, context.Catalog.Items[feeder.Item].Name, $"It holds {feeder.Yield} of {context.Catalog.Items[food].Name.InSentence}.");
        }
        else
        {
            context.Read(player, context.Catalog.Items[feeder.Item].Name, "It is empty.", "Birdseed, grain, berries and nuts all draw birds.");
        }
    }

    /// <inheritdoc />
    public bool IsFood(ISimContext context, string item)
        => context.Catalog.Birds.Any(bird => bird.Diet.Contains(item));

    private void Fill(ISimContext context, PlayerState player, MapState map, Cell target, MapObject feeder, string item)
    {
        if (!context.Catalog.Birds.Any(bird => bird.Maps.Contains(map.AreaAt(target))))
        {
            context.Refuse(player, "No birds come here.");
            return;
        }

        if (feeder.Yield > 0 && feeder.Text != item)
        {
            context.Refuse(player, $"It still holds {context.Catalog.Items[feeder.Text ?? item].Name.InSentence}.");
            return;
        }

        int room = capacity - feeder.Yield;
        int put = Math.Min(room, player.Inventory.CountOf(item));

        if (put <= 0)
        {
            context.Refuse(player, "The feeder is full.");
            return;
        }

        player.Inventory.Remove(item, put);
        feeder.Text = item;
        feeder.Yield += put;
        context.Touch(map, target);
        context.Sound("pick", map.Id, target.X, target.Y);
    }

    private void Visit(ISimContext context, Zone zone)
    {
        GameState state = context.State;
        MapState map = zone.Map;
        List<(Cell Cell, MapObject Feeder)> free = [.. zone.Objects
            .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "bird_feeder", Yield: > 0 } && !state.Birds.Any(bird => bird.Map == map.Id && bird.X == map.CellAt(pair.Key).X && bird.Y == map.CellAt(pair.Key).Y))
            .Select(pair => (map.CellAt(pair.Key), pair.Value))];

        if (free.Count == 0)
        {
            return;
        }

        (Cell cell, MapObject feeder) = free[context.Random.Next(free.Count)];
        bool bath = zone.Objects.Any(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "bird_bath" }
            && Math.Abs(map.CellAt(pair.Key).X - cell.X) <= bathReach && Math.Abs(map.CellAt(pair.Key).Y - cell.Y) <= bathReach);
        List<BirdInfo> coming = [.. context.Catalog.Birds.Where(bird => bird.Seasons.Contains(state.World.Season) && bird.Maps.Contains(zone.Id)
            && bird.Phases.Contains(state.Phase) && (bird.From == 0 || (state.Minutes >= bird.From && state.Minutes < bird.To)) && bird.Diet.Contains(feeder.Text ?? "") && (!bird.Bath || bath))];

        if (coming.Count == 0)
        {
            return;
        }

        int roll = context.Random.Next(coming.Sum(bird => bird.Weight));
        BirdInfo chosen = coming.First(bird => (roll -= bird.Weight) < 0);
        feeder.Yield--;
        state.World.BirdVisits++;
        state.World.Count("bird_visits");
        state.Birds.Add(new BirdState { Id = state.World.Total("bird_visits"), Kind = chosen.Id, Map = map.Id, X = cell.X, Y = cell.Y, Phase = state.Phase });
        context.Touch(map, cell);
        context.Sound("chirp", map.Id, cell.X, cell.Y);
    }

    private void Watch(ISimContext context, PlayerState player, BirdState bird)
    {
        BirdInfo info = context.Catalog.Birds.First(known => known.Id == bird.Kind);

        if (bird.Watched)
        {
            context.Refuse(player, $"The {info.Name.ToLowerInvariant()} has been watched already.");
            return;
        }

        bird.Watched = true;
        context.State.World.Count("birds_watched");
        skills.Practice(context, player, SkillKind.Foraging, 6);
        context.Give(player, "feather", info.Weight <= 6 ? 3 : 1);
        context.Toast(player.Id, $"You watch the {info.Name.ToLowerInvariant()} for a while.");
        context.Sound("pickup", bird.Map, bird.X, bird.Y);

        if (info.Trinkets.Count > 0 && context.Random.Next(3) == 0)
        {
            string trinket = info.Trinkets[context.Random.Next(info.Trinkets.Count)];
            context.Give(player, trinket);
            context.Toast(player.Id, $"The {info.Name.ToLowerInvariant()} leaves something shiny behind: {context.Catalog.Items[trinket].Name.InSentence}.");
        }

        if (context.State.World.Birds.Add(info.Id))
        {
            context.State.World.Count("bird_kinds");
            context.Announce($"{player.Name} has seen the valley's first {info.Name.ToLowerInvariant()}! ({context.State.World.Birds.Count}/{context.Catalog.Birds.Count})");
            context.Effect("heart", bird.Map, bird.X + 0.5f, bird.Y - 0.5f);
        }
    }
}
