namespace Markwardt.TownSim;

/// <summary>The title screen under the arrow keys, the name of the held item, messages that pile up and typing in chat.</summary>
internal sealed class InterfaceTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private SubViewport? window;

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
        screens.Art.Access.Apply(new Settings());
        window?.QueueFree();
        window = null;
        await TestScene.Frames();
    }

    /// <summary>The arrows walk every button of every page of the title screen, the older campaigns among them, and out of its text boxes.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheArrowsWalkTheTitleScreen()
    {
        string[] saves = ["a", "b", "c", "d", "e", "f", "g", "h"];

        foreach (TitlePage page in Enum.GetValues<TitlePage>())
        {
            MainMenu title = new(screens, saves, new Settings(), "Fernhollow", "", page);
            TestScene.AddChild(title);
            await TestScene.Frames(3);

            await Press(Key.Down);
            List<Control> reached = [Focused().ShouldNotBeNull()];

            for (int at = 0; at < reached.Count; at++)
            {
                foreach (Key key in (Key[])[Key.Up, Key.Down, Key.Left, Key.Right])
                {
                    reached[at].GrabFocus();

                    if (reached[at] is LineEdit field)
                    {
                        field.Edit();
                        field.CaretColumn = key == Key.Left ? 0 : field.Text.Length;
                    }

                    await Press(key);

                    if (Focused() is { } next && !reached.Contains(next))
                    {
                        reached.Add(next);
                    }
                }
            }

            title.All<BaseButton>().Where(button => button.IsVisibleInTree()).ShouldAllBe(button => reached.Contains(button), page.ToString());
            title.QueueFree();
            await TestScene.Frames();
        }

        MainMenu start = new(screens, saves, new Settings(), "Fernhollow", "", TitlePage.Start);
        TestScene.AddChild(start);
        await TestScene.Frames(3);
        LineEdit name = start.All<LineEdit>().First();
        name.GrabFocus();
        name.Edit();
        name.Deselect();
        name.CaretColumn = name.Text.Length;
        await Press(Key.Left);
        Focused().ShouldBe(name);
        name.CaretColumn.ShouldBe(name.Text.Length - 1);

        await Press(Key.Escape);
        start.Page.ShouldBe(TitlePage.Home);

        start.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Picking another slot names what is now held for a moment, clear of the prompt and the hotbar.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePickedItemIsNamedForAMoment()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        Label named = Named(screen);
        Hud hud = screen.All<Hud>().Single();
        named.IsVisibleInTree().ShouldBeFalse("nothing has been picked yet");

        game.Meet(player, "rowan");
        game.Hold(player, "wood");
        await TestScene.Frames(4);

        named.IsVisibleInTree().ShouldBeTrue();
        named.Text.ShouldBe(screens.Catalog.Items["wood"].Name);
        named.GetGlobalRect().Intersects(Hotbar(screen).GetGlobalRect()).ShouldBeFalse();

        hud.Covered = true;
        hud._Process(0.1);
        named.IsVisibleInTree().ShouldBeFalse("a page is over the screen");
        hud.Covered = false;
        hud.Raised = true;
        hud._Process(0.1);
        named.IsVisibleInTree().ShouldBeTrue();
        named.GetGlobalRect().Position.Y.ShouldBeGreaterThanOrEqualTo(Hotbar(screen).GetGlobalRect().End.Y);

        hud._Process(3);
        named.IsVisibleInTree().ShouldBeFalse();

        game.Send(player, CommandKind.Select, number: 0);
        await TestScene.Frames(3);
        named.Text.ShouldBe(screens.Catalog.Items[player.Held!].Name);
        named.IsVisibleInTree().ShouldBeTrue();
        game.Send(player, CommandKind.Select, number: 0);
        await TestScene.Frames(3);
        named.IsVisibleInTree().ShouldBeFalse("it has been put away");
        game.Send(player, CommandKind.Select, number: 0);
        await TestScene.Frames(3);
        named.IsVisibleInTree().ShouldBeTrue("it is taken out again");
        game.Send(player, CommandKind.Select, number: 10);
        await TestScene.Frames(3);
        named.IsVisibleInTree().ShouldBeFalse("an empty hand has no name");
    }

    /// <summary>Messages that pile up push their way up the screen, not down under the hotbar.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MessagesPileUpClearOfTheRest()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        Hud hud = screen.All<Hud>().Single();

        for (int index = 0; index < 7; index++)
        {
            hud.Toast($"Message {index}: a long piece of news that will not fit on one line of its little wooden board, and then goes on for a good while longer than that.");
        }

        await TestScene.Frames(3);
        hud._Process(0.2);
        await TestScene.Frames(3);

        List<Label> toasts = [.. screen.All<Label>().Where(label => label.Text.StartsWith("Message ", StringComparison.Ordinal))];
        toasts.Count.ShouldBeInRange(2, 6);
        toasts[^1].Text.ShouldStartWith("Message 6");
        float floor = Hotbar(screen).GetGlobalRect().Position.Y;

        foreach (Label toast in toasts)
        {
            toast.GetGlobalRect().End.Y.ShouldBeLessThanOrEqualTo(floor);
        }
    }

    /// <summary>What is said while a page is open wraps beside it instead of running on underneath.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MessagesKeepClearOfAnOpenPage()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        Hud hud = screen.All<Hud>().Single();
        screen.Menu.Open(MenuPage.Pack);
        hud.Toast("That does not fit in your pack, which is full to the brim.");
        await TestScene.Frames(3);
        screen._Process(0.1);
        hud._Process(0.1);
        await TestScene.Frames(3);

        float page = screen.Menu.All<PanelContainer>().First().GetGlobalRect().Position.X;
        Label toast = screen.All<Label>().First(label => label.Text.StartsWith("That does not fit", StringComparison.Ordinal));
        toast.GetGlobalRect().End.X.ShouldBeLessThanOrEqualTo(page);
    }

    /// <summary>What a player says beside a page is laid over its edge, wide enough to read, and over the wardrobe no message is squeezed to nothing.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ChatBesideAPageStaysReadable()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        Hud hud = screen.All<Hud>().Single();
        screen.Menu.Open(MenuPage.Pack);
        hud.Toast("Ada: could somebody bring the watering can down to the pumpkins by the river before evening?", true);
        await TestScene.Frames(3);
        screen._Process(0.1);
        hud._Process(0.1);
        await TestScene.Frames(3);

        Label said = screen.All<Label>().First(label => label.Text.StartsWith("Ada:", StringComparison.Ordinal));
        said.Size.X.ShouldBeGreaterThanOrEqualTo(150);
        said.GetLineCount().ShouldBeLessThanOrEqualTo(5);
        said.ZIndex.ShouldBeGreaterThan(screen.Menu.ZIndex);

        screen.Menu.Open(MenuPage.Wardrobe);
        hud.Toast("The day has turned to evening over the valley.");
        await TestScene.Frames(3);
        screen._Process(0.1);
        hud._Process(0.1);
        await TestScene.Frames(3);

        screen.All<Label>().First(label => label.Text.StartsWith("The day has", StringComparison.Ordinal)).GetLineCount().ShouldBeLessThanOrEqualTo(3);
    }

    /// <summary>What is said and typed stands over the health and hunger shown above the hotbar, not on them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task MessagesAndChatKeepOffTheVitals()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        GameScreen screen = await Show(new Vector2I(480, 270));
        Hud hud = screen.All<Hud>().Single();
        player.Health = 1;
        player.Fullness = 0;
        hud.OpenChat();
        hud.Toast("Ada: could somebody bring the watering can down to the pumpkins by the river before evening?", true);
        await TestScene.Frames(3);
        screen._Process(0.1);
        hud._Process(0.1);
        await TestScene.Frames(3);

        Control vitals = hud.All<Control>().Single(control => control.Name == "Vitals");
        vitals.IsVisibleInTree().ShouldBeTrue();
        hud.All<LineEdit>().Single().GetGlobalRect().Intersects(vitals.GetGlobalRect()).ShouldBeFalse();
        Rect2 said = screen.All<Label>().First(label => label.Text.StartsWith("Ada:", StringComparison.Ordinal)).GetGlobalRect();
        said.Intersects(vitals.GetGlobalRect()).ShouldBeFalse();
        said.Intersects(hud.All<LineEdit>().Single().GetGlobalRect()).ShouldBeFalse();
    }

    /// <summary>A neighbor's entry in the journal reads as a sentence, with or without a tie to the farmer.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ANeighborsEntryReadsWithoutAStrayComma()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        game.Arrive("rowan", "marigold", "halvard");
        player.Relationships["rowan"] = new Relationship { Level = 1 };
        player.Relationships["marigold"] = new Relationship { Level = 2, Status = RelationshipStatus.Married };
        screen.Menu.Open(MenuPage.People);
        await TestScene.Frames(3);

        string words = screen.Menu.Words();
        words.ShouldContain("Acquaintance");
        words.ShouldContain("Married to you");
        words.ShouldNotContain(",.");
        words.ShouldContain("Halvard");
    }

    /// <summary>While a chat line is typed, what the box lets through does nothing in the game.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task NothingIsDoneByKeysOrClicksWhileTyping()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        screen._UnhandledInput(new InputEventAction { Action = "chat", Pressed = true });
        Hud hud = screen.All<Hud>().Single();
        hud.IsTyping.ShouldBeTrue();
        session.Sent.Clear();

        foreach (Key key in (Key[])[Key.F1, Key.Key3, Key.Minus])
        {
            screen._UnhandledInput(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = true });
        }

        foreach (MouseButton button in (MouseButton[])[MouseButton.Left, MouseButton.Right, MouseButton.WheelUp, MouseButton.WheelDown])
        {
            screen._UnhandledInput(new InputEventMouseButton { ButtonIndex = button, Pressed = true });
        }

        foreach (string action in (string[])["inventory", "mount", "next_ride", "move_on", "use_tool", "interact", "emote"])
        {
            screen._UnhandledInput(new InputEventAction { Action = action, Pressed = true });
        }

        session.Sent.ShouldBeEmpty();
        screen.Menu.IsOpen.ShouldBeFalse();
        screen.All<EmoteWheel>().Single().IsOpen.ShouldBeFalse();

        session.Pending.Add(new SimEvent { Kind = SimEventKind.FishBite, Value = 1 });
        await TestScene.Frames(3);
        hud.IsTyping.ShouldBeFalse("the line in the water needs the keys");
    }

    /// <summary>A chat line the host would not take, or one the game took the keys from, is in the box again for its writer.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AChatLineThatWasNotSentIsKept()
    {
        GameScreen screen = await Show(new Vector2I(480, 270));
        Hud hud = screen.All<Hud>().Single();
        LineEdit chat = hud.All<LineEdit>().Single();
        session.Pending.Add(new SimEvent { Kind = SimEventKind.ChatHeld, Text = "first" });
        session.Pending.Add(new SimEvent { Kind = SimEventKind.ChatHeld, Text = "second" });
        await TestScene.Frames(3);
        hud.IsTyping.ShouldBeFalse("the keys are not taken from whoever is walking");

        hud.OpenChat();
        chat.Text.ShouldBe("first");
        chat.CaretColumn.ShouldBe(5);
        hud.CloseChat();
        hud.OpenChat();
        chat.Text.ShouldBe("second");
        hud.CloseChat();
        hud.OpenChat();
        chat.Text.ShouldBeEmpty();

        chat.Text = "half typed";
        session.Pending.Add(new SimEvent { Kind = SimEventKind.ChatHeld, Text = "third" });
        await TestScene.Frames(3);
        chat.Text.ShouldBe("half typed");

        session.Pending.Add(new SimEvent { Kind = SimEventKind.FishBite, Value = 1 });
        await TestScene.Frames(3);
        hud.OpenChat();
        chat.Text.ShouldBe("half typed");
    }

    private async Task<GameScreen> Show(Vector2I size)
    {
        game = new TestGame();
        player = game.Player;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        window = new SubViewport { Size = size };
        TestScene.AddChild(window);
        window.AddChild(screen);
        await TestScene.Frames(4);
        return screen;
    }

    private Label Named(GameScreen screen)
        => screen.All<Label>().Single(label => label.Name == "HeldName");

    private Control Hotbar(GameScreen screen)
        => (Control)screen.All<Hud>().Single().All<SlotButton>().First().GetParent().GetParent();

    private Control? Focused()
        => TestScene.GetViewport().GuiGetFocusOwner();

    private async Task Press(Key key)
    {
        foreach (bool pressed in (bool[])[true, false])
        {
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed });
            await TestScene.Frames();
        }
    }
}
