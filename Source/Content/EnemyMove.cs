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

    /// <summary>Rears up, then brings its weight down on everyone close by, within a ring shown on the ground.</summary>
    Slam,

    /// <summary>Calls others of another kind to its side, a few times in its life.</summary>
    Call,

    /// <summary>Marks patches of ground about the farmers, which burst a moment later.</summary>
    Rain,

    /// <summary>Looses a ring of shots all around.</summary>
    Ring,

    /// <summary>Sends a wave of bursts along a line, one after another.</summary>
    Surge,

    /// <summary>Raises a shield about itself that must be broken before it can be hurt.</summary>
    Ward,
}
