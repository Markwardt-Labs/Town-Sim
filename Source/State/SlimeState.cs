namespace Markwardt.TownSim;

/// <summary>One slime kept in the hutch.</summary>
internal sealed class SlimeState
{
    /// <summary>Gets or sets the identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets its colour.</summary>
    public string Colour { get; set; } = "";

    /// <summary>Gets or sets the column it sits at in the settlement.</summary>
    public float X { get; set; }

    /// <summary>Gets or sets the row it sits at.</summary>
    public float Y { get; set; }

    /// <summary>Gets or sets whether it faces left.</summary>
    public bool FacingLeft { get; set; }

    /// <summary>Gets or sets whether it is hopping.</summary>
    public bool Moving { get; set; }

    /// <summary>Gets or sets whether it ate today.</summary>
    public bool Fed { get; set; } = true;

    /// <summary>Gets or sets whether it has something to collect.</summary>
    public bool Ready { get; set; }

    /// <summary>Gets or sets the fed days since it last had something.</summary>
    public int Days { get; set; }

    /// <summary>Gets or sets the seconds left of its current hop.</summary>
    public float StrollSeconds { get; set; }

    /// <summary>Gets or sets its way across, in tiles a second.</summary>
    public float DriftX { get; set; }

    /// <summary>Gets or sets its way down, in tiles a second.</summary>
    public float DriftY { get; set; }
}
