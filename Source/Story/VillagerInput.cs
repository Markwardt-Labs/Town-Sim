namespace Markwardt.TownSim;

/// <summary>The input naming a villager.</summary>
internal sealed record VillagerInput
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }
}
