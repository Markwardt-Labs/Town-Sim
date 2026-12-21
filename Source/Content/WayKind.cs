namespace Markwardt.TownSim;

/// <summary>The other ways, besides the helper's own work, that an obstacle can be got past.</summary>
internal enum WayKind
{
    /// <summary>A key kept for the lock, spent in opening it.</summary>
    Key,

    /// <summary>A crossing made from what the farmer carries, with no helper.</summary>
    Bridge,

    /// <summary>A tool of a high enough grade held in the hand.</summary>
    Tool,

    /// <summary>A favor already done for somebody else.</summary>
    Favor,

    /// <summary>A friend out with the farmer who is good at the work.</summary>
    Companion,
}
