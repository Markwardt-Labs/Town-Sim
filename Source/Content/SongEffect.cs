namespace Markwardt.TownSim;

/// <summary>What playing a song does, read by <c>Songs</c>.</summary>
internal enum SongEffect
{
    /// <summary>Carries the player home.</summary>
    Homeward,

    /// <summary>Quickens the step until the boost of the day's part ends.</summary>
    Stride,

    /// <summary>Waters every thirsty crop within the amount of tiles.</summary>
    Furrow,

    /// <summary>Lulls monsters nearby for the amount of seconds, the great ones only briefly.</summary>
    Lull,

    /// <summary>Has every animal and pet on the farm feel petted, and grow fonder by the amount.</summary>
    Herd,

    /// <summary>Brings rain tomorrow.</summary>
    Rain,

    /// <summary>Clears tomorrow's sky of rain, storm or snow.</summary>
    Clear,

    /// <summary>Gives the song's own meal boost until the boost of the day's part ends.</summary>
    Boost,

    /// <summary>Restores the amount of health to the player and the farmers near them.</summary>
    Mend,

    /// <summary>Warms the neighbors near the player to them, by the amount of regard.</summary>
    Cheer,
}
