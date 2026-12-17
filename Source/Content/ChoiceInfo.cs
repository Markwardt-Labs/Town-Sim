namespace Markwardt.TownSim;

/// <summary>One gesture a player may answer with in a scene, and what follows it.</summary>
internal sealed record ChoiceInfo
{
    /// <summary>Gets the gesture: wave, heart, laugh, lookout or dance.</summary>
    public required string Emote { get; init; }

    /// <summary>Gets a value indicating whether it warms the villager more than the others.</summary>
    public bool Warm { get; init; }

    /// <summary>Gets what happens next when it is chosen.</summary>
    public required IReadOnlyList<BeatInfo> Then { get; init; }
}
