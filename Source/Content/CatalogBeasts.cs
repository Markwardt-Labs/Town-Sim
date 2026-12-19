namespace Markwardt.TownSim;

/// <summary>The wild beasts of the thin corners of the valley, its caves and its far shores, with where and when they are met.</summary>
internal sealed partial class Catalog
{
    private List<EnemyInfo> WildBeasts()
        =>
        [
            new() { Id = "sand_skipper", Name = "Sand Skipper", Health = 30, Damage = 8, Speed = 2.5f, Move = EnemyMove.Pounce, Drops = Loot(("shell", 0.6f), ("sea_glass", 0.15f)) },
            new() { Id = "coconut_crab", Name = "Coconut Crab", Health = 120, Damage = 16, Speed = 1.2f, Move = EnemyMove.Slam, Drops = Loot(("coconut", 0.7f), ("shell", 0.4f)) },
            new() { Id = "stag_beetle", Name = "Stag Beetle", Health = 50, Damage = 11, Speed = 1.9f, Move = EnemyMove.Charge, Drops = Loot(("sap", 0.5f), ("fiber", 0.4f), ("acorn", 0.2f)) },
            new() { Id = "reed_piper", Name = "Reed Piper", Health = 70, Damage = 9, Speed = 1.3f, Move = EnemyMove.Call, Calls = "mosquito", Drops = Loot(("cattail", 0.6f), ("bog_myrtle", 0.3f), ("fiber", 0.3f)) },
            new() { Id = "cliff_lynx", Name = "Cliff Lynx", Health = 85, Damage = 16, Speed = 2.7f, Move = EnemyMove.Pounce, Drops = Loot(("bone", 0.5f), ("geode", 0.2f), ("feather", 0.3f)) },
            new() { Id = "dune_jackal", Name = "Dune Jackal", Health = 60, Damage = 12, Speed = 3.2f, Drops = Loot(("bone", 0.6f), ("cactus_fruit", 0.2f), ("ancient_coin", 0.08f)) },
            new() { Id = "lantern_eel", Name = "Lantern Eel", Health = 100, Damage = 17, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "ember", Drops = Loot(("glow_jelly", 0.4f), ("lamp_oil", 0.3f), ("sea_urchin", 0.2f), ("pearl", 0.04f)) },
            new() { Id = "steam_newt", Name = "Steam Newt", Health = 95, Damage = 15, Speed = 1.7f, Move = EnemyMove.Spit, Shot = "steam", Drops = Loot(("mineral_salts", 0.5f), ("sulfur", 0.2f), ("toad_skin", 0.2f)) },
            new() { Id = "icicle_stag", Name = "Icicle Stag", Health = 130, Damage = 20, Speed = 2.3f, Move = EnemyMove.Charge, Drops = Loot(("frost_ore", 0.35f), ("bone", 0.4f), ("wolf_pelt", 0.15f)) },
        ];

    private List<PopulationInfo> WildBeastPopulations()
        =>
        [
            new() { Area = "coast", Kind = "sand_skipper", Count = 6 },
            new() { Area = "isle", Kind = "coconut_crab", Count = 3 },
            new() { Area = "forest", Kind = "stag_beetle", Count = 4 },
            new() { Area = "marsh", Kind = "reed_piper", Count = 3 },
            new() { Area = "highlands", Kind = "cliff_lynx", Count = 4 },
            new() { Area = "dunes", Kind = "dune_jackal", Count = 7 },
            new() { Area = "seacave", Kind = "lantern_eel", Count = 3 },
            new() { Area = "hollow", Kind = "steam_newt", Count = 4 },
            new() { Area = "frostpeak", Kind = "icicle_stag", Count = 4 },
        ];

