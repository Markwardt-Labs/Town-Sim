namespace Markwardt.TownSim;

/// <summary>Dishes and drinks for a stomach that empties and for the heat, cold and dark of the far places, and what the valley counts about them.</summary>
internal sealed partial class Catalog
{
    private static readonly string hungerMeals =
        """
        pepper_porridge: Warmth
        cucumber_chill_soup: Coolness
        carrot_flatbread: Sight
        lantern_cordial: Sight
        warming_toddy: Warmth
        brazier_bread: Warmth Hearty
        minted_barley: Coolness Vigor
        blueberry_oat_bowl: Sight Speed
        long_haul_loaf: Hearty Speed
        fishers_breakfast: Angler Hearty
        ember_tea: Warmth Speed
        glacier_punch: Coolness Speed
        smoked_pepper_stew: Warmth Guard
        snowmelt_pudding: Coolness Hearty
        owl_eye_stew: Sight Miner
        night_milk: Sight Vigor
        peppered_trout: Angler Warmth
        forge_hash: Warmth Miner
        rimeberry_pie: Coolness Guard
        deepmine_draught: Sight Miner
        brass_flask_tonic: Hearty Warmth
        harvest_hotpot: Guard Hearty
        moonlit_dumplings: Sight Hearty Guard
        frost_hare_cordial: Coolness Vigor Hearty
        cold_cellar_stew: Guard Coolness Hearty
        caldera_feast: Warmth Might Guard
        glacier_bake: Coolness Guard Hearty
        deep_lantern_pie: Sight Miner Guard
        feast_platter: Hearty Fortune Vigor
        """;

    /// <inheritdoc />
    public IReadOnlyList<HungerLine> HungerLines { get; }

    /// <inheritdoc />
    public IReadOnlyList<DishRequestInfo> DishRequests { get; }

    private List<ItemInfo> HungerItems()
        =>
        [
            Dish("pepper_porridge", "Pepper Porridge", 140, 320, 30),
            Dish("cucumber_chill_soup", "Cucumber Chill Soup", 130, 300, 30),
            Dish("carrot_flatbread", "Carrot Flatbread", 150, 320, 30),
            Dish("lantern_cordial", "Lantern Cordial", 280, 220, 40),
            Dish("warming_toddy", "Warming Toddy", 260, 220, 40),
            Dish("brazier_bread", "Brazier Bread", 400, 520, 50),
            Dish("minted_barley", "Minted Barley", 380, 480, 55),
            Dish("blueberry_oat_bowl", "Blueberry Oat Bowl", 390, 500, 50),
            Dish("long_haul_loaf", "Long Haul Loaf", 340, 560, 40),
            Dish("fishers_breakfast", "Fisher's Breakfast", 420, 560, 50),
            Dish("ember_tea", "Ember Tea", 330, 260, 45),
            Dish("glacier_punch", "Glacier Punch", 340, 260, 45),
            Dish("smoked_pepper_stew", "Smoked Pepper Stew", 500, 600, 60),
            Dish("snowmelt_pudding", "Snowmelt Pudding", 500, 560, 60),
            Dish("owl_eye_stew", "Owl Eye Stew", 510, 600, 60),
            Dish("night_milk", "Night Milk", 520, 340, 65),
            Dish("peppered_trout", "Peppered Trout", 460, 520, 55),
            Dish("forge_hash", "Forge Hash", 600, 640, 70),
            Dish("rimeberry_pie", "Rimeberry Pie", 600, 640, 70),
            Dish("deepmine_draught", "Deepmine Draught", 560, 360, 70),
            Dish("brass_flask_tonic", "Brass Flask Tonic", 620, 380, 75),
            Dish("harvest_hotpot", "Harvest Hotpot", 580, 660, 65),
            Dish("moonlit_dumplings", "Moonlit Dumplings", 700, 700, 75),
            Dish("frost_hare_cordial", "Frost Hare Cordial", 680, 420, 85),
            Dish("cold_cellar_stew", "Cold Cellar Stew", 690, 720, 75),
            Dish("caldera_feast", "Caldera Feast", 640, 780, 90),
            Dish("glacier_bake", "Glacier Bake", 640, 760, 85),
            Dish("deep_lantern_pie", "Deep Lantern Pie", 640, 740, 85),
            Dish("feast_platter", "Feast Platter", 760, 800, 90),
        ];

    private string[] HungerDrinks()
        => ["lantern_cordial", "warming_toddy", "ember_tea", "glacier_punch", "night_milk", "deepmine_draught", "brass_flask_tonic", "frost_hare_cordial"];

