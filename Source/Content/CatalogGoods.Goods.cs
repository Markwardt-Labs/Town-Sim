namespace Markwardt.TownSim;

/// <summary>The new goods: items, machine recipes, workbench crafts and the preserves made of the new crops and fruits.</summary>
internal sealed partial class Catalog
{
    private string[] GoodsItemRows { get; } =
    [
        "guinea_egg|Guinea Egg|AnimalGood|80|60|6",
        "peacock_plume|Peacock Plume|AnimalGood|300|0|0",
        "silk_cocoon|Silk Cocoon|AnimalGood|260|0|0",
        "highland_milk|Highland Milk|AnimalGood|160|120|12",
        "buffalo_milk|Buffalo Milk|AnimalGood|190|130|13",
        "llama_wool|Llama Wool|AnimalGood|420|0|0",
        "barley_meal|Barley Meal|Artisan|70|0|0",
        "buckwheat_flour|Buckwheat Flour|Artisan|80|0|0",
        "gram_flour|Gram Flour|Artisan|75|0|0",
        "sorghum_flour|Sorghum Flour|Artisan|70|0|0",
        "sunflower_oil|Sunflower Oil|Artisan|150|0|0",
        "hazelnut_oil|Hazelnut Oil|Artisan|130|0|0",
        "coconut_oil|Coconut Oil|Artisan|140|0|0",
        "poppy_oil|Poppy Oil|Artisan|160|0|0",
        "aloe_gel|Aloe Gel|Artisan|130|0|0",
        "llama_cloth|Llama Cloth|Artisan|640|0|0",
        "silk|Silk|Artisan|520|0|0",
        "mozzarella|Mozzarella|Artisan|420|220|24",
        "highland_cheese|Highland Cheese|Artisan|480|240|26",
        "turmeric_powder|Turmeric Powder|Artisan|140|0|0",
        "ground_ginger|Ground Ginger|Artisan|120|0|0",
        "ground_cumin|Ground Cumin|Artisan|130|0|0",
        "ground_coriander|Ground Coriander|Artisan|130|0|0",
        "fenugreek_powder|Fenugreek Powder|Artisan|140|0|0",
        "chili_flakes|Chili Flakes|Artisan|170|0|0",
        "garlic_powder|Garlic Powder|Artisan|130|0|0",
        "lovage_salt|Lovage Salt|Artisan|120|0|0",
        "mustard_powder|Mustard Powder|Artisan|110|0|0",
        "hickory_cheese|Hickory Cheese|Artisan|330|230|24",
        "hickory_goat_cheese|Hickory Goat Cheese|Artisan|470|290|30",
        "smoked_egg|Smoked Egg|Artisan|130|100|10",
        "smoked_pepper|Smoked Pepper|Artisan|120|60|6",
        "chipotle|Chipotle|Artisan|190|60|6",
        "smoked_garlic|Smoked Garlic|Artisan|160|60|6",
        "smoked_mushroom|Smoked Mushroom|Artisan|110|100|10",
        "smoked_hazelnut|Smoked Hazelnut|Artisan|120|100|10",
        "sorghum_ale|Sorghum Ale|Artisan|200|120|5",
        "barley_stout|Barley Stout|Artisan|260|120|5",
        "heather_ale|Heather Ale|Artisan|320|120|5",
        "ginger_beer|Ginger Beer|Artisan|180|120|5",
        "gentian_bitters|Gentian Bitters|Artisan|340|120|5",
        "candied_ginger|Candied Ginger|Artisan|240|140|14",
        "lemongrass_syrup|Lemongrass Syrup|Artisan|200|100|10",
        "persimmon|Persimmon|Produce|100|100|10",
        "guava|Guava|Produce|120|100|10",
        "loquat|Loquat|Produce|90|100|10",
        "quince|Quince|Produce|130|100|10",
        "kumquat|Kumquat|Produce|110|100|10",
        "mulberry|Mulberry|Produce|80|100|10",
        "persimmon_sapling|Persimmon Sapling|Sapling|300|0|0",
        "guava_sapling|Guava Sapling|Sapling|360|0|0",
        "loquat_sapling|Loquat Sapling|Sapling|270|0|0",
        "quince_sapling|Quince Sapling|Sapling|390|0|0",
        "kumquat_sapling|Kumquat Sapling|Sapling|330|0|0",
        "mulberry_sapling|Mulberry Sapling|Sapling|240|0|0",
        "stove|Stove|Placeable|120|0|0",
        "oven|Oven|Placeable|240|0|0",
        "smokehouse|Smokehouse|Placeable|90|0|0",
        "spice_rack|Spice Rack|Placeable|50|0|0",
        "eel_trap|Eel Trap|Placeable|50|0|0",
        "creel_pot|Creel Pot|Placeable|60|0|0",
        "trawl_net|Trawl Net|Placeable|110|0|0",
        "tin_scarecrow|Tin Scarecrow|Placeable|50|0|0",
        "lantern_scarecrow|Lantern Scarecrow|Placeable|90|0|0",
        "owl_box|Owl Box|Placeable|40|0|0",
        "drain_tile|Drain Tile|Placeable|35|0|0",
        "sticky_trap|Sticky Trap|Placeable|25|0|0",
        "glass_cloche|Glass Cloche|Placeable|80|0|0",
        "bamboo_sprinkler|Bamboo Sprinkler|Placeable|35|0|0",
        "brass_sprinkler|Brass Sprinkler|Placeable|160|0|0",
        "aether_sprinkler|Aether Sprinkler|Placeable|400|0|0",
        "pet_bed|Pet Bed|Placeable|60|0|0",
        "pet_bowl|Pet Bowl|Placeable|25|0|0",
        "scratching_post|Scratching Post|Placeable|35|0|0",
        "herb_planter|Herb Planter|Placeable|40|0|0",
        "flower_arch|Flower Arch|Placeable|90|0|0",
        "window_box|Window Box|Placeable|30|0|0",
        "angler_plaque|Angler's Plaque|Placeable|100|0|0",
        "harvest_plaque|Harvest Plaque|Placeable|100|0|0",
        "chef_plaque|Chef's Plaque|Placeable|100|0|0",
        "traveler_plaque|Traveler's Plaque|Placeable|100|0|0",
    ];

