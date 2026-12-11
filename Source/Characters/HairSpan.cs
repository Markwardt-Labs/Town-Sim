namespace Markwardt.TownSim;

/// <summary>A vertical run of hair in one column of the head, in rows counted from the top of the head.</summary>
/// <param name="Column">The column, 0 at the head's left edge.</param>
/// <param name="Top">The first row.</param>
/// <param name="Bottom">The last row.</param>
internal readonly record struct HairSpan(int Column, int Top, int Bottom);
