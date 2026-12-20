namespace Markwardt.TownSim;

/// <summary>The fish that bite only at certain hours, in certain weather or on certain bait, the baits that call them, and the great fish with their stories.</summary>
internal sealed partial class Catalog
{
    private static readonly string waterMeals =
        """
        eel_skewers: Angler
        snapper_stew: Angler Hearty
        char_smoke_plate: Angler Sight
        shad_roll: Angler
        """;

    private List<(string Id, string Name, int Price)> WaterCatches { get; } =
    [
        ("dawn_roach", "Dawn Roach", 70),
        ("noon_sunfish", "Noon Sunfish", 85),
        ("dusk_eel", "Dusk Eel", 150),
        ("moon_shad", "Moon Shad", 130),
        ("glow_char", "Glow Char", 190),
        ("rain_bass", "Rain Bass", 130),
        ("thunder_snapper", "Thunder Snapper", 230),
        ("snowmelt_trout", "Snowmelt Trout", 160),
        ("bog_bream", "Bog Bream", 90),
        ("reed_pickerel", "Reed Pickerel", 100),
        ("mosaic_koi", "Mosaic Koi", 210),
        ("oasis_tilapia", "Oasis Tilapia", 110),
        ("tide_snapper", "Tide Snapper", 140),
        ("harbor_mullet", "Harbor Mullet", 80),
        ("gannet_mackerel", "Gannet Mackerel", 120),
        ("spring_loach", "Hot Spring Loach", 125),
        ("ice_char", "Ice Hole Char", 175),
        ("sky_shiner", "Sky Shiner", 160),
        ("cave_blindfish", "Pale Blindfish", 145),
        ("isle_parrotfish", "Isle Parrotfish", 135),
        ("corsair_barracuda", "Barracuda", 180),
        ("mangrove_tarpon", "Silver Tarpon", 220),
        ("glacier_icefish", "Glacier Icefish", 170),
        ("glass_sturgeon", "Glass Sturgeon", 1500),
        ("bog_king", "Bog King", 1400),
        ("silver_marlin", "Silver Marlin", 2200),
        ("snow_ghost", "Snow Ghost", 1800),
    ];

    private List<FishInfo> WaterFish()
    {
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];
        Season[] warm = [Season.Spring, Season.Summer];
        Season[] summer = [Season.Summer];
        Season[] winter = [Season.Winter];
        Season[] wet = [Season.Spring, Season.Fall];
        Season[] late = [Season.Summer, Season.Fall];

