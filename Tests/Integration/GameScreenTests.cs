namespace Markwardt.TownSim;

/// <summary>Smoke tests of the screen of a running game, driven with input the way a player drives it.</summary>
internal sealed class GameScreenTests(Node testScene) : TestClass(testScene)
{
    private readonly List<string> left = [];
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
        left.Clear();
        game = new TestGame();
        player = game.Player;
        game.World.Cleared.Add("bridge");
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true, IsShared = true };
        screen = new GameScreen(screens, session, true) { Left = left.Add };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        Tick();
        session.Sent.Clear();
    }

    /// <summary>Removes the screen.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        foreach (string action in (string[])["move_right", "use_tool", "sprint"])
        {
            Input.ActionRelease(action);
        }

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Until the game arrives the screen says it is connecting; then it shows the time of day.</summary>
    /// <returns>A task for the test.</returns>
    [Test]
    public async Task TheScreenWaitsForTheGame()
    {
        FakeSession empty = new();
        GameScreen waiting = new(screens, empty, false);
        TestScene.AddChild(waiting);
        await TestScene.Frames();

        waiting.Words().ShouldContain("Connecting to the host...");
        waiting.Session.ShouldBeSameAs(empty);
        waiting.QueueFree();

        screen.All<TextureRect>().ShouldContain(picture => picture.Texture == screens.Art.Get("ui_morning"));
    }

    /// <summary>A run's flags outlast the view clearing itself for another map, and the clock is shown.</summary>
    [Test]
    public void ARunIsDrawnAcrossMaps()
    {
        player.Dash = new DashState { Course = "none", Map = "overworld", Flags = [TestAt.Of("settlement", 20, 30), TestAt.Of("settlement", 30, 30)], Mounted = false, Gold = 12 };
        Tick();
        screen.Words().ShouldContain("Flag 1 of 1");

        game.Stand(player, TestAt.Of("forest", 24, 20), "forest");
        Tick();
        game.Stand(player, TestAt.Of("settlement", 32, 24));
        Tick();
        player.Dash = null;
        Tick();
        screen.Words().ShouldNotContain("Flag 1 of 1");
    }

    /// <summary>A day's contest keeps its score on the line over the hotbar until it closes.</summary>
    [Test]
    public void AContestKeepsItsScoreInSight()
    {
        game.World.Day = 42;
        game.World.Festival = "Fishing Derby";
        game.World.Derby[player.Id] = 3;
        Tick();
        screen.Words().ShouldContain("Derby catch 3");

        game.World.FestivalClosed = true;
        Tick();
        screen.Words().ShouldNotContain("Derby catch 3");
    }

    /// <summary>On a large map only the standing things about the view are drawn, and those about a place the farmer reaches are drawn on arriving.</summary>
    [Test]
    public void OnlyWhatIsAboutTheViewStands()
    {
        MapState farm = game.Farm;
        screen.All<Sprite2D>().Count().ShouldBeLessThan(farm.Objects.Count / 4);

        Cell tree = farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Tree).Select(pair => farm.CellAt(pair.Key)).OrderByDescending(cell => Math.Abs(cell.X - player.X) + Math.Abs(cell.Y - player.Y)).First();
        Vector2 foot = new((tree.X + 0.5f) * 16, (tree.Y + 1) * 16);
        screen.All<Sprite2D>().ShouldNotContain(picture => picture.Position.DistanceTo(foot) < 20);

        game.Stand(player, new Cell(tree.X, tree.Y + 2));

        for (int frame = 0; frame < 20; frame++)
        {
            Tick();
        }

        screen.All<Sprite2D>().ShouldContain(picture => picture.Position.DistanceTo(foot) < 20);
        screen.All<Sprite2D>().Count().ShouldBeLessThan(farm.Objects.Count / 4);
    }

    /// <summary>A beast that wandered while the farmer was elsewhere is not drawn as though it had just walked that far.</summary>
    [Test]
    public void ABeastForgetsItsHeadingWithTheMap()
    {
        game.World.Weather = Weather.Rain;
        Cell henAt = TestAt.Of("settlement", 30, 20);
        AnimalState hen = new() { Id = 700, Kind = "chicken", Name = "Clover", X = henAt.X + 0.5f, Y = henAt.Y + 0.5f };
        game.State.Animals.Add(hen);
        Tick();

        game.Stand(player, new Cell(9, 11), "home");
        Tick();
        hen.Y += 3;
        game.Stand(player, TestAt.Of("settlement", 32, 24));
        Tick();

        string coat = screens.Art.Coat("animal_chicken", hen.Id);
        Rect2 standing = screens.Art.Region(coat);
        Rect2 fidgeting = screens.Art.Region(coat + "_idle");
        Rect2 toward = screens.Art.Region(coat + "_down");
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.RegionEnabled && (standing.Encloses(sprite.RegionRect) || fidgeting.Encloses(sprite.RegionRect)));
        screen.All<Sprite2D>().ShouldNotContain(sprite => sprite.RegionEnabled && toward.Encloses(sprite.RegionRect));
    }

    /// <summary>The reeling gauge crosses to the other side for a farmer whom the camera, stopped at a map's edge, has left where it would stand.</summary>
    [Test]
    public void TheFishingGaugeKeepsClearOfTheFarmer()
    {
        FishingPanel fishing = screen.All<FishingPanel>().Single();
        game.Stand(player, TestAt.Of("settlement", 32, 30));
        Tick();
        fishing.Aside.ShouldBeFalse();
        float right = fishing.Gauge.Position.X;

        game.Stand(player, new Cell(game.Farm.Width - 6, 30));
        Tick();
        fishing.Aside.ShouldBeTrue();
        fishing.Gauge.End.X.ShouldBeLessThan(right);
    }

    /// <summary>The mine is darkened at its edges by a vignette that the open air does not have.</summary>
    [Test]
    public void TheMineHasAVignette()
    {
        TextureRect Vignette()
            => screen.FindChildren("*", "TextureRect", true, false).OfType<TextureRect>().First(rect => rect.Texture is GradientTexture2D);

        Vignette().Visible.ShouldBeFalse();

        game.Stand(player, new Cell(15, 20), "mine1");
        Tick();
        Vignette().Visible.ShouldBeTrue();

        game.Stand(player, TestAt.Of("settlement", 24, 20), "settlement");
        Tick();
        Vignette().Visible.ShouldBeFalse();
    }

    /// <summary>A storyteller chosen in the pause menu takes over once the settings are left.</summary>
    [Test]
    public void AStorytellerChosenInPlayTakesOver()
    {
        screen.Menu.Open(MenuPage.Settings);
        Tick();
        screen.Menu.All<Button>().Single(button => button.Text.StartsWith("AI Storyteller", StringComparison.Ordinal)).EmitSignal(BaseButton.SignalName.Pressed);
        Tick();
        session.Retold.ShouldBeEmpty();

        screen.Menu.Close();
        Tick();
        Tick();

        session.Retold.ShouldHaveSingleItem().Provider.ShouldNotBe(new AiSettings().Provider);
    }

    /// <summary>A signpost's page writes what is picked, and is shut when its writer is carried elsewhere.</summary>
    [Test]
    public void ASignpostIsWrittenFromItsPage()
    {
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 24))] = new MapObject { Kind = ObjectKind.Placed, Item = "signpost" };
        Happen(new SimEvent { Kind = SimEventKind.OpenSign, X = TestAt.Of("settlement", 30, 24).X, Y = TestAt.Of("settlement", 30, 24).Y });
        screen.Menu.Page.ShouldBe(MenuPage.Sign);
        Tick();
        screen.Menu.Press("Gone fishing");
        session.Sent.ShouldContain(command => command.Kind == CommandKind.Write && command.Cell == TestAt.Of("settlement", 30, 24) && command.Text == "Gone fishing");
        screen.Menu.IsOpen.ShouldBeFalse();

        Happen(new SimEvent { Kind = SimEventKind.OpenSign, X = TestAt.Of("settlement", 30, 24).X, Y = TestAt.Of("settlement", 30, 24).Y });
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 30, 24))] = new MapObject();
        Tick();
        screen.Menu.IsOpen.ShouldBeFalse();

        Press("inventory");
        player.Activity = PlayerActivity.Downed;
        Tick();
        screen.Menu.IsOpen.ShouldBeTrue("the pack is theirs wherever they are");

        Happen(new SimEvent { Kind = SimEventKind.OpenBoard });
        Tick();
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A bed asks whether to sleep or rest, and being asked to move on shows the question once the screen is free, until it is over.</summary>
    [Test]
    public void TheBedAndTheAskingToMoveOnOpenTheirPages()
    {
        Happen(new SimEvent { Kind = SimEventKind.OpenBed });
        screen.Menu.Page.ShouldBe(MenuPage.Bed);
        screen.Menu.Close();

        Press("inventory");
        Happen(new SimEvent { Kind = SimEventKind.AskMoveOn, Text = "Bo", Value = 2 });
        screen.Menu.Page.ShouldBe(MenuPage.Pack, "the question waits until the pack is shut");
        screen.Menu.Close();
        Tick();

        screen.Menu.Page.ShouldBe(MenuPage.Agree);
        screen.Menu.Words().ShouldContain("Bo: Evening");

        session.Sent.Clear();
        Happen(new SimEvent { Kind = SimEventKind.MoveOnEnded });
        screen.Menu.IsOpen.ShouldBeFalse();
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Vote);

        Happen(new SimEvent { Kind = SimEventKind.AskMoveOn, Text = "Bo", Value = 1 });
        Happen(new SimEvent { Kind = SimEventKind.MoveOnEnded });
        Tick();
        screen.Menu.IsOpen.ShouldBeFalse("a question that is over is not shown");
    }

    /// <summary>A crafting station's panel stands alone, with none of the tabs, and is left behind with its station.</summary>
    [Test]
    public void TheCraftingPanelHasNoTabs()
    {
        Press("inventory");
        Tick();
        screen.Menu.Buttons("Pack").Single().IsVisibleInTree().ShouldBeTrue();
        Press("inventory");
        Tick();

        Happen(new SimEvent { Kind = SimEventKind.OpenCrafting, Text = "workbench" });
        screen.Menu.Page.ShouldBe(MenuPage.Craft);
        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Buttons("Pack").Single().IsVisibleInTree().ShouldBeFalse();

        player.Activity = PlayerActivity.Downed;
        Tick();
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The menu keys open and close their pages, and the host is told while a menu is open.</summary>
    [Test]
    public void MenuKeysOpenPages()
    {
        foreach ((string action, MenuPage page) in (ReadOnlySpan<(string, MenuPage)>)[("inventory", MenuPage.Pack), ("journal", MenuPage.Journal), ("map", MenuPage.Map)])
        {
            Press(action);
            Tick();
            screen.Menu.IsOpen.ShouldBeTrue();
            screen.Menu.Page.ShouldBe(page);
            Press(action);
            Tick();
            screen.Menu.IsOpen.ShouldBeFalse();
        }

        session.Sent.Count(command => command is { Kind: CommandKind.Menu, Number: 1 }).ShouldBe(3);
        session.Sent.Count(command => command is { Kind: CommandKind.Menu, Number: 0 }).ShouldBe(3);

        Press("menu_close");
        screen.Menu.Page.ShouldBe(MenuPage.Pause);
        Press("interact");
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Interact);
        Press("menu_close");
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>Quitting from the pause menu returns to the title once.</summary>
    [Test]
    public void QuittingLeavesTheGame()
    {
        Press("menu_close");
        Tick();

        screen.Menu.Press("Save and Quit");
        Tick();
        screen.Menu.Press("Main Menu");
        screen.Menu.Press("Main Menu");
        Tick();
        Press("inventory");

        left.ShouldBe([""]);
    }

    /// <summary>A failed session returns to the title with why.</summary>
    [Test]
    public void AFailureLeavesTheGame()
    {
        session.Failure = "The connection to the host was lost.";

        Tick();
        Tick();

        left.ShouldBe(["The connection to the host was lost."]);
    }

    /// <summary>The key that moves time on opens the choice first, and sends nothing until a part of the day is chosen.</summary>
    [Test]
    public void MovingTimeOnIsConfirmed()
    {
        session.Sent.Clear();
        Press("move_on");
        Tick();

        screen.Menu.IsOpen.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.MoveOn);
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.MoveOn);

        screen.Menu.Press("Afternoon");
        session.Sent.ShouldContain(command => command.Kind == CommandKind.MoveOn);
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>Walking, using, interacting and choosing slots are sent to the host.</summary>
    [Test]
    public void ControlsAreSent()
    {
        game.Hold(player, "hoe");
        player.Facing = Direction.Right;

        Input.ActionPress("move_right");
        Tick();
        Tick();
        session.Sent.Count(command => command is { Kind: CommandKind.Move, X: 1 }).ShouldBe(1);
        Input.ActionRelease("move_right");
        Tick();
        session.Sent.ShouldContain(command => command.Kind == CommandKind.Move && command.X == 0);

        Press("use_tool");
        session.Sent.Last().Kind.ShouldBe(CommandKind.Use);
        session.Sent.Last().X.ShouldBe((int)player.X + 1);

        session.Sent.Clear();
        Cell standing = game.Farm.Underfoot(player.X, player.Y);
        screen._Input(new InputEventMouseMotion { Position = (new Vector2(standing.X - 5.5f, standing.Y - 4.5f) * 16) - screen.All<WorldView>().Single().Corner });
        Press("use_tool");
        session.Sent.Last().Kind.ShouldBe(CommandKind.Use);
        (session.Sent.Last().X, session.Sent.Last().Y).ShouldBe((standing.X + 1, standing.Y), "a tool goes where faced, wherever the mouse is");

        screen._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        Press("use_tool");
        session.Sent.Last().X.ShouldBe((int)player.X + 1, "a gamepad goes back to the tile faced");

        session.Sent.Clear();
        Input.ActionPress("use_tool");

        for (int frame = 0; frame < 10; frame++)
        {
            screen._Process(0.1);
        }

        session.Sent.Count(command => command.Kind == CommandKind.Use).ShouldBeGreaterThan(1, "holding keeps swinging");
        Input.ActionRelease("use_tool");

        Press("interact");
        session.Sent.Last().Kind.ShouldBe(CommandKind.Interact);
        Press("next_item");
        session.Sent.Last().Number.ShouldBe(0);
        Press("previous_item");
        session.Sent.Last().Number.ShouldBe(10);

        foreach ((Key key, int slot) in (ReadOnlySpan<(Key, int)>)[(Key.Key1, 0), (Key.Key9, 8), (Key.Key0, 9), (Key.Minus, 10), (Key.Equal, 11)])
        {
            screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = key });
            session.Sent.Last().Kind.ShouldBe(CommandKind.Select);
            session.Sent.Last().Number.ShouldBe(slot);
        }

        // With a page that has tabs open the numbers choose a tab instead.
        screen.Menu.Open(MenuPage.Pack);
        screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key2 });
        screen.Menu.Page.ShouldBe(MenuPage.Self);
        session.Sent.Last().Kind.ShouldBe(CommandKind.Select, "no slot was chosen");
        session.Sent.Last().Number.ShouldBe(11);
        screen.Menu.Close();

        // A key held down would otherwise take the thing out and put it away over and over.
        int sent = session.Sent.Count;
        screen._UnhandledInput(new InputEventKey { Pressed = true, Echo = true, Keycode = Key.Key1 });
        session.Sent.Count.ShouldBe(sent);
    }

    /// <summary>The tile marker shows only for what is used on a tile, and neither it nor the slot's frame for what is put away.</summary>
    [Test]
    public void TheTileMarkerIsOnlyForWhatIsUsedOnATile()
    {
        screen.Marker = true;

        bool Marked()
            => screen.All<Sprite2D>().Any(sprite => sprite.Visible && sprite.ZIndex == 1 && sprite.Texture == screens.Art.Get("cursor"));

        foreach (string item in (string[])["hoe", "watering_can_1", "axe", "pickaxe_3", "net", "bow", "parsnip_seeds", "sprinkler", "apple_sapling", "fertilizer", "bomb", "gold_pan"])
        {
            game.Hold(player, item);
            Tick();
            Marked().ShouldBeTrue(item);
        }

        foreach (string item in (string[])["rod", "rod_2", "sword", "sword_1", "spear", "war_hammer", "khopesh", "gladius", "obsidian_blade", "diving_helmet", "wood", "bread"])
        {
            game.Hold(player, item);
            Tick();
            Marked().ShouldBeFalse(item);
        }

        StringName Frame()
            => screen.All<Hud>().Single().All<SlotButton>().ElementAt(11).ThemeTypeVariation;

        game.Hold(player, "hoe");
        Tick();
        Frame().ToString().ShouldBe("SlotSelected");

        game.Send(player, CommandKind.Select, number: 11);
        Tick();
        Marked().ShouldBeFalse("it has been put away");
        Frame().ToString().ShouldBe("Slot");

        game.Send(player, CommandKind.Select, number: 11);
        Tick();
        Marked().ShouldBeTrue("it is out again");
        Frame().ToString().ShouldBe("SlotSelected");
    }

    /// <summary>Once there has been a fight, an icon beside the hotbar shows the attire worn with the key that puts the combat attire on or off; before it neither is there.</summary>
    [Test]
    public void TheWornAttireIsShownBesideTheHotbar()
    {
        Hud hud = screen.All<Hud>().Single();
        TextureRect Icon()
            => hud.GetChildren().OfType<TextureRect>().Single(child => child.Name == "AttireIcon");

        Control key = hud.GetChildren().OfType<Control>().Single(child => child.Name == "AttireKey");

        Tick();
        Icon().Visible.ShouldBeFalse();
        key.Visible.ShouldBeFalse();

        player.CombatKnown = true;
        Tick();
        Icon().Visible.ShouldBeTrue();
        key.Visible.ShouldBeTrue();
        Icon().Texture.ShouldBe(screens.Art.Get("ui_attire_warm"));
        key.All<Label>().Single().Text.ShouldBe("R");

        player.Worn = AttireKind.Combat;
        Tick();
        Icon().Texture.ShouldBe(screens.Art.Get("ui_attire_combat"));

        player.Worn = AttireKind.Cold;
        Tick();
        Icon().Texture.ShouldBe(screens.Art.Get("ui_attire_cold"));
    }

    /// <summary>The tile marker is hidden until its key shows it and the key hides it again; the key's cap stands beside the hotbar while a tool that aims is out.</summary>
    [Test]
    public void TheTileMarkerIsShownAndHiddenByItsKey()
    {
        bool Marked()
            => screen.All<Sprite2D>().Any(sprite => sprite.Visible && sprite.ZIndex == 1 && sprite.Texture == screens.Art.Get("cursor"));

        Control key = screen.All<Hud>().Single().GetChildren().OfType<Control>().Single(child => child.Name == "MarkerKey");

        game.Hold(player, null);
        Tick();
        key.Visible.ShouldBeFalse("nothing aims");

        game.Hold(player, "hoe");
        Tick();
        Marked().ShouldBeFalse();
        key.Visible.ShouldBeTrue();
        key.All<Label>().Single().Text.ShouldBe("V");
        key.GetGlobalRect().Position.X.ShouldBeGreaterThan(screen.All<SlotButton>().Max(slot => slot.GetGlobalRect().End.X));

        Press("tile_marker");
        Tick();
        Marked().ShouldBeTrue();
        key.Visible.ShouldBeTrue();

        Press("tile_marker");
        Tick();
        Marked().ShouldBeFalse();

        game.Hold(player, "sword");
        Tick();
        key.Visible.ShouldBeFalse();
    }

    /// <summary>The sprint key hurries a walk, and says nothing while standing still.</summary>
    [Test]
    public void TheSprintKeyHurriesAWalk()
    {
        Input.ActionPress("sprint");
        Tick();
        session.Sent.ShouldBeEmpty();

        Input.ActionPress("move_right");
        Tick();
        session.Sent.Last().Kind.ShouldBe(CommandKind.Move);
        session.Sent.Last().Number.ShouldBe(1);

        Input.ActionRelease("sprint");
        Tick();
        session.Sent.Last().X.ShouldBe(1);
        session.Sent.Last().Number.ShouldBe(0);
        session.Sent.Count.ShouldBe(2);

        (player.Moving, player.Sprinting) = (true, true);
        Tick();
        screen.All<ActorSprite>().ShouldContain(actor => actor.Animation == "sprint");

        player.Sprinting = false;
        Tick();
        screen.All<ActorSprite>().ShouldContain(actor => actor.Animation == "run");
    }

    /// <summary>An item in hand is carried over the farmer's head, and a tool is not.</summary>
    [Test]
    public void AnItemInHandIsCarriedOverhead()
    {
        Sprite2D[] Carried(string item)
        {
            game.Hold(player, item);
            Tick();
            Texture2D icon = screens.Art.Get("item_" + item);
            return [.. screen.All<ActorSprite>().SelectMany(actor => actor.GetChildren().OfType<Sprite2D>()).Where(sprite => sprite.Visible && sprite.Texture == icon && sprite.Scale == Vector2.One)];
        }

        Carried("salad").ShouldHaveSingleItem();
        Carried("hoe").ShouldBeEmpty();
    }

    /// <summary>A drink is tipped back and food is eaten.</summary>
    [Test]
    public void ADrinkIsDrunkAndFoodEaten()
    {
        foreach ((string item, string animation) in ((string, string)[])[("coffee_cup", "drink"), ("bread", "eat"), ("wine_apple", "drink")])
        {
            player.Do(PlayerAct.Eating, 2.05f, item);
            Tick();
            screen.All<ActorSprite>().ShouldContain(actor => actor.Animation == animation, item);
        }
    }

    /// <summary>Shift and the left trigger of a gamepad are bound to sprinting, and the right trigger to the dodge roll.</summary>
    [Test]
    public void SprintIsBoundToShiftAndTheLeftTrigger()
    {
        InputMap.EventIsAction(new InputEventKey { PhysicalKeycode = Key.Shift, Pressed = true }, "sprint").ShouldBeTrue();
        InputMap.EventIsAction(new InputEventKey { PhysicalKeycode = Key.W, ShiftPressed = true, Pressed = true }, "move_up").ShouldBeTrue("walking keys still count with Shift held");
        InputMap.EventIsAction(new InputEventJoypadMotion { Axis = JoyAxis.TriggerLeft, AxisValue = 1 }, "sprint").ShouldBeTrue();
        InputMap.EventIsAction(new InputEventJoypadMotion { Axis = JoyAxis.TriggerRight, AxisValue = 1 }, "sprint").ShouldBeFalse();
        InputMap.EventIsAction(new InputEventJoypadMotion { Axis = JoyAxis.TriggerRight, AxisValue = 1 }, "dodge").ShouldBeTrue();
    }

    /// <summary>The host forgets headings overnight, so a walk key still held is sent again after a new day.</summary>
    [Test]
    public void AHeldHeadingIsSentAgainAfterANewDay()
    {
        Input.ActionPress("move_right");
        Tick();
        session.Pending.Add(new SimEvent { Kind = SimEventKind.DayStarted, Text = "Day 2" });
        Tick();
        Tick();
        Tick();

        session.Sent.Count(command => command is { Kind: CommandKind.Move, X: 1 }).ShouldBe(2);
    }

    /// <summary>Chat is typed, sent and closed, and typing does not walk.</summary>
    [Test]
    public void ChatIsTypedAndSent()
    {
        Press("chat");
        LineEdit chat = screen.All<LineEdit>().Single(line => line.PlaceholderText.StartsWith("Say something", StringComparison.Ordinal));
        chat.Visible.ShouldBeTrue();
        Input.ActionPress("move_right");
        Tick();
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Move);
        Input.ActionRelease("move_right");

        chat.EmitSignal(LineEdit.SignalName.TextSubmitted, "hello");

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Chat && command.Text == "hello");
        chat.Visible.ShouldBeFalse();
        Press("chat");
        Press("menu_close");
        chat.Visible.ShouldBeFalse();
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A sleeper's head lies on the pillow of a bed that is drawn on the floor, a tile below the one it is kept at.</summary>
    [Test]
    public void ASleeperLiesInTheBed()
    {
        game.Stand(player, new Cell(2, 4), "home");
        player.Activity = PlayerActivity.Sleeping;
        Tick();

        screen.All<ActorSprite>().ShouldContain(actor => actor.Position == new Vector2(40, 62));
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.Texture == screens.Art.Get("sleeping_bag") && sprite.Position == new Vector2(40, 61));
    }

    /// <summary>The prompt names what is in front of the player.</summary>
    [Test]
    public void PromptsSayWhatCanBeDone()
    {
        game.Hold(player, null);
        Prompt(new Cell(2, 4), "E: Sleep", new Cell(2, 3), "home");
        Prompt(TestAt.Of("settlement", 35, 22), "E: Read the board", TestAt.Of("settlement", 35, 21));

        Cell door = game.Farm.Buildings.Single(building => building.Id == "home").Door;
        Prompt(new Cell(door.X, door.Y + 1), "E: Enter", door);

        Cell villager = game.Meet(player, "rowan");
        Tick();
        screen.Offered.ShouldContain("E: Talk to Rowan");
        game.Hold(player, "wood");
        Tick();
        screen.Offered.ShouldContain("E: Give to Rowan");
        Press("interact");
        session.Sent.Last().Cell.ShouldBe(villager);

        game.State.Villagers["rowan"].Arrived = false;
        game.Simulation.Join("Bo");
        PlayerState friend = game.State.Players["bo"];
        game.Stand(friend, TestAt.Of("settlement", 30, 26));
        friend.Activity = PlayerActivity.Downed;
        game.Stand(player, TestAt.Of("settlement", 29, 26));
        Tick();
        screen.Offered.ShouldContain("E: Help Bo up");
    }

    /// <summary>It rains on the desert as anywhere, but no snow falls there.</summary>
    [Test]
    public void NoSnowFallsOnTheDunes()
    {
        WeatherOverlay overlay = screen.All<WeatherOverlay>().Single();
        game.World.Weather = Weather.Snow;
        Tick();
        overlay.Falling.ShouldBe(Weather.Snow);

        game.Stand(player, TestAt.Of("dunes", 21, 3), "dunes");
        Tick();
        overlay.Falling.ShouldBe(Weather.Sunny);

        game.World.Weather = Weather.Rain;
        Tick();
        overlay.Falling.ShouldBe(Weather.Rain);
    }

    /// <summary>The weather stays where it is on the map: as the view moves on, what was falling is drawn that much the other way on the screen.</summary>
    [Test]
    public void TheWeatherStaysPutAsTheViewMoves()
    {
        WeatherOverlay overlay = screen.All<WeatherOverlay>().Single();
        game.World.Weather = Weather.Rain;
        game.Stand(player, TestAt.Of("settlement", 24, 24));
        Tick();
        Vector2 before = overlay.Corner;
        Vector2 drop = before + new Vector2(100, 80);
        overlay.Anchored(drop, Vector2.Zero).DistanceTo(new Vector2(100, 80)).ShouldBeLessThan(0.01f);

        game.Stand(player, TestAt.Of("settlement", 27, 26));
        Tick();
        Vector2 moved = overlay.Corner - before;
        moved.ShouldBe(new Vector2(48, 32));
        overlay.Anchored(drop, Vector2.Zero).DistanceTo(new Vector2(100, 80) - moved).ShouldBeLessThan(0.01f);
    }

    /// <summary>A sky event that has faded right out is not brought back by the next day's rain.</summary>
    [Test]
    public void RainDoesNotBringBackAFadedSky()
    {
        WeatherOverlay overlay = screen.All<WeatherOverlay>().Single();
        overlay.Overhead = SkyEvent.Rainbow;
        overlay._Process(2);
        overlay.Showing.ShouldBe(SkyEvent.Rainbow);

        overlay.Overhead = SkyEvent.None;
        overlay.Falling = Weather.Rain;
        overlay._Process(2);

        overlay.Showing.ShouldBe(SkyEvent.None);
    }

    /// <summary>A roof puts the sky out of sight at once, without a fade.</summary>
    [Test]
    public void ARoofHidesTheSkyAtOnce()
    {
        WeatherOverlay overlay = screen.All<WeatherOverlay>().Single();
        overlay.Overhead = SkyEvent.Rainbow;
        overlay._Process(2);

        overlay.Dismiss();

        overlay.Showing.ShouldBe(SkyEvent.None);
    }

    /// <summary>What happens while the map of the player has not arrived yet is shown once it has, not lost.</summary>
    [Test]
    public void HappeningsWaitForTheMap()
    {
        string home = player.Map;
        MapState map = game.State.Maps[home];
        game.State.Maps.Remove(home);
        Happen(new SimEvent { Kind = SimEventKind.Chat, Text = "Bo: Early news." });
        screen.Words().ShouldNotContain("Early news.");

        game.State.Maps[home] = map;
        Tick();

        screen.Words().ShouldContain("Bo: Early news.");
    }

    /// <summary>Every kind of happening is shown without error.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task HappeningsAreShown()
    {
        string map = player.Map;
        Happen(new SimEvent { Kind = SimEventKind.Sound, Text = "chop" });
        Happen(new SimEvent { Kind = SimEventKind.Toast, Text = "A toast." });
        Happen(new SimEvent { Kind = SimEventKind.Chat, Text = "Bo: hi" });
        Happen(new SimEvent { Kind = SimEventKind.Announce, Text = "Big news!" });
        Happen(new SimEvent { Kind = SimEventKind.Trouble, Text = "The game could not be saved." });

        foreach (string effect in (string[])["slash", "hit", "leaf", "chip", "heart", "splash"])
        {
            Happen(new SimEvent { Kind = SimEventKind.Effect, Text = effect, Map = map, X = player.X, Y = player.Y });
        }

        screen.Words().ShouldNotContain("A toast.");
        screen.Words().ShouldContain("Bo: hi");
        screen.Words().ShouldNotContain("Big news!");
        screen.Words().ShouldContain("The game could not be saved.");

        game.Arrive("marigold");
        Happen(new SimEvent { Kind = SimEventKind.OpenShop, Text = "marigold" });
        screen.Menu.Page.ShouldBe(MenuPage.Shop);
        screen.Words().ShouldContain("Seeds");
        Happen(new SimEvent { Kind = SimEventKind.OpenBoard });
        screen.Menu.Page.ShouldBe(MenuPage.Board);
        MapState home = game.Cottage();
        (int index, _) = home.Objects.First(pair => pair.Value.Contents is not null);
        game.Stand(player, new Cell(3, 4), "home");
        Happen(new SimEvent { Kind = SimEventKind.OpenChest, X = home.CellAt(index).X, Y = home.CellAt(index).Y });
        screen.Menu.Page.ShouldBe(MenuPage.Chest);
        screen.Menu.IsOpen.ShouldBeTrue();
        Happen(new SimEvent { Kind = SimEventKind.OpenCrafting });
        screen.Menu.Page.ShouldBe(MenuPage.Craft);
        Happen(new SimEvent { Kind = SimEventKind.DayStarted, Text = "Day 2" });
        screen.Menu.IsOpen.ShouldBeFalse();
        await TestScene.Frames(3);
    }

    /// <summary>Why what was just tried was refused is shown, once however often it is refused and for as long as it is, while what is gained shows nothing.</summary>
    [Test]
    public void ARefusalIsShownOnce()
    {
        Hud hud = screen.All<Hud>().Single();
        string words = "Your pack is full.";
        int Shown(string line)
            => screen.All<Label>().Count(label => label.Text == line);

        Happen(new SimEvent { Kind = SimEventKind.Toast, Player = player.Id, Text = "A basket of eggs." });
        Happen(new SimEvent { Kind = SimEventKind.Refused, Player = player.Id, Text = words });
        Shown("A basket of eggs.").ShouldBe(0);
        Shown(words).ShouldBe(1);

        hud._Process(4);
        Happen(new SimEvent { Kind = SimEventKind.Refused, Player = player.Id, Text = words });
        Happen(new SimEvent { Kind = SimEventKind.Refused, Player = player.Id, Text = "It is not empty." });
        Shown(words).ShouldBe(1, "a second refusal for the same reason is the same line");
        Shown("It is not empty.").ShouldBe(1);

        hud._Process(4);
        Shown(words).ShouldBe(1, "and is kept up from when it was last refused");

        hud._Process(3);
        Shown(words).ShouldBe(0);
        Shown("It is not empty.").ShouldBe(0);
    }

    /// <summary>A bite opens the reeling contest, whose outcome is sent, and which is dropped when the line is.</summary>
    /// <returns>A task for the contest.</returns>
    [Test]
    public async Task ABiteStartsTheContest()
    {
        FishingPanel fishing = screen.All<FishingPanel>().Single();
        player.Activity = PlayerActivity.Reeling;
        Happen(new SimEvent { Kind = SimEventKind.FishBite, Text = "carp", Value = 95 });
        fishing.IsPlaying.ShouldBeTrue();
        Press("inventory");
        screen.Menu.IsOpen.ShouldBeFalse();
        await TestScene.Frames(3);

        for (int frame = 0; frame < 2000 && fishing.IsPlaying; frame++)
        {
            fishing._Process(0.05);
        }

        fishing.IsPlaying.ShouldBeFalse();
        session.Sent.Count(command => command.Kind == CommandKind.FishDone).ShouldBe(1, "the outcome is told once; chance decides which");

        Happen(new SimEvent { Kind = SimEventKind.FishBite, Text = "carp", Value = 20 });
        fishing.IsPlaying.ShouldBeTrue();
        player.Activity = PlayerActivity.Idle;
        Tick();
        fishing.IsPlaying.ShouldBeFalse();
        fishing.Game.ShouldBeNull();
    }

    /// <summary>A talk shows the villager's words in a balloon over their head and only the answers in the panel, which can be picked by number.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ATalkIsShownAndAnswered()
    {
        game.Arrive("marigold");
        player.Relationship("marigold").Status = RelationshipStatus.Dating;
        player.Conversation = new Conversation { Villager = "marigold", Thinking = true, Ticket = 1 };
        Tick();
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        panel.Visible.ShouldBeFalse();
        screen.All<SpeechBalloon>().Single().Words.ShouldBe("...");

        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        Tick();
        await TestScene.Frames();

        panel.Visible.ShouldBeTrue();
        SpeechBalloon balloon = screen.All<SpeechBalloon>().Single(known => known.Words == "Seeds today?");
        balloon.Speaker.ShouldBe("Marigold");
        panel.Words().ShouldNotContain("Seeds today?");
        panel.Words().ShouldNotContain("Marigold");
        panel.Words().ShouldNotContain("courting");
        panel.All<LineEdit>().ShouldBeEmpty();
        screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key2 });
        screen._UnhandledInput(new InputEventKey { Pressed = true, Keycode = Key.Key3 });
        panel.Press("1. Yes");
        session.Sent.Where(command => command.Kind == CommandKind.Reply).Select(command => command.Text).ShouldBe(["No", "Yes"]);

        Press("menu_close");
        panel.All<Button>().Single(button => button.ThemeTypeVariation == "Close").EmitSignal(BaseButton.SignalName.Pressed);
        session.Sent.Count(command => command.Kind == CommandKind.EndTalk).ShouldBe(2);

        panel.Press("Browse wares");
        screen.Menu.Page.ShouldBe(MenuPage.Shop);

        player.Conversation = null;
        Tick();
        panel.Visible.ShouldBeFalse();
    }

    /// <summary>The view follows the player through every area, season, weather and hour.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EveryPlaceAndSeasonCanBeDrawn()
    {
        game.Arrive([.. game.Services.Catalog.Villagers.Select(villager => villager.Id)]);
        game.Simulation.Join("Bo");
        player.Inventory[0] = new ItemStack { Item = "axe", Count = 1 };
        player.Selected = 0;
        MapState farm = game.Farm;
        farm.Soil[farm.Index(TestAt.Of("settlement", 14, 34))] = new SoilState { Crop = "parsnip", Days = 9, Watered = true };
        farm.Objects[farm.Index(TestAt.Of("settlement", 15, 34))] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        game.Context.Drop("wood", 1, "settlement", player.X + 1, player.Y);
        game.State.Enemies.Add(new EnemyState { Id = 900, Kind = "slime", Map = "overworld", X = TestAt.Of("settlement", 5, 5).X, Y = TestAt.Of("settlement", 5, 5).Y, Health = 3, Hurt = 1 });
        game.State.World.Festival = "Fair";
        int number = 0;

        foreach (string place in (string[])["settlement", "forest", "river", "ruins", "volcano", "arena", "mine1", "mine7", "mine12", "home", "house_rowan", "hollow"])
        {
            if (game.State.MapOf(place) is null)
            {
                game.Services.Actions.Map(game.Context, place);
            }

            string map = game.State.MapOf(place)!.Id;

            foreach (PlayerState someone in game.State.Players.Values)
            {
                game.Stand(someone, game.At(place, 5, 6), map);
            }

            game.World.Day = 1 + (number % 4 * 28);
            game.World.Weather = (Weather)(number % Enum.GetValues<Weather>().Length);
            game.State.Phase = (DayPhase)(number % 3);
            player.Activity = (PlayerActivity)(number % 6);
            player.Facing = (Direction)(number % 4);
            player.Invulnerable = 1;
            session.MapRevision++;

            for (int frame = 0; frame < 3; frame++)
            {
                Should.NotThrow(() => screen._Process(0.1), map);
            }

            screen.All<WorldView>().Single().Map.ShouldBe(map);
            await TestScene.Frames(1);
            number++;
        }
    }

    /// <summary>A building turns partly transparent only while this player stands behind its roof, and is solid again once they are in front, whoever else is behind it.</summary>
    [Test]
    public void ABuildingFadesOnlyWhileThePlayerIsBehindIt()
    {
        BuildingState home = game.Services.Generator.House("home", "house_player", 3, game.Services.Generator.DoorOf("player"));
        game.Farm.Buildings.RemoveAll(building => building.Id == "home");
        game.Farm.Buildings.Add(home);
        session.MapRevision++;
        Cell behind = new(home.Door.X, home.Y - 2);
        Cell front = new(home.Door.X, home.Door.Y + 1);

        float Settle(Cell stand)
        {
            game.Stand(player, stand);

            for (int frame = 0; frame < 6; frame++)
            {
                Tick();
            }

            return screen.All<Sprite2D>().Single(sprite => sprite.Texture == screens.Art.Get(home.Sprite)).Modulate.A;
        }

        Settle(front).ShouldBe(1f);
        Settle(behind).ShouldBe(0.65f, 0.001f);
        Settle(front).ShouldBe(1f);

        VillagerState villager = game.State.Villagers["rowan"];
        villager.Arrived = true;
        villager.Map = "overworld";
        villager.X = behind.X + 0.5f;
        villager.Y = behind.Y + 0.6f;
        villager.Moving = true;
        Settle(front).ShouldBe(1f);

        Settle(new Cell(behind.X + 4, behind.Y)).ShouldBe(1f);
    }

    /// <summary>A tree over a house or its door stays solid until this player steps behind it, others behind it change nothing, and it is never so faint as to be lost.</summary>
    [Test]
    public void ATreeFadesOnlyWhileThePlayerIsBehindIt()
    {
        BuildingState home = game.Services.Generator.House("home", "house_player", 3, game.Services.Generator.DoorOf("player"));
        game.Farm.Buildings.RemoveAll(building => building.Id == "home");
        game.Farm.Buildings.Add(home);
        game.Farm.Objects.Clear();
        Cell door = new(home.Door.X, home.Door.Y + 2);
        Cell away = new(home.Door.X + 8, home.Door.Y + 4);
        game.Farm.Objects[game.Farm.Index(door)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        session.MapRevision++;

        float[] Settle(Cell stand)
        {
            game.Stand(player, stand);

            for (int frame = 0; frame < 6; frame++)
            {
                Tick();
            }

            return [.. screen.All<Sprite2D>().Where(sprite => screens.Art.IsLookOf(sprite.Texture, "tree_oak")).Select(tree => tree.Modulate.A)];
        }

        Settle(away).ShouldBe([1f]);
        Settle(new Cell(door.X, door.Y - 1))[0].ShouldBe(0.65f, 0.001f);
        Settle(new Cell(door.X + 2, door.Y - 1)).ShouldBe([1f]);

        VillagerState villager = game.State.Villagers["rowan"];
        villager.Arrived = true;
        villager.Map = "overworld";
        (villager.X, villager.Y, villager.Moving) = (door.X + 0.5f, door.Y - 0.4f, true);
        Settle(away).ShouldBe([1f]);

        game.Farm.Objects[game.Farm.Index(new Cell(door.X + 1, door.Y))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        session.MapRevision++;
        float[] stacked = Settle(new Cell(door.X, door.Y - 1));
        stacked.Length.ShouldBe(2);
        stacked.ShouldAllBe(alpha => MathF.Abs(alpha - 0.45f) < 0.001f);
    }

    /// <summary>A position on a map that has not arrived yet is waited out.</summary>
    [Test]
    public void AMapNotYetReceivedIsWaitedFor()
    {
        player.Map = "mine3";

        Should.NotThrow(Tick);

        game.Services.Actions.Map(game.Context, "mine3");
        session.MapRevision++;
        Tick();
        screen.All<WorldView>().Single().Map.ShouldBe("mine3");
    }

    /// <summary>Once a neighbor has had the day's or the week's presents, the prompt offers the talk that interacting would bring.</summary>
    [Test]
    public void NoGiftIsOfferedToOneWhoHasHadEnough()
    {
        Cell cell = game.Meet(player, "rowan");
        game.Hold(player, "daffodil", 3);
        player.Facing = Direction.Right;
        Relationship bond = player.Relationship("rowan");

        bond.GiftedToday = true;
        Tick();
        screen.Offered.ShouldContain("E: Talk to Rowan");

        (bond.GiftedToday, bond.GiftsThisWeek) = (false, 2);
        game.World.Day = Enumerable.Range(1, 112).First(day => !game.Services.Catalog.Villager("rowan")!.BornOn(new WorldFacts { Day = day }));
        Tick();
        screen.Offered.ShouldContain("E: Talk to Rowan");

        // A birthday present is taken whatever the week has already brought.
        game.World.Day = Enumerable.Range(1, 112).First(day => game.Services.Catalog.Villager("rowan")!.BornOn(new WorldFacts { Day = day }));
        Tick();
        screen.Offered.ShouldContain("E: Give to Rowan");
        game.Send(player, CommandKind.Interact, cell);
        player.Inventory.CountOf("daffodil").ShouldBe(2);
    }

    /// <summary>A real hosted game with the AI off runs on screen and closes cleanly.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AHostedGameRunsOnScreen()
    {
        using TempFolder folder = new();
        TestGame world = new();
        world.Simulation.Leave("ada");
        SaveStore saves = new(world.Services.Json, folder.Data);
        IStoryDirector director = new IStoryDirector.Factory(world.Services.Scripted, world.Services.Social, new IAiStoryteller.Factory(new FakePrompter(), world.Services.Director, world.Services.Digest)).Create(new AiSettings { Provider = AiProvider.Off }, folder.Root);
        HostSession host = new(world.Simulation, director, null, world.Services.Wire, world.Services.Json, saves, "screen", "Ada", "ada-key");
        GameScreen hosted = new(screens, host, true);
        TestScene.AddChild(hosted);
        await TestScene.Frames(10);

        hosted.All<TextureRect>().ShouldContain(picture => picture.Texture == screens.Art.Get("ui_morning"));
        Input.ActionPress("move_right");
        float start = host.State.Players["ada"].X;
        await TestScene.Frames(20);
        Input.ActionRelease("move_right");
        host.State.Players["ada"].X.ShouldBeGreaterThan(start);

        hosted.QueueFree();
        await TestScene.Frames();
        await host.DisposeAsync();
        saves.List().ShouldBe(["screen"]);
    }

    /// <summary>Esc gives up on a game that never arrives.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task EscCancelsConnecting()
    {
        List<string> back = [];
        GameScreen waiting = new(screens, new FakeSession(), false) { Left = back.Add };
        TestScene.AddChild(waiting);
        await TestScene.Frames();

        waiting._UnhandledInput(new InputEventAction { Action = "inventory", Pressed = true });
        back.ShouldBeEmpty();
        waiting._UnhandledInput(new InputEventAction { Action = "menu_close", Pressed = true });
        waiting._UnhandledInput(new InputEventAction { Action = "menu_close", Pressed = true });

        back.ShouldBe([""]);
        waiting.QueueFree();
    }

    /// <summary>A gamepad walks the menu's buttons, presses them with A and turns tabs with the shoulders.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGamepadWorksTheMenu()
    {
        Press("inventory");
        Pad(JoyButton.RightShoulder);
        Tick();
        screen.Menu.Page.ShouldBe(MenuPage.Self);
        Pad(JoyButton.LeftShoulder);
        Pad(JoyButton.LeftShoulder);
        Tick();
        await TestScene.Frames();
        screen.Menu.Pad.ShouldBeTrue();
        screen.Menu.Page.ShouldBe(MenuPage.Map);

        BaseButton close = screen.Menu.Buttons("Close")[0];
        close.GrabFocus();
        Pad(JoyButton.A);
        screen.Menu.IsOpen.ShouldBeFalse();

        screen._Input(new InputEventJoypadMotion { AxisValue = 0.9f });
        screen.Menu.Pad.ShouldBeTrue();
        screen._Input(new InputEventKey { Keycode = Key.A });
        screen.Menu.Pad.ShouldBeFalse();
        screen._Input(new InputEventJoypadMotion { AxisValue = 0.1f });
        screen.Menu.Pad.ShouldBeFalse("a resting stick is not a gamepad in use");
    }

    /// <summary>A gamepad picks answers in a talk with A.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task AGamepadAnswersATalk()
    {
        game.Arrive("marigold");
        screen._Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
        player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 2 };
        Tick();
        await TestScene.Frames();
        DialoguePanel panel = screen.All<DialoguePanel>().Single();
        BaseButton focused = screen.GetViewport().GuiGetFocusOwner().ShouldBeAssignableTo<BaseButton>().ShouldNotBeNull();
        panel.IsAncestorOf(focused).ShouldBeTrue();
        panel.Buttons("2. No")[0].GrabFocus();

        Pad(JoyButton.A);
        Pad(JoyButton.RightShoulder);

        session.Sent.ShouldContain(command => command.Kind == CommandKind.Reply && command.Text == "No");
        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Interact || command.Kind == CommandKind.Select);
    }

    /// <summary>The prompt names animals and what can be done with them.</summary>
    [Test]
    public void PromptsNameAnimals()
    {
        AnimalState hen = new() { Id = 700, Kind = "chicken", Name = "Clover", X = TestAt.Of("settlement", 55, 43).X + 0.5f, Y = TestAt.Of("settlement", 55, 43).Y + 0.6f, Ready = true };
        game.State.Animals.Add(hen);
        game.Hold(player, null);
        game.Stand(player, TestAt.Of("settlement", 54, 43));
        Tick();
        screen.Offered.ShouldContain("E: Collect from Clover");
        Press("interact");
        session.Sent.Last().Cell.ShouldBe(TestAt.Of("settlement", 55, 43));

        hen.Ready = false;
        Tick();
        screen.Offered.ShouldContain("E: Pet Clover");
        hen.Petted = true;
        Tick();
        screen.Offered.ShouldContain("E: Check on Clover");
        screen.Offered.ShouldNotContain("E: Pet Clover");
    }

    /// <summary>Facing the hutch door offers the door past any slime, and a held jar shows the tile it would be used on.</summary>
    [Test]
    public void SlimesDoNotHideTheHutchDoor()
    {
        game.World.Projects.Add("hutch");
        game.Farm.Buildings.Add(new BuildingState { Id = "hutch", Sprite = "hutch", X = TestAt.Of("settlement", 34, 31).X, Y = TestAt.Of("settlement", 34, 31).Y, Width = 5, Height = 3 });
        game.State.Slimes.Add(new SlimeState { Id = 900, Colour = "green", X = TestAt.Of("settlement", 37, 34).X + 0.4f, Y = TestAt.Of("settlement", 37, 34).Y + 0.6f });
        game.Hold(player, "fiber", 3);
        game.Stand(player, TestAt.Of("settlement", 36, 34));
        player.Facing = Direction.Up;
        Tick();

        screen.Offered.ShouldContain("E: Fill the trough");
        Press("interact");
        session.Sent.Last().Cell.ShouldBe(TestAt.Of("settlement", 36, 33));

        player.Facing = Direction.Right;
        Tick();

        screen.Offered.ShouldContain("E: Greet the meadow slime");

        screen.Marker = true;

        foreach (string jar in (string[])["slime_jar", "jar_green"])
        {
            game.Hold(player, jar);
            Tick();

            screen.All<Sprite2D>().ShouldContain(sprite => sprite.Visible && sprite.ZIndex == 1 && sprite.Texture == screens.Art.Get("cursor"), jar);
        }
    }

    /// <summary>The prompt names machines, fruit trees and the hay store.</summary>
    [Test]
    public void PromptsNameMachinesTreesAndTheHayStore()
    {
        game.Hold(player, null);
        Cell target = TestAt.Of("settlement", 14, 33);
        game.Clear(game.Farm, TestAt.Of("settlement", 14, 34));
        MapObject keg = new() { Kind = ObjectKind.Placed, Item = "keg" };
        game.Farm.Objects[game.Farm.Index(target)] = keg;
        Prompt(TestAt.Of("settlement", 14, 34), "E: Load the keg", target);
        keg.Making = "ale";
        keg.Age = 2;
        Prompt(TestAt.Of("settlement", 14, 34), "E: Check the keg", target);
        keg.Age = 0;
        Prompt(TestAt.Of("settlement", 14, 34), "E: Collect from the keg", target);

        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "apple" };
        game.Farm.Objects[game.Farm.Index(target)] = tree;
        Prompt(TestAt.Of("settlement", 14, 34), "E: Check the tree", target);
        tree.Fruit = 1;
        Prompt(TestAt.Of("settlement", 14, 34), "E: Pick fruit", target);

        game.Farm.Buildings.Add(new BuildingState { Id = "coop", Sprite = "coop", X = TestAt.Of("settlement", 51, 39).X, Y = TestAt.Of("settlement", 51, 39).Y, Width = 4, Height = 3 });
        Prompt(TestAt.Of("settlement", 53, 42), "E: Enter", TestAt.Of("settlement", 53, 41));
    }

    /// <summary>On a festival evening the prompt offers a dance or a showing.</summary>
    [Test]
    public void PromptsOfferTheFestival()
    {
        game.Meet(player, "rowan");
        game.World.Day = 14;
        game.World.Festival = "Blossom Dance";
        game.State.Phase = DayPhase.Evening;
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        game.Hold(player, null);
        Tick();
        screen.Offered.ShouldContain("E: Dance with Rowan");

        game.World.Day = 70;
        game.World.Festival = "Harvest Fair";
        game.Hold(player, "pumpkin");
        Tick();
        screen.Offered.ShouldContain("E: Show it to Rowan");

        game.World.Attended.Add(player.Id);
        Tick();
        screen.Offered.ShouldContain("E: Give to Rowan");
    }

    /// <summary>Animals, fruit trees, what is ready and the festival decorations are drawn, and taken away again.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheFarmIsDrawn()
    {
        AnimalState hen = new() { Id = 700, Kind = "chicken", Name = "Clover", X = TestAt.Of("settlement", 55, 43).X + 0.5f, Y = TestAt.Of("settlement", 55, 43).Y + 0.6f, Ready = true, Moving = true, FacingLeft = true };
        game.State.Animals.Add(hen);
        game.Stand(player, TestAt.Of("settlement", 54, 43));
        MapState farm = game.Farm;
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = "cherry" };
        farm.Objects[farm.Index(TestAt.Of("settlement", 56, 44))] = tree;
        farm.Objects[farm.Index(TestAt.Of("settlement", 57, 44))] = new MapObject { Kind = ObjectKind.Placed, Item = "keg", Making = "ale" };
        farm.Soil[farm.Index(TestAt.Of("settlement", 58, 44))] = new SoilState { Crop = "corn", Days = 8 };
        farm.Soil[farm.Index(TestAt.Of("settlement", 59, 44))] = new SoilState { Crop = "parsnip", Days = 3 };
        game.World.Festival = "Blossom Dance";
        session.MapRevision++;
        Tick();
        await TestScene.Frames();

        Drawn("fruit_sapling").ShouldBe(1);
        Drawn("crop_corn_3").ShouldBe(1);
        Drawn("crop_parsnip_3").ShouldBe(0);
        Drawn("item_egg").ShouldBe(1);
        Drawn("item_ale").ShouldBe(1);
        (Drawn("bunting") + Drawn("bunting_1") + Drawn("bunting_2")).ShouldBe(3);
        Drawn("bunting_post").ShouldBe(4);
        (Drawn("lantern_post") + Drawn("lantern_post_1") + Drawn("lantern_post_2")).ShouldBe(2);
        Drawn("banquet_table").ShouldBe(1);
        screen.Words().ShouldContain("Clover");
        screen.All<Sprite2D>().ShouldContain(sprite => sprite.FlipH && sprite.RegionEnabled);

        tree.Age = 50;
        int day = game.World.Day;

        foreach ((int shown, string sprite) in (ReadOnlySpan<(int, string)>)[(1, "tree_fruit_spring"), (29, "tree_fruit"), (57, "tree_fruit"), (85, "tree_fruit_winter")])
        {
            game.World.Day = shown;
            session.MapRevision++;
            Tick();
            Drawn(sprite).ShouldBe(1);
        }

        game.World.Day = day;
        session.MapRevision++;
        Tick();
        tree.Fruit = 2;
        session.MapRevision++;
        hen.Ready = false;
        hen.X = 62.5f;
        game.World.Festival = "";
        Tick();
        await TestScene.Frames();
        Drawn("tree_cherry").ShouldBe(1);
        Drawn("item_egg").ShouldBe(0);
        (Drawn("bunting") + Drawn("bunting_1") + Drawn("bunting_2") + Drawn("bunting_post")).ShouldBe(0);
        screen.Words().ShouldNotContain("Clover");

        game.State.Animals.Clear();
        Tick();
        await TestScene.Frames();
        screen.Words().ShouldNotContain("Clover");

        game.Stand(player, TestAt.Of("coast", 5, 16), "coast");
        session.MapRevision++;
        Tick();
        await TestScene.Frames();
        screen.All<WorldView>().Single().Map.ShouldBe("overworld");
    }

    /// <summary>Animals and enemies stand on a soft shadow that leans with the sun, and a child near the player waves at once and cheers now and again, while one far off only looks about.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task CreaturesHaveShadowsAndChildrenPlay()
    {
        game.State.Animals.Add(new AnimalState { Id = 710, Kind = "cow", Name = "Bess", X = TestAt.Of("settlement", 55, 43).X + 0.5f, Y = TestAt.Of("settlement", 55, 43).Y + 0.6f });
        game.State.Enemies.Add(new EnemyState { Id = 910, Kind = "slime", Map = "overworld", X = TestAt.Of("settlement", 58, 42).X + 0.5f, Y = TestAt.Of("settlement", 58, 42).Y + 0.6f, Health = 3 });
        game.Stand(player, TestAt.Of("settlement", 55, 43));
        session.MapRevision++;
        Tick();
        await TestScene.Frames();

        List<Sprite2D> shadows = [.. screen.All<Sprite2D>().Where(sprite => sprite.Name == "Shadow" && sprite.Texture == screens.Art.Get("shadow") && sprite.ShowBehindParent)];
        shadows.Count.ShouldBeGreaterThanOrEqualTo(2);
        shadows.ShouldAllBe(shadow => shadow.Scale.X > 0.4f && shadow.GetParent<Sprite2D>().RegionEnabled);

        game.World.Day = 50;
        game.State.World.Children.Add(new ChildState { Id = 1, Name = "Pip", Born = 10, X = 4.5f, Y = 5.5f, Player = player.Id, Villager = "x" });
        game.State.World.Children.Add(new ChildState { Id = 2, Name = "Wren", Born = 5, X = 1.5f, Y = 6.5f, Player = player.Id, Villager = "x" });
        game.Stand(player, new Cell(5, 5), "home");
        session.MapRevision++;
        Tick();
        await TestScene.Frames();
        Tick();

        List<string> shown = [.. screen.All<ActorSprite>().Select(actor => actor.Animation)];
        shown.ShouldContain("wave");
        shown.Count(animation => animation == "wave").ShouldBe(1);
    }

    /// <summary>The daylight beam under a window is cut off at the edge of the room instead of falling into the void beside it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task WindowBeamsStayInsideTheRoom()
    {
        game.Stand(player, new Cell(9, 11), "tavern_room");
        session.MapRevision++;
        Tick();
        await TestScene.Frames();

        MapState room = game.State.Maps["tavern_room"];
        Rect2 beam = screens.Art.Region("decor_beam");
        List<Sprite2D> beams = [.. screen.All<Sprite2D>().Where(sprite => sprite.Texture is AtlasTexture { Region: var region } && region.Position == beam.Position)];

        beams.Count.ShouldBeGreaterThan(2);
        beams.ShouldAllBe(sprite => sprite.Position.X + sprite.Texture.GetWidth() <= (room.Width - 1) * 16);
        beams.ShouldContain(sprite => sprite.Texture.GetWidth() < beam.Size.X, "the window in the last column is clipped");
    }

    /// <summary>A joined player moved to a map not yet received is not asked to act on it.</summary>
    [Test]
    public void InteractingWaitsForTheMap()
    {
        player.Map = "nowhere yet";
        session.Sent.Clear();

        Press("interact");

        session.Sent.ShouldNotContain(command => command.Kind == CommandKind.Interact);
    }

    private int Drawn(string name)
        => screen.All<Sprite2D>().Count(sprite => screens.Art.IsLookOf(sprite.Texture, name));

    private void Pad(JoyButton button)
    {
        InputEventJoypadButton pressed = new() { ButtonIndex = button, Pressed = true };
        screen._Input(pressed);
        screen._UnhandledInput(pressed);
    }

    private void Tick()
        => screen._Process(0.05);

    private void Press(string action)
        => screen._UnhandledInput(new InputEventAction { Action = action, Pressed = true });

    private void Happen(SimEvent happened)
    {
        session.Pending.Add(happened);
        Tick();
    }

    private void Prompt(Cell stand, string expected, Cell target, string map = "settlement")
    {
        game.Stand(player, stand, map);
        player.Facing = Direction.Up;
        Tick();
        screen.Offered.ShouldBe(expected);
        Press("interact");
        session.Sent.Last().Cell.ShouldBe(target);
    }

    /// <summary>Escape closes the chat box at the first press, though the box takes the key for itself.</summary>
    [Test]
    public void EscapeClosesTheChatBoxAtOnce()
    {
        Press("chat");
        LineEdit chat = screen.All<LineEdit>().Single(line => line.PlaceholderText.StartsWith("Say something", StringComparison.Ordinal));
        chat.IsEditing().ShouldBeTrue();

        TestScene.GetViewport().PushInput(new InputEventKey { Keycode = Key.Escape, PhysicalKeycode = Key.Escape, Pressed = true });

        chat.Visible.ShouldBeFalse();
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>A farmer sitting down is only offered getting up, whoever stands close by.</summary>
    [Test]
    public void ASitterIsOnlyOfferedGettingUp()
    {
        game.Meet(player, "rowan");
        player.Activity = PlayerActivity.Sitting;
        Tick();

        screen.Offered.ShouldContain("E: Get up");
        screen.Offered.ShouldNotContain("E: Talk to Rowan");
        player.Activity = PlayerActivity.Idle;
    }

    /// <summary>A line in the water offers to be drawn in, and a wide building is offered anywhere along its front.</summary>
    [Test]
    public void PromptsFollowWhatCanActuallyBeDone()
    {
        game.Hold(player, "rod");
        player.Activity = PlayerActivity.Casting;
        Tick();
        screen.Offered.ShouldContain("Space: Reel in");
        player.Activity = PlayerActivity.Idle;

        game.Farm.Buildings.Add(new BuildingState { Id = "well", Sprite = "well", X = TestAt.Of("settlement", 27, 26).X, Y = TestAt.Of("settlement", 27, 26).Y, Width = 2, Height = 2 });

        foreach (int x in (int[])[27, 28])
        {
            Prompt(TestAt.Of("settlement", x, 28), "E: Make a wish (50g)", TestAt.Of("settlement", x, 27));
        }
    }
}
