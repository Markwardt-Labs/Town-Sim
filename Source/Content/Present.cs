namespace Markwardt.TownSim;

/// <summary>Something a villager hands a friend.</summary>
/// <param name="Item">The item.</param>
/// <param name="Count">How many.</param>
internal sealed record Present(string Item, int Count);
