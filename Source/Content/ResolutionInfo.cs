namespace Markwardt.TownSim;

/// <summary>One way of settling a quarrel, and how it leaves the two.</summary>
/// <param name="Id">The identifier within its dispute.</param>
/// <param name="Label">What the player says or does, in a few words.</param>
/// <param name="Words">What the villagers say once it is done.</param>
/// <param name="Delta">How much warmer it leaves the pair.</param>
/// <param name="Favors">The villager it favors, who grows fonder of the player, or empty for neither.</param>
/// <param name="Item">The item it takes from the player's pack, or empty for none.</param>
/// <param name="Becomes">What the two are to one another afterwards, or null for no change.</param>
internal sealed record ResolutionInfo(string Id, string Label, string Words, int Delta, string? Favors, string? Item, TieKind? Becomes);
