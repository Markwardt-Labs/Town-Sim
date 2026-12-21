namespace Markwardt.TownSim;

/// <summary>What every weapon of one class has in common: the shape of its blow, how long it takes, and what holding the button down does.</summary>
internal sealed record WeaponClassInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how its blow lands.</summary>
    public required WeaponShape Shape { get; init; }

    /// <summary>Gets how far a blow reaches, in tiles.</summary>
    public required float Reach { get; init; }

    /// <summary>Gets how narrow the blow is: -1 hits all around, nearer 1 only straight ahead.</summary>
    public required float Spread { get; init; }

    /// <summary>Gets the seconds between the button and the blow landing.</summary>
    public float Windup { get; init; }

    /// <summary>Gets the seconds the whole swing keeps the farmer busy, the windup included.</summary>
    public float Swing { get; init; } = 0.32f;

    /// <summary>Gets the fullness each swing costs.</summary>
    public int Cost { get; init; }

    /// <summary>Gets how far it throws a foe back, as a multiple of an ordinary blow.</summary>
    public float Knock { get; init; } = 1;

    /// <summary>Gets the seconds an ordinary foe flinches.</summary>
    public float Stagger { get; init; } = 0.25f;

    /// <summary>Gets how many strikes a swing makes, the first at once.</summary>
    public int Hits { get; init; } = 1;

    /// <summary>Gets the seconds the button must be held for the special, or 0 for a class with none.</summary>
    public float Charge { get; init; }

    /// <summary>Gets the name of the special.</summary>
    public required string Special { get; init; }

    /// <summary>Gets how many times the blow's strength the special does.</summary>
    public float Surge { get; init; } = 1.5f;

    /// <summary>Gets the share of a foe's armor that a blow of this class goes through, in percent.</summary>
    public int Pierce { get; init; }

    /// <summary>Gets the name of the swing's picture, which the arm and the weapon are drawn through.</summary>
    public required string Animation { get; init; }

    /// <summary>Gets the name of the picture of its swing in the air.</summary>
    public required string Trail { get; init; }
}
