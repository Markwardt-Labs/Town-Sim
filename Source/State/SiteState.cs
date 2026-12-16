namespace Markwardt.TownSim;

/// <summary>What has been brought to a building plot so far, kept until the building stands.</summary>
internal sealed class SiteState
{
    /// <summary>Gets or sets the materials delivered, by item.</summary>
    public Dictionary<string, int> Delivered { get; set; } = [];

    /// <summary>Gets or sets the money paid in.</summary>
    public int Gold { get; set; }
}
