namespace Markwardt.TownSim;

/// <summary>Tests of crafting, buying, selling, upgrades and requests.</summary>
internal sealed class EconomyTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Even the basics are made at a workbench, which stands in front of the tent from the start.</summary>
    [Test]
    public void EverythingIsMadeAtAStation()
    {
        game.Farm.Objects.Values.ShouldContain(found => found.Item == "workbench");
        game.Arrive("rowan");
        Give("wood", 38);
        game.Stand(player, TestAt.Of("settlement", 45, 5));

        game.Send(player, CommandKind.Craft, text: "chest");

        player.Inventory.CountOf("chest").ShouldBe(0);
        game.Messages.ShouldContain("Stand by a workbench to make that.");

        game.Stand(player, game.Farm.PlaceOf("settlement", "home"));
        game.Send(player, CommandKind.Craft, text: "chest");

        player.Inventory.CountOf("chest").ShouldBe(1);
    }

    /// <summary>Using a station opens the crafting of that station.</summary>
    [Test]
    public void UsingAStationOpensItsCrafting()
    {
        Cell bench = game.Farm.CellAt(game.Farm.Objects.First(pair => pair.Value.Item == "workbench").Key);
        game.Stand(player, new Cell(bench.X, bench.Y - 1));

        game.Send(player, CommandKind.Interact, bench);

        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenCrafting && happened.Text == "workbench");
    }

    /// <summary>Recipes turn ingredients into things.</summary>
    [Test]
    public void CraftingUsesIngredients()
    {
        game.Arrive("rowan");
        game.Send(player, CommandKind.Craft, text: "chest");
        player.Inventory.CountOf("chest").ShouldBe(0);
        game.Messages.ShouldContain("You cannot make that yet.");

        Give("wood", 38);
        game.Send(player, CommandKind.Craft, text: "chest");
        game.Send(player, CommandKind.Craft, text: "fence");
        game.Send(player, CommandKind.Craft, text: "nothing");

        player.Inventory.CountOf("chest").ShouldBe(1);
        player.Inventory.CountOf("fence").ShouldBe(4);
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>Taught recipes need their teacher, bars a furnace and food a fire.</summary>
    [Test]
    public void SomeRecipesNeedATeacherOrAStation()
    {
        Give("copper_ore", 5);
        Give("coal", 1);
        game.Send(player, CommandKind.Craft, text: "copper_bar");
        player.Inventory.CountOf("copper_bar").ShouldBe(0);

        game.Arrive("bram");
        game.Send(player, CommandKind.Craft, text: "copper_bar");
        game.Messages.ShouldContain("Stand by a furnace to smelt.");
        game.Farm.Objects[game.Farm.Index(new Cell((int)player.X + 1, (int)player.Y + 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "furnace" };
        game.Send(player, CommandKind.Craft, text: "copper_bar");
        player.Inventory.CountOf("copper_bar").ShouldBe(1);

        Give("wheat", 2);
        game.Arrive("marigold");
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        game.Send(player, CommandKind.Craft, text: "bread");
        game.Messages.ShouldContain("Stand by a campfire or fireplace to cook.");
        game.Stand(player, TestAt.Of("settlement", 25, 19));
        game.Send(player, CommandKind.Craft, text: "bread");
        player.Inventory.CountOf("bread").ShouldBe(4);
    }

    /// <summary>Only the campfire, the workbench and x: every other recipe, the hoe and watering can included, comes from a villager.</summary>
    [Test]
    public void OnlyTheBasicsAreKnownFromTheStart()
    {
        game.Services.Catalog.Recipes.Where(recipe => recipe.Teacher is null && !recipe.Found).Select(recipe => recipe.Output).ShouldBe(["workbench", "campfire", "berry_compote", "mint_tea", "forager_plate", "mushroom_skewers"], true);
    }

    /// <summary>Wild mint and mushrooms cook into tea, a plate and skewers at a campfire with nobody to teach them.</summary>
    [Test]
    public void WildFindsCookWithoutATeacher()
    {
        Give("mint_herb", 2);
        Give("wild_mushroom", 2);
        Give("blackberry", 2);
        game.Stand(player, TestAt.Of("settlement", 25, 19));
        game.Send(player, CommandKind.Craft, text: "mint_tea");
        game.Send(player, CommandKind.Craft, text: "forager_plate");

        player.Inventory.CountOf("mint_tea").ShouldBe(1);
        player.Inventory.CountOf("forager_plate").ShouldBe(1);
        player.Inventory.CountOf("wild_mushroom").ShouldBe(0);

        Give("wild_mushroom", 3);
        game.Send(player, CommandKind.Craft, text: "mushroom_skewers");

        player.Inventory.CountOf("mushroom_skewers").ShouldBe(1);
    }

    /// <summary>Berries gathered by hand stew into a compote at a campfire with nobody to teach it.</summary>
    [Test]
    public void BerriesStewIntoACompote()
    {
        Give("blackberry", 6);
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        game.Send(player, CommandKind.Craft, text: "berry_compote");
        game.Messages.ShouldContain("Stand by a campfire or fireplace to cook.");
        player.Inventory.CountOf("berry_compote").ShouldBe(0);

        game.Stand(player, TestAt.Of("settlement", 25, 19));
        game.Send(player, CommandKind.Craft, text: "berry_compote");

        player.Inventory.CountOf("berry_compote").ShouldBe(1);
        player.Inventory.CountOf("blackberry").ShouldBe(3);
        game.World.Total("crafted_berry_compote").ShouldBe(1);
    }

    /// <summary>A recipe of finer things is taught only once the teacher's home has been raised far enough.</summary>
    [Test]
    public void ATeacherWithAHumbleHomeKeepsFinerRecipesBack()
    {
        RecipeInfo rod = game.Services.Catalog.Recipes.Single(recipe => recipe.Output == "lightning_rod");
        rod.Teacher.ShouldBe("tamsin");
        rod.Home.ShouldBeGreaterThan(0);
        game.Bench(player);
        Give("iron_bar", 2);
        Give("copper_bar", 1);

        game.Send(player, CommandKind.Craft, text: "lightning_rod");
        player.Inventory.CountOf("lightning_rod").ShouldBe(0, "she has not come");

        game.Arrive("tamsin");
        game.Send(player, CommandKind.Craft, text: "lightning_rod");
        player.Inventory.CountOf("lightning_rod").ShouldBe(0, "her home is still a tent");

        game.State.Villagers["tamsin"].HomeTier = rod.Home;
        game.Send(player, CommandKind.Craft, text: "lightning_rod");
        player.Inventory.CountOf("lightning_rod").ShouldBe(1);
    }

    /// <summary>Villagers sell what the level of their home allows, from the shared purse.</summary>
    [Test]
    public void BuyingSpendsTheSharedPurse()
    {
        game.Send(player, CommandKind.Buy, text: "wood", target: "rowan");
        game.World.Money.ShouldBe(500);

        game.Arrive("rowan", "bram");
        game.Send(player, CommandKind.Buy, text: "wood", target: "rowan");
        game.World.Money.ShouldBe(490);
        player.Inventory.CountOf("wood").ShouldBe(1);

        game.Send(player, CommandKind.Buy, text: "iron_ore", target: "bram");
        game.Send(player, CommandKind.Buy, text: "gold_bar", target: "bram");
        game.Send(player, CommandKind.Buy, text: "wood", target: "nobody");
        game.World.Money.ShouldBe(490);

        game.State.Villagers["bram"].HomeTier = 2;
        game.Send(player, CommandKind.Buy, text: "iron_ore", target: "bram");
        game.World.Money.ShouldBe(430);

        game.World.Money = 3;
        game.Send(player, CommandKind.Buy, text: "wood", target: "rowan");
        game.Messages.ShouldContain("Not enough gold.");

        game.World.Money = 100;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => new ItemStack { Item = "hoe", Count = 1 })];
        game.Send(player, CommandKind.Buy, text: "wood", target: "rowan");
        game.Messages.ShouldContain("Your pack is full.");
        game.World.Money.ShouldBe(100);
    }

    /// <summary>Selling pays by the piece, more once the market stands, and never for tools.</summary>
    [Test]
    public void SellingPaysForGoods()
    {
        player.Inventory[20] = new ItemStack { Item = "parsnip", Count = 5 };

        game.Send(player, CommandKind.Sell, number: 20, other: 2);
        game.World.Money.ShouldBe(580);
        game.World.Projects.Add("market");
        game.Send(player, CommandKind.Sell, number: 20, other: 99);

        game.World.Money.ShouldBe(580 + (46 * 3));
        player.Inventory[20].ShouldBeNull();
        game.World.Total("sold").ShouldBe(5);

        game.Send(player, CommandKind.Sell, number: 0, other: 1);
        game.Send(player, CommandKind.Sell, number: -4, other: 1);
        player.Inventory[0].ShouldNotBeNull();
    }

    /// <summary>Only Marigold buys what is carried, and nobody else will take a sale.</summary>
    [Test]
    public void OnlyTheMerchantBuys()
    {
        game.Arrive("marigold", "bram");
        game.Hold(player, "wood", 10);
        int slot = player.Selected;
        int money = game.World.Money;

        player.Visiting = "bram";
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Sell, Number = slot, Other = 10 });
        game.World.Money.ShouldBe(money);
        player.Inventory.CountOf("wood").ShouldBe(10);

        game.Send(player, CommandKind.Sell, number: slot, other: 10);
        game.World.Money.ShouldBeGreaterThan(money);
        player.Inventory.CountOf("wood").ShouldBe(0);
    }

    /// <summary>The blacksmith turns a tool into a better one for bars and money.</summary>
    [Test]
    public void ToolsAreUpgraded()
    {
        Give("copper_bar", 5);
        game.Send(player, CommandKind.Upgrade, number: 2);
        player.Inventory[2]!.Item.ShouldBe("axe");

        game.Arrive("bram");
        game.World.Money = 100;
        game.Send(player, CommandKind.Upgrade, number: 2);
        game.Messages.ShouldContain(message => message.StartsWith("Bram needs", StringComparison.Ordinal));

        game.World.Money = 3000;
        game.Send(player, CommandKind.Upgrade, number: 2);
        player.Inventory[2]!.Item.ShouldBe("axe_1");
        game.World.Money.ShouldBe(2500);
        Give("iron_bar", 5);
        game.Send(player, CommandKind.Upgrade, number: 2);
        player.Inventory[2]!.Item.ShouldBe("axe_2");
        game.World.Money.ShouldBe(500);

        game.Services.Economy.UpgradeOf("axe_4").ShouldBeNull();
        game.Services.Economy.UpgradeOf("wood").ShouldBeNull();
    }

    /// <summary>Reading the mail takes what came with it, once.</summary>
    [Test]
    public void MailGiftsAreTakenOnce()
    {
        game.World.Letters.Add(new Letter { Id = 90, From = "A", Text = "t", Gift = "salad" });

        game.Send(player, CommandKind.ReadMail);
        game.Send(player, CommandKind.ReadMail);

        player.Inventory.CountOf("salad").ShouldBe(1);
        game.World.Letters.ShouldAllBe(letter => letter.Read);
    }

    /// <summary>Boards and fires open their menus.</summary>
    [Test]
    public void FurnitureOpensMenus()
    {
        foreach ((Cell stand, Cell target, SimEventKind kind) in (ReadOnlySpan<(Cell, Cell, SimEventKind)>)
            [(TestAt.Of("settlement", 35, 22), TestAt.Of("settlement", 35, 21), SimEventKind.OpenBoard), (TestAt.Of("settlement", 25, 19), TestAt.Of("settlement", 25, 18), SimEventKind.OpenCrafting)])
        {
            game.Context.Events.Clear();
            game.Stand(player, stand);
            game.Send(player, CommandKind.Interact, target);
            game.Context.Events.ShouldContain(happened => happened.Kind == kind);
        }
    }

    private void Give(string item, int count)
        => player.Inventory.Add(game.Services.Catalog.Items[item], count).ShouldBeTrue();
}
