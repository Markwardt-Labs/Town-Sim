namespace Markwardt.TownSim;

/// <summary>Whether a construction area can go where a player holds it, and which of its tiles are in the way.</summary>
internal sealed record PlacementInfo
{
    /// <summary>Gets the whole construction area: the building and its exterior.</summary>
    public required Footprint Area { get; init; }

    /// <summary>Gets the ground the building itself takes.</summary>
    public required Footprint Building { get; init; }

    /// <summary>Gets the tiles of the area that are not free.</summary>
    public required IReadOnlySet<Cell> Blocked { get; init; }

    /// <summary>Gets the pictures of the building to draw faintly over its ground, one for each piece.</summary>
    public IReadOnlyList<string> Sprites { get; init; } = [];

    /// <summary>Gets a value indicating whether every tile is free.</summary>
    public bool Valid => Blocked.Count == 0;
}
