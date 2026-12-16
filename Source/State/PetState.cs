namespace Markwardt.TownSim;

/// <summary>An animal that lives with the players.</summary>
internal sealed class PetState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind, as the catalog names it.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets its name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets the map it is on.</summary>
    public string Map { get; set; } = "overworld";

    /// <summary>Gets or sets the position in tiles.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the position in tiles.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets whether it faces left.</summary>
    public bool FacingLeft { get; set; }

    /// <summary>Gets or sets whether it is walking.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets the player it is following, or null when it stays home.</summary>
    public string? Follows { get; set; }

    /// <summary>Gets or sets how fond it has grown, up to 200.</summary>
    public int Affection { get; set; }

    /// <summary>Gets or sets whether it has been petted today.</summary>
    public bool Petted { get; set; }

    /// <summary>Gets or sets how many wild things a rabbit has nosed out today.</summary>
    public int Found { get; set; }

    /// <summary>Gets or sets the neighbors a parrot has greeted today.</summary>
    public HashSet<string> Greeted { get; set; } = [];

    /// <summary>Gets or sets the player whose ball a dog is out after, or null when none is thrown.</summary>
    public string? Fetching { get; set; }

    /// <summary>Gets or sets where the thrown ball lands, in tiles.</summary>
    public float BallX { get; set; }

    /// <summary>Gets or sets where the thrown ball lands, in tiles.</summary>
    public float BallY { get; set; }

    /// <summary>Gets or sets whether the dog has the ball in its mouth.</summary>
    public bool Carrying { get; set; }

    /// <summary>Gets or sets whether it has brought a ball back today.</summary>
    public bool Fetched { get; set; }

    /// <summary>Gets or sets how long it has been out after the ball.</summary>
    [JsonIgnore]
    public float Chased { get; set; }

    /// <summary>Gets or sets how long a rabbit has been out walking since its last find.</summary>
    [JsonIgnore]
    public float Sniffed { get; set; }

    /// <summary>Gets or sets the phase of the day it last set out for.</summary>
    [JsonIgnore]
    public DayPhase? Settled { get; set; }

    /// <summary>Gets or sets the seconds it has been making its way to its place for the phase.</summary>
    [JsonIgnore]
    public float Stalled { get; set; }

    /// <summary>Gets or sets the seconds until it can bite again.</summary>
    [JsonIgnore]
    public float Bite { get; set; }

    /// <summary>Gets or sets a value indicating whether it has had a favorite food today.</summary>
    public bool Treated { get; set; }

    /// <summary>Gets or sets the seconds left of eating what it was handed, which it stands still for.</summary>
    public float Munching { get; set; }

    /// <summary>Gets or sets the trick it is in the middle of.</summary>
    public PetTrick Trick { get; set; }

    /// <summary>Gets or sets the seconds left of the trick, which it stands still for.</summary>
    public float Performing { get; set; }

    /// <summary>Gets or sets whether it has done a trick today.</summary>
    public bool Showed { get; set; }
}
