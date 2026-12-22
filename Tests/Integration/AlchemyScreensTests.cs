namespace Markwardt.TownSim;

/// <summary>Tests of the cauldron's page and the brew book.</summary>
internal sealed class AlchemyScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private PlayerState player = null!;
    private FakeSession session = null!;
    private GameScreen screen = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        game = null!;
        player = null!;
        session = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game with a cauldron in it.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 25))] = new MapObject { Kind = ObjectKind.Placed, Item = "cauldron" };
        game.Stand(player, TestAt.Of("settlement", 30, 26));
        session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Things are picked into the pot one at a time and sent off together, and what cannot go in is not offered.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCauldronPageFillsThePot()
    {
        player.Inventory[20] = new ItemStack { Item = "wild_mushroom", Count = 2 };
        player.Inventory[21] = new ItemStack { Item = "mint_herb", Count = 1 };
        player.Inventory[22] = new ItemStack { Item = "diamond", Count = 1 };
        screen._Process(0.05);
        Cell pot = TestAt.Of("settlement", 30, 25);
        screen.Menu.Open(MenuPage.Cauldron, "", pot);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.All<Button>().Count(button => button.Text == "Add").ShouldBe(2);
        screen.All<Button>().Single(button => button.Text == "Light the Fire").Disabled.ShouldBeTrue();

        for (int pick = 0; pick < 2; pick++)
        {
            screen.All<Button>().First(button => button.Text == "Add").EmitSignal(BaseButton.SignalName.Pressed);
            screen._Process(0.05);
            await TestScene.Frames();
        }

        session.Sent.Clear();
        screen.All<Button>().Single(button => button.Text == "Light the Fire").EmitSignal(BaseButton.SignalName.Pressed);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Brew && command.X == pot.X && command.Y == pot.Y && command.Text == "wild_mushroom,mint_herb");
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The journal tells where a lost book is said to lie, and what a found one does.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheJournalListsTheLibrary()
    {
        game.World.Books.Add("atlas");
        BookInfo atlas = game.Services.Catalog.Books.Single(book => book.Id == "atlas");
        BookInfo rest = game.Services.Catalog.Books.Single(book => book.Id == "rest");
        screen._Process(0.05);
        screen.Menu.Open(MenuPage.Journal);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain($"Library 1/{game.Services.Catalog.Books.Count}");
        screen.Words().ShouldContain($"{atlas.Title}: {atlas.Effect}");
        screen.Words().ShouldContain($"???: {rest.Hint}");
    }

    /// <summary>What others earn or do never takes the typing away from whoever is writing on a sign.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TypingOnASignIsNotInterrupted()
    {
        Cell post = TestAt.Of("settlement", 31, 25);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "signpost", Text = "Old words" };
        screen._Process(0.05);
        screen.Menu.Open(MenuPage.Sign, "", post);
        screen._Process(0.05);
        await TestScene.Frames();
        LineEdit words = screen.All<LineEdit>().Single(line => line.PlaceholderText == "What should it say?");
        words.GrabFocus();
        words.Text = "Half typ";
        words.EmitSignal(LineEdit.SignalName.TextChanged, words.Text);

        game.World.Money += 50;
        player.Relationship("rowan").Points += 10;
        game.State.Villagers["rowan"].Mood = "cheerful";
        screen._Process(0.05);
        await TestScene.Frames();

        GodotObject.IsInstanceValid(words).ShouldBeTrue();
        words.HasFocus().ShouldBeTrue();
        words.Text.ShouldBe("Half typ");
    }

    /// <summary>A page for a sign or a cauldron that another farmer has taken up is put away.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task APageForWhatIsGoneCloses()
    {
        Cell post = TestAt.Of("settlement", 31, 25);

        foreach ((MenuPage page, string item, Cell cell) in ((MenuPage, string, Cell)[])[(MenuPage.Sign, "signpost", post), (MenuPage.Cauldron, "cauldron", TestAt.Of("settlement", 30, 25))])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = item };
            screen._Process(0.05);
            screen.Menu.Open(page, "", cell);
            screen._Process(0.05);
            await TestScene.Frames();
            screen.Menu.IsOpen.ShouldBeTrue(item);

            game.Farm.Objects.Remove(game.Farm.Index(cell));
            screen._Process(0.05);
            await TestScene.Frames();

            screen.Menu.IsOpen.ShouldBeFalse(item);
        }
    }

    /// <summary>The brew book names what has been found and only hints at the rest.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheBrewBookHintsAtTheRest()
    {
        game.Arrive("odile");
        game.World.Brews.Add("wellspring_cordial");
        player.Relationship("odile").Points = 750;
        player.Relationship("odile").Level = 2;
        screen.Menu.Open(MenuPage.Journal);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain("Brew Book 1/8");
        screen.Words().ShouldContain("Wild Mushroom + Wild Mint");
        screen.Words().ShouldContain("???: What holds a body up");
        screen.Words().ShouldContain("Odile says one part is Bone.");
        screen.Words().ShouldNotContain("Boar Hide + ");
    }
}
