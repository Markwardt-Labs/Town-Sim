namespace Markwardt.TownSim;

/// <summary>An insect abroad on a map.</summary>
internal sealed class CritterState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets the map it is on.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets its way across, in tiles a second.</summary>
    public float DriftX { get; set; }

    /// <summary>Gets or sets its way down, in tiles a second.</summary>
    public float DriftY { get; set; }

    /// <summary>Gets or sets the seconds before it changes course.</summary>
    public float DriftSeconds { get; set; }
}