    private string[] GoodsMachineRows { get; } =
    [
        "preserves_jar|ginger|1|candied_ginger|1|1|2",
        "preserves_jar|lemongrass|1|lemongrass_syrup|1|1|2",
        "keg|sorghum|2|sorghum_ale|1|1|3",
        "keg|barley|2|barley_stout|1|1|3",
        "keg|heather|2|heather_ale|1|1|3",
        "keg|ginger|2|ginger_beer|1|1|2",
        "keg|gentian|2|gentian_bitters|1|1|3",
        "mill|barley|1|barley_meal|1|1|1",
        "mill|buckwheat|1|buckwheat_flour|1|1|1",
        "mill|chickpea|1|gram_flour|1|1|1",
        "mill|sorghum|1|sorghum_flour|1|1|1",
        "oil_press|sunflower|1|sunflower_oil|1|1|1",
        "oil_press|hazelnut|2|hazelnut_oil|1|1|1",
        "oil_press|coconut|3|coconut_oil|1|1|1",
        "oil_press|poppy|2|poppy_oil|1|1|1",
        "oil_press|aloe|1|aloe_gel|1|1|1",
        "cheese_press|buffalo_milk|1|mozzarella|1|1|2",
        "cheese_press|highland_milk|1|highland_cheese|1|1|3",
        "mayo_maker|guinea_egg|1|mayonnaise|2|1|1",
        "loom|llama_wool|1|llama_cloth|1|1|2",
        "loom|silk_cocoon|2|silk|1|1|2",
        "smokehouse|cheese|1|hickory_cheese|1|1|2",
        "smokehouse|goat_cheese|1|hickory_goat_cheese|1|1|2",
        "smokehouse|egg|2|smoked_egg|1|1|1",
        "smokehouse|pepper|1|smoked_pepper|1|1|1",
        "smokehouse|ember_chili|1|chipotle|1|1|1",
        "smokehouse|garlic|1|smoked_garlic|1|1|1",
        "smokehouse|wild_mushroom|2|smoked_mushroom|1|1|1",
        "smokehouse|hazelnut|2|smoked_hazelnut|1|1|1",
        "spice_rack|ginger|1|ground_ginger|1|1|1",
        "spice_rack|turmeric|1|turmeric_powder|1|1|1",
        "spice_rack|cumin|1|ground_cumin|1|1|1",
        "spice_rack|coriander|1|ground_coriander|1|1|1",
        "spice_rack|fenugreek|1|fenugreek_powder|1|1|1",
        "spice_rack|ember_chili|1|chili_flakes|1|1|1",
        "spice_rack|garlic|1|garlic_powder|1|1|1",
        "spice_rack|lovage|1|lovage_salt|1|1|1",
        "spice_rack|mustard_greens|2|mustard_powder|1|1|1",
        "eel_trap|bait|1|eel|1|6|1",
        "eel_trap|bait|1|catfish|1|4|1",
        "eel_trap|bait|1|lamprey|1|3|1",
        "eel_trap|bait|1|swamp_gar|1|1|1",
        "creel_pot|bait|1|lobster|1|3|1",
        "creel_pot|bait|1|crayfish|1|5|1",
        "creel_pot|bait|1|mussel|1|5|1",
        "creel_pot|bait|1|oyster|1|3|1",
        "creel_pot|bait|1|sea_urchin|1|2|1",
        "trawl_net|bait|1|sardine|1|6|1",
        "trawl_net|bait|1|mackerel|1|5|1",
        "trawl_net|bait|1|red_gurnard|1|3|1",
        "trawl_net|bait|1|sea_bream|1|3|1",
        "trawl_net|bait|1|octopus|1|1|1",
    ];

