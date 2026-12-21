namespace Markwardt.TownSim;

/// <summary>One part of a shared project: what has to be brought and, for some, who may bring it.</summary>
internal sealed record CrewStepInfo
{
    /// <summary>Gets the identifier within the project.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the role that does this step, or empty when anyone may.</summary>
    public string? Role { get; init; }

    /// <summary>Gets what must be brought, by item.</summary>
    public required IReadOnlyDictionary<string, int> Needs { get; init; }

    /// <summary>Gets the deepest mine floor the settlement must have reached before this step can be done, or 0 for none.</summary>
    public int Depth { get; init; }

    /// <summary>Gets what a neighbor asks from the purse to do the role's part for a day, for a step that has a role.</summary>
    public int Fee { get; init; }
}
