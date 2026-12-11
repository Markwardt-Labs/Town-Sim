namespace Markwardt.TownSim;

/// <summary>One thing a villager sells.</summary>
internal sealed record ShopItem
{
    /// <summary>Gets the item sold.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Price { get; init; }

    /// <summary>Gets the settlement tier from which it is on sale.</summary>
    public int Tier { get; init; }

    /// <summary>Gets how many are handed over at once.</summary>
    public int Count { get; init; } = 1;
}
