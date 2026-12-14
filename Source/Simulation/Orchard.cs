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
        if (map.Id != "settlement" || map.GroundAt(target) is not (Ground.Grass or Ground.Dirt) || map.ObjectAt(target) is not null || map.SoilAt(target) is not null || map.BuildingAt(target) is not null
            || context.Active.Any(other => other.Map == map.Id && other.Stands(target))
            || context.State.Villagers.Values.Any(villager => villager.Arrived && villager.Following is null && villager.Map == map.Id && new Cell((int)villager.X, (int)villager.Y) == target)
            || context.State.HasBeastOn(map, target))
        {
            return;
        }

        if (context.State.IsDoorway(map, target))
        {
            context.Toast(player.Id, "That would block the way.");
            return;
        }

        for (int dy = -1; dy <= 1; dy++)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                if (map.ObjectAt(new Cell(target.X + dx, target.Y + dy)) is { Kind: ObjectKind.Tree or ObjectKind.FruitTree })
                {
                    context.Toast(player.Id, "A fruit tree needs room around it.");
                    return;
                }
            }
        }

        player.Inventory.Remove(sapling);
        map.Objects[map.Index(target)] = new MapObject { Kind = ObjectKind.FruitTree, Item = sapling[..^"_sapling".Length], Health = 6 };
        context.Touch(map, target);
        context.Sound("dig", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Sow(ISimContext context, PlayerState player, MapState map, Cell target, string seed)
    {
        if (map.Id != "settlement" || map.GroundAt(target) is not (Ground.Grass or Ground.Dirt) || map.ObjectAt(target) is not null || map.SoilAt(target) is not null || map.BuildingAt(target) is not null
            || context.Active.Any(other => other.Map == map.Id && other.Stands(target)))
        {
            return;
        }

        if (context.State.IsDoorway(map, target))
        {
            context.Toast(player.Id, "That would block the way.");
            return;
        }

        if (!player.Inventory.Remove(seed))
        {
            return;
        }

        // What it will grow into is kept on the sapling until it does.
        map.Objects[map.Index(target)] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Yield = seed == "pinecone" ? 2 : 1 };
        context.Touch(map, target);
        context.Sound("dig", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Pick(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tree)
    {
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
            int picked = tree.Fruit + (player.Perks.Contains("orchardist") && context.Random.Next(2) == 0 ? 1 : 0);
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
            .Any(found => found?.Item == "bee_house");
}
