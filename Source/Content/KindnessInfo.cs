namespace Markwardt.TownSim;

/// <summary>One of the favors a villager does for a close friend, once a week, each in turn.</summary>
internal sealed record KindnessInfo
{
    /// <summary>Gets who does it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what it is asked for as.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what they say in doing it.</summary>
    public required string Words { get; init; }

    /// <summary>Gets what it does.</summary>
    public required KindnessKind Kind { get; init; }

    /// <summary>Gets the item handed over, or null.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how much is handed over or added.</summary>
    public int Count { get; init; }
}
