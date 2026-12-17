namespace Markwardt.TownSim;

/// <summary>A scene, written out as the beats it is told in: the introduction of a villager, the end of one of their tasks, or a step in knowing them better.</summary>
internal sealed record PlayInfo
{
    /// <summary>Gets the identifier: villager_intro, villager_bond1 to villager_bond5, or the task's identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager at the heart of it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets its beats, in order.</summary>
    public required IReadOnlyList<BeatInfo> Beats { get; init; }
}
