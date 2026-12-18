namespace Markwardt.TownSim;

/// <summary>Tests of the wild country grown round every area, which makes each a large, irregular stretch of land rather than a small box.</summary>
internal sealed class AreaGrowthTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private readonly MapGenerator generator = new(new Catalog(), new MapStitcher(new Catalog(), new MapGrower(new Catalog())));

    /// <summary>Every area is at least twice as wide and tall in tiles as the place that was authored, and the settlement is the biggest.</summary>
    [Test]
    public void EveryAreaIsMuchBiggerThanItWasAuthored()
    {
        foreach (RegionInfo region in catalog.Regions)
        {
            (region.AreaWidth * region.AreaHeight).ShouldBeGreaterThanOrEqualTo(region.Width * region.Height * 2, region.Area);
        }

        catalog.Regions.MaxBy(region => region.AreaWidth * region.AreaHeight)!.Area.ShouldBe("settlement");
        catalog.Region("settlement")!.AreaWidth.ShouldBeGreaterThanOrEqualTo(128);
    }

    /// <summary>Areas are laid out as stretches of country with ragged edges: little of the rim of each one's rectangle is land, and the land inside it is well short of filling it.</summary>
    [Test]
    public void AreasAreNotBoxes()
    {
        foreach ((MapState map, RegionInfo region) in catalog.Regions.Select(region => (region.Map == "overworld" ? Overworld(1) : Isles(1), region)))
        {
            List<Cell> rect = [.. Enumerable.Range(region.AreaY, region.AreaHeight).SelectMany(y => Enumerable.Range(region.AreaX, region.AreaWidth).Select(x => new Cell(x, y)))];
            double land = rect.Count(cell => !map.IsBlocked(cell));
            double rim = rect.Where(cell => cell.X == region.AreaX || cell.Y == region.AreaY || cell.X == region.AreaX + region.AreaWidth - 1 || cell.Y == region.AreaY + region.AreaHeight - 1).Count(cell => !map.IsBlocked(cell));
            (rim / ((region.AreaWidth + region.AreaHeight) * 2)).ShouldBeLessThan(0.2, region.Area);
            (land / rect.Count).ShouldBeLessThan(0.8, region.Area);
        }
    }

    /// <summary>The place as authored still lies where its region says, with the country round it.</summary>
    [Test]
    public void TheAuthoredPlaceStaysWhereItWas()
    {
        MapState settlement = generator.Settlement(7);
        MapState map = Overworld(7);
        Cell origin = map.Origin("settlement");
        origin.ShouldBe(new Cell(catalog.Region("settlement")!.X, catalog.Region("settlement")!.Y));

        for (int y = 0; y < settlement.Height; y += 5)
        {
            for (int x = 0; x < settlement.Width; x += 5)
            {
                map.AreaAt(new Cell(origin.X + x, origin.Y + y)).ShouldBe("settlement");
            }
        }

        map.PlaceOf("settlement", "home").ShouldBe(new Cell(origin.X + settlement.Places["home"].X, origin.Y + settlement.Places["home"].Y));
    }

    /// <summary>Every way out of an area that stood at the edge of the place as authored is carried to the edge of the whole area; the rest stay inside the place.</summary>
    [Test]
    public void WaysOutLieOnTheEdgeOfTheWholeArea()
    {
        foreach (MapState map in (MapState[])[Overworld(1), Isles(1)])
        {
            foreach (Warp warp in map.Warps)
            {
                RegionInfo region = catalog.Regions.First(found => found.Map == map.Id && map.AreaAt(warp.From) == found.Area);
                int edge = new[] { warp.From.X - region.AreaX, region.AreaX + region.AreaWidth - 1 - warp.From.X, warp.From.Y - region.AreaY, region.AreaY + region.AreaHeight - 1 - warp.From.Y }.Min();
                bool inside = warp.From.X >= region.X && warp.From.Y >= region.Y && warp.From.X < region.X + region.Width && warp.From.Y < region.Y + region.Height;
                (edge == 0 || inside).ShouldBeTrue($"{region.Area} {warp.From}");
            }
        }
    }

    /// <summary>The way in from another place is carried out to the area's edge only where it stood at the edge of the place as authored.</summary>
    [Test]
    public void ArrivalsAreCarriedOutWithTheirEdge()
    {
        RegionInfo settlement = catalog.Region("settlement")!;
        catalog.Entry("settlement", 31, 3).ShouldBe(new Cell(settlement.X + 31, settlement.Y + 3 - settlement.Top));
        catalog.Entry("settlement", 2, 23).ShouldBe(new Cell(settlement.X + 2 - settlement.Left, settlement.Y + 23));
        catalog.Entry("settlement", 31, 45).ShouldBe(new Cell(settlement.X + 31, settlement.Y + 45 + settlement.Bottom));
        catalog.Entry("settlement", 30, 20).ShouldBe(catalog.Spot("settlement", 30, 20));
        catalog.Entry("mine", 15, 20).ShouldBe(new Cell(15, 20));
    }

    /// <summary>On every seed, every area of the overworld and of the isles can be walked to from the settlement or the isle once the obstacles are cleared, and each has open ground to stand on.</summary>
    [Test]
    public void EveryAreaCanBeWalkedTo()
    {
        foreach (int seed in (int[])[1, 7, 42, 1234])
        {
            foreach ((MapState map, string start) in ((MapState, string)[])[(Overworld(seed), "settlement"), (Isles(seed), "isle")])
            {
                foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle).Select(pair => pair.Key).ToList())
                {
                    map.Objects.Remove(index);
                }

                Cell from = map.PlaceOf(start, start == "settlement" ? "home" : "spawn");
                map.IsBlocked(from).ShouldBeFalse();
                HashSet<Cell> seen = [from];
                Queue<Cell> open = new([from]);

                while (open.TryDequeue(out Cell at))
                {
                    foreach (Cell next in (Cell[])[new(at.X + 1, at.Y), new(at.X - 1, at.Y), new(at.X, at.Y + 1), new(at.X, at.Y - 1)])
                    {
                        if (map.Contains(next) && !map.IsBlocked(next) && seen.Add(next))
                        {
                            open.Enqueue(next);
                        }
                    }
                }

                foreach (string area in map.Areas.Select(found => found.Id))
                {
                    string place = area == "settlement" ? "home" : "spawn";
                    seen.ShouldContain(map.PlaceOf(area, place), $"{area} of seed {seed}");
                    seen.Count(cell => map.AreaAt(cell) == area).ShouldBeGreaterThan(catalog.Growths[area].Sea ? 200 : catalog.Region(area)!.Width * catalog.Region(area)!.Height, $"{area} of seed {seed}");
                }
            }
        }
    }

    /// <summary>Landmarks stand in the wild country of the areas that have them, within the area and where a walker can get to, kept as named places.</summary>
    [Test]
    public void LandmarksStandInTheWild()
    {
        foreach (MapState map in (MapState[])[Overworld(3), Isles(3)])
        {
            foreach ((string area, IReadOnlyList<LandmarkInfo> landmarks) in catalog.Landmarks.Where(pair => catalog.Region(pair.Key)!.Map == map.Id))
            {
                List<Cell> found = [.. landmarks.SelectMany(landmark => Enumerable.Range(0, landmark.Count).Where(number => map.TryPlace(area, $"{landmark.Name}_{number}", out Cell _)).Select(number => map.PlaceOf(area, $"{landmark.Name}_{number}")))];
                found.ShouldNotBeEmpty(area);
                found.ShouldAllBe(cell => map.AreaAt(cell) == area);

                if (map.Id == "overworld")
                {
                    landmarks.Count(landmark => !map.Places.ContainsKey($"{area}:{landmark.Name}_0")).ShouldBe(0, area);
                }
            }
        }
    }

    private MapState Overworld(int seed)
        => new MapGenerator(catalog, new MapStitcher(catalog, new MapGrower(catalog))).Overworld(seed);

    private MapState Isles(int seed)
        => new MapGenerator(catalog, new MapStitcher(catalog, new MapGrower(catalog))).Isles(seed);
}
