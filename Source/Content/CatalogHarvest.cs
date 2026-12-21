namespace Markwardt.TownSim;

/// <summary>The crops and dishes that fill out each season's fields, the goods a happy animal's produce can be made into, the natures animals are born with and the troubles that visit the farm.</summary>
internal sealed partial class Catalog
{
    private static readonly string harvestMeals =
        """
        rhubarb_crumble: Fortune
        fava_mash: Hearty
        spinach_pie: Guard
        tomatillo_salsa: Sight
        pesto_toast: Speed
        cantaloupe_ice: Coolness Vigor
        horseradish_mash: Warmth Guard
        celeriac_soup: Hearty Sight
        fennel_gratin: Guard Miner
        salsify_fritters: Might Speed
        vanilla_custard: Hearty Fortune
        hot_cocoa: Vigor Warmth
        chocolate_cake: Fortune Hearty
        black_radish_slaw: Sight
        butter_biscuits: Hearty Speed
        truffle_toast: Fortune Sight
        """;

    private IReadOnlyList<string> HarvestFruits { get; } = ["cantaloupe", "rhubarb"];

    private IReadOnlyList<string> HarvestVegetables { get; } = ["spinach", "fava_bean", "tomatillo", "horseradish", "celeriac", "fennel_bulb", "black_radish", "salsify", "endive"];

    /// <inheritdoc />
    public IReadOnlyList<TemperamentInfo> Temperaments { get; } =
    [
        new() { Id = "placid", Name = "placid", Pet = 4, Treat = 0, Bounty = 0 },
        new() { Id = "skittish", Name = "skittish", Pet = -3, Treat = 12, Bounty = 0 },
        new() { Id = "greedy", Name = "greedy", Pet = 0, Treat = 10, Bounty = 0 },
        new() { Id = "playful", Name = "playful", Pet = 5, Treat = 0, Bounty = 0 },
        new() { Id = "stoic", Name = "stoic", Pet = -2, Treat = 0, Bounty = 12 },
        new() { Id = "dreamy", Name = "dreamy", Pet = 2, Treat = 2, Bounty = 4 },
        new() { Id = "bold", Name = "bold", Pet = 2, Treat = 0, Bounty = 6 },
        new() { Id = "gentle", Name = "gentle", Pet = 3, Treat = 3, Bounty = 0 },
    ];

    /// <inheritdoc />
    public IReadOnlyList<FarmTroubleInfo> FarmTroubles { get; private set; } =
    [
        new()
        {
            Id = "crows", Name = "Crows", Seasons = [Season.Spring, Season.Fall], Weathers = [Weather.Sunny], Chance = 14, Effect = TroubleEffect.Eat, Share = 25,
            Wards = ["scarecrow", "pet:cat"], Reach = 9,
            Harm = "Crows came down on the farm overnight and carried off some of the crops.", Turned = "Crows circled the farm at dawn and left the crops alone.",
        },
        new()
        {
            Id = "aphids", Name = "Aphids", Seasons = [Season.Summer], Weathers = [Weather.Sunny], Chance = 14, Effect = TroubleEffect.Stunt, Share = 30, Setback = 2,
            Wards = ["bird_house", "bird_bath", "bird_feeder"], Reach = 8,
            Harm = "Aphids have settled on the farm's crops and stunted them.", Turned = "Small birds cleared the aphids from the crops before they could settle.",
        },
        new()
        {
            Id = "blight", Name = "Blight", Seasons = [Season.Summer, Season.Fall], Weathers = [Weather.Rain, Weather.Storm], Chance = 12, Effect = TroubleEffect.Eat, Share = 15,
            Wards = ["compost_bin", "gnome"], Reach = 6,
            Harm = "Blight crept through the damp rows and took some of the crops.", Turned = "The wet rows stayed clean, the farm's compost keeping the blight off.",
        },
        new()
        {
            Id = "heat_wave", Name = "Heat wave", Seasons = [Season.Summer], Weathers = [Weather.Sunny], Chance = 10, Effect = TroubleEffect.Parch, Share = 40,
            Wards = ["sprinkler", "great_sprinkler", "clockwork_sprinkler"], Reach = 6,
            Harm = "A heat wave baked the farm and left much of the soil dry.", Turned = "The sprinklers held the heat wave off the beds.",
        },
        new()
        {
            Id = "frost_snap", Name = "Frost snap", Seasons = [Season.Spring, Season.Fall], Weathers = [Weather.Sunny, Weather.Snow], Chance = 10, Effect = TroubleEffect.Stunt, Share = 35, Setback = 1,
            Wards = ["lamp_post", "windcatcher"], Reach = 6,
            Harm = "A late frost snapped across the farm and set the crops back.", Turned = "The frost slid off the farm's warmed corners without a mark.",
        },
        new()
        {
            Id = "slugs", Name = "Slugs", Seasons = [Season.Spring, Season.Summer], Weathers = [Weather.Rain], Chance = 16, Effect = TroubleEffect.Eat, Share = 20,
            Wards = ["pet:dog", "flower_bed", "scarecrow"], Reach = 6,
            Harm = "Slugs rode the rain into the beds and ate a share of the crops.", Turned = "The slugs found nothing to eat that the farm had not kept clear of them.",
        },
    ];

