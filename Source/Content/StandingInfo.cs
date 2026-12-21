namespace Markwardt.TownSim;

/// <summary>One side of the town's reputation, which grows with what the farmers do for the valley and is read off the running totals.</summary>
internal sealed record StandingInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the names of the levels from the first, which is reached at the first threshold; the standing before it has no name.</summary>
    public required IReadOnlyList<string> Levels { get; init; }

    /// <summary>Gets the points each level is reached at, in the same order as the names.</summary>
    public required IReadOnlyList<int> Thresholds { get; init; }

    /// <summary>Gets the running totals that count toward it, each with how many points that many deeds are worth: the weight, over how many it takes.</summary>
    public required IReadOnlyList<(string Total, int Weight, int Per)> Sources { get; init; }
}
