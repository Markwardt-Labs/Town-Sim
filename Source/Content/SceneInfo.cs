namespace Markwardt.TownSim;

/// <summary>Something a villager only tells a friend: what they say, the two answers to it and how they take each.</summary>
internal sealed record SceneInfo
{
    /// <summary>Gets the villager telling it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the hearts it takes to hear it.</summary>
    public required int Hearts { get; init; }

    /// <summary>Gets what they say.</summary>
    public required string Line { get; init; }

    /// <summary>Gets the answer that warms them most.</summary>
    public required string Warm { get; init; }

    /// <summary>Gets what they say to the warm answer.</summary>
    public required string WarmReply { get; init; }

    /// <summary>Gets the other answer.</summary>
    public required string Plain { get; init; }

    /// <summary>Gets what they say to the other answer.</summary>
    public required string PlainReply { get; init; }
}
