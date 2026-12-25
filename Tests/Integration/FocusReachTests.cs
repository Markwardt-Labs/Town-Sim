namespace Markwardt.TownSim;

/// <summary>Every screen with buttons, filled as late in a game as can be, walked from button to button as a player would and then left.</summary>
internal sealed class FocusReachTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private TestGame game = null!;
    private FakeSession session = null!;
    private PlayerState player = null!;
    private Node? shown;
    private bool keys;
    private int idle;

    /// <summary>Loads the art, and stops the sleep after each frame: the walks wait for thousands of them and none waits for time to pass.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
    {
        screens = await TestScreens.Load();

        // Godot sleeps after every frame it cannot draw, which headless is all of them.
        idle = OS.LowProcessorUsageModeSleepUsec;
        OS.LowProcessorUsageModeSleepUsec = 100;
    }

    /// <summary>Gives the other suites their frames back as they were.</summary>
    [CleanupAll]
    public void Restore()
        => OS.LowProcessorUsageModeSleepUsec = idle;

    /// <summary>Removes what was shown.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        shown?.QueueFree();
        shown = null;
        await TestScene.Frames();
    }

    /// <summary>With a gamepad every enabled button of every menu page is reached, none is a dead end, and B shuts the page, or goes back to the one it was opened from.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(600000)]
    public async Task EveryMenuPageIsWalkedAndLeft()
    {
        keys = false;
        GameScreen screen = await Show();

        foreach ((MenuPage page, string subject, Cell cell) in Pages())
        {
            screen.Menu.Open(page, subject, cell);
            await TestScene.Frames(4);
            screen.Menu.IsOpen.ShouldBeTrue(page.ToString());

            await Walk(screen.Menu, $"{page} {subject} {cell.X}");
            // A page may send one on as it opens, so what is left is the page that shows.
            MenuPage left = screen.Menu.Page;
            await Leave();

            MenuPage? parent = left switch { MenuPage.Settings or MenuPage.Multiplayer or MenuPage.Leave => MenuPage.Pause, MenuPage.Task => MenuPage.Board, _ => null };

            if (parent is { } under)
            {
                screen.Menu.Page.ShouldBe(under, $"{page} {subject}");
                await Leave();
            }

            screen.Menu.IsOpen.ShouldBeFalse($"{page} {subject}");
        }
    }

    /// <summary>A talk offering all it can is walked and left, and a text box gives up the arrows, both in a talk and on a signpost.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(300000)]
    public async Task ATalkAndASignpostAreWalkedAndLeft()
    {
        foreach (bool arrows in (bool[])[false, true])
        {
            keys = arrows;

            // The caravan master has trade runs to offer besides, and the tailor the sewing circle.
            foreach (string villager in (string[])["rowan", "samira", "teasel"])
            {
                GameScreen screen = await Show();
                game.World.LostBy = villager;
                game.World.LostFound = true;
                game.World.Commission = new CommissionState { Dye = screens.Catalog.Dyes[0].Id, Count = 3 };
                player.Conversation = new Conversation { Villager = villager, Line = string.Join(' ', Enumerable.Repeat("A long thing to say about the harvest.", 4)), Choices = ["Yes, I should like that very much.", "No, thank you all the same.", "Tell me more."], Ticket = 2 };
                await TestScene.Frames(5);
                Press(JoyButton.DpadDown);
                await TestScene.Frames(3);

                await Walk(screen.All<DialoguePanel>().Single(), "talk with " + villager);
                await Leave();

                session.Sent.ShouldContain(command => command.Kind == CommandKind.EndTalk, villager);
                await Cleanup();
            }
        }

        GameScreen post = await Show();
        post.Menu.Open(MenuPage.Sign, "", TestAt.Of("settlement", 32, 24));
        await TestScene.Frames(4);
        Press(JoyButton.DpadDown);
        await TestScene.Frames(2);
        await Walk(post.Menu, "signpost by the arrow keys");
        await Leave();
        post.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>The board's crew tab, with a project under way and a role to hire for, is walked and left.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(300000)]
    public async Task TheCrewTabIsWalkedAndLeft()
    {
        keys = false;
        GameScreen screen = await Show();
        game.World.Cleared.Add("bridge");
        game.World.Crew["ferry_repair"] = new CrewState { Id = "ferry_repair", Credit = new Dictionary<string, int> { [player.Id] = 3 } };
        screen.Menu.Open(MenuPage.Board);
        await TestScene.Frames(4);
        screen.Menu.Go(2).ShouldBeTrue();
        await TestScene.Frames(4);

        await Walk(screen.Menu, "board crew tab");
        await Leave();
        screen.Menu.IsOpen.ShouldBeFalse();
    }

    /// <summary>Every tab of the character creator, at its fullest, is walked and left.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(300000)]
    public async Task TheCreatorIsWalkedAndLeft()
    {
        keys = false;
        Appearance full = Appearances.Pleasant(new Random(3), []);
        full = full with { Outfit = Enumerable.Range(0, Wardrobe.Outfits.Count).Where(outfit => Wardrobe.Outfits[outfit].Parts.Count == 3).MaxBy(outfit => Wardrobe.Outfits[outfit].Axes.Count), OutfitChoices = Choices.Usual };
        full = full with { Hair = Enumerable.Range(0, Wardrobe.Hairs.Count).First(hair => (full with { Hair = hair, HairChoices = Choices.Usual }).Hairdo.Accent is not null && (full with { Hair = hair }).Hairstyle.Axes.Count > 0) };
        int backs = 0;
        CharacterCreator creator = new(screens, "Ada", full) { Back = () => backs++ };
        shown = creator;
        TestScene.AddChild(creator);
        await TestScene.Frames(3);
        Press(JoyButton.DpadDown);
        await TestScene.Frames(2);

        for (int tab = 0; tab < 3; tab++)
        {
            await Walk(creator, "creator tab " + tab);
            creator.Editor.Turn(1);
            await TestScene.Frames(2);
        }

        await Leave();
        backs.ShouldBe(1);
    }

    /// <summary>A long list of campaigns and every other page of the title screen are walked and left.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    [Timeout(300000)]
    public async Task TheTitleScreenIsWalkedAndLeft()
    {
        keys = false;

        foreach (TitlePage page in Enum.GetValues<TitlePage>())
        {
            MainMenu title = new(screens, [.. Enumerable.Range(0, 20).Select(index => $"A rather long campaign name {index}")], new Settings { Ai = new AiSettings { Provider = AiProvider.Local } }, "Fernhollow", "", page);
            shown = title;
            TestScene.AddChild(title);
            await TestScene.Frames(3);
            Press(JoyButton.DpadDown);
            await TestScene.Frames(2);

            await Walk(title, page.ToString());
            await Leave();

            title.Page.ShouldBe(TitlePage.Home);
            await Cleanup();
        }
    }

    private IEnumerable<(MenuPage Page, string Subject, Cell Cell)> Pages()
    {
        foreach (MenuPage page in Enum.GetValues<MenuPage>())
        {
            (string Subject, Cell Cell)[] subjects = page switch
            {
                MenuPage.Shop => [("rowan", default), ("bram", default), ("juniper", default), ("hazel", default), ("wren", default), ("cassius", default), ("merchant", default), ("caravan", default)],
                MenuPage.Chest => [("", TestAt.Of("settlement", 30, 24)), ("", TestAt.Of("settlement", 31, 24))],
                MenuPage.Sign => [("", TestAt.Of("settlement", 32, 24))],
                MenuPage.Cauldron => [("", TestAt.Of("settlement", 33, 24))],
                MenuPage.Travel => [("", TestAt.Of("settlement", 34, 24))],
                MenuPage.Site => [("upgrade_rowan", default)],
                MenuPage.Needs => [("rockfall", default), ("camp:" + new Catalog().Islands[0].Id, default)],
                MenuPage.Errand => [("rowan", default)],
                MenuPage.Post => [("pell", default)],
                MenuPage.Task => [("rowan_bridge", default)],
                MenuPage.Reading => [("Weathervane\nRain tomorrow.", default)],
                MenuPage.Supplies => [("rowan", default)],
                MenuPage.Stop => [("river_dock", default), ("delta_landing", default), ("gate_wagon", default)],
                _ => [("", default)],
            };

            foreach ((string subject, Cell cell) in subjects)
            {
                yield return (page, subject, cell);
            }
        }
    }

    // Goes from each button in reach every way there is, which finds what cannot be got to and what cannot be got back from.
    private async Task Walk(Control root, string screen)
    {
        ScrollContainer? scroll = root.All<ScrollContainer>().FirstOrDefault();
        Control start = Focused().ShouldNotBeNull(screen);
        List<Control> reached = [start];
        Dictionary<Control, List<Control>> ways = [];

        for (int at = 0; at < reached.Count; at++)
        {
            Control from = reached[at];
            ways[from] = [];

            foreach (JoyButton way in (JoyButton[])[JoyButton.DpadUp, JoyButton.DpadDown, JoyButton.DpadLeft, JoyButton.DpadRight])
            {
                from.GrabFocus();
                await TestScene.Frames(1);

                // Where the next button is far off, a press reads further down the page instead of moving.
                for (int press = 0; press < 80; press++)
                {
                    int before = scroll?.ScrollVertical ?? 0;
                    Press(way);
                    await TestScene.Frames(1);

                    if (Focused() != from || (scroll?.ScrollVertical ?? 0) == before)
                    {
                        break;
                    }
                }

                Control next = Focused().ShouldNotBeNull($"{screen}: the focus was lost going {way}");
                (next == root || root.IsAncestorOf(next)).ShouldBeTrue($"{screen}: {way} leaves the screen for {next.GetPath()}");
                ways[from].Add(next);

                if (!reached.Contains(next))
                {
                    reached.Add(next);
                }
            }
        }

        root.All<BaseButton>().Where(button => button.IsVisibleInTree() && !button.Disabled && !reached.Contains(button))
            .Select(button => $"'{(button as Button)?.Text}' at {button.GlobalPosition}")
            .ShouldBeEmpty(screen + ": out of reach");

        HashSet<Control> back = [start];

        for (bool grew = true; grew;)
        {
            grew = false;

            foreach (Control from in reached.Where(from => !back.Contains(from) && ways[from].Any(back.Contains)))
            {
                grew = back.Add(from);
            }
        }

        reached.Where(control => !back.Contains(control))
            .Select(control => $"{control.GetType().Name} at {control.GlobalPosition}")
            .ShouldBeEmpty(screen + ": no way back from");
    }

    private async Task<GameScreen> Show()
    {
        game = new TestGame();
        player = game.Player;
        Fill();
        session = new FakeSession { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        shown = screen;
        TestScene.AddChild(screen);
        await TestScene.Frames();
        Press(JoyButton.DpadDown);
        await TestScene.Frames();
        return screen;
    }

    // A world late enough that every page has all its rows and buttons.
    private void Fill()
    {
        game.Arrive([.. screens.Catalog.Villagers.Select(info => info.Id)]);
        WorldFacts world = game.World;
        game.Fulfil("rowan");
        world.Sites["upgrade_rowan"] = new SiteState { Delivered = { ["wood"] = 5 } };
        world.Money = 999999;
        world.Tier = 3;
        world.HomeTier = 2;
        world.Day = 300;
        world.Projects.UnionWith(screens.Catalog.Projects.SkipLast(4).Select(project => project.Id));
        world.Cleared.Add("seastair");
        world.Collection.UnionWith(screens.Catalog.Collectibles.Skip(3));
        world.Brews.UnionWith(screens.Catalog.Brews.Select(brew => brew.Id));
        world.Dyes.UnionWith(screens.Catalog.Dyes.Select(dye => dye.Id));
        world.Bottles = screens.Catalog.Bottles.Count;
        world.Pages = screens.Catalog.Pages.Count;
        world.Wares.AddRange(screens.Catalog.Villager("marigold")!.Stock.Take(5));

        for (int index = 1; index <= 5; index++)
        {
            world.Letters.Add(new Letter { Id = index, From = "Rowan", Day = world.Day, Text = "A long letter about nothing in particular, which goes on for a while so that the mail scrolls well past the foot of the page.", Gift = "wood" });
        }

        string[] carried = ["hoe", "watering_can", "axe", "pickaxe", "rod", "sword", "bow", "net", "wood", "stone", "fiber", "copper_bar", "iron_bar", "gold_bar", "ruby", "topaz", "amethyst", "emerald", "bread", "bouquet", "slime_jar", "parsnip", "cauliflower", "egg", "milk", "coal", "clay", "quartz", "ruby_ring"];

        for (int index = 0; index < carried.Length; index++)
        {
            if (screens.Catalog.Items.TryGetValue(carried[index], out ItemInfo? item))
            {
                player.Inventory[index] = new ItemStack { Item = item.Id, Count = item.Stacks ? 50 : 1 };
            }
        }

        // Enough for one trade run, so that there is one to send.
        foreach ((string item, int count, int slot) in screens.Catalog.Routes[1].Needs.Select((need, index) => (need.Key, need.Value, 30 + index)))
        {
            player.Inventory[slot] = new ItemStack { Item = item, Count = count };
        }

        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            player.Practice[skill] = 1000000;
        }

        game.World.Songs.UnionWith(screens.Catalog.Songs.Select(song => song.Id));

        foreach (VillagerInfo info in screens.Catalog.Villagers)
        {
            player.Relationships[info.Id] = new Relationship { Points = 1500, Level = 3 };
        }

        (Cell Cell, string Item)[] placed = [(TestAt.Of("settlement", 30, 24), "chest"), (TestAt.Of("settlement", 31, 24), "harvest_golem"), (TestAt.Of("settlement", 32, 24), "signpost"), (TestAt.Of("settlement", 33, 24), "cauldron"), (TestAt.Of("settlement", 34, 24), "waystone"), (TestAt.Of("settlement", 35, 24), "waystone")];

        foreach ((Cell cell, string item) in placed)
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject
            {
                Kind = ObjectKind.Placed,
                Item = item,
                Contents = item is "chest" or "harvest_golem" ? [.. Enumerable.Range(0, 36).Select(slot => slot % 3 == 0 ? new ItemStack { Item = "wood", Count = 3 } : null)] : null,
            };
        }
    }

    private Control? Focused()
        => TestScene.GetViewport().GuiGetFocusOwner();

    // Sent through the engine and dealt with at once, as the arrow keys or a gamepad's D-pad would be.
    private void Press(JoyButton button)
    {
        foreach (bool pressed in (bool[])[true, false])
        {
            Key key = button switch { JoyButton.DpadUp => Key.Up, JoyButton.DpadDown => Key.Down, JoyButton.DpadLeft => Key.Left, JoyButton.DpadRight => Key.Right, _ => Key.Escape };
            Input.ParseInputEvent(keys ? new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = pressed } : new InputEventJoypadButton { ButtonIndex = button, Pressed = pressed });
            Input.FlushBufferedEvents();
        }
    }

    private async Task Leave()
    {
        Press(JoyButton.B);
        await TestScene.Frames();
    }
}
