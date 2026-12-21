namespace Markwardt.TownSim;

/// <summary>Tests that the strengths of meal effects that later places ask for can only be had by cooking, and that a cook can always get there.</summary>
internal sealed class CookingGateTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell fire = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a game for its catalog.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        catalog = game.Services.Catalog;
    }

    /// <summary>For every band of hazard places there is a dish that can be cooked whose effects meet everything the place asks for at once.</summary>
    [Test]
    public void EveryBandCanBeMetByOneCookedDish()
    {
        foreach (string map in (string[])["mine25", "cinder", "mine35", "glacier", "mine45", "mine65", "mine85", "mine100"])
        {
            IReadOnlyList<MealBuff> needs = game.Services.Wards.Needs(map);
            needs.ShouldNotBeEmpty(map);
            Cooked().Any(dish => needs.All(need => dish.Buffs.Any(buff => buff.Kind == need.Kind && buff.Potency >= need.Potency))).ShouldBeTrue(map);
        }
    }

    /// <summary>The bands climb to the second and third strength, and ask for more than a ward at the bottom.</summary>
    [Test]
    public void TheBandsClimbThroughTheTiers()
    {
        IEnumerable<int> strengths = new[] { "mine25", "mine45", "mine85" }.SelectMany(map => game.Services.Wards.Needs(map).Select(need => need.Potency));
        strengths.ShouldContain(1);
        strengths.ShouldContain(2);
        strengths.ShouldContain(3);
        game.Services.Wards.Needs("mine85").Select(need => need.Kind).Distinct().Count().ShouldBeGreaterThan(2);
    }

    /// <summary>Every dish of the second or third strength is made by a recipe or a machine, none is a raw find, and the recipes ask the cooking level for their tier.</summary>
    [Test]
    public void StrongFoodIsAlwaysMade()
    {
        HashSet<string> machined = [.. catalog.Machines.Select(machine => machine.Output)];

        foreach (ItemInfo food in catalog.Items.Values.Where(item => item.Tier > 1))
        {
            food.Kind.ShouldBeOneOf(ItemKind.Food, ItemKind.Artisan, ItemKind.Brew);
            RecipeInfo? recipe = catalog.Recipes.FirstOrDefault(known => known.Output == food.Id);
            (recipe is not null || machined.Contains(food.Id)).ShouldBeTrue(food.Id);

            if (recipe is not null && food.Kind == ItemKind.Food)
            {
                recipe.Cooking.ShouldBe(food.Tier == 2 ? 3 : 6, food.Id);
            }
        }

        foreach (ItemInfo raw in catalog.Items.Values.Where(item => item.Kind is ItemKind.Forage or ItemKind.Produce or ItemKind.Fish))
        {
            raw.Buffs.ShouldBeEmpty(raw.Id);
        }
    }

    /// <summary>Every effect has a cooked dish at each of the three strengths, and each of those has a teacher that lives here at a home the game raises, with ingredients that exist.</summary>
    [Test]
    public void EveryEffectHasACookableLadder()
    {
        foreach (BuffKind kind in Enum.GetValues<BuffKind>().Where(kind => kind != BuffKind.None))
        {
            for (int strength = 1; strength <= 3; strength++)
            {
                List<ItemInfo> found = [.. Cooked().Where(dish => dish.Buffs.Any(buff => buff.Kind == kind && buff.Potency == strength))];
                found.ShouldNotBeEmpty($"{kind} {strength}");
            }
        }

        foreach (ItemInfo dish in Cooked())
        {
            RecipeInfo recipe = catalog.Recipes.First(known => known.Output == dish.Id);
            recipe.Home.ShouldBeLessThanOrEqualTo(3, dish.Id);
            recipe.Ingredients.Keys.ShouldAllBe(ingredient => catalog.Items.ContainsKey(ingredient), dish.Id);

            if (recipe.Teacher is { } teacher)
            {
                catalog.Villager(teacher).ShouldNotBeNull(dish.Id);
            }
        }
    }

    /// <summary>A cook below the level a dish asks for cannot make it, and one at the level can.</summary>
    [Test]
    public void TheCookingLevelGatesTheDish()
    {
        PlayerState player = game.Player;
        game.Arrive("tobias");
        game.State.Villagers["tobias"].HomeTier = 3;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
        game.Farm.Objects[game.Farm.Index(fire)] = new MapObject { Kind = ObjectKind.Placed, Item = "campfire", Health = 1 };
        RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == "phoenix_broth");
        recipe.Cooking.ShouldBe(6);

        foreach ((string ingredient, int count) in recipe.Ingredients)
        {
            player.Inventory.Add(catalog.Items[ingredient], count);
        }

        game.Send(player, CommandKind.Craft, number: 1, text: "phoenix_broth");
        player.Inventory.CountOf("phoenix_broth").ShouldBe(0);
        game.Messages.ShouldContain("That asks for cooking level 6.");

        player.Practice[SkillKind.Cooking] = 1100;
        player.Level(SkillKind.Cooking).ShouldBe(6);
        game.Send(player, CommandKind.Craft, number: 1, text: "phoenix_broth");
        player.Inventory.CountOf("phoenix_broth").ShouldBeGreaterThanOrEqualTo(1);
    }

    private IEnumerable<ItemInfo> Cooked()
        => catalog.Recipes.Where(recipe => catalog.Items[recipe.Output] is { Kind: ItemKind.Food, Tier: > 0 }).Select(recipe => catalog.Items[recipe.Output]);
}
