namespace Markwardt.TownSim;

/// <summary>One tile of the space a thing fills, counted from the tile it is kept at.</summary>
/// <param name="X">Columns to the east.</param>
/// <param name="Y">Rows to the south.</param>
/// <param name="Z">Storeys above the ground, which is zero.</param>
internal readonly record struct Voxel(int X, int Y, int Z);
