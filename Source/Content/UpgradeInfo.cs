namespace Markwardt.TownSim;

/// <summary>What it takes to raise a villager's home to a level, which also raises what they expect to eat and widens what they offer.</summary>
internal sealed record UpgradeInfo
{
    /// <summary>Gets the level reached, from 1 to 3.</summary>
    public required int Level { get; init; }

    /// <summary>Gets what the better home is called.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the least a meal must be worth, in gold, for a villager at the level before it, once it is reached.</summary>
    public required int Meal { get; init; }
}
