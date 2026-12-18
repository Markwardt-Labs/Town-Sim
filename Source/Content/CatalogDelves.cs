namespace Markwardt.TownSim;

/// <summary>What the mine, the barrow and the Undervault may be like on a given day.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<DelveInfo> Delves { get; } =
    [
        new() { Id = "rich_seam", Floors = "mine", Text = "The miners say a rich seam of gold and iron has opened down the mine.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_gold", "ore_iron"], Count = 6, Health = 5 }] },
        new() { Id = "crystal_vein", Floors = "mine", Text = "Crystals have pushed up through the mine floors overnight.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_crystal"], Count = 5, Health = 5 }] },
        new() { Id = "bat_roost", Floors = "mine", Text = "The miners heard a great roost of bats stir in the mine.", Beasts = [new() { Kind = "bat", Count = 6, Champion = true }] },
        new() { Id = "slime_flood", Floors = "mine", Text = "Slime has seeped into the mine from above.", Beasts = [new() { Kind = "slime", Count = 8 }] },
        new() { Id = "restless_tombs", Floors = "barrow", Text = "The Sunken Barrow is restless today, and its dead walk in numbers.", Beasts = [new() { Kind = "mummy", Count = 4, Champion = true }] },
        new() { Id = "scarab_tide", Floors = "barrow", Text = "A tide of scarabs has come up through the Sunken Barrow.", Beasts = [new() { Kind = "scarab_swarm", Count = 6 }] },
        new() { Id = "tomb_gold", Floors = "barrow", Text = "The sands of the Sunken Barrow have shifted and bared veins of gold.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_gold"], Count = 4, Health = 5 }] },
        new() { Id = "overclocked", Floors = "vault", Text = "The Undervault ticks fast today, and its beetles run hot.", Beasts = [new() { Kind = "cog_beetle", Count = 6, Champion = true }] },
        new() { Id = "scrap_heap", Floors = "vault", Text = "The Undervault has shed scrap, and ore lies among the cogs.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_iron", "ore_crystal"], Count = 6, Health = 4 }] },
    ];
}
