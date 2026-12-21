namespace Markwardt.TownSim;

/// <summary>One step of a scene: something said, a gesture, a walk, a pause or a question put to the player.</summary>
internal sealed record BeatInfo
{
    /// <summary>Gets what it is.</summary>
    public required BeatKind Kind { get; init; }

    /// <summary>Gets who does it: a villager's identifier, or "you" for every player in the scene.</summary>
    public string Who { get; init; } = "";

    /// <summary>Gets what is said, which gesture or effect is made, or whom a turn is toward (a villager, "you" or "away").</summary>
    public string Text { get; init; } = "";

    /// <summary>Gets how many tiles east of where the scene began a walk ends.</summary>
    public float X { get; init; }

    /// <summary>Gets how many tiles south of where the scene began a walk ends.</summary>
    public float Y { get; init; }

    /// <summary>Gets how many seconds a pause lasts.</summary>
    public float Seconds { get; init; }

    /// <summary>Gets the gestures a player may answer with, for a question.</summary>
    public IReadOnlyList<ChoiceInfo> Options { get; init; } = [];

    /// <summary>Gets what must hold for the players in the scene when it begins for the beat to be told, as the catalog words conditions; none for a beat that is always told.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];
}
