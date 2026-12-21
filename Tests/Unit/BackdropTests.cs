namespace Markwardt.TownSim;

/// <summary>Tests of the natural country drawn in place of the dark beyond the land of a map out of doors.</summary>
internal sealed class BackdropTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Past a wood the dark is grass with trees of the same kind, and past the water, rock or a road it is the country round them.</summary>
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
        wood.Count(thing => thing is { Item: "tree_oak" }).ShouldBeGreaterThan(wood.Count / 2);
        Enumerable.Range(4, 2).SelectMany(x => Enumerable.Range(10, 10).Select(y => backdrop.ThingAt(new Cell(x, y)))).ShouldAllBe(thing => thing == null);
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
