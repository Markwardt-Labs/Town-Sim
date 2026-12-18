namespace Markwardt.TownSim;

/// <summary>Where a tile written in an area's own coordinates lies on its map.</summary>
internal static class TestAt
{
    private static readonly Catalog catalog = new();

    /// <summary>Gets a tile in the coordinates an area was authored in.</summary>
    /// <param name="area">The area.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The tile on its map.</returns>
    public static Cell Of(string area, int x, int y)
        => catalog.Spot(area, x, y);

    /// <summary>Gets a tile in the coordinates an area was authored in, carried out with the edge of the place that it is nearest to, as a way out of the area and what stands in front of it were when the area was grown.</summary>
    /// <param name="area">The area.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The tile on its map.</returns>
    public static Cell Edge(string area, int x, int y)
    {
        RegionInfo region = catalog.Region(area)!;
        int[] reach = [x, region.Width - 1 - x, y, region.Height - 1 - y];
        return Array.IndexOf(reach, reach.Min()) switch
        {
            0 => new Cell(region.X + x - region.Left, region.Y + y),
            1 => new Cell(region.X + x + region.Right, region.Y + y),
            2 => new Cell(region.X + x, region.Y + y - region.Top),
            _ => new Cell(region.X + x, region.Y + y + region.Bottom),
        };
    }
}
