namespace Markwardt.TownSim;

/// <summary>The new dishes: every row is id, name, worth, meal buffs, ingredients, teacher, friendship and the station that cooks it.</summary>
internal sealed partial class Catalog
{
    private string[] GoodsDishRows { get; } =
    [
        "taro_chips|Taro Chips|140|Speed|taro:2,sunflower_oil:1|marigold|0|",
        "plantain_fry|Plantain Fry|150|Might|plantain:2,coconut_oil:1|isolde|0|",
        "cassava_cake|Cassava Cake|180|Hearty|cassava:2,egg:1,butter:1|juniper|0|",
        "ginger_tea|Ginger Tea|120|Warmth|ginger:2,honey:1|elowen|0|",
        "lemongrass_tea|Lemongrass Tea|120|Coolness|lemongrass:2,honey:1|brindle|0|",
        "barley_porridge|Barley Porridge|130|Vigor|barley_meal:2,milk:1|hazel|0|",
        "buckwheat_pancake|Buckwheat Pancake|160|Speed|buckwheat_flour:1,egg:1,milk:1|juniper|0|",
        "kohlrabi_slaw|Kohlrabi Slaw|110|Sight|kohlrabi:2,mayonnaise:1|elowen|0|",
        "pea_soup|Pea Soup|150|Guard|garden_pea:3,onion:1|juniper|0|",
        "lentil_dal|Lentil Dal|200|Hearty|lentil:3,turmeric_powder:1|varga|0|",
        "chickpea_hummus|Chickpea Hummus|170|Fortune|chickpea:3,olive_oil:1|samira|0|",
        "trout_pate|Trout Pate|190|Angler|brook_trout:1,butter:1|finn|0|",
        "gram_flatbread|Gram Flatbread|140|Miner|gram_flour:2,onion:1|orrin|0|",
        "sweet_potato_pie|Sweet Potato Pie|320|Hearty Vigor|sweet_potato:2,flour:1,butter:1|juniper|1|",
        "papaya_salad|Papaya Salad|310|Coolness Sight|papaya:1,lemongrass:1,shallot:1|samira|1|",
        "jicama_wrap|Jicama Wrap|330|Speed Fortune|jicama:2,bread:1,garlic:1|marigold|1|",
        "daikon_bowl|Daikon Bowl|340|Guard Sight|daikon:2,rice:1|ivar|1|",
        "bok_choy_stirfry|Bok Choy Stir-Fry|360|Speed Vigor|bok_choy:2,ginger:1,sunflower_oil:1|yarrow|1|",
        "rutabaga_mash|Rutabaga Mash|350|Hearty Guard|rutabaga:2,butter:1|hilde|1|",
        "hazel_beans|Hazelnut Green Beans|330|Fortune Speed|green_bean:3,hazelnut:1,butter:1|tamsin|1|",
        "guinea_omelet|Guinea Omelet|380|Vigor Might|guinea_egg:3,shallot:1|hazel|1|",
        "buffalo_curd|Buffalo Curd|400|Hearty Warmth|buffalo_milk:2,turmeric_powder:1|varga|1|",
        "crofters_stew|Crofter's Stew|440|Guard Might|potato:2,rutabaga:1,barley_meal:1|mags|1|",
        "chub_fry|Chub Fry|320|Angler Speed|river_chub:2,flour:1,sunflower_oil:1|finn|1|",
        "bream_in_pastry|Bream in Pastry|420|Angler Guard|silver_bream:1,flour:1,butter:1|finn|1|",
        "loach_fritters|Loach Fritters|330|Miner Vigor|stone_loach:2,gram_flour:1|orrin|1|",
        "gentian_cordial|Gentian Cordial|360|Sight Coolness|gentian:2,honey:1|odile|1|",
        "heather_honey_cake|Heather Honey Cake|430|Fortune Hearty|heather:1,honey:1,flour:1,egg:1|linden|1|",
        "tomato_mozzarella|Tomato and Mozzarella|460|Coolness Sight|mozzarella:1,tomato:1,lovage:1|varga|1|",
        "sole_meuniere|Sole Meuniere|500|Angler Hearty|sand_sole:1,butter:1,flour:1|finn|1|",
        "baked_sea_bream|Baked Sea Bream|520|Angler Guard|sea_bream:1,lemon:1,shallot:1|isolde|1|",
        "gurnard_stew|Gurnard Stew|470|Angler Warmth|red_gurnard:1,tomato:1,garlic:1|isolde|1|",
        "dory_in_cream|Dory in Cream|540|Angler Fortune|john_dory:1,milk:1,butter:1|tobias|1|",
        "spiced_coconut_stew|Spiced Coconut Stew|520|Warmth Hearty|coconut:1,ginger:1,ground_cumin:1,rice:1|pyra|1|",
        "chickpea_curry|Chickpea Curry|480|Warmth Might|chickpea:2,ground_cumin:1,tomato:1|varga|1|",
        "pumpkin_ginger_soup|Pumpkin Ginger Soup|490|Warmth Vigor|pumpkin:1,ginger:1,milk:1|juniper|1|",
        "buckwheat_noodles|Buckwheat Noodles|460|Speed Hearty|buckwheat_flour:2,egg:1|yarrow|1|",
        "smoked_egg_toast|Smoked Egg Toast|450|Might Guard|smoked_egg:1,bread:1,butter:1|hazel|1|",
        "highland_toastie|Highland Cheese Toastie|500|Guard Hearty|highland_cheese:1,bread:2|brindle|1|",
        "spiced_lentil_pot|Spiced Lentil Pot|560|Hearty Might|lentil:2,ground_cumin:1,ground_coriander:1,onion:1|varga|2|stove",
        "jerk_plantain|Jerk Plantain|580|Warmth Speed|plantain:2,ember_chili:1,garlic:1|isolde|2|stove",
        "tarn_trout_roast|Tarn Trout Roast|600|Angler Sight|tarn_trout:1,lovage:1,butter:1|ivar|2|stove",
        "whitefish_pie|Whitefish Pie|620|Angler Warmth|arctic_whitefish:1,potato:2,flour:1,butter:1|hilde|2|stove",
        "snapper_grill|Snapper Grill|590|Angler Coolness|mangrove_snapper:1,lemon:1,garlic:1|tobias|2|stove",
        "reef_poke_bowl|Reef Poke Bowl|640|Angler Fortune|reef_tang:1,rice:1,seaweed:1,ginger:1|isolde|2|stove",
        "smoked_cheese_melt|Smoked Cheese Melt|570|Guard Vigor|hickory_cheese:1,potato:2,onion:1|brisa|2|stove",
        "cumin_rice|Cumin Rice|550|Speed Fortune|rice:2,ground_cumin:1,garlic:1|samira|2|stove",
        "oasis_plate|Oasis Plate|680|Fortune Hearty Vigor|oasis_shiner:1,sorghum_flour:1,ground_coriander:1,olive_oil:1|samira|2|stove",
        "silk_road_pilaf|Silk Road Pilaf|700|Speed Warmth Sight|rice:2,ground_cumin:1,ground_coriander:1,hazelnut:1|samira|2|stove",
        "fenugreek_curry|Fenugreek Curry|690|Warmth Vigor Guard|fenugreek:2,turmeric_powder:1,coconut:1,rice:1|pyra|2|stove",
        "glacier_stew|Glacier Stew|720|Coolness Guard Might|glacier_grayling:1,rutabaga:1,leek:1,butter:1|ivar|2|stove",
        "ember_barb_curry|Ember Barb Curry|740|Warmth Angler Might|ember_barb:1,chili_flakes:1,coconut:1,rice:1|pyra|2|stove",
        "cavern_chowder|Cavern Chowder|710|Miner Hearty Guard|cavern_cod:1,potato:2,milk:1,smoked_garlic:1|orrin|2|stove",
        "couriers_feast|Courier's Feast|780|Speed Fortune Vigor|buckwheat_flour:2,egg:2,mozzarella:1,tomato:2|pell|3|oven",
        "highland_roast|Highland Roast|800|Might Guard Hearty|potato:3,highland_cheese:1,smoked_garlic:1,rutabaga:1|mags|3|oven",
        "tidewatchers_banquet|Tidewatcher's Banquet|850|Angler Fortune Hearty|sea_bream:1,john_dory:1,butter:1,lemon:1|finn|3|oven",
        "delvers_pie|Delver's Pie|820|Miner Might Vigor|cavern_cod:1,potato:2,gram_flour:1,onion:1|orrin|3|oven",
        "bastion_hotpot|Bastion Hotpot|860|Guard Hearty Might|leek:2,rutabaga:2,highland_cheese:1,barley_meal:2|hilde|3|oven",
        "spring_tonic_platter|Spring Tonic Platter|790|Vigor Sight Speed|bok_choy:2,ginger:1,kohlrabi:1,garden_pea:2|elowen|3|oven",
        "hearthmakers_table|Hearthmaker's Table|880|Hearty Warmth Guard|pumpkin:2,smoked_egg:1,cassava:2,butter:1|juniper|3|oven",
        "gilded_rice|Gilded Rice|900|Fortune Speed Sight|rice:2,saffron:1,lobster:1,ground_coriander:1|samira|3|oven",
        "cinder_curry|Cinder Curry|830|Warmth Might Angler|ember_chili:1,chipotle:1,ember_barb:1,coconut_oil:1,rice:1|pyra|3|oven",
        "glacier_plate|Glacier Plate|810|Coolness Guard Sight|glacier_grayling:1,lemongrass:2,daikon:1|ivar|3|oven",
        "starlit_dish|Starlit Dish|840|Sight Fortune Coolness|moonlit_mola:1,lantern_squid:1,lemongrass:1,garlic:1|ione|3|oven",
    ];

    private IEnumerable<(ItemInfo Dish, RecipeInfo Recipe)> GoodsDishes()
        => GoodsDishRows.Select(row =>
        {
            string[] part = row.Split('|');
            int price = int.Parse(part[2]);
            ItemInfo dish = Meal(part[0], part[1], price, price + 100, (price + 100) / 10, part[3]);
            RecipeInfo recipe = new()
            {
                Output = part[0],
                Ingredients = part[4].Split(',').Select(entry => entry.Split(':')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1])),
                Teacher = part[5],
                Home = int.Parse(part[6]),
                Station = part[7].Length > 0 ? part[7] : null,
            };

            return (dish, recipe);
        });
}
