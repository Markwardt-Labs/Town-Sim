namespace Markwardt.TownSim;

/// <summary>Tests that scenery that never goes walls nothing in.</summary>
internal sealed class WalledGroundTests(Node testScene) : TestClass(testScene)
{
    /// <summary>On every seed, all that is open on Gull Isle, in the Dunes and on the reef can be walked to.</summary>
    [Test]
    public void NothingIsWalledIn()
    {
        TestServices services = new();
        MapGenerator generator = new(new Catalog());

        for (int seed = 1; seed <= 300; seed++)
        {
            foreach (MapState map in (MapState[])[generator.Isle(seed), generator.Dunes(seed), generator.Reef(seed), generator.Volcano(seed)])
            {
                Walled(map).ShouldBeEmpty($"{map.Id} of seed {seed}");
            }
        }
    }

    /// <summary>No brook or treeline leaves a scrap of the settlement that only a boat comes near, where forage would come up.</summary>
    [Test]
    public void TheSettlementHasNoStrandedScraps()
    {
        MapGenerator generator = new(new Catalog());

        for (int seed = 1; seed <= 200; seed++)
        {
            MapState map = generator.Settlement(seed);

            Walled(map).Where(cell => map.GroundAt(cell) != Ground.Cliff).ShouldBeEmpty($"seed {seed}");
        }
    }

    /// <summary>A save with a find walled in by plants has the way to it cleared when it is continued.</summary>
    [Test]
    public void OlderSavesAreOpened()
    {
        TestGame game = new();
        MapState isle = game.State.Maps["isle"];
        Cell find = new(14, 22);
        game.Clear(isle, find, 2);
        isle.Objects[isle.Index(find)] = new MapObject { Kind = ObjectKind.Forage, Item = "banana", Health = 1 };

        foreach (Cell beside in (Cell[])[new(13, 22), new(15, 22), new(14, 21), new(14, 23)])
        {
            isle.Objects[isle.Index(beside)] = new MapObject { Kind = ObjectKind.Scenery, Item = "banana_plant", Health = 1 };
        }

        Walled(isle).ShouldContain(find);
        game.Services.Upgrade.Apply(game.State);

        Walled(isle).ShouldBeEmpty();
        isle.ObjectAt(find)!.Item.ShouldBe("banana");
    }

    // Open tiles that cannot be walked to from any way in, with all that a tool or a hand takes away gone.
    private List<Cell> Walled(MapState map)
    {
        bool Open(Cell cell)
            => cell.X >= 0 && cell.Y >= 0 && cell.X < map.Width && cell.Y < map.Height && map.BuildingAt(cell) is null
                && map.GroundAt(cell) is not (Ground.Water or Ground.Chasm or Ground.Crag)
                && map.ObjectAt(cell) is not { Kind: ObjectKind.Scenery, Item: not "desert_bones" };

        HashSet<Cell> reached = [.. map.Warps.Select(warp => warp.From)];
        Queue<Cell> queue = new(reached);

        while (queue.TryDequeue(out Cell at))
        {
            foreach (Cell next in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (Open(next) && reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => Open(cell) && !reached.Contains(cell))];
    }
}
