namespace Markwardt.TownSim;

/// <summary>A blow that has been begun and has yet to land.</summary>
internal sealed class PendingBlow
{
    /// <summary>Gets or sets the seconds until it lands.</summary>
    public float Seconds { get; set; }

    /// <summary>Gets or sets the weapon.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets how strongly it lands.</summary>
    public int Power { get; set; }

    /// <summary>Gets or sets the strikes still to come, this one included.</summary>
    public int Left { get; set; } = 1;

    /// <summary>Gets or sets the seconds between strikes.</summary>
    public float Gap { get; set; }

    /// <summary>Gets or sets the blow's special form, scaled by how long it was charged, or 0 for an ordinary one.</summary>
    public float Surge { get; set; }
}