    /// <inheritdoc />
    public IReadOnlyList<GleaningInfo> Gleanings { get; private set; } = [];

    private List<CropInfo> HarvestCrops()
        =>
        [
            new() { Id = "rhubarb", Name = "Rhubarb", Days = 8, Regrow = 4, Seasons = [Season.Spring], SeedPrice = 90, Price = 85 },
            new() { Id = "fava_bean", Name = "Fava Bean", Days = 5, Regrow = 3, Seasons = [Season.Spring], SeedPrice = 50, Price = 60 },
            new() { Id = "spinach", Name = "Spinach", Days = 4, Seasons = [Season.Spring], SeedPrice = 30, Price = 70 },
            new() { Id = "tomatillo", Name = "Tomatillo", Days = 7, Regrow = 3, Seasons = [Season.Summer], SeedPrice = 70, Price = 60 },
            new() { Id = "basil", Name = "Basil", Days = 4, Regrow = 2, Seasons = [Season.Summer], SeedPrice = 40, Price = 45 },
            new() { Id = "cantaloupe", Name = "Cantaloupe", Days = 10, Seasons = [Season.Summer], SeedPrice = 90, Price = 260, Giant = true },
            new() { Id = "horseradish", Name = "Horseradish", Days = 5, Seasons = [Season.Fall], SeedPrice = 50, Price = 110 },
            new() { Id = "celeriac", Name = "Celeriac", Days = 7, Seasons = [Season.Fall], SeedPrice = 70, Price = 160 },
            new() { Id = "fennel_bulb", Name = "Fennel", Days = 6, Regrow = 3, Seasons = [Season.Fall], SeedPrice = 80, Price = 70 },
            new() { Id = "black_radish", Name = "Black Radish", Days = 5, Seasons = [Season.Winter], SeedPrice = 45, Price = 105 },
            new() { Id = "salsify", Name = "Salsify", Days = 6, Seasons = [Season.Winter], SeedPrice = 50, Price = 130 },
            new() { Id = "endive", Name = "Endive", Days = 4, Seasons = [Season.Winter], SeedPrice = 30, Price = 75 },
            new() { Id = "vanilla", Name = "Vanilla", Days = 10, Regrow = 5, Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], SeedPrice = 300, Price = 140 },
            new() { Id = "cacao", Name = "Cacao", Days = 9, Regrow = 4, Seasons = [Season.Summer, Season.Fall], SeedPrice = 250, Price = 150 },
        ];

    private List<ShopItem> HarvestSeeds()
        =>
        [
            Sells("rhubarb_seeds", 90),
            Sells("fava_bean_seeds", 50),
            Sells("spinach_seeds", 30),
            Sells("tomatillo_seeds", 70),
            Sells("basil_seeds", 40),
            Sells("cantaloupe_seeds", 90),
            Sells("horseradish_seeds", 50),
            Sells("celeriac_seeds", 70),
            Sells("fennel_bulb_seeds", 80),
            Sells("black_radish_seeds", 45),
            Sells("salsify_seeds", 50),
            Sells("endive_seeds", 30),
        ];

    private List<ShopItem> HarvestCaravan()
        =>
        [
            new() { Item = "vanilla_seeds", Price = 300 },
            new() { Item = "cacao_seeds", Price = 250 },
        ];

    private List<ItemInfo> HarvestItems()
        =>
        [
            Dish("rhubarb_crumble", "Rhubarb Crumble", 280, 380, 35),
            Dish("fava_mash", "Fava Mash", 200, 340, 30),
            Dish("spinach_pie", "Spinach Pie", 230, 360, 32),
            Dish("tomatillo_salsa", "Tomatillo Salsa", 190, 220, 20),
            Dish("pesto_toast", "Pesto Toast", 160, 260, 22),
            Dish("cantaloupe_ice", "Cantaloupe Ice", 330, 280, 40),
            Dish("horseradish_mash", "Horseradish Mash", 310, 420, 38),
            Dish("celeriac_soup", "Celeriac Soup", 400, 480, 45),
            Dish("fennel_gratin", "Fennel Gratin", 330, 440, 40),
            Dish("salsify_fritters", "Salsify Fritters", 320, 420, 36),
            Dish("vanilla_custard", "Vanilla Custard", 460, 400, 50),
            Dish("hot_cocoa", "Hot Cocoa", 380, 300, 45),
            Dish("chocolate_cake", "Chocolate Cake", 540, 520, 60),
            Dish("black_radish_slaw", "Black Radish Slaw", 210, 280, 25),
            Dish("butter_biscuits", "Butter Biscuits", 330, 400, 38),
            Dish("truffle_toast", "Truffle Toast", 430, 380, 45),
            Thing("butter", "Butter", ItemKind.Artisan, 280),
            Thing("clotted_cream", "Clotted Cream", ItemKind.Artisan, 300),
            Thing("pickled_eggs", "Pickled Eggs", ItemKind.Artisan, 280),
            Thing("felt_cloth", "Felt Cloth", ItemKind.Artisan, 700),
            Thing("angora_yarn", "Angora Yarn", ItemKind.Artisan, 430),
            Thing("yak_butter", "Yak Butter", ItemKind.Artisan, 800),
        ];

    private List<RecipeInfo> HarvestRecipes()
        =>
        [
            new() { Output = "rhubarb_crumble", Ingredients = Cost(("rhubarb", 2), ("flour", 1), ("honey", 1)), Teacher = "marigold" },
            new() { Output = "fava_mash", Ingredients = Cost(("fava_bean", 3), ("onion", 1)), Teacher = "juniper" },
            new() { Output = "spinach_pie", Ingredients = Cost(("spinach", 2), ("flour", 1), ("egg", 1)), Teacher = "marigold" },
            new() { Output = "tomatillo_salsa", Ingredients = Cost(("tomatillo", 3), ("onion", 1)), Teacher = "samira" },
            new() { Output = "pesto_toast", Ingredients = Cost(("basil", 2), ("bread", 1), ("hazelnut", 1)), Teacher = "elowen" },
            new() { Output = "cantaloupe_ice", Ingredients = Cost(("cantaloupe", 1), ("milk", 1), ("honey", 1)), Teacher = "juniper", Home = 1 },
            new() { Output = "horseradish_mash", Ingredients = Cost(("horseradish", 2), ("potato", 2)), Teacher = "hazel" },
            new() { Output = "celeriac_soup", Ingredients = Cost(("celeriac", 2), ("potato", 1), ("milk", 1), ("onion", 1)), Teacher = "juniper", Home = 2 },
            new() { Output = "fennel_gratin", Ingredients = Cost(("fennel_bulb", 2), ("cheese", 1), ("potato", 1)), Teacher = "juniper", Home = 1 },
            new() { Output = "salsify_fritters", Ingredients = Cost(("salsify", 2), ("flour", 1), ("egg", 1)), Teacher = "hazel", Home = 1 },
            new() { Output = "vanilla_custard", Ingredients = Cost(("vanilla", 1), ("milk", 2), ("egg", 2), ("honey", 1)), Teacher = "juniper", Home = 3 },
            new() { Output = "hot_cocoa", Ingredients = Cost(("cacao", 2), ("milk", 2)), Teacher = "samira", Home = 1 },
            new() { Output = "chocolate_cake", Ingredients = Cost(("cacao", 2), ("flour", 2), ("egg", 2), ("honey", 1)), Teacher = "juniper", Home = 3 },
            new() { Output = "black_radish_slaw", Ingredients = Cost(("black_radish", 2), ("carrot", 1), ("honey", 1)), Teacher = "elowen" },
            new() { Output = "butter_biscuits", Ingredients = Cost(("butter", 1), ("flour", 2), ("honey", 1)), Teacher = "hazel", Home = 2 },
            new() { Output = "truffle_toast", Ingredients = Cost(("truffle_oil", 1), ("bread", 2)), Teacher = "juniper", Home = 3 },
        ];

    private List<MachineRecipe> HarvestMachines()
        =>
        [
            new() { Machine = "mayo_maker", Input = "milk", InputCount = 2, Output = "butter", Days = 1 },
            new() { Machine = "mayo_maker", Input = "large_milk", Output = "clotted_cream", Days = 1 },
            new() { Machine = "mayo_maker", Input = "yak_milk", InputCount = 2, Output = "yak_butter", Days = 2 },
            new() { Machine = "preserves_jar", Input = "egg", InputCount = 4, Output = "pickled_eggs", Days = 2 },
            new() { Machine = "preserves_jar", Input = "quail_egg", InputCount = 4, Output = "pickled_eggs", Days = 2 },
            new() { Machine = "drying_rack", Input = "fleece", Output = "felt_cloth", Days = 2 },
            new() { Machine = "drying_rack", Input = "angora", InputCount = 2, Output = "angora_yarn", Days = 2 },
        ];

    private string[] HarvestDrinks()
        => ["hot_cocoa"];
}
