namespace Markwardt.TownSim;

/// <summary>One farm animal.</summary>
internal sealed class AnimalState : IPlaced
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "";

    /// <summary>Gets or sets its given name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Gets or sets the column it stands at in the settlement.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the row it stands at.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets where it is: out in the yard on the settlement, or inside its coop or barn.</summary>
    public string Map { get; set; } = "overworld";

    /// <summary>Gets or sets whether it faces left.</summary>
    public bool FacingLeft { get; set; }

    /// <summary>Gets or sets whether it is walking.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets how fond it is of the farmers, up to 200.</summary>
    public int Affection { get; set; }

    /// <summary>Gets or sets whether someone has petted it today.</summary>
    public bool Petted { get; set; }

    /// <summary>Gets or sets whether it ate today.</summary>
    public bool Fed { get; set; } = true;

    /// <summary>Gets or sets whether it has something to collect.</summary>
    public bool Ready { get; set; }

    /// <summary>Gets or sets the fed days since it last had something.</summary>
    public int Days { get; set; }

    /// <summary>Gets or sets the seconds left of its current stroll.</summary>
    public float StrollSeconds { get; set; }

    /// <summary>Gets or sets its stroll across, in tiles a second.</summary>
    public float DriftX { get; set; }

    /// <summary>Gets or sets its stroll down, in tiles a second.</summary>
    public float DriftY { get; set; }

    /// <summary>Gets or sets a value indicating whether it has had a favorite food today.</summary>
    public bool Treated { get; set; }

    /// <summary>Gets or sets the seconds left of eating what it was handed, which it stands still for.</summary>
    public float Munching { get; set; }

    /// <summary>Gets or sets whether a young one is on the way, to be there in the morning.</summary>
    public bool Expecting { get; set; }

    /// <summary>Gets or sets the day it was born on the farm; 0 for one that was bought.</summary>
    public int Born { get; set; }

    /// <summary>Gets or sets the number that picks its coat in place of its own, handed down from the one it takes after.</summary>
    public int? Look { get; set; }

    /// <summary>Gets or sets whether it has the rare golden coat, and gives finer goods for it.</summary>
    public bool Golden { get; set; }

    /// <summary>Tells whether it is still little, and gives nothing yet.</summary>
    /// <param name="day">Today.</param>
    /// <returns>Whether it was born too lately to be grown.</returns>
    public bool IsYoung(int day)
        => Born > 0 && day - Born < 5;
}
