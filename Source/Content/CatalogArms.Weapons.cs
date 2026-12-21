namespace Markwardt.TownSim;

/// <summary>The classes of weapon and every weapon in them, with the gear chains they are made along.</summary>
internal sealed partial class Catalog
{
    private List<WeaponClassInfo> ArmsClasses()
        =>
        [
            new() { Id = "sword", Name = "Sword", Shape = WeaponShape.Arc, Reach = 1.8f, Spread = 0.35f, Swing = 0.32f, Charge = 0.9f, Special = "Whirl", Surge = 1.3f, Animation = "slash", Trail = "arc" },
            new() { Id = "cleaver", Name = "Cleaver", Shape = WeaponShape.Arc, Reach = 1.9f, Spread = 0f, Windup = 0.12f, Swing = 0.5f, Knock = 1.3f, Stagger = 0.35f, Charge = 1.1f, Special = "Overhead Cleave", Surge = 1.8f, Pierce = 50, Animation = "slash", Trail = "cleave" },
            new() { Id = "spear", Name = "Spear", Shape = WeaponShape.Thrust, Reach = 2.9f, Spread = 0.85f, Swing = 0.34f, Charge = 0.8f, Special = "Lunge", Surge = 1.5f, Animation = "thrust", Trail = "thrust" },
            new() { Id = "polearm", Name = "Polearm", Shape = WeaponShape.Spin, Reach = 2.3f, Spread = -1f, Windup = 0.1f, Swing = 0.6f, Knock = 1.2f, Charge = 1.2f, Special = "Vortex", Surge = 1.4f, Animation = "thrust", Trail = "spin" },
            new() { Id = "hammer", Name = "Hammer", Shape = WeaponShape.Slam, Reach = 2.1f, Spread = -1f, Windup = 0.35f, Swing = 0.7f, Cost = 4, Knock = 1.5f, Stagger = 0.5f, Charge = 1.3f, Special = "Quake", Surge = 1.6f, Animation = "hammer", Trail = "slam" },
            new() { Id = "dagger", Name = "Dagger Pair", Shape = WeaponShape.Flurry, Reach = 1.5f, Spread = 0.3f, Swing = 0.26f, Knock = 0.6f, Stagger = 0.15f, Hits = 2, Charge = 0.8f, Special = "Blade Dance", Surge = 2.2f, Animation = "slash", Trail = "flurry" },
            new() { Id = "whip", Name = "Whip", Shape = WeaponShape.Lash, Reach = 3.2f, Spread = 0.8f, Windup = 0.08f, Swing = 0.4f, Knock = 0.4f, Charge = 0.9f, Special = "Snare", Surge = 1.2f, Animation = "thrust", Trail = "lash" },
            new() { Id = "staff", Name = "Staff", Shape = WeaponShape.Bolt, Reach = 7f, Spread = 1f, Swing = 0.45f, Cost = 1, Charge = 1.2f, Special = "Nova", Surge = 1.4f, Animation = "bow", Trail = "bolt" },
            new() { Id = "bow", Name = "Bow", Shape = WeaponShape.Bolt, Reach = 8.5f, Spread = 1f, Swing = 0.45f, Charge = 1f, Special = "Power Shot", Surge = 2f, Animation = "bow", Trail = "bolt" },
            new() { Id = "crossbow", Name = "Crossbow", Shape = WeaponShape.Bolt, Reach = 10f, Spread = 1f, Swing = 0.9f, Charge = 1.3f, Special = "Overcharge", Surge = 1.2f, Animation = "bow", Trail = "bolt" },
            new() { Id = "shield", Name = "Shield", Shape = WeaponShape.Guard, Reach = 1.4f, Spread = 0.2f, Swing = 0.4f, Knock = 1.6f, Stagger = 0.6f, Charge = 0.25f, Special = "Parry", Surge = 1f, Animation = "hammer", Trail = "guard" },
        ];

