namespace Markwardt.TownSim;

/// <summary>Everything that moves, sent many times a second.</summary>
internal sealed record Snapshot
{
    /// <summary>Gets the minute of the day, sent with every snapshot so that every machine reads the same time.</summary>
    public float Minutes { get; init; }

    /// <summary>Gets the seconds the floor traps have been running.</summary>
    public float TrapSeconds { get; init; }

    /// <summary>Gets the bout in the arena.</summary>
    public required ArenaState Arena { get; init; }

    /// <summary>Gets the supper service.</summary>
    public required SupperState Supper { get; init; }

    /// <summary>Gets the game of hide and seek.</summary>
    public required SeekState Seek { get; init; }

    /// <summary>Gets the table games under way.</summary>
    public required IReadOnlyList<MatchState> Matches { get; init; }

    /// <summary>Gets the players being played.</summary>
    public required List<Mover> Players { get; init; }

    /// <summary>Gets the villagers who live here.</summary>
    public required List<Mover> Villagers { get; init; }

    /// <summary>Gets the enemies.</summary>
    public required List<EnemyState> Enemies { get; init; }

    /// <summary>Gets the farm animals.</summary>
    public required List<AnimalState> Animals { get; init; }

    /// <summary>Gets the hutch slimes.</summary>
    public required List<SlimeState> Slimes { get; init; }

    /// <summary>Gets the pets.</summary>
    public required List<PetState> Pets { get; init; }

    /// <summary>Gets the insects.</summary>
    public required List<CritterState> Critters { get; init; }

    /// <summary>Gets the birds at feeders.</summary>
    public required List<BirdState> Birds { get; init; }

    /// <summary>Gets the weather balloons adrift.</summary>
    public required List<BalloonState> Balloons { get; init; }

    /// <summary>Gets the patches of stirring water.</summary>
    public required Dictionary<string, ShoalState> Shoals { get; init; }

    /// <summary>Gets the glinting spots in the water.</summary>
    public required Dictionary<string, ShoalState> Glints { get; init; }

    /// <summary>Gets the arrows in flight.</summary>
    public required List<ArrowState> Arrows { get; init; }

    /// <summary>Gets what enemies have spat that is still in flight.</summary>
    public required List<ShotState> Shots { get; init; }

    /// <summary>Gets the items on the ground.</summary>
    public required List<DropState> Drops { get; init; }

    /// <summary>Gets the lit bombs.</summary>
    public required List<BombState> Bombs { get; init; }

    /// <summary>Gets the marked ground of a boss's attacks.</summary>
    public List<ZoneState> Zones { get; init; } = [];
}