    private List<RecipeInfo> HungerRecipes()
        =>
        [
            new() { Output = "pepper_porridge", Ingredients = Cost(("oats", 2), ("pepper", 1), ("milk", 1)), Teacher = "juniper" },
            new() { Output = "cucumber_chill_soup", Ingredients = Cost(("cucumber", 2), ("milk", 1), ("mint_herb", 1)), Teacher = "juniper" },
            new() { Output = "carrot_flatbread", Ingredients = Cost(("carrot", 2), ("flour", 1)), Teacher = "marigold" },
            new() { Output = "lantern_cordial", Ingredients = Cost(("elderflower", 2), ("carrot", 1), ("honey", 1)), Teacher = "elowen" },
            new() { Output = "warming_toddy", Ingredients = Cost(("honey", 1), ("apple", 1), ("ember_pepper", 1)), Teacher = "tobias" },
            new() { Output = "brazier_bread", Ingredients = Cost(("flour", 2), ("ember_pepper", 1), ("honey", 1)), Teacher = "marigold" },
            new() { Output = "minted_barley", Ingredients = Cost(("rice", 2), ("mint_herb", 2), ("honey", 1)), Teacher = "elowen" },
            new() { Output = "blueberry_oat_bowl", Ingredients = Cost(("blueberry", 2), ("oats", 1), ("honey", 1)), Teacher = "marigold" },
            new() { Output = "long_haul_loaf", Ingredients = Cost(("flour", 2), ("honey", 1), ("hazelnut", 1)), Teacher = "pell" },
            new() { Output = "fishers_breakfast", Ingredients = Cost(("trout", 1), ("flour", 1), ("egg", 1)), Teacher = "finn" },
            new() { Output = "ember_tea", Ingredients = Cost(("tea", 2), ("ember_chili", 1), ("honey", 2)), Teacher = "yarrow" },
            new() { Output = "glacier_punch", Ingredients = Cost(("frostberry", 2), ("lemon", 1), ("honey", 1)), Teacher = "ivar" },
            new() { Output = "smoked_pepper_stew", Ingredients = Cost(("pepper", 2), ("potato", 1), ("onion", 1), ("dried_mushrooms", 1)), Teacher = "hazel" },
            new() { Output = "snowmelt_pudding", Ingredients = Cost(("milk", 2), ("frostberry", 2), ("honey", 1)), Teacher = "hilde", Home = 1 },
            new() { Output = "owl_eye_stew", Ingredients = Cost(("carrot", 2), ("wild_mushroom", 2), ("onion", 1)), Teacher = "elowen" },
            new() { Output = "night_milk", Ingredients = Cost(("milk", 1), ("carrot", 1), ("lavender", 1), ("honey", 1)), Teacher = "ione", Home = 1 },
            new() { Output = "peppered_trout", Ingredients = Cost(("trout", 1), ("pepper", 1), ("potato", 1)), Teacher = "finn" },
            new() { Output = "forge_hash", Ingredients = Cost(("potato", 2), ("ember_chili", 1), ("onion", 1), ("garlic", 1)), Teacher = "bram" },
            new() { Output = "rimeberry_pie", Ingredients = Cost(("frostberry", 2), ("flour", 1), ("egg", 1), ("pine_nut", 1)), Teacher = "brisa", Home = 1 },
            new() { Output = "deepmine_draught", Ingredients = Cost(("glowcap", 1), ("mint_herb", 1), ("honey", 1)), Teacher = "orrin", Home = 1 },
            new() { Output = "brass_flask_tonic", Ingredients = Cost(("ember_chili", 1), ("honey", 1), ("ale", 1)), Teacher = "pyra", Home = 2 },
            new() { Output = "harvest_hotpot", Ingredients = Cost(("potato", 2), ("carrot", 1), ("onion", 1), ("cheese", 1)), Teacher = "juniper" },
            new() { Output = "moonlit_dumplings", Ingredients = Cost(("carrot", 2), ("flour", 1), ("milk", 1), ("lavender", 1)), Teacher = "ione", Home = 2 },
            new() { Output = "frost_hare_cordial", Ingredients = Cost(("ice_bloom", 1), ("honey", 1), ("milk", 1)), Teacher = "hilde", Home = 3 },
            new() { Output = "cold_cellar_stew", Ingredients = Cost(("winterroot", 2), ("potato", 1), ("onion", 1), ("cheese", 1)), Teacher = "brisa", Home = 3 },
            new() { Output = "caldera_feast", Ingredients = Cost(("ember_pepper", 2), ("rice", 2), ("saffron", 1), ("onion", 1)), Teacher = "pyra", Home = 3 },
            new() { Output = "glacier_bake", Ingredients = Cost(("winterroot", 2), ("cheese", 1), ("potato", 2), ("kale", 1)), Teacher = "hilde", Home = 3 },
            new() { Output = "deep_lantern_pie", Ingredients = Cost(("glowcap", 2), ("flour", 1), ("cheese", 1), ("onion", 1)), Teacher = "orrin", Home = 2 },
            new() { Output = "feast_platter", Ingredients = Cost(("egg", 2), ("cheese", 1), ("honey", 1), ("potato", 2)), Teacher = "samira", Home = 2 },
        ];

