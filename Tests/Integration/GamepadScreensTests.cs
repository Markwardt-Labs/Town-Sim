namespace Markwardt.TownSim;

/// <summary>Screens walked with a gamepad alone, its events sent through the engine as a real one's are.</summary>
internal sealed class GamepadScreensTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen? screen;
    private MainMenu? title;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Removes what was shown.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen?.QueueFree();
        title?.QueueFree();
        (screen, title) = (null, null);
        await TestScene.Frames();
    }

    /// <summary>The focus walks past the title screen's text boxes, and every control of every page can be reached.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleScreenIsNotStuckAtATextBox()
    {
        foreach (TitlePage page in Enum.GetValues<TitlePage>())
        {
            title = new MainMenu(screens, ["old"], new Settings { Ai = new AiSettings { Provider = AiProvider.Local } }, "Fernhollow", "", page);
            TestScene.AddChild(title);
            await TestScene.Frames();

            await Pad(JoyButton.DpadDown);
            await Pad(JoyButton.DpadDown);

            List<Control> reached = [Focused().ShouldNotBeNull()];

            for (int at = 0; at < reached.Count; at++)
            {
                foreach (Side side in Enum.GetValues<Side>())
                {
                    if (reached[at].FindValidFocusNeighbor(side) is { } next && !reached.Contains(next))
                    {
                        reached.Add(next);
                    }
                }
            }

            title.All<BaseButton>().ShouldAllBe(button => reached.Contains(button), page.ToString());
            title.QueueFree();
            await TestScene.Frames();
        }

        title = null;
    }

    /// <summary>A step down from the tabs goes into a page whose first button is out of sight.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ADownStepEntersAPageFromItsTabs()
    {
        await Show();
        game.Arrive([.. screens.Catalog.Villagers.Select(info => info.Id)]);

        foreach (ProjectInfo project in screens.Catalog.Projects.Take(5))
        {
            game.World.Projects.Add(project.Id);
        }

        await Pad(JoyButton.Back);
        screen!.Menu.Page.ShouldBe(MenuPage.Build);
        await Pad(JoyButton.DpadDown);
        await Pad(JoyButton.DpadDown);

        // The tab bears the same word as the page's buttons, so it is where the focus sits that tells them apart.
        screen.Menu.All<ScrollContainer>().Single().IsAncestorOf(Focused()).ShouldBeTrue();
    }

    /// <summary>The cauldron's fire can be walked to from what is added to it, and lit.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCauldronCanBeLit()
    {
        await Show();
        Cell pot = TestAt.Of("settlement", 30, 24);
        game.Farm.Objects[game.Farm.Index(pot)] = new MapObject { Kind = ObjectKind.Placed, Item = "cauldron" };
        BrewInfo brew = screens.Catalog.Brews[0];
        player.Inventory[20] = new ItemStack { Item = brew.Ingredients[0], Count = 5 };
        player.Inventory[21] = new ItemStack { Item = brew.Ingredients[1], Count = 5 };
        player.Inventory[22] = new ItemStack { Item = screens.Catalog.Brews[1].Ingredients[1], Count = 5 };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.OpenCauldron, X = pot.X, Y = pot.Y });
        await Pad(JoyButton.LeftStick);

        await Pad(JoyButton.DpadDown);
        await Pad(JoyButton.DpadDown);
        await Pad(JoyButton.A);
        await Pad(JoyButton.A);
        await Pad(JoyButton.DpadUp);
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("Light the fire");
        await Pad(JoyButton.A);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Brew);
    }

    /// <summary>The focus stays with its request when another player's takes one above it off the board.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheFocusStaysWithItsRequest()
    {
        await Show();

        foreach ((int id, string villager, string item) in ((int, string, string)[])[(4, "rowan", "wood"), (5, "bram", "stone"), (6, "marigold", "bread")])
        {
            game.World.Requests.Add(new RequestState { Id = id, Villager = villager, Item = item, Count = 1, Reward = 60, Text = "Please." });
            player.Inventory[20 + id] = new ItemStack { Item = item, Count = 1 };
        }

        session.Pending.Add(new SimEvent { Kind = SimEventKind.OpenBoard });
        await Pad(JoyButton.LeftStick);
        await TestScene.Frames();
        screen!.Menu.Press("Requests");
        await TestScene.Frames(2);
        List<Button> deliver = screen!.Menu.Buttons("Deliver");
        deliver[1].GrabFocus();

        game.World.Requests.RemoveAt(0);
        await TestScene.Frames(4);
        await Pad(JoyButton.A);

        session.Sent.Where(command => command.Kind == CommandKind.Fulfill).ShouldHaveSingleItem().Number.ShouldBe(5);
    }

    /// <summary>In the wardrobe the close button keeps the focus it is given, and closes.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheWardrobeCanBeClosedFromItsCloseButton()
    {
        await Show();
        await Pad(JoyButton.LeftStick);
        screen!.Menu.Open(MenuPage.Wardrobe);
        await TestScene.Frames(4);
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("X");

        await Pad(JoyButton.A);

        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A talk drawn again with the same answers leaves the focus where it was.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkDrawnAgainKeepsTheFocus()
    {
        await Show();
        game.Arrive("marigold");
        await Pad(JoyButton.LeftStick);
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        await TestScene.Frames(4);
        DialoguePanel talk = screen!.All<DialoguePanel>().Single();
        talk.Buttons("2. No")[0].GrabFocus();

        game.World.LostBy = "rowan";
        await TestScene.Frames(4);

        Focused().ShouldBeOfType<Button>().Text.ShouldBe("2. No");
    }

    private async Task Show()
    {
        game = new TestGame();
        player = game.Player;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        TestScene.AddChild(screen);
        await TestScene.Frames();
    }

    private Control? Focused()
        => TestScene.GetViewport().GuiGetFocusOwner();

    private async Task Pad(JoyButton button)
    {
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        await TestScene.Frames();
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
        await TestScene.Frames();
    }
}
