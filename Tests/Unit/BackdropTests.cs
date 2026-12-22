namespace Markwardt.TownSim;

/// <summary>Tests of the natural country drawn in place of the dark beyond the land of a map out of doors.</summary>
internal sealed class BackdropTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Past a wood the dark is grass with trees of the same kind among lower growth, and past the water, rock or a road it is the country round them.</summary>
    [Test]
    public void TheDarkTakesTheKindOfTheNearestLand()
    {
        string[] rows = [.. Enumerable.Repeat("TTTT      ", 8), .. Enumerable.Repeat("~~~~      ", 4), .. Enumerable.Repeat("RRRR      ", 4), "ppp.      ", "....      ", "....      ", "....      "];
        MapState map = Drawn("overworld", rows);
        IBackdrop backdrop = new Backdrop();
        backdrop.Show(map, 1);

        backdrop.Active.ShouldBeTrue();
        backdrop.GroundAt(new Cell(8, 2)).ShouldBe(Ground.Grass);
        backdrop.GroundAt(new Cell(4, 10)).ShouldBe(Ground.Water);
        backdrop.GroundAt(new Cell(4, 13)).ShouldBe(Ground.Cliff);
        backdrop.GroundAt(new Cell(4, 17)).ShouldBe(Ground.Grass);
        backdrop.GroundAt(new Cell(4, 18)).ShouldBe(Ground.Grass);

        List<MapObject?> wood = [.. Enumerable.Range(4, 6).SelectMany(x => Enumerable.Range(1, 5).Select(y => backdrop.ThingAt(new Cell(x, y))))];
        wood.Where(thing => thing is not null).ShouldAllBe(thing => thing!.Item == "tree_oak" || thing.Item == "bush" || thing.Item == "rock");
        wood.ShouldContain(thing => thing != null && thing.Item == "tree_oak");
        wood.Sum(thing => thing is null ? 0 : thing.Item == "bush" ? 2 : 1).ShouldBeGreaterThan(wood.Count / 2);
        Enumerable.Range(4, 2).SelectMany(x => Enumerable.Range(10, 10).Select(y => backdrop.ThingAt(new Cell(x, y)))).ShouldAllBe(thing => thing == null);
    }

    /// <summary>The trees past the edge of the land stand as far apart as real ones, and clear of those on it.</summary>
    [Test]
    public void TheDarkSpacesItsTrees()
    {
        MapState map = Drawn("overworld", [.. Enumerable.Repeat("TTTT" + new string(' ', 36), 24)]);
        IBackdrop backdrop = new Backdrop();
        backdrop.Show(map, 1);
        List<Cell> trees = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => backdrop.ThingAt(cell) is { Item: "tree_oak" })];

        trees.Count.ShouldBeGreaterThan(20);
        trees.ShouldAllBe(tree => tree.X > 5);
        trees.ShouldAllBe(tree => !trees.Any(other => other != tree && Math.Abs(other.X - tree.X) < 3 && Math.Abs(other.Y - tree.Y) < 3));
    }

    /// <summary>Land is drawn as it is, and the same map is covered the same way every time, by every machine.</summary>
    [Test]
    public void TheCoverIsTheSameEveryTime()
    {
        MapState map = Drawn("overworld", "TTTT      ", "TTTT      ", "TTTT      ", "TTTT      ");
        IBackdrop one = new Backdrop();
        IBackdrop other = new Backdrop();
        one.Show(map, 1);
        other.Show(map, 7);

        foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt))
        {
            other.GroundAt(cell).ShouldBe(one.GroundAt(cell));
            other.ThingAt(cell)?.Item.ShouldBe(one.ThingAt(cell)?.Item);
        }

        one.GroundAt(new Cell(1, 1)).ShouldBe(Ground.Grass);
        one.ThingAt(new Cell(1, 1)).ShouldBeNull();
    }

    /// <summary>The tiles stay dark on the map: nothing about what covers them changes where anyone can walk.</summary>
    [Test]
    public void TheMapItselfIsLeftAlone()
    {
        MapState map = Drawn("overworld", "TTTT      ", "TTTT      ");
        byte[] before = [.. map.Tiles];
        IBackdrop backdrop = new Backdrop();
        backdrop.Show(map, 1);
        backdrop.GroundAt(new Cell(8, 0)).ShouldBe(Ground.Grass);

        map.Tiles.ShouldBe(before);
        map.GroundAt(new Cell(8, 0)).ShouldBe(Ground.Void);
        map.IsBlocked(new Cell(8, 0)).ShouldBeTrue();
        map.Objects.Count.ShouldBe(8);
    }

    /// <summary>A room keeps its dark and its frame.</summary>
    [Test]
    public void RoomsAreNotCovered()
    {
        MapState room = Drawn("tavern_room", "....      ", "....      ");
        IBackdrop backdrop = new Backdrop();
        backdrop.Show(room, 1);

        backdrop.Active.ShouldBeFalse();
        backdrop.GroundAt(new Cell(8, 0)).ShouldBe(Ground.Void);
        backdrop.ThingAt(new Cell(8, 0)).ShouldBeNull();
    }

    /// <summary>On every family of outdoor map the dark beyond the land is covered by country that belongs to the place: sea past water, sky past a chasm, lava rock, snow, sand and rim cliffs, and never by the dark, a wall or a floor.</summary>
    [Test]
    public void EveryFamilyOfOutdoorMapIsCoveredWithCountry()
    {
        TestServices services = new();
        IMapGenerator generator = services.Generator;
        List<MapState> maps = [generator.Overworld(1), generator.Sea(1), generator.Skyholm(1), generator.Coast(1), generator.Marsh(1), generator.Dunes(1), generator.Frostpeak(1), generator.Volcano(1), generator.Headland(1), generator.Isle(1), generator.Highlands(1), generator.Forest(1), .. services.Catalog.Islands.Select(island => generator.Island(island, 1))];
        HashSet<Ground> allowed = [Ground.Grass, Ground.Sand, Ground.Dune, Ground.Alpine, Ground.Scree, Ground.Mud, Ground.Snow, Ground.Ash, Ground.Basalt, Ground.Heath, Ground.Shingle, Ground.Seabed, Ground.Tuff, Ground.Water, Ground.Cliff, Ground.Crag, Ground.Bluff, Ground.Chasm];
        int covered = 0;

        foreach (MapState map in maps.Where(map => !map.IsIndoors))
        {
            IBackdrop backdrop = new Backdrop();
            backdrop.Show(map, 1);

            if (!map.Tiles.AsSpan().Contains((byte)Ground.Void))
            {
                continue;
            }

            backdrop.Active.ShouldBeTrue(map.Id);
            covered++;

            foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Void))
            {
                allowed.ShouldContain(backdrop.GroundAt(cell), $"{map.Id} {cell.X},{cell.Y}");
            }
        }

        covered.ShouldBeGreaterThan(0);
    }

    /// <summary>The areas a joined player does not hold are covered by the country of the areas that they do.</summary>
    [Test]
    public void AreasNotHeldAreCoveredToo()
    {
        TestGame game = new();
        MapState slice = game.Farm.Slice(["settlement"]);
        IBackdrop backdrop = new Backdrop();
        backdrop.Show(slice, 1);
        int dark = 0;

        foreach (Cell cell in Enumerable.Range(0, slice.Width * slice.Height).Select(slice.CellAt).Where(cell => slice.GroundAt(cell) == Ground.Void))
        {
            dark++;
            backdrop.GroundAt(cell).ShouldNotBe(Ground.Void);
            slice.IsBlocked(cell).ShouldBeTrue();
        }

        dark.ShouldBeGreaterThan(1000);
    }

    private MapState Drawn(string id, params string[] rows)
    {
        MapState map = new() { Id = id, Width = rows[0].Length, Height = rows.Length, Tiles = new byte[rows[0].Length * rows.Length] };

        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                map.Tiles[(y * map.Width) + x] = (byte)(rows[y][x] switch { ' ' => Ground.Void, '~' => Ground.Water, 'R' => Ground.Cliff, 'p' => Ground.Path, _ => Ground.Grass });

                if (rows[y][x] == 'T')
                {
                    map.Objects[(y * map.Width) + x] = new MapObject { Kind = ObjectKind.Scenery, Item = "tree_oak", Health = 1 };
                }
            }
        }

        return map;
    }
}
