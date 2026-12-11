namespace Markwardt.TownSim;

/// <summary>An animal that lives with the players.</summary>
internal sealed class PetState
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind, as the catalog names it.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets its name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets the map it is on.</summary>
    public string Map { get; set; } = "settlement";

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
}
