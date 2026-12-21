namespace Markwardt.TownSim;

/// <summary>More kinds of monster for the mine, the barrow and the Undervault, the lesser masters that lair among them, and the days' themes that fill their floors.</summary>
internal sealed partial class Catalog
{
    private List<EnemyInfo> DungeonBeasts()
        =>
        [
            new() { Id = "bone_lobber", Name = "Bone Lobber", Health = 70, Damage = 14, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "bog", Drops = Loot(("bone", 0.7f), ("coal", 0.2f)) },
            new() { Id = "tallow_slime", Name = "Tallow Slime", Health = 85, Damage = 11, Speed = 1.4f, Mend = 5, Drops = Loot(("slime_gel", 0.6f), ("lamp_oil", 0.3f)) },
            new() { Id = "rock_borer", Name = "Rock Borer", Health = 120, Damage = 19, Speed = 1.8f, Move = EnemyMove.Charge, Armor = 30, Drops = Loot(("iron_ore", 0.5f), ("copper_ore", 0.4f), ("geode", 0.1f)) },
            new() { Id = "lode_golem", Name = "Lode Golem", Health = 320, Damage = 24, Speed = 1.1f, Move = EnemyMove.Slam, Armor = 35, Drops = Loot(("gold_ore", 0.6f), ("crystal", 0.4f), ("topaz", 0.08f)) },
            new() { Id = "crystal_weaver", Name = "Crystal Weaver", Health = 110, Damage = 18, Speed = 2.3f, Move = EnemyMove.Pounce, Armor = 40, Drops = Loot(("crystal", 0.5f), ("amethyst", 0.12f), ("fiber", 0.3f)) },
            new() { Id = "lamp_moth", Name = "Lamp Moth", Health = 38, Damage = 10, Speed = 3.8f, Move = EnemyMove.Pounce, Burst = 10, Drops = Loot(("wisp_dust", 0.4f), ("lamp_oil", 0.3f)) },
            new() { Id = "spore_mother", Name = "Spore Mother", Health = 130, Damage = 13, Speed = 1.2f, Move = EnemyMove.Call, Calls = "sporeling", Mend = 4, Drops = Loot(("glowcap", 0.7f), ("wild_mushroom", 0.5f), ("sap", 0.3f)) },
            new() { Id = "gloom_hound", Name = "Gloom Hound", Health = 150, Damage = 26, Speed = 3.4f, Move = EnemyMove.Pounce, Element = "dark", Drops = Loot(("bone", 0.5f), ("wisp_dust", 0.4f), ("obsidian", 0.1f)) },
            new() { Id = "tomb_sentinel", Name = "Tomb Sentinel", Health = 260, Damage = 25, Speed = 1.1f, Move = EnemyMove.Slam, Armor = 25, Drops = Loot(("bone", 0.5f), ("scarab_shell", 0.3f), ("spirit_ash", 0.3f)) },
            new() { Id = "rime_wight", Name = "Rime Wight", Health = 170, Damage = 24, Speed = 1.6f, Move = EnemyMove.Spit, Shot = "snow", Element = "cold", Mend = 3, Drops = Loot(("rime_shard", 0.5f), ("frost_ore", 0.3f), ("spirit_ash", 0.2f)) },
            new() { Id = "ember_imp", Name = "Ember Imp", Health = 90, Damage = 20, Speed = 3.0f, Move = EnemyMove.Pounce, Element = "heat", Burst = 14, Drops = Loot(("ember_shard", 0.4f), ("coal", 0.5f)) },
            new() { Id = "basalt_ram", Name = "Basalt Ram", Health = 230, Damage = 28, Speed = 2.4f, Move = EnemyMove.Charge, Armor = 45, Element = "heat", Drops = Loot(("obsidian", 0.4f), ("coal", 0.5f), ("iron_ore", 0.4f)) },
            new() { Id = "lost_prospector", Name = "Lost Prospector", Health = 150, Damage = 22, Speed = 2.2f, Move = EnemyMove.Pounce, Mend = 6, Element = "dark", Drops = Loot(("gold_ore", 0.4f), ("spirit_ash", 0.4f), ("lamp_oil", 0.3f)) },
            new() { Id = "cog_hound", Name = "Cog Hound", Health = 95, Damage = 17, Speed = 3.1f, Move = EnemyMove.Pounce, Armor = 20, Drops = Loot(("scrap_brass", 0.5f), ("bone", 0.2f), ("iron_ore", 0.3f)) },
            new() { Id = "brine_lurker", Name = "Brine Lurker", Health = 180, Damage = 21, Speed = 1.3f, Move = EnemyMove.Slam, Armor = 35, Drops = Loot(("shell", 0.7f), ("pearl", 0.06f), ("sea_salt", 0.4f)) },
            new() { Id = "vault_warden", Name = "Vault Warden", Health = 210, Damage = 20, Speed = 1.3f, Move = EnemyMove.Call, Calls = "cog_beetle", Armor = 30, Drops = Loot(("scrap_brass", 0.6f), ("iron_ore", 0.4f), ("sap", 0.3f)) },
            new() { Id = "grave_mite", Name = "Grave Mite", Health = 34, Damage = 9, Speed = 3.2f, Burst = 8, Drops = Loot(("scarab_shell", 0.4f), ("bone", 0.3f)) },
            new() { Id = "pit_foreman", Name = "Pit Foreman", Health = 640, Damage = 32, Speed = 1.3f, Move = EnemyMove.Slam, Armor = 25, Element = "heat", Drops = Loot(("foreman_whistle", 1f), ("iron_ore", 2f), ("coal", 2f)) },
            new() { Id = "frozen_prospector", Name = "The Frozen Prospector", Health = 680, Damage = 34, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "snow", Volley = 3, Element = "cold", Mend = 3, Drops = Loot(("rimed_pick", 1f), ("rime_shard", 1f), ("frost_ore", 2f)) },
            new() { Id = "deep_choir", Name = "The Deep Choir", Health = 720, Damage = 36, Speed = 1.4f, Move = EnemyMove.Call, Calls = "lost_prospector", Mend = 5, Element = "dark", Drops = Loot(("choir_bell", 1f), ("spirit_ash", 1f), ("wisp_dust", 2f)) },
            new() { Id = "grave_marshal", Name = "The Grave Marshal", Health = 600, Damage = 30, Speed = 1.2f, Move = EnemyMove.Call, Calls = "grave_mite", Armor = 30, Drops = Loot(("marshal_seal", 1f), ("scarab_shell", 1f), ("bone", 2f)) },
            new() { Id = "boiler_baron", Name = "The Boiler Baron", Health = 660, Damage = 32, Speed = 1.4f, Move = EnemyMove.Spit, Shot = "steam", Volley = 3, Burst = 28, Drops = Loot(("baron_gauge", 1f), ("iron_ore", 2f), ("pressure_valve", 1f)) },
        ];

