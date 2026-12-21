namespace Markwardt.TownSim;

/// <summary>Whether a ferry or caravan is at its stop, and what to say about it.</summary>
/// <param name="Running">Whether it is at the stop and can be boarded now.</param>
/// <param name="Words">What the stop says about it.</param>
internal readonly record struct StopService(bool Running, string Words);
