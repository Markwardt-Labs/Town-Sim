namespace Markwardt.TownSim;

/// <summary>What one beat of a scene does.</summary>
internal enum BeatKind
{
    /// <summary>A villager speaks, and the scene waits until a player moves it on.</summary>
    Say,

    /// <summary>A villager, or every player in the scene, makes a gesture.</summary>
    Emote,

    /// <summary>A villager, or every player in the scene, walks to a place beside where the scene began.</summary>
    Walk,

    /// <summary>A villager, or every player, turns toward someone.</summary>
    Face,

    /// <summary>Everyone holds still for a moment.</summary>
    Pause,

    /// <summary>A small effect shows over a villager or the players.</summary>
    Spark,

    /// <summary>The villager says in a few general words that they will teach something, when there is something to teach.</summary>
    Teach,

    /// <summary>The villager says in a few general words what finishing the task opens up.</summary>
    Result,

    /// <summary>The player answers with a gesture, and the villager takes each one in its own way.</summary>
    Ask,

    /// <summary>A small notice goes up at the top of each player's screen, naming what has just been learned.</summary>
    Notice,
}
