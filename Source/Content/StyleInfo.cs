namespace Markwardt.TownSim;

/// <summary>One floor or wall the players' home can be given.</summary>
internal sealed record StyleInfo
{
    /// <summary>Gets the identifier, which also names the tile.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }
}
