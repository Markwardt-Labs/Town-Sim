namespace Markwardt.TownSim;

/// <summary>The great dishes that a cook of the highest standing makes, each giving the third strength of an effect and the second of two more.</summary>
internal sealed partial class Catalog
{
    private List<ItemInfo> CookbookItems()
        =>
        [
            Feast("abyssal_banquet", "Abyssal Banquet", 840, 840, 95, new(BuffKind.Sight, 3), new(BuffKind.Guard, 2), new(BuffKind.Hearty, 2)),
            Feast("phoenix_broth", "Phoenix Broth", 800, 700, 100, new(BuffKind.Vigor, 3), new(BuffKind.Guard, 2), new(BuffKind.Hearty, 2)),
            Feast("bulwark_stew", "Bulwark Stew", 790, 800, 90, new(BuffKind.Guard, 3), new(BuffKind.Might, 2), new(BuffKind.Hearty, 2)),
            Feast("gilded_pastry", "Gilded Pastry", 780, 640, 85, new(BuffKind.Fortune, 3), new(BuffKind.Speed, 2), new(BuffKind.Guard, 2)),
            Feast("windrunner_stew", "Windrunner Stew", 770, 760, 85, new(BuffKind.Speed, 3), new(BuffKind.Hearty, 2), new(BuffKind.Vigor, 2)),
            Feast("anglers_banquet", "Angler's Banquet", 780, 720, 85, new(BuffKind.Angler, 3), new(BuffKind.Fortune, 2), new(BuffKind.Hearty, 2)),
            Feast("deepseam_pie", "Deepseam Pie", 790, 780, 90, new(BuffKind.Miner, 3), new(BuffKind.Guard, 2), new(BuffKind.Might, 2)),
        ];

    private List<RecipeInfo> CookbookRecipes()
        =>
        [
            new() { Output = "abyssal_banquet", Ingredients = Cost(("glowcap", 2), ("truffle", 1), ("cheese", 1), ("saffron", 1)), Teacher = "orrin", Home = 3 },
            new() { Output = "phoenix_broth", Ingredients = Cost(("egg", 2), ("honey", 1), ("kale", 1), ("saffron", 1)), Teacher = "tobias", Home = 3 },
            new() { Output = "bulwark_stew", Ingredients = Cost(("potato", 2), ("yak_cheese", 1), ("onion", 1), ("ember_pepper", 1)), Teacher = "sable", Home = 3 },
            new() { Output = "gilded_pastry", Ingredients = Cost(("flour", 1), ("goat_cheese", 1), ("honey", 2), ("saffron", 1)), Teacher = "samira", Home = 3 },
            new() { Output = "windrunner_stew", Ingredients = Cost(("rice", 2), ("ember_chili", 1), ("hazelnut", 1), ("saffron", 1)), Teacher = "pell", Home = 3 },
            new() { Output = "anglers_banquet", Ingredients = Cost(("salmon", 1), ("rice", 1), ("lime", 1), ("caviar", 1)), Teacher = "finn", Home = 3 },
            new() { Output = "deepseam_pie", Ingredients = Cost(("glowcap", 2), ("flour", 1), ("yak_cheese", 1), ("pine_nut", 1)), Teacher = "bram", Home = 3 },
        ];

    private ItemInfo Feast(string id, string name, int price, int fill, int health, params MealBuff[] buffs)
        => new() { Id = id, Name = name, Kind = ItemKind.Food, Price = price, Fill = fill, Health = health, Buffs = buffs };

    private IEnumerable<RecipeInfo> Levelled(IEnumerable<RecipeInfo> recipes)
        => recipes.Select(recipe => Items[recipe.Output] is { Kind: ItemKind.Food, Tier: > 1 } dish ? recipe with { Cooking = dish.Tier == 2 ? 3 : 6 } : recipe);
}
