namespace Markwardt.TownSim;

/// <summary>Tests that rock cliff is never thinner than two tiles, on hand drawn maps and on every map the generator makes.</summary>
internal sealed class RockCliffTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly MapGenerator generator = new(new Catalog(), new MapStitcher(new Catalog(), new MapGrower(new Catalog())));

    /// <summary>A single tile, a bar one tile thick and an arm one tile wide are given back to the ground, and a block of four or more is left whole.</summary>
    [Test]
    public void ThinRockIsGivenBack()
    {
        MapState map = Drawn(
            "..........",
            ".RRR..R...",
            ".RRR..R...",
            ".RRRRRR...",
            "..........",
            "....R.....",
            "..........");

        map.TrimThinRock().ShouldBe(6);

        Cells(map, Ground.Cliff).ShouldBe([.. Enumerable.Range(1, 3).SelectMany(y => Enumerable.Range(1, 3).Select(x => new Cell(x, y)))], true);
        map.TrimThinRock().ShouldBe(0);
    }

    /// <summary>A bar that is two tiles thick stays, and so does a bar one tile thick along the map's edge, which carries on past it.</summary>
    [Test]
    public void TwoTilesAndTheMapEdgeAreThickEnough()
    {
        MapState map = Drawn(
            "RRRRRR....",
            "..........",
            "...RRRR...",
            "...RRRR...");

        map.ThinRock().ShouldBeEmpty();
    }

    /// <summary>A thin tile becomes the commonest ground beside it that is neither water nor a path, so a road beside a cliff is not widened.</summary>
    [Test]
    public void ThinRockBecomesTheGroundRoundIt()
    {
        MapState map = Drawn(
            "ssspp",
            "ssRpp",
            "ssspp",
            "ggg~~");
        map.Tiles[map.Index(new Cell(0, 3))] = (byte)Ground.Grass;
        map.Tiles[map.Index(new Cell(1, 3))] = (byte)Ground.Grass;
        map.Tiles[map.Index(new Cell(2, 3))] = (byte)Ground.Grass;

        map.ThinRock()[map.Index(new Cell(2, 1))].ShouldBe(Ground.Sand);
    }

    /// <summary>The sea stacks off the headland are crosses a tile wide, which are left as drawn.</summary>
    [Test]
    public void SeaStacksAreLeftAlone()
    {
        MapState map = generator.Headland(3);

        map.ThinRock().ShouldBeEmpty();
        map.GroundAt(new Cell(41, 1)).ShouldBe(Ground.Cliff);
        map.GroundAt(new Cell(41, 0)).ShouldBe(Ground.Cliff);
        map.GroundAt(new Cell(40, 1)).ShouldBe(Ground.Cliff);
    }

    /// <summary>In every map the generator makes, on several seeds, each tile of cliff, crag and bluff out of doors is part of a block of four of them, so no strip, spur or speck is a tile wide.</summary>
    /// <returns>A task for the maps.</returns>
    [Test]
    [Timeout(100000)]
    public Task GeneratedRockIsNeverThin()
    {
        List<string> thin = [];

        foreach (int seed in (int[])[1, 7, 42])
        {
            List<MapState> maps = [generator.Overworld(seed), generator.Isles(seed), generator.Settlement(seed), generator.Highlands(seed), generator.Headland(seed), generator.Hollow(seed), generator.Volcano(seed), generator.Frostpeak(seed), generator.Skyholm(seed), generator.Isle(seed), generator.Sea(seed), generator.Reef(seed), .. catalog.Islands.Select(island => generator.Island(island, seed))];

            foreach (MapState map in maps)
            {
                if (Thin(map) is { Count: > 0 } found)
                {
                    thin.Add($"{map.Id} of seed {seed}: {string.Join(" ", found.Take(6))}");
                }
            }
        }

        thin.ShouldBeEmpty();

        return Task.CompletedTask;
    }

    /// <summary>The same seed always lays down the same rock.</summary>
    [Test]
    public void TheRockIsTheSameEveryTime()
    {
        generator.Overworld(5).Tiles.ShouldBe(generator.Overworld(5).Tiles);
    }

    // Tiles of rock cliff that are in no block of four, or that have rock on neither of two opposite sides; the map's edge counts as rock, and the crosses of the headland's sea stacks are let be.
    private List<Cell> Thin(MapState map)
    {
        bool Rock(int x, int y) => !map.Contains(new Cell(x, y)) || map.GroundAt(new Cell(x, y)).IsRockCliff;
        bool Real(int x, int y) => map.Contains(new Cell(x, y)) && map.GroundAt(new Cell(x, y)).IsRockCliff;
        bool Stack(int x, int y) => Real(x, y) && !Real(x - 1, y - 1) && !Real(x + 1, y - 1) && !Real(x - 1, y + 1) && !Real(x + 1, y + 1) && (Real(x, y - 1) || !map.Contains(new Cell(x, y - 1))) && (Real(x + 1, y) || !map.Contains(new Cell(x + 1, y))) && (Real(x, y + 1) || !map.Contains(new Cell(x, y + 1))) && (Real(x - 1, y) || !map.Contains(new Cell(x - 1, y)));
        List<Cell> found = [];

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                bool block = (Rock(x, y - 1) && Rock(x + 1, y) && Rock(x + 1, y - 1)) || (Rock(x, y - 1) && Rock(x - 1, y) && Rock(x - 1, y - 1)) || (Rock(x, y + 1) && Rock(x + 1, y) && Rock(x + 1, y + 1)) || (Rock(x, y + 1) && Rock(x - 1, y) && Rock(x - 1, y + 1));
                bool across = (!Rock(x - 1, y) && !Rock(x + 1, y)) || (!Rock(x, y - 1) && !Rock(x, y + 1));
                bool stacked = map.AreaAt(new Cell(x, y)) == "headland" && (Stack(x, y) || Stack(x - 1, y) || Stack(x + 1, y) || Stack(x, y - 1) || Stack(x, y + 1));

                if (Real(x, y) && (!block || across) && !stacked)
                {
                    found.Add(new Cell(x, y));
                }
            }
        }

        return found;
    }

    private List<Cell> Cells(MapState map, Ground ground)
        => [.. Enumerable.Range(0, map.Tiles.Length).Select(map.CellAt).Where(cell => map.GroundAt(cell) == ground)];

    private MapState Drawn(params string[] rows)
    {
        MapState map = new() { Id = "overworld", Width = rows[0].Length, Height = rows.Length, Tiles = new byte[rows[0].Length * rows.Length] };

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                map.Tiles[(y * map.Width) + x] = (byte)(rows[y][x] switch { 'R' => Ground.Cliff, '~' => Ground.Water, 'p' => Ground.Path, 's' => Ground.Sand, _ => Ground.Grass });
            }
        }

        return map;
    }
}
