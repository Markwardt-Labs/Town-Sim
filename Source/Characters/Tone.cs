namespace Markwardt.TownSim;

/// <summary>Which tone of a material's ramp a painted pixel takes.</summary>
internal enum Tone : sbyte
{
    /// <summary>Chosen from the pixel's place in its shape: lit on the top and left edges, shaded on the bottom and right.</summary>
    Auto = -1,

    /// <summary>The shaded tone.</summary>
    Dark,

    /// <summary>The base tone.</summary>
    Mid,

    /// <summary>The lit tone.</summary>
    Light,

    /// <summary>The outline colour.</summary>
    Line,
}
