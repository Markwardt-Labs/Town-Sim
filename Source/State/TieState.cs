namespace Markwardt.TownSim;

/// <summary>How two villagers stand with one another, as it has developed in this save.</summary>
internal sealed class TieState
{
    /// <summary>Gets or sets the first villager, who is the mentor of a mentoring and sorts before the second otherwise.</summary>
    public string A { get; set; } = "";

    /// <summary>Gets or sets the second villager.</summary>
    public string B { get; set; } = "";

    /// <summary>Gets or sets what they are to one another.</summary>
    public TieKind Kind { get; set; }

    /// <summary>Gets or sets how warm they are, from -100 (bitter) to 100 (inseparable).</summary>
    public int Strength { get; set; }

    /// <summary>Gets or sets the last day something happened between them, or zero.</summary>
    public int Touched { get; set; }

    /// <summary>Gets or sets the day they last made up after a falling out, or zero.</summary>
    public int Mended { get; set; }

    /// <summary>Tells whether the tie joins two villagers.</summary>
    /// <param name="one">One villager.</param>
    /// <param name="other">Another.</param>
    /// <returns>True when it is between them, whichever way round.</returns>
    public bool Joins(string one, string other)
        => (A == one && B == other) || (A == other && B == one);

    /// <summary>Gets the one of the pair who is not the villager asked about.</summary>
    /// <param name="villager">A villager of the pair.</param>
    /// <returns>The other, or empty when the villager is not in the pair.</returns>
    public string Other(string villager)
        => villager == A ? B : villager == B ? A : "";
}
