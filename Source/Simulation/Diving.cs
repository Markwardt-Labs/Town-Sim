namespace Markwardt.TownSim;

/// <summary>Life under the sea: each diver's air, and what a night brings to the reef.</summary>
internal interface IDiving
{
    /// <summary>Spends the air of everyone below, tops it up at the vents and hauls up whoever runs out.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Brings the reef's creatures back, with what washes in overnight.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Puts the reef's creatures about.</summary>
    /// <param name="context">The game.</param>
    void Populate(ISimContext context);
}

/// <inheritdoc />
internal sealed class Diving(IActions actions, ICombat combat) : IDiving
{
    private readonly float refill = 15;
    private readonly float low = 15;
    private readonly float desperate = 5;
    private readonly int toll = 25;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (PlayerState player in context.Active.ToList())
        {
            // Someone knocked down holds their breath until helped up or carried home.
            if (player.Map != "reef" || player.Activity == PlayerActivity.Downed || !context.State.Maps.TryGetValue(player.Map, out MapState? map))
            {
                continue;
            }

            if (map.Breathes(new Cell((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y - 0.1f))))
            {
                player.AirUsed = MathF.Max(0, player.AirUsed - (refill * seconds));
                continue;
            }

            float before = player.Air;
            player.AirUsed += player.ActiveBrew(context.State.Minutes) == BrewKind.Gills ? seconds / 2 : seconds;

            if (player.Air <= 0)
            {
                HaulUp(context, player);
            }
            else if (before > low && player.Air <= low)
            {
                Warn(context, player, "Your air is running low. Find the bubbles or head for the anchor line.");
            }
            else if (before > desperate && player.Air <= desperate)
            {
                Warn(context, player, "You are nearly out of air!");
            }
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        if (!context.State.Maps.TryGetValue("reef", out MapState? reef))
        {
            return;
        }

        string[] finds = ["sea_urchin", "starfish"];
        Sprout(context, reef, 5, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[context.Random.Next(finds.Length)], Health = 1 }, 14);
        Sprout(context, reef, 8, () => new MapObject { Kind = ObjectKind.Weed, Item = "kelp", Health = 1 }, 110);
        Sprout(context, reef, 2, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, 30);
        Sprout(context, reef, 1, () => new MapObject { Kind = ObjectKind.Ore, Item = context.Random.Next(3) == 0 ? "ore_gold" : "ore_iron", Health = 4 }, 8);
        Sprout(context, reef, 1, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 }, 3);

        // An oyster gives up a pearl now and then, and only one lies waiting at a time.
        if (context.Random.Next(3) == 0 && !reef.Objects.Values.Any(found => found.Item == "pearl"))
        {
            Sprout(context, reef, 1, () => new MapObject { Kind = ObjectKind.Forage, Item = "pearl", Health = 1 }, 40);
        }

        // The currents fill the chest by the wreck again once a week.
        Cell chest = reef.Places["wreck"];

        if (context.State.World.Day % 7 == 1 && reef.ObjectAt(chest) is null)
        {
            reef.Objects[reef.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1 };
            context.Touch(reef, chest);
        }

        Populate(context);
    }

    /// <inheritdoc />
    public void Populate(ISimContext context)
    {
        if (context.State.Maps.TryGetValue("reef", out MapState? reef))
        {
            combat.Scatter(context, "jellyfish", reef, 6);
            combat.Scatter(context, "moray", reef, 3);
            combat.Scatter(context, "shark", reef, 2);
        }
    }

    private void Warn(ISimContext context, PlayerState player, string words)
    {
        context.Toast(player.Id, words);
        context.Sound("hurt", player.Map, player.X, player.Y);
    }

    // Nothing is lost but a little health, and never so much as to knock anyone down.
    private void HaulUp(ISimContext context, PlayerState player)
    {
        actions.Travel(context, player, "isle", context.State.Maps["isle"].Places["surface"]);
        player.Health = Math.Max(1, player.Health - toll);
        player.Facing = Direction.Right;
        context.Toast(player.Id, "Your air ran out! You kicked for the surface and came up gasping.");
        context.Sound("splash", player.Map, player.X, player.Y);
    }

    private void Sprout(ISimContext context, MapState map, int count, Func<MapObject> make, int limit)
    {
        MapObject sample = make();

        if (map.Objects.Values.Count(found => found.Kind == sample.Kind) >= limit)
        {
            return;
        }

        for (int attempt = 0; attempt < count * 30 && count > 0; attempt++)
        {
            Cell cell = new(context.Random.Next(2, map.Width - 2), context.Random.Next(2, map.Height - 2));

            if (map.GroundAt(cell) == Ground.Seabed && !map.Breathes(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null
                // The currents' chest comes back to its own spot, which nothing else may take.
                && cell != map.Places["wreck"] && !context.State.IsWayThrough(map, cell))
            {
                map.Objects[map.Index(cell)] = make();
                context.Touch(map, cell);
                count--;
            }
        }
    }
}
