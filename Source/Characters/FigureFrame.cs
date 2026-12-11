namespace Markwardt.TownSim;

/// <summary>One painted view of a figure, with where things attach to it.</summary>
/// <param name="Image">The 16 by 32 picture.</param>
/// <param name="HeadX">The column of the top centre of the head.</param>
/// <param name="HeadY">The row of the top of the skull.</param>
/// <param name="HandX">The column of the tool hand.</param>
/// <param name="HandY">The row of the tool hand.</param>
/// <param name="ToolAlpha">The degrees clockwise from up that the tool's business end points on the screen.</param>
internal sealed record FigureFrame(Pixmap Image, int HeadX, int HeadY, int HandX, int HandY, float ToolAlpha);