    private List<ItemInfo> DungeonItems()
        =>
        [
            Thing("foreman_whistle", "Foreman's Whistle", ItemKind.Resource, 650),
            Thing("rimed_pick", "Rimed Pick", ItemKind.Resource, 700),
            Thing("choir_bell", "Choir Bell", ItemKind.Resource, 750),
            Thing("marshal_seal", "Marshal's Seal", ItemKind.Resource, 650),
            Thing("baron_gauge", "Baron's Gauge", ItemKind.Resource, 700),
        ];

    private List<BossInfo> DungeonMasters()
        =>
        [
            new() { Phase = "rock_borer", Kind = "pit_foreman", Place = "mine22", Trophy = "foreman_whistle", Purse = 800 },
            new() { Phase = "rime_wight", Kind = "frozen_prospector", Place = "mine33", Trophy = "rimed_pick", Purse = 900 },
            new() { Phase = "lost_prospector", Kind = "deep_choir", Place = "mine44", Trophy = "choir_bell", Purse = 1000 },
            new() { Phase = "grave_mite", Kind = "grave_marshal", Place = "barrow8", Trophy = "marshal_seal", Purse = 800 },
            new() { Phase = "cog_hound", Kind = "boiler_baron", Place = "vault8", Trophy = "baron_gauge", Purse = 900 },
        ];

    private List<MineTier> DungeonRosters()
        =>
        [
            new() { Extra = true, FromFloor = 3, ToFloor = 9, Kinds = Mix(("bone_lobber", 1), ("tallow_slime", 1), ("rock_borer", 1)) },
            new() { Extra = true, FromFloor = 6, ToFloor = 12, Kinds = Mix(("lamp_moth", 1), ("crystal_weaver", 1)) },
            new() { Extra = true, FromFloor = 10, ToFloor = 19, Kinds = Mix(("bone_lobber", 1), ("rock_borer", 1), ("gloom_hound", 1), ("ember_imp", 1)) },
            new() { Extra = true, FromFloor = 13, ToFloor = 19, Kinds = Mix(("lode_golem", 1), ("rime_wight", 1)) },
            new() { Extra = true, FromFloor = 2, ToFloor = 19, Theme = "grotto", Kinds = Mix(("spore_mother", 1)) },
            new() { Extra = true, FromFloor = 3, ToFloor = 19, Theme = "flooded", Kinds = Mix(("brine_lurker", 1)) },
            new() { Extra = true, FromFloor = 4, ToFloor = 19, Theme = "clockwork", Kinds = Mix(("cog_hound", 1)) },
            new() { Extra = true, FromFloor = 6, ToFloor = 19, Theme = "crystal", Kinds = Mix(("crystal_weaver", 2)) },
            new() { Extra = true, FromFloor = 3, ToFloor = 19, Theme = "fossil", Kinds = Mix(("tomb_sentinel", 1), ("grave_mite", 2)) },
            new() { Extra = true, FromFloor = 3, ToFloor = 19, Theme = "infested", Kinds = Mix(("grave_mite", 2), ("lamp_moth", 1)) },
        ];

