namespace Markwardt.TownSim;

/// <summary>Where the treasure a player is hunting lies buried.</summary>
internal sealed class TreasureState
{
    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the column of the tile.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the row of the tile.</summary>
    public int Y { get; set; }
}
