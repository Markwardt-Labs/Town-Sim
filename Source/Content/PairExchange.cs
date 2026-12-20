namespace Markwardt.TownSim;

/// <summary>Two lines that two villagers trade, one answering the other.</summary>
/// <param name="Starter">The villager who speaks first.</param>
/// <param name="Opening">What they say.</param>
/// <param name="Reply">What the other answers.</param>
internal sealed record PairExchange(string Starter, string Opening, string Reply);
