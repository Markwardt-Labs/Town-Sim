namespace Markwardt.TownSim;

/// <summary>A cosmetic piece of a room (a window, a picture, a rug, the glow before a hearth) drawn with the ground and never part of the state, so nothing walks into it.</summary>
internal sealed record Furnishing
{
    /// <summary>Gets the tile it is drawn on.</summary>
    public required Cell Cell { get; init; }

    /// <summary>Gets the name of its sprite.</summary>
    public required string Sprite { get; init; }
}
