namespace Markwardt.TownSim;

/// <summary>A way goods can be sent abroad to be sold.</summary>
internal sealed record RouteInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets where the wagons go, as it reads after "for", "to" or "from".</summary>
    public required string Destination { get; init; }

    /// <summary>Gets what is said about it.</summary>
    public required string Text { get; init; }

    /// <summary>Gets how many days the run takes.</summary>
    public required int Days { get; init; }

    /// <summary>Gets the goods to load, by item.</summary>
    public required IReadOnlyDictionary<string, int> Needs { get; init; }

    /// <summary>Gets the money the goods fetch.</summary>
    public required int Pay { get; init; }

    /// <summary>Gets the things that may be brought back, one of them each time.</summary>
    public required IReadOnlyList<string> Finds { get; init; }
}
