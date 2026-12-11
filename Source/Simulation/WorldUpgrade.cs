namespace Markwardt.TownSim;

/// <summary>Adds to an older save what the game has gained since it was made.</summary>
internal interface IWorldUpgrade
{
    /// <summary>Brings a world up to date; one that already is stays as it was.</summary>
    /// <param name="state">The world.</param>
    void Apply(GameState state);
}

/// <inheritdoc />
internal sealed class WorldUpgrade(ICatalog catalog, IMapGenerator generator) : IWorldUpgrade
{
    /// <inheritdoc />
    public void Apply(GameState state)
    {
        if (!state.Maps.TryGetValue("settlement", out MapState? farm))
        {
            return;
        }

        foreach ((string name, Cell cell) in generator.Settlement(state.World.Seed).Places)
        {
            farm.Places.TryAdd(name, cell);
        }

        foreach (VillagerInfo info in catalog.Villagers.Where(info => !state.Villagers.ContainsKey(info.Id)))
        {
            state.Villagers[info.Id] = new VillagerState { Id = info.Id, Map = "settlement" };
            Tidy(farm, generator.DoorOf(info.Id));
        }

        if (!state.Maps.ContainsKey("coast"))
        {
            state.Maps["coast"] = generator.Coast(state.World.Seed);
            Open(state);
        }
    }

    // The way east from the river did not exist yet.
    private void Open(GameState state)
    {
        if (!state.Maps.TryGetValue("river", out MapState? river) || river.Warps.Any(warp => warp.Map == "coast"))
        {
            return;
        }

        MapState fresh = generator.River(state.World.Seed);
        river.Warps.AddRange(fresh.Warps.Where(warp => warp.Map == "coast"));

        foreach (Cell cell in from y in Enumerable.Range(8, 5) from x in Enumerable.Range(43, 5) select new Cell(x, y))
        {
            // The new corner of the river is laid out as in a new world, around anything the players put there.
            if (river.ObjectAt(cell) is { Kind: ObjectKind.Placed } placed)
            {
                if (fresh.ObjectAt(cell) is not { Kind: ObjectKind.Obstacle })
                {
                    continue;
                }

                // Nothing may stand in for the washed-out way, so it is set down nearby.
                MoveAside(river, placed);
            }

            river.Objects.Remove(river.Index(cell));

            if (fresh.ObjectAt(cell) is { } found)
            {
                river.Objects[river.Index(cell)] = found;
            }
        }
    }

    private void MoveAside(MapState river, MapObject placed)
    {
        Cell free = Enumerable.Range(0, river.Width * river.Height)
            .Select(river.CellAt)
            .Where(cell => !river.IsBlocked(cell) && river.ObjectAt(cell) is null && cell.X < 43)
            .MinBy(cell => ((cell.X - 42) * (cell.X - 42)) + ((cell.Y - 10) * (cell.Y - 10)));
        river.Objects[river.Index(free)] = placed;
    }

    // Wild growth is cleared where a newcomer will pitch camp.
    private void Tidy(MapState farm, Cell door)
    {
        foreach (Cell cell in from y in Enumerable.Range(door.Y - 4, 7) from x in Enumerable.Range(door.X - 4, 9) select new Cell(x, y))
        {
            if (farm.ObjectAt(cell) is { Kind: ObjectKind.Tree or ObjectKind.Stump or ObjectKind.Rock or ObjectKind.Weed or ObjectKind.Bush or ObjectKind.Sapling })
            {
                farm.Objects.Remove(farm.Index(cell));
            }
        }
    }
}
