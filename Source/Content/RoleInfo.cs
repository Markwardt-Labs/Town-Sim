namespace Markwardt.TownSim;

/// <summary>A part a player takes in the crew: a small gain of its own, and the say over some steps of shared projects.</summary>
internal sealed record RoleInfo
{
    /// <summary>Gets the identifier, which is also the name of its picture after "role_".</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the skill whose luck the role sharpens, or null for a role of no skill.</summary>
    public SkillKind? Skill { get; init; }

    /// <summary>Gets what the role gives, as plain facts.</summary>
    public required string Gain { get; init; }

    /// <summary>Gets what the role does for the players near them, as plain facts.</summary>
    public required string Lends { get; init; }
}
