namespace Markwardt.TownSim;

/// <summary>The crops, cross-bred heirlooms, fruit trees, animals, farm troubles and wards that deepen the farm.</summary>
internal sealed partial class Catalog
{
    private List<CropInfo> GoodsCrops()
        =>
        [
            new() { Id = "taro", Name = "Taro", Days = 6, Seasons = Seasons("MF"), SeedPrice = 70, Price = 110 },
            new() { Id = "cassava", Name = "Cassava", Days = 8, Seasons = Seasons("M"), SeedPrice = 60, Price = 120 },
            new() { Id = "plantain", Name = "Plantain", Days = 8, Regrow = 4, Seasons = Seasons("MF"), SeedPrice = 110, Price = 80 },
            new() { Id = "papaya", Name = "Papaya", Days = 9, Regrow = 4, Seasons = Seasons("M"), SeedPrice = 140, Price = 110 },
            new() { Id = "lemongrass", Name = "Lemongrass", Days = 5, Regrow = 3, Seasons = Seasons("MF"), SeedPrice = 50, Price = 55 },
            new() { Id = "ginger", Name = "Ginger", Days = 7, Seasons = Seasons("MF"), SeedPrice = 80, Price = 130 },
            new() { Id = "turmeric", Name = "Turmeric", Days = 8, Seasons = Seasons("F"), SeedPrice = 90, Price = 150 },
            new() { Id = "sweet_potato", Name = "Sweet Potato", Days = 6, Seasons = Seasons("F"), SeedPrice = 55, Price = 110 },
            new() { Id = "jicama", Name = "Jicama", Days = 7, Seasons = Seasons("M"), SeedPrice = 70, Price = 100 },
            new() { Id = "barley", Name = "Barley", Days = 4, Seasons = Seasons("SM"), SeedPrice = 25, Price = 45 },
            new() { Id = "buckwheat", Name = "Buckwheat", Days = 5, Seasons = Seasons("MF"), SeedPrice = 30, Price = 55 },
            new() { Id = "rampion", Name = "Rampion", Days = 5, Seasons = Seasons("SF"), SeedPrice = 45, Price = 85 },
            new() { Id = "gentian", Name = "Gentian", Days = 6, Seasons = Seasons("M"), SeedPrice = 60, Price = 90 },
            new() { Id = "heather", Name = "Heather", Days = 6, Regrow = 3, Seasons = Seasons("F"), SeedPrice = 60, Price = 70 },
            new() { Id = "lovage", Name = "Lovage", Days = 5, Regrow = 2, Seasons = Seasons("SM"), SeedPrice = 40, Price = 60 },
            new() { Id = "kohlrabi", Name = "Kohlrabi", Days = 6, Seasons = Seasons("SF"), SeedPrice = 50, Price = 95 },
            new() { Id = "sorghum", Name = "Sorghum", Days = 6, Seasons = Seasons("M"), SeedPrice = 30, Price = 60 },
            new() { Id = "chickpea", Name = "Chickpea", Days = 5, Regrow = 3, Seasons = Seasons("SM"), SeedPrice = 45, Price = 55 },
            new() { Id = "lentil", Name = "Lentil", Days = 5, Seasons = Seasons("SF"), SeedPrice = 35, Price = 60 },
            new() { Id = "fenugreek", Name = "Fenugreek", Days = 4, Seasons = Seasons("S"), SeedPrice = 35, Price = 65 },
            new() { Id = "coriander", Name = "Coriander", Days = 4, Regrow = 2, Seasons = Seasons("SM"), SeedPrice = 35, Price = 50 },
            new() { Id = "cumin", Name = "Cumin", Days = 5, Seasons = Seasons("M"), SeedPrice = 50, Price = 90 },
            new() { Id = "aloe", Name = "Aloe", Days = 8, Regrow = 4, Seasons = Seasons("MF"), SeedPrice = 120, Price = 80 },
            new() { Id = "mustard_greens", Name = "Mustard Greens", Days = 4, Seasons = Seasons("W"), SeedPrice = 30, Price = 70 },
            new() { Id = "rutabaga", Name = "Rutabaga", Days = 6, Seasons = Seasons("W"), SeedPrice = 45, Price = 105 },
            new() { Id = "daikon", Name = "Daikon", Days = 6, Seasons = Seasons("W"), SeedPrice = 50, Price = 115 },
            new() { Id = "bok_choy", Name = "Bok Choy", Days = 4, Seasons = Seasons("SF"), SeedPrice = 35, Price = 75 },
            new() { Id = "green_bean", Name = "Green Bean", Days = 6, Regrow = 3, Seasons = Seasons("M"), SeedPrice = 50, Price = 45 },
            new() { Id = "garden_pea", Name = "Garden Pea", Days = 5, Regrow = 3, Seasons = Seasons("S"), SeedPrice = 40, Price = 50 },
            new() { Id = "shallot", Name = "Shallot", Days = 5, Seasons = Seasons("SM"), SeedPrice = 45, Price = 95 },
            new() { Id = "spaghetti_squash", Name = "Spaghetti Squash", Days = 10, Seasons = Seasons("F"), SeedPrice = 110, Price = 300, Giant = true },
            new() { Id = "watermelon", Name = "Watermelon", Days = 11, Seasons = Seasons("M"), SeedPrice = 120, Price = 340, Giant = true },
            new() { Id = "savoy_cabbage", Name = "Savoy Cabbage", Days = 8, Seasons = Seasons("W"), SeedPrice = 90, Price = 260, Giant = true },
            new() { Id = "heirloom_tomato", Name = "Heirloom Tomato", Days = 7, Regrow = 3, Seasons = Seasons("M"), SeedPrice = 100, Price = 190, Parents = ["tomato", "tomatillo"], Heirloom = true },
            new() { Id = "rainbow_carrot", Name = "Rainbow Carrot", Days = 5, Seasons = Seasons("S"), SeedPrice = 90, Price = 160, Parents = ["carrot", "parsnip"], Heirloom = true },
            new() { Id = "blue_potato", Name = "Blue Potato", Days = 6, Seasons = Seasons("S"), SeedPrice = 100, Price = 180, Parents = ["potato", "radish"], Heirloom = true },
            new() { Id = "sugar_snap", Name = "Sugar Snap Pea", Days = 5, Regrow = 3, Seasons = Seasons("S"), SeedPrice = 90, Price = 150, Parents = ["garden_pea", "bok_choy"], Heirloom = true },
            new() { Id = "scotch_bonnet", Name = "Scotch Bonnet", Days = 6, Regrow = 3, Seasons = Seasons("M"), SeedPrice = 110, Price = 210, Parents = ["pepper", "ember_chili"], Heirloom = true },
            new() { Id = "honeynut", Name = "Honeynut Squash", Days = 9, Seasons = Seasons("F"), SeedPrice = 200, Price = 560, Parents = ["butternut", "sweet_potato"], Heirloom = true },
            new() { Id = "striped_melon", Name = "Striped Melon", Days = 10, Seasons = Seasons("M"), SeedPrice = 180, Price = 640, Parents = ["melon", "watermelon"], Heirloom = true },
            new() { Id = "sunchoke", Name = "Sunchoke", Days = 6, Seasons = Seasons("F"), SeedPrice = 90, Price = 220, Parents = ["turnip", "kohlrabi"], Heirloom = true },
        ];

