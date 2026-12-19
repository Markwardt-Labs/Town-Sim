namespace Markwardt.TownSim;

/// <summary>Life under the sea: what a new day brings to the reef, which can be explored at leisure.</summary>
internal interface IDiving
{
    /// <summary>Brings the reef's creatures back, with what washes in overnight.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Puts the reef's creatures about.</summary>
    /// <param name="context">The game.</param>
    void Populate(ISimContext context);
}

/// <inheritdoc />
internal sealed class Diving(ICombat combat) : IDiving
{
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
            combat.Scatter(context, "lantern_eel", reef, 2);
            combat.Scatter(context, "spine_urchin", reef, 4);
        }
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

            if (map.GroundAt(cell) == Ground.Seabed && !map.BesideVent(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null
                // The currents' chest comes back to its own spot, which nothing else may take.
                && cell != map.Places["wreck"] && !context.State.IsWayThrough(map, cell) && !context.Occupied(map, cell))
            {
                map.Objects[map.Index(cell)] = make();
                context.Touch(map, cell);
                count--;
            }
        }
    }
}
