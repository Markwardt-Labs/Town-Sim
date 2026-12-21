namespace Markwardt.TownSim;

/// <summary>What it takes to set a rumor straight.</summary>
/// <param name="Speaker">The villager who must be told the truth, and who then puts it right.</param>
/// <param name="Item">The item that shows the truth, or empty for none.</param>
/// <param name="Count">How many of it.</param>
/// <param name="Words">What the speaker says once it is done.</param>
internal sealed record ClearInfo(string Speaker, string Item, int Count, string Words);