    private List<FruitInfo> GoodsFruits()
        =>
        [
            new() { Id = "persimmon", Seasons = Seasons("F") },
            new() { Id = "guava", Seasons = Seasons("M") },
            new() { Id = "loquat", Seasons = Seasons("S") },
            new() { Id = "quince", Seasons = Seasons("F"), Days = 7 },
            new() { Id = "kumquat", Seasons = Seasons("W") },
            new() { Id = "mulberry", Seasons = Seasons("M"), Days = 5 },
        ];

    private List<AnimalInfo> GoodsAnimals()
        =>
        [
            new() { Id = "guinea_fowl", Name = "Guinea Fowl", Home = "coop", Price = 1100, Product = "guinea_egg", Days = 2, Call = "cluck", Treats = ["barley", "buckwheat"] },
            new() { Id = "peacock", Name = "Peacock", Home = "coop", Price = 2400, Product = "peacock_plume", Days = 4, Call = "gobble", Treats = ["sorghum", "pumpkin"] },
            new() { Id = "silk_moth", Name = "Silk Moth", Home = "coop", Price = 800, Product = "silk_cocoon", Days = 4, Call = "cluck", Treats = ["lettuce", "kale"] },
            new() { Id = "highland_cow", Name = "Highland Cow", Home = "barn", Price = 2000, Product = "highland_milk", Days = 2, Call = "moo", Treats = ["heather", "oats"] },
            new() { Id = "water_buffalo", Name = "Water Buffalo", Home = "barn", Price = 3000, Product = "buffalo_milk", Days = 2, Call = "moo", Treats = ["rice", "taro"] },
            new() { Id = "llama", Name = "Llama", Home = "barn", Price = 2800, Product = "llama_wool", Days = 3, Call = "baa", Treats = ["lovage", "rampion"] },
        ];

