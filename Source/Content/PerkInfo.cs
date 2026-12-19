namespace Markwardt.TownSim;

/// <summary>One of the two ways a farmer can take a skill further, at level 5 and again at level 10, or an honor that a settlement milestone adds at level 10.</summary>
internal sealed record PerkInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the skill it belongs to.</summary>
    public required SkillKind Skill { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it does, in words.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the skill level at which it can be taken.</summary>
    public int Level { get; init; } = 5;

    /// <summary>Gets the achievement that must be reached for this to be offered, or null for a perk that is one of a pair. An honor is taken beside the pair and never in place of one.</summary>
    public string? Honor { get; init; }
}
