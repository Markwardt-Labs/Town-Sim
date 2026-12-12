namespace Markwardt.TownSim;

/// <summary>A patch of water where the fish are stirring.</summary>
internal sealed class ShoalState
{
    /// <summary>Gets or sets the column.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the row.</summary>
    public int Y { get; set; }

    /// <summary>Gets or sets how many fish can still be taken from it before the water settles.</summary>
    public int Left { get; set; }
}
