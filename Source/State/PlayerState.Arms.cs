namespace Markwardt.TownSim;

/// <summary>What a farmer carries into a fight: the statuses at work on them, the charge being held, the guard raised, the roll and what each class of weapon has taught.</summary>
internal sealed partial class PlayerState
{
    /// <summary>Gets or sets the statuses at work on them.</summary>
    public Dictionary<string, AilmentState> Ailments { get; set; } = [];

    /// <summary>Gets or sets the seconds the button has been held for a special, or 0 while it is not.</summary>
    public float Charge { get; set; }

    /// <summary>Gets or sets the seconds left that a shock holds them still.</summary>
    public float Stunned { get; set; }

    /// <summary>Gets or sets a value indicating whether a shield is being held up.</summary>
    public bool Guarding { get; set; }

    /// <summary>Gets or sets the seconds the shield has been up, the first of which turn a blow aside whole.</summary>
    public float GuardSeconds { get; set; }

    /// <summary>Gets or sets how much harm the raised shield can still take before it breaks.</summary>
    public int GuardLeft { get; set; }

    /// <summary>Gets or sets the seconds the shield cannot be raised, after it broke.</summary>
    public float GuardBroken { get; set; }

    /// <summary>Gets or sets the seconds left of a roll, during which blows pass through.</summary>
    public float Rolling { get; set; }

    /// <summary>Gets or sets the seconds before another roll.</summary>
    public float RollRest { get; set; }

    /// <summary>Gets or sets the seconds left in which the next blow is made stronger for a turned blow or a roll.</summary>
    public float Riposte { get; set; }

    /// <summary>Gets or sets the status a smeared weapon leaves.</summary>
    public string Coat { get; set; } = "";

    /// <summary>Gets or sets how many blows the smear lasts.</summary>
    public int CoatHits { get; set; }

    /// <summary>Gets or sets the practice in each class of weapon.</summary>
    public Dictionary<string, int> Mastery { get; set; } = [];

    /// <summary>Gets or sets the best wave this farmer has stood in each format of the arena.</summary>
    public Dictionary<string, int> Bests { get; set; } = [];

    /// <summary>Gets or sets the blows waiting to land, after a windup or between the strikes of a flurry.</summary>
    [JsonIgnore]
    public List<PendingBlow> Pending { get; set; } = [];

    /// <summary>Gets how much the statuses slow their walk, as a factor.</summary>
    [JsonIgnore]
    public float Chill => Ailments.TryGetValue("chill", out AilmentState? cold) && cold.Seconds > 0 ? 0.65f : 1f;

    /// <summary>Gets the mastery level of a class of weapon, from 0 to 5, which each 'step' of practice raises.</summary>
    /// <param name="weaponClass">The class.</param>
    /// <returns>The level.</returns>
    public int MasteryOf(string weaponClass)
        => Mastery.TryGetValue(weaponClass, out int practice) ? new[] { 30, 100, 240, 460, 800 }.Count(step => practice >= step) : 0;
}
