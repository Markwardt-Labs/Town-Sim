namespace Markwardt.TownSim;

/// <summary>Something that blocks the way to an area until it is cleared.</summary>
internal sealed record ObstacleInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the area that opens.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the villager whose help it needs.</summary>
    public required string Helper { get; init; }

    /// <summary>Gets the obstacle that must be cleared before this one can be reached, or null.</summary>
    public string? After { get; init; }

    /// <summary>Gets the favor the helper asks first, or null when none is asked.</summary>
    public string? Task { get; init; }

    /// <summary>Gets the money it costs to clear.</summary>
    public int Gold { get; init; }

    /// <summary>Gets the materials it costs to clear.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets the other ways past it when its helper is not there to ask, or cannot be paid.</summary>
    public IReadOnlyList<ObstacleWay> Ways { get; init; } = [];
}
