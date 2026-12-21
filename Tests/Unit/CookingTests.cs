namespace Markwardt.TownSim;

/// <summary>Tests of the cooking skill and its perks.</summary>
internal sealed class CookingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell fire = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player with an empty pack beside a campfire.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("marigold");
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Farm.Objects[game.Farm.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        Empty();
    }

    /// <summary>Cooking raises the skill and counts the servings, and finer dishes teach more.</summary>
    [Test]
    public void CookingIsPractised()
    {
        Stock("wheat", 20);
        Cook("bread", 1);
        int loaf = player.Practice[SkillKind.Cooking];
        loaf.ShouldBeGreaterThan(0);
        game.World.Total("meals").ShouldBeGreaterThanOrEqualTo(1);

        game.Services.Catalog.Items["beet_salad"].Price.ShouldBeGreaterThan(game.Services.Catalog.Items["bread"].Price);
        game.Arrive("hazel");
        Stock("beet", 2);
        Stock("goat_cheese", 1);
        Stock("hazelnut", 1);
        player.Practice[SkillKind.Cooking] += 2000;
        int before = player.Practice[SkillKind.Cooking];
        Cook("beet_salad", 1);
        (player.Practice[SkillKind.Cooking] - before).ShouldBeGreaterThan(loaf);
    }

    /// <summary>A thrifty cook sometimes uses up nothing.</summary>
    [Test]
    public void ThriftSavesIngredients()
    {
        player.Perks.Add("thrifty");
        Stock("wheat", 400);

        for (int batch = 0; batch < 20; batch++)
        {
            Cook("bread", 5);
        }

        int baked = game.World.Total("meals");
        int used = 400 - player.Inventory.CountOf("wheat");
        int each = game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "bread").Ingredients["wheat"];
        used.ShouldBeLessThan(100 * each);
        baked.ShouldBeGreaterThanOrEqualTo(100);
    }

    /// <summary>A chef gets more from a meal, a gourmet strengthens its last effect and a caterer sells it dearer.</summary>
    [Test]
    public void PerksImproveMeals()
    {
        ItemInfo muffin = game.Services.Catalog.Items["blueberry_muffin"];
        player.Perks.Add("chef");
        player.Perks.Add("gourmet");
        player.Perks.Add("caterer");
        player.Fullness = 10;
        game.Hold(player, "blueberry_muffin");
        game.Send(player, CommandKind.Use, here);

        player.Fullness.ShouldBe(10 + (muffin.Fill * 125 / 100));
        player.Potency(BuffKind.Speed).ShouldBe(Math.Min(3, muffin.Buffs[^1].Potency + 1));
        player.Premium(ItemKind.Food).ShouldBe(20);
    }

    /// <summary>No dish can be made from shop goods alone and sold for more than they cost.</summary>
    [Test]
    public void NoDishIsAMoneyLoop()
    {
        ICatalog catalog = game.Services.Catalog;
        Dictionary<string, float> shelves = catalog.Villagers.SelectMany(villager => villager.Stock)
            .GroupBy(offer => offer.Item)
            .ToDictionary(offer => offer.Key, offer => offer.Min(one => (float)one.Price / one.Count));

        foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food && recipe.Ingredients.Keys.All(shelves.ContainsKey)))
        {
            // The best a master can do: an extra serving every time, nothing used one time in five, and every bonus on the sale.
            float earned = catalog.Items[recipe.Output].Price * (recipe.Count + 0.4f) * 1.25f * 1.2f;
            float paid = recipe.Ingredients.Sum(cost => shelves[cost.Key] * cost.Value) * 0.8f;
            earned.ShouldBeLessThan(paid, recipe.Output);
        }
    }

    private void Empty()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = null;
        }
    }

    private void Stock(string item, int count)
        => player.Inventory.Add(game.Services.Catalog.Items[item], count);

    private void Cook(string dish, int times)
        => game.Send(player, CommandKind.Craft, number: times, text: dish);
}
