namespace Markwardt.TownSim;

/// <summary>What a villager is like to have along for a day.</summary>
internal sealed record CompanionInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the way they help.</summary>
    public required CompanionKnack Knack { get; init; }

    /// <summary>Gets what they offer to do, as the farmer is told it.</summary>
    public required string Help { get; init; }

    /// <summary>Gets what they say on setting out.</summary>
    public required string Joins { get; init; }

    /// <summary>Gets what they say on heading home.</summary>
    public required string Leaves { get; init; }
}