    private string[] GoodsCraftRows { get; } =
    [
        "stove|1|brick:20,iron_bar:4|tamsin|1",
        "oven|1|brick:30,iron_bar:6,steel_bar:2|tamsin|2",
        "smokehouse|1|plank:20,brick:10,coal:6|tamsin|1",
        "spice_rack|1|plank:10,wood:10,rope:2|tamsin|1",
        "eel_trap|1|wood:12,rope:4,fiber:6|finn|1",
        "creel_pot|1|wood:15,rope:3|finn|1",
        "trawl_net|1|rope:10,iron_bar:1,cork_float:4|finn|2",
        "tin_scarecrow|1|plank:6,tin_can:3,rope:2|marigold|1",
        "lantern_scarecrow|1|plank:8,fiber:12,torch:2|marigold|2",
        "owl_box|1|plank:8,wood:10|elowen|1",
        "drain_tile|2|clay:6,brick:2|rue|1",
        "sticky_trap|2|tar_pitch:2,plank:2|marigold|1",
        "glass_cloche|1|blown_glass:2,wood:4|rue|2",
        "bamboo_sprinkler|1|wood:10,copper_bar:1,rope:2|tamsin|1",
        "brass_sprinkler|1|brass_bar:2,brass_cog:2,coil_spring:1|tamsin|2",
        "aether_sprinkler|1|aether_cell:1,brass_bar:2,crystal:2|tamsin|3",
        "pet_bed|1|linen_wrap:1,wood:6|wren|1",
        "pet_bowl|1|clay:4|wren|0",
        "scratching_post|1|wood:8,rope:4|wren|1",
        "herb_planter|1|wood:10,clay:2|elowen|0",
        "flower_arch|1|wood:12,rope:2|elowen|1",
        "window_box|1|plank:4,clay:2|rue|0",
    ];

    private string[] GoodsPreservedVegetables { get; } = ["taro", "cassava", "sweet_potato", "jicama", "kohlrabi", "rutabaga", "daikon", "bok_choy", "green_bean", "garden_pea", "shallot", "mustard_greens", "heirloom_tomato", "rainbow_carrot", "blue_potato", "sugar_snap", "scotch_bonnet", "honeynut", "sunchoke", "spaghetti_squash", "savoy_cabbage"];

    private string[] GoodsPreservedFruits { get; } = ["persimmon", "guava", "loquat", "quince", "kumquat", "mulberry", "papaya", "watermelon", "striped_melon"];

    private List<ItemInfo> GoodsItems()
        =>
        [
            .. GoodsItemRows.Select(row =>
            {
                string[] part = row.Split('|');
                return new ItemInfo { Id = part[0], Name = part[1], Kind = Enum.Parse<ItemKind>(part[2]), Price = int.Parse(part[3]), Fill = int.Parse(part[4]), Health = int.Parse(part[5]) };
            }),
            .. GoodsFishItems(),
            .. GoodsGearPieces().Select(piece => piece.Item),
            .. GoodsDishes().Select(piece => piece.Dish),
            .. GoodsExtraItems(),
        ];

    private List<MachineRecipe> GoodsMachines()
        => [.. GoodsMachineRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new MachineRecipe { Machine = part[0], Input = part[1], InputCount = int.Parse(part[2]), Output = part[3], Count = int.Parse(part[4]), Weight = int.Parse(part[5]), Days = int.Parse(part[6]) };
        })];

    private void GoodsPreserves(List<ItemInfo> items, List<MachineRecipe> machines)
    {
        void Preserve(string input, string prefix, string suffix, string machine, int percent, int bonus, int days, int fill)
        {
            ItemInfo source = items.First(item => item.Id == input);
            items.Add(new ItemInfo { Id = $"{prefix}_{input}", Name = $"{source.Name} {suffix}", Kind = ItemKind.Artisan, Price = (source.Price * percent / 100) + bonus, Fill = fill, Health = fill / 12 });
            machines.Add(new MachineRecipe { Machine = machine, Input = input, Output = $"{prefix}_{input}", Days = days });
        }

        foreach (string fruit in GoodsPreservedFruits)
        {
            Preserve(fruit, "wine", "Wine", "keg", 300, 0, 3, 120);
            Preserve(fruit, "jam", "Jam", "preserves_jar", 200, 50, 2, 160);
        }

        foreach (string vegetable in GoodsPreservedVegetables)
        {
            Preserve(vegetable, "juice", "Juice", "keg", 225, 0, 2, 180);
            Preserve(vegetable, "pickles", "Pickles", "preserves_jar", 200, 50, 2, 120);
        }
    }

    private List<RecipeInfo> GoodsRecipes()
        =>
        [
            .. GoodsDishes().Select(piece => piece.Recipe),
            .. GoodsGearPieces().Select(piece => piece.Recipe),
            .. GoodsFishRecipes(),
            .. GoodsCraftRows.Select(row =>
            {
                string[] part = row.Split('|');
                return new RecipeInfo
                {
                    Output = part[0],
                    Count = int.Parse(part[1]),
                    Ingredients = part[2].Split(',').Select(entry => entry.Split(':')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1])),
                    Teacher = part[3],
                    Home = int.Parse(part[4]),
                };
            }),
        ];
}
