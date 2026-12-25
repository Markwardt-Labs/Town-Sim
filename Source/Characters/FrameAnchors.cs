namespace Markwardt.TownSim;

/// <summary>Where things attach to the character in one frame, in pixels of the 16 by 32 cell.</summary>
/// <param name="HeadX">The line between columns at the top centre of the head, where a hat sits.</param>
/// <param name="HeadY">The row of the top of the skull, which hair may rise above.</param>
/// <param name="HandX">The column of the hand that holds the tool.</param>
/// <param name="HandY">The row of the hand that holds the tool.</param>
/// <param name="ToolAngle">The degrees clockwise to turn an item icon that is drawn with its business end toward the top right (45 degrees clockwise from up), so that the item's shaft points where the pose swings it; an item whose own icon points elsewhere adds the difference its <see cref="ToolGrip" /> gives.</param>
/// <param name="ToolVisible">Whether a held tool or weapon is shown in this frame.</param>
/// <param name="ToolBehind">Whether the tool is drawn behind the body.</param>
internal readonly record struct FrameAnchors(int HeadX, int HeadY, int HandX, int HandY, float ToolAngle, bool ToolVisible, bool ToolBehind);
