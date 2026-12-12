namespace Markwardt.TownSim;

/// <summary>Screens used without a mouse: what it would be told by pointing is told beside the focus, its events sent through the engine as real ones are.</summary>
internal sealed class FocusHintTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private GameScreen? screen;
    private Control? shown;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Removes what was shown.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        screen?.QueueFree();
        shown?.QueueFree();
        (screen, shown) = (null, null);
        await TestScene.Frames();
    }

    /// <summary>A slot of a chest with the focus is named beside it, on screen and clear of the slot, at either end of a row.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AFocusedSlotIsNamedBesideIt()
    {
        await Show();
        List<ItemStack?> contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)];
        contents[0] = new ItemStack { Item = "parsnip_seeds", Count = 3 };
        contents[11] = new ItemStack { Item = "wood", Count = 9 };
        game.Farm.Objects[game.Farm.Index(new Cell(30, 24))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = contents };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.OpenChest, X = 30, Y = 24 });
        await Pad(JoyButton.LeftStick);

        foreach (int at in (int[])[0, 11])
        {
            SlotButton slot = screen!.Menu.All<SlotButton>().ElementAt(at);
            slot.GrabFocus();
            await TestScene.Frames(4);

            screen.Menu.Hinting.ShouldBe(screens.Catalog.Describe(contents[at]!.Item));
            Rect2 box = screen.Menu.All<FocusHint>().Single().GetGlobalRect();
            box.Intersects(slot.GetGlobalRect()).ShouldBeFalse();
            TestScene.GetViewport().GetVisibleRect().Encloses(box).ShouldBeTrue();
        }

        screen!.Menu.All<SlotButton>().ElementAt(1).GrabFocus();
        await TestScene.Frames();
        screen.Menu.Hinting.ShouldBeEmpty();
    }

    /// <summary>The box stands aside for the mouse, comes back with a button, and goes with the menu.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheMouseAndClosingPutTheBoxAway()
    {
        await Show();
        await Pad(JoyButton.Y);
        screen!.Menu.All<SlotButton>().First().GrabFocus();
        await TestScene.Frames(4);
        screen.Menu.Hinting.ShouldNotBeEmpty();

        Input.ParseInputEvent(new InputEventMouseMotion { Position = new Vector2(3, 3), Relative = new Vector2(2, 0) });
        await TestScene.Frames();
        screen.Menu.Hinting.ShouldBeEmpty();

        await Pad(JoyButton.LeftStick);
        screen.Menu.Hinting.ShouldNotBeEmpty();

        await Pad(JoyButton.B);
        screen.Menu.IsOpen.ShouldBeFalse();
        screen.Menu.Hinting.ShouldBeEmpty();
    }

    /// <summary>The arrow keys walk a menu, and what they land on is named.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheArrowKeysWalkAMenu()
    {
        await Show();
        await Press(Key.I);
        screen!.Menu.Page.ShouldBe(MenuPage.Pack);
        Focused().ShouldBeNull();

        await Press(Key.Down);
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("X");

        for (int step = 0; step < 4 && Focused() is not SlotButton; step++)
        {
            await Press(Key.Down);
        }

        SlotButton slot = Focused().ShouldBeOfType<SlotButton>();
        await TestScene.Frames();
        screen.Menu.Hinting.ShouldBe(slot.TooltipText);

        // Another key leaves the focus where it is.
        await Press(Key.Shift);
        Focused().ShouldBe(slot);

        await Press(Key.Escape);
        screen.Menu.Hinting.ShouldBeEmpty();
    }

    /// <summary>A day of the month takes the focus and tells what falls on it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ACalendarDayTellsWhatFallsOnIt()
    {
        await Show();
        game.Arrive([.. screens.Catalog.Villagers.Select(info => info.Id)]);
        await Pad(JoyButton.LeftStick);
        screen!.Menu.Open(MenuPage.Calendar);
        await TestScene.Frames(4);
        List<Button> days = [.. screen.Menu.All<Button>().Where(button => button.ThemeTypeVariation == "DayCell")];
        days.Count.ShouldBe(28);
        Button busy = days.First(day => day.GetParent<Control>().TooltipText.Length > 0);
        busy.GrabFocus();
        await TestScene.Frames(4);

        screen.Menu.Hinting.ShouldBe(busy.GetParent<Control>().TooltipText);
    }

    /// <summary>The arrow keys reach what a talk offers, such as a shop, which has no key of its own.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheArrowKeysWalkATalk()
    {
        await Show();
        game.Arrive("marigold");
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        await TestScene.Frames(4);
        await Press(Key.Down);

        DialoguePanel talk = screen!.All<DialoguePanel>().Single();
        talk.IsAncestorOf(Focused()).ShouldBeTrue();
    }

    /// <summary>Reeling tells a gamepad's player of a gamepad's buttons, and they work.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ReelingWorksFromAGamepad()
    {
        await Show();
        player.Activity = PlayerActivity.Reeling;
        session.Pending.Add(new SimEvent { Kind = SimEventKind.FishBite, Value = 20 });
        await Pad(JoyButton.LeftStick);
        FishingPanel fishing = screen!.All<FishingPanel>().Single();
        fishing.Instruction.ShouldBe("Hold A or X to reel");

        foreach (JoyButton button in (JoyButton[])[JoyButton.A, JoyButton.X])
        {
            Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
            await TestScene.Frames();
            Input.IsActionPressed("use_tool").ShouldBe(button == JoyButton.X);
            Input.IsActionPressed("interact").ShouldBe(button == JoyButton.A);
            Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
            await TestScene.Frames();
        }

        await Press(Key.Shift);
        fishing.Instruction.ShouldBe("Hold Space or X to reel");
    }

    /// <summary>Every button of the character creator can be walked to, and B goes back.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorNeedsOnlyAGamepad()
    {
        int left = 0;
        CharacterCreator creator = new(screens, "Farmer", Appearances.Plain) { Back = () => left++ };
        shown = creator;
        TestScene.AddChild(creator);
        await TestScene.Frames(3);
        await Pad(JoyButton.DpadDown);
        List<Control> reached = [Focused()!];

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

        creator.All<BaseButton>().ShouldAllBe(button => reached.Contains(button));

        await Pad(JoyButton.B);
        left.ShouldBe(1);
    }

    /// <summary>The scenery of the title screen keeps to the edges of a screen wider than the game's own shape.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleSceneryKeepsToTheEdges()
    {
        SubViewport wide = new() { Size = new Vector2I(640, 270) };
        TestScene.AddChild(wide);
        MainMenu title = new(screens, [], new Settings(), "");
        wide.AddChild(title);
        await TestScene.Frames(3);
        List<float> across = [.. title.GetChildren().OfType<TextureRect>().Where(prop => prop.StretchMode != TextureRect.StretchModeEnum.Tile).Select(prop => prop.Position.X)];
        wide.QueueFree();

        across.Max().ShouldBe(640 - 56);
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

    private async Task Press(Key key)
    {
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
        await TestScene.Frames();
        Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
        await TestScene.Frames();
    }
}
