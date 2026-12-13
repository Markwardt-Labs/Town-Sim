namespace Markwardt.TownSim;

/// <summary>A piece of work a villager is seen doing while they stand at the place their plan sends them to.</summary>
internal sealed record Chore
{
    /// <summary>Gets what they are busy with while they work.</summary>
    public PlayerActivity Activity { get; init; }

    /// <summary>Gets the gesture they make while they work.</summary>
    public PlayerAct Act { get; init; }

    /// <summary>Gets the item in their hand while they work, or null.</summary>
    public string? Held { get; init; }

    /// <summary>Gets the seconds one stroke takes, or zero for work that carries on without strokes.</summary>
    public float Stroke { get; init; }

    /// <summary>Gets a value indicating whether they keep the same pose through their rests, as someone fishing does.</summary>
    public bool Steady { get; init; }

    /// <summary>Gets a value indicating whether the end of each spell of work is a reel.</summary>
    public bool Reels { get; init; }

    /// <summary>Gets a value indicating whether what is taken is a drink.</summary>
    public bool Drinking { get; init; }
}
