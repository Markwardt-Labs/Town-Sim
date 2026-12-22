namespace Markwardt.TownSim;

/// <summary>Fruit trees: planted once, grown over days, bearing in their season.</summary>
internal interface IOrchard
{
    /// <summary>Plants the held sapling.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="sapling">The sapling item.</param>
    void Plant(ISimContext context, PlayerState player, MapState map, Cell target, string sapling);

    /// <summary>Sows the seed of a wild tree, which comes up where fiber and sap are close to hand.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The sower.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="seed">An acorn or a pinecone.</param>
    void Sow(ISimContext context, PlayerState player, MapState map, Cell target, string seed);

    /// <summary>Picks the fruit hanging on a tree.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="tree">The tree.</param>
    void Pick(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tree);

    /// <summary>Lets the trees grow and bear at the start of a day.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Orchard(ISkills skills) : IOrchard
{
    /// <inheritdoc />
    public void Plant(ISimContext context, PlayerState player, MapState map, Cell target, string sapling)
    {
        if (map.AreaAt(target) != "settlement" || map.GroundAt(target) is not (Ground.Grass or Ground.Dirt) || map.ObjectAt(target) is not null || map.SoilAt(target) is not null || map.BuildingAt(target) is not null || context.Occupied(map, target))
        {
            return;
        }

        if (context.State.IsDoorway(map, target))
        {
            context.Toast(player.Id, "That would block the way.");
            return;
        }

        MapObject planted = new() { Kind = ObjectKind.FruitTree, Item = sapling[..^"_sapling".Length], Health = 6 };
        Cell east = target with { X = target.X + 1 };

        if (!map.Fits(target, planted) || (planted.IsWide && (map.GroundAt(east) is not (Ground.Grass or Ground.Dirt) || context.Occupied(map, east) || context.State.IsDoorway(map, east))))
        {
            context.Toast(player.Id, planted.IsWide ? "A tea bush needs two open tiles." : "A fruit tree needs room around it.");
            return;
        }

        player.Inventory.Remove(sapling);
        map.Objects[map.Index(target)] = planted;
        context.Touch(map, target);
        context.Sound("dig", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Sow(ISimContext context, PlayerState player, MapState map, Cell target, string seed)
    {
        if (map.AreaAt(target) != "settlement" || map.GroundAt(target) is not (Ground.Grass or Ground.Dirt) || map.ObjectAt(target) is not null || map.SoilAt(target) is not null || map.BuildingAt(target) is not null || context.Occupied(map, target))
        {
            return;
        }

        if (context.State.IsDoorway(map, target))
        {
            context.Toast(player.Id, "That would block the way.");
            return;
        }

        // What it will grow into is kept on the sapling until it does.
        MapObject sown = new() { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = seed == "pinecone" ? 2 : 1 };

        if (!map.Fits(target, sown))
        {
            context.Toast(player.Id, "A tree needs room around it.");
            return;
        }

        if (!player.Inventory.Remove(seed))
        {
            return;
        }

        map.Objects[map.Index(target)] = sown;
        context.Touch(map, target);
        context.Sound("dig", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Pick(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tree)
    {
        target = map.Anchor(target);
        FruitInfo info = context.Catalog.Fruits[tree.Item];
        ItemInfo fruit = context.Catalog.Items[tree.Item];

        if (tree.Age < info.Days)
        {
            context.Toast(player.Id, $"The young {(tree.Item == "tea" ? "bush" : "tree")} needs {info.Days - tree.Age} more {(info.Days - tree.Age == 1 ? "day" : "days")}.");
        }
        else if (tree.Fruit == 0)
        {
            string seasons = info.Seasons.Count > 1 ? $"{string.Join(", ", info.Seasons.SkipLast(1))} and {info.Seasons[^1]}" : $"{info.Seasons[0]}";
            context.Toast(player.Id, $"Nothing to pick now. This one bears in {seasons.ToLowerInvariant()}.");
        }
        else if (!player.Inventory.HasRoom(fruit))
        {
            context.Toast(player.Id, "Your pack is full.");
        }
        else
        {
            int picked = tree.Fruit + (player.Perks.Contains("orchardist") && context.Random.Next(2) == 0 ? 1 : 0) + (context.Chance(player, GearEffect.OrchardLuck) ? 1 : 0);
            context.Give(player, tree.Item, picked);
            player.Do(PlayerAct.Gathering, 0.5f, tree.Item);
            context.State.World.Count("fruit", picked);
            skills.Practice(context, player, SkillKind.Foraging, 3 * tree.Fruit);
            tree.Fruit = 0;
            context.Touch(map, target);
            context.Sound("pick", map.Id, target.X, target.Y);
            context.Effect("leaf", map.Id, target.X + 0.5f, target.Y - 0.5f);
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        Season season = context.State.World.Season;

        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject tree) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.FruitTree))
            {
                tree.Age = Math.Min(tree.Age + 1, 100);
                FruitInfo info = context.Catalog.Fruits[tree.Item];

                if (tree.Age >= info.Days && info.Seasons.Contains(season))
                {
                    // Bees from a hive close by set a second fruit one night in three, outside winter.
                    int set = season != Season.Winter && tree.Item != "tea" && Hived(map, map.CellAt(index)) && context.Random.Next(3) == 0 ? 2 : 1;
                    tree.Fruit = Math.Min(3, tree.Fruit + set);
                }

                context.Touch(map, map.CellAt(index));
            }
        }
    }

    private bool Hived(MapState map, Cell at)
        => (from y in Enumerable.Range(at.Y - 2, 5) from x in Enumerable.Range(at.X - 2, 5) select map.ObjectAt(new Cell(x, y)))
            .Any(found => found?.Item is "bee_house" or "apiary");
}