    private List<DepthInfo> DungeonDepths()
        =>
        [
            .. Depths.Select(depth => depth.Id switch
            {
                "embers" => depth with { Beasts = [.. depth.Beasts, "ember_imp", "basalt_ram", "lode_golem"] },
                "rime" => depth with { Beasts = [.. depth.Beasts, "rime_wight", "gloom_hound", "crystal_weaver"] },
                _ => depth with { Beasts = [.. depth.Beasts, "lost_prospector", "gloom_hound", "rime_wight", "tomb_sentinel"] },
            }),
        ];

    private List<DelveInfo> DungeonDelves()
        =>
        [
            new() { Id = "flooded_drifts", Floors = "mine", Text = "Water has come up through the mine overnight, and the lower drifts are full of brine and things that like it.", Beasts = [new() { Kind = "brine_lurker", Count = 3, Champion = true }, new() { Kind = "crab", Count = 4 }] },
            new() { Id = "haunted_galleries", Floors = "mine", Text = "The old galleries are haunted today, and lamps are guttering down the whole mine.", Beasts = [new() { Kind = "lost_prospector", Count = 3, Champion = true }, new() { Kind = "ghost", Count = 3 }] },
            new() { Id = "bountiful_seam", Floors = "mine", Text = "The miners say the mine is giving today, with ore standing out of every wall.", Weight = 1, Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_gold", "ore_iron", "ore_crystal", "ore_copper"], Count = 10, Health = 5 }] },
            new() { Id = "swarming_drifts", Floors = "mine", Text = "The mine is crawling today: moths, mites and everything small enough to fit.", Beasts = [new() { Kind = "lamp_moth", Count = 6 }, new() { Kind = "grave_mite", Count = 8 }] },
            new() { Id = "borers_wake", Floors = "mine", Text = "Rock borers have gone through the mine in the night, and the walls ring with them.", Beasts = [new() { Kind = "rock_borer", Count = 5, Champion = true }] },
            new() { Id = "crystal_weavers", Floors = "mine", Text = "Crystal weavers have strung the deeper drifts with glittering silk.", Beasts = [new() { Kind = "crystal_weaver", Count = 4, Champion = true }], Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_crystal"], Count = 4, Health = 5 }] },
            new() { Id = "flooded_crypts", Floors = "barrow", Text = "Seep water has risen in the Sunken Barrow, and the dead are walking in it.", Beasts = [new() { Kind = "drowned", Count = 4, Champion = true }] },
            new() { Id = "haunted_halls", Floors = "barrow", Text = "The Sunken Barrow is haunted tonight, and the sentinels have woken.", Beasts = [new() { Kind = "tomb_sentinel", Count = 3, Champion = true }, new() { Kind = "canopic_spirit", Count = 2 }] },
            new() { Id = "bountiful_vaults", Floors = "barrow", Text = "The sands have shifted in the Sunken Barrow, and the burial gold stands bare.", Weight = 1, Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_gold"], Count = 8, Health = 5 }, new() { Kind = ObjectKind.DigSpot, Items = ["dig_spot"], Count = 4 }] },
            new() { Id = "swarming_tombs", Floors = "barrow", Text = "Grave mites are loose in the Sunken Barrow, thousands of them.", Beasts = [new() { Kind = "grave_mite", Count = 12 }] },
            new() { Id = "flooded_works", Floors = "vault", Text = "A main has burst in the Undervault, and the floors are ankle deep in brine.", Beasts = [new() { Kind = "brine_lurker", Count = 3 }, new() { Kind = "lantern_eel", Count = 2, Champion = true }] },
            new() { Id = "haunted_works", Floors = "vault", Text = "The Undervault is quiet, and quiet in a way that means the wardens are awake.", Beasts = [new() { Kind = "vault_warden", Count = 2, Champion = true }, new() { Kind = "cog_hound", Count = 4 }] },
            new() { Id = "bountiful_works", Floors = "vault", Text = "The Undervault has opened a store of spare parts, and brass lies thick on the floors.", Weight = 1, Spawns = [new() { Kind = ObjectKind.Ore, Items = ["ore_cogs", "ore_iron", "ore_crystal"], Count = 9, Health = 5 }] },
            new() { Id = "swarming_works", Floors = "vault", Text = "Every cog hound in the Undervault is out on the floors tonight, with the beetles trailing behind.", Beasts = [new() { Kind = "cog_hound", Count = 6 }, new() { Kind = "cog_beetle", Count = 6 }] },
        ];
}
