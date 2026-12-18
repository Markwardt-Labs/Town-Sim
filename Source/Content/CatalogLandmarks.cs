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
        ],
    };
}
