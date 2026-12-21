namespace Markwardt.TownSim;

/// <summary>The new books, enchantments, collections, shared projects, favors, caravan goods and shop stock.</summary>
internal sealed partial class Catalog
{
    private string[] GoodsEnchantRows { get; } =
    [
        "verdant|Verdant Hoe|hoe|emerald|2|900|Harvests sometimes double.|HarvestLuck:5",
        "seedwise|Seedwise|hoe|topaz|2|700|Harvests sometimes give their seed back.|SeedLuck:6",
        "fruitful|Fruitful Can|watering_can|amethyst|2|800|Fruit trees sometimes give one more.|OrchardLuck:8",
        "bountiful_can|Bountiful Can|watering_can|ruby|1|900|Crops sell for a little more.|CropPrice:3",
        "timberlord|Timberlord|axe|ruby|2|900|Every tree gives 4 more wood.|WoodLuck:4",
        "wildcraft|Wildcraft|axe|topaz|2|700|Wild finds double a little more often.|ForageLuck:6",
        "lodestar|Lodestar|pickaxe|diamond|1|1500|Ore veins sometimes give one more.|OreLuck:8",
        "gemfinder|Gem Finder|pickaxe|emerald|2|1000|Gems and relics sell for a little more.|GemPrice:4",
        "bobbing|Bobbing Line|rod|topaz|2|700|Fish bite sooner.|BiteSpeed:12",
        "twinned|Twinned Hook|rod|pearl|1|900|Now and then two fish on one line.|TwinCatch:6",
        "bloodthirst|Bloodthirst|sword|ruby|2|1100|Blows heal you a little.|Lifesteal:1",
        "stalwart|Stalwart|sword|diamond|1|1500|You carry 20 more health.|Vitality:20",
    ];

