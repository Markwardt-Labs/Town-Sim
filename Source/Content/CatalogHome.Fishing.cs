namespace Markwardt.TownSim;

/// <summary>The fishing rods and tackle, how each fish fights, the new enchantments and the gear that waits on a favor.</summary>
internal sealed partial class Catalog
{
    private string[] HomeGearRows { get; } =
    [
        "quick_hook|Quick Hook|Tackle|320|CatchBar|10|the catch bar is a tenth larger|iron_bar:1,cork_float:2,rope:1|finn|1",
        "wide_float|Wide Float|Tackle|420|CatchBar|16|the catch bar is a sixth larger|cork_float:4,tar_pitch:2,silk:1|finn|2",
        "baited_barb|Baited Barb|Tackle|160|BaitSave|20|a bait now and then stays on the hook|iron_bar:1,bait:5,rope:1|finn|1",
        "lure_case|Lure Case|Tackle|640|BaitSave|35|a bait often stays on the hook|iron_bar:2,tanned_leather:1,bait:10|finn|2",
        "ripple_reel|Ripple Reel|Tackle|760|BiteSpeed|25|fish take the bait much sooner|copper_bar:2,silk:1,glow_jelly:2|finn|2",
        "tide_charm|Tide Charm|Tackle|880|CatchBar|22|the catch bar is over a fifth larger|pearl:2,silk:2,sea_salt:3|finn|3",
        "driftwood_ring|Driftwood Ring|Ring|440|BaitSave|15|a bait now and then stays on the hook|driftwood:6,copper_bar:1,rope:2|finn|1",
        "scholars_ring|Scholar's Ring|Ring|560|Studious|10|practice in every skill counts for a tenth more|gold_bar:1,feather:4,amethyst:1|cassius|1",
        "dreamers_charm|Dreamer's Charm|Ring|480|Comfort|25|a night's sleep leaves you less hungry|wool:6,moonstone:1,copper_bar:1|teasel|1",
        "cinder_boots|Cinderwalker Boots|Boots|2900|Stride|18|you walk much faster, and wake a little less hungry|slag_plate:2,salamander_hide:4,tanned_leather:2|bram|3",
        "legend_spool|Legend Spool|Tackle|3600|CatchEase|18|fish put up hardly any fight|grandmaster_spool:1,tidewarden:1,kraken_ink:2|finn|3",
        "seamless_apron|Seamless Apron|Armor|3300|FreeCook|16|a meal often costs nothing to make|gilded_vestments:1,gilded_pastry:1,saffron:3|juniper|3",
        "mastersmith_ring|Mastersmith's Ring|Ring|3500|ArtisanLuck|22|a machine often gives one more|tidecaller_ring:1,mythril_plate:1,aether_cell:1|tamsin|3",
        "orchard_signet|Orchard Signet|Ring|3200|OrchardLuck|28|fruit trees often give one more fruit|worldroot_ring:1,dragonfruit:3,mango:3|hazel|3",
    ];

    private string[] HomeQuestRows { get; } =
    [
        "grandmaster_spool|finn_light",
        "emberhearth_charm|juniper_songs",
        "worldroot_ring|marigold_glass",
        "tidecaller_ring|finn_boat",
        "stormwalker_boots|tamsin_workshop",
        "gilded_vestments|tamsin_loom",
        "legend_spool|finn_roads",
        "seamless_apron|juniper_songs",
        "mastersmith_ring|tamsin_workshop",
        "orchard_signet|hazel_stable",
        "cinder_boots|bram_ice",
    ];

    private IEnumerable<(ItemInfo Item, GearInfo Gear, RecipeInfo Recipe)> HomeGearPieces()
        => HomeGearRows.Select(row =>
        {
            string[] part = row.Split('|');
            ItemInfo item = new() { Id = part[0], Name = part[1], Kind = Enum.Parse<ItemKind>(part[2]), Price = int.Parse(part[3]) };
            GearInfo gear = new() { Item = part[0], Effect = Enum.Parse<GearEffect>(part[4]), Amount = int.Parse(part[5]), Telling = part[6] };
            RecipeInfo recipe = new()
            {
                Output = part[0],
                Ingredients = Ingredients(part[7]),
                Teacher = part[8],
                Home = int.Parse(part[9]),
                Quest = HomeQuestRows.Select(quest => quest.Split('|')).Where(quest => quest[0] == part[0]).Select(quest => quest[1]).FirstOrDefault(),
            };

            return (item, gear, recipe);
        });

