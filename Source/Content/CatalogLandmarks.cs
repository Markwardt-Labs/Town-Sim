namespace Markwardt.TownSim;

/// <summary>The small sights laid in the wild country round each place of the overworld and the isles.</summary>
internal sealed partial class Catalog
{
    private static Dictionary<char, LandmarkPart> Parts(params (char Key, ObjectKind Kind, string Item, int Health)[] parts)
        => parts.ToDictionary(part => part.Key, part => new LandmarkPart { Kind = part.Kind, Item = part.Item, Health = part.Health });

    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<LandmarkInfo>> Landmarks { get; } = new Dictionary<string, IReadOnlyList<LandmarkInfo>>
    {
        ["settlement"] =
        [
            new()
            {
                Name = "standing_stones",
                Count = 3,
                Layout = [".r..r.", "r.d..r", "..r.r."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new()
            {
                Name = "berry_thicket",
                Count = 3,
                Layout = ["..b..b...", "b...f..b.", ".b.......", "....b.b.."],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Bush, Item = "bush", Health = 4 }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "blackberry" } },
            },
            new()
            {
                Name = "wildflower_meadow",
                Count = 2,
                Layout = ["d..f", "....", ".d.."],
                Legend = new Dictionary<char, LandmarkPart> { ['d'] = new() { Kind = ObjectKind.Forage, Item = "daffodil" }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
            new() { Name = "old_well", Count = 2, Layout = [".rr.", "r.dr", "r..r", ".r.."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "fallen_giant", Count = 2, Layout = ["wwwb.", "sm.m."], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1), ('b', ObjectKind.Bush, "bush", 4), ('s', ObjectKind.Stump, "stump", 3), ('m', ObjectKind.Forage, "wild_mushroom", 1)) },
            new() { Name = "hazel_grove", Count = 2, Layout = ["t........", "..h....t.", "......h..", "..t......"], Legend = Parts(('t', ObjectKind.Tree, "tree_oak", 6), ('h', ObjectKind.Forage, "hazelnut", 1)) },
            new() { Name = "bramble_hideaway", Count = 2, Layout = [".b..b...", "b...r.b.", "..b.....", "....b.b."], Legend = Parts(('b', ObjectKind.Bush, "bush", 4), ('r', ObjectKind.Forage, "rosehip", 1)) },
        ],
        ["forest"] =
        [
            new()
            {
                Name = "toadstool_ring",
                Count = 3,
                Layout = [".mm.", "m..m", "m..m", ".mm."],
                Legend = new Dictionary<char, LandmarkPart> { ['m'] = new() { Kind = ObjectKind.Forage, Item = "wild_mushroom" } },
            },
            new()
            {
                Name = "hunters_camp",
                Count = 2,
                Layout = ["b....", "..d.b", ".w..."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                },
            },
            new()
            {
                Name = "moss_stones",
                Count = 2,
                Layout = ["rr..", "rb.m"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['b'] = new() { Kind = ObjectKind.Bush, Item = "bush", Health = 4 }, ['m'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
            new() { Name = "fallen_pine", Count = 2, Layout = ["wwwww", "mds.m"], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1), ('m', ObjectKind.Forage, "wild_mushroom", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1), ('s', ObjectKind.Stump, "stump", 3)) },
            new() { Name = "charcoal_pit", Count = 2, Layout = ["sr.", "rds", ".rs"], Legend = Parts(('s', ObjectKind.Stump, "stump", 3), ('r', ObjectKind.Rock, "rock", 3), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "spruce_nook", Count = 2, Layout = [".rr..", "r..s.", "...rr"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('s', ObjectKind.Forage, "spruce_tips", 1)) },
            new() { Name = "pine_nut_grove", Count = 2, Layout = [".....t...", ".n.......", "t.....n..", "....t...."], Legend = Parts(('t', ObjectKind.Tree, "tree_pine", 6), ('n', ObjectKind.Forage, "pine_nut", 1)) },
        ],
        ["river"] =
        [
            new()
            {
                Name = "fishers_landing",
                Count = 2,
                Layout = ["w.b..", "...d.", ".c..c"],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['c'] = new() { Kind = ObjectKind.Forage, Item = "shell" },
                },
            },
            new()
            {
                Name = "willow_stand",
                Count = 2,
                Layout = ["r...", "..cr", "r...", "..r."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['c'] = new() { Kind = ObjectKind.Ore, Item = "ore_iron", Health = 4 } },
            },
            new()
            {
                Name = "otter_slide",
                Count = 2,
                Layout = ["c..", ".cd", "..c"],
                Legend = new Dictionary<char, LandmarkPart> { ['c'] = new() { Kind = ObjectKind.Forage, Item = "cattail" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new() { Name = "cattail_bed", Count = 1, Layout = ["c.e.", ".c.c", "..c."], Legend = Parts(('c', ObjectKind.Forage, "cattail", 1), ('e', ObjectKind.Weed, "reeds", 1)) },
            new() { Name = "angler_stash", Count = 1, Layout = ["r..r.", ".b...", "s..d."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('b', ObjectKind.Scenery, "barrel", 1), ('s', ObjectKind.Forage, "shell", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "boulder_spill", Count = 1, Layout = ["rr..", ".ri.", "r..r"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('i', ObjectKind.Ore, "ore_iron", 4)) },
        ],
        ["ruins"] =
        [
            new()
            {
                Name = "colonnade",
                Count = 2,
                Layout = ["p.p.p.p", ".......", "p.p.p.p"],
                Legend = new Dictionary<char, LandmarkPart> { ['p'] = new() { Kind = ObjectKind.Scenery, Item = "aurel_pillar" } },
            },
            new()
            {
                Name = "toppled_shrine",
                Count = 2,
                Layout = [".rr.", "r.gr", "..r.", ".d.."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 },
                    ['g'] = new() { Kind = ObjectKind.Ore, Item = "ore_gold", Health = 5 },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                },
            },
            new()
            {
                Name = "broken_arch",
                Count = 2,
                Layout = ["p.p", "rgr"],
                Legend = new Dictionary<char, LandmarkPart> { ['p'] = new() { Kind = ObjectKind.Scenery, Item = "aurel_pillar" }, ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['g'] = new() { Kind = ObjectKind.Ore, Item = "ore_crystal", Health = 5 } },
            },
            new() { Name = "tumbled_stair", Count = 1, Layout = ["c..", "rr.", "rrr"], Legend = Parts(('c', ObjectKind.Ore, "ore_crystal", 5), ('r', ObjectKind.Rock, "rock", 3)) },
            new() { Name = "pillar_court", Count = 2, Layout = ["p.p", ".d."], Legend = Parts(('p', ObjectKind.Scenery, "aurel_pillar", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "scholars_camp", Count = 1, Layout = ["bd", "wm"], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('m', ObjectKind.Forage, "wild_mushroom", 1)) },
            new() { Name = "sealed_cairn", Count = 1, Layout = [".rr..", "rrgrr", "..rr."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('g', ObjectKind.Ore, "ore_gold", 5)) },
        ],
        ["coast"] =
        [
            new()
            {
                Name = "wreckage",
                Count = 2,
                Layout = ["w.b", ".dw", "cw.", "..d"],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['c'] = new() { Kind = ObjectKind.Forage, Item = "coral" },
                },
            },
            new()
            {
                Name = "shell_bank",
                Count = 2,
                Layout = ["s.c", ".s.", "c.p", "s.."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['s'] = new() { Kind = ObjectKind.Forage, Item = "shell" },
                    ['c'] = new() { Kind = ObjectKind.Forage, Item = "coral" },
                    ['p'] = new() { Kind = ObjectKind.Forage, Item = "pearl" },
                },
            },
            new()
            {
                Name = "palm_cove",
                Count = 2,
                On = Ground.Grass,
                Layout = ["t..t", ".c.."],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Tree, Item = "tree_palm", Health = 6 }, ['c'] = new() { Kind = ObjectKind.Forage, Item = "coconut" } },
            },
            new() { Name = "whale_bones", Count = 1, Layout = ["x...x", ".x.x."], Legend = Parts(('x', ObjectKind.Scenery, "desert_bones", 1)) },
            new() { Name = "sea_glass_strand", Count = 1, Layout = ["g.s", ".sg", "s.."], Legend = Parts(('g', ObjectKind.Forage, "sea_glass", 1), ('s', ObjectKind.Forage, "shell", 1)) },
            new() { Name = "cargo_spill", Count = 1, Layout = ["bbw", "..b", "dw."], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
        ],
        ["highlands"] =
        [
            new()
            {
                Name = "cairn_field",
                Count = 2,
                Layout = ["r..r.", "..i..", "....r", ".r..."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['i'] = new() { Kind = ObjectKind.Ore, Item = "ore_iron", Health = 4 } },
            },
            new()
            {
                Name = "eyrie",
                Count = 2,
                Layout = [".r.e.", "e...r", "..e..", "r.e..", "...er"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['e'] = new() { Kind = ObjectKind.Forage, Item = "edelweiss" } },
            },
            new()
            {
                Name = "goat_ledge",
                Count = 2,
                Layout = ["rr.r.", ".e..m", "...e."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['e'] = new() { Kind = ObjectKind.Forage, Item = "edelweiss" }, ['m'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
            new() { Name = "fir_windbreak", Count = 1, Layout = ["t..t", ".e.."], Legend = Parts(('t', ObjectKind.Tree, "tree_fir", 6), ('e', ObjectKind.Forage, "edelweiss", 1)) },
            new() { Name = "prospector_claim", Count = 1, Layout = ["rib", ".dg"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('i', ObjectKind.Ore, "ore_iron", 4), ('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1), ('g', ObjectKind.Ore, "ore_gold", 5)) },
            new() { Name = "sheepfold", Count = 1, Layout = [".rr..", "r..r.", "..m.r", ".rr.."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('m', ObjectKind.Forage, "mint_herb", 1)) },
        ],
        ["frostpeak"] =
        [
            new()
            {
                Name = "ice_garden",
                Count = 3,
                Layout = [".b..", "..f.", "b..b", ".b.."],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Forage, Item = "ice_bloom" }, ['f'] = new() { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 5 } },
            },
            new()
            {
                Name = "frozen_camp",
                Count = 2,
                Layout = ["b..", "..d", "so."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['s'] = new() { Kind = ObjectKind.Forage, Item = "pine_nut" },
                    ['o'] = new() { Kind = ObjectKind.Forage, Item = "frostberry" },
                },
            },
            new()
            {
                Name = "snowed_cabin",
                Count = 2,
                Layout = ["ww.w.", "w.d..", "...w."],
                Legend = new Dictionary<char, LandmarkPart> { ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new() { Name = "ice_gate", Count = 2, Layout = ["i...i", "r.f.r"], Legend = Parts(('i', ObjectKind.Scenery, "ice_spire", 1), ('r', ObjectKind.Rock, "rock", 3), ('f', ObjectKind.Ore, "ore_frost", 5)) },
            new() { Name = "lumber_ring", Count = 2, Layout = [".sn..", "n...s", "s...n", "..ns."], Legend = Parts(('s', ObjectKind.Stump, "stump", 3), ('n', ObjectKind.Forage, "pine_nut", 1)) },
            new() { Name = "frostberry_hedge", Count = 3, Layout = ["b..b...", "..f..b.", ".b..f.."], Legend = Parts(('b', ObjectKind.Bush, "bush", 4), ('f', ObjectKind.Forage, "frostberry", 1)) },
            new() { Name = "frozen_falls", Count = 2, Layout = ["i.i.", "..i.", "f..f"], Legend = Parts(('i', ObjectKind.Scenery, "ice_spire", 1), ('f', ObjectKind.Forage, "ice_bloom", 1)) },
        ],
        ["marsh"] =
        [
            new()
            {
                Name = "witch_hollow",
                Count = 3,
                Layout = [".mb..", "b..m.", "..d.b", "m.b.m"],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['m'] = new() { Kind = ObjectKind.Forage, Item = "cattail" },
                    ['b'] = new() { Kind = ObjectKind.Forage, Item = "bog_myrtle" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                },
            },
            new()
            {
                Name = "sunken_cart",
                Count = 2,
                Layout = ["w..", "..b", ".cw"],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['c'] = new() { Kind = ObjectKind.Forage, Item = "cattail" },
                },
            },
            new()
            {
                Name = "peat_mound",
                Count = 2,
                Layout = ["r..b.", ".d..b", ".b.r."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" }, ['b'] = new() { Kind = ObjectKind.Forage, Item = "bog_myrtle" } },
            },
            new() { Name = "lotus_ring", Count = 2, Layout = [".lc..", "c...l", "l...c", "..cl."], Legend = Parts(('l', ObjectKind.Forage, "lotus", 1), ('c', ObjectKind.Forage, "cattail", 1)) },
            new() { Name = "rotted_jetty", Count = 2, Layout = ["w....", "ww.w.", "...w.", "..w.."], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1)) },
            new() { Name = "wisp_stumps", Count = 2, Layout = ["s...", ".g.s", "....", "s.s."], Legend = Parts(('s', ObjectKind.Stump, "stump", 3), ('g', ObjectKind.Forage, "lotus", 1)) },
        ],
        ["dunes"] =
        [
            new()
            {
                Name = "buried_caravan",
                Count = 3,
                Layout = ["b..x.", "..w..", "d...b", ".x.d."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['x'] = new() { Kind = ObjectKind.Scenery, Item = "desert_bones" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                },
            },
            new()
            {
                Name = "cactus_garden",
                Count = 3,
                Layout = ["c...", "..fc", "c...", "..c."],
                Legend = new Dictionary<char, LandmarkPart> { ['c'] = new() { Kind = ObjectKind.Scenery, Item = "cactus" }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "desert_rose" } },
            },
            new()
            {
                Name = "oasis_pool",
                Count = 2,
                Layout = ["t..t", ".f.."],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Tree, Item = "tree_palm", Health = 6 }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "cactus_fruit" } },
            },
            new() { Name = "giant_ribcage", Count = 2, Layout = ["x...x", ".x.x."], Legend = Parts(('x', ObjectKind.Scenery, "desert_bones", 1)) },
            new() { Name = "half_buried_pillars", Count = 2, Layout = ["p...", "..d.", "...p"], Legend = Parts(('p', ObjectKind.Scenery, "aurel_pillar", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "rose_nook", Count = 3, Layout = ["rr...", "...r.", "r.f.r"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('f', ObjectKind.Forage, "desert_rose", 1)) },
            new() { Name = "cactus_row", Count = 3, Layout = ["c....", "..f.c", ".....", ".c.f."], Legend = Parts(('c', ObjectKind.Scenery, "cactus", 1), ('f', ObjectKind.Forage, "cactus_fruit", 1)) },
        ],
        ["hollow"] =
        [
            new()
            {
                Name = "fern_garden",
                Count = 3,
                Layout = [".fs..", "s...f", "f...s", "..sf."],
                Legend = new Dictionary<char, LandmarkPart> { ['f'] = new() { Kind = ObjectKind.Forage, Item = "steam_fern" }, ['s'] = new() { Kind = ObjectKind.Forage, Item = "onsen_cress" } },
            },
            new()
            {
                Name = "vent_crust",
                Count = 2,
                Layout = ["uvu", ".s."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['u'] = new() { Kind = ObjectKind.Ore, Item = "ore_sulphur", Health = 4 },
                    ['v'] = new() { Kind = ObjectKind.Scenery, Item = "fumarole" },
                    ['s'] = new() { Kind = ObjectKind.Ore, Item = "ore_saltcrust", Health = 4 },
                },
            },
            new()
            {
                Name = "bamboo_screen",
                Count = 2,
                Layout = ["bb..", ".bs.", "..bb"],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Scenery, Item = "bamboo" }, ['s'] = new() { Kind = ObjectKind.Forage, Item = "onsen_cress" } },
            },
            new() { Name = "yuzu_court", Count = 2, Layout = ["y...", ".f.y", "....", "y.y."], Legend = Parts(('y', ObjectKind.Forage, "yuzu", 1), ('f', ObjectKind.Forage, "steam_fern", 1)) },
            new() { Name = "bamboo_shrine", Count = 2, Layout = ["b..b.", "..f..", ".b...", "....b"], Legend = Parts(('b', ObjectKind.Scenery, "bamboo", 1), ('f', ObjectKind.Forage, "steam_fern", 1)) },
            new() { Name = "sulphur_crater", Count = 2, Layout = ["r.u..", "u.d.r", "..u.."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('u', ObjectKind.Ore, "ore_sulphur", 4), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
        ],
        ["volcano"] =
        [
            new()
            {
                Name = "obsidian_spire",
                Count = 3,
                Layout = ["o..o.", "..b..", ".o...", "o.bo."],
                Legend = new Dictionary<char, LandmarkPart> { ['o'] = new() { Kind = ObjectKind.Ore, Item = "ore_obsidian", Health = 6 }, ['b'] = new() { Kind = ObjectKind.Scenery, Item = "basalt_columns" } },
            },
            new()
            {
                Name = "sulfur_vent",
                Count = 2,
                Layout = ["sfs", ".s."],
                Legend = new Dictionary<char, LandmarkPart> { ['s'] = new() { Kind = ObjectKind.Forage, Item = "sulfur" }, ['f'] = new() { Kind = ObjectKind.Scenery, Item = "fumarole" } },
            },
            new()
            {
                Name = "ember_ring",
                Count = 2,
                Layout = ["r.b.", "b.d.", "b..r"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['b'] = new() { Kind = ObjectKind.Scenery, Item = "basalt_columns" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new() { Name = "basalt_colonnade", Count = 2, Layout = ["b.b.b", ".....", "b.b.b"], Legend = Parts(('b', ObjectKind.Scenery, "basalt_columns", 1)) },
            new() { Name = "geode_hollow", Count = 2, Layout = ["rr..", "..gr", ".r.r"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('g', ObjectKind.Ore, "ore_gold", 5)) },
            new() { Name = "scorched_camp", Count = 2, Layout = ["bwb", "d.s"], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1), ('s', ObjectKind.Forage, "sulfur", 1)) },
        ],
        ["headland"] =
        [
            new()
            {
                Name = "gull_rocks",
                Count = 2,
                On = Ground.Heath,
                Layout = ["rl.", ".sl", "l.r"],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 },
                    ['l'] = new() { Kind = ObjectKind.Forage, Item = "limpet" },
                    ['s'] = new() { Kind = ObjectKind.Forage, Item = "sea_thrift" },
                },
            },
            new()
            {
                Name = "beacon_wreck",
                Count = 2,
                On = Ground.Heath,
                Layout = ["wbw", ".d."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                    ['b'] = new() { Kind = ObjectKind.Scenery, Item = "barrel" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                },
            },
            new()
            {
                Name = "cliff_nest",
                Count = 2,
                On = Ground.Heath,
                Layout = ["r.s", ".sr", "sr."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['s'] = new() { Kind = ObjectKind.Forage, Item = "sea_thrift" } },
            },
            new() { Name = "thrift_meadow", Count = 1, On = Ground.Heath, Layout = ["sa", "as"], Legend = Parts(('s', ObjectKind.Forage, "sea_thrift", 1), ('a', ObjectKind.Forage, "samphire", 1)) },
            new() { Name = "smugglers_stash", Count = 1, On = Ground.Heath, Layout = ["rb", "d."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "signal_hearth", Count = 1, On = Ground.Heath, Layout = ["rw", "s."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('w', ObjectKind.Scenery, "driftwood", 1), ('s', ObjectKind.Forage, "limpet", 1)) },
        ],
        ["isle"] =
        [
            new()
            {
                Name = "castaway_camp",
                Count = 2,
                On = Ground.Sand,
                Layout = ["tdt", ".w."],
                Legend = new Dictionary<char, LandmarkPart>
                {
                    ['t'] = new() { Kind = ObjectKind.Scenery, Item = "tiki" },
                    ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" },
                    ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" },
                },
            },
            new()
            {
                Name = "fruit_grove",
                Count = 2,
                On = Ground.Sand,
                Layout = ["b.p", "pb.", "..b", ".p."],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Scenery, Item = "banana_plant" }, ['p'] = new() { Kind = ObjectKind.Forage, Item = "pineapple" } },
            },
            new()
            {
                Name = "tiki_circle",
                Count = 2,
                On = Ground.Sand,
                Layout = ["t..", ".dt", "t..", ".t."],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Scenery, Item = "tiki" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new() { Name = "banana_hammock", Count = 1, On = Ground.Sand, Layout = ["b.b", ".f."], Legend = Parts(('b', ObjectKind.Scenery, "banana_plant", 1), ('f', ObjectKind.Forage, "banana", 1)) },
            new() { Name = "pearl_pool", Count = 1, On = Ground.Sand, Layout = ["rpr", "s.s"], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('p', ObjectKind.Forage, "pearl", 1), ('s', ObjectKind.Forage, "shell", 1)) },
            new() { Name = "sunken_prow", Count = 1, On = Ground.Sand, Layout = ["wx..", "d..."], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1), ('x', ObjectKind.Scenery, "ship_wreck", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
        ],
        ["corsair"] =
        [
            new() { Name = "mutineers_camp", Count = 2, Layout = ["b..p.", "..d..", ".w..b", "w...."], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('p', ObjectKind.Scenery, "pirate_flag", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "wrecked_longboat", Count = 2, Layout = ["x..w", "b.d."], Legend = Parts(('x', ObjectKind.Scenery, "ship_wreck", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "rum_cache", Count = 2, Layout = ["bb.", "bd."], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
        ],
        ["mangrove"] =
        [
            new() { Name = "tangled_roots", Count = 3, Layout = ["a..a.", "..l.."], Legend = Parts(('a', ObjectKind.Scenery, "root_arch", 1), ('l', ObjectKind.Forage, "lotus", 1)) },
            new() { Name = "rotted_pier", Count = 2, Layout = ["wwwww", "w...w"], Legend = Parts(('w', ObjectKind.Scenery, "driftwood", 1)) },
            new() { Name = "mudbank_blooms", Count = 3, Layout = ["l..b.", "..b..", ".b..l"], Legend = Parts(('l', ObjectKind.Forage, "lotus", 1), ('b', ObjectKind.Forage, "bog_myrtle", 1)) },
        ],
        ["cinder"] =
        [
            new() { Name = "ember_vent_garden", Count = 2, Layout = ["f...", ".s.f", "....", "f.f."], Legend = Parts(('f', ObjectKind.Scenery, "fumarole", 1), ('s', ObjectKind.Forage, "sulfur", 1)) },
            new() { Name = "obsidian_circle", Count = 2, Layout = ["o...", "..do", "o...", "..o."], Legend = Parts(('o', ObjectKind.Ore, "ore_obsidian", 6), ('d', ObjectKind.DigSpot, "dig_spot", 1)) },
            new() { Name = "mythril_nook", Count = 2, Layout = ["rr..r", "..mr.", "r...."], Legend = Parts(('r', ObjectKind.Rock, "rock", 3), ('m', ObjectKind.Ore, "ore_mythril", 6)) },
        ],
        ["glacier"] =
        [
            new() { Name = "ice_cave_mouth", Count = 2, Layout = ["iiiii", "i.f.i"], Legend = Parts(('i', ObjectKind.Scenery, "ice_spire", 1), ('f', ObjectKind.Ore, "ore_frost", 5)) },
            new() { Name = "stranded_expedition", Count = 2, Layout = ["bw", "dp"], Legend = Parts(('b', ObjectKind.Scenery, "barrel", 1), ('w', ObjectKind.Scenery, "driftwood", 1), ('d', ObjectKind.DigSpot, "dig_spot", 1), ('p', ObjectKind.Forage, "pine_nut", 1)) },
            new() { Name = "bloom_hollow", Count = 3, Layout = ["b..f.", "..f..", ".f..b"], Legend = Parts(('b', ObjectKind.Forage, "ice_bloom", 1), ('f', ObjectKind.Forage, "frostberry", 1)) },
        ],
    };
}
