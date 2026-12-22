namespace Markwardt.TownSim;

/// <summary>A far-off landmark: a picture of something past the edge of the playable land, drawn behind the country that stands in for the dark and never part of any map.</summary>
internal sealed record FarInfo
{
    /// <summary>Gets the landmark's identifier, also the name of its picture.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the map it is seen from.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the catalog area it belongs to, the one nearest it, whose edge it is meant to be seen from.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the tile its feet stand on.</summary>
    public required int X { get; init; }

    /// <summary>Gets the tile row its feet stand on.</summary>
    public required int Y { get; init; }

    /// <summary>Gets how far toward the viewer it slides as they move, from 0 for the fixed ground to 1 for the screen itself; far things move little.</summary>
    public float Parallax { get; init; } = 0.15f;

    /// <summary>Gets how many pixels higher than its feet it is drawn, so that it clears the treetops of the country in front of it.</summary>
    public float Rise { get; init; } = 44;

    /// <summary>Gets whether it hangs over the country, as smoke or a glow does; anything else stands in it, so that what grows in front of it covers its foot.</summary>
    public bool Aloft { get; init; }

    /// <summary>Gets whether it is only to be seen after dark.</summary>
    public bool Night { get; init; }

    /// <summary>Gets the name of the picture drawn over it that swings or pulses, such as a lighthouse's beam, or empty for none.</summary>
    public string? Beam { get; init; }

    /// <summary>Gets where its feet stand in pixels of the map.</summary>
    public (float X, float Y) Feet => ((X * 16) + 8, (Y + 1) * 16);
}
