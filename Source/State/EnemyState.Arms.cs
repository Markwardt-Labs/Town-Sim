namespace Markwardt.TownSim;

/// <summary>What a fight has left on an enemy, and where it is in a boss's pattern.</summary>
internal sealed partial class EnemyState
{
    /// <summary>Gets or sets the statuses at work on it.</summary>
    public Dictionary<string, AilmentState> Ailments { get; set; } = [];

    /// <summary>Gets or sets the move it is carrying out now, which for a boss is the one its pattern turned to.</summary>
    public EnemyMove Doing { get; set; }

    /// <summary>Gets or sets how many moves of its pattern it has made.</summary>
    public int Turn { get; set; }

    /// <summary>Gets or sets a value indicating whether it has worked itself into a rage.</summary>
    public bool Enraged { get; set; }

    /// <summary>Gets or sets the phase of its fight, from 0.</summary>
    public int Stage { get; set; }

    /// <summary>Gets or sets how much more armor than its kind it wears, in percent, as the arena's rules give it.</summary>
    public int Plate { get; set; }

    /// <summary>Gets or sets the seconds until it fouls the ground again.</summary>
    [JsonIgnore]
    public float Beat { get; set; }

    /// <summary>Gets or sets the part of a point of harm from statuses done so far, carried between ticks.</summary>
    [JsonIgnore]
    public float Ticked { get; set; }
}