    private List<HappeningInfo> WildBeastHappenings()
        =>
        [
            new() { Id = "stag_moot", Area = "forest", Text = "The stag beetles are out in the old oaks, and they are not sharing.", Seasons = [Season.Summer], Beasts = [new() { Kind = "stag_beetle", Count = 5, Champion = true }] },
            new() { Id = "skipper_hatch", Area = "coast", Text = "The sand skippers have hatched all along the shore, and the whole beach is hopping.", Voice = new() { Villager = "finn", Text = "Sand skippers on the shore. Wear boots." }, Seasons = [Season.Summer], Beasts = [new() { Kind = "sand_skipper", Count = 9 }] },
            new() { Id = "crabs_down", Area = "isle", Text = "The coconut crabs have come down from the palms of Gull Isle, and are not in a hurry.", Seasons = [Season.Summer, Season.Fall], Beasts = [new() { Kind = "coconut_crab", Count = 3, Champion = true }] },
            new() { Id = "piper_choir", Area = "marsh", Text = "Reed pipers are playing in the marsh, and the mosquitoes are answering.", Lingers = 1, Lingering = "The reed pipers are still at it in the marsh.", Seasons = [Season.Spring, Season.Summer], Beasts = [new() { Kind = "reed_piper", Count = 3, Champion = true }] },
            new() { Id = "lynx_prowl", Area = "highlands", Text = "A lynx has been seen on the high crags, and then three more.", Lingers = 2, Lingering = "The lynxes are still about on the crags.", Voice = new() { Villager = "sable", Text = "Lynx on the crags. Keep your back to a wall." }, Seasons = [Season.Fall, Season.Winter], Beasts = [new() { Kind = "cliff_lynx", Count = 3, Champion = true }] },
            new() { Id = "jackal_pack", Area = "dunes", Text = "Jackals have come in off the dunes at dusk, and they are laughing about something.", Lingers = 1, Lingering = "The jackals are still about on the dunes.", Voice = new() { Villager = "samira", Text = "Jackals at dusk. I keep the wagons close." }, Seasons = [Season.Summer, Season.Fall], Beasts = [new() { Kind = "dune_jackal", Count = 8, Champion = true }] },
            new() { Id = "lantern_tide", Area = "seacave", Text = "The tide has brought lantern eels into the sea cave, and the walls glow.", Weathers = [Weather.Storm], Beasts = [new() { Kind = "lantern_eel", Count = 4, Champion = true }] },
            new() { Id = "newt_bask", Area = "hollow", Text = "The steam newts are out on the warm rocks of the hollow, steaming gently.", Seasons = [Season.Winter, Season.Spring], Beasts = [new() { Kind = "steam_newt", Count = 6 }] },
            new() { Id = "stag_rut", Area = "frostpeak", Text = "The icicle stags are in rut on Frostpeak, and not to be argued with.", Lingers = 1, Lingering = "The stags are still in rut on Frostpeak.", Seasons = [Season.Fall, Season.Winter], Beasts = [new() { Kind = "icicle_stag", Count = 4, Champion = true }] },
            new() { Id = "stag_crossing", Area = "glacier", Text = "A herd of icicle stags is crossing the Glacier Floes, and the ice rings under them.", Weight = 1, Beasts = [new() { Kind = "icicle_stag", Count = 5, Champion = true }] },
        ];

    private List<DelveInfo> WildBeastDelves()
        =>
        [
            new() { Id = "beetle_burrow", Floors = "mine", Text = "The miners found great horned beetles in the upper drifts, and left them to it.", Beasts = [new() { Kind = "stag_beetle", Count = 7 }] },
            new() { Id = "grave_jackals", Floors = "barrow", Text = "Jackals have got into the Sunken Barrow, drawn by something older than they are.", Beasts = [new() { Kind = "dune_jackal", Count = 6, Champion = true }] },
            new() { Id = "steam_leak", Floors = "vault", Text = "A pipe has split in the Undervault, and newts have come in for the warmth.", Weight = 1, Beasts = [new() { Kind = "steam_newt", Count = 5 }] },
        ];

    private List<HuntInfo> WildBeastHunts()
        =>
        [
            new() { Enemy = "sand_skipper", Goal = 30, Gift = "geode" },
            new() { Enemy = "coconut_crab", Goal = 12, Gift = "black_pearl" },
            new() { Enemy = "stag_beetle", Goal = 25, Gift = "topaz_ring" },
            new() { Enemy = "reed_piper", Goal = 15, Gift = "amethyst" },
            new() { Enemy = "cliff_lynx", Goal = 20, Gift = "gold_bar" },
            new() { Enemy = "dune_jackal", Goal = 30, Gift = "ruby" },
            new() { Enemy = "lantern_eel", Goal = 15, Gift = "pearl" },
            new() { Enemy = "steam_newt", Goal = 20, Gift = "topaz_ring" },
            new() { Enemy = "icicle_stag", Goal = 15, Gift = "diamond" },
        ];
}
