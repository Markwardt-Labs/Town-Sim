namespace Markwardt.TownSim;

/// <summary>How a class of weapon lands its blows.</summary>
internal enum WeaponShape
{
    /// <summary>A swing over an arc ahead.</summary>
    Arc,

    /// <summary>A thrust along a narrow line.</summary>
    Thrust,

    /// <summary>An overhead blow after a short windup, coming down on everything close around.</summary>
    Slam,

    /// <summary>Several quick strikes one after another.</summary>
    Flurry,

    /// <summary>A sweep all the way around.</summary>
    Spin,

    /// <summary>A long lash along a narrow line.</summary>
    Lash,

    /// <summary>Something loosed or cast that flies straight.</summary>
    Bolt,

    /// <summary>A bash, and a guard raised by holding.</summary>
    Guard,
}
