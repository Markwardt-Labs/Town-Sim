namespace Markwardt.TownSim;

/// <summary>An insect that can be netted.</summary>
internal sealed record CritterInfo
{
    /// <summary>Gets the identifier, which is also its item.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the seasons it is about in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets the maps it lives on; "mine" stands for every floor.</summary>
    public required IReadOnlyList<string> Maps { get; init; }

    /// <summary>Gets the parts of the day it is out in, from the start of each until the day moves on.</summary>
    public IReadOnlyList<DayPhase> Phases { get; init; } = [DayPhase.Morning, DayPhase.Afternoon, DayPhase.Evening];

    /// <summary>Gets the earliest minute of the day it is out at, or 0 for no limit beyond its parts of the day.</summary>
    public int From { get; init; }

    /// <summary>Gets the latest minute of the day it is out at, or 0 for no limit beyond its parts of the day.</summary>
    public int To { get; init; }

    /// <summary>Gets how common it is.</summary>
    public int Weight { get; init; } = 10;

    /// <summary>Gets a value indicating whether it walks on the ground, drawn standing on its feet, rather than flying.</summary>
    public bool Crawls { get; init; }
}
