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
        new() { Id = "spider_nest", Floors = "mine", Text = "The miners found webbing across the lower drifts, and something large moving in it.", Beasts = [new() { Kind = "spider", Count = 5, Champion = true }] },
        new() { Id = "glowcap_walls", Floors = "mine", Text = "Glowcaps have come up on the damp walls of the mine and lit the drifts green.", Weight = 1, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["glowcap"], Count = 5 }] },
        new() { Id = "copper_split", Floors = "mine", Text = "A wall of the mine has split along a seam of copper.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_copper"], Count = 7, Health = 3 }] },
        new() { Id = "urn_spirits", Floors = "barrow", Text = "The urns of the Sunken Barrow are rattling in their niches, and not from the draught.", Beasts = [new() { Kind = "urn_spirit", Count = 5 }] },
        new() { Id = "robbers_trenches", Floors = "barrow", Text = "Someone has been digging in the Sunken Barrow, and has left in a hurry.", Weight = 1, Spawns = [new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Count = 5 }] },
        new() { Id = "cold_crypt", Floors = "barrow", Text = "The Sunken Barrow is cold as a cellar today, and its builders walk the passages.", Weight = 1, Beasts = [new() { Kind = "ghost", Count = 3, Champion = true }] },
        new() { Id = "boiler_blow", Floors = "vault", Text = "A boiler has blown somewhere in the Undervault, and the sprites are loose.", Beasts = [new() { Kind = "boiler_sprite", Count = 5 }] },
        new() { Id = "sentry_round", Floors = "vault", Text = "The Undervault's brass sentries have started their rounds early.", Beasts = [new() { Kind = "brass_sentry", Count = 3, Champion = true }] },
        new() { Id = "beetle_hatch", Floors = "vault", Text = "Something in the Undervault has hatched a great many cog beetles at once.", Beasts = [new() { Kind = "cog_beetle", Count = 9 }] },
        new() { Id = "cog_glut", Floors = "vault", Text = "The Undervault has shaken loose a great many cogs, and left them in the walls.", Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_cogs"], Count = 6, Health = 5 }] },
    ];
}
