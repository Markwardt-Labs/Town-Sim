namespace Markwardt.TownSim;

/// <summary>A lit bomb lying on a tile.</summary>
internal sealed partial class BombState
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the column.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the row.</summary>
    public int Y { get; set; }

    /// <summary>Gets or sets the seconds until it goes off.</summary>
    public float Fuse { get; set; }

    /// <summary>Gets or sets the player who lit it.</summary>
    public string Owner { get; set; } = "";
}
