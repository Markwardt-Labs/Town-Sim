namespace Markwardt.TownSim;

/// <summary>What a floor trap is doing.</summary>
internal enum TrapPhase
{
    /// <summary>Lying flat and harmless.</summary>
    Resting,

    /// <summary>About to spring, still harmless.</summary>
    Warning,

    /// <summary>Up, hurting whoever stands on it.</summary>
    Sprung,
}
