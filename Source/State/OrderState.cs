namespace Markwardt.TownSim;

/// <summary>The settlement order pinned up now, and how far along it is.</summary>
internal sealed class OrderState
{
    /// <summary>Gets or sets which order it is.</summary>
    public string Id { get; set; } = "";

    /// <summary>Gets or sets how many have been brought.</summary>
    public int Given { get; set; }

    /// <summary>Gets or sets the last day it can be filled.</summary>
    public int LastDay { get; set; }
}
