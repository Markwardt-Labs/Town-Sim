namespace Markwardt.TownSim;

/// <summary>What a kind of enemy takes badly or shrugs off, and what its blows leave on a farmer.</summary>
internal sealed record AffinityInfo
{
    /// <summary>Gets the kind of enemy.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the statuses it suffers from for half as long again and twice as hard.</summary>
    public IReadOnlyList<string> Weak { get; init; } = [];

    /// <summary>Gets the statuses that never take hold of it.</summary>
    public IReadOnlyList<string> Resists { get; init; } = [];

    /// <summary>Gets the status its blows may leave on a farmer, or null.</summary>
    public string? Inflicts { get; init; }

    /// <summary>Gets the chance in percent that a blow of it leaves that status.</summary>
    public int Chance { get; init; } = 20;
}