    private List<AchievementInfo> HungerAchievements()
        =>
        [
            Goal("warm_bellies", "Warm Bellies", "Eat 10 dishes that ward off heat", "meal_warmth", 10, 800),
            Goal("cool_heads", "Cool Heads", "Eat 10 dishes that ward off cold", "meal_coolness", 10, 800),
            Goal("well_lit", "Well Lit", "Eat 10 dishes that ward off the dark", "meal_sight", 10, 800),
            Goal("ward_meals", "Provisioned for Anything", "Eat 60 dishes against heat, cold or dark between you", "meal_wards", 60, 2500),
            Goal("three_at_once", "Three at a Sitting", "Eat 5 dishes that give three effects each", "triple_meals", 5, 1000),
            Goal("all_effects", "A Taste of Everything", "Feel every kind of meal effect", "buff_kinds", Enum.GetValues<BuffKind>().Length - 1, 2500),
            Goal("seasoned", "Seasoned Eater", "Eat 100 dishes that give an effect between you", "buffed_meals", 100, 1500),
            Goal("seasoned_vast", "A Well Fed Valley", "Eat 500 dishes that give an effect between you", "buffed_meals", 500, 4000),
            Goal("back_from_empty", "Back from Empty", "Eat with a stomach that had run dry", "starved_fed", 1, 600),
            Goal("fed_stranger", "Fed a Hungry Stranger", "Serve a traveler at the tavern supper", "strangers_fed", 1, 500),
            Goal("open_table", "An Open Table", "Serve 25 travelers at the tavern supper", "strangers_fed", 25, 2000),
            Goal("cinder_walker", "Cinder Walker", "Spend ten minutes in scorching heat warded by Warmth III", "warded_heat", 60, 1500),
            Goal("frost_walker", "Frost Walker", "Spend ten minutes in bitter cold warded by Coolness III", "warded_cold", 60, 1500),
            Goal("dark_walker", "Stayed in the Dark", "Spend five minutes in smothering dark warded by Sight III", "warded_dark", 30, 1500),
            Goal("ward_boss", "Well Provisioned", "Fell a great beast of heat, cold or dark with its ward on", "ward_bosses", 1, 2000),
            Goal("ward_boss_many", "Dressed for the Weather", "Fell three of them with the ward on", "ward_bosses", 3, 4000),
            Goal("ward_dishes", "A Dish for Every Weather", "Cook every dish that wards off heat, cold or dark", "dishes_ward", Items.Values.Count(item => item.Kind == ItemKind.Food && item.Buffs.Any(buff => buff.Kind is BuffKind.Warmth or BuffKind.Coolness or BuffKind.Sight)), 4000),
            Goal("requests_few", "By Request", "Fill 5 dishes neighbors asked for", "dish_requests", 5, 1200),
            Goal("requests_many", "Cooking to Order", "Fill 20 dishes neighbors asked for", "dish_requests", 20, 3500),
        ];

    private List<PerkInfo> HungerPerks()
        =>
        [
            new() { Id = "hearthkeeper", Skill = SkillKind.Cooking, Level = 10, Honor = "ward_dishes", Name = "Hearthkeeper", Description = "Warmth, Coolness and Sight from your meals come a strength stronger." },
            new() { Id = "leanwalker", Skill = SkillKind.Foraging, Level = 10, Honor = "back_from_empty", Name = "Lean Walker", Description = "Hunger drags at your step half as much." },
            new() { Id = "deepwalker", Skill = SkillKind.Mining, Level = 10, Honor = "dark_walker", Name = "Deep Walker", Description = "Heat, cold and dark drain a quarter less of your stomach." },
        ];

    private List<MissionInfo> HungerMissions()
        =>
        [
            new() { Title = "Eat a dish against heat", Counter = "meal_warmth", Target = 1 },
            new() { Title = "Walk into scorching heat", Counter = "entered_heat", Target = 1 },
            new() { Title = "Fell a boss with its ward", Counter = "ward_bosses", Target = 1 },
        ];
}
