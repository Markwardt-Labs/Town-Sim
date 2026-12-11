namespace Markwardt.TownSim;

/// <summary>A fruit tree.</summary>
internal sealed record FruitInfo
{
    /// <summary>Gets the identifier, which is the item the tree bears; its sapling item adds "_sapling".</summary>
    public required string Id { get; init; }

    /// <summary>Gets the season it bears in.</summary>
    public required Season Season { get; init; }

    /// <summary>Gets the days a sapling takes to grow up.</summary>
    public int Days { get; init; } = 6;
}
