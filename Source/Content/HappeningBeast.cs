namespace Markwardt.TownSim;

/// <summary>A pack of enemies a happening brings into an area.</summary>
internal sealed record HappeningBeast
{
    /// <summary>Gets the kind of enemy.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets how many come.</summary>
    public required int Count { get; init; }

    /// <summary>Gets a value indicating whether one of them is a champion.</summary>
    public bool Champion { get; init; }
}
