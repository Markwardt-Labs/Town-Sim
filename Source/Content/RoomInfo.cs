namespace Markwardt.TownSim;

/// <summary>One level of a room added to the player's home: what it costs, the home it needs and what it gives.</summary>
internal sealed record RoomInfo
{
    /// <summary>Gets the room, shared by its levels.</summary>
    public required string Room { get; init; }

    /// <summary>Gets the level, from 1.</summary>
    public required int Level { get; init; }

    /// <summary>Gets the name of the room at this level.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the fixture the room puts into the home.</summary>
    public required string Fixture { get; init; }

    /// <summary>Gets the home tier the home must have reached: 1 for a cabin, 2 for a farmhouse and 3 for a manor.</summary>
    public required int Tier { get; init; }

    /// <summary>Gets the money it costs.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the materials it costs.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets what it gives, in a few words.</summary>
    public required string Telling { get; init; }

    /// <summary>Gets what it adds to the home's bonuses, or null for a room that gives only its fixture.</summary>
    public BonusInfo? Bonus { get; init; }

    /// <summary>Gets the identifier of the one level: the room and its level.</summary>
    public string Id => $"{Room}_{Level}";
}
