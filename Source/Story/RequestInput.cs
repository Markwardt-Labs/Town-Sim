namespace Markwardt.TownSim;

/// <summary>The input of the request tool.</summary>
internal sealed record RequestInput
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the item.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the count.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }
}
