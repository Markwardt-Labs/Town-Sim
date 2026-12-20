namespace Markwardt.TownSim;

/// <summary>Something a villager says only in one stretch of the clock.</summary>
/// <param name="Villager">The villager who says it.</param>
/// <param name="Window">The stretch of the clock.</param>
/// <param name="Text">The words.</param>
internal sealed record HourLine(string Villager, HourWindow Window, string Text);
