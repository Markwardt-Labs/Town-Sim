namespace Markwardt.TownSim;

/// <summary>What a villager says about a happening, once it has taken place.</summary>
internal sealed record HappeningVoice
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what they say, as a short line.</summary>
    public required string Text { get; init; }
}
