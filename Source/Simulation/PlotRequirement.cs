namespace Markwardt.TownSim;

/// <summary>One thing besides materials and gold that a villager's tent waits for, such as a task or an opened way.</summary>
internal sealed record PlotRequirement
{
    /// <summary>Gets what is required, in a few words.</summary>
    public required string Text { get; init; }

    /// <summary>Gets a value indicating whether it has happened.</summary>
    public required bool Met { get; init; }
}
