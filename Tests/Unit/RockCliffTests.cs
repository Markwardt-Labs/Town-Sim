namespace Markwardt.TownSim;

/// <summary>Tests that rock cliff stands only as large mountains, on hand drawn maps and on the maps the generator makes.</summary>
internal sealed class RockCliffTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly MapGenerator generator = new(new Catalog(), new MapStitcher(new Catalog(), new MapGrower(new Catalog())));

    /// <summary>Specks, bars, knolls and the thin arms of a mountain are given back to the ground, and a large mass of rock is left whole.</summary>
    [Test]
    public void SmallRockIsGivenBack()
    {
        MapState map = Drawn([.. Enumerable.Range(0, 20).Select(y => new string([.. Enumerable.Range(0, 40).Select(x =>
            (x is >= 2 and < 14 && y is >= 2 and < 14) || (x is >= 14 and < 20 && y is >= 6 and < 8) || (x is >= 24 and < 30 && y is >= 2 and < 8) || (x is >= 33 and < 35 && y is >= 2 and < 16) ? 'R' : '.')]))]);

        map.TrimSmallRock().ShouldBe(12 + 36 + 28);

        Cells(map, Ground.Cliff).ShouldBe([.. Enumerable.Range(2, 12).SelectMany(y => Enumerable.Range(2, 12).Select(x => new Cell(x, y)))], true);
        map.TrimSmallRock().ShouldBe(0);
    }

    /// <summary>Rock given back becomes the commonest ground beside it that is neither water nor a path, so a road beside it is not widened.</summary>
    [Test]
    public void SmallRockBecomesTheGroundRoundIt()
    {
        MapState map = Drawn(
            "ssspp",
            "ssRpp",
            "ssspp",
            "...~~");

        map.TrimSmallRock().ShouldBe(1);
        map.GroundAt(new Cell(2, 1)).ShouldBe(Ground.Sand);
    }

    /// <summary>The sea stacks off the headland are crosses a tile wide, which are left as drawn.</summary>
    [Test]
    public void SeaStacksAreLeftAlone()
    {
        MapState map = generator.Headland(3);

        map.TrimSmallRock();

        map.GroundAt(new Cell(41, 1)).ShouldBe(Ground.Cliff);
        map.GroundAt(new Cell(41, 0)).ShouldBe(Ground.Cliff);
        map.GroundAt(new Cell(40, 1)).ShouldBe(Ground.Cliff);
    }

    /// <summary>On the big maps and the islands, on several seeds, all the cliff, crag and bluff there is belongs to a mountain: trimming them again finds nothing small to give back.</summary>
    /// <returns>A task for the maps.</returns>
    [Test]
    [Timeout(100000)]
    public Task GeneratedRockIsAllMountains()
    {
        List<string> small = [];

        foreach (int seed in (int[])[1, 7, 42])
        {
            List<MapState> maps = [generator.Overworld(seed), generator.Isles(seed), .. catalog.Islands.Select(island => generator.Island(island, seed))];

            foreach (MapState map in maps)
            {
                if (map.TrimSmallRock() is int found and > 0)
                {
                    small.Add($"{map.Id} of seed {seed}: {found}");
                }
            }
        }

        small.ShouldBeEmpty();

        return Task.CompletedTask;
    }

    /// <summary>The same seed always lays down the same rock.</summary>
    [Test]
    public void TheRockIsTheSameEveryTime()
    {
        generator.Overworld(5).Tiles.ShouldBe(generator.Overworld(5).Tiles);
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
