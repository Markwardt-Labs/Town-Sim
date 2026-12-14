namespace Markwardt.TownSim;

/// <summary>The choices that make up an appearance, as flags, so that some can be kept while the rest are drawn again.</summary>
[Flags]
internal enum AppearancePart
{
    /// <summary>No choice.</summary>
    None = 0,

    /// <summary>The body type.</summary>
    Body = 1 << 0,

    /// <summary>The skin tone.</summary>
    Skin = 1 << 1,

    /// <summary>The hairstyle and the way it is worn.</summary>
    Hair = 1 << 2,

    /// <summary>The hair colour.</summary>
    HairColor = 1 << 3,

    /// <summary>The colour of what is worn in the hair.</summary>
    HairAccent = 1 << 4,

    /// <summary>The eye colour.</summary>
    Eyes = 1 << 5,

    /// <summary>The eyebrow shape.</summary>
    Brows = 1 << 6,

    /// <summary>The eyebrow colour.</summary>
    BrowColor = 1 << 7,

    /// <summary>The facial hair.</summary>
    Beard = 1 << 8,

    /// <summary>The outfit and the way it is worn.</summary>
    Outfit = 1 << 9,

    /// <summary>The outfit's first colour.</summary>
    OutfitColor = 1 << 10,

    /// <summary>The outfit's second colour.</summary>
    OutfitColor2 = 1 << 11,

    /// <summary>The outfit's third colour.</summary>
    OutfitColor3 = 1 << 12,
}
