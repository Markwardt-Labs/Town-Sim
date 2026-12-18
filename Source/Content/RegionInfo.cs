namespace Markwardt.TownSim;

/// <summary>Where an area was laid out: the rectangle of its map that the place was authored in, with the wild country grown round it, from which the area is later cut by what lies there.</summary>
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

    /// <summary>Gets how many tiles wide the place was authored.</summary>
    public required int Width { get; init; }

    /// <summary>Gets how many tiles tall the place was authored.</summary>
    public required int Height { get; init; }

    /// <summary>Gets how many columns of wild country lie west of the place as authored.</summary>
    public int Left { get; init; }

    /// <summary>Gets how many rows of wild country lie north of the place as authored.</summary>
    public int Top { get; init; }

    /// <summary>Gets how many columns of wild country lie east of the place as authored.</summary>
    public int Right { get; init; }

    /// <summary>Gets how many rows of wild country lie south of the place as authored.</summary>
    public int Bottom { get; init; }

    /// <summary>Gets the column of the corner of the whole area, wild country included.</summary>
    public int AreaX => X - Left;

    /// <summary>Gets the row of the corner of the whole area, wild country included.</summary>
    public int AreaY => Y - Top;

    /// <summary>Gets how many tiles wide the whole area is, wild country included.</summary>
    public int AreaWidth => Left + Width + Right;

    /// <summary>Gets how many tiles tall the whole area is, wild country included.</summary>
    public int AreaHeight => Top + Height + Bottom;
}
