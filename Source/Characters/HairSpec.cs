namespace Markwardt.TownSim;

/// <summary>The numbers that describe a hairstyle. Rows count down from the top of the head, whose twelve rows end at the chin on row 11.</summary>
internal sealed record HairSpec
{
    /// <summary>Gets how many rows the crown rises above the head.</summary>
    public int Rise { get; init; }

    /// <summary>Gets how many rows of forehead the fringe covers.</summary>
    public int Fringe { get; init; }

    /// <summary>Gets the shape of the fringe and edge.</summary>
    public HairKind Kind { get; init; }

    /// <summary>Gets the row at which hair beside the face ends, or 0 for sideburns only.</summary>
    public int Sides { get; init; }

    /// <summary>Gets the row at which hair behind the head ends.</summary>
    public int Back { get; init; }

    /// <summary>Gets how many pixels wider than the head the hair is on each side.</summary>
    public int Volume { get; init; }

    /// <summary>Gets how many pixels the ends of the hair at the sides flick outward.</summary>
    public int Flip { get; init; }

    /// <summary>Gets the tied or plaited part.</summary>
    public HairTail Tail { get; init; }

    /// <summary>Gets a value indicating whether the fringe is parted down the middle.</summary>
    public bool Parted { get; init; }

    /// <summary>Gets a value indicating whether the hair is cropped so short it is drawn as shading on the scalp.</summary>
    public bool Thin { get; init; }
}
