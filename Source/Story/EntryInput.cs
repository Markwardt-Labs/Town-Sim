namespace Markwardt.TownSim;

/// <summary>One entry of a schedule.</summary>
internal sealed record EntryInput
{
    /// <summary>Gets the phase of the day: morning, afternoon or evening.</summary>
    public required string Phase { get; init; }

    /// <summary>Gets the place.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the activity.</summary>
    public required string Activity { get; init; }
}
