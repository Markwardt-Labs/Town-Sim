namespace Markwardt.TownSim;

/// <summary>A place a villager spends part of a phase of the day when the weather is fair.</summary>
/// <param name="Phase">The phase of the day.</param>
/// <param name="Place">The named place, which falls back to the plaza where the map has no such place.</param>
/// <param name="Activity">What they are doing there, in a few words.</param>
internal sealed record RoutineStop(DayPhase Phase, string Place, string Activity);
