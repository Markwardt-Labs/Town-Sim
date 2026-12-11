namespace Markwardt.TownSim;

/// <summary>Smoke tests of every page of the menu with a town that has something on each.</summary>
internal sealed class GameMenuTests(Node testScene) : TestClass(testScene)
{
    private readonly List<PlayerCommand> sent = [];
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private GameMenu menu = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Makes a town and its menu.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        sent.Clear();
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan", "marigold", "bram");
        game.World.Money = 100_000;
        game.World.Tier = 3;
        game.World.Requests.Add(new RequestState { Id = 4, Villager = "rowan", Item = "wood", Count = 5, Reward = 60, Text = "Planks, please.", LastDay = 3 });
        game.World.Letters.Add(new Letter { Id = 9, From = "Marigold", Text = "A little something.", Gift = "bread", Day = 1 });
        game.World.Record("Something happened.");
        player.Relationship("rowan").Points = 600;
        player.Relationship("rowan").Status = RelationshipStatus.Married;
        game.State.Villagers["marigold"].Partner = "bo";
        player.Inventory[20] = new ItemStack { Item = "wood", Count = 9 };
        player.Inventory[21] = new ItemStack { Item = "bread", Count = 2 };
        menu = new GameMenu(screens, sent.Add);
        TestScene.AddChild(menu);
        await TestScene.Frames();
    }

    /// <summary>Removes the menu.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Nothing is drawn while the menu is shut.</summary>
    [Test]
    public void AClosedMenuStaysClosed()
    {
        Refresh();

        menu.IsOpen.ShouldBeFalse();
        menu.Words().ShouldNotContain("Chronicle");
    }

    /// <summary>Every page shows what it is about.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryPageCanBeShown()
    {
        (MenuPage Page, string Subject, string Expected)[] pages =
        [
            (MenuPage.Pack, "", "your hotbar"),
            (MenuPage.Craft, "", "Neighbors teach more"),
            (MenuPage.Journal, "", "Something happened."),
            (MenuPage.Build, "", "Materials come from"),
            (MenuPage.Shop, "rowan", "Rowan's wares"),
            (MenuPage.Shop, "marigold", "Marigold's wares"),
            (MenuPage.Shop, "bram", "Tool upgrades"),
            (MenuPage.Board, "", "Planks, please."),
            (MenuPage.Mail, "", "A little something."),
            (MenuPage.Pause, "", "A test status."),
        ];

        foreach ((MenuPage page, string subject, string expected) in pages)
        {
            menu.Open(page, subject);
            Refresh();
            await TestScene.Frames(1);
            menu.Words().ShouldContain(expected, Case.Sensitive, page.ToString());
        }

        foreach (VillagerInfo info in game.Services.Catalog.Villagers.Where(info => info.Stock.Count > 0))
        {
            menu.Open(MenuPage.Shop, info.Id);
            Should.NotThrow(Refresh, info.Id);
        }
    }

    /// <summary>An item picked in the pack can be moved, eaten or thrown away.</summary>
    [Test]
    public void TheGridMovesAndUsesItems()
    {
        menu.Open(MenuPage.Pack);
        Refresh();
        Slot(21);
        Refresh();
        menu.Press("Eat");
        menu.Press("Throw away");
        Slot(30);

        sent.ShouldContain(command => command.Kind == CommandKind.Eat && command.Number == 21);
        sent.ShouldContain(command => command.Kind == CommandKind.Trash && command.Number == 21);
        sent.ShouldContain(command => command.Kind == CommandKind.Swap && command.Number == 21 && command.Other == 30);

        sent.Clear();
        Refresh();
        Slot(35);
        Slot(34);
        sent.ShouldBeEmpty("empty slots cannot be picked");
    }

    /// <summary>The buttons of each page ask the host for what they say.</summary>
    [Test]
    public void ButtonsAskTheHost()
    {
        menu.Open(MenuPage.Shop, "rowan");
        Refresh();
        menu.Press("Buy");
        menu.Press("1");
        menu.Press("All");

        menu.Open(MenuPage.Shop, "bram");
        Refresh();
        menu.Press("Upgrade");

        menu.Open(MenuPage.Craft);
        Refresh();
        menu.Press("Make");

        menu.Open(MenuPage.Build);
        Refresh();
        menu.Buttons("Build").Last().EmitSignal(BaseButton.SignalName.Pressed);

        menu.Open(MenuPage.Board);
        Refresh();
        menu.Press("Deliver");

        sent.Select(command => command.Kind).ShouldBe([CommandKind.Buy, CommandKind.Sell, CommandKind.Sell, CommandKind.Upgrade, CommandKind.Craft, CommandKind.Build, CommandKind.Fulfill]);
        sent.Last().Number.ShouldBe(4);
    }

    /// <summary>The page is redrawn when what it shows changes.</summary>
    [Test]
    public void ThePageFollowsTheGame()
    {
        game.World.Requests.Clear();
        menu.Open(MenuPage.Board);
        Refresh();
        menu.Words().ShouldContain("Nothing pinned up today.");

        game.World.Requests.Add(new RequestState { Id = 8, Villager = "bram", Item = "coal", Count = 2, Text = "Coal!", LastDay = 2 });
        Refresh();

        menu.Words().ShouldContain("Coal!");
        menu.Words().ShouldNotContain("Nothing pinned up today.");
    }

    /// <summary>Without a carpenter there is nothing to build.</summary>
    [Test]
    public void BuildingNeedsACarpenter()
    {
        game.State.Villagers["rowan"].Arrived = false;
        menu.Open(MenuPage.Build);
        Refresh();

        menu.Words().ShouldContain("You need a carpenter");
    }

    /// <summary>A chest gives and takes, and closes when it is gone.</summary>
    [Test]
    public void AChestGivesAndTakes()
    {
        MapState home = game.State.Maps["home"];
        (int index, MapObject chest) = home.Objects.First(pair => pair.Value.Contents is not null);
        chest.Contents![0] = new ItemStack { Item = "coal", Count = 3 };
        game.Stand(player, new Cell(3, 4), "home");
        menu.Open(MenuPage.Chest, "", home.CellAt(index));
        Refresh();

        Slot(0);
        menu.All<SlotButton>().ElementAt(chest.Contents.Count + 20).EmitSignal(BaseButton.SignalName.Pressed);

        sent.ShouldContain(command => command.Kind == CommandKind.ChestTake && command.Number == 0);
        sent.ShouldContain(command => command.Kind == CommandKind.ChestPut && command.Number == 20 && command.Cell == home.CellAt(index));

        home.Objects.Remove(index);
        Refresh();
        menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The tabs, the close button and the pause buttons work.</summary>
    [Test]
    public void TheMenuCanBeLeft()
    {
        int quits = 0;
        menu.Quit = () => quits++;
        menu.Open(MenuPage.Pack);
        menu.Press("Journal");
        menu.Page.ShouldBe(MenuPage.Journal);
        menu.Press("X");
        menu.IsOpen.ShouldBeFalse();

        menu.Open(MenuPage.Pause);
        Refresh();
        menu.Press("Save and quit to the main menu");
        menu.Press("Resume");

        quits.ShouldBe(1);
        menu.IsOpen.ShouldBeFalse();
    }

    private void Refresh()
        => menu.Refresh(game.State, player, "A test status.");

    private void Slot(int index)
        => menu.All<SlotButton>().ElementAt(index).EmitSignal(BaseButton.SignalName.Pressed);
}
