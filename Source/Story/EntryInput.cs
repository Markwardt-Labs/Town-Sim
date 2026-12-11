namespace Markwardt.TownSim;

/// <summary>One entry of a schedule.</summary>
internal sealed record EntryInput
{
    /// <summary>Gets the time.</summary>
    public required string Time { get; init; }

    /// <summary>Gets the place.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the activity.</summary>
    public required string Activity { get; init; }
}
