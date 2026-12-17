namespace Markwardt.TownSim;

/// <summary>The small talk a villager makes at either end of a task's event, before explaining what the task has done and after.</summary>
internal sealed record ChatInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what they say first.</summary>
    public required string Opening { get; init; }

    /// <summary>Gets what they say last.</summary>
    public required string Closing { get; init; }
}
