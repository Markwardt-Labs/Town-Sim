namespace Markwardt.TownSim;

/// <summary>A tile that moves whoever steps on it to another place.</summary>
internal sealed class Warp
{
    /// <summary>Gets or sets the tile.</summary>
    public Cell From { get; set; }

    /// <summary>Gets or sets the map arrived in.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the tile arrived on.</summary>
    public Cell To { get; set; }
}
