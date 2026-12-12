namespace Markwardt.TownSim;

/// <summary>The ground shadows of trees, bushes and buildings, and the slim hotbar.</summary>
internal sealed class ShadowTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Light is full on a bright morning, weaker later, and none in the rain, in a room or in a mine.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task LightFollowsTheSkyAndTheMap()
    {
        TestGame game = new();
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();
        MapState farm = game.Farm;

        layer.Light(DayPhase.Morning, Weather.Sunny, farm).ShouldBe(1f);
        layer.Light(DayPhase.Afternoon, Weather.Sunny, farm).ShouldBeLessThan(1f);
        layer.Light(DayPhase.Evening, Weather.Sunny, farm).ShouldBeLessThan(layer.Light(DayPhase.Afternoon, Weather.Sunny, farm));
        layer.Light(DayPhase.Evening, Weather.Sunny, farm).ShouldBeGreaterThan(0f);
        layer.Light(DayPhase.Morning, Weather.Snow, farm).ShouldBeLessThan(1f);
        layer.Light(DayPhase.Morning, Weather.Rain, farm).ShouldBe(0f);
        layer.Light(DayPhase.Morning, Weather.Storm, farm).ShouldBe(0f);

        foreach (string room in (string[])["home", "tavern_room", "mine1"])
        {
            game.Services.Actions.Map(game.Context, room);
            layer.Light(DayPhase.Morning, Weather.Sunny, game.State.Maps[room]).ShouldBe(0f, room);
        }

        layer.QueueFree();
    }

    /// <summary>Trees and bushes cast a shadow to the lower right of their foot, other things none, and a building casts one along its right side.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OnlyTreesBushesAndBuildingsCastShadows()
    {
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();

        layer.Plant("tree_oak", new Vector2(100, 200));
        layer.Plant("bush", new Vector2(150, 200));
        layer.Plant("rock", new Vector2(180, 200));
        layer.Plant("fence_0", new Vector2(190, 200));
        layer.Count.ShouldBe(2);

        layer.Building(new Vector2(300, 320), new Vector2(80, 64), 80);
        layer.Count.ShouldBe(3);

        layer.Clear();
        layer.Count.ShouldBe(0);
        layer.QueueFree();
    }

    /// <summary>The strength snaps on the first look after a clear, then eases, and a layer with none is hidden.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task StrengthEasesAndHidesWhenThereIsNone()
    {
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();
        Rect2 view = new(0, 0, 480, 270);

        layer.Step(view, 1, 0.05f);
        layer.Strength.ShouldBe(1f);
        layer.Visible.ShouldBeTrue();

        layer.Step(view, 0.3f, 0.1f);
        layer.Strength.ShouldBeInRange(0.3f, 1f);
        layer.Strength.ShouldBeLessThan(1f);
        layer.Modulate.A.ShouldBe(layer.Strength);

        layer.Step(view, 0, 10);
        layer.Strength.ShouldBe(0f);
        layer.Visible.ShouldBeFalse();

        layer.Clear();
        layer.Step(view, 0.5f, 0.05f);
        layer.Strength.ShouldBe(0.5f);
        layer.QueueFree();
    }

    /// <summary>The view lays a shadow for each tree and building, keeps its node count over rebuilds, rebuilds them with the map, and has none in rain, rooms or mines.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheViewCastsShadowsWithoutLeaking()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true, IsShared = true };
        GameScreen screen = new(screens, session, true) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        game.World.Weather = Weather.Sunny;
        game.State.Phase = DayPhase.Morning;
        screen._Process(0.05);
        await TestScene.Frames();

        ShadowLayer layer = screen.All<ShadowLayer>().Single();
        int casters = game.Farm.Objects.Values.Count(found => found.Kind is ObjectKind.Tree or ObjectKind.Bush) + game.Farm.Buildings.Count;
        layer.Count.ShouldBeGreaterThanOrEqualTo(casters);
        layer.Strength.ShouldBe(1f);
        layer.GetChildCount().ShouldBe(0, "the shadows are drawn by one node, so none can be left behind");
        layer.GetParent().ShouldBeOfType<WorldView>();

        int shadows = layer.Count;
        int nodes = screen.All<Node>().Count();

        for (int round = 0; round < 4; round++)
        {
            session.MapRevision++;
            screen._Process(0.05);
            await TestScene.Frames();
        }

        layer.Count.ShouldBe(shadows);
        screen.All<Node>().Count().ShouldBe(nodes);

        MapState farm = game.Farm;
        int tree = farm.Objects.First(pair => pair.Value.Kind == ObjectKind.Tree).Key;
        farm.Objects.Remove(tree);
        session.MapRevision++;
        screen._Process(0.05);
        layer.Count.ShouldBe(shadows - 1);

        game.World.Weather = Weather.Rain;

        for (int step = 0; step < 60; step++)
        {
            screen._Process(0.05);
        }

        layer.Strength.ShouldBe(0f);
        layer.Visible.ShouldBeFalse();

        game.World.Weather = Weather.Sunny;
        game.Stand(player, new Cell(3, 4), "home");
        session.MapRevision++;
        screen._Process(0.05);
        layer.Count.ShouldBe(0);
        layer.Strength.ShouldBe(0f);

        game.Stand(player, new Cell(15, 20), "mine1");
        session.MapRevision++;
        screen._Process(0.05);
        layer.Strength.ShouldBe(0f);

        screen.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>The hotbar is built of the small slots and takes well under half the width of the screen, with the selected slot still marked.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheHotbarIsSlim()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        player.Inventory[3] = new ItemStack { Item = "wood", Count = 48 };
        player.Selected = 3;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, player, "");
        await TestScene.Frames();

        List<SlotButton> slots = [.. hud.All<SlotButton>()];
        PanelContainer bar = hud.GetChildren().OfType<PanelContainer>().Single(panel => panel.All<SlotButton>().Any());

        slots.Count.ShouldBe(12);
        slots.ShouldAllBe(slot => slot.Side == 16 && slot.IconSide == 14 && slot.CustomMinimumSize == new Vector2(16, 16));
        bar.Size.X.ShouldBeInRange(480 * 0.4f, 480 * 0.45f);
        slots[3].ThemeTypeVariation.ToString().ShouldBe("SlotSelected");
        slots[3].ZIndex.ShouldBe(1);
        slots[3].All<Label>().Single().Text.ShouldBe("48");
        slots[3].All<Label>().Single().Size.X.ShouldBeGreaterThanOrEqualTo(12f, "a two digit count fits");
        slots[0].ThemeTypeVariation.ToString().ShouldBe("Slot");

        SlotButton pack = new();
        pack.Side.ShouldBe(20);
        pack.IconSide.ShouldBe(16);
        pack.CustomMinimumSize.ShouldBe(new Vector2(20, 20));
        pack.Free();

        hud.QueueFree();
        await TestScene.Frames();
    }
}
