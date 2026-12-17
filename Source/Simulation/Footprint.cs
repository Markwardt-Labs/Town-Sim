namespace Markwardt.TownSim;

/// <summary>A rectangle of tiles on a map, such as the ground a construction takes up.</summary>
/// <param name="X">The column of the left edge.</param>
/// <param name="Y">The row of the top edge.</param>
/// <param name="Width">How many tiles wide it is.</param>
/// <param name="Height">How many tiles tall it is.</param>
internal sealed record Footprint(int X, int Y, int Width, int Height)
{
    /// <summary>Gets the tile where a construction's sign stands: the middle of the bottom row.</summary>
    public Cell Sign => new(X + (Width / 2), Y + Height - 1);

    /// <summary>Gets every tile it takes up, row by row.</summary>
    public IEnumerable<Cell> Cells => from y in Enumerable.Range(Y, Height) from x in Enumerable.Range(X, Width) select new Cell(x, y);

    /// <summary>Tells whether a tile is inside it.</summary>
    /// <param name="cell">The tile.</param>
    /// <returns>True when it is.</returns>
    public bool Contains(Cell cell)
        => cell.X >= X && cell.X < X + Width && cell.Y >= Y && cell.Y < Y + Height;
}
