namespace Markwardt.TownSim;

/// <summary>The input of the bounty tool.</summary>
internal sealed record BountyInput
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the kind of monster.</summary>
    public required string Enemy { get; init; }

    /// <summary>Gets the count.</summary>
    public int Count { get; init; } = 4;

    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }
}
