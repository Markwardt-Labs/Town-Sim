namespace Markwardt.TownSim;

/// <summary>A ship out on a trade run to an island, under a villager's command.</summary>
internal sealed record ShipRun
{
    /// <summary>Gets the island's identifier.</summary>
    public required string Island { get; init; }

    /// <summary>Gets the villager in command.</summary>
    public required string Crew { get; init; }

    /// <summary>Gets the day the ship is home.</summary>
    public required int Back { get; init; }
}
