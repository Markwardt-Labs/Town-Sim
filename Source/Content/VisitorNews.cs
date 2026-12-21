namespace Markwardt.TownSim;

/// <summary>What a wanderer has heard of the settlement since the last call, told once when what it is about has happened.</summary>
internal sealed record VisitorNews
{
    /// <summary>Gets what has to hold for the news to be told.</summary>
    public required IReadOnlyList<string> Needs { get; init; }

    /// <summary>Gets the words.</summary>
    public required string Text { get; init; }
}
