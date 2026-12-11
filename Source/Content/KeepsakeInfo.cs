namespace Markwardt.TownSim;

/// <summary>The one thing a villager would hate to lose, which now and then they do.</summary>
internal sealed record KeepsakeInfo
{
    /// <summary>Gets the villager it belongs to.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what it is, as it follows "my".</summary>
    public required string Name { get; init; }

    /// <summary>Gets what they say when it is brought back.</summary>
    public required string Thanks { get; init; }
}
