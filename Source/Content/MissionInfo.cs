namespace Markwardt.TownSim;

/// <summary>One step of the guide that leads a new player through the first days.</summary>
internal sealed record MissionInfo
{
    /// <summary>Gets the short name.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what to do, in a sentence.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the running total, or one of the derived counts, that measures it.</summary>
    public required string Counter { get; init; }

    /// <summary>Gets the amount of the counter that completes it.</summary>
    public required int Target { get; init; }
}
