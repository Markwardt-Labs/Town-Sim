namespace Markwardt.TownSim;

/// <summary>What a player is busy doing.</summary>
internal enum PlayerActivity
{
    /// <summary>Free to move.</summary>
    Idle,

    /// <summary>Swinging a tool.</summary>
    Swinging,

    /// <summary>Waiting for a bite.</summary>
    Casting,

    /// <summary>Reeling a fish in.</summary>
    Reeling,

    /// <summary>In bed, waiting for the others.</summary>
    Sleeping,

    /// <summary>Knocked out, waiting to be helped up.</summary>
    Downed,

    /// <summary>Sitting in a hot pool, getting better by the minute.</summary>
    Soaking,

    /// <summary>Sitting on a bench, a chair or a blanket.</summary>
    Sitting,
}
