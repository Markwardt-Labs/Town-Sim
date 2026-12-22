namespace Markwardt.TownSim;

/// <summary>Tests that the ground cleared for the town's new buildings and homes is open on every seed and joined to the farm.</summary>
internal sealed class TownGroundsTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Every new building's footprint and every newcomer's door are on open ground that can be walked to from the plaza.</summary>
    [Test]
    public void EveryPlotIsOpenAndReachable()
    {
        Catalog catalog = new();
        MapGenerator generator = new(catalog, new MapStitcher(catalog, new MapGrower(catalog)));

        foreach (int seed in (int[])[1, 7, 42, 99])
        {
            MapState map = generator.Overworld(seed);
            HashSet<Cell> reached = Reach(map, catalog.Spot("settlement", 32, 25));

            foreach (ProjectInfo project in catalog.Projects.Where(known => catalog.CivicOf(known.Id) is not null))
            {
                (int x, int y, int width, int height) = project.Site!.Value;

                foreach (Cell cell in Enumerable.Range(0, width * height).Select(index => catalog.Spot("settlement", x + (index % width), y + (index / width))))
                {
                    (map.GroundAt(cell) is Ground.Grass or Ground.Path).ShouldBeTrue($"{project.Id} of seed {seed}");
                    map.ObjectAt(cell).ShouldBeNull($"{project.Id} of seed {seed}");
                }

                reached.ShouldContain(catalog.Spot("settlement", x + (width / 2), y + height + project.Yard), $"front of {project.Id} of seed {seed}");
            }

            foreach ((string owner, (int X, int Y) door) in catalog.TownDoors)
            {
                BuildingState house = generator.House("house_" + owner, "house_" + owner, 3, new Cell(door.X, door.Y));

                foreach (Cell cell in Enumerable.Range(0, house.Width * house.Height).Select(index => catalog.Spot("settlement", house.X + (index % house.Width), house.Y + (index / house.Width))))
                {
                    (map.GroundAt(cell) is Ground.Grass or Ground.Path).ShouldBeTrue($"house of {owner} of seed {seed}");
                    map.ObjectAt(cell).ShouldBeNull($"house of {owner} of seed {seed}");
                }

                reached.ShouldContain(catalog.Spot("settlement", door.X, door.Y + 1), $"door of {owner} of seed {seed}");
            }
        }
    }

    /// <summary>The town's footpaths wander: none keeps to the same columns or rows for long, and one passes close by every newcomer's door.</summary>
    [Test]
    public void FootpathsWanderPastEveryDoor()
    {
        Catalog catalog = new();
        MapGenerator generator = new(catalog, new MapStitcher(catalog, new MapGrower(catalog)));

        foreach (int seed in (int[])[1, 7, 42, 99])
        {
            MapState map = generator.Overworld(seed);

            foreach ((int x, int y, int width, int height) in catalog.TownGrounds)
            {
                Cell corner = catalog.Spot("settlement", x, y);
                LongestStraight(map, corner, width, height, true).ShouldBeLessThanOrEqualTo(12, $"down, seed {seed}");
                LongestStraight(map, corner, height, width, false).ShouldBeLessThanOrEqualTo(12, $"across, seed {seed}");
            }

            foreach ((string owner, (int X, int Y) door) in catalog.TownDoors)
            {
                Enumerable.Range(0, 9).Any(at => map.GroundAt(catalog.Spot("settlement", door.X - 1 + (at % 3), door.Y + (at / 3))) == Ground.Path).ShouldBeTrue($"door of {owner} of seed {seed}");
            }
        }
    }

    // The most lines in a row, down or across a stretch of ground, that carry a narrow path in exactly the same place.
    private int LongestStraight(MapState map, Cell corner, int span, int lines, bool down)
    {
        Dictionary<(int Across, int Width), int> open = [];
        int longest = 0;

        for (int along = 0; along < lines; along++)
        {
            Dictionary<(int Across, int Width), int> here = [];
            int width = 0;

            for (int across = 0; across <= span; across++)
            {
                if (across < span && map.GroundAt(down ? new Cell(corner.X + across, corner.Y + along) : new Cell(corner.X + along, corner.Y + across)) == Ground.Path)
                {
                    width++;
                    continue;
                }

                if (width is > 0 and <= 3)
                {
                    (int Across, int Width) key = (across - width, width);
                    here[key] = open.GetValueOrDefault(key) + 1;
                    longest = Math.Max(longest, here[key]);
                }

                width = 0;
            }

            open = here;
        }

        return longest;
    }

    private HashSet<Cell> Reach(MapState map, Cell start)
    {
        HashSet<Cell> reached = [start];
        Queue<Cell> queue = new([start]);
        Cell[] steps = [new(1, 0), new(-1, 0), new(0, 1), new(0, -1)];

        while (queue.Count > 0)
        {
            Cell current = queue.Dequeue();

            foreach (Cell step in steps)
            {
                Cell next = new(current.X + step.X, current.Y + step.Y);

                if (map.Contains(next) && !map.IsBlocked(next) && reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return reached;
    }
}