    private List<FarmTroubleInfo> GoodsTroubles()
        =>
        [
            new()
            {
                Id = "voles", Name = "Voles", Seasons = [Season.Spring, Season.Fall], Chance = 12, Effect = TroubleEffect.Eat, Share = 20,
                Wards = ["owl_box", "pet:cat", "pet:dog"], Reach = 8,
                Harm = "Voles tunneled under the beds overnight and gnawed at the roots.", Turned = "An owl watched over the beds and the voles stayed in their holes.",
            },
            new()
            {
                Id = "locusts", Name = "Locusts", Seasons = [Season.Summer, Season.Fall], Weathers = [Weather.Sunny], Chance = 9, Effect = TroubleEffect.Eat, Share = 35,
                Wards = ["tin_scarecrow", "lantern_scarecrow", "bird_house"], Reach = 9,
                Harm = "A cloud of locusts settled on the farm and stripped the crops.", Turned = "The locusts passed over the rattling scarecrows without landing.",
            },
            new()
            {
                Id = "mildew", Name = "Mildew", Seasons = [Season.Summer, Season.Fall], Weathers = [Weather.Rain], Chance = 14, Effect = TroubleEffect.Stunt, Share = 25, Setback = 2,
                Wards = ["wind_chime", "drain_tile", "compost_bin"], Reach = 7,
                Harm = "Mildew spread over the damp leaves and set the crops back.", Turned = "The air moved over the beds all night and the mildew found nothing to hold to.",
            },
            new()
            {
                Id = "root_rot", Name = "Root rot", Seasons = [Season.Spring, Season.Fall], Weathers = [Weather.Rain, Weather.Storm], Chance = 10, Effect = TroubleEffect.Eat, Share = 18,
                Wards = ["drain_tile"], Reach = 6,
                Harm = "Standing water rotted the roots of some of the crops.", Turned = "The drains carried the rain off before the roots could rot.",
            },
            new()
            {
                Id = "hail", Name = "Hail", Seasons = [Season.Spring, Season.Summer], Weathers = [Weather.Storm], Chance = 16, Effect = TroubleEffect.Eat, Share = 25,
                Wards = ["glass_cloche"], Reach = 5,
                Harm = "Hail hammered the farm and flattened some of the crops.", Turned = "The glass cloches took the hail and the plants under them were untouched.",
            },
            new()
            {
                Id = "cutworms", Name = "Cutworms", Seasons = [Season.Spring], Weathers = [Weather.Sunny, Weather.Rain], Chance = 11, Effect = TroubleEffect.Stunt, Share = 25, Setback = 1,
                Wards = ["sticky_trap", "bird_bath", "bird_feeder"], Reach = 6,
                Harm = "Cutworms worked through the young plants and left them stunted.", Turned = "The sticky traps were black with cutworms by morning, and the beds were safe.",
            },
        ];
}
