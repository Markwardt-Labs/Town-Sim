namespace Markwardt.TownSim;

/// <summary>What a kind of enemy does besides walking up and touching.</summary>
internal enum EnemyMove
{
    /// <summary>Nothing but walking up.</summary>
    None,

    /// <summary>Paws the ground, runs a long way in a straight line, and is left dazed by whatever stops it.</summary>
    Charge,

    /// <summary>Crouches, then leaps a short way.</summary>
    Pounce,

    /// <summary>Draws back, then spits something that flies straight.</summary>
    Spit,
}
