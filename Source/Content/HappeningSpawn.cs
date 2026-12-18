namespace Markwardt.TownSim;

/// <summary>Something a happening leaves lying about for the players to find.</summary>
internal sealed record HappeningSpawn
{
    /// <summary>Gets the kind of object.</summary>
    public required ObjectKind Kind { get; init; }

    /// <summary>Gets the items it may be, one drawn for each.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>Gets how many there are.</summary>
    public required int Count { get; init; }

    /// <summary>Gets how much it takes to clear.</summary>
    public int Health { get; init; } = 1;
}
