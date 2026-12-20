namespace Markwardt.TownSim;

/// <summary>The fixed points of a villager's day that an activity can belong to.</summary>
internal enum DayPart
{
    /// <summary>Any stretch of the day.</summary>
    Free,

    /// <summary>The first stretch, from waking to breakfast.</summary>
    Wake,

    /// <summary>The midday meal.</summary>
    Lunch,

    /// <summary>The evening meal.</summary>
    Supper,

    /// <summary>Turning in for the night, at home.</summary>
    Night,
}
