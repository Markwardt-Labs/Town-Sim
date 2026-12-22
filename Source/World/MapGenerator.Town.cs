namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    // The footpaths of the town, each a way through these points in the settlement's coordinates: a road winding north to south between the plots, and narrower tracks of uneven length wandering off it to where people will live.
    private readonly (int Width, (int X, int Y)[] Way)[] lanes =
    [
        (2, [(64, 23), (67, 24), (68, 28), (69, 31), (68, 35), (68, 39), (68, 43), (67, 47), (68, 50), (68, 53), (67, 57), (68, 60)]),
        (1, [(68, 40), (66, 39), (64, 40)]),
        (1, [(69, 49), (71, 50), (72, 49), (74, 49)]),
        (1, [(69, 28), (70, 30), (72, 29), (73, 29)]),
        (1, [(68, 58), (70, 60), (73, 60)]),
        (1, [(68, 59), (65, 60), (61, 61), (56, 60), (53, 61), (49, 59), (50, 56)]),
        (1, [(68, 60), (69, 64), (65, 66), (61, 67), (56, 66), (51, 67), (47, 66)]),
        (1, [(69, 64), (71, 66), (73, 66)]),
        (2, [(46, 11), (46, 9)]),
        (1, [(46, 9), (44, 7), (43, 6), (41, 5)]),
        (1, [(47, 8), (48, 5)]),
    ];

    // The wild country beside the farm is cleared where the town will grow, with footpaths through it, so that no seed leaves a building or a door in rock, water or wood.
    private MapState Raised(MapState map, int seed)
    {
        foreach ((int x, int y, int width, int height) in catalog.TownGrounds)
        {
            Lay(map, x, y, width, height, Ground.Grass);
        }

        Random random = new(seed + 15);

        foreach ((int width, (int X, int Y)[] way) in lanes)
        {
            Wander(map, width, way, random);
        }

        map.TrimSmallRock();
        map.Thin();
        return map;
    }

    // Treads a path through its points, bowing each long leg a tile to one side or the other so that no two seeds, and no two stretches, run alike.
    private void Wander(MapState map, int width, (int X, int Y)[] way, Random random)
    {
        List<(int X, int Y)> points = [way[0]];

        for (int leg = 1; leg < way.Length; leg++)
        {
            (int fromX, int fromY) = way[leg - 1];
            (int toX, int toY) = way[leg];

            if (Math.Max(Math.Abs(toX - fromX), Math.Abs(toY - fromY)) >= 3)
            {
                bool level = Math.Abs(toX - fromX) > Math.Abs(toY - fromY);
                int bow = random.Next(-1, 2);
                points.Add(((fromX + toX) / 2 + (level ? 0 : bow), (fromY + toY) / 2 + (level ? bow : 0)));
            }

            points.Add((toX, toY));
        }

        (int x, int y) = points[0];

        foreach ((int toX, int toY) in points)
        {
            while (true)
            {
                Lay(map, x, y, width, width, Ground.Path);

                if (x == toX && y == toY)
                {
                    break;
                }

                // One tile at a time along whichever way has farther to go, so that a slant is a flight of small steps.
                if (Math.Abs(toX - x) >= Math.Abs(toY - y))
                {
                    x += Math.Sign(toX - x);
                }
                else
                {
                    y += Math.Sign(toY - y);
                }
            }
        }
    }

    private void Lay(MapState map, int x, int y, int width, int height, Ground ground)
    {
        for (int row = y; row < y + height; row++)
        {
            for (int column = x; column < x + width; column++)
            {
                Cell cell = catalog.Spot("settlement", column, row);

                if (!map.Contains(cell) || map.BuildingAt(cell) is not null)
                {
                    continue;
                }

                map.SetGround(cell, ground);
                map.Remove(cell);
                map.Soil.Remove(map.Index(cell));
            }
        }
    }
}
