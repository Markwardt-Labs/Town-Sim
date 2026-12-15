namespace Markwardt.TownSim;

/// <summary>A small creature that can be left behind in a tide pool.</summary>
internal sealed record TideInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what is seen on peering in.</summary>
    public required string Sight { get; init; }

    /// <summary>Gets the seasons it is left behind in.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

    /// <summary>Gets how often it turns up beside the others.</summary>
    public required int Weight { get; init; }
}
