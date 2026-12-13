namespace Markwardt.TownSim;

/// <summary>The parts of an appearance that can be chosen, as flags, for saying which of them randomizing leaves as they are.</summary>
[Flags]
internal enum AppearancePart
{
    /// <summary>No part.</summary>
    None = 0,

    /// <summary>The body type.</summary>
    Body = 1 << 0,

    /// <summary>The skin tone.</summary>
    Skin = 1 << 1,

    /// <summary>The hairstyle.</summary>
    Hair = 1 << 2,

    /// <summary>The hair colour.</summary>
    HairColor = 1 << 3,

    /// <summary>The eye colour.</summary>
    Eyes = 1 << 4,

    /// <summary>The shape of the eyebrows.</summary>
    Brows = 1 << 5,

    /// <summary>The eyebrows' colour.</summary>
    BrowColor = 1 << 6,

    /// <summary>The facial hair.</summary>
    Beard = 1 << 7,

    /// <summary>The top.</summary>
    Top = 1 << 8,

    /// <summary>The top's colour.</summary>
    TopColor = 1 << 9,

    /// <summary>The bottom.</summary>
    Bottom = 1 << 10,

    /// <summary>The bottom's colour.</summary>
    BottomColor = 1 << 11,

    /// <summary>The shoes.</summary>
    Shoes = 1 << 12,

    /// <summary>The shoes' colour.</summary>
    ShoeColor = 1 << 13,

    /// <summary>The accessory.</summary>
    Accessory = 1 << 14,
}
