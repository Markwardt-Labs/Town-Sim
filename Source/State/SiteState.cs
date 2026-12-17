namespace Markwardt.TownSim;

/// <summary>What has been brought to a building plot so far, kept until the building stands.</summary>
internal sealed class SiteState
{
    /// <summary>Gets or sets the materials delivered, by item.</summary>
    public Dictionary<string, int> Delivered { get; set; } = [];

    /// <summary>Gets or sets the column of the construction area's left edge, in the overworld's tiles.</summary>
    public int X { get; set; }

    /// <summary>Gets or sets the row of the construction area's top edge, in the overworld's tiles.</summary>
    public int Y { get; set; }

    /// <summary>Gets or sets how many tiles wide the construction area is.</summary>
    public int Width { get; set; } = 1;

    /// <summary>Gets or sets how many tiles tall the construction area is.</summary>
    public int Height { get; set; } = 1;

    /// <summary>Gets or sets the money paid in.</summary>
    public int Gold { get; set; }
}
