namespace Markwardt.TownSim;

/// <summary>Something a shop sells only in some parts of the day.</summary>
/// <param name="Villager">The shopkeeper.</param>
/// <param name="Item">The item.</param>
/// <param name="Price">The price.</param>
/// <param name="Phases">The parts of the day it is sold in.</param>
internal sealed record TimedWare(string Villager, string Item, int Price, IReadOnlyList<DayPhase> Phases);
