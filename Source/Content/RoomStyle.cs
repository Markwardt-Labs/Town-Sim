namespace Markwardt.TownSim;

/// <summary>How a neighbor has done up their own home, which changes only how it is drawn.</summary>
internal sealed record RoomStyle
{
    /// <summary>Gets the identifier of the walls, or null for plain boards.</summary>
    public string? Wall { get; init; }

    /// <summary>Gets the identifier of the floor, or null for what the house was built with.</summary>
    public string? Floor { get; init; }

    /// <summary>Gets the colour of the rug, or null for red.</summary>
    public string? Rug { get; init; }
}
