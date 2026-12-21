namespace Markwardt.TownSim;

/// <summary>Tests of the furniture, of goods sold in bundles and of the new content hanging together.</summary>
internal sealed class FurnishingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell ahead = TestAt.Of("settlement", 15, 34);
    private readonly string[] furniture = ["armchair", "dining_table", "bookshelf", "floor_lamp", "red_rug", "potted_fern", "easel", "grandfather_clock", "piano", "aquarium", "globe", "banner"];
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 4);

        foreach (Cell cell in (Cell[])[here, ahead])
        {
            game.Farm.SetGround(cell, Ground.Grass);
        }

        game.Stand(player, here);
        game.Context.Events.Clear();
    }

    /// <summary>Every piece can be set down, and only the rug can be walked over.</summary>
    [Test]
    public void FurnitureStandsInTheWayExceptTheRug()
    {
        foreach (string item in furniture)
        {
            game.Services.Catalog.Items[item].Kind.ShouldBe(ItemKind.Placeable, item);
            game.Farm.Objects.Remove(game.Farm.Index(ahead));
            game.Hold(player, item);

            game.Services.Actions.Use(game.Context, player, ahead);

            game.Farm.ObjectAt(ahead)!.Item.ShouldBe(item);
            game.Farm.IsBlocked(ahead).ShouldBe(item != "red_rug", item);
        }
    }

    /// <summary>A rug may be laid under someone's feet, where a chair may not.</summary>
    [Test]
    public void OnlyTheRugGoesUnderFeet()
    {
        game.Hold(player, "armchair");
        game.Services.Actions.Use(game.Context, player, here);
        game.Farm.ObjectAt(here).ShouldBeNull();

        player.Activity = PlayerActivity.Idle;
        game.Hold(player, "red_rug");
        game.Services.Actions.Use(game.Context, player, here);
        game.Farm.ObjectAt(here)!.Item.ShouldBe("red_rug");
    }

    /// <summary>Arrows are sold ten at a time for the one price.</summary>
    [Test]
    public void ArrowsAreSoldByTheBundle()
    {
        VillagerInfo seller = game.Services.Catalog.Villagers.Single(villager => villager.Stock.Any(offer => offer.Item == "arrow"));
        ShopItem arrows = seller.Stock.Single(offer => offer.Item == "arrow");
        arrows.Count.ShouldBe(10);
        game.Arrive(seller.Id);
        game.World.Money = arrows.Price * 2;

        game.Send(player, CommandKind.Buy, text: "arrow", target: seller.Id);
        game.Send(player, CommandKind.Buy, text: "arrow", target: seller.Id);

        player.Inventory.CountOf("arrow").ShouldBe(20);
        game.World.Money.ShouldBe(0);
        seller.Stock.Single(offer => offer.Item == "bow").Count.ShouldBe(1);
    }

    /// <summary>The recipe for arrows, once taught, makes ten.</summary>
    [Test]
    public void ArrowsCanBeMade()
    {
        RecipeInfo recipe = game.Services.Catalog.Recipes.Single(known => known.Output == "arrow");
        game.Arrive(recipe.Teacher!);
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 2);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 1);
        game.Bench(player);

        game.Send(player, CommandKind.Craft, text: "arrow");

        player.Inventory.CountOf("arrow").ShouldBe(10);
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>Insects, offerings and perks name things that exist, with pictures.</summary>
    /// <returns>A task for the loading of the art.</returns>
    [Test]
    public async Task TheNewContentHangsTogether()
    {
        ScreenServices screens = await TestScreens.Load();
        ICatalog catalog = screens.Catalog;

        catalog.Critters.Count.ShouldBeGreaterThanOrEqualTo(50);
        catalog.Critters.Select(critter => critter.Id).ShouldBeUnique();
        catalog.Offerings.Count.ShouldBe(6);
        catalog.Offerings.Select(offering => offering.Id).ShouldBeUnique();
        catalog.Offerings.SelectMany(offering => offering.Needs.Keys).ShouldAllBe(item => catalog.Items.ContainsKey(item));
        catalog.Offerings.SelectMany(offering => offering.Needs.Values).ShouldAllBe(count => count > 0);
        catalog.Perks.Select(perk => perk.Id).ShouldBeUnique();

        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            List<int> levels = [.. catalog.Perks.Where(perk => perk.Skill == skill && perk.Honor is null).Select(perk => perk.Level)];

            levels.Count.ShouldBeGreaterThanOrEqualTo(4, skill.ToString());
            levels.ShouldContain(5, skill.ToString());
            levels.ShouldContain(10, skill.ToString());
        }

        foreach (CritterInfo critter in catalog.Critters)
        {
            catalog.Items[critter.Id].Kind.ShouldBe(ItemKind.Bug);
            catalog.Items[critter.Id].Price.ShouldBeGreaterThan(0);
            critter.Seasons.ShouldNotBeEmpty();
            critter.Maps.ShouldNotBeEmpty();
            critter.Phases.ShouldNotBeEmpty();
            critter.Phases.Distinct().Count().ShouldBe(critter.Phases.Count);
            screens.Art.Has("critter_" + critter.Id).ShouldBeTrue(critter.Id);
        }

        string[] pictures = [.. furniture, .. furniture.Select(item => "item_" + item), .. catalog.Critters.Select(critter => "item_" + critter.Id), "item_net", "item_bow", "item_arrow", "fx_arrow", "shrine", "shrine_lit"];
        pictures.Where(name => !screens.Art.Has(name)).ShouldBeEmpty();
    }
}
