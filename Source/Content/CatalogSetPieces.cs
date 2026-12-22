namespace Markwardt.TownSim;

/// <summary>The small themed sights laid on the floors of the mine, the barrow, the Undervault and the sea cave.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<LandmarkInfo>> SetPieces { get; } = new Dictionary<string, IReadOnlyList<LandmarkInfo>>
    {
        ["mine"] =
        [
            new() { Name = "miners_camp", Layout = ["bcb", "t.w"], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('c', ObjectKind.Scenery, "crate", 1), ('t', ObjectKind.Scenery, "torch", 1), ('w', ObjectKind.Scenery, "driftwood", 1)) },
            new() { Name = "tool_cache", Layout = ["rr.", "cbr"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('c', ObjectKind.Scenery, "crate", 1), ('b', ObjectKind.Scenery, "barrel", 1)) },
            new() { Name = "collapsed_shaft", Layout = ["rrr", "roo", "r.r"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('o', ObjectKind.Ore, "ore_copper", 3)) },
            new() { Name = "fallen_timbers", Layout = ["wws", "s.w"], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1), ('s', ObjectKind.Stump, "stump", 3)) },
            new() { Name = "mushroom_ring", Layout = [".mm..", "m..m.", "m.g.m", ".m.m."], Legend = Parts(('m', ObjectKind.Forage, "wild_mushroom", 1), ('g', ObjectKind.Forage, "glowcap", 1)) },
        ],
        ["mine_deep"] =
        [
            new() { Name = "gold_pocket", Layout = ["rrr", "rgg", "r.."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('g', ObjectKind.Ore, "ore_gold", 5)) },
        ],
        ["mine_grotto"] =
        [
            new() { Name = "glowcap_garden", Layout = ["gmg", "mgm"], Legend = Parts(('g', ObjectKind.Forage, "glowcap", 1), ('m', ObjectKind.Forage, "wild_mushroom", 1)) },
        ],
        ["mine_fossil"] =
        [
            new() { Name = "fossil_bed", Layout = ["bd.", "dbd"], Legend = Parts(('b', ObjectKind.Scenery, "desert_bones", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
        ],
        ["mine_crystal"] =
        [
            new() { Name = "crystal_cluster", Layout = ["rcr", "ccc", ".c."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('c', ObjectKind.Ore, "ore_crystal", 5)) },
        ],
        ["mine_clockwork"] =
        [
            new() { Name = "mine_scrapyard", Layout = ["gpu", "uog"], Legend = Parts(('g', ObjectKind.Scenery, "gear_pile", 1), ('p', ObjectKind.Scenery, "pipe_stack", 1), ('u', ObjectKind.Urn, "salvage", 1), ('o', ObjectKind.Ore, "ore_cogs", 5)) },
        ],
        ["mine_embers"] =
        [
            new() { Name = "ember_seam", Layout = ["rrr", "rso", "r.."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('s', ObjectKind.Ore, "ore_sulphur", 4), ('o', ObjectKind.Ore, "ore_obsidian", 5)) },
        ],
        ["mine_rime"] =
        [
            new() { Name = "frost_seam", Layout = ["rfr", "ff.", "rf."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('f', ObjectKind.Ore, "ore_frost", 5)) },
        ],
        ["mine_abyss"] =
        [
            new() { Name = "black_cairn", Layout = ["rrr", "rmr", "r.r"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('m', ObjectKind.Ore, "ore_mythril", 8)) },
        ],
        ["barrow"] =
        [
            new() { Name = "sarcophagus_alcove", Layout = ["bsb", "u.u"], Legend = Parts(('b', ObjectKind.Scenery, "brazier", 1), ('s', ObjectKind.Scenery, "sarcophagus", 1), ('u', ObjectKind.Urn, "urn", 1)) },
            new() { Name = "bone_litter", Layout = ["b.d", ".bb"], Legend = Parts(('b', ObjectKind.Scenery, "desert_bones", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "robbers_dig", Layout = ["dd.", "rdb"], Legend = Parts(('d', ObjectKind.DigSpot, "dig_spot", 1), ('r', ObjectKind.Rock, "rock", 3), ('b', ObjectKind.Scenery, "desert_bones", 1)) },
            new() { Name = "urn_hoard", Layout = ["uuu", "u.u"], Legend = Parts(('u', ObjectKind.Urn, "urn", 1)) },
            new() { Name = "burial_row", Layout = ["s.s.s", ".....", "b...b"], Legend = Parts(('s', ObjectKind.Scenery, "sarcophagus", 1), ('b', ObjectKind.Scenery, "brazier", 1)) },
        ],
        ["vault"] =
        [
            new() { Name = "rusted_cog_pile", Layout = ["gog", "pg."], Legend = Parts(('g', ObjectKind.Scenery, "gear_pile", 1), ('o', ObjectKind.Ore, "ore_cogs", 5), ('p', ObjectKind.Scenery, "pipe_stack", 1)) },
            new() { Name = "wrecked_automatons", Layout = ["a.a", ".p."], Legend = Parts(('a', ObjectKind.Scenery, "broken_automaton", 1), ('p', ObjectKind.Scenery, "pipe_stack", 1)) },
            new() { Name = "salvage_stack", Layout = ["uuu", "upu"], Legend = Parts(('u', ObjectKind.Urn, "salvage", 1), ('p', ObjectKind.Scenery, "pipe_stack", 1)) },
            new() { Name = "lamp_alcove", Layout = ["b.b", ".g."], Legend = Parts(('b', ObjectKind.Scenery, "aether_brazier", 1), ('g', ObjectKind.Scenery, "gear_pile", 1)) },
            new() { Name = "tinkers_corner", Layout = ["tc", "pg"], Legend = Parts(('t', ObjectKind.Scenery, "table", 1), ('c', ObjectKind.Scenery, "chair", 1), ('p', ObjectKind.Scenery, "pipe_stack", 1), ('g', ObjectKind.Scenery, "gear_pile", 1)) },
            new() { Name = "crystal_battery", Layout = ["bcb", "c.c"], Legend = Parts(('b', ObjectKind.Scenery, "aether_brazier", 1), ('c', ObjectKind.Ore, "ore_crystal", 5)) },
        ],
        ["seacave"] =
        [
            new() { Name = "tide_worn_altar", Layout = ["fsf", "crc"], Legend = Parts(('f', ObjectKind.Scenery, "coral_fan", 1), ('c', ObjectKind.Scenery, "coral_gold", 1), ('s', ObjectKind.Forage, "sea_glass", 1), ('r', ObjectKind.Rock, "rock", 3)) },
            new() { Name = "drowned_cache", Layout = ["bc", "cd"], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('c', ObjectKind.Scenery, "crate", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "wreck_timbers", Layout = ["wwb", "d.w"], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1), ('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "coral_garden", Layout = ["fcf", "g.c"], Legend = Parts(('f', ObjectKind.Scenery, "coral_fan", 1), ('c', ObjectKind.Scenery, "coral_red", 1), ('g', ObjectKind.Scenery, "giant_clam", 1)) },
            new() { Name = "lodestone_spire", Layout = ["rr.", "rll"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('l', ObjectKind.Ore, "ore_lodestone", 5)) },
            new() { Name = "limpet_shelf", Layout = ["llk", "rkl"], Legend = Parts(('l', ObjectKind.Forage, "limpet", 1), ('k', ObjectKind.Forage, "kelp", 1), ('r', ObjectKind.Rock, "rock", 3)) },
        ],
    };
}
