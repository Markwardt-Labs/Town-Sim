namespace Markwardt.TownSim;

/// <summary>A neighbor who fishes in the Anglers' Cup.</summary>
internal sealed record AnglerInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the points they finish a cup with, in each season from spring.</summary>
    public required IReadOnlyList<int> Points { get; init; }
}
