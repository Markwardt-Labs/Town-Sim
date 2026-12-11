namespace Markwardt.TownSim;

/// <summary>One painted animation of one character: every frame in every direction on a single sheet.</summary>
internal sealed class CharacterStrip
{
    /// <summary>Gets how the animation plays.</summary>
    public required AnimationInfo Info { get; init; }

    /// <summary>Gets the number of frames, laid out left to right.</summary>
    public int Frames => Info.Frames;

    /// <summary>Gets the RGBA pixels, a sheet <see cref="Frames" /> times 16 wide and 4 times 32 high, where direction d (in <see cref="Direction" /> order) fills the rows d times 32 to d times 32 plus 31.</summary>
    public required byte[] Pixels { get; init; }

    /// <summary>Gets the anchors, indexed by direction times <see cref="Frames" /> plus the frame.</summary>
    public required FrameAnchors[] Anchors { get; init; }
}
