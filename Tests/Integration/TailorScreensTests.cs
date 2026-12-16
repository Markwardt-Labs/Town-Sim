namespace Markwardt.TownSim;

/// <summary>Tests of how dyes, outfits and the sewing circle show on the pack page, in a talk and in the world.</summary>
internal sealed class TailorScreensTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 40, 36);
    private readonly List<PlayerCommand> sent = [];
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

    /// <summary>The pack offers the outfit only once a colour has been made, and cycles through the colours on the rail.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ThePackOffersAnOutfitOnceADyeIsMade()
    {
        sent.Clear();
        TestGame game = new();
        GameMenu menu = new(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        menu.Open(MenuPage.Self);
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Buttons("Change outfit").ShouldBeEmpty();

        game.World.Dyes.UnionWith(["red", "blue"]);
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Words().ShouldContain("Your clothes are as they came.");
        menu.Press("Change outfit");

        game.Player.Outfit = "red";
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Words().ShouldContain("Your outfit is dyed poppy red.");
        menu.Press("Change outfit");

        game.Player.Outfit = "blue";
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Press("Change outfit");

        sent.ShouldBe(
        [
            new PlayerCommand { Kind = CommandKind.Outfit, Text = "red" },
            new PlayerCommand { Kind = CommandKind.Outfit, Text = "blue" },
            new PlayerCommand { Kind = CommandKind.Outfit, Text = "" },
        ]);

        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The journal hides the dye book until it matters, then hides a dye's sources until it is made.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheJournalHasADyeBook()
    {
        TestGame game = new();
        GameMenu menu = new(screens, sent.Add) { IsHost = true };
        TestScene.AddChild(menu);
        await TestScene.Frames();
        menu.Open(MenuPage.Journal);
        menu.Refresh(game.State, game.Player, "A test status.");
        menu.Words().ShouldNotContain("Dye book");

        game.Arrive("teasel");
        game.World.Dyes.Add("red");
        game.World.Commission = new CommissionState { Dye = "indigo", Count = 4, Given = 1 };
        menu.Refresh(game.State, game.Player, "A test status.");

        menu.Words().ShouldContain($"Dye book 1/{game.Services.Catalog.Dyes.Count}");
        menu.Words().ShouldContain("Poppy Red: from poppy x2, cranberry x3, tomato x3, rosehip x3.");
        menu.Words().ShouldContain("???: Blue blooms and dark berries.");
        menu.Words().ShouldContain("The sewing circle wants 4 dusk indigo dye (1/4). Bring it to Teasel in a talk.");

        menu.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Teasel offers the sewing circle only while a commission is open, and the button asks to give.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TeaselOffersTheSewingCircle()
    {
        sent.Clear();
        TestGame game = new();
        game.Arrive("teasel", "rowan");
        PlayerState player = game.Player;
        DialoguePanel panel = new(screens, sent.Add);
        TestScene.AddChild(panel);
        player.Conversation = new Conversation { Villager = "teasel", Line = "Hold still.", Ticket = 1 };
        panel.Refresh(game.State, player);
        await TestScene.Frames();
        panel.All<Button>().ShouldNotContain(button => button.Text.StartsWith("Sewing circle", StringComparison.Ordinal));

        game.World.Commission = new CommissionState { Dye = "crimson", Count = 3, Given = 1 };
        panel.Refresh(game.State, player);
        await TestScene.Frames();
        panel.Buttons("Sewing circle: 1/3 flame crimson dye").Single().EmitSignal(BaseButton.SignalName.Pressed);

        player.Conversation = new Conversation { Villager = "rowan", Line = "Hello.", Ticket = 2 };
        panel.Refresh(game.State, player);
        await TestScene.Frames();
        panel.All<Button>().ShouldNotContain(button => button.Text.StartsWith("Sewing circle", StringComparison.Ordinal));

        sent.ShouldBe([new PlayerCommand { Kind = CommandKind.Sew }]);
        panel.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>A dyed decoration and a dyed outfit are drawn in the colour of the dye, and a new dye redraws them.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ColourShowsInTheWorld()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 4);
        game.Stand(game.Player, new Cell(spot.X, spot.Y + 2));
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "pennant", Health = 1, Dye = "blue" };
        game.Player.Outfit = "red";
        Color blue = Color.FromHtml(game.Services.Catalog.Dyes.Single(dye => dye.Id == "blue").Color);
        Color red = Color.FromHtml(game.Services.Catalog.Dyes.Single(dye => dye.Id == "red").Color);
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.All<Node2D>().ShouldContain(node => node.Modulate == blue);
        Body(screen).Texture.ShouldBeSameAs(screens.Characters.Strip(game.Player.Appearance, "idle", out CharacterStrip _, red.ToHtml(false)), "a dyed outfit is painted into the clothes");

        game.Farm.ObjectAt(spot)!.Dye = "green";
        game.Player.Outfit = null;
        session.MapRevision++;
        screen._Process(0.05);
        await TestScene.Frames(3);

        screen.All<Node2D>().ShouldNotContain(node => node.Modulate == blue);
        screen.All<Node2D>().ShouldContain(node => node.Modulate == Color.FromHtml(game.Services.Catalog.Dyes.Single(dye => dye.Id == "green").Color));
        Body(screen).Texture.ShouldBeSameAs(screens.Characters.Strip(game.Player.Appearance, "idle", out CharacterStrip _));

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Holding a dye over a woven decoration offers to dye it.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ADyeOverADecorationOffersToColourIt()
    {
        TestGame game = new();
        game.Clear(game.Farm, spot, 4);
        game.Farm.Objects[game.Farm.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = "dress_form", Health = 1 };
        game.Stand(game.Player, new Cell(spot.X, spot.Y + 1));
        game.Player.Facing = Direction.Up;
        game.Hold(game.Player, "dye_gold");
        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen._Process(0.05);
        await TestScene.Frames();

        screen.Words().ShouldContain("E: Dye the dress form");

        screen.QueueFree();
        await TestScene.Frames();
    }

    private Sprite2D Body(GameScreen screen)
        => screen.All<ActorSprite>().First().GetChildren().OfType<Sprite2D>().First(sprite => sprite.RegionEnabled && sprite.Texture != screens.Art.Sheet);
}
