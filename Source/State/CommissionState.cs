namespace Markwardt.TownSim;

/// <summary>The commission the tailor has pinned up for the settlement's sewing circle, and how far along it is.</summary>
internal sealed class CommissionState
{
    /// <summary>Gets or sets the colour asked for, by the dye's identifier.</summary>
    public string Dye { get; set; } = "";

    /// <summary>Gets or sets how many dyes are wanted in all.</summary>
    public int Count { get; set; }

    /// <summary>Gets or sets how many have been brought.</summary>
    public int Given { get; set; }

    /// <summary>Gets or sets the last day it can be filled.</summary>
    public int LastDay { get; set; }
}
