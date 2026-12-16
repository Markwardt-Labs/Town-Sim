namespace Markwardt.TownSim;

/// <summary>Where an area was laid out: the rectangle of its map that the place was authored in, from which the area is later cut by what lies there.</summary>
internal sealed record RegionInfo
{
    /// <summary>Gets the identifier of the map it is part of.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the identifier of the area.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the column of the corner the area's own coordinates count from.</summary>
    public required int X { get; init; }

    /// <summary>Gets the row of the corner the area's own coordinates count from.</summary>
    public required int Y { get; init; }

    /// <summary>Gets how many tiles wide the place was laid out.</summary>
    public required int Width { get; init; }

    /// <summary>Gets how many tiles tall the place was laid out.</summary>
    public required int Height { get; init; }
}
