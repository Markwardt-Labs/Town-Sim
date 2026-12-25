namespace Markwardt.TownSim;

/// <summary>The measures of what monsters do, shared by the rules that carry a move out and by the warning drawn for it.</summary>
internal interface IEnemyShapes
{
    /// <summary>Gets how each move is begun, gathered and run.</summary>
    IReadOnlyDictionary<EnemyMove, EnemyGait> Gaits { get; }

    /// <summary>Gets how far a slam reaches, in tiles.</summary>
    float SlamReach { get; }

    /// <summary>Gets how near a charge or a pounce must pass to strike, in tiles.</summary>
    float RunReach { get; }

    /// <summary>Gets the angle between two shots of a volley, in radians.</summary>
    float Fan { get; }

    /// <summary>Gets how fast a shot flies, in tiles a second.</summary>
    float ShotPace { get; }

    /// <summary>Gets how long a shot flies, in seconds.</summary>
    float ShotLife { get; }

    /// <summary>Gets how many patches of ground a surge breaks.</summary>
    int SurgeSteps { get; }

    /// <summary>Gets the distance between the patches of a surge, in tiles.</summary>
    float SurgeStride { get; }

    /// <summary>Gets the radius of each patch of a surge, in tiles.</summary>
    float SurgeRadius { get; }

    /// <summary>Gets how many shots a ring sends out.</summary>
    /// <param name="enraged">Whether the beast is enraged.</param>
    /// <returns>The number.</returns>
    int Spokes(bool enraged);

    /// <summary>Gets how many shots one spit sends out.</summary>
    /// <param name="info">The kind of monster.</param>
    /// <param name="boss">Whether it fights to a great beast's pattern.</param>
    /// <param name="stage">The phase it has reached.</param>
    /// <returns>The number.</returns>
    int Volley(EnemyInfo info, bool boss, int stage);
}

/// <inheritdoc />
internal sealed class EnemyShapes : IEnemyShapes
{
    /// <inheritdoc />
    public IReadOnlyDictionary<EnemyMove, EnemyGait> Gaits { get; } = new Dictionary<EnemyMove, EnemyGait>
    {
        [EnemyMove.Charge] = new() { Near = 2.2f, Far = 6, Windup = 0.7f, Run = 0.75f, Pace = 3.2f, Wait = 3.5f },
        [EnemyMove.Pounce] = new() { Near = 1.3f, Far = 3.2f, Windup = 0.45f, Run = 0.3f, Pace = 3, Wait = 2.5f },
        [EnemyMove.Spit] = new() { Near = 2.5f, Far = 6.5f, Windup = 0.75f, Wait = 3.5f },
        [EnemyMove.Slam] = new() { Far = 2.4f, Windup = 0.9f, Wait = 4 },
        [EnemyMove.Call] = new() { Far = 9, Windup = 1, Wait = 8 },
        [EnemyMove.Rain] = new() { Far = 9, Windup = 1, Wait = 5 },
        [EnemyMove.Ring] = new() { Far = 8, Windup = 0.9f, Wait = 5 },
        [EnemyMove.Surge] = new() { Far = 10, Windup = 1.1f, Wait = 5 },
        [EnemyMove.Ward] = new() { Far = 12, Windup = 0.8f, Wait = 9 },
    };

    /// <inheritdoc />
    public float SlamReach => 2.2f;

    /// <inheritdoc />
    public float RunReach => 0.8f;

    /// <inheritdoc />
    public float Fan => 0.35f;

    /// <inheritdoc />
    public float ShotPace => 5.5f;

    /// <inheritdoc />
    public float ShotLife => 1.4f;

    /// <inheritdoc />
    public int SurgeSteps => 7;

    /// <inheritdoc />
    public float SurgeStride => 1.2f;

    /// <inheritdoc />
    public float SurgeRadius => 1;

    /// <inheritdoc />
    public int Spokes(bool enraged)
        => enraged ? 14 : 10;

    /// <inheritdoc />
    public int Volley(EnemyInfo info, bool boss, int stage)
        => boss ? Math.Max(info.Volley, 1 + (2 * Math.Min(stage, 2))) : info.Volley;
}
