namespace Markwardt.TownSim;

/// <summary>Tests of the lasting effects that dishes give, which grow in number and strength with their worth.</summary>
internal sealed class MealBuffTests(Node testScene) : TestClass(testScene)
{
    private readonly BuffKind[] wards = [BuffKind.Warmth, BuffKind.Coolness, BuffKind.Sight];
    private readonly int[] tiers = [0, 150, 300, 450, 550, 650, 750, int.MaxValue];
    private TestGame game = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a game for its catalog.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        catalog = game.Services.Catalog;
    }

    /// <summary>Every kind of effect, the three wards too, comes with at least nine foods, among the cheap, the middling and the dear.</summary>
    [Test]
    public void EveryKindIsCarriedAcrossTheTiers()
    {
        foreach (BuffKind kind in Enum.GetValues<BuffKind>().Where(kind => kind != BuffKind.None))
        {
            List<ItemInfo> carriers = Carrying(kind).ToList();
            carriers.Count.ShouldBeGreaterThanOrEqualTo(9, kind.ToString());
            carriers.Count(item => item.Price < 300).ShouldBeGreaterThan(0, $"{kind} cheap");
            carriers.Count(item => item.Price is >= 300 and < 550).ShouldBeGreaterThan(0, $"{kind} mid");
            carriers.Count(item => item.Price >= 550).ShouldBeGreaterThan(0, $"{kind} dear");
        }
    }

    /// <summary>Each ward has at least three cheap single-effect dishes, three middling ones at the first strength and three dear ones at the second or third.</summary>
    [Test]
    public void EachWardHasALadder()
    {
        foreach (BuffKind ward in wards)
        {
            List<(ItemInfo Item, int Potency)> found = Carrying(ward).Where(item => item.Kind == ItemKind.Food).Select(item => (item, item.Buffs.Single(buff => buff.Kind == ward).Potency)).ToList();
            found.Count(entry => entry.Item.Buffs.Count == 1 && entry.Potency == 1).ShouldBeGreaterThanOrEqualTo(3, $"{ward} cheap");
            found.Count(entry => entry.Item.Buffs.Count > 1 && entry.Potency == 1).ShouldBeGreaterThanOrEqualTo(3, $"{ward} mid");
            found.Count(entry => entry.Potency >= 2).ShouldBeGreaterThanOrEqualTo(3, $"{ward} high");
            found.Count(entry => entry.Potency == 3).ShouldBeGreaterThan(0, $"{ward} third");
            found.Where(entry => entry.Potency >= 2).ShouldAllBe(entry => entry.Item.Price >= 450, ward.ToString());
            found.Where(entry => entry.Potency == 3).ShouldAllBe(entry => entry.Item.Buffs.Count == 3, ward.ToString());
        }
    }

    /// <summary>Every dish that wards off the heat, cold or dark can be learned: its recipe has a teacher who lives in the valley or on an island, at a home the game offers.</summary>
    [Test]
    public void EveryWardDishCanBeMade()
    {
        foreach (ItemInfo dish in wards.SelectMany(Carrying).Distinct())
        {
            RecipeInfo? recipe = catalog.Recipes.FirstOrDefault(known => known.Output == dish.Id);
            recipe.ShouldNotBeNull(dish.Id);
            recipe.Home.ShouldBeLessThanOrEqualTo(3, dish.Id);
            recipe.Renown.ShouldBeLessThanOrEqualTo(140, dish.Id);

            if (recipe.Teacher is { } teacher)
            {
                catalog.Villagers.ShouldContain(villager => villager.Id == teacher, dish.Id);
            }

            recipe.Ingredients.Keys.ShouldAllBe(part => catalog.Items.ContainsKey(part), dish.Id);
        }
    }

    /// <summary>Raw finds, crops, fish and such give no effect, and a simple snack gives one at the first strength at most.</summary>
    [Test]
    public void RawThingsGiveNothing()
    {
        catalog.Items.Values.Where(item => item.Kind is not (ItemKind.Food or ItemKind.Artisan)).ShouldAllBe(item => item.Buffs.Count == 0);
        catalog.Items.Values.Where(item => item.Kind == ItemKind.Artisan && (item.Id.StartsWith("jam_", StringComparison.Ordinal) || item.Id.StartsWith("juice_", StringComparison.Ordinal) || item.Id.StartsWith("pickles_", StringComparison.Ordinal) || item.Id.StartsWith("smoked_", StringComparison.Ordinal) || item.Id.StartsWith("roe_", StringComparison.Ordinal))).ShouldAllBe(item => item.Buffs.Count == 0);
        catalog.Items.Values.Where(item => item.Kind == ItemKind.Food && item.Price < 150).ShouldAllBe(item => item.Buffs.Count <= 1 && item.Buffs.All(buff => buff.Potency == 1));
    }

    /// <summary>No food gives more than three effects, each of a different kind at a strength from one to three.</summary>
    [Test]
    public void NoFoodGivesTooMuch()
    {
        foreach (ItemInfo item in catalog.Items.Values.Where(item => item.Buffs.Count > 0))
        {
            item.Buffs.Count.ShouldBeLessThanOrEqualTo(3, item.Id);
            item.Buffs.Select(buff => buff.Kind).Distinct().Count().ShouldBe(item.Buffs.Count, item.Id);
            item.Buffs.ShouldAllBe(buff => buff.Kind != BuffKind.None && buff.Potency >= 1 && buff.Potency <= 3, item.Id);
            item.IsEdible.ShouldBeTrue(item.Id);
        }
    }

    /// <summary>A dish worth twice as much as a cooked one gives at least as much strength in all, and on average more with each step up in worth.</summary>
    [Test]
    public void DearerDishesGiveMore()
    {
        List<ItemInfo> dishes = catalog.Items.Values.Where(item => item.Kind == ItemKind.Food && item.Price > 0).ToList();
        dishes.Where(dish => dish.Price >= 150).ShouldAllBe(dish => dish.Buffs.Count > 0);
        List<double> means = [];

        for (int tier = 0; tier < tiers.Length - 1; tier++)
        {
            List<ItemInfo> inTier = dishes.Where(dish => dish.Price >= tiers[tier] && dish.Price < tiers[tier + 1]).ToList();
            means.Add(inTier.Count == 0 ? 0 : inTier.Average(Points));
        }

        for (int tier = 1; tier < means.Count; tier++)
        {
            means[tier].ShouldBeGreaterThanOrEqualTo(means[tier - 1], $"tier {tier}");
        }

        foreach (ItemInfo dear in dishes)
        {
            dishes.Where(cheap => cheap.Price >= 150 && dear.Price >= cheap.Price * 2).ShouldAllBe(cheap => Points(dear) >= Points(cheap), dear.Id);
        }
    }

    /// <summary>An item's description lists every effect it gives.</summary>
    [Test]
    public void TheDescriptionTellsEveryEffect()
    {
        foreach (ItemInfo item in catalog.Items.Values.Where(item => item.Buffs.Count > 0))
        {
            string text = catalog.Describe(item.Id);
            item.Buffs.ShouldAllBe(buff => text.Contains(buff.Telling), item.Id);
        }

        catalog.Describe("ember_stew").ShouldContain("Heat harms less III");
    }

    /// <summary>Eating a feast sets all its effects running at their strengths.</summary>
    [Test]
    public void AFeastSetsEveryEffectRunning()
    {
        game.Player.Fullness = 100;
        game.Services.Eating.Swallow(game.Context, game.Player, catalog.Items["ember_stew"]);

        game.Player.Potency(BuffKind.Warmth, game.State.Minutes).ShouldBe(3);
        game.Player.Potency(BuffKind.Might, game.State.Minutes).ShouldBe(2);
        game.Player.Potency(BuffKind.Guard, game.State.Minutes).ShouldBe(2);
    }

    private IEnumerable<ItemInfo> Carrying(BuffKind kind)
        => catalog.Items.Values.Where(item => item.Buffs.Any(buff => buff.Kind == kind));

    private int Points(ItemInfo item)
        => item.Buffs.Sum(buff => buff.Potency);
}
