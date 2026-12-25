namespace Markwardt.TownSim;

/// <summary>How far the sleeves of a top reach down the arm, when that is not the top's own.</summary>
internal enum SleeveCut
{
    /// <summary>As the top is cut.</summary>
    Own,

    /// <summary>No sleeves.</summary>
    None,

    /// <summary>Short sleeves.</summary>
    Short,

    /// <summary>Sleeves to the elbow.</summary>
    Elbow,

    /// <summary>Sleeves to the wrist.</summary>
    Long,

    /// <summary>Long sleeves rolled up above the elbow.</summary>
    Rolled,

    /// <summary>Long sleeves gathered into a cuff at the wrist.</summary>
    Cuffed,

    /// <summary>Short full sleeves gathered into a band above the elbow.</summary>
    Puffed,
}