        return
        [
            new() { Id = "dawn_roach", Waters = ["river"], Seasons = warm, Hours = [HourWindow.Dawn], Length = 24, Difficulty = 28, Weight = 14 },
            new() { Id = "noon_sunfish", Waters = ["settlement"], Seasons = summer, Hours = [HourWindow.Midday], Length = 20, Difficulty = 30, Weight = 14 },
            new() { Id = "dusk_eel", Waters = ["river", "marsh"], Seasons = late, Hours = [HourWindow.Dusk], Length = 70, Difficulty = 50, Weight = 10 },
            new() { Id = "moon_shad", Waters = ["river", "settlement"], Seasons = all, Hours = [HourWindow.Night], Length = 40, Difficulty = 42, Weight = 12 },
            new() { Id = "glow_char", Waters = ["forest", "highlands"], Seasons = winter, Hours = [HourWindow.Night], Length = 45, Difficulty = 52, Weight = 10 },
            new() { Id = "rain_bass", Waters = ["river", "settlement", "forest"], Seasons = wet, Weathers = [Weather.Rain], Length = 38, Difficulty = 38, Weight = 14 },
            new() { Id = "thunder_snapper", Waters = ["coast"], Seasons = late, Weathers = [Weather.Storm], Length = 60, Difficulty = 58, Weight = 8 },
            new() { Id = "snowmelt_trout", Waters = ["highlands", "frostpeak"], Seasons = winter, Weathers = [Weather.Snow], Length = 40, Difficulty = 44, Weight = 12 },
            new() { Id = "bog_bream", Waters = ["marsh"], Seasons = summer, Hours = [HourWindow.LateAfternoon], Length = 30, Difficulty = 34, Weight = 14 },
            new() { Id = "reed_pickerel", Waters = ["marsh"], Seasons = wet, Hours = [HourWindow.Dawn, HourWindow.Dusk], Length = 45, Difficulty = 38, Weight = 12 },
            new() { Id = "mosaic_koi", Waters = ["ruins"], Seasons = warm, Hours = [HourWindow.Midday], Length = 50, Difficulty = 48, Weight = 8 },
            new() { Id = "oasis_tilapia", Waters = ["dunes"], Seasons = all, Hours = [HourWindow.Midday], Length = 28, Difficulty = 36, Weight = 14 },
            new() { Id = "tide_snapper", Waters = ["coast"], Seasons = warm, Hours = [HourWindow.Dawn], Bait = "river_shrimp", Length = 55, Difficulty = 46, Weight = 12 },
            new() { Id = "harbor_mullet", Waters = ["coast"], Seasons = [Season.Spring], Hours = [HourWindow.LateAfternoon], Length = 35, Difficulty = 32, Weight = 14 },
            new() { Id = "gannet_mackerel", Waters = ["headland"], Seasons = [Season.Fall], Hours = [HourWindow.Dusk], Length = 38, Difficulty = 40, Weight = 14 },
            new() { Id = "spring_loach", Waters = ["hollow"], Seasons = all, Hours = [HourWindow.Dusk, HourWindow.Night], Length = 20, Difficulty = 36, Weight = 14 },
            new() { Id = "ice_char", Waters = ["frostpeak"], Seasons = winter, Hours = [HourWindow.Dawn], Bait = "curd_bait", Length = 45, Difficulty = 50, Weight = 10 },
            new() { Id = "sky_shiner", Waters = ["skyholm"], Seasons = all, Hours = [HourWindow.Midday], Length = 30, Difficulty = 42, Weight = 14 },
            new() { Id = "cave_blindfish", Waters = ["seacave"], Seasons = all, Bait = "glow_grub", Length = 22, Difficulty = 48, Weight = 14 },
            new() { Id = "isle_parrotfish", Waters = ["isle"], Seasons = summer, Hours = [HourWindow.LateAfternoon], Length = 50, Difficulty = 40, Weight = 14 },
            new() { Id = "corsair_barracuda", Waters = ["corsair"], Seasons = all, Hours = [HourWindow.Night], Length = 90, Difficulty = 56, Weight = 12 },
            new() { Id = "mangrove_tarpon", Waters = ["mangrove"], Seasons = late, Hours = [HourWindow.Dusk], Bait = "spawn_bait", Length = 110, Difficulty = 60, Weight = 10 },
            new() { Id = "glacier_icefish", Waters = ["glacier"], Seasons = all, Hours = [HourWindow.Dawn], Length = 50, Difficulty = 48, Weight = 14 },
            new() { Id = "glass_sturgeon", Waters = ["river"], Seasons = [Season.Spring], Hours = [HourWindow.Dawn], Weathers = [Weather.Rain], Length = 190, Difficulty = 92, Weight = 1, Legendary = true },
            new() { Id = "bog_king", Waters = ["marsh"], Seasons = summer, Hours = [HourWindow.Dusk], Bait = "river_shrimp", Length = 160, Difficulty = 90, Weight = 1, Legendary = true },
            new() { Id = "silver_marlin", Waters = ["sea"], Seasons = all, Hours = [HourWindow.Night], Length = 260, Difficulty = 95, Weight = 1, Legendary = true },
            new() { Id = "snow_ghost", Waters = ["highlands"], Seasons = winter, Hours = [HourWindow.Dawn], Weathers = [Weather.Snow], Bait = "curd_bait", Length = 140, Difficulty = 90, Weight = 1, Legendary = true },
        ];
    }

    private List<ItemInfo> WaterItems()
        =>
        [
            .. WaterCatches.Select(fish => new ItemInfo { Id = fish.Id, Name = fish.Name, Kind = ItemKind.Fish, Price = fish.Price, Fill = fish.Price >= 100 ? 60 : 40, Health = fish.Price >= 100 ? 8 : 5 }),
            new() { Id = "river_shrimp", Name = "River Shrimp", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            new() { Id = "glow_grub", Name = "Glow Grub", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            new() { Id = "curd_bait", Name = "Curd Bait", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            new() { Id = "spawn_bait", Name = "Spawn Bait", Kind = ItemKind.Special, Price = 1, IsSupply = true },
            Dish("eel_skewers", "Eel Skewers", 260, 340, 30),
            Dish("snapper_stew", "Snapper Stew", 330, 460, 40),
            Dish("char_smoke_plate", "Char Smoke Plate", 340, 420, 40),
            Dish("shad_roll", "Shad Roll", 240, 320, 28),
        ];

    private List<RecipeInfo> WaterRecipes()
        =>
        [
            new() { Output = "river_shrimp", Count = 5, Ingredients = Cost(("crayfish", 1), ("fiber", 1)), Teacher = "finn" },
            new() { Output = "glow_grub", Count = 5, Ingredients = Cost(("glowcap", 1), ("fiber", 1)), Teacher = "finn" },
            new() { Output = "curd_bait", Count = 5, Ingredients = Cost(("cheese", 1), ("fiber", 1)), Teacher = "finn", Home = 1 },
            new() { Output = "spawn_bait", Count = 5, Ingredients = Cost(("roe_sardine", 1), ("fiber", 1)), Teacher = "finn", Home = 2 },
            new() { Output = "eel_skewers", Ingredients = Cost(("dusk_eel", 1), ("onion", 1), ("pepper", 1)), Teacher = "finn" },
            new() { Output = "snapper_stew", Ingredients = Cost(("tide_snapper", 1), ("potato", 1), ("onion", 1)), Teacher = "halvard", Home = 1 },
            new() { Output = "char_smoke_plate", Ingredients = Cost(("glow_char", 1), ("onion", 1), ("honey", 1)), Teacher = "dace", Home = 1 },
            new() { Output = "shad_roll", Ingredients = Cost(("moon_shad", 1), ("rice", 1), ("seaweed", 1)), Teacher = "finn", Home = 1 },
        ];

    private List<LoreInfo> WaterLegends()
        =>
        [
            Page("legend_glass_sturgeon", "The Glass Sturgeon", "River legend", "On a rainy dawn in spring the river runs clear enough to count its stones, and the old anglers say the Glass Sturgeon rises then to look at the weather. It has been seen a hundred times and landed twice, and both times it was let go with a bow."),
            Page("legend_bog_king", "The Bog King", "Marsh legend", "Every dusk in high summer the marsh goes quiet for one long breath. The Bog King is under that quiet, broad as a door and patient as the mud, and it will only come up for a river shrimp dropped like an offering."),
            Page("legend_silver_marlin", "The Silver Marlin", "Sea legend", "Sailors who fish the dark water swear that a silver fish as long as a longboat circles under the stars, and that the moon is the only thing it respects. It has taken more lines than there are knots in the harbor."),
            Page("legend_snow_ghost", "The Snow Ghost", "Highland legend", "On a snowy dawn the mountain tarns skin over with white, and a paler shape moves beneath the skin. The Snow Ghost takes a cheese curd and nothing else, and it leaves no ripple, only a feeling of having been looked at."),
        ];
}
