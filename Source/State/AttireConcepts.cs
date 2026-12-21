namespace Markwardt.TownSim;

/// <summary>Which attires an outfit, hairstyle, helmet or one of their options suits, as flags, since one piece often suits several.</summary>
[Flags]
internal enum AttireConcepts
{
    /// <summary>Suits none.</summary>
    None = 0,

    /// <summary>Suits the warm attire: light, short, airy.</summary>
    Warm = 1 << 0,

    /// <summary>Suits the cold attire: heavy, long, wrapped up.</summary>
    Cold = 1 << 1,

    /// <summary>Suits the combat attire: armour, practical and tied back.</summary>
    Combat = 1 << 2,

    /// <summary>Suits every attire.</summary>
    All = Warm | Cold | Combat,
}
