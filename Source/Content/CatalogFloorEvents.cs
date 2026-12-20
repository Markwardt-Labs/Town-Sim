namespace Markwardt.TownSim;

/// <summary>The rooms and conditions single dungeon floors may have for a day, by kind of dungeon, depth and hazard.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<FloorEventInfo> FloorEvents { get; private set; } = [];

    private HappeningBeast Beast(string kind, int count, bool champion = false)
        => new() { Kind = kind, Count = count, Champion = champion };

    private HappeningSpawn Spawn(ObjectKind kind, int count, int health, params string[] items)
        => new() { Kind = kind, Items = items, Count = count, Health = health };

    private List<FloorEventInfo> BuildFloorEvents()
        =>
        [
            new() { Id = "vein_cluster", Floors = "mine", From = 2, To = 19, Weight = 3, Sight = "a cluster of gold and iron glints in the wall", Spawns = [Spawn(ObjectKind.Ore, 5, 4, "ore_gold", "ore_iron")] },
            new() { Id = "gem_pocket", Floors = "mine", From = 8, To = 99, Sight = "a pocket of crystal, and a chest at its foot", Chests = 1, Spawns = [Spawn(ObjectKind.Ore, 4, 5, "ore_crystal")] },
            new() { Id = "fungal_garden", Floors = "mine", From = 2, To = 30, Weight = 3, Sight = "a garden of glowcaps, and things that tend it", Spawns = [Spawn(ObjectKind.Forage, 6, 1, "glowcap", "wild_mushroom")], Beasts = [Beast("sporeling", 3)] },
            new() { Id = "guarded_cache", Floors = "mine", From = 4, To = 99, Sight = "a chest, and something sleeping beside it", Chests = 1, Sleeping = true, Beasts = [Beast("skeleton", 2), Beast("plated_skeleton", 1)] },
            new() { Id = "trap_gauntlet", Floors = "mine", From = 3, To = 99, Sight = "two chests at the end of a floor laid thick with traps", Chests = 2, Traps = 6 },
            new() { Id = "lantern_rest", Floors = "mine", From = 5, To = 99, Weight = 3, Sight = "a lantern burns in an alcove", Fixture = "lantern_alcove" },
            new() { Id = "hermit_camp", Floors = "mine", From = 6, To = 99, Weight = 1, Sight = "a hermit has pitched a pack in a side passage", Fixture = "hermit_pack" },
            new() { Id = "idle_shrine", Floors = "mine", From = 8, To = 99, Weight = 1, Sight = "a small shrine stands in the rock", Fixture = "cursed_shrine", Beasts = [Beast("shade", 3)] },
            new() { Id = "miners_ghost", Floors = "mine", From = 4, To = 12, Weight = 1, Sight = "a miner who never left stands at the wall", Fixture = "ghost_miner", Carries = "miner_1" },
            new() { Id = "miners_ghost_deep", Floors = "mine", From = 13, To = 29, Weight = 1, Sight = "a miner who never left stands at the wall", Fixture = "ghost_miner", Carries = "miner_2" },
            new() { Id = "miners_ghost_far", Floors = "mine", From = 30, To = 99, Weight = 1, Sight = "a miner who never left stands at the wall", Fixture = "ghost_miner", Carries = "miner_3" },
            new() { Id = "mine_carving", Floors = "mine", From = 2, To = 19, Weight = 2, Sight = "words are cut into the rock", Fixture = "stele", Carries = "mine_stele_1|mine_stele_2|mine_stele_3|mine_stele_4|mine_stele_5" },
            new() { Id = "elite_patrol", Floors = "mine", From = 6, To = 19, Weight = 2, Sight = "armored dead and quick wings patrol the floor", Beasts = [Beast("plated_skeleton", 2), Beast("razor_bat", 3)] },
            new() { Id = "powder_bloom", Floors = "mine", From = 3, To = 19, Sight = "pale slimes swollen with powder drift through the drifts", Beasts = [Beast("powder_slime", 4)] },
            new() { Id = "lichen_den", Floors = "mine", From = 5, To = 19, Sight = "silk hangs from the roof, and something mends in it", Spawns = [Spawn(ObjectKind.Forage, 3, 1, "glowcap")], Beasts = [Beast("lichen_spider", 3)] },
            new() { Id = "slag_run", Floors = "mine", From = 20, To = 29, Weight = 3, Hazard = "heat", Sight = "slag rams run the glowing floor", Spawns = [Spawn(ObjectKind.Ore, 4, 4, "ore_iron")], Beasts = [Beast("slag_ram", 3)] },
            new() { Id = "cinder_cache", Floors = "mine", From = 20, To = 29, Weight = 2, Hazard = "heat", Sight = "two chests glow in the heat, with rams asleep around them", Chests = 2, Sleeping = true, Beasts = [Beast("slag_ram", 2)] },
            new() { Id = "ember_stele", Floors = "mine", From = 20, To = 29, Weight = 1, Hazard = "heat", Sight = "words are cut into the hot rock", Fixture = "stele", Carries = "heat_stele_1|heat_stele_2|heat_stele_3" },
            new() { Id = "rime_hunt", Floors = "mine", From = 30, To = 39, Weight = 3, Hazard = "cold", Sight = "pale stalkers move across the frost", Beasts = [Beast("rime_stalker", 3)] },
            new() { Id = "frozen_cache", Floors = "mine", From = 30, To = 39, Weight = 2, Hazard = "cold", Sight = "two chests under the ice, and a stalker curled at each", Chests = 2, Sleeping = true, Beasts = [Beast("rime_stalker", 2)] },
            new() { Id = "frost_stele", Floors = "mine", From = 30, To = 39, Weight = 1, Hazard = "cold", Sight = "words are cut into the ice", Fixture = "stele", Carries = "cold_stele_1|cold_stele_2|cold_stele_3" },
            new() { Id = "gloom_hollow", Floors = "mine", From = 40, To = 99, Weight = 3, Hazard = "dark", Sight = "shades gather where the lamp does not reach", Spawns = [Spawn(ObjectKind.Ore, 4, 5, "ore_crystal")], Beasts = [Beast("gloom_shade", 3)] },
            new() { Id = "pearl_deep", Floors = "mine", From = 40, To = 99, Weight = 2, Hazard = "dark", Sight = "a chest in the black, and a shade that does not sleep deeply", Chests = 1, Sleeping = true, Beasts = [Beast("gloom_shade", 2, true)] },
            new() { Id = "dark_stele", Floors = "mine", From = 40, To = 99, Weight = 1, Hazard = "dark", Sight = "words are cut into the black stone", Fixture = "stele", Carries = "dark_stele_1|dark_stele_2|dark_stele_3" },
            new() { Id = "gilded_hoard", Floors = "barrow", From = 3, To = 9, Weight = 2, Sight = "gilt chests, trapped, and a gilded dead keeping them", Chests = 2, Traps = 3, Sleeping = true, Beasts = [Beast("gilded_mummy", 1)] },
            new() { Id = "bone_pit", Floors = "barrow", From = 2, To = 9, Weight = 3, Sight = "a pit of old bones has been turned over", Spawns = [Spawn(ObjectKind.DigSpot, 4, 1, "dig_spot")] },
            new() { Id = "scribe_niche", Floors = "barrow", From = 3, To = 9, Weight = 1, Sight = "a scribe sits in a niche, still writing", Fixture = "tomb_scribe", Carries = "scribe_1|scribe_2|scribe_3" },
            new() { Id = "urn_hall", Floors = "barrow", From = 4, To = 9, Sight = "a hall of urns, and spirits that will not stay in them", Beasts = [Beast("canopic_spirit", 3)] },
            new() { Id = "scarab_bloom", Floors = "barrow", From = 2, To = 9, Weight = 2, Sight = "swollen scarabs crawl the sand", Beasts = [Beast("bloat_scarab", 4)] },
            new() { Id = "tomb_shrine", Floors = "barrow", From = 5, To = 9, Weight = 1, Sight = "a small shrine, untouched among the dead", Fixture = "cursed_shrine", Beasts = [Beast("mummy", 3)] },
            new() { Id = "barrow_carving", Floors = "barrow", From = 2, To = 9, Weight = 2, Sight = "words are cut into the tomb wall", Fixture = "stele", Carries = "barrow_stele_1|barrow_stele_2|barrow_stele_3|barrow_stele_4|barrow_stele_5" },
            new() { Id = "tomb_lantern", Floors = "barrow", From = 3, To = 9, Weight = 2, Sight = "a lantern burns in a burial niche", Fixture = "lantern_alcove" },
            new() { Id = "archive_cell", Floors = "vault", From = 3, To = 9, Weight = 1, Sight = "an archivist sits among the shelves", Fixture = "vault_archivist", Carries = "archivist_1|archivist_2" },
            new() { Id = "pressure_trap", Floors = "vault", From = 2, To = 9, Weight = 2, Sight = "a chest on a floor of pressure plates, and sprites near the boilers", Chests = 1, Traps = 5, Beasts = [Beast("overpressure_sprite", 2)] },
            new() { Id = "hardened_guard", Floors = "vault", From = 4, To = 9, Sight = "a chest, and a hardened sentry standing over it", Chests = 1, Sleeping = true, Beasts = [Beast("hardened_sentry", 2)] },
            new() { Id = "vault_carving", Floors = "vault", From = 2, To = 9, Weight = 2, Sight = "words are cut into the brass", Fixture = "stele", Carries = "vault_stele_1|vault_stele_2|vault_stele_3|vault_stele_4|vault_stele_5" },
            new() { Id = "vault_camp", Floors = "vault", From = 4, To = 9, Weight = 1, Sight = "a hermit has pitched a pack among the cogs", Fixture = "hermit_pack" },
            new() { Id = "spark_cache", Floors = "vault", From = 3, To = 9, Sight = "cogs spill from a split wall, and a chest sits among them", Chests = 1, Spawns = [Spawn(ObjectKind.Ore, 4, 5, "ore_cogs")] },
        ];
}
