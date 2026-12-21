namespace Markwardt.TownSim;

/// <summary>What a scene is for, which decides what it does once it is over.</summary>
internal enum SceneKind
{
    /// <summary>A villager's introduction or a later lesson, after which the settlement knows what they showed.</summary>
    Lesson,

    /// <summary>The end of a task, after which what it opens up takes effect.</summary>
    Task,

    /// <summary>A step in a villager coming to know one player, told to that player alone.</summary>
    Bond,

    /// <summary>A scene of a villager's personal story, told to one player alone, whose answers carry small consequences.</summary>
    Arc,

    /// <summary>An occasion of the settlement, attended by one player, whose host's friendship it warms and which pays what it promises.</summary>
    Occasion,
}
