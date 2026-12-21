namespace Markwardt.TownSim;

/// <summary>What a villager writes home from a day away on the ferry, and the small thing they bring back.</summary>
internal sealed record SouvenirInfo
{
    /// <summary>Gets the words of the letter.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the item enclosed.</summary>
    public required string Item { get; init; }
}
