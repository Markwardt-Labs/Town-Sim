namespace Markwardt.TownSim;

/// <summary>The fish of every water and hour, the baits that call the shy ones, and the four great fish that follow one another.</summary>
internal sealed partial class Catalog
{
    private List<(string Id, string Name, int Price)> GoodsCatches { get; } =
    [
        ("pond_dace", "Pond Dace", 55),
        ("mirror_carp", "Mirror Carp", 140),
        ("river_chub", "River Chub", 50),
        ("silver_bream", "Silver Bream", 80),
        ("stone_loach", "Stone Loach", 65),
        ("lamprey", "Lamprey", 120),
        ("brook_trout", "Brook Trout", 85),
        ("peat_tench", "Peat Tench", 70),
        ("swamp_gar", "Swamp Gar", 150),
        ("sea_bream", "Sea Bream", 90),
        ("red_gurnard", "Red Gurnard", 110),
        ("sand_sole", "Sand Sole", 100),
        ("john_dory", "John Dory", 190),
        ("tarn_trout", "Tarn Trout", 95),
        ("arctic_whitefish", "Arctic Whitefish", 130),
        ("sand_catfish", "Sand Catfish", 110),
        ("oasis_shiner", "Oasis Shiner", 55),
        ("reef_angelfish", "Reef Angelfish", 150),
        ("reef_tang", "Reef Tang", 140),
        ("mangrove_snapper", "Mangrove Snapper", 160),
        ("ember_barb", "Ember Barb", 180),
        ("glacier_grayling", "Glacier Grayling", 150),
        ("moonlit_mola", "Moonlit Mola", 300),
        ("lantern_squid", "Lantern Squid", 220),
        ("cloud_loach", "Cloud Loach", 130),
        ("sprocket_carp", "Sprocket Carp", 200),
        ("geyser_trout", "Geyser Trout", 140),
        ("cavern_cod", "Cavern Cod", 120),
        ("lantern_pike", "Lantern Pike", 1600),
        ("bell_eel", "Bell Eel", 1700),
        ("rime_koi", "Rime Koi", 1900),
        ("crown_salmon", "Crown Salmon", 2400),
    ];

    private List<FishInfo> GoodsFish()
    {
        Season[] all = Seasons("SMFW");

        return
        [
            new() { Id = "pond_dace", Waters = ["settlement"], Seasons = Seasons("SM"), Length = 22, Difficulty = 26, Weight = 14 },
            new() { Id = "mirror_carp", Waters = ["settlement", "river"], Seasons = Seasons("FW"), Hours = [HourWindow.Dusk], Bait = "dough_ball", Length = 60, Difficulty = 44, Weight = 8 },
            new() { Id = "river_chub", Waters = ["river", "forest"], Seasons = Seasons("SMF"), Length = 30, Difficulty = 30, Weight = 14 },
            new() { Id = "silver_bream", Waters = ["river"], Seasons = Seasons("SM"), Hours = [HourWindow.Dawn, HourWindow.Dusk], Length = 34, Difficulty = 36, Weight = 12 },
            new() { Id = "stone_loach", Waters = ["river", "highlands"], Seasons = all, Weathers = [Weather.Rain], Length = 14, Difficulty = 34, Weight = 12 },
            new() { Id = "lamprey", Waters = ["river"], Seasons = Seasons("F"), Hours = [HourWindow.Night], Length = 55, Difficulty = 58, Weight = 8 },
            new() { Id = "brook_trout", Waters = ["forest", "highlands"], Seasons = Seasons("SMF"), Hours = [HourWindow.Dawn], Length = 28, Difficulty = 40, Weight = 12 },
            new() { Id = "peat_tench", Waters = ["marsh"], Seasons = Seasons("SMF"), Hours = [HourWindow.LateAfternoon], Length = 35, Difficulty = 36, Weight = 12 },
            new() { Id = "swamp_gar", Waters = ["marsh"], Seasons = Seasons("MF"), Hours = [HourWindow.Night], Bait = "river_shrimp", Length = 95, Difficulty = 56, Weight = 8 },
            new() { Id = "sea_bream", Waters = ["coast"], Seasons = Seasons("SMF"), Hours = [HourWindow.Midday], Length = 38, Difficulty = 38, Weight = 12 },
            new() { Id = "red_gurnard", Waters = ["coast"], Seasons = Seasons("FW"), Hours = [HourWindow.Dawn], Length = 36, Difficulty = 46, Weight = 10 },
            new() { Id = "sand_sole", Waters = ["coast", "headland"], Seasons = all, Length = 30, Difficulty = 42, Weight = 12 },
            new() { Id = "john_dory", Waters = ["coast"], Seasons = Seasons("SM"), Hours = [HourWindow.Dusk], Bait = "silk_fly", Length = 45, Difficulty = 58, Weight = 8 },
            new() { Id = "tarn_trout", Waters = ["highlands"], Seasons = Seasons("SMF"), Hours = [HourWindow.Dawn, HourWindow.Dusk], Length = 40, Difficulty = 44, Weight = 11 },
            new() { Id = "arctic_whitefish", Waters = ["frostpeak"], Seasons = Seasons("W"), Hours = [HourWindow.Midday], Weathers = [Weather.Snow], Length = 36, Difficulty = 48, Weight = 10 },
            new() { Id = "sand_catfish", Waters = ["dunes"], Seasons = Seasons("MF"), Hours = [HourWindow.Night], Bait = "dough_ball", Length = 60, Difficulty = 50, Weight = 10 },
            new() { Id = "oasis_shiner", Waters = ["dunes"], Seasons = Seasons("SM"), Hours = [HourWindow.Midday], Length = 12, Difficulty = 24, Weight = 16 },
            new() { Id = "reef_angelfish", Waters = ["isle"], Seasons = Seasons("SM"), Hours = [HourWindow.Midday], Length = 18, Difficulty = 44, Weight = 12 },
            new() { Id = "reef_tang", Waters = ["isle"], Seasons = all, Length = 24, Difficulty = 40, Weight = 12 },
            new() { Id = "mangrove_snapper", Waters = ["mangrove"], Seasons = Seasons("MF"), Hours = [HourWindow.Dusk], Length = 70, Difficulty = 52, Weight = 10 },
            new() { Id = "ember_barb", Waters = ["cinder"], Seasons = all, Bait = "ember_lure", Length = 40, Difficulty = 54, Weight = 10 },
            new() { Id = "glacier_grayling", Waters = ["glacier"], Seasons = Seasons("W"), Hours = [HourWindow.Dawn], Length = 44, Difficulty = 50, Weight = 10 },
            new() { Id = "moonlit_mola", Waters = ["sea"], Seasons = all, Hours = [HourWindow.Night], Length = 140, Difficulty = 62, Weight = 6 },
            new() { Id = "lantern_squid", Waters = ["seacave"], Seasons = all, Bait = "glow_grub", Length = 40, Difficulty = 50, Weight = 8 },
            new() { Id = "cloud_loach", Waters = ["skyholm"], Seasons = all, Hours = [HourWindow.Dawn], Length = 22, Difficulty = 40, Weight = 12 },
            new() { Id = "sprocket_carp", Waters = ["vault"], Seasons = all, Bait = "ember_lure", Length = 38, Difficulty = 56, Weight = 8 },
            new() { Id = "geyser_trout", Waters = ["hollow"], Seasons = all, Hours = [HourWindow.Midday], Length = 34, Difficulty = 46, Weight = 10 },
            new() { Id = "cavern_cod", Waters = ["mine"], Seasons = all, Length = 42, Difficulty = 48, Weight = 10 },
            new() { Id = "lantern_pike", Waters = ["river"], Seasons = Seasons("F"), Hours = [HourWindow.Night], Weathers = [Weather.Rain], Bait = "silk_fly", After = "glass_sturgeon", Length = 210, Difficulty = 93, Weight = 1, Legendary = true },
            new() { Id = "bell_eel", Waters = ["coast"], Seasons = Seasons("FW"), Hours = [HourWindow.Night], Weathers = [Weather.Storm], Bait = "spawn_bait", After = "lantern_pike", Length = 280, Difficulty = 95, Weight = 1, Legendary = true },
            new() { Id = "rime_koi", Waters = ["frostpeak"], Seasons = Seasons("W"), Hours = [HourWindow.Dawn], Weathers = [Weather.Snow], Bait = "curd_bait", After = "bell_eel", Length = 150, Difficulty = 96, Weight = 1, Legendary = true },
            new() { Id = "crown_salmon", Waters = ["headland"], Seasons = Seasons("F"), Hours = [HourWindow.Dusk], Bait = "silk_fly", After = "rime_koi", Length = 230, Difficulty = 98, Weight = 1, Legendary = true },
        ];
    }

