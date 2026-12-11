namespace Markwardt.TownSim;

/// <summary>The input of the encounter tool.</summary>
internal sealed record EncounterInput
{
    /// <summary>Gets the kind.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the map.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the count.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the text.</summary>
    public required string Text { get; init; }
}
