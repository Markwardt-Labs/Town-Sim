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
}