    // Every row is id, name, class, tier, power, region, status, chance, materials, teacher and the home it needs, then the reach, the spread and the guard where they differ from the class.
    private string[] ArmsRows { get; } =
    [
        "bog_cutlass|Bog Cutlass|sword|2|26|marsh|bleed|15|croc_hide:3,iron_bar:2,rope:2|fenna|1",
        "tide_saber|Tide Saber|sword|3|36|sea|chill|15|bog_cutlass:1,serpent_scale:4,steel_bar:3,pearl:1|isolde|2",
        "frostbrand|Frostbrand|sword|4|46|glacier|chill|25|tide_saber:1,rime_shard:4,frost_bar:3|bram|3",
        "emberbrand|Emberbrand|sword|4|46|cinder|burn|25|tide_saber:1,cinder_core:2,obsidian:6|bram|3",
        "admiral_cutlass|Admiral's Cutlass|sword|4|48|headland|shock|20|tide_saber:1,admiral_compass:1,steel_bar:3|isolde|3",
        "hand_cleaver|Hand Cleaver|cleaver|1|20|forest|bleed|20|iron_bar:2,wood:10,rope:1|bram|0",
        "bone_cleaver|Bone Cleaver|cleaver|2|30|ruins|bleed|25|hand_cleaver:1,bone:8,boar_hide:2|bram|1",
        "claw_cleaver|Claw Cleaver|cleaver|3|42|coast|bleed|30|bone_cleaver:1,regent_claw:1,steel_bar:2|bram|2",
        "slag_cleaver|Slag Cleaver|cleaver|3|44|mine|burn|20|bone_cleaver:1,slag_plate:3,coal:6|bram|2",
        "titan_axe|Titan Axe|cleaver|4|58|cinder|weakened|30|slag_cleaver:1,titan_heart:1,steel_bar:3|bram|3",
        "hunting_spear|Hunting Spear|spear|1|18|forest||0|wood:8,iron_bar:1,boar_hide:1|sable|0",
        "trident|Trident|spear|3|40|sea|shock|15|hunting_spear:1,serpent_scale:3,steel_bar:2,shark_tooth:2|isolde|2",
        "halberd|Halberd|polearm|3|44|dunes|bleed|20|steel_bar:3,tomb_gilt:4,spirit_ash:2|cassius|2",
        "geyser_pike|Geyser Pike|polearm|4|56|hollow|burn|25|halberd:1,kettle_core:1,steel_bar:2|bram|3",
        "frost_pike|Frost Pike|polearm|4|54|glacier|chill|30|halberd:1,rime_shard:3,hoarfang_pelt:1|bram|3",
        "stormlance|Stormlance|polearm|5|66|sky|shock|30|frost_pike:1,skystone:3,mythril_bar:3|tamsin|3",
        "bone_mace|Bone Mace|hammer|1|28|ruins|weakened|15|bone:12,iron_bar:2|bram|0",
        "gravel_maul|Gravel Maul|hammer|2|38|mine|weakened|20|bone_mace:1,gravel_heart:1,plate_scrap:6,iron_bar:3|bram|1",
        "forge_hammer|Forge Hammer|hammer|3|48|vault|burn|25|gravel_maul:1,brass_bar:4,piston_rod:2,furnace_core:1|tamsin|2",
        "troll_maul|Troll Maul|hammer|3|52|river|weakened|30|gravel_maul:1,troll_tooth:1,steel_bar:3|bram|2",
        "tremor_maul|Tremor Maul|hammer|4|64|mine|weakened|40|forge_hammer:1,colossus_core:1,steel_bar:4|bram|3",
        "iron_daggers|Iron Daggers|dagger|1|8|settlement|bleed|20|iron_bar:2,tanned_leather:1|brisa|0",
        "venom_fangs|Venom Fangs|dagger|2|12|marsh|poison|35|iron_daggers:1,toad_skin:4,lichen_silk:2|fenna|1",
        "shade_knives|Shade Knives|dagger|3|17|ruins|weakened|30|venom_fangs:1,chancellor_signet:1,wisp_dust:4|odile|2",
        "razor_fans|Razor Fans|dagger|4|22|dunes|bleed|40|shade_knives:1,razor_wing:4,mythril_bar:2|odile|3",
        "rope_whip|Rope Whip|whip|1|14|river|bleed|10|rope:6,fiber:10,tanned_leather:1|brisa|0",
        "thorn_lash|Thorn Lash|whip|2|20|forest|poison|30|rope_whip:1,matron_heartwood:1,lichen_silk:2|elowen|1",
        "ember_whip|Ember Whip|whip|3|30|cinder|burn|30|thorn_lash:1,ember_shard:3,salamander_hide:2|pyra|2",
        "serpent_whip|Serpent Whip|whip|4|40|sea|shock|25|ember_whip:1,serpent_scale:6,silk:2|isolde|3",
        "apprentice_staff|Apprentice Staff|staff|1|16|highlands||0|hardwood:6,crystal:2|tamsin|0",
        "ember_rod|Ember Rod|staff|2|24|cinder|burn|35|apprentice_staff:1,ember_shard:3,crystal:2|pyra|1",
        "rime_wand|Rime Wand|staff|3|34|glacier|chill|40|ember_rod:1,rime_shard:3,silk:2|ivar|2",
        "mire_staff|Mire Staff|staff|3|34|marsh|poison|40|apprentice_staff:1,mire_core:1,toad_skin:3|fenna|2",
        "storm_staff|Storm Staff|staff|4|44|sky|shock|40|rime_wand:1,skystone:3,wisp_dust:4|tamsin|3",
        "longbow|Longbow|bow|2|20|forest||0|hardwood:6,silk:2,tanned_leather:1|brisa|1",
        "ember_longbow|Ember Longbow|bow|3|28|cinder|burn|30|longbow:1,ember_shard:3,salamander_hide:1|pyra|2",
        "storm_longbow|Storm Longbow|bow|3|30|highlands|shock|30|longbow:1,roc_plume:1,silk:2|brisa|2",
        "hand_crossbow|Hand Crossbow|crossbow|2|30|settlement||0|iron_bar:3,coil_spring:2,wood:10|tamsin|1",
        "heavy_crossbow|Heavy Crossbow|crossbow|3|44|vault||0|hand_crossbow:1,steel_bar:3,piston_rod:2,coil_spring:3|tamsin|2",
        "wyrm_crossbow|Wyrm Crossbow|crossbow|4|58|mine|bleed|25|heavy_crossbow:1,wyrm_scale:3,mythril_bar:2|tamsin|3",
        "buckler|Buckler|shield|1|6|settlement||0|wood:12,iron_bar:2|rowan|0|||30",
        "kite_shield|Kite Shield|shield|2|9|ruins||0|buckler:1,iron_bar:4,tanned_leather:2|bram|1|||50",
        "carapace_shield|Carapace Shield|shield|3|12|dunes||0|kite_shield:1,queen_carapace:1,scarab_shell:4|bram|2|||60",
        "tower_shield|Tower Shield|shield|3|11|vault||0|kite_shield:1,steel_bar:4,plate_scrap:6|bram|2|||90",
        "drake_shield|Drake Shield|shield|4|16|volcano|burn|30|tower_shield:1,drake_fang:1,salamander_hide:3|bram|3|||80",
    ];

