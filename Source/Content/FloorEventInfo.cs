namespace Markwardt.TownSim;

/// <summary>A room or condition a single dungeon floor may have for the day, drawn when the floor is made.</summary>
internal sealed record FloorEventInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the dungeon it belongs to: "mine", "barrow" or "vault".</summary>
    public required string Floors { get; init; }

    /// <summary>Gets the first floor it may be on.</summary>
    public required int From { get; init; }

    /// <summary>Gets the last floor it may be on.</summary>
    public required int To { get; init; }

    /// <summary>Gets how likely it is next to the others that may be on the same floor.</summary>
    public int Weight { get; init; } = 2;

    /// <summary>Gets the hazard of the floor it needs, "heat", "cold" or "dark", or null for a floor of any kind.</summary>
    public string? Hazard { get; init; }

    /// <summary>Gets what is said on stepping onto the floor.</summary>
    public required string Sight { get; init; }

    /// <summary>Gets what it leaves lying about.</summary>
    public IReadOnlyList<HappeningSpawn> Spawns { get; init; } = [];

    /// <summary>Gets the beasts it brings, each led by a champion where it says so.</summary>
    public IReadOnlyList<HappeningBeast> Beasts { get; init; } = [];

    /// <summary>Gets how many chests it lays.</summary>
    public int Chests { get; init; }

    /// <summary>Gets how many of its beasts lie asleep beside the chests, and wake when struck.</summary>
    public bool Sleeping { get; init; }

    /// <summary>Gets how many floor traps it sets in a row.</summary>
    public int Traps { get; init; }

    /// <summary>Gets the fixture it stands up, or null for none.</summary>
    public string? Fixture { get; init; }

    /// <summary>Gets the inscription or lore a fixture of it carries, or null for none.</summary>
    public string? Carries { get; init; }

    /// <summary>Gets the puzzle it lays, or null for none.</summary>
    public string? Puzzle { get; init; }
}
