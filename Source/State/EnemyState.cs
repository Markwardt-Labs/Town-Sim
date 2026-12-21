namespace Markwardt.TownSim;

/// <summary>A living enemy.</summary>
internal sealed partial class EnemyState : IPlaced
{
    /// <summary>The dozing time of one that lies in wait, which no passing of time wears off.</summary>
    public static readonly float Lying = 100000;

    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the position in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the health.</summary>
    public int Health { get; set; }

    /// <summary>Gets or sets the health it appeared with, which grows with the company and the depth; 0 in saves from before it was kept.</summary>
    public int Vigor { get; set; }

    /// <summary>Gets or sets how much harder than usual it hits, in hundredths; none outside the arena.</summary>
    public int Fierce { get; set; }

    /// <summary>Gets or sets whether it is a champion: bigger of health and blow than its kind, and worth more.</summary>
    public bool Champion { get; set; }

    /// <summary>Gets or sets a value indicating whether its second phase has begun.</summary>
    public bool Phased { get; set; }

    /// <summary>Gets or sets the health it has mended that is less than a whole point so far.</summary>
    public float Mended { get; set; }

    /// <summary>Gets or sets the seconds it is still flinching.</summary>
    public float Hurt { get; set; }

    /// <summary>Gets or sets the seconds it is still asleep, neither moving nor hurting anyone.</summary>
    public float Dozing { get; set; }

    /// <summary>The dozing time of a guard asleep beside what it keeps, which wakes at a blow or at someone coming close.</summary>
    public static readonly float Guarding = 20000;

    /// <summary>Gets a value indicating whether it is lying in wait, looking like something else.</summary>
    [JsonIgnore]
    public bool Disguised => Dozing > Lying / 2;

    /// <summary>Gets or sets where it is in a move of its own.</summary>
    public EnemyAct Act { get; set; }

    /// <summary>Gets or sets the seconds left of this part of its move.</summary>
    public float ActSeconds { get; set; }

    /// <summary>Gets or sets the seconds until it may make its move again.</summary>
    public float Rest { get; set; }

    /// <summary>Gets or sets how many times it has called others to it.</summary>
    public int Called { get; set; }

    /// <summary>Gets or sets the way its move goes, across.</summary>
    public float AimX { get; set; }

    /// <summary>Gets or sets the way its move goes, down.</summary>
    public float AimY { get; set; }

    /// <summary>Gets or sets the knockback, in tiles per second.</summary>
    public float PushX { get; set; }

    /// <summary>Gets or sets the knockback, in tiles per second.</summary>
    public float PushY { get; set; }

    /// <summary>Gets or sets the wandering direction.</summary>
    public float DriftX { get; set; }

    /// <summary>Gets or sets the wandering direction.</summary>
    public float DriftY { get; set; }

    /// <summary>Gets or sets the seconds until it chooses a new wandering direction.</summary>
    public float DriftSeconds { get; set; }
}
