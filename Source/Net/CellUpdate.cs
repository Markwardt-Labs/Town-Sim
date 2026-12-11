namespace Markwardt.TownSim;

/// <summary>The new contents of one tile.</summary>
internal sealed record CellUpdate
{
    /// <summary>Gets the map.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the tile index.</summary>
    public required int Index { get; init; }

    /// <summary>Gets what the tile is now made of.</summary>
    public required Ground Ground { get; init; }

    /// <summary>Gets the object now there, or null.</summary>
    public MapObject? Object { get; init; }

    /// <summary>Gets the soil now there, or null.</summary>
    public SoilState? Soil { get; init; }
}
