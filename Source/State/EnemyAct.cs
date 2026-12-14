namespace Markwardt.TownSim;

/// <summary>Where an enemy is in a move of its own.</summary>
internal enum EnemyAct
{
    /// <summary>No move under way.</summary>
    None,

    /// <summary>Gathering itself, which a blow breaks off.</summary>
    Winding,

    /// <summary>Running or leaping in the direction it chose.</summary>
    Charging,

    /// <summary>Stunned after running into something, hurting nobody.</summary>
    Dazed,
}
