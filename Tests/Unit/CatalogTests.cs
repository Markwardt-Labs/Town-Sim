namespace Markwardt.TownSim;

/// <summary>Tests that the content tables refer only to things that exist.</summary>
internal sealed class CatalogTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>Everything drunk is an item that can be taken.</summary>
    [Test]
    public void EveryDrinkCanBeTaken()
    {
        catalog.Drinks.ShouldContain("coffee_cup");
        catalog.Drinks.ShouldContain("juice_parsnip");
        catalog.Drinks.ShouldNotContain("bread");
        catalog.Drinks.ShouldAllBe(id => catalog.Items.ContainsKey(id) && catalog.Items[id].IsEdible);
    }

    /// <summary>Every item named by a recipe, a shop, a gift list, a catch, a drop or a cost exists.</summary>
    [Test]
    public void EveryReferencedItemExists()
    {
        IEnumerable<string> referenced = catalog.Recipes.SelectMany(recipe => recipe.Ingredients.Keys.Append(recipe.Output))
            .Concat(catalog.Villagers.SelectMany(villager => villager.Loved.Concat(villager.Liked).Concat(villager.Disliked).Concat(villager.Stock.Select(offer => offer.Item))))
            .Concat(catalog.Fish.Select(fish => fish.Id))
            .Concat(catalog.Enemies.Values.SelectMany(enemy => enemy.Drops.Keys))
            .Concat(catalog.Projects.SelectMany(project => project.Materials.Keys))
            .Concat(catalog.Obstacles.SelectMany(obstacle => obstacle.Materials.Keys))
            .Concat(catalog.Crops.Keys)
            .Concat(catalog.Crops.Values.Where(crop => !crop.IsHybrid).Select(crop => crop.Id + "_seeds"));

        referenced.Where(item => !catalog.Items.ContainsKey(item)).ShouldBeEmpty();
    }

    /// <summary>Teachers, helpers and requirements name villagers and projects that exist.</summary>
    [Test]
    public void EveryReferencedVillagerAndProjectExists()
    {
        catalog.Recipes.Where(recipe => recipe.Teacher is not null).ShouldAllBe(recipe => catalog.Villager(recipe.Teacher!) != null);
        catalog.Obstacles.ShouldAllBe(obstacle => catalog.Villager(obstacle.Helper) != null);
        catalog.Projects.Where(project => project.Requires is not null).ShouldAllBe(project => catalog.Projects.Any(other => other.Id == project.Requires));
        catalog.Villagers.Count.ShouldBeGreaterThanOrEqualTo(36);
        catalog.Villager("nobody").ShouldBeNull();
    }

    /// <summary>Only tools take a slot each, and only food and produce can be eaten.</summary>
    [Test]
    public void ItemsStackAndAreEdibleByKind()
    {
        catalog.Items["hoe"].Stacks.ShouldBeFalse();
        catalog.Items["wood"].Stacks.ShouldBeTrue();
        catalog.Items["bread"].IsEdible.ShouldBeTrue();
        catalog.Items["stone"].IsEdible.ShouldBeFalse();
    }

    /// <summary>Inventory slots add, count, remove and pay without ever half paying.</summary>
    [Test]
    public void InventoriesAddAndPayWholly()
    {
        List<ItemStack?> slots = [null, null];

        slots.Add(catalog.Items["wood"], 5).ShouldBeTrue();
        slots.Add(catalog.Items["wood"], 5).ShouldBeTrue();
        slots.Add(catalog.Items["hoe"]).ShouldBeTrue();
        slots.Add(catalog.Items["stone"]).ShouldBeFalse();
        slots.HasRoom(catalog.Items["wood"]).ShouldBeTrue();
        slots.HasRoom(catalog.Items["hoe"]).ShouldBeFalse();
        slots.CountOf("wood").ShouldBe(10);

        Dictionary<string, int> costs = new() { ["wood"] = 4, ["stone"] = 1 };
        slots.Pay(costs).ShouldBeFalse();
        slots.CountOf("wood").ShouldBe(10);
        slots.Remove("wood", 11).ShouldBeFalse();
        slots.Remove("wood", 10).ShouldBeTrue();
        slots[0].ShouldBeNull();
        slots.Pay(new Dictionary<string, int> { ["hoe"] = 1 }).ShouldBeTrue();
        slots.ShouldAllBe(slot => slot == null);
    }

    /// <summary>The calendar turns over four seasons of 28 days, and the journal keeps the newest sixty.</summary>
    [Test]
    public void TheWorldKeepsItsCalendarAndJournal()
    {
        WorldFacts world = new() { Day = 28 };
        world.Season.ShouldBe(Season.Spring);
        world.Day = 29;
        world.Season.ShouldBe(Season.Summer);
        world.DayOfSeason.ShouldBe(1);
        world.Day = 113;
        world.Year.ShouldBe(2);
        world.Season.ShouldBe(Season.Spring);

        for (int entry = 0; entry < 70; entry++)
        {
            world.Record("entry " + entry);
        }

        world.Journal.Count.ShouldBe(60);
        world.Journal[^1].ShouldBe("Spring 1, year 2: entry 69");
    }
}
