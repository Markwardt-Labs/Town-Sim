namespace Markwardt.TownSim;

/// <summary>Something an enemy has spat, in flight.</summary>
internal sealed class ShotState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the map it flies over.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets what it is, which names its picture.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets the position in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets its flight across, in tiles a second.</summary>
    public float DriftX { get; set; }

    /// <summary>Gets or sets its flight down, in tiles a second.</summary>
    public float DriftY { get; set; }

    /// <summary>Gets or sets the seconds of flight left.</summary>
    public float Life { get; set; }

    /// <summary>Gets or sets the damage it does, before armor.</summary>
    public int Power { get; set; }
}
