namespace Markwardt.TownSim;

/// <summary>The islands beyond the coast that ships reach, and the strata far down the mine.</summary>
internal sealed partial class Catalog
{
    private static Dictionary<string, int> Bill(params (string Item, int Count)[] costs)
        => costs.ToDictionary(cost => cost.Item, cost => cost.Count);

    private static ShopItem Ware(string item, int price)
        => new() { Item = item, Price = price };

    /// <inheritdoc />
    public IReadOnlyList<IslandInfo> Islands { get; } =
    [
        new()
        {
            Id = "corsair",
            Dock = new(15, 50),
            Outpost =
            [
                new() { Level = 1, Gold = 500, Materials = Bill(("plank", 20), ("rope", 10)) },
                new() { Level = 2, Gold = 2500, Materials = Bill(("hardwood", 30), ("plank", 40), ("iron_bar", 6)) },
                new() { Level = 3, Gold = 7000, Materials = Bill(("beam", 40), ("steel_plate", 6), ("rope", 40)) },
            ],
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
            Beasts = [new() { Kind = "buccaneer", Count = 9, Champion = true }, new() { Kind = "crab", Count = 6 }, new() { Kind = "drowned", Count = 3, Champion = true }, new() { Kind = "coconut_crab", Count = 3 }, new() { Kind = "petrel", Count = 4 }],
            Chests = 4,
            Loot = ["ancient_coin", "ancient_coin", "gold_bar", "sea_salt", "lodestone"],
        },
        new()
        {
            Id = "mangrove",
            Dock = new(85, 50),
            Outpost =
            [
                new() { Level = 1, Gold = 1500, Materials = Bill(("beam", 20), ("steel_bar", 4)) },
                new() { Level = 2, Gold = 4000, Materials = Bill(("hardwood", 40), ("clay", 40), ("iron_bar", 8)) },
                new() { Level = 3, Gold = 9000, Materials = Bill(("beam", 50), ("steel_plate", 8), ("croc_hide", 20)) },
            ],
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
            Beasts = [new() { Kind = "bog_croc", Count = 7, Champion = true }, new() { Kind = "toad", Count = 8 }, new() { Kind = "mosquito", Count = 10 }, new() { Kind = "reed_piper", Count = 3 }, new() { Kind = "serpent", Count = 4 }],
            Chests = 3,
            Loot = ["croc_hide", "croc_hide", "iron_bar", "cattail", "emerald"],
        },
        new()
        {
            Id = "cinder",
            Dock = new(88, 15),
            Outpost =
            [
                new() { Level = 1, Gold = 3000, Materials = Bill(("beam", 20), ("steel_plate", 6)) },
                new() { Level = 2, Gold = 6000, Materials = Bill(("granite", 40), ("obsidian", 20), ("steel_bar", 10)) },
                new() { Level = 3, Gold = 12000, Materials = Bill(("beam", 60), ("steel_plate", 12), ("cinder_core", 10)) },
            ],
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
            Beasts = [new() { Kind = "salamander", Count = 5, Champion = true }, new() { Kind = "magma_slime", Count = 8 }, new() { Kind = "cinder_bat", Count = 8 }, new() { Kind = "ember", Count = 6 }, new() { Kind = "scorpion", Count = 4 }, new() { Kind = "tuskhog", Count = 3 }],
            Chests = 3,
            Loot = ["cinder_core", "cinder_core", "fire_opal", "ember_shard", "obsidian"],
        },
        new()
        {
            Id = "glacier",
            Dock = new(50, 5),
            Outpost =
            [
                new() { Level = 1, Gold = 6000, Materials = Bill(("frost_plate", 6), ("mythril_bar", 4)) },
                new() { Level = 2, Gold = 9000, Materials = Bill(("hardwood", 50), ("frost_bar", 8), ("granite", 30)) },
                new() { Level = 3, Gold = 15000, Materials = Bill(("beam", 80), ("frost_plate", 12), ("mythril_bar", 4)) },
            ],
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
            Beasts = [new() { Kind = "yeti", Count = 5, Champion = true }, new() { Kind = "frost_wolf", Count = 9 }, new() { Kind = "rime_wraith", Count = 9 }, new() { Kind = "icicle_stag", Count = 4 }, new() { Kind = "gustling", Count = 5 }],
            Chests = 3,
            Loot = ["rime_shard", "rime_shard", "frost_bar", "diamond", "moonstone"],
        },
    ];

