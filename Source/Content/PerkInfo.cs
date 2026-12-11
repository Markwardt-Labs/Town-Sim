namespace Markwardt.TownSim;

/// <summary>One of the two ways a farmer can take a skill further.</summary>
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
}
