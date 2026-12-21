namespace Markwardt.TownSim;

/// <summary>An optional place off the beaten way: shut until a way into it is found, held by guardians, and rich once they are down.</summary>
internal sealed record ChallengeInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name, which is also the title of its journal page.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the area its entrance lies in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the picture and look of its entrance.</summary>
    public required string Look { get; init; }

    /// <summary>Gets what is said when it is tried and no way in is at hand.</summary>
    public required string Shut { get; init; }

    /// <summary>Gets the ways in, any one of which opens it.</summary>
    public required IReadOnlyList<ObstacleWay> Ways { get; init; }

    /// <summary>Gets the guardians that come out when it opens.</summary>
    public required IReadOnlyList<HappeningBeast> Guards { get; init; }

    /// <summary>Gets how many chests lie within.</summary>
    public int Chests { get; init; } = 1;

    /// <summary>Gets the money added to the shared purse when it is emptied.</summary>
    public int Money { get; init; }

    /// <summary>Gets the reward item, or null for none.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of the reward item.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the journal page written when it is emptied.</summary>
    public required string Page { get; init; }
}
