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

    /// <summary>The villager shows the recipes they now have to teach, told in lines made from what they are.</summary>
    Teach,

    /// <summary>The villager says what finishing the task gives the settlement.</summary>
    Result,

    /// <summary>The player answers with a gesture, and the villager takes each one in its own way.</summary>
    Ask,
}
