namespace Markwardt.TownSim;

/// <summary>One step of how well a villager knows a player, which a personal task raises to the next.</summary>
internal sealed record BondInfo
{
    /// <summary>Gets the name shown for it.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the color it is shown in, as hex.</summary>
    public required string Color { get; init; }

    /// <summary>Gets how much regard, which everything done with the villager builds, they need for before they ask for the personal task that raises a player to this level.</summary>
    public required int Regard { get; init; }
}
