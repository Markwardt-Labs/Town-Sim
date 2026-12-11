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

    /// <summary>Gets the minute of the day it comes out.</summary>
    public int From { get; init; } = 360;

    /// <summary>Gets the minute of the day it goes to rest.</summary>
    public int Until { get; init; } = 1560;

    /// <summary>Gets how common it is.</summary>
    public int Weight { get; init; } = 10;
}
