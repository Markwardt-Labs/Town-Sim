namespace Markwardt.TownSim;

/// <summary>The islands beyond the coast that ships reach, and the strata far down the mine.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<IslandInfo> Islands { get; } =
    [
        new()
        {
            Id = "corsair",
            Name = "Corsair Cove",
            Hull = "sloop",
            Slip = new(22, 21),
            Shore = Ground.Shingle,
            Land = new()
            {
                Land = Ground.Sand,
                Hills = Ground.Cliff,
                Patch = Ground.Shingle,
                Scatter =
                [
                    new() { Kind = ObjectKind.Tree, Items = ["tree_palm"], Per = 34, Health = 6, On = Ground.Sand },
                    new() { Kind = ObjectKind.Scenery, Items = ["ship_wreck"], Per = 4, On = Ground.Sand },
                    new() { Kind = ObjectKind.Scenery, Items = ["pirate_flag"], Per = 5, On = Ground.Sand },
                    new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 14, Health = 2 },
                    new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 16, On = Ground.Sand },
                    new() { Kind = ObjectKind.Forage, Items = ["shell", "coral", "seaweed", "coconut"], Per = 10, On = Ground.Sand },
                    new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 8, On = Ground.Sand },
                ],
            },
            Beasts = [new() { Kind = "buccaneer", Count = 9, Champion = true }, new() { Kind = "crab", Count = 6 }, new() { Kind = "drowned", Count = 3, Champion = true }],
            Chests = 4,
            Loot = ["ancient_coin", "ancient_coin", "gold_bar", "sea_salt", "lodestone"],
        },
        new()
        {
            Id = "mangrove",
            Name = "Mangrove Reach",
            Hull = "brigantine",
            Slip = new(26, 21),
            Width = 68,
            Height = 50,
            Land = new()
            {
                Land = Ground.Mud,
                Pond = Ground.Water,
                Patch = Ground.Grass,
                Scatter =
                [
                    new() { Kind = ObjectKind.Tree, Items = ["tree_willow"], Per = 120, Health = 6, Clustered = true, On = Ground.Mud },
                    new() { Kind = ObjectKind.Scenery, Items = ["root_arch"], Per = 9, On = Ground.Mud },
                    new() { Kind = ObjectKind.Forage, Items = ["lotus", "cattail", "bog_myrtle"], Per = 16 },
                    new() { Kind = ObjectKind.Weed, Items = ["weed"], Per = 24 },
                    new() { Kind = ObjectKind.Ore, Items = ["ore_iron"], Per = 4, Health = 4 },
                    new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 4 },
                ],
            },
            Beasts = [new() { Kind = "bog_croc", Count = 7, Champion = true }, new() { Kind = "toad", Count = 8 }, new() { Kind = "mosquito", Count = 10 }],
            Chests = 3,
            Loot = ["croc_hide", "croc_hide", "iron_bar", "cattail", "emerald"],
        },
        new()
        {
            Id = "cinder",
            Name = "Cinder Isles",
            Hull = "galleon",
            Slip = new(31, 21),
            Width = 72,
            Height = 52,
            Shore = Ground.Basalt,
            Land = new()
            {
                Land = Ground.Ash,
                Hills = Ground.Crag,
                Pond = Ground.Lava,
                Patch = Ground.Scree,
                Scatter =
                [
                    new() { Kind = ObjectKind.Scenery, Items = ["basalt_columns"], Per = 14 },
                    new() { Kind = ObjectKind.Scenery, Items = ["fumarole"], Per = 3 },
                    new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 16, Health = 2 },
                    new() { Kind = ObjectKind.Ore, Items = ["ore_obsidian", "ore_obsidian", "ore_gold", "ore_mythril"], Per = 8, Health = 6 },
                    new() { Kind = ObjectKind.Forage, Items = ["sulfur"], Per = 6 },
                    new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 4 },
                ],
            },
            Beasts = [new() { Kind = "salamander", Count = 5, Champion = true }, new() { Kind = "magma_slime", Count = 8 }, new() { Kind = "cinder_bat", Count = 8 }, new() { Kind = "ember", Count = 6 }],
            Chests = 3,
            Loot = ["cinder_core", "cinder_core", "fire_opal", "ember_shard", "obsidian"],
        },
        new()
        {
            Id = "glacier",
            Name = "Glacier Floes",
            Hull = "icebreaker",
            Slip = new(11, 21),
            Width = 76,
            Height = 54,
            Shore = Ground.Ice,
            Land = new()
            {
                Land = Ground.Snow,
                Hills = Ground.Cliff,
                Pond = Ground.Water,
                Patch = Ground.Ice,
                Scatter =
                [
                    new() { Kind = ObjectKind.Scenery, Items = ["ice_spire"], Per = 14 },
                    new() { Kind = ObjectKind.Tree, Items = ["tree_snow"], Per = 22, Health = 6, On = Ground.Snow },
                    new() { Kind = ObjectKind.Rock, Items = ["rock"], Per = 10, Health = 2 },
                    new() { Kind = ObjectKind.Ore, Items = ["ore_frost", "ore_frost", "ore_mythril"], Per = 8, Health = 5 },
                    new() { Kind = ObjectKind.Forage, Items = ["frostberry", "pine_nut", "ice_bloom"], Per = 10 },
                    new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Per = 4 },
                ],
            },
            Beasts = [new() { Kind = "yeti", Count = 5, Champion = true }, new() { Kind = "frost_wolf", Count = 9 }, new() { Kind = "rime_wraith", Count = 9 }],
            Chests = 3,
            Loot = ["rime_shard", "rime_shard", "frost_bar", "diamond", "moonstone"],
        },
    ];

    /// <inheritdoc />
    public IReadOnlyList<DepthInfo> Depths { get; } =
    [
        new() { Id = "embers", Name = "Ember Depths", From = 20, Pools = Ground.Lava, Mythril = 22, Beasts = ["ember", "magma_slime", "cinder_bat", "shade"], Sight = "the rock glows red" },
        new() { Id = "rime", Name = "Rime Deeps", From = 30, Pools = Ground.Water, Mythril = 34, Beasts = ["frost_wolf", "shade", "ghost", "magma_slime"], Sight = "the rock is furred with frost" },
        new() { Id = "abyss", Name = "The Abyss", From = 40, Pools = Ground.Water, Mythril = 48, Beasts = ["shade", "ghost", "salamander", "wisp"], Sight = "the dark presses close" },
    ];
}
