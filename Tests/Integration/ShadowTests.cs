namespace Markwardt.TownSim;

/// <summary>The ground shadows of the things that stand in the open and how the sun slants them, and the slim hotbar.</summary>
internal sealed class ShadowTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Trees, bushes, poles, rocks, ore, giant crops and fences cast a shadow at the foot of their thing, flat things none, and a building casts one along its front.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task OnlyStandingThingsCastShadows()
    {
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();

        layer.Plant("tree_oak", new Vector2(100, 200));
        layer.Plant("bush", new Vector2(150, 200));
        layer.Plant("rock", new Vector2(180, 200));
        layer.Plant("lamp_post", new Vector2(200, 200));
        layer.Plant("giant_pumpkin", new Vector2(220, 200));
        layer.Plant("ore_iron", new Vector2(240, 200));
        layer.Count.ShouldBe(6);

        layer.Plant("item_wood", new Vector2(190, 200));
        layer.Plant("campfire", new Vector2(190, 200));
        layer.Plant("sapling", new Vector2(190, 200));
        layer.Count.ShouldBe(6);

        layer.Plant("fence_10", new Vector2(190, 200));
        layer.Plant("iron_fence_2", new Vector2(206, 200));
        layer.Count.ShouldBe(8);

        layer.Building(new Vector2(300, 320), new Vector2(80, 64), 80);
        layer.Count.ShouldBe(9);

        layer.Clear();
        layer.Count.ShouldBe(0);
        layer.QueueFree();
    }

    /// <summary>Every shadow stays centred under its thing through the day, while the sun makes it long in the morning, short and lower in the afternoon and longest at dusk.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ShadowsStayCentredThroughTheDay()
    {
        TestGame game = new();
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();
        MapState farm = game.Farm;
        Rect2 view = new(0, 0, 480, 270);
        Vector2 feet = new(100, 200);
        Vector2 house = new(300, 320);

        layer.Plant("tree_oak", feet);
        layer.Plant("lamp_post", feet);
        layer.Plant("rock", feet);
        layer.Plant("bush", feet);
        layer.Building(house, new Vector2(80, 64), 80);

        Rect2[] looks = new Rect2[3 * 5];

        foreach ((DayPhase phase, int round) in new[] { (DayPhase.Morning, 0), (DayPhase.Afternoon, 1), (DayPhase.Evening, 2) })
        {
            layer.Step(view, 1, layer.Slanting(phase, farm), 10);
            layer.Aim.ShouldBe(layer.Slanting(phase, farm));

            for (int index = 0; index < 5; index++)
            {
                looks[(round * 5) + index] = layer.Area(index);
                looks[(round * 5) + index].GetCenter().X.ShouldBe(index == 4 ? house.X : feet.X, $"shadow {index} in the {phase}");
            }
        }

        for (int index = 0; index < 4; index++)
        {
            looks[(1 * 5) + index].GetCenter().Y.ShouldBeGreaterThanOrEqualTo(looks[index].GetCenter().Y, "afternoon is lower");
            looks[(2 * 5) + index].Size.X.ShouldBeGreaterThan(looks[5 + index].Size.X, "dusk is longer than afternoon");
        }

        game.Services.Actions.Map(game.Context, "home");
        layer.Slanting(DayPhase.Evening, game.State.Maps["home"]).ShouldBe(new ShadowLayer.Slant(0, 1));
        layer.QueueFree();
    }

    /// <summary>Every shadow begins under the foot of its thing and shows below it, so that nothing seems to hover.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ShadowsStartUnderTheFoot()
    {
        TestGame game = new();
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();
        Rect2 view = new(0, 0, 480, 270);
        Vector2 feet = new(100, 200);
        string[] things = ["tree_oak", "bush", "rock", "chest", "fence_10", "lamp_post"];

        foreach (string thing in things)
        {
            layer.Plant(thing, feet);
        }

        foreach (DayPhase phase in (DayPhase[])[DayPhase.Morning, DayPhase.Afternoon, DayPhase.Evening])
        {
            layer.Step(view, 1, layer.Slanting(phase, game.Farm), 10);

            for (int index = 0; index < things.Length; index++)
            {
                Rect2 area = layer.Area(index);
                area.Position.Y.ShouldBeLessThanOrEqualTo(feet.Y - 2, $"{things[index]} in the {phase}");
                area.End.Y.ShouldBeGreaterThanOrEqualTo(feet.Y + 2, $"{things[index]} in the {phase}");
            }
        }

        layer.QueueFree();
    }

    /// <summary>The slant eases from one phase to the next, snaps on the first look, and moves the shadows as it goes.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task TheSlantEases()
    {
        ShadowLayer layer = new(screens.Art);
        TestScene.AddChild(layer);
        await TestScene.Frames();
        Rect2 view = new(0, 0, 480, 270);
        ShadowLayer.Slant morning = new(1, 1.25f);
        ShadowLayer.Slant afternoon = new(0.3f, 0.8f);
        layer.Plant("tree_oak", new Vector2(100, 200));

        layer.Step(view, 1, morning, 0.05f);
        layer.Aim.ShouldBe(morning);
        Rect2 before = layer.Area(0);

        layer.Step(view, 1, afternoon, 0.5f);
        layer.Aim.Low.ShouldBeInRange(0.31f, 0.99f);
        layer.Aim.Length.ShouldBeInRange(0.81f, 1.24f);
        layer.Area(0).Size.X.ShouldBeLessThan(before.Size.X);
        layer.Area(0).GetCenter().X.ShouldBe(before.GetCenter().X);

        layer.Step(view, 1, afternoon, 10);
        layer.Aim.ShouldBe(afternoon);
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

        layer.Step(view, 1, new ShadowLayer.Slant(1, 1.25f), 0.05f);
        layer.Strength.ShouldBe(1f);
        layer.Visible.ShouldBeTrue();

        layer.Step(view, 0.3f, new ShadowLayer.Slant(1, 1.25f), 0.1f);
        layer.Strength.ShouldBeInRange(0.3f, 1f);
        layer.Strength.ShouldBeLessThan(1f);
        layer.Modulate.A.ShouldBe(layer.Strength);

        layer.Step(view, 0, new ShadowLayer.Slant(1, 1.25f), 10);
        layer.Strength.ShouldBe(0f);
        layer.Visible.ShouldBeFalse();

        layer.Clear();
        layer.Step(view, 0.5f, new ShadowLayer.Slant(1, 1.25f), 0.05f);
        layer.Strength.ShouldBe(0.5f);
        layer.QueueFree();
    }

    /// <summary>The view lays a shadow for each tree and building, keeps its node count over rebuilds, rebuilds them with the map, lays only those near the view on a large map, and has none in rain, rooms or mines.</summary>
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

        ShadowLayer layer = screen.All<ShadowLayer>().Single(found => found.Name != "HinterShadows");
        int casters = game.Farm.Objects.Values.Count(found => found.Kind is ObjectKind.Tree or ObjectKind.Bush) + game.Farm.Buildings.Count;
        layer.Count.ShouldBeGreaterThan(0);
        layer.Count.ShouldBeLessThan(casters, "a large map lays only the standing things near the view");
        layer.Strength.ShouldBe(1f);
        layer.GetChildCount().ShouldBe(0, "the shadows are drawn by one node, so none can be left behind");
        layer.GetParent().ShouldBeOfType<WorldView>();

        int shadows = layer.Count;
        int nodes = screen.All<Node>().Count(node => node is not Effect);

        for (int round = 0; round < 4; round++)
        {
            session.MapRevision++;
            screen._Process(0.05);
            await TestScene.Frames();
        }

        layer.Count.ShouldBe(shadows);
        screen.All<Node>().Count(node => node is not Effect).ShouldBe(nodes);

        MapState farm = game.Farm;
        int tree = farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.Tree).OrderBy(pair => Math.Abs(farm.CellAt(pair.Key).X - game.Player.X) + Math.Abs(farm.CellAt(pair.Key).Y - game.Player.Y)).First().Key;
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
        player.Stowed = false;
        Hud hud = new(screens, _ => { });
        TestScene.AddChild(hud);
        await TestScene.Frames();
        hud.Refresh(game.State, player);
        await TestScene.Frames();

        List<SlotButton> slots = [.. hud.All<SlotButton>()];
        PanelContainer bar = hud.GetChildren().OfType<PanelContainer>().Single(panel => panel.All<SlotButton>().Any());

        slots.Count.ShouldBe(12);
        slots.ShouldAllBe(slot => slot.Side == 16 && slot.IconSide == 16 && slot.CustomMinimumSize == new Vector2(16, 16));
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