    /// <inheritdoc />
    public IReadOnlyList<DepthInfo> Depths { get; } =
    [
        new() { Id = "embers", Name = "Ember Depths", From = 20, Pools = Ground.Lava, Mythril = 22, Beasts = ["ember", "magma_slime", "cinder_bat", "shade", "cliff_lynx", "steam_newt"], Sight = "the rock glows red" },
        new() { Id = "rime", Name = "Rime Deeps", From = 30, Pools = Ground.Water, Mythril = 34, Beasts = ["frost_wolf", "shade", "ghost", "magma_slime", "icicle_stag", "ram"], Sight = "the rock is furred with frost" },
        new() { Id = "abyss", Name = "The Abyss", From = 40, Pools = Ground.Water, Mythril = 48, Beasts = ["shade", "ghost", "salamander", "wisp", "lantern_eel", "drowned", "rime_wraith"], Sight = "the dark presses close" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<BossInfo> Bosses { get; private set; } =
    [
        new() { Kind = "corsair_captain", Place = "corsair", Trophy = "captains_spyglass", Purse = 900 },
        new() { Kind = "croc_king", Place = "mangrove", Trophy = "croc_crown", Purse = 1200 },
        new() { Kind = "cinder_titan", Place = "cinder", Trophy = "titan_heart", Purse = 1800 },
        new() { Kind = "rime_tyrant", Place = "glacier", Trophy = "rime_crown", Purse = 2600 },
        new() { Kind = "ember_colossus", Place = "mine25", Trophy = "colossus_core", Purse = 2000 },
        new() { Kind = "rime_sentinel", Place = "mine35", Trophy = "sentinel_eye", Purse = 3000 },
        new() { Kind = "abyss_warden", Place = "mine50", Trophy = "warden_sigil", Purse = 4500 },
        new() { Kind = "hoarfang", Place = "frostpeak", Trophy = "hoarfang_pelt", Purse = 1400 },
        new() { Kind = "caldera_drake", Place = "volcano", Trophy = "drake_fang", Purse = 2200 },
        new() { Kind = "leviathan", Place = "sea", Trophy = "leviathan_tooth", Purse = 3500 },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> Trophies { get; } = new Dictionary<string, string>
    {
        ["hoe"] = "croc_crown",
        ["watering_can"] = "rime_crown",
        ["axe"] = "titan_heart",
        ["pickaxe"] = "colossus_core",
        ["rod"] = "captains_spyglass",
        ["sword"] = "warden_sigil",
    };

    /// <inheritdoc />
    public IReadOnlyList<RefitInfo> Refits { get; } =
    [
        new() { Level = 1, Gold = 3000, Materials = Bill(("plank", 60), ("rope", 30), ("iron_bar", 6)) },
        new() { Level = 2, Gold = 9000, Materials = Bill(("beam", 60), ("rope", 50), ("steel_plate", 8)) },
        new() { Level = 3, Gold = 20000, Materials = Bill(("beam", 100), ("steel_plate", 16), ("frost_plate", 8), ("mythril_bar", 6)) },
        new() { Level = 4, Gold = 40000, Materials = Bill(("beam", 150), ("steel_plate", 24), ("mythril_plate", 10), ("kraken_ink", 5), ("ghost_lantern", 3)) },
    ];

    /// <inheritdoc />
    public IReadOnlyList<SeaEventInfo> SeaEvents { get; } =
    [
        new() { Id = "kraken", Name = "Kraken", Weight = 1, MinLevel = 1 },
        new() { Id = "ghost_ship", Name = "Ghost ship", Weight = 2 },
        new() { Id = "rivals", Name = "Rival fleet", Weight = 3 },
        new() { Id = "merchant", Name = "Merchant ship", Weight = 3 },
        new() { Id = "whirlpool", Name = "Whirlpool", Weight = 2 },
        new() { Id = "wreckage", Name = "Wreckage", Weight = 2, Spawns = [new() { Kind = ObjectKind.Forage, Items = ["driftwood", "sea_glass", "doubloon", "pearl"], Count = 6 }] },
        new() { Id = "leviathan", Name = "Leviathan", Weight = 1, MinLevel = 3 },
        new() { Id = "serpent_pod", Name = "Serpent pod", Weight = 2, Beasts = [new() { Kind = "sea_serpent", Count = 3 }, new() { Kind = "sea_serpent", Count = 1, Champion = true }] },
    ];

    /// <inheritdoc />
    public IReadOnlyList<ShopItem> SeaWares { get; } = [Ware("rope", 45), Ware("sea_salt", 40), Ware("pearl", 500), Ware("ancient_coin", 300), Ware("croc_hide", 220), Ware("cinder_core", 700), Ware("rime_shard", 600)];

    /// <inheritdoc />
    public IReadOnlyList<BountyInfo> Bounties { get; } =
    [
        new() { Id = "buccaneers", Deed = "Slay 8 buccaneers", Total = "slain_buccaneer", Goal = 8, Gold = 1200 },
        new() { Id = "crocs", Deed = "Slay 6 bog crocodiles", Total = "slain_bog_croc", Goal = 6, Gold = 1800, Item = "croc_hide", Count = 3 },
        new() { Id = "wraiths", Deed = "Slay 6 rime wraiths", Total = "slain_rime_wraith", Goal = 6, Gold = 2500, Item = "rime_shard", Count = 3 },
        new() { Id = "salamanders", Deed = "Slay 5 salamanders", Total = "slain_salamander", Goal = 5, Gold = 2000, Item = "cinder_core", Count = 2 },
        new() { Id = "serpents", Deed = "Slay 6 sea serpents", Total = "slain_sea_serpent", Goal = 6, Gold = 1500, Item = "pearl", Count = 2 },
        new() { Id = "raiders", Deed = "Sink 6 raiders", Total = "slain_raider", Goal = 6, Gold = 1500, Item = "ancient_coin", Count = 4 },
        new() { Id = "chests", Deed = "Open 3 chests on the far islands", Total = "island_chests", Goal = 3, Gold = 2200 },
        new() { Id = "squid", Deed = "Land 3 deep squid", Total = "caught_deep_squid", Goal = 3, Gold = 1600 },
        new() { Id = "ghosts", Deed = "Sink a ghost ship", Total = "slain_ghost_ship", Goal = 1, Gold = 3500, Item = "ghost_lantern", Count = 1 },
        new() { Id = "docks", Deed = "Make 4 landings from the open sea", Total = "landings", Goal = 4, Gold = 1000 },
        new() { Id = "runs", Deed = "Bring 2 trade runs home", Total = "runs", Goal = 2, Gold = 2400 },
        new() { Id = "depth", Deed = "Go 5 floors deeper than ever", Total = "depth", Goal = 5, Gold = 3000, Item = "mythril_ore", Count = 4 },
    ];
}
