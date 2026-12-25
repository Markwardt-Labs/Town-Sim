namespace Markwardt.TownSim;

/// <summary>How much of the head a hat covers, which is how far the hair under it gives way. Above the line a covering reaches down to, the hair keeps to the skull, so that none of it stands out over or around the hat; below the line it hangs as it is.</summary>
internal enum HeadCover
{
    /// <summary>Nothing: no hat, or one worn on the hair, such as goggles, a wreath or a pair of ears, which leaves the hair as it is.</summary>
    None,

    /// <summary>A hat that sits on the crown, such as a flat cap or a bowler: the hair shows from just under the top of the skull down.</summary>
    Crown,

    /// <summary>A hat or cap pulled down to the brow, such as a knit cap or a straw hat: the hair shows from the brow down.</summary>
    Brow,

    /// <summary>A hood, veil, towel or diving helmet, which takes all of the hair in: only what lies on the skull shows, where the covering is open.</summary>
    Whole,
}
