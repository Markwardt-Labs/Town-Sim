namespace Markwardt.TownSim;

/// <summary>A short personal story of one villager, told in three scenes as the friendship with a player deepens, each answer in it carrying a small consequence.</summary>
internal sealed record ArcInfo
{
    /// <summary>Gets the identifier, the villager's followed by "_arc".</summary>
    public string Id => Villager + "_arc";

    /// <summary>Gets the villager whose story it is.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the name of the story.</summary>
    public required string Title { get; init; }

    /// <summary>Gets its scenes, in the order they are told.</summary>
    public required IReadOnlyList<ArcScene> Scenes { get; init; }

    /// <summary>Gets the wares the story can put on the villager's shelf, each at its price.</summary>
    public IReadOnlyList<ShopItem> Wares { get; init; } = [];
}

/// <summary>Questions asked of what a villager sells.</summary>
internal static class ArcInfoExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Gets everything a villager sells: their own stock and whatever their story has put on the shelf.</summary>
        /// <param name="world">The settlement, which keeps what the stories stocked.</param>
        /// <param name="villager">The villager.</param>
        /// <returns>The wares.</returns>
        public IReadOnlyList<ShopItem> Shelf(WorldFacts world, VillagerInfo villager)
            => catalog.Arcs.FirstOrDefault(arc => arc.Villager == villager.Id) is { } story
                ? [.. villager.Stock, .. story.Wares.Where(ware => world.Stocked.Contains($"{villager.Id}:{ware.Item}"))]
                : villager.Stock;
    }
}
