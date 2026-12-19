namespace Markwardt.TownSim;

/// <summary>Something met on the open sea: it is laid out each morning for the day.</summary>
internal sealed record SeaEventInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name, as the chart reports it.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how likely it is against the others.</summary>
    public required int Weight { get; init; }

    /// <summary>Gets the ship level before it comes.</summary>
    public int MinLevel { get; init; }

    /// <summary>Gets what it leaves afloat round the spot, for a meeting with no behavior of its own.</summary>
    public IReadOnlyList<HappeningSpawn> Spawns { get; init; } = [];

    /// <summary>Gets the enemies it brings round the spot, for a meeting with no behavior of its own.</summary>
    public IReadOnlyList<HappeningBeast> Beasts { get; init; } = [];
}
