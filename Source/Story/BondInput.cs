namespace Markwardt.TownSim;

/// <summary>The input of the tools that change what two villagers are to one another.</summary>
internal sealed record BondInput
{
    /// <summary>Gets the first villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the second villager.</summary>
    public required string Other { get; init; }

    /// <summary>Gets how to change it: warm, cool, reconcile or spark. The quarrel tool ignores it.</summary>
    public string How { get; init; } = "";
}
