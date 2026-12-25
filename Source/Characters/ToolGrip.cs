namespace Markwardt.TownSim;

/// <summary>How an item icon sits in a hand.</summary>
/// <param name="X">The column of the icon pixel the hand holds, in the 16 by 16 icon.</param>
/// <param name="Y">The row of the icon pixel the hand holds.</param>
/// <param name="BaseAngle">The degrees clockwise from up that the item's business end points in the icon as drawn, 45 for the usual diagonal icon.</param>
/// <param name="Wielded">Whether the icon is a tool or weapon, shown at its full size and turned about the hand with the stroke, rather than something carried upright at half size.</param>
/// <param name="Upright">Whether it is wielded without ever being turned, as a shield is, which faces the same way through a whole blow.</param>
internal readonly record struct ToolGrip(int X, int Y, float BaseAngle, bool Wielded = true, bool Upright = false);
