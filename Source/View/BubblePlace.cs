namespace Markwardt.TownSim;

/// <summary>Where a speech bubble sits on the screen: its box, where its tail points from, and which side of the speaker it is on.</summary>
/// <param name="Box">The balloon, in screen pixels.</param>
/// <param name="TailX">Where the tail meets the balloon, in screen pixels across.</param>
/// <param name="Below">Whether the balloon hangs below the speaker, because there was no room above.</param>
internal readonly record struct BubblePlace(Rect2 Box, float TailX, bool Below);
