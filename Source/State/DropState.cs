namespace Markwardt.TownSim;

/// <summary>An item lying on the ground.</summary>
internal sealed class DropState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets how many.</summary>
    public int Count { get; set; } = 1;

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles.</summary>
    public float Y { get; set; }
}
