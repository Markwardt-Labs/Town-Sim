namespace Markwardt.TownSim;

/// <summary>The input of the schedule tool.</summary>
internal sealed record ScheduleInput
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the entries.</summary>
    public required IReadOnlyList<EntryInput> Entries { get; init; }
}
