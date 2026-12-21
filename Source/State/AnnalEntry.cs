namespace Markwardt.TownSim;

/// <summary>One line of the town's chronicle: something that happened to the settlement and is kept for good.</summary>
internal sealed record AnnalEntry
{
    /// <summary>Gets the day it happened on.</summary>
    public required int Day { get; init; }

    /// <summary>Gets what kind of thing it was: "built", "event", "arrival", "standing", "boss" or "festival".</summary>
    public required string Kind { get; init; }

    /// <summary>Gets what happened, in a few words.</summary>
    public required string Text { get; init; }
}
