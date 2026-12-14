namespace Markwardt.TownSim;

/// <summary>Something a villager only says in one season.</summary>
/// <param name="Season">The season.</param>
/// <param name="Text">The words.</param>
internal sealed record SeasonLine(Season Season, string Text);
