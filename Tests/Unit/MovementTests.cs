namespace Markwardt.TownSim;

/// <summary>Tests of walking and way finding.</summary>
internal sealed class MovementTests(Node testScene) : TestClass(testScene)
{
    private readonly Movement movement = new();
    private readonly Pathfinder pathfinder = new();
    private MapState map = null!;

    /// <summary>Makes an open field.</summary>
    [Setup]
    public void Setup()
        => map = new MapState { Id = "test", Width = 10, Height = 10, Tiles = new byte[100] };

    /// <summary>Open ground is walked freely, water and walls are not.</summary>
    [Test]
    public void BlockedTilesStopMovement()
    {
        movement.Move(map, 4.5f, 4.5f, 0.5f, 0).ShouldBe((5f, 4.5f));

        foreach (Ground ground in (Ground[])[Ground.Water, Ground.Wall, Ground.Void, Ground.CaveWall])
        {
            map.SetGround(new Cell(6, 4), ground);
            movement.Move(map, 5.5f, 4.5f, 0.5f, 0).ShouldBe((5.5f, 4.5f), ground.ToString());
        }
    }

    /// <summary>Walking diagonally into a wall slides along it.</summary>
    [Test]
    public void MovementSlidesAlongWhatBlocksOneAxis()
    {
        for (int y = 0; y < 10; y++)
        {
            map.SetGround(new Cell(6, y), Ground.Water);
        }

        (float x, float y2) = movement.Move(map, 5.6f, 4.5f, 0.3f, 0.3f);

        x.ShouldBe(5.6f);
        y2.ShouldBe(4.8f, 0.001f);
    }

    /// <summary>A character something grew on top of is set down on the nearest open tile.</summary>
    [Test]
    public void TheStuckAreSetDownNearby()
    {
        map.Objects[map.Index(new Cell(4, 4))] = new MapObject { Kind = ObjectKind.Rock };

        movement.Fits(map, 4.5f, 4.6f).ShouldBeFalse();
        movement.Move(map, 4.5f, 4.6f, 0.4f, 0.4f).ShouldBe((4.5f, 3 + 0.6f));

        map.Objects[map.Index(new Cell(0, 0))] = new MapObject { Kind = ObjectKind.Rock };
        movement.Move(map, 0.5f, 0.6f, -1, -1).ShouldBe((1.5f, 0.6f));
    }

    /// <summary>The nearest open spot found by rings is the one weighing every tile of the map would pick, ties and all.</summary>
    [Test]
    public void TheNearestSpotIsTheOneAFullScanWouldPick()
    {
        Random random = new(11);

        for (int round = 0; round < 40; round++)
        {
            MapState field = new() { Id = "test", Width = 12, Height = 9, Tiles = new byte[108] };
            double crowd = round % 4 == 0 ? 0.97 : round % 4 == 1 ? 0.7 : 0.3;

            for (int index = 0; index < 108; index++)
            {
                if (random.NextDouble() < crowd)
                {
                    field.Objects[index] = new MapObject { Kind = ObjectKind.Rock };
                }
            }

            for (int probe = 0; probe < 25; probe++)
            {
                float x = (random.NextSingle() * 16) - 2;
                float y = (random.NextSingle() * 13) - 2;

                if (movement.Fits(field, x, y))
                {
                    continue;
                }

                (float X, float Y) wanted = Enumerable.Range(0, field.Width * field.Height)
                    .Select(field.CellAt)
                    .Select(cell => (X: cell.X + 0.5f, Y: cell.Y + 0.6f))
                    .Where(spot => movement.Fits(field, spot.X, spot.Y))
                    .OrderBy(spot => ((spot.X - x) * (spot.X - x)) + ((spot.Y - y) * (spot.Y - y)))
                    .DefaultIfEmpty((X: x, Y: y))
                    .First();

                movement.Move(field, x, y, 0.3f, 0.3f).ShouldBe(wanted, $"round {round} at {x}, {y}");
            }
        }
    }

    /// <summary>Small things on the ground do not block, others do.</summary>
    [Test]
    public void OnlyBulkyObjectsBlock()
    {
        Cell cell = new(2, 2);

        foreach (ObjectKind kind in Enum.GetValues<ObjectKind>())
        {
            map.Objects[map.Index(cell)] = new MapObject { Kind = kind, Item = "x" };
            map.IsBlocked(cell).ShouldBe(kind is not (ObjectKind.Weed or ObjectKind.Forage or ObjectKind.Sapling or ObjectKind.LadderDown or ObjectKind.DigSpot or ObjectKind.Trap or ObjectKind.Keepsake or ObjectKind.Figure or ObjectKind.RainbowEnd or ObjectKind.FairyRing or ObjectKind.TidePool), kind.ToString());
        }

        map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        map.IsBlocked(cell).ShouldBeFalse();
        map.Buildings.Add(new BuildingState { X = 2, Y = 2, Width = 1, Height = 1 });
        map.IsBlocked(cell).ShouldBeTrue();
        map.BuildingAt(cell).ShouldNotBeNull();
        map.ObjectAt(new Cell(-1, 0)).ShouldBeNull();
        map.GroundAt(new Cell(50, 0)).ShouldBe(Ground.Void);
        map.CellAt(map.Index(new Cell(3, 7))).ShouldBe(new Cell(3, 7));
    }

    /// <summary>The way found is the shortest one around a wall.</summary>
    [Test]
    public void PathsGoAroundWalls()
    {
        for (int y = 0; y < 9; y++)
        {
            map.SetGround(new Cell(5, y), Ground.Wall);
        }

        List<Cell> path = pathfinder.Find(map, new Cell(3, 0), new Cell(7, 0));

        path.Count.ShouldBe(22);
        path[^1].ShouldBe(new Cell(7, 0));
        path.ShouldNotContain(cell => map.IsBlocked(cell));
        Cell previous = new(3, 0);

        foreach (Cell step in path)
        {
            (Math.Abs(step.X - previous.X) + Math.Abs(step.Y - previous.Y)).ShouldBe(1);
            previous = step;
        }
    }

    /// <summary>With no way there is no path, and a blocked goal itself can still be walked to.</summary>
    [Test]
    public void PathsEndWhereTheyCan()
    {
        map.Objects[map.Index(new Cell(7, 0))] = new MapObject { Kind = ObjectKind.Rock };
        pathfinder.Find(map, new Cell(0, 0), new Cell(7, 0)).Count.ShouldBe(7);
        pathfinder.Find(map, new Cell(0, 0), new Cell(0, 0)).ShouldBeEmpty();

        for (int y = 0; y < 10; y++)
        {
            map.SetGround(new Cell(5, y), Ground.Wall);
        }

        pathfinder.Find(map, new Cell(0, 0), new Cell(9, 9)).ShouldBeEmpty();
    }
}