    private RecipeInfo HomeQuested(RecipeInfo recipe)
        => HomeQuestRows.Select(quest => quest.Split('|')).FirstOrDefault(quest => quest[0] == recipe.Output) is { } found && recipe.Quest is null ? recipe with { Quest = found[1] } : recipe;

    private List<ItemInfo> HomeRodItems()
        =>
        [
            new() { Id = "rod_5", Name = "Silkwood Rod", Kind = ItemKind.Tool, Price = 9000 },
            new() { Id = "rod_6", Name = "Tidecaller Rod", Kind = ItemKind.Tool, Price = 16000 },
            new() { Id = "rod_7", Name = "Stormline Rod", Kind = ItemKind.Tool, Price = 26000 },
        ];

    private List<RodInfo> HomeRodList()
        =>
        [
            new() { Item = "rod", Ease = 0, Telling = "An even rod." },
            new() { Item = "rod_1", Ease = 12, Telling = "An even rod; fish put up less of a fight." },
            new() { Item = "rod_2", Ease = 24, Telling = "An even rod; fish put up less of a fight." },
            new() { Item = "rod_3", Ease = 36, Telling = "An even rod; fish put up less of a fight." },
            new() { Item = "rod_4", Ease = 48, Telling = "An even rod; fish put up far less of a fight." },
            new() { Item = "rod_5", Ease = 52, Lift = 1.3f, Capacity = 2, Telling = "Quick to answer. A bait lasts 2 bites." },
            new() { Item = "rod_6", Ease = 56, Bar = 0.25f, Lift = 0.8f, Capacity = 3, Telling = "Slow to answer, with a wide catch bar. A bait lasts 3 bites." },
            new() { Item = "rod_7", Ease = 62, Bar = 0.15f, Lift = 1.1f, Capacity = 4, Telling = "Steady, with a wider catch bar. A bait lasts 4 bites." },
        ];

    private List<RecipeInfo> HomeRodRecipes()
        =>
        [
            new() { Output = "rod_5", Ingredients = Ingredients("rod_4:1,silk:3,hardwood:12,rope:6"), Teacher = "finn", Home = 2 },
            new() { Output = "rod_6", Ingredients = Ingredients("rod_5:1,pearl:3,steel_bar:2,sea_salt:6"), Teacher = "finn", Home = 3, Quest = "finn_light" },
            new() { Output = "rod_7", Ingredients = Ingredients("rod_6:1,kraken_ink:2,mythril_bar:2,llama_cloth:2"), Teacher = "finn", Home = 3, Quest = "finn_roads" },
        ];

    private string HomeBehaviors { get; } =
        "Darting:sunfish trout brook_trout golden_trout grayling pond_dace dawn_roach sardine smelt river_chub lode_minnow frost_dace cloud_minnow oasis_shiner sky_shiner sand_darter blenny bluegill ember_barb snowmelt_trout tarn_trout geyser_trout glacier_grayling reef_tang"
        + "|Sinking:catfish carp mirror_carp glass_carp sturgeon glass_sturgeon cod cavern_cod burbot lake_trout gloom_tench peat_tench flounder sand_sole mudfish mudskipper sand_catfish hollow_catfish bog_bream silver_bream sea_bream wreck_grouper octopus deep_squid lantern_squid lanternfish moonlit_mola cinder_carp brass_coelacanth cave_fish cave_blindfish bog_king"
        + "|Running:salmon crown_salmon tuna marlin silver_marlin pike lantern_pike reed_pickerel mackerel gannet_mackerel corsair_barracuda mangrove_tarpon snapper tide_snapper thunder_snapper mangrove_snapper walleye rain_bass red_gurnard armored_gar swamp_gar"
        + "|Bursting:pufferfish clownfish parrotfish isle_parrotfish wrasse reef_angelfish john_dory moon_shad perch oasis_perch char glow_char ice_char"
        + "|Erratic:eel conger lamprey dune_eel dusk_eel bell_eel lamp_eel magma_eel stone_loach ore_loach steam_loach cloud_loach spring_loach snakehead glowfish gearfin sprocket_carp cutlass_fish"
        + "|Rising:icefish floe_sprat sky_ray snow_ghost glacier_icefish arctic_whitefish rime_cod rime_koi noon_sunfish harbor_mullet oasis_tilapia koi mosaic_koi emperor_koi moat_chub"
        + "|Swaying:tidewarden legend_fish ironjaw bass copper_koi";

