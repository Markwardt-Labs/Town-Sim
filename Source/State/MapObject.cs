namespace Markwardt.TownSim;

/// <summary>The thing occupying one tile.</summary>
internal sealed class MapObject
{
    /// <summary>Gets or sets the kind.</summary>
    public ObjectKind Kind { get; set; }

    /// <summary>Gets or sets the item, sprite or obstacle it stands for.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets the hits left before it breaks.</summary>
    public int Health { get; set; }

    /// <summary>Gets or sets the days it has grown.</summary>
    public int Age { get; set; }

    /// <summary>Gets or sets the items stored in a chest.</summary>
    public List<ItemStack?>? Contents { get; set; }
}
