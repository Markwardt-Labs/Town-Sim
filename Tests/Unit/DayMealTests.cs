namespace Markwardt.TownSim;

/// <summary>Tests of the day's meal: the effects of a food last until the day turns and the next food that gives effects replaces them.</summary>
internal sealed class DayMealTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a game with a hungry farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        catalog = game.Services.Catalog;
        player.Fullness = 100;
    }

    /// <summary>A food that gives effects takes the place of every effect of the day, boosts included.</summary>
    [Test]
    public void ANewMealReplacesTheWholeSet()
    {
        ItemInfo first = Dish(1, 2);
        ItemInfo second = Dish(2, 2, first);
        Eat(first);
        player.Meal.ShouldBe(first.Id);
        player.Feed(BuffKind.Fortune, 1);

        Eat(second);

        player.Meal.ShouldBe(second.Id);
        player.Buffs.Keys.ShouldBe(second.Buffs.Select(buff => buff.Kind), ignoreOrder: true);
        player.MealTier.ShouldBe(second.Tier);
    }

    /// <summary>A food that gives no effects fills and leaves the day's effects as they were.</summary>
    [Test]
    public void ASnackDoesNotReplace()
    {
        ItemInfo meal = Dish(2, 1);
        Eat(meal);
        Dictionary<BuffKind, int> before = player.Buffs.ToDictionary(pair => pair.Key, pair => pair.Value.Potency);
        ItemInfo snack = catalog.Items["bread"];
        snack.Buffs.ShouldBeEmpty();
        int fullness = player.Fullness;

        Eat(snack);

        player.Fullness.ShouldBeGreaterThan(fullness);
        player.Meal.ShouldBe(meal.Id);
        player.Buffs.ToDictionary(pair => pair.Key, pair => pair.Value.Potency).ShouldBe(before);
    }

    /// <summary>Sleeping to the next morning ends the day's meal, and hunger carries on by itself.</summary>
    [Test]
    public void TheDayTurnClearsTheMeal()
    {
        Eat(Dish(2, 1));
        player.Buffs.ShouldNotBeEmpty();

        game.Sleep();

        player.Buffs.ShouldBeEmpty();
        player.Meal.ShouldBeEmpty();
        player.MealTier.ShouldBe(0);
    }

    /// <summary>An effect does not end as the parts of the day pass.</summary>
    [Test]
    public void TheMealLastsThroughEveryPart()
    {
        Eat(Dish(2, 1));
        int tier = player.MealTier;

        game.Services.Days.NextPhase(game.Context);
        game.Services.Days.NextPhase(game.Context);

        game.State.Phase.ShouldBe(DayPhase.Evening);
        player.MealTier.ShouldBe(tier);
    }

    /// <summary>Keeping a better meal is off at first; with it on the host leaves a food that is no better uneaten, and eats one that is.</summary>
    [Test]
    public void KeepBetterMealRefusesAWorseFood()
    {
        ItemInfo strong = Dish(2, 2);
        ItemInfo weak = Dish(1, 2, strong);
        ItemInfo stronger = catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Tier > strong.Tier);
        player.KeepMeal.ShouldBeFalse();
        Eat(strong);

        game.Send(player, CommandKind.KeepMeal, number: 1);
        player.KeepMeal.ShouldBeTrue();
        Take(weak);
        game.Messages.ShouldContain("Your meal stays.");
        player.Inventory.CountOf(weak.Id).ShouldBe(1);
        player.Meal.ShouldBe(strong.Id);
        player.Wants(weak).ShouldBeFalse();

        game.Send(player, CommandKind.Eat, number: 11);
        Take(stronger);
        player.Inventory.CountOf(stronger.Id).ShouldBe(0);
        player.Meal.ShouldBe(stronger.Id);

        game.Send(player, CommandKind.KeepMeal, number: 0);
        player.KeepMeal.ShouldBeFalse();
        Take(weak);
        player.Meal.ShouldBe(weak.Id);
    }

    /// <summary>The lunch pail neither opens a food that would break the day's meal nor, with the switch on, one that may not replace it.</summary>
    [Test]
    public void ThePailLeavesTheMealBe()
    {
        ItemInfo strong = Dish(2, 2);
        ItemInfo weak = Dish(1, 2, strong);
        ItemInfo plain = catalog.Items["bread"];
        Eat(strong);
        player.Fullness = 0;
        player.KeepMeal = true;
        player.Inventory[14] = new ItemStack { Item = "lunch_pail", Count = 1 };
        game.Send(player, CommandKind.Equip, number: 14);
        game.Hold(player, weak.Id);
        player.Inventory[20] = new ItemStack { Item = plain.Id, Count = 1 };

        game.Services.Eating.Pack(game.Context, player).ShouldBeTrue();

        player.Meal.ShouldBe(strong.Id);
        player.Inventory.CountOf(weak.Id).ShouldBe(1);
        player.Fullness.ShouldBeGreaterThan(0);
    }

    /// <summary>Eating a bad slot, a non-food or a stack that is gone does nothing.</summary>
    [Test]
    public void HostileEatCommandsChangeNothing()
    {
        Eat(Dish(2, 1));
        string meal = player.Meal;
        int fullness = player.Fullness;
        player.Inventory[15] = new ItemStack { Item = "wood", Count = 3 };

        foreach (int slot in (int[])[-1, -99, 36, 99, int.MaxValue, int.MinValue, 15, 16])
        {
            game.Send(player, CommandKind.Eat, number: slot);
        }

        game.Send(player, CommandKind.KeepMeal, number: int.MinValue);

        player.Meal.ShouldBe(meal);
        player.Fullness.ShouldBe(fullness);
        player.Inventory.CountOf("wood").ShouldBe(3);
        player.KeepMeal.ShouldBeFalse();
    }

    /// <summary>The day's meal and the switch survive saving and sending.</summary>
    [Test]
    public void TheMealRoundTrips()
    {
        Eat(Dish(2, 2));
        player.KeepMeal = true;

        PlayerState read = game.Services.Json.Read<PlayerState>(game.Services.Json.Write(player));

        read.Meal.ShouldBe(player.Meal);
        read.KeepMeal.ShouldBeTrue();
        read.Buffs.ToDictionary(pair => pair.Key, pair => pair.Value.Potency).ShouldBe(player.Buffs.ToDictionary(pair => pair.Key, pair => pair.Value.Potency));
    }

    /// <summary>An item tells its tier, and a food that gives nothing does not.</summary>
    [Test]
    public void TheDescriptionTellsTheTier()
    {
        ItemInfo great = catalog.Items.Values.First(item => item.Tier == 3 && item.Kind == ItemKind.Food);
        catalog.Describe(great.Id).ShouldContain("Day's meal, tier III");
        catalog.Describe("bread").ShouldNotContain("tier");
    }

    /// <summary>The digest tells the storyteller about the day's meal and what the place the farmer is in asks for.</summary>
    [Test]
    public void TheDigestNamesTheDaysMeal()
    {
        ItemInfo meal = Dish(2, 1);
        Eat(meal);
        player.Map = "mine45";

        VillagerInfo asked = catalog.Villagers.First();
        string text = System.Text.Json.JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = asked.Id, Ticket = 1 }));

        text.ShouldContain(meal.Name.ToLowerInvariant());
        text.ShouldContain("mine45 asks for sight 2");
    }

    private ItemInfo Dish(int tier, int kinds, ItemInfo? not = null)
        => catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Tier == tier && item.Buffs.Count >= kinds && item.Id != not?.Id && (not is null || item.Buffs.All(buff => not.Buffs.All(other => other.Kind != buff.Kind))));

    private void Eat(ItemInfo food)
        => game.Services.Eating.Swallow(game.Context, player, food);

    private void Take(ItemInfo food)
    {
        game.Hold(player, food.Id);
        game.Send(player, CommandKind.Eat, number: player.Selected);
    }
}
