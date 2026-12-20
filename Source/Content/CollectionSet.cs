namespace Markwardt.TownSim;

/// <summary>A group of finds that pay a reward once every one of them has been given to the collection.</summary>
internal sealed record CollectionSet
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the finds it asks for.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>Gets what it pays into the shared money.</summary>
    public required int Money { get; init; }

    /// <summary>Gets the item it gives each player who donated to it, or null for none.</summary>
    public string? Reward { get; init; }

    /// <summary>Gets how many of the reward item.</summary>
    public int RewardCount { get; init; } = 1;

    /// <summary>Gets what the scholar says of it as it is completed.</summary>
    public required string Line { get; init; }
}
