namespace Markwardt.TownSim;

internal sealed partial class MapGenerator
{
    // The wild country beside the farm is cleared where the town will grow, with lanes laid to every plot, so that no seed leaves a building or a door in rock, water or wood.
    private MapState Raised(MapState map)
    {
        foreach ((int x, int y, int width, int height) in catalog.TownGrounds)
        {
            Lay(map, x, y, width, height, Ground.Grass);
        }

        Lay(map, 64, 23, 5, 2, Ground.Path);
        Lay(map, 68, 24, 2, 36, Ground.Path);
        Lay(map, 46, 60, 32, 1, Ground.Path);
        Lay(map, 61, 66, 17, 1, Ground.Path);
        Lay(map, 50, 56, 1, 4, Ground.Path);

        for (int row = 39; row <= 54; row += 5)
        {
            Lay(map, 61, row, 17, 1, Ground.Path);
        }

        Lay(map, 70, 29, 6, 1, Ground.Path);
        Lay(map, 41, 5, 8, 1, Ground.Path);
        Lay(map, 46, 5, 2, 7, Ground.Path);
        map.TrimSmallRock();
        map.Thin();
        return map;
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
