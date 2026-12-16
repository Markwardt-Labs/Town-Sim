namespace Markwardt.TownSim;

/// <summary>Tests of mends to what is shown out in the valley.</summary>
internal sealed class ValleyMendTests(Node testScene) : TestClass(testScene)
{
    private readonly Waters waters = new(_ => 16);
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

    /// <summary>Animals all chased off at once run elsewhere on the map rather than going, and none fades; one that is cornered on the way may stop short of its refuge.</summary>
    [Test]
    public void ChasedAnimalsRunElsewhere()
    {
        TestGame game = new(7, "Ada", "Bo", "Cy", "Di", "Ed");
        List<PlayerState> players = [.. game.Context.Active];

        // Everyone waits in a corner until the animals are out.
        foreach (PlayerState player in players)
        {
            game.Stand(player, new Cell(1, 1), "home");
        }

        Node2D layer = new();
        TestScene.AddChild(layer);
        Wildlife wildlife = new(screens.Art);
        game.State.Minutes = 12 * 60;
        Rect2 nowhere = new(-100000, -100000, 1, 1);
        wildlife.Step(layer, game.State, game.Farm, waters, nowhere, 0.1f, "settlement");
        // The ducks out on the water are not chased off, so only what stands on land is counted.
        // A hedgehog rolls up where it is rather than running, so it is not one of those that run.
        List<Sprite2D> Landed() => [.. layer.GetChildren().OfType<Sprite2D>().Where(animal => animal.GetNodeOrNull("WildShadow") is not null && !animal.Name.ToString().Contains("hedgehog", StringComparison.Ordinal))];

        // One can find no room on a pass, as a squirrel with no tree to hand does, so the rest are given time to turn up.
        for (int pass = 0; pass < 50 && Landed().Count < players.Count; pass++)
        {
            wildlife.Step(layer, game.State, game.Farm, waters, nowhere, 6, "settlement");
        }

        List<Sprite2D> animals = Landed();
        animals.Count.ShouldBe(players.Count);

        for (int index = 0; index < animals.Count; index++)
        {
            players[index].Map = "overworld";
            players[index].X = animals[index].Position.X / 16;
            players[index].Y = animals[index].Position.Y / 16;
        }

        List<Vector2> chasers = [.. animals.Select(animal => animal.Position)];

        for (int step = 0; step < 100; step++)
        {
            wildlife.Step(layer, game.State, game.Farm, waters, nowhere, 0.1f, "settlement");
            animals.ShouldAllBe(animal => animal.Modulate.A == 1);
        }

        animals.ShouldAllBe(animal => !animal.IsQueuedForDeletion());

        for (int index = 0; index < animals.Count; index++)
        {
            animals[index].Position.DistanceTo(chasers[index]).ShouldBeGreaterThan(32, $"{animals[index].Name} from {chasers[index]} to {animals[index].Position}");
        }

        layer.QueueFree();
    }

    /// <summary>A machine that takes nothing is not offered for loading.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ABeeHouseIsNotLoaded()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        game.Clear(game.Farm, TestAt.Of("settlement", 10, 30));
        game.Stand(player, TestAt.Of("settlement", 10, 30));
        player.Facing = Direction.Right;
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 11, 30))] = new MapObject { Kind = ObjectKind.Placed, Item = "bee_house", Health = 1 };
        FakeSession session = new() { State = game.State, PlayerId = player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false);
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();

        screen._Process(0.05);
        string shown = string.Join('\n', screen.Words());
        screen.QueueFree();
        await TestScene.Frames();

        shown.ShouldContain("E: Check the bee house");
    }
}