    private List<EnchantInfo> GoodsEnchants()
        => [.. GoodsEnchantRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new EnchantInfo { Id = part[0], Name = part[1], Tool = part[2], Gem = part[3], Count = int.Parse(part[4]), Gold = int.Parse(part[5]), Description = part[6] };
        })];

    private IEnumerable<KeyValuePair<string, IReadOnlyList<BonusInfo>>> GoodsCivicBonuses()
        => GoodsEnchantRows
            .Select(row => row.Split('|'))
            .Select(part => KeyValuePair.Create(part[0], (IReadOnlyList<BonusInfo>)[.. part[7].Split(';').Select(entry => entry.Split(':')).Select(entry => new BonusInfo(Enum.Parse<GearEffect>(entry[0]), int.Parse(entry[1])))]))
            .Concat(GoodsCrewBonuses);

    private Dictionary<string, IReadOnlyList<BonusInfo>> GoodsCrewBonuses { get; } = new()
    {
        ["crew:granary_raising"] = [new(GearEffect.HarvestLuck, 4)],
        ["crew:smoke_row"] = [new(GearEffect.ArtisanLuck, 4)],
        ["crew:spice_market"] = [new(GearEffect.FoodPrice, 4)],
        ["crew:fish_weir"] = [new(GearEffect.FishPrice, 4), new(GearEffect.TwinCatch, 4)],
        ["crew:orchard_wall"] = [new(GearEffect.OrchardLuck, 8)],
        ["crew:windmill"] = [new(GearEffect.ArtisanPrice, 4), new(GearEffect.ArtisanLuck, 3)],
        ["crew:lantern_walk"] = [new(GearEffect.ForageLuck, 6)],
        ["crew:kitchen_garden"] = [new(GearEffect.FreeCook, 4)],
        ["crew:shaft_props"] = [new(GearEffect.OreLuck, 6)],
        ["crew:bounty_lodge"] = [new(GearEffect.Plunder, 8)],
    };

    private List<BookInfo> GoodsBooks()
        =>
        [
            new() { Id = "foragers_primer", Title = "The Forager's Primer", Effect = "Foraging takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Foraging, Hint = "It was pressed between the pages of a field guide.", Pace = 40 },
            new() { Id = "line_and_lure", Title = "Line and Lure", Effect = "Fishing takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Fishing, Hint = "It dried out on a dock post after a storm.", Pace = 30 },
            new() { Id = "duelists_notes", Title = "A Duelist's Notes", Effect = "Combat takes a tenth more practice.", Kind = BookEffect.Practice, Amount = 10, Skill = SkillKind.Combat, Hint = "A monster was carrying it, as if for study.", Pace = 50 },
            new() { Id = "heirloom_ledger", Title = "The Heirloom Ledger", Effect = "A harvest now and then leaves a seed behind.", Kind = BookEffect.Seeds, Amount = 8, Hint = "It was tucked behind a row of seed tins.", Pace = 90 },
        ];

    private List<string> GoodsCollectibles()
        => [.. GoodsSetRows.SelectMany(row => row.Split('|')[2].Split(',')).Distinct()];

    private string[] GoodsSetRows { get; } =
    [
        "river_catch|River Catch|pond_dace,mirror_carp,river_chub,silver_bream,stone_loach|900|dough_ball|10|Five fish that keep to still and slow water.",
        "coast_catch|Coast Catch|sea_bream,red_gurnard,sand_sole,john_dory,mangrove_snapper|1100|silk_fly|10|Five fish from the shallows by the shore.",
        "cold_catch|Cold Catch|tarn_trout,arctic_whitefish,glacier_grayling,brook_trout,moonlit_mola|1300|silk_fly|10|Five fish that only cold water raises.",
        "oasis_catch|Oasis Catch|sand_catfish,oasis_shiner,reef_angelfish,reef_tang,ember_barb|1500|ember_lure|10|Five fish from warm and distant water.",
        "deep_catch|Deep Catch|lantern_squid,cloud_loach,sprocket_carp,geyser_trout,cavern_cod|1700|ember_lure|10|Five fish from the odd corners of the world.",
        "legend_shelf|The Legend Shelf|lantern_pike,bell_eel,rime_koi,crown_salmon|3000|gold_bar|3|Four legends, each caught on the strength of the last.",
        "heirloom_basket|Heirloom Basket|heirloom_tomato,rainbow_carrot,blue_potato,sugar_snap|1400|gold_bar|1|Four crops no seed packet could promise.",
        "heirloom_bounty|Heirloom Bounty|scotch_bonnet,honeynut,striped_melon,sunchoke|1800|gold_bar|2|Four more crossings, kept true.",
        "new_orchard|The New Orchard|persimmon,guava,loquat,quince,kumquat,mulberry|1600|gold_bar|1|A fruit from every new tree.",
        "spice_shelf|The Spice Shelf|turmeric_powder,ground_cumin,ground_coriander,fenugreek_powder,chili_flakes|1200|gold_bar|1|Five jars, ground fine.",
        "strange_goods|Strange Goods|guinea_egg,peacock_plume,silk_cocoon,highland_milk,buffalo_milk,llama_wool|1500|gold_bar|1|Something from each of the newer animals.",
        "tropic_basket|Tropic Basket|taro,cassava,plantain,papaya,ginger,lemongrass|1300|gold_bar|1|Six roots and fruits that want warmth.",
        "granary_shelf|The Granary Shelf|barley,buckwheat,sorghum,chickpea,lentil|1000|gold_bar|1|Five grains and pulses, dry and sound.",
    ];

    private List<CollectionSet> GoodsSets()
        => [.. GoodsSetRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new CollectionSet { Id = part[0], Name = part[1], Items = part[2].Split(','), Money = int.Parse(part[3]), Reward = part[4], RewardCount = int.Parse(part[5]), Line = part[6] };
        })];

    private List<ItemInfo> GoodsExtraItems()
        => [];

    private List<CrewProjectInfo> GoodsCrewProjects()
        =>
        [
            new()
            {
                Id = "granary_raising", Name = "Raise a Granary", Text = "A dry loft for the grain.", Requires = "villager:hazel", Gold = 500, Gives = Cost(("barley_meal", 5)),
                Steps =
                [
                    new() { Id = "frame", Name = "Frame the loft", Role = "builder", Needs = Cost(("plank", 30), ("beam", 4)), Fee = 150 },
                    new() { Id = "threshing", Name = "Thresh the grain", Role = "farmer", Needs = Cost(("wheat", 20), ("barley", 10)), Fee = 100 },
                    new() { Id = "sacks", Name = "Stitch the sacks", Needs = Cost(("fiber", 30), ("rope", 6)) },
                ],
            },
            new()
            {
                Id = "smoke_row", Name = "Smoke Row", Text = "A row of racks and a long low chimney.", Requires = "villager:finn", Gold = 400, Gives = Cost(("hickory_cheese", 2)),
                Steps =
                [
                    new() { Id = "chimney", Name = "Lay the chimney", Role = "builder", Needs = Cost(("brick", 30), ("plank", 20)), Fee = 150 },
                    new() { Id = "fuel", Name = "Split the fuel", Role = "forager", Needs = Cost(("wood", 40)), Fee = 100 },
                    new() { Id = "salting", Name = "Salt the first batch", Role = "cook", Needs = Cost(("sea_salt", 6), ("trout", 3)), Fee = 150 },
                ],
            },
            new()
            {
                Id = "spice_market", Name = "Spice Market Stalls", Text = "Stalls under awnings for the road's spices.", Requires = "villager:samira", Gold = 600, Gives = Cost(("ground_cumin", 3)),
                Steps =
                [
                    new() { Id = "awnings", Name = "Raise the awnings", Role = "builder", Needs = Cost(("plank", 25), ("cloth", 1)), Fee = 150 },
                    new() { Id = "growing", Name = "Bring in the roots", Role = "farmer", Needs = Cost(("ginger", 6), ("turmeric", 6), ("cumin", 6)), Fee = 150 },
                    new() { Id = "grinding", Name = "Grind the first jars", Role = "cook", Needs = Cost(("chili_flakes", 4)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "fish_weir", Name = "Build a Fish Weir", Text = "A fence of stakes to turn the river's fish.", Requires = "villager:finn", Gold = 500, Gives = Cost(("dough_ball", 10)),
                Steps =
                [
                    new() { Id = "stakes", Name = "Drive the stakes", Role = "builder", Needs = Cost(("wood", 40), ("rope", 10)), Fee = 150 },
                    new() { Id = "test", Name = "Prove it with a catch", Role = "angler", Needs = Cost(("brook_trout", 3), ("river_chub", 3), ("mirror_carp", 2)), Fee = 200 },
                    new() { Id = "wicker", Name = "Weave the wicker", Role = "forager", Needs = Cost(("fiber", 30)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "orchard_wall", Name = "Orchard Wall and Gate", Text = "A low wall to keep the wind and the deer off the new trees.", Requires = "villager:hazel", Gold = 600, Gives = Cost(("quince", 4)),
                Steps =
                [
                    new() { Id = "wall", Name = "Lay the wall", Role = "builder", Needs = Cost(("stone", 60), ("plank", 20)), Fee = 150 },
                    new() { Id = "fruit", Name = "Bring the first fruit", Role = "farmer", Needs = Cost(("quince", 3), ("persimmon", 3), ("mulberry", 3)), Fee = 150 },
                    new() { Id = "toast", Name = "Pour the toast", Role = "brewer", Needs = Cost(("heather_ale", 2)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "windmill", Name = "Raise the Windmill", Text = "Sails, a millstone and a great deal of timber.", Requires = "villager:orrin", Gold = 900, Gives = Cost(("buckwheat_flour", 5)),
                Steps =
                [
                    new() { Id = "tower", Name = "Raise the tower", Role = "builder", Needs = Cost(("plank", 40), ("beam", 10), ("iron_bar", 6)), Fee = 200 },
                    new() { Id = "gears", Name = "Fit the gears", Role = "miner", Needs = Cost(("brass_cog", 4), ("coil_spring", 2)), Fee = 200 },
                    new() { Id = "grain", Name = "Grind the first grain", Role = "farmer", Needs = Cost(("barley", 10), ("buckwheat", 10)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "lantern_walk", Name = "Lantern Walk", Text = "Posts and lamps along the path to the woods.", Days = 3, Again = 14, Requires = "villager:lark", Gold = 300, Gives = Cost(("lamp_oil", 3)),
                Steps =
                [
                    new() { Id = "posts", Name = "Set the posts", Role = "builder", Needs = Cost(("wood", 20), ("rope", 6)), Fee = 100 },
                    new() { Id = "wicks", Name = "Twist the wicks", Role = "forager", Needs = Cost(("fiber", 20)), Fee = 100 },
                    new() { Id = "oil", Name = "Fill the lamps", Role = "brewer", Needs = Cost(("lamp_oil", 6)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "kitchen_garden", Name = "Kitchen Garden", Text = "Beds of herbs and roots by the tavern door.", Requires = "villager:juniper", Gold = 400, Gives = Cost(("lovage_salt", 2)),
                Steps =
                [
                    new() { Id = "beds", Name = "Dig the beds", Role = "builder", Needs = Cost(("wood", 30), ("clay", 10)), Fee = 100 },
                    new() { Id = "planting", Name = "Plant the herbs", Role = "farmer", Needs = Cost(("lemongrass", 4), ("ginger", 4), ("shallot", 4)), Fee = 150 },
                    new() { Id = "tasting", Name = "Taste the first pot", Role = "cook", Needs = Cost(("lovage_salt", 2), ("butter", 2)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "shaft_props", Name = "Shaft Props", Text = "Props, lamps and a measured line down the shaft.", Requires = "depth:8", Gold = 800, Gives = Cost(("crystal", 4)),
                Steps =
                [
                    new() { Id = "props", Name = "Set the props", Role = "builder", Needs = Cost(("beam", 8), ("iron_bar", 6)), Fee = 200 },
                    new() { Id = "cutting", Name = "Cut the first drift", Role = "miner", Needs = Cost(("steel_bar", 4), ("crystal", 6)), Fee = 200 },
                    new() { Id = "light", Name = "Light the shaft", Role = "brewer", Needs = Cost(("lamp_oil", 6)), Fee = 100 },
                ],
            },
            new()
            {
                Id = "bounty_lodge", Name = "Bounty Lodge", Text = "A hall where hunters hang their kills and mend their gear.", Requires = "villager:sable", Gold = 700, Gives = Cost(("bomb", 5)),
                Steps =
                [
                    new() { Id = "hall", Name = "Raise the hall", Role = "builder", Needs = Cost(("plank", 30), ("stone", 30)), Fee = 150 },
                    new() { Id = "forge", Name = "Hang the forge", Role = "miner", Needs = Cost(("iron_bar", 6)), Fee = 150 },
                    new() { Id = "board", Name = "Feed the first crew", Role = "cook", Needs = Cost(("bread", 6), ("cheese", 4)), Fee = 100 },
                ],
            },
        ];

    private string[] GoodsTaskRows { get; } =
    [
        "marigold_heirloom|marigold|Heirloom tomatoes for the stall|1|heirloom_tomato:3",
        "marigold_barley|marigold|Barley meal for the seed store|0|barley_meal:4",
        "finn_dough|finn|Dough balls for the lines|1|dough_ball:5",
        "finn_chub|finn|River chub for the smoker|0|river_chub:3",
        "finn_legend|finn|Proof of a legend|2|lantern_pike:1",
        "hazel_guinea|hazel|Guinea eggs for the table|0|guinea_egg:6",
        "hazel_silk|hazel|Silk for a fine ribbon|2|silk:2",
        "elowen_gentian|elowen|Gentian for a tonic|0|gentian:3",
        "elowen_aloe|elowen|Aloe gel for a salve|1|aloe_gel:2",
        "juniper_pie|juniper|Sweet potato pie for the tavern|1|sweet_potato_pie:2",
        "juniper_curry|juniper|Coconut curry for travelers|2|spiced_coconut_stew:2",
        "juniper_table|juniper|A hearthmaker's table|2|hearthmakers_table:1",
        "tamsin_brass|tamsin|A brass sprinkler to test|2|brass_sprinkler:1",
        "tamsin_line|tamsin|Silk line for a reel|1|silk_line:1",
        "rue_cloche|rue|Glass cloches for the nursery|1|glass_cloche:2",
        "orrin_flatbread|orrin|Gram flatbread for the crew|0|gram_flatbread:4",
        "orrin_boots|orrin|Delver's boots to try|2|delvers_boots:1",
        "samira_spice|samira|Spice for the road|1|ground_cumin:3,ground_coriander:3",
        "samira_rice|samira|Gilded rice for a client|2|gilded_rice:1",
        "teasel_cloth|teasel|Llama cloth for a coat|2|llama_cloth:2",
        "teasel_poncho|teasel|A llama poncho|2|llama_poncho:1",
        "ivar_stew|ivar|Glacier stew for the ice camp|2|glacier_stew:1",
        "pyra_curry|pyra|Cinder curry|2|cinder_curry:1",
        "mags_stew|mags|Crofter's stew for the watch|1|crofters_stew:3",
        "wren_bed|wren|A pet bed for the kennel|1|pet_bed:2",
        "bram_ring|bram|A ring to carry into the deep|2|leech_ring:1",
        "linden_ale|linden|Heather ale for the hives|2|heather_ale:2",
        "odile_bitters|odile|Gentian bitters for a tonic|2|gentian_bitters:2",
        "quest_worldroot|marigold|Quest for the worldroot ring|2|honeynut:2",
        "quest_tidecaller|finn|Quest for the tidecaller's ring|2|lantern_pike:1",
        "quest_emberhearth|juniper|Quest for the emberhearth charm|2|cinder_core:1",
        "quest_stormwalker|tamsin|Quest for the stormwalker boots|2|wyrm_scale:2",
        "quest_vestments|teasel|Quest for the gilded vestments|2|gold_bar:2,silk:2",
        "quest_spool|finn|Quest for the grandmaster spool|2|rime_koi:1",
    ];

    private string[] GoodsQuestOrder { get; } = ["quest_worldroot", "quest_tidecaller", "quest_emberhearth", "quest_stormwalker", "quest_vestments", "quest_spool"];

    private List<TaskInfo> GoodsTasks()
        => [.. GoodsTaskRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new TaskInfo { Id = part[0], Villager = part[1], Title = part[2], After = Array.IndexOf(GoodsQuestOrder, part[0]) is > 0 and int link ? [GoodsQuestOrder[link - 1]] : [], Home = int.Parse(part[3]), Needs = part[4].Split(',').Select(entry => entry.Split(':')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1])) };
        })];

    private List<ShopItem> GoodsCaravan()
        =>
        [
            .. Crops.Values.Where(crop => crop.Heirloom).Select(crop => Sells(crop.Id + "_seeds", crop.SeedPrice * 3, 1)),
            Sells("ember_lure", 40),
            Sells("silk_fly", 30),
        ];

    private Dictionary<string, List<ShopItem>> GoodsStock()
    {
        List<ShopItem> Seeds(int tier, params string[] crops)
            => [.. crops.Select(crop => Sells(crop + "_seeds", Crops[crop].SeedPrice, tier))];

        return new()
        {
            ["marigold"] =
            [
                .. Seeds(0, "barley", "buckwheat", "kohlrabi", "mustard_greens", "garden_pea", "green_bean", "shallot", "bok_choy"),
                .. Seeds(1, "rutabaga", "daikon", "rampion", "lovage", "gentian", "heather"),
                .. Seeds(2, "spaghetti_squash", "watermelon", "savoy_cabbage"),
                Sells("tin_scarecrow", 120), Sells("lantern_scarecrow", 260, 2), Sells("sticky_trap", 60), Sells("persimmon_sapling", 900), Sells("quince_sapling", 1100, 1), Sells("mulberry_sapling", 700),
            ],
            ["samira"] = [.. Seeds(1, "sorghum", "chickpea", "lentil", "fenugreek", "coriander", "cumin", "aloe")],
            ["isolde"] = [.. Seeds(1, "taro", "cassava", "plantain", "papaya", "lemongrass", "ginger", "turmeric", "sweet_potato", "jicama"), Sells("guava_sapling", 1000, 1), Sells("kumquat_sapling", 950, 1), Sells("loquat_sapling", 800, 1)],
            ["tamsin"] = [Sells("stove", 600), Sells("oven", 1400, 2), Sells("smokehouse", 700, 1), Sells("spice_rack", 300), Sells("bamboo_sprinkler", 160), Sells("brass_sprinkler", 900, 2), Sells("aether_sprinkler", 2200, 3), Sells("glass_cloche", 350, 1), Sells("owl_box", 160), Sells("drain_tile", 120)],
            ["finn"] = [Sells("eel_trap", 220), Sells("creel_pot", 260), Sells("trawl_net", 480, 2), Sells("dough_ball", 4), Sells("tin_bobber", 360), Sells("glow_float", 700, 1), Sells("twin_barb", 900, 2)],
            ["hazel"] = [Sells("pet_bowl", 60), Sells("herb_planter", 100)],
            ["mags"] = [Sells("apprentice_mail", 800, 1), Sells("marsh_boots", 840, 1), Sells("farmers_clogs", 700), Sells("larder_charm", 900, 1), Sells("lantern_charm", 800)],
            ["rowan"] = [Sells("window_box", 80), Sells("scratching_post", 90), Sells("flower_arch", 220, 1)],
            ["teasel"] = [Sells("gardeners_smock", 860, 1), Sells("chefs_whites", 1000, 2), Sells("silk_robe", 1800, 3)],
        };
    }
}
