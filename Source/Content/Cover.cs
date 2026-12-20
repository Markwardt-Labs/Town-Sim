namespace Markwardt.TownSim;

/// <summary>How well a place keeps off the weather.</summary>
internal enum Cover
{
    /// <summary>Under the sky, so only for a fair day.</summary>
    Open,

    /// <summary>Under a roof or an awning, so fit for rain but not for a storm or snow.</summary>
    Roofed,

    /// <summary>Indoors, so fit for any weather.</summary>
    Indoors,
}