    private List<ItemInfo> GoodsFishItems()
        =>
        [
            .. GoodsCatches.Select(fish => new ItemInfo { Id = fish.Id, Name = fish.Name, Kind = ItemKind.Fish, Price = fish.Price, Fill = fish.Price >= 100 ? 60 : 40, Health = fish.Price >= 100 ? 8 : 5 }),
            new() { Id = "dough_ball", Name = "Dough Ball", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            new() { Id = "silk_fly", Name = "Silk Fly", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            new() { Id = "ember_lure", Name = "Ember Lure", Kind = ItemKind.Special, Price = 1, IsSupply = true },
        ];

    private List<RecipeInfo> GoodsFishRecipes()
        =>
        [
            new() { Output = "dough_ball", Count = 5, Ingredients = Cost(("barley_meal", 1), ("honey", 1)), Teacher = "finn" },
            new() { Output = "silk_fly", Count = 5, Ingredients = Cost(("silk", 1), ("feather", 2)), Teacher = "finn", Home = 2 },
            new() { Output = "ember_lure", Count = 5, Ingredients = Cost(("ember_shard", 1), ("fiber", 2)), Teacher = "finn", Home = 3 },
        ];

    private List<LoreInfo> GoodsLegends()
        =>
        [
            Page("legend_lantern_pike", "The Lantern Pike", "River legend", "After the Glass Sturgeon has been let go, the river keeps one more secret: on a wet autumn night a pike rises with a light along its back, and it will take only a silk fly drawn slowly through the dark."),
            Page("legend_bell_eel", "The Bell Eel", "Coast legend", "Fishers of the coast say the pike's light is a signal, and that a storm night answers it: something long and slow rings under the swell, and it takes a clutch of spawn bait before it will come to the surface."),
            Page("legend_rime_koi", "The Rime Koi", "Highland legend", "Where the mountain tarns freeze at dawn, a koi the color of frost lies under the ice. It follows the coast's bell by the old stories, and takes curd bait for its trouble."),
            Page("legend_crown_salmon", "The Crown Salmon", "Headland legend", "The last of the four runs the cold water off Gannet Head at dusk in the fall, wearing a ring of silver along its brow. Those who have seen the other three say it is the one that was always meant to be landed."),
        ];
}
