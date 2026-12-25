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

            title.All<BaseButton>().Where(button => button.IsVisibleInTree()).ShouldAllBe(button => reached.Contains(button), page.ToString());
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

        await Pad(JoyButton.Y);
        screen!.Menu.Page.ShouldBe(MenuPage.Pack);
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
        await Pad(JoyButton.A);
        await Pad(JoyButton.A);
        await Pad(JoyButton.DpadUp);
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("Light the Fire");
        await Pad(JoyButton.A);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Brew);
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
        screen.Menu.Buttons("Close")[0].GrabFocus();
        Focused().ShouldBeOfType<Button>().TooltipText.ShouldBe("Close");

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

    /// <summary>A pull of the right trigger rolls once, and a flick of the right stick folds the mission panel once, but not over a page, which the stick scrolls; the key caps then name the pad's buttons.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATriggerAndAFlickPressOnce()
    {
        await Show();
        Hud hud = screen!.All<Hud>().Single();
        Control key = hud.GetChildren().OfType<Control>().Single(child => child.Name == "MissionKey");

        await Push(JoyAxis.TriggerRight, 0.7f, 1, 0.8f, 1, 0);
        session.Sent.Count(command => command.Kind == CommandKind.Roll).ShouldBe(1);

        await Push(JoyAxis.RightY, 0.7f, 1, 0.8f, 1, 0);
        hud.MissionShut.ShouldBeTrue();
        key.All<Label>().Single().Text.ShouldBe("R↓");

        await Pad(JoyButton.Y);
        await Push(JoyAxis.RightY, 0.7f, 1, 0);
        screen!.Menu.IsOpen.ShouldBeTrue();
        hud.MissionShut.ShouldBeTrue();
    }

    /// <summary>The gesture wheel is opened with Select, walked with the D-pad, picked from with A and put away with B.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheGestureWheelIsUsedWithThePad()
    {
        await Show();
        EmoteWheel wheel = screen!.All<EmoteWheel>().Single();

        await Pad(JoyButton.Back);
        wheel.IsOpen.ShouldBeTrue();
        await Pad(JoyButton.DpadRight);
        await Pad(JoyButton.A);
        wheel.IsOpen.ShouldBeFalse();
        session.Sent.Single(command => command.Kind == CommandKind.Emote).Number.ShouldBe(1);

        await Pad(JoyButton.Back);
        await Pad(JoyButton.B);
        wheel.IsOpen.ShouldBeFalse();
        screen!.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A page reached with the pad opens with its own tab picked out, so that pressing A does not turn to another.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task APageOpensOnItsOwnTab()
    {
        await Show();

        await Pad(JoyButton.Start);

        screen!.Menu.Page.ShouldBe(MenuPage.Journal);
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("Journal");
    }

    /// <summary>A gamepad that picked a keyboard's slot in the controls gets out of it with any button.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task APadButtonLeavesAKeyboardSlot()
    {
        ControlsPanel list = new(screens, new Settings());
        TestScene.AddChild(list);
        await TestScene.Frames();
        list.Listen("chat", 0);

        list.Take(new InputEventJoypadButton { ButtonIndex = JoyButton.B, Pressed = true }).ShouldBeTrue();

        list.Listening.ShouldBeNull();
        list.Chosen().Bindings.ShouldBeEmpty();
        list.QueueFree();
        await TestScene.Frames();
    }

    private async Task Push(JoyAxis axis, params float[] tilts)
    {
        foreach (float tilt in tilts)
        {
            Input.ParseInputEvent(new InputEventJoypadMotion { Axis = axis, AxisValue = tilt });
            await TestScene.Frames();
        }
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
