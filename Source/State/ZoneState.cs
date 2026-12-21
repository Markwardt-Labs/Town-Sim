namespace Markwardt.TownSim;

/// <summary>A patch of ground a boss has marked: a warning that bursts, or a hazard that lingers.</summary>
internal sealed class ZoneState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the map.</summary>
    public string Map { get; set; } = "";

    /// <summary>Gets or sets the middle, in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the middle, in tiles.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets the reach in tiles.</summary>
    public float Radius { get; set; } = 1.5f;

    /// <summary>Gets or sets the seconds before it bursts, while it is only a warning.</summary>
    public float Delay { get; set; }

    /// <summary>Gets or sets the seconds it lingers after it has burst, harming whoever stands in it.</summary>
    public float Life { get; set; }

    /// <summary>Gets or sets the harm of the burst, or each second of the lingering.</summary>
    public int Power { get; set; }

    /// <summary>Gets or sets the kind of ground it makes, which names its picture and what it leaves on those in it.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets the seconds until it harms again while it lingers.</summary>
    public float Tick { get; set; }

    /// <summary>Gets a value indicating whether it has burst and now only lingers.</summary>
    [JsonIgnore]
    public bool Burst => Delay <= 0;
}
