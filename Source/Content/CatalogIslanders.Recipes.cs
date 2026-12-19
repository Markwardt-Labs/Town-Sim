namespace Markwardt.TownSim;

/// <summary>What the islanders teach once they live in the valley.</summary>
internal sealed partial class Catalog
{
    private List<RecipeInfo> IslanderRecipes()
        =>
        [
            new() { Output = "salt_cod", Ingredients = Cost(("cod", 1), ("sea_salt", 2)), Teacher = "mags" },
            new() { Output = "sailcloth", Ingredients = Cost(("fiber", 12), ("rope", 2)), Teacher = "mags", Home = 1 },
            new() { Output = "pickled_limes", Ingredients = Cost(("lime", 3), ("sea_salt", 2)), Teacher = "mags", Home = 3 },
            new() { Output = "honey_linctus", Ingredients = Cost(("honey", 1), ("lemon", 1)), Teacher = "tobias" },
            new() { Output = "fever_tea", Ingredients = Cost(("elderflower", 2), ("mint_herb", 1), ("honey", 1)), Teacher = "tobias", Home = 2 },
            new() { Output = "captains_grog", Ingredients = Cost(("ale", 1), ("lime", 1)), Teacher = "isolde" },
            new() { Output = "plum_duff", Ingredients = Cost(("flour", 1), ("raisins", 1), ("egg", 1)), Teacher = "isolde", Home = 2 },
            new() { Output = "sea_chart", Ingredients = Cost(("canvas", 1), ("feather", 2), ("old_compass", 1)), Teacher = "isolde", Home = 3 },
            new() { Output = "bog_tea", Ingredients = Cost(("bog_myrtle", 2), ("honey", 1)), Teacher = "brindle" },
            new() { Output = "reed_basket", Ingredients = Cost(("cattail", 6)), Teacher = "brindle", Home = 1 },
            new() { Output = "marsh_cordial", Ingredients = Cost(("lotus", 1), ("bog_myrtle", 2), ("honey", 1)), Teacher = "brindle", Home = 3 },
            new() { Output = "healing_tea", Ingredients = Cost(("nettle", 2), ("elderflower", 2), ("mint_herb", 1)), Teacher = "fenna" },
            new() { Output = "moss_poultice", Ingredients = Cost(("bog_myrtle", 1), ("clay", 2), ("nettle", 2)), Teacher = "fenna", Home = 1 },
            new() { Output = "lotus_balm", Ingredients = Cost(("lotus", 1), ("honey", 1), ("water_lily", 1)), Teacher = "fenna", Home = 2 },
            new() { Output = "tanned_leather", Ingredients = Cost(("boar_hide", 2), ("sea_salt", 1)), Teacher = "ottoline" },
            new() { Output = "coconut_rice", Ingredients = Cost(("rice", 2), ("coconut", 1)), Teacher = "ottoline", Home = 1 },
            new() { Output = "crocskin_satchel", Ingredients = Cost(("croc_hide", 2), ("tanned_leather", 1), ("rope", 1)), Teacher = "ottoline", Home = 3 },
            new() { Output = "ash_peppers", Ingredients = Cost(("ember_pepper", 1), ("potato", 1)), Teacher = "soot" },
            new() { Output = "hotground_hash", Ingredients = Cost(("potato", 2), ("ember_chili", 1), ("onion", 1)), Teacher = "soot", Home = 1 },
            new() { Output = "fired_mug", Ingredients = Cost(("clay", 4), ("coal", 1)), Teacher = "varga" },
            new() { Output = "blown_glass", Ingredients = Cost(("sea_glass", 2), ("coal", 1), ("mineral_salts", 1)), Teacher = "varga", Home = 1 },
            new() { Output = "ember_glass", Ingredients = Cost(("obsidian", 2), ("ember_shard", 1), ("coal", 2)), Teacher = "varga", Home = 3 },
            new() { Output = "spiced_cider", Ingredients = Cost(("apple", 2), ("honey", 1), ("ember_chili", 1)), Teacher = "pyra" },
            new() { Output = "cinder_chili", Ingredients = Cost(("ember_chili", 2), ("tomato", 2), ("onion", 1)), Teacher = "pyra", Home = 2 },
            new() { Output = "hearth_blanket", Ingredients = Cost(("cloth", 1), ("salamander_hide", 1), ("ember_shard", 1)), Teacher = "pyra", Home = 3 },
            new() { Output = "pine_nut_brittle", Ingredients = Cost(("pine_nut", 2), ("maple_syrup", 1)), Teacher = "brisa" },
            new() { Output = "fur_mittens", Ingredients = Cost(("wolf_pelt", 2), ("linen_wrap", 1), ("rope", 1)), Teacher = "brisa", Home = 1 },
            new() { Output = "trapper_stew", Ingredients = Cost(("winterroot", 2), ("onion", 1), ("garlic", 1)), Teacher = "brisa", Home = 3 },
            new() { Output = "pickled_smelt", Ingredients = Cost(("smelt", 2), ("onion", 1), ("sea_salt", 1)), Teacher = "ivar" },
            new() { Output = "ice_hole_stew", Ingredients = Cost(("burbot", 1), ("potato", 1), ("kale", 1)), Teacher = "ivar", Home = 2 },
            new() { Output = "winter_broth", Ingredients = Cost(("bone", 1), ("onion", 1), ("kale", 1)), Teacher = "hilde" },
            new() { Output = "frostberry_cordial", Ingredients = Cost(("frostberry", 2), ("honey", 1)), Teacher = "hilde", Home = 1 },
            new() { Output = "snowdrift_elixir", Ingredients = Cost(("ice_bloom", 1), ("snow_flower", 1), ("honey", 1)), Teacher = "hilde", Home = 3 },
        ];
}
