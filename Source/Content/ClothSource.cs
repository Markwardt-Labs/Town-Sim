namespace Markwardt.TownSim;

/// <summary>Where a piece of an outfit takes its colour from.</summary>
internal enum ClothSource
{
    /// <summary>The outfit's first colour, which a dye replaces.</summary>
    First,

    /// <summary>The outfit's second colour.</summary>
    Second,

    /// <summary>The outfit's third colour.</summary>
    Third,

    /// <summary>The first colour paled toward cream, for a lining or trim cut from the same cloth.</summary>
    Pale,

    /// <summary>Plain brown leather, for belts, boots and sandals that are not chosen.</summary>
    Leather,

    /// <summary>Undyed cream cloth.</summary>
    Cream,

    /// <summary>A dark charcoal, for soles and plain trousers.</summary>
    Dark,

    /// <summary>Polished steel, for armour.</summary>
    Steel,

    /// <summary>The first colour a step darker, or a step lighter where it is too dark to darken, for seams and quilting in the same cloth.</summary>
    Stitch,
}
