namespace Markwardt.TownSim;

/// <summary>The small sights laid in the wild country round each place of the overworld and the isles.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<LandmarkInfo>> Landmarks { get; } = new Dictionary<string, IReadOnlyList<LandmarkInfo>>
    {
        ["settlement"] =
        [
            new()
            {
                Name = "standing_stones",
                Count = 3,
                Layout = [".r.r.", "r.d.r", ".r.r."],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
            new()
            {
                Name = "berry_thicket",
                Count = 3,
                Layout = ["bfb", "fbf", "bfb"],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Bush, Item = "bush", Health = 4 }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "blackberry" } },
            },
            new()
            {
                Name = "wildflower_meadow",
                Count = 3,
                Layout = ["dfd", "fdf"],
                Legend = new Dictionary<char, LandmarkPart> { ['d'] = new() { Kind = ObjectKind.Forage, Item = "daffodil" }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
        ],
        ["forest"] =
        [
            new()
            {
                Name = "toadstool_ring",
                Count = 3,
                Layout = ["mmm", "m.m", "mmm"],
                Legend = new Dictionary<char, LandmarkPart> { ['m'] = new() { Kind = ObjectKind.Forage, Item = "wild_mushroom" } },
            },
            new()
            {
                Name = "hunters_camp",
                Count = 2,
                Layout = ["bdb", ".w."],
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
                Layout = ["rr.", "rbm"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['b'] = new() { Kind = ObjectKind.Bush, Item = "bush", Health = 4 }, ['m'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
        ],
        ["river"] =
        [
            new()
            {
                Name = "fishers_landing",
                Count = 3,
                Layout = ["wbd", "c.c"],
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
                Layout = ["r.r", ".c.", "r.r"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['c'] = new() { Kind = ObjectKind.Ore, Item = "ore_iron", Health = 4 } },
            },
            new()
            {
                Name = "otter_slide",
                Count = 2,
                Layout = ["cc", "dc"],
                Legend = new Dictionary<char, LandmarkPart> { ['c'] = new() { Kind = ObjectKind.Forage, Item = "cattail" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
        ],
        ["ruins"] =
        [
            new()
            {
                Name = "colonnade",
                Count = 4,
                Layout = ["p.p.p.p", ".......", "p.p.p.p"],
                Legend = new Dictionary<char, LandmarkPart> { ['p'] = new() { Kind = ObjectKind.Scenery, Item = "aurel_pillar" } },
            },
            new()
            {
                Name = "toppled_shrine",
                Count = 3,
                Layout = ["rrr", "rgr", ".d."],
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
        ],
        ["coast"] =
        [
            new()
            {
                Name = "wreckage",
                Count = 3,
                Layout = ["wbw", "dcd", ".w."],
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
                Count = 3,
                Layout = ["ssc", "csp"],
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
                Layout = ["t.t", ".c."],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Tree, Item = "tree_palm", Health = 6 }, ['c'] = new() { Kind = ObjectKind.Forage, Item = "coconut" } },
            },
        ],
        ["highlands"] =
        [
            new()
            {
                Name = "cairn_field",
                Count = 3,
                Layout = ["r.r", ".i.", "r.r"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['i'] = new() { Kind = ObjectKind.Ore, Item = "ore_iron", Health = 4 } },
            },
            new()
            {
                Name = "eyrie",
                Count = 2,
                Layout = ["rer", "eee", "rer"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['e'] = new() { Kind = ObjectKind.Forage, Item = "edelweiss" } },
            },
            new()
            {
                Name = "goat_ledge",
                Count = 2,
                Layout = ["rrr", "eme"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['e'] = new() { Kind = ObjectKind.Forage, Item = "edelweiss" }, ['m'] = new() { Kind = ObjectKind.Forage, Item = "mint_herb" } },
            },
        ],
        ["frostpeak"] =
        [
            new()
            {
                Name = "ice_garden",
                Count = 3,
                Layout = [".b.", "bfb", ".b."],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Forage, Item = "ice_bloom" }, ['f'] = new() { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 5 } },
            },
            new()
            {
                Name = "frozen_camp",
                Count = 2,
                Layout = ["bd", "so"],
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
                Layout = ["www", "wdw"],
                Legend = new Dictionary<char, LandmarkPart> { ['w'] = new() { Kind = ObjectKind.Scenery, Item = "driftwood" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
        ],
        ["marsh"] =
        [
            new()
            {
                Name = "witch_hollow",
                Count = 3,
                Layout = ["mbm", "bdb", "mbm"],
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
                Layout = ["wbw", ".c."],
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
                Layout = ["rdr", "bbb"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" }, ['b'] = new() { Kind = ObjectKind.Forage, Item = "bog_myrtle" } },
            },
        ],
        ["dunes"] =
        [
            new()
            {
                Name = "buried_caravan",
                Count = 3,
                Layout = ["bxb", "dwd", ".x."],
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
                Layout = ["c.c", ".f.", "c.c"],
                Legend = new Dictionary<char, LandmarkPart> { ['c'] = new() { Kind = ObjectKind.Scenery, Item = "cactus" }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "desert_rose" } },
            },
            new()
            {
                Name = "oasis_pool",
                Count = 2,
                Layout = ["t.t", ".f."],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Tree, Item = "tree_palm", Health = 6 }, ['f'] = new() { Kind = ObjectKind.Forage, Item = "cactus_fruit" } },
            },
        ],
        ["hollow"] =
        [
            new()
            {
                Name = "fern_garden",
                Count = 3,
                Layout = ["fsf", "s.s", "fsf"],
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
                Layout = ["bbb", "bsb"],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Scenery, Item = "bamboo" }, ['s'] = new() { Kind = ObjectKind.Forage, Item = "onsen_cress" } },
            },
        ],
        ["volcano"] =
        [
            new()
            {
                Name = "obsidian_spire",
                Count = 3,
                Layout = ["obo", ".o.", "obo"],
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
                Layout = ["rbr", "bdb"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 }, ['b'] = new() { Kind = ObjectKind.Scenery, Item = "basalt_columns" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
        ],
        ["headland"] =
        [
            new()
            {
                Name = "gull_rocks",
                Count = 3,
                On = Ground.Heath,
                Layout = ["rlr", "lsl"],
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
                Layout = ["rsr", "srs"],
                Legend = new Dictionary<char, LandmarkPart> { ['r'] = new() { Kind = ObjectKind.Rock, Item = "rock", Health = 3 }, ['s'] = new() { Kind = ObjectKind.Forage, Item = "sea_thrift" } },
            },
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
                Layout = ["bpb", "pbp"],
                Legend = new Dictionary<char, LandmarkPart> { ['b'] = new() { Kind = ObjectKind.Scenery, Item = "banana_plant" }, ['p'] = new() { Kind = ObjectKind.Forage, Item = "pineapple" } },
            },
            new()
            {
                Name = "tiki_circle",
                Count = 2,
                On = Ground.Sand,
                Layout = ["t.t", ".d.", "t.t"],
                Legend = new Dictionary<char, LandmarkPart> { ['t'] = new() { Kind = ObjectKind.Scenery, Item = "tiki" }, ['d'] = new() { Kind = ObjectKind.DigSpot, Item = "dig_spot" } },
            },
        ],
    };
}