    private FishBehavior HomeBehaviorOf(FishInfo fish)
        => HomeBehaviors.Split('|').Select(group => group.Split(':')).Where(group => group[1].Split(' ').Contains(fish.Id)).Select(group => Enum.Parse<FishBehavior>(group[0])).FirstOrDefault();

    private List<EnchantInfo> HomeEnchants()
        =>
        [
            new() { Id = "bounty", Name = "Bounty Furrow", Tool = "hoe", Gem = "topaz", Count = 2, Gold = 700, Description = "Harvests now and then give one more." },
            new() { Id = "dewkeeper", Name = "Dewkeeper", Tool = "watering_can", Gem = "emerald", Count = 1, Gold = 600, Description = "Harvests now and then give one more." },
            new() { Id = "rainmaker", Name = "Rainmaker", Tool = "watering_can", Gem = "diamond", Count = 1, Gold = 1200, Description = "Seeds come back more often." },
            new() { Id = "timberwise", Name = "Timberwise", Tool = "axe", Gem = "topaz", Count = 2, Gold = 700, Description = "Every felled tree gives 3 more wood." },
            new() { Id = "foragers_eye", Name = "Forager's Eye", Tool = "axe", Gem = "emerald", Count = 1, Gold = 800, Description = "Wild finds double more often." },
            new() { Id = "veinseeker", Name = "Veinseeker", Tool = "pickaxe", Gem = "topaz", Count = 2, Gold = 900, Description = "A seam now and then gives one more piece." },
            new() { Id = "gemhunter", Name = "Gemhunter", Tool = "pickaxe", Gem = "diamond", Count = 1, Gold = 1400, Description = "Gems sell for more." },
            new() { Id = "cleaver", Name = "Cleaver", Tool = "weapon", Gem = "topaz", Count = 2, Gold = 900, Description = "Your sword and your arrows hit harder." },
            new() { Id = "warding", Name = "Warding", Tool = "weapon", Gem = "emerald", Count = 2, Gold = 1100, Description = "Monsters and bombs hurt you less." },
            new() { Id = "silkcast", Name = "Silkcast", Tool = "rod", Gem = "topaz", Count = 2, Gold = 800, Description = "Fish bite much sooner." },
            new() { Id = "steadyline", Name = "Steadyline", Tool = "rod", Gem = "ruby", Count = 1, Gold = 900, Description = "Fish put up less of a fight." },
            new() { Id = "baitsaver", Name = "Baitsaver", Tool = "rod", Gem = "amethyst", Count = 2, Gold = 700, Description = "A bait often stays on the hook." },
            new() { Id = "wide_net", Name = "Wide Bar", Tool = "rod", Gem = "pearl", Count = 1, Gold = 1000, Description = "The catch bar is a fifth larger." },
        ];

    private IEnumerable<(string Id, BonusInfo Bonus)> HomeEnchantBonuses()
        =>
        [
            ("bounty", new(GearEffect.HarvestLuck, 8)),
            ("dewkeeper", new(GearEffect.HarvestLuck, 6)),
            ("rainmaker", new(GearEffect.SeedLuck, 18)),
            ("timberwise", new(GearEffect.WoodLuck, 3)),
            ("foragers_eye", new(GearEffect.ForageLuck, 10)),
            ("veinseeker", new(GearEffect.OreLuck, 10)),
            ("gemhunter", new(GearEffect.GemPrice, 10)),
            ("cleaver", new(GearEffect.Might, 3)),
            ("warding", new(GearEffect.Guard, 8)),
            ("silkcast", new(GearEffect.BiteSpeed, 25)),
            ("steadyline", new(GearEffect.CatchEase, 6)),
            ("baitsaver", new(GearEffect.BaitSave, 30)),
            ("wide_net", new(GearEffect.CatchBar, 20)),
        ];
}
