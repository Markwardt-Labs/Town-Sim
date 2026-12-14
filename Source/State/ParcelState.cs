namespace Markwardt.TownSim;

/// <summary>A present on its way by post, which arrives in the morning.</summary>
internal sealed record ParcelState
{
    /// <summary>Gets the player who sent it.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the neighbor it is addressed to.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what is inside.</summary>
    public required string Item { get; init; }
}
