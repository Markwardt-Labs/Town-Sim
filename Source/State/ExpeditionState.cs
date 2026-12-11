namespace Markwardt.TownSim;

/// <summary>The trade run that is away now.</summary>
internal sealed class ExpeditionState
{
    /// <summary>Gets or sets which route it took.</summary>
    public string Route { get; set; } = "";

    /// <summary>Gets or sets the day it comes home.</summary>
    public int Back { get; set; }
}
