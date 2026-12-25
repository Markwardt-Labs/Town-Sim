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
        Cell chest = TestAt.Of("settlement", 30, 24);
        game.Farm.Objects[game.Farm.Index(chest)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Contents = contents };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.OpenChest, X = chest.X, Y = chest.Y });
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
        Focused().ShouldBeOfType<Button>().Text.ShouldBe("Pack");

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

    /// <summary>The arrow keys read through a long page, scrolling it between buttons that lie far apart and back again.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheArrowKeysReadALongPage()
    {
        await Show();
        for (int number = 0; number < 10; number++)
        {
            game.World.Letters.Add(new Letter { Id = 100 + number, From = "Marigold", Text = "The beans are coming up nicely this year, and the hens are laying.", Day = 1 });
        }

        screen!.Menu.Open(MenuPage.Post, "pell");
        await Press(Key.Down);
        await TestScene.Frames(3);
        ScrollContainer scroll = screen.Menu.All<ScrollContainer>().Single();
        VScrollBar bar = scroll.GetVScrollBar();
        int was = 0;
        (bar.MaxValue - bar.Page).ShouldBeGreaterThan(0, "the page is long enough to need reading through");

        for (int step = 0; step < 200 && bar.Value + bar.Page < bar.MaxValue - 1; step++)
        {
            await Press(Key.Down);
            ((double)(scroll.ScrollVertical - was)).ShouldBeLessThanOrEqualTo(bar.Page, "nothing is skipped over");
            was = scroll.ScrollVertical;
        }

        (bar.Value + bar.Page).ShouldBeGreaterThanOrEqualTo(bar.MaxValue - 1);

        for (int step = 0; step < 200 && scroll.ScrollVertical > 0; step++)
        {
            await Press(Key.Up);
            ((double)(was - scroll.ScrollVertical)).ShouldBeLessThanOrEqualTo(bar.Page, "nothing is skipped over");
            was = scroll.ScrollVertical;
        }

        scroll.ScrollVertical.ShouldBe(0);
    }

    /// <summary>A talk, however long, leaves the farmer and the villager in sight above its panel.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATallTalkLeavesBothInSight()
    {
        await Show();
        game.Arrive("marigold");
        VillagerState marigold = game.State.Villagers["marigold"];
        game.Stand(player, TestAt.Of("settlement", 24, 20));
        (marigold.Map, marigold.X, marigold.Y) = (game.Farm.Id, player.X, player.Y + 1);
        string line = string.Join(' ', Enumerable.Repeat("The beans are coming up nicely this year.", 4));
        player.Conversation = new Conversation { Villager = "marigold", Line = line, Choices = [line, line, line], Ticket = 2 };
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Chat, Text = "Has anyone seen the watering can?" });
        await TestScene.Frames(40);
        Label news = screen!.All<Label>().Single(label => label.Text == "Has anyone seen the watering can?");

        DialoguePanel talk = screen!.All<DialoguePanel>().Single();
        Vector2 corner = screen!.All<WorldView>().Single().Corner;
        float clear = talk.Size.Y - talk.Covering;
        talk.Covering.ShouldBeGreaterThan(0);
        news.GetGlobalRect().End.Y.ShouldBeLessThan(clear, "news is not hidden behind the talk");
        news.GetGlobalRect().End.X.ShouldBeLessThan((player.X * 16) - corner.X - 8, "nor does it lie over those talking");

        foreach ((float x, float y) in (ReadOnlySpan<(float, float)>)[(player.X, player.Y), (marigold.X, marigold.Y)])
        {
            ((y * 16) - corner.Y).ShouldBeLessThanOrEqualTo(clear);
            ((y * 16) - 24 - corner.Y).ShouldBeGreaterThanOrEqualTo(0);
        }

        player.Conversation = null;
        await TestScene.Frames(40);
        talk.Covering.ShouldBe(0);
    }

    /// <summary>The longest of chat lines is read above the panel of the tallest of talks, not across it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ALongMessageClearsTheTopOfATallTalk()
    {
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        TestScene.AddChild(window);
        await Show(window);
        game.Arrive("marigold");
        VillagerState marigold = game.State.Villagers["marigold"];
        game.Stand(player, TestAt.Of("settlement", 24, 20));
        (marigold.Map, marigold.X, marigold.Y) = (game.Farm.Id, player.X, player.Y + 1);
        string line = string.Join(' ', Enumerable.Repeat("The beans are coming up nicely this year.", 8));
        player.Conversation = new Conversation { Villager = "marigold", Line = line, Choices = [line, line, line], Ticket = 3 };
        string said = "Bartholomew: " + string.Join(' ', Enumerable.Repeat("wonderful", 12));
        await TestScene.Frames(40);
        session.Pending.Add(new SimEvent { Kind = SimEventKind.Chat, Text = said });
        await TestScene.Frames(40);

        Label news = screen!.All<Label>().Single(label => label.Text == said);
        DialoguePanel talk = screen!.All<DialoguePanel>().Single();
        talk.Covering.ShouldBeGreaterThan(0);
        news.GetGlobalRect().End.Y.ShouldBeLessThanOrEqualTo(talk.Size.Y - talk.Covering);
        window.QueueFree();
    }

    /// <summary>Beasts crowding a neighbor do not write their names over one another, or over the neighbor's.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task BeastsNamesKeepClearOfOneAnother()
    {
        await Show();
        game.Arrive("marigold");
        VillagerState marigold = game.State.Villagers["marigold"];
        game.Stand(player, TestAt.Of("settlement", 24, 20));
        (marigold.Map, marigold.X, marigold.Y) = (game.Farm.Id, player.X, player.Y - 1);
        string[] names = ["Clementine", "Buttercup", "Marmalade"];

        foreach ((int index, string name) in names.Index())
        {
            game.State.Animals.Add(new AnimalState { Id = 900 + index, Kind = "chicken", Name = name, X = player.X + (index * 0.2f), Y = player.Y - 1, Map = game.Farm.Id });
        }

        await TestScene.Frames(40);
        List<Label> labels = [.. screen!.All<Label>().Where(label => names.Contains(label.Text) || label.Text == "Marigold")];
        labels.Count.ShouldBe(4);
        List<Rect2> written = [.. labels.Select(label =>
        {
            Vector2 size = label.LabelSettings.Font.GetStringSize(label.Text, HorizontalAlignment.Left, -1, label.LabelSettings.FontSize);
            Node2D body = label.GetParent<Node2D>();
            return new Rect2(body.Position + label.Position + new Vector2((label.Size.X - size.X) / 2, 1), new Vector2(size.X, 8));
        })];

        foreach ((int index, Rect2 area) in written.Index())
        {
            written.Skip(index + 1).ShouldAllBe(other => !other.Intersects(area));
        }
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

    /// <summary>A gamepad's buttons reel.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ReelingWorksFromAGamepad()
    {
        await Show();
        player.Activity = PlayerActivity.Reeling;
        session.Pending.Add(new SimEvent { Kind = SimEventKind.FishBite, Value = 20 });
        await Pad(JoyButton.LeftStick);
        screen!.All<FishingPanel>().Single().IsPlaying.ShouldBeTrue();

        foreach (JoyButton button in (JoyButton[])[JoyButton.A, JoyButton.X])
        {
            Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
            await TestScene.Frames();
            Input.IsActionPressed("use_tool").ShouldBe(button == JoyButton.X);
            Input.IsActionPressed("interact").ShouldBe(button == JoyButton.A);
            Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
            await TestScene.Frames();
        }
    }

    /// <summary>Every button on each tab of the character creator can be walked to, the shoulder buttons turn the tabs, and B goes back.</summary>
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

        for (int tab = 0; tab < 3; tab++)
        {
            if (tab > 0)
            {
                await Pad(JoyButton.RightShoulder);
            }

            creator.Editor.Showing.ShouldBe(tab);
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

            creator.All<BaseButton>().Where(button => button.IsVisibleInTree()).ShouldAllBe(button => reached.Contains(button), $"tab {tab}");
        }

        await Pad(JoyButton.B);
        left.ShouldBe(1);
    }

    /// <summary>In the character creator a row that holds options back says why beside the arrow a gamepad has picked out, as the mouse is told by pointing, and the box stands aside when the mouse moves.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheCreatorTellsWhyBesideTheFocus()
    {
        CharacterCreator creator = new(screens, "Farmer", Appearances.Plain);
        shown = creator;
        TestScene.AddChild(creator);
        await TestScene.Frames(3);
        AppearanceEditor editor = creator.Editor;
        int tee = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Graphic tee");
        int layer = Wardrobe.Outfits[tee].AxisOf("Layer");
        editor.Go(2);
        editor.Update(editor.Look.Dressed(tee) with { OutfitChoices = Choices.Usual.With(layer, Wardrobe.Outfits[tee].Axes[layer].Options.ToList().FindIndex(option => option.Name == "Apron")) });
        creator.Hinting.ShouldBeEmpty();

        await Pad(JoyButton.DpadDown);
        Button arrow = editor.FindChild("Outfit_Design_Next", true, false).ShouldBeAssignableTo<Button>().ShouldNotBeNull();
        arrow.GrabFocus();
        await TestScene.Frames(2);
        creator.Hinting.ShouldStartWith("Hidden By Apron: Star, Heart, Sun, Moon,\n");
        FocusHint hint = creator.All<FocusHint>().Single();
        TestScene.GetViewport().GetVisibleRect().Encloses(hint.GetGlobalRect()).ShouldBeTrue(hint.GetGlobalRect().ToString());
        hint.GetGlobalRect().Intersects(arrow.GetGlobalRect()).ShouldBeFalse("the box stands clear of the arrow");

        Input.ParseInputEvent(new InputEventMouseMotion { Position = new Vector2(5, 5), GlobalPosition = new Vector2(5, 5), Relative = new Vector2(3, 0) });
        await TestScene.Frames(2);
        creator.Hinting.ShouldBeEmpty("the mouse shows its own");
    }

    /// <summary>At the largest text the box is as much wider as the letters are, so that lines written to fit a tooltip are not each broken again, and it stays on the screen.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task LargerTextTakesAWiderBox()
    {
        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        shown = new Control();
        TestScene.AddChild(shown);
        SubViewport window = new() { Size = new Vector2I(480, 270) };
        shown.AddChild(window);
        Control root = new() { Theme = screens.Ui.Theme };
        window.AddChild(root);
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        Button target = new() { TooltipText = "Low Bun, Double Buns, Low Side Bun Left,\nLow Side Bun Right", Position = new Vector2(230, 200), Size = new Vector2(20, 20) };
        root.AddChild(target);
        FocusHint hint = new(screens.Ui);
        root.AddChild(hint);
        await TestScene.Frames(2);
        hint.Point(target, root);
        await TestScene.Frames(2);
        int lines = hint.All<Label>().Single().GetLineCount();
        Rect2 box = hint.GetGlobalRect();
        screens.Art.Access.Apply(new Settings());

        lines.ShouldBe(2);
        new Rect2(0, 0, 480, 270).Encloses(box).ShouldBeTrue(box.ToString());
        box.Intersects(target.GetGlobalRect()).ShouldBeFalse();
    }

    /// <summary>The painting behind the title screen covers a screen of any shape, in whole pixels along its bottom edge.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheTitleBackdropCoversAnyScreen()
    {
        foreach (Vector2I shape in (Vector2I[])[new(480, 270), new(640, 270), new(480, 360), new(1000, 300)])
        {
            SubViewport window = new() { Size = shape };
            TestScene.AddChild(window);
            MainMenu title = new(screens, [], new Settings(), "Fernhollow");
            window.AddChild(title);
            await TestScene.Frames(3);
            TitleBackdrop backdrop = title.All<TitleBackdrop>().ShouldHaveSingleItem();
            Rect2 area = backdrop.Area;
            window.QueueFree();

            area.Encloses(new Rect2(Vector2.Zero, shape)).ShouldBeTrue($"{shape}: {area}");
            area.End.Y.ShouldBe(shape.Y);
            (area.Size.X / screens.Art.Title.GetWidth() % 1).ShouldBe(0);
            await TestScene.Frames();
        }
    }

    private async Task Show(Node? under = null)
    {
        game = new TestGame();
        player = game.Player;
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        screen = new GameScreen(screens, session, false);
        (under ?? TestScene).AddChild(screen);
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
