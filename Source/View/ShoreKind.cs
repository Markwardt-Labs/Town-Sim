namespace Markwardt.TownSim;

/// <summary>What the bank of a pool, or the edge of a sheet lying on the ground, is made of.</summary>
internal enum ShoreKind
{
    /// <summary>A rim of wet earth with foam along it.</summary>
    Earth,

    /// <summary>A rim of ice.</summary>
    Frozen,

    /// <summary>Broken rock round a pool in the mine.</summary>
    Rock,

    /// <summary>The darker, bluer rock of the deep floors.</summary>
    DeepRock,

    /// <summary>The grey stones round a mountain spring.</summary>
    Spring,

    /// <summary>The pale stones round a bathing pool.</summary>
    Bath,

    /// <summary>The stones round a bathing pool with snow on them.</summary>
    SnowBath,

    /// <summary>The black crust round lava.</summary>
    Lava,

    /// <summary>The ledge of a drop into deep water.</summary>
    Deep,

    /// <summary>The lip of snow round a sheet of ice.</summary>
    Floe,

    /// <summary>The melting edge of the snow round thawed stone.</summary>
    Thaw,
}
