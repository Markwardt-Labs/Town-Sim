namespace Markwardt.TownSim;

/// <summary>One painted animation of one character: every frame in every direction on a single sheet.</summary>
internal sealed class CharacterStrip
{
    /// <summary>Gets how the animation plays.</summary>
    public required AnimationInfo Info { get; init; }

    /// <summary>Gets how many columns of each cell lie to either side of the 16 a standing figure fills, so that an arm raised or thrown out wide is not cut off.</summary>
    public static int Margin { get; } = 6;

    /// <summary>Gets the width of a cell of the sheet, in which the figure's own 16 columns are a <see cref="Margin" /> in from the left.</summary>
    public static int CellWidth { get; } = 16 + (2 * Margin);

    /// <summary>Gets the number of frames, laid out left to right.</summary>
    public int Frames => Info.Frames;

    /// <summary>Gets the RGBA pixels of the figure's own 16 columns, a sheet <see cref="Frames" /> times 16 wide and 4 times 32 high, where direction d (in <see cref="Direction" /> order) fills the rows d times 32 to d times 32 plus 31.</summary>
    public required byte[] Pixels { get; init; }

    /// <summary>Gets the same sheet with the <see cref="Margin" /> either side of each cell as well, which is what is drawn: <see cref="Frames" /> times <see cref="CellWidth" /> wide and 4 times 32 high.</summary>
    public required byte[] Wide { get; init; }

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
