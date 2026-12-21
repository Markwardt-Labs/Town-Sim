namespace Markwardt.TownSim;

/// <summary>The set of colors that tell good from bad, for those who cannot tell them as most do.</summary>
internal enum ColorPalette
{
    /// <summary>Green for good, red for bad.</summary>
    Standard,

    /// <summary>Safe for weak green sight: blue and orange.</summary>
    Deuteranopia,

    /// <summary>Safe for weak red sight: blue and yellow.</summary>
    Protanopia,

    /// <summary>Safe for weak blue sight: teal and magenta.</summary>
    Tritanopia,
}
