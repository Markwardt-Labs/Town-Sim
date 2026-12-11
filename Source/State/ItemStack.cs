namespace Markwardt.TownSim;

/// <summary>Some number of one item in an inventory slot.</summary>
internal sealed class ItemStack
{
    /// <summary>Gets or sets the item.</summary>
    public string Item { get; set; } = "";

    /// <summary>Gets or sets how many.</summary>
    public int Count { get; set; }
}
