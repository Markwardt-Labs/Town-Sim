namespace Markwardt.TownSim;

/// <summary>More rooms for the floors of the mine, the barrow and the Undervault: nests, kennels, treasure rooms and the puzzles.</summary>
internal sealed partial class Catalog
{
    private List<FloorEventInfo> WorldFloorEvents()
        =>
        [
            new() { Id = "borer_tunnel", Floors = "mine", From = 3, To = 12, Sight = "a fresh tunnel runs through the rock, and something is still in it", Spawns = [Spawn(ObjectKind.Ore, 4, 4, "ore_iron", "ore_copper")], Beasts = [Beast("rock_borer", 3)] },
            new() { Id = "moth_swarm", Floors = "mine", From = 6, To = 19, Sight = "pale moths hang in the lamplight by the dozen", Beasts = [Beast("lamp_moth", 6)] },
            new() { Id = "weaver_web", Floors = "mine", From = 6, To = 19, Sight = "silk like glass is strung across the drift, and something sits in the middle", Spawns = [Spawn(ObjectKind.Ore, 4, 5, "ore_crystal")], Beasts = [Beast("crystal_weaver", 2, true)] },
            new() { Id = "tallow_pool", Floors = "mine", From = 3, To = 19, Sight = "a pool of waxy slime, and a chest on its far bank", Chests = 1, Sleeping = true, Beasts = [Beast("tallow_slime", 4)] },
            new() { Id = "bone_gallery", Floors = "mine", From = 4, To = 19, Sight = "a gallery of old bones, some of them throwing things", Beasts = [Beast("bone_lobber", 4)] },
            new() { Id = "spore_nursery", Floors = "mine", From = 4, To = 19, Sight = "a nursery of spore stalks, and the mother tending them", Spawns = [Spawn(ObjectKind.Forage, 5, 1, "glowcap", "wild_mushroom")], Beasts = [Beast("spore_mother", 1), Beast("sporeling", 3)] },
            new() { Id = "lode_vein_guard", Floors = "mine", From = 13, To = 29, Sight = "a golem of ore stands before a bright vein", Spawns = [Spawn(ObjectKind.Ore, 5, 5, "ore_gold", "ore_crystal")], Beasts = [Beast("lode_golem", 1, true)] },
            new() { Id = "puzzle_three_flames", Floors = "mine", From = 3, To = 19, Weight = 3, Sight = "three braziers stand cold before a stele", Puzzle = "three_flames" },
            new() { Id = "puzzle_four_lamps", Floors = "mine", From = 8, To = 19, Weight = 2, Sight = "four lamps stand unlit around a carved wall", Puzzle = "four_lamps" },
            new() { Id = "imp_forge", Floors = "mine", From = 20, To = 29, Hazard = "heat", Sight = "imps are tending a forge that has no fuel", Spawns = [Spawn(ObjectKind.Ore, 3, 4, "ore_iron")], Beasts = [Beast("ember_imp", 4)] },
            new() { Id = "basalt_charge", Floors = "mine", From = 20, To = 29, Hazard = "heat", Sight = "a chest on a black shelf, and basalt rams in the way", Chests = 1, Sleeping = true, Beasts = [Beast("basalt_ram", 2)] },
            new() { Id = "puzzle_heat_vents", Floors = "mine", From = 20, To = 29, Hazard = "heat", Weight = 3, Sight = "three statues stand in a ring on the hot rock", Puzzle = "heat_vents" },
            new() { Id = "wight_hall", Floors = "mine", From = 30, To = 39, Hazard = "cold", Sight = "wights of frost walk a hall of ice", Beasts = [Beast("rime_wight", 3)] },
            new() { Id = "frozen_camp", Floors = "mine", From = 30, To = 39, Hazard = "cold", Weight = 1, Sight = "a camp frozen where it stood, its pack still open", Fixture = "hermit_pack" },
            new() { Id = "puzzle_frost_wheels", Floors = "mine", From = 30, To = 39, Hazard = "cold", Weight = 3, Sight = "three wheels of ice stand before a frozen door", Puzzle = "frost_wheels" },
            new() { Id = "prospectors_grave", Floors = "mine", From = 40, To = 99, Hazard = "dark", Sight = "prospectors who never left stir in the dark", Beasts = [Beast("lost_prospector", 3)] },
            new() { Id = "hound_run", Floors = "mine", From = 40, To = 99, Hazard = "dark", Sight = "something fast runs the edge of the lamplight", Spawns = [Spawn(ObjectKind.Ore, 3, 5, "ore_crystal")], Beasts = [Beast("gloom_hound", 4, true)] },
            new() { Id = "puzzle_dark_choir", Floors = "mine", From = 40, To = 99, Hazard = "dark", Weight = 3, Sight = "four braziers stand in the black before a stele", Puzzle = "dark_choir" },
            new() { Id = "sentinel_hall", Floors = "barrow", From = 3, To = 9, Sight = "two stone sentinels guard a hall of niches", Chests = 1, Sleeping = true, Beasts = [Beast("tomb_sentinel", 2, true)] },
            new() { Id = "mite_nest", Floors = "barrow", From = 2, To = 9, Sight = "the sand is moving, and not with the wind", Beasts = [Beast("grave_mite", 8)] },
            new() { Id = "puzzle_tomb_seals", Floors = "barrow", From = 3, To = 9, Weight = 3, Sight = "three seals stand cold before a burial niche", Puzzle = "tomb_seals" },
            new() { Id = "puzzle_scribes_wheels", Floors = "barrow", From = 4, To = 9, Weight = 2, Sight = "four wheels stand in a row under a scribe's carving", Puzzle = "scribes_wheels" },
            new() { Id = "warden_post", Floors = "vault", From = 3, To = 9, Sight = "wardens stand at their post with the beetles at their feet", Beasts = [Beast("vault_warden", 2, true)] },
            new() { Id = "hound_kennel", Floors = "vault", From = 3, To = 9, Sight = "a kennel of brass hounds, and their leads cut", Beasts = [Beast("cog_hound", 5)] },
            new() { Id = "flooded_cistern", Floors = "vault", From = 4, To = 9, Sight = "a flooded cistern, and a chest at the bottom of the stair", Chests = 1, Sleeping = true, Beasts = [Beast("brine_lurker", 2)] },
            new() { Id = "puzzle_vault_valves", Floors = "vault", From = 4, To = 9, Weight = 3, Sight = "four valves stand in a bank before a sealed door", Puzzle = "vault_valves" },
            new() { Id = "puzzle_gear_lamps", Floors = "vault", From = 3, To = 9, Weight = 2, Sight = "three gear lamps stand dark before a carved plate", Puzzle = "gear_lamps" },
        ];
}
