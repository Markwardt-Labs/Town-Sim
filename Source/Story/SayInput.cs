namespace Markwardt.TownSim;

/// <summary>The input of the speech tool.</summary>
internal sealed record SayInput
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }
}
