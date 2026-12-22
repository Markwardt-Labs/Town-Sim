namespace Markwardt.TownSim;

/// <summary>Takes pictures of places in the game when asked to, so that what was drawn can be looked at: set SHOT_DIR to a folder and run under a virtual display, as `SHOT_DIR=/tmp/shots xvfb-run -a godot --path . --run-tests=ScreenshotTests --quit-on-finish`. Without it the test does nothing.</summary>
internal sealed class ScreenshotTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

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
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Photographs the open sea, each island's landing and boss lair, the outposts built up to their halls.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    public async Task TheFarPlacesAreShot()
    {
        if (System.Environment.GetEnvironmentVariable("SHOT_DIR") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        TestGame game = new();
        game.Arrive("bram", "halvard");
        game.State.Phase = DayPhase.Morning;
        game.World.Count("ship_level", 2);

        foreach (string work in (string[])["harbor", "lift"])
        {
            game.World.Underway = work;
            game.World.UnderwayDue = game.World.Day;
            game.Services.Inventions.NewDay(game.Context);
        }

        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            game.World.Cleared.Add(island.Hull);
        }

        List<(string Name, string Map, Cell Spot)> places = [("sea_port", "sea", game.Services.Actions.Map(game.Context, "sea").Places["spawn"]), ("sea_drift", "sea", game.Services.Actions.Map(game.Context, "sea").Places["drift"])];

        foreach (IslandInfo island in game.Services.Catalog.Islands)
        {
            MapState map = game.Services.Actions.Map(game.Context, island.Id);

            foreach (OutpostInfo level in island.Outpost)
            {
                foreach ((string item, int count) in level.Materials)
                {
                    game.Player.Inventory.Add(game.Services.Catalog.Items[item], count);
                }

                game.World.Money += level.Gold;
                game.Services.Islands.Raise(game.Context, game.Player, map, map.Places["camp"]);
            }

            places.Add(($"{island.Id}_landing", island.Id, island.Spawn));
            places.Add(($"{island.Id}_camp", island.Id, map.Places["camp"]));
            places.Add(($"{island.Id}_boss", island.Id, map.Places["boss"]));
        }

        MapState sea = game.State.Maps["sea"];
        Cell port = sea.Places["spawn"];
        game.State.Enemies.RemoveAll(enemy => enemy.Map == "sea");
        game.Services.Combat.Spawn(game.Context, "kraken", sea, new Cell(port.X + 6, port.Y - 8));
        game.Services.Combat.Spawn(game.Context, "ghost_ship", sea, new Cell(port.X - 7, port.Y - 8));
        game.Services.Combat.Spawn(game.Context, "sea_serpent", sea, new Cell(port.X + 1, port.Y - 11));
        sea.Objects[sea.Index(new Cell(port.X - 9, port.Y - 4))] = new MapObject { Kind = ObjectKind.Scenery, Item = "merchant_ship", Health = 1 };
        places.Add(("sea_fleet", "sea", new Cell(port.X, port.Y)));
        places.Add(("deep_lift", "mine25", new Cell(15, 7)));
        places.Add(("harbor_and_lift", "overworld", game.Farm.At("settlement", 42, 7)));

        foreach ((string name, string map, Cell spot) in places)
        {
            game.Services.Actions.Travel(game.Context, game.Player, map, spot);
            await TestScene.Frames();
            screen._Process(0.02);
            await TestScene.Frames();
            screen._Process(0.02);
            await TestScene.Frames();
            TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, name + ".png"));
        }

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Photographs a fight: the great beasts of the open country and the beasts built on another's body side by side, a marked patch of ground, statuses on the farmer and a held weapon of each class.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    public async Task TheFightsAreShot()
    {
        if (System.Environment.GetEnvironmentVariable("SHOT_DIR") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        TestGame game = new();
        game.Stand(game.Player, TestAt.Of("settlement", 30, 34));
        game.Clear(game.Farm, TestAt.Of("settlement", 30, 34), 12);
        game.State.Enemies.RemoveAll(enemy => enemy.Map == game.Player.Map);
        MapState map = game.Farm;
        string[] kinds = ["thorn_matron", "pale_chancellor", "bridge_troll", "crab_regent", "thunder_roc", "mire_mother", "scarab_queen", "drowned_admiral", "kettle_king", "gravelback", "lode_golem", "pit_foreman", "gilded_mummy", "tomb_warden", "hardened_sentry", "vault_warden"];

        for (int index = 0; index < kinds.Length; index++)
        {
            Cell spot = new((int)game.Player.X - 8 + ((index % 6) * 3), (int)game.Player.Y - 5 + ((index / 6) * 4));
            game.Services.Combat.Spawn(game.Context, kinds[index], map, spot);
        }

        game.State.Zones.Add(new ZoneState { Id = 1, Map = game.Player.Map, X = game.Player.X + 4, Y = game.Player.Y + 3, Radius = 2.2f, Delay = 30, Life = 4, Power = 5, Kind = "bog" });
        game.State.Zones.Add(new ZoneState { Id = 2, Map = game.Player.Map, X = game.Player.X - 4, Y = game.Player.Y + 3, Radius = 2, Delay = 0, Life = 30, Power = 5, Kind = "ember" });
        game.Player.Ailments["burn"] = new AilmentState { Seconds = 5 };
        game.Player.Ailments["chill"] = new AilmentState { Seconds = 5 };
        game.Player.Ailments["shielded"] = new AilmentState { Seconds = 5 };
        game.Player.Ailments["bleed"] = new AilmentState { Seconds = 5 };
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();

        foreach (string weapon in (string[])["sword_2", "titan_axe", "stormlance", "forge_hammer", "venom_fangs", "ember_whip", "storm_staff", "longbow", "kite_shield"])
        {
            game.Hold(game.Player, weapon);

            for (int frame = 0; frame < 4; frame++)
            {
                screen._Process(0.1);
                await TestScene.Frames();
            }

            TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, "fight_" + weapon + ".png"));
        }

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Photographs a talk: a line over a villager's head with only the answers below, a long line, a scene with two speakers, many answers that scroll, and a small screen.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    public async Task TheTalksAreShot()
    {
        if (System.Environment.GetEnvironmentVariable("SHOT_DIR") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        TestGame game = new();
        game.World.Cleared.Add("bridge");
        game.Arrive("marigold", "rowan");
        game.Stand(game.Player, TestAt.Of("settlement", 55, 43));
        game.Hold(game.Player, null);
        VillagerState marigold = game.State.Villagers["marigold"];
        VillagerState rowan = game.State.Villagers["rowan"];
        (marigold.X, marigold.Y, marigold.Facing) = (game.Player.X + 1.5f, game.Player.Y, Direction.Left);
        (rowan.X, rowan.Y, rowan.Facing) = (game.Player.X - 2.5f, game.Player.Y + 0.5f, Direction.Right);
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();

        async Task Shot(string name)
        {
            for (int frame = 0; frame < 6; frame++)
            {
                screen._Process(0.1);
                await TestScene.Frames();
            }

            TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, name + ".png"));
        }

        game.Player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today? The beans are climbing faster than the poles, and I have asked them to wait.", Choices = ["Yes, a few packets please.", "No, thank you all the same.", "Tell me about the beans."], Ticket = 2 };
        await Shot("talk_line");
        game.Player.Conversation = new Conversation { Villager = "marigold", Line = string.Join(' ', Enumerable.Repeat("This is my history, plainly: I came to the valley with a single seed packet and a very stubborn goat.", 4)), Choices = ["Go on."], Ticket = 3 };
        await Shot("talk_long");
        game.Player.Conversation = new Conversation { Villager = "marigold", Speaker = "rowan", Staged = true, Line = "I will do what I can for this place, and for you.", Choices = ["Continue"], Ticket = 4 };
        await Shot("talk_scene");
        game.Player.Conversation = new Conversation { Villager = "marigold", Ticket = 5, Thinking = true };
        await Shot("talk_thinking");
        game.Player.Conversation = new Conversation { Villager = "marigold", Line = "Which of these would you like?", Choices = [.. Enumerable.Range(1, 25).Select(number => $"Option {number}: something to say about it")], Ticket = 6 };
        await Shot("talk_many");
        TestScene.GetWindow().Size = new Vector2I(640, 360);
        await Shot("talk_many_small");
        game.Player.Conversation = new Conversation { Villager = "marigold", Line = "Seeds today?", Choices = ["Yes", "No"], Ticket = 7 };
        await Shot("talk_small");
        TestScene.GetWindow().Size = new Vector2I(1440, 810);
        game.Player.Conversation = null;
        marigold.Say("Is that a dish for me? Over here!");
        await Shot("bubble_world");
        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Photographs every tab of the character editor, with the outfit and hairstyle that have the most axes.</summary>
    /// <returns>A task for the pictures.</returns>
    [Test]
    public async Task TheEditorIsShot()
    {
        if (System.Environment.GetEnvironmentVariable("SHOT_DIR") is not { Length: > 0 } folder)
        {
            return;
        }

        Directory.CreateDirectory(folder);
        Appearance look = Appearances.Plain;
        int outfit = Enumerable.Range(0, Wardrobe.Outfits.Count).MaxBy(index => Wardrobe.Outfits[index].Axes.Count);
        int hair = Enumerable.Range(0, Wardrobe.Hairs.Count).MaxBy(index => Wardrobe.Hairs[index].Axes.Count);
        AppearanceEditor editor = new(screens, Attires.Dressed(look with { Outfit = outfit, Hair = hair }), "Done", () => { }, "Bo", AppearancePart.Body) { Known = [AttireKind.Warm, AttireKind.Cold, AttireKind.Combat], Theme = screens.Ui.Theme };
        TestScene.AddChild(editor);
        await TestScene.Frames(3);

        foreach (AttireKind kind in Enum.GetValues<AttireKind>())
        {
            editor.Wear(kind);

            for (int tab = 0; editor.Go(tab); tab++)
            {
                await TestScene.Frames(3);
                TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, $"editor_{kind}_{tab}.png"));
            }
        }

        editor.Wear(AttireKind.Warm);
        editor.Go(2);
        ((Button)editor.FindChild("Outfit_Color_2_Open", true, false)!).EmitSignal(BaseButton.SignalName.Pressed);
        await TestScene.Frames(3);
        TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, "editor_open.png"));
        editor.QueueFree();
        await TestScene.Frames();

        TestGame game = new();
        game.Player.ColdKnown = true;
        game.Player.CombatKnown = true;
        GameMenu menu = new(screens, _ => { }) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        menu.Open(MenuPage.Wardrobe);
        menu.Refresh(game.State, game.Player, "");
        await TestScene.Frames(3);
        TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, "wardrobe.png"));
        menu.QueueFree();
        await TestScene.Frames();

        CharacterCreator creator = new(screens, "Bo", Attires.Dressed(look));
        TestScene.AddChild(creator);
        await TestScene.Frames(3);
        TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, "creator.png"));

        foreach ((string block, int tab) in new (string, int)[] { ("Eyes", 0), ("Hair_color", 1), ("Outfit_Color_2", 2) })
        {
            creator.Editor.Go(tab);
            ((Button)creator.FindChild(block + "_Open", true, false)!).EmitSignal(BaseButton.SignalName.Pressed);
            await TestScene.Frames(3);
            TestScene.GetViewport().GetTexture().GetImage().SavePng(Path.Combine(folder, $"creator_{block}.png"));
        }
        creator.QueueFree();
        await TestScene.Frames();
    }
}
