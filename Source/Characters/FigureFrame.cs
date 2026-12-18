namespace Markwardt.TownSim;

/// <summary>One painted view of a figure, with where things attach to it.</summary>
/// <param name="Image">The picture, 32 high and 16 wide with a margin each side.</param>
/// <param name="HeadX">The column of the top centre of the head.</param>
/// <param name="HeadY">The row of the top of the skull.</param>
/// <param name="HandX">The column of the tool hand.</param>
/// <param name="HandY">The row of the tool hand.</param>
/// <param name="ToolAlpha">The degrees clockwise from up that the tool's business end points on the screen.</param>
/// <param name="Tool">The held tool painted as a prop on a cell of the tool sheet, or null when none is.</param>
/// <param name="Tip">Where the tool's business end lands on that cell, in pixels from its left and top.</param>
internal sealed record FigureFrame(Pixmap Image, int HeadX, int HeadY, int HandX, int HandY, float ToolAlpha, Pixmap? Tool = null, (float X, float Y) Tip = default);
