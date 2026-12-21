namespace Markwardt.TownSim;

/// <summary>One weapon: its class, its strength and what its blows leave on a foe.</summary>
internal sealed record WeaponInfo
{
    /// <summary>Gets the item.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the class it belongs to.</summary>
    public required string Class { get; init; }

    /// <summary>Gets the damage of a blow before the farmer's own strength is added.</summary>
    public required int Power { get; init; }

    /// <summary>Gets the reach in place of the class's, or null.</summary>
    public float? Reach { get; init; }

    /// <summary>Gets the spread in place of the class's, or null.</summary>
    public float? Spread { get; init; }

    /// <summary>Gets the windup in place of the class's, or null.</summary>
    public float? Windup { get; init; }

    /// <summary>Gets the fullness a swing costs in place of the class's, or null.</summary>
    public int? Cost { get; init; }

    /// <summary>Gets how much harm its guard takes before it breaks, for a shield, or 0.</summary>
    public int Block { get; init; }

    /// <summary>Gets the status its blows may leave, or null.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the chance in percent that a blow leaves it.</summary>
    public int Chance { get; init; }

    /// <summary>Gets how far along its line of gear it stands, from 0 to 5.</summary>
    public int Tier { get; init; }

    /// <summary>Gets the part of the world its materials come from.</summary>
    public string Region { get; init; } = "";
}