    private List<WeaponInfo> ArmsWeapons()
    {
        List<WeaponInfo> weapons =
        [
            .. Enumerable.Range(0, 5).Select(tier => new WeaponInfo { Item = tier == 0 ? "sword" : "sword_" + tier, Class = "sword", Power = 8 + (tier * 7), Tier = tier, Region = "settlement" }),
            new() { Item = "spear", Class = "spear", Power = 14, Tier = 1, Region = "settlement" },
            new() { Item = "war_hammer", Class = "hammer", Power = 30, Windup = 0, Tier = 2, Region = "mine" },
            new() { Item = "khopesh", Class = "sword", Power = 34, Reach = 2.1f, Spread = 0f, Tier = 3, Region = "dunes" },
            new() { Item = "gladius", Class = "sword", Power = 38, Reach = 2.2f, Spread = -0.2f, Tier = 3, Region = "forest" },
            new() { Item = "obsidian_blade", Class = "sword", Power = 44, Reach = 2f, Spread = 0.2f, Tier = 4, Region = "cinder" },
            new() { Item = "bow", Class = "bow", Power = 12, Tier = 1, Region = "settlement" },
        ];

        foreach (string row in ArmsRows)
        {
            string[] part = row.Split('|');
            weapons.Add(new WeaponInfo
            {
                Item = part[0],
                Class = part[2],
                Tier = int.Parse(part[3]),
                Power = int.Parse(part[4]),
                Region = part[5],
                Status = part[6].Length == 0 ? null : part[6],
                Chance = int.Parse(part[7]),
                Block = part.Length > 11 && part[11].Length > 0 ? int.Parse(part[11]) : 0,
            });
        }

        return weapons;
    }

    private IEnumerable<ItemInfo> ArmsItems()
        => [.. ArmsRows.Select(row => row.Split('|')).Select(part => new ItemInfo { Id = part[0], Name = part[1], Kind = ItemKind.Tool }), .. ArmsMaterials()];

    private IEnumerable<RecipeInfo> ArmsRecipes()
        => [.. ArmsRows.Select(row => row.Split('|')).Select(part => new RecipeInfo
        {
            Output = part[0],
            Ingredients = part[8].Split(',').Select(entry => entry.Split(':')).Where(entry => !ArmsRows.Any(row => row.StartsWith(entry[0] + "|", StringComparison.Ordinal))).ToDictionary(entry => entry[0], entry => int.Parse(entry[1])),
            Teacher = part[9],
            Home = int.Parse(part[10]),
        }), .. ArmsSupplyRecipes()];
}
