namespace Markwardt.TownSim;

/// <summary>Where a player or villager is right now.</summary>
internal sealed record Mover
{
    /// <summary>Gets who.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the map.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the column.</summary>
    public float X { get; init; }

    /// <summary>Gets the row.</summary>
    public float Y { get; init; }

    /// <summary>Gets the way they face.</summary>
    public Direction Facing { get; init; }

    /// <summary>Gets whether they are walking.</summary>
    public bool Moving { get; init; }

    /// <summary>Gets a value indicating whether a player is sprinting.</summary>
    public bool Sprinting { get; init; }

    /// <summary>Gets a player's activity.</summary>
    public PlayerActivity Activity { get; init; }

    /// <summary>Gets the seconds left of it.</summary>
    public float Seconds { get; init; }

    /// <summary>Gets the gesture a player is making.</summary>
    public PlayerAct Act { get; init; }

    /// <summary>Gets the seconds left of the gesture.</summary>
    public float ActSeconds { get; init; }

    /// <summary>Gets what the gesture is made with, if not what is held.</summary>
    public string? ActItem { get; init; }

    /// <summary>Gets how many swings a player has made.</summary>
    public int Swings { get; init; }

    /// <summary>Gets the seconds a player still cannot be hurt.</summary>
    public float Invulnerable { get; init; }

    /// <summary>Gets a player's health.</summary>
    public int Health { get; init; }

    /// <summary>Gets how full a player is.</summary>
    public int Fullness { get; init; }

    /// <summary>Gets the time on a player's clock while running a course.</summary>
    public float DashSeconds { get; init; }

    /// <summary>Gets a value indicating whether a player is on horseback or aboard a vehicle.</summary>
    public bool Mounted { get; init; }

    /// <summary>Gets what a player gets on when they mount.</summary>
    public string Ride { get; init; } = "horse";

    /// <summary>Gets a value indicating whether they are in the rowboat.</summary>
    public bool Afloat { get; init; }

    /// <summary>Gets the statuses on them, packed.</summary>
    public string Ailments { get; init; } = "";

    /// <summary>Gets the seconds a charge has been held, or 0.</summary>
    public float Charge { get; init; }

    /// <summary>Gets a value indicating whether a shield is raised.</summary>
    public bool Guarding { get; init; }

    /// <summary>Gets the seconds left of a roll.</summary>
    public float Rolling { get; init; }

    /// <summary>Gets the seconds left that a shock holds them still.</summary>
    public float Stunned { get; init; }
}
