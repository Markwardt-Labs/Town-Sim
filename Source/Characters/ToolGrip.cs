namespace Markwardt.TownSim;

/// <summary>How an item icon sits in a hand.</summary>
/// <param name="X">The column of the icon pixel the hand holds, in the 16 by 16 icon.</param>
/// <param name="Y">The row of the icon pixel the hand holds.</param>
/// <param name="BaseAngle">The degrees clockwise from up that the item's business end points in the icon as drawn, 45 for the usual diagonal icon.</param>
internal readonly record struct ToolGrip(int X, int Y, float BaseAngle);
