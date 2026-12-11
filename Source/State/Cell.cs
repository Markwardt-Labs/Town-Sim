namespace Markwardt.TownSim;

/// <summary>A tile position.</summary>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
internal readonly record struct Cell(int X, int Y);
