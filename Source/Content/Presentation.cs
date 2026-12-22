namespace Markwardt.TownSim;

/// <summary>Which body types a piece of the wardrobe is for, where the wardrobe keeps to what suits the body.</summary>
[Flags]
internal enum Presentation
{
    /// <summary>For no body type.</summary>
    None = 0,

    /// <summary>For masculine bodies.</summary>
    Masculine = 1,

    /// <summary>For feminine bodies.</summary>
    Feminine = 2,

    /// <summary>For either body type.</summary>
    Both = Masculine | Feminine,
}
