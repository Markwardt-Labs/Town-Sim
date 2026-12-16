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

    /// <summary>Gets the held tool painted as a prop, or null when none was asked for: a sheet <see cref="Frames" /> times <see cref="ToolWidth" /> wide and 4 times <see cref="ToolHeight" /> high whose cells hold the body's cell a margin in from the left and down from the top, so that a tool can reach past the figure.</summary>
    public byte[]? Tools { get; init; }

    /// <summary>Gets where the tool's business end lands on each cell of the tool sheet, indexed as <see cref="Anchors" /> are, or null when no tool was asked for.</summary>
    public (float X, float Y)[]? Tips { get; init; }

    /// <summary>Gets the width of a cell of the tool sheet.</summary>
    public int ToolWidth { get; init; } = 48;

    /// <summary>Gets the height of a cell of the tool sheet.</summary>
    public int ToolHeight { get; init; } = 56;

    /// <summary>Gets the anchors, indexed by direction times <see cref="Frames" /> plus the frame.</summary>
    public required FrameAnchors[] Anchors { get; init; }
}
