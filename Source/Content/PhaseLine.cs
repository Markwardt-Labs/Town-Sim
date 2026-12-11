namespace Markwardt.TownSim;

/// <summary>A greeting a villager only says in one phase of the day.</summary>
/// <param name="Phase">The phase of the day.</param>
/// <param name="Text">The words.</param>
internal sealed record PhaseLine(DayPhase Phase, string Text);
