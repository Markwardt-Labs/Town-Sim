namespace Markwardt.TownSim;

/// <summary>Screens that stay sound when things change or fail under an open page.</summary>
internal sealed class ScreenRobustnessTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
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
        session = null!;
        player = null!;
        screen = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Shows a game whose session the test controls.</summary>
    /// <returns>A task for the first frames.</returns>
    [Setup]
    public async Task Setup()
    {
        game = new TestGame();
        player = game.Player;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        Tick();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A talk that begins while a page is open, as one asked for just before may, takes neither the focus nor the number keys from it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkUnderAPageLeavesTheFocusAndKeysToThePage()
    {
        Feed(new InputEventJoypadButton { ButtonIndex = JoyButton.Y, Pressed = true });
        Tick();
        await TestScene.Frames();
        screen.Menu.Page.ShouldBe(MenuPage.Pack);

        player.Conversation = new Conversation { Villager = "rowan", Ticket = 1, Line = "Fine day.", Choices = ["Yes", "No"] };
        Tick();
        await TestScene.Frames();

        screen.Menu.IsAncestorOf(screen.GetViewport().GuiGetFocusOwner()).ShouldBeTrue();
        screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key1 });
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Reply);

        screen.Menu.Close();
        Tick();
        await TestScene.Frames();

        screen.All<DialoguePanel>().Single().IsAncestorOf(screen.GetViewport().GuiGetFocusOwner()).ShouldBeTrue("the talk takes up the focus once the page is gone");
    }

    /// <summary>The popup a right click opens over a text box is shut by gamepad B, though it takes everything pressed.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGamepadShutsATextBoxesPopup()
    {
        screen.All<Hud>().Single().OpenChat();
        await TestScene.Frames();
        LineEdit box = screen.All<LineEdit>().Single(line => line.IsVisibleInTree());
        Vector2 at = box.GetGlobalRect().GetCenter();

        foreach (bool down in (bool[])[true, false])
        {
            screen.GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Right, Pressed = down }, true);
        }

        box.GetMenu().Visible.ShouldBeTrue();
        Press(JoyButton.B);
        box.GetMenu().Visible.ShouldBeFalse();
        Press(JoyButton.B);
        screen.All<Hud>().Single().IsTyping.ShouldBeFalse();
    }

    /// <summary>A page lying over a talk is shut by its own key, and the talk is left as it was.</summary>
    [Test]
    public void APageOverATalkIsShutByItsOwnKey()
    {
        screen.Menu.Open(MenuPage.Pack);
        player.Conversation = new Conversation { Villager = "rowan", Ticket = 1, Line = "Fine day.", Choices = ["Yes", "No"] };
        Tick();

        screen._UnhandledInput(new InputEventAction { Action = "journal", Pressed = true });
        screen.Menu.IsOpen.ShouldBeTrue("another page's key does nothing over a talk");

        screen._UnhandledInput(new InputEventAction { Action = "inventory", Pressed = true });
        screen.Menu.IsOpen.ShouldBeFalse();
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.EndTalk);
    }

    /// <summary>A game that fails to close still leaves a title screen, which says what happened.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGameThatFailsToCloseStillReturnsToTheTitle()
    {
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        FakeSession failing = new() { State = game.State, PlayerId = player.Id, IsHost = true, Failing = new InvalidOperationException("the port would not let go") };
        Mock<IGameLauncher> launcher = Launcher(failing);
        // The game screen of the other tests would hear the presses too.
        TestScene.RemoveChild(screen);
        (Main main, MainMenu title) = await Title(launcher.Object, preferences.Object);
        title.Press("Continue");
        await TestScene.Frames();

        main.All<GameScreen>().Single().Left!.Invoke("");
        await TestScene.Frames();

        failing.Disposed.ShouldBeTrue();
        main.All<GameScreen>().ShouldBeEmpty();
        main.All<MainMenu>().ShouldHaveSingleItem().All<Label>().ShouldContain(label => label.Text.Contains("the port would not let go"));
        main.QueueFree();
        TestScene.AddChild(screen);
        await TestScene.Frames();
    }

    /// <summary>The journal's way to the songs names no key, whichever device is in hand.</summary>
    [Test]
    public void TheJournalNamesNoKey()
    {
        game.World.Songs.Add(screens.Catalog.Songs[0].Id);
        screen.Menu.Open(MenuPage.Journal);
        Tick();
        screen.Menu.Buttons("Play a Song").ShouldHaveSingleItem();

        screen.Menu.Pad = true;
        Tick();

        screen.Menu.Buttons("Play a Song").ShouldHaveSingleItem();
    }

    /// <summary>Another thing landing in the slot of what was picked is not itself picked, so its card does not appear under the hand.</summary>
    [Test]
    public void WhatFillsAPickedSlotIsNotPicked()
    {
        player.Inventory[14] = new ItemStack { Item = "wood", Count = 5 };
        screen.Menu.Open(MenuPage.Pack);
        Tick();
        screen.Menu.All<SlotButton>().ElementAt(14).EmitSignal(BaseButton.SignalName.Pressed);
        Tick();
        screen.Menu.Buttons("Throw Away").ShouldHaveSingleItem();

        player.Inventory[14] = new ItemStack { Item = "stone", Count = 2 };
        Tick();

        screen.Menu.Buttons("Throw Away").ShouldBeEmpty();
    }

    /// <summary>A recipe that can be made stays shown, though what is picked up meanwhile would make one earlier in the list.</summary>
    [Test]
    public void ARecipeThatCanBeMadeStaysUnderTheMakeButton()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = null;
        }

        List<RecipeInfo> open = [.. screens.Catalog.Recipes.Where(recipe => recipe.Teacher is "marigold" or "rowan" && recipe.Home == 0 && recipe.Renown == 0)];
        game.Arrive("marigold", "rowan");
        // Food is listed first on the page, and gear last.
        RecipeInfo food = open.First(recipe => screens.Catalog.Items[recipe.Output].Kind == ItemKind.Food);
        RecipeInfo gear = open.First(recipe => screens.Catalog.Items[recipe.Output].Kind is not (ItemKind.Food or ItemKind.Placeable));
        int place = 0;

        void Carry(RecipeInfo recipe)
        {
            foreach ((string item, int count) in recipe.Ingredients)
            {
                player.Inventory[place++] = new ItemStack { Item = item, Count = count };
            }
        }

        Carry(gear);
        screen.Menu.Open(MenuPage.Craft);
        Tick();
        string shown = Card();

        Carry(food);
        Tick();

        Card().ShouldBe(shown);
    }

    /// <summary>The wardrobe belongs to no place, so being knocked down or carried elsewhere leaves it open.</summary>
    [Test]
    public void TheWardrobeStaysOpenWhereverOneIs()
    {
        screen.Menu.Open(MenuPage.Wardrobe);
        player.Activity = PlayerActivity.Downed;
        Tick();
        Tick();

        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.Wardrobe);
    }

    /// <summary>A disk that will not take the settings stops no press: pages are left and games are started all the same.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task SettingsThatCannotBeWrittenStopNothing()
    {
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        preferences.Setup(store => store.Save(The<Settings>.IsAnyValue)).Throws<IOException>();
        Mock<IGameLauncher> launcher = Launcher(new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true });
        (Main main, MainMenu title) = await Title(launcher.Object, preferences.Object);

        title.Press("Settings");
        title.Press("Back");
        title.Page.ShouldBe(TitlePage.Home);
        title.All<Label>().ShouldContain(label => label.Text.Contains("could not be saved"), "the player is told");
        title.Press("Continue");
        await TestScene.Frames();

        main.All<GameScreen>().ShouldHaveSingleItem();
        main.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A second press that arrives before the title screen is gone starts no second game.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TwoPressesInOneFrameStartOneGame()
    {
        Mock<ISettingsStore> preferences = new Mock<ISettingsStore>();
        preferences.Setup(store => store.Load()).Returns(new Settings());
        Mock<IGameLauncher> launcher = Launcher(new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true });
        // The game screen of the other tests would hear the presses too.
        TestScene.RemoveChild(screen);
        (Main main, MainMenu title) = await Title(launcher.Object, preferences.Object);
        Press(JoyButton.DpadDown);
        title.Buttons("Continue")[0].GrabFocus();

        Press(JoyButton.A);
        Press(JoyButton.A);
        await TestScene.Frames();

        launcher.Assert(starter => starter.Host("old", false, The<Settings>.IsAnyValue, null), Invoked.Once);
        main.QueueFree();
        await TestScene.Frames();
    }

    private Mock<IGameLauncher> Launcher(IGameSession started)
    {
        Mock<IGameLauncher> launcher = new Mock<IGameLauncher>();
        launcher.Setup(starter => starter.FreshName()).Returns("fresh");
        launcher.Setup(starter => starter.Knows(The<string>.IsAnyValue, The<Settings>.IsAnyValue)).Returns(true);
        launcher.Setup(starter => starter.Host(The<string>.IsAnyValue, The<bool>.IsAnyValue, The<Settings>.IsAnyValue, The<Newcomer?>.IsAnyValue)).Returns((started, ""));
        return launcher;
    }

    private async Task<(Main Main, MainMenu Title)> Title(IGameLauncher launcher, ISettingsStore preferences)
    {
        Mock<ISaveStore> saves = new Mock<ISaveStore>();
        saves.Setup(store => store.List()).Returns(["old"]);
        Main main = new()
        {
            Art = screens.Art,
            Characters = screens.Characters,
            Catalog = screens.Catalog,
            Ui = screens.Ui,
            Bubbles = screens.Bubbles,
            Sounds = screens.Sounds,
            Economy = screens.Economy,
            Settlement = screens.Settlement,
            Ranch = screens.Ranch,
            Fleet = screens.Fleet,
            Pets = screens.Pets,
            Merchant = screens.Merchant,
            Alchemy = screens.Alchemy,
            Hutch = screens.Hutch,
            Displays = screens.Displays,
            Supper = screens.Supper,
            Shrine = screens.Shrine,
            Errands = screens.Errands,
            Neighbors = screens.Neighbors,
            Bonds = screens.Bonds,
            Timetable = screens.Timetable,
            Launcher = launcher,
            Saves = saves.Object,
            Preferences = preferences,
        };
        TestScene.AddChild(main);
        await TestScene.Frames();
        typeof(Main).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [Array.Empty<string>()]);
        await TestScene.Frames();
        return (main, main.All<MainMenu>().Single());
    }

    private void Press(JoyButton button)
    {
        Feed(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        Feed(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
    }

    private string Card()
        => screen.Menu.Buttons("Make")[0].GetParent().All<Label>().First().Text;

    private void Tick()
        => screen._Process(0.02);

    private void Feed(InputEvent input)
    {
        Input.ParseInputEvent(input);
        Input.FlushBufferedEvents();
    }
}
