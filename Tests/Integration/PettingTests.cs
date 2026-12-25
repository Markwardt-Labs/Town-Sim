namespace Markwardt.TownSim;

/// <summary>Tests of what petting a beast shows.</summary>
internal sealed class PettingTests(Node testScene) : TestClass(testScene)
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

    /// <summary>The heart of a petted beast starts clear over its picture, a tall one's as much as a small one's.</summary>
    /// <returns>A task for the drawing.</returns>
    [Test]
    public async Task HeartsRiseFromOverTheHead()
    {
        TestGame game = new();
        game.Stand(game.Player, TestAt.Of("settlement", 30, 34));
        game.State.Animals.Clear();

        foreach ((string kind, int place) in (ReadOnlySpan<(string, int)>)[("chicken", 0), ("llama", 1)])
        {
            game.State.Animals.Add(new AnimalState { Id = 900 + place, Kind = kind, Map = game.Player.Map, X = game.Player.X - 2 + (place * 4), Y = game.Player.Y - 2 });
        }

        FakeSession session = new() { State = game.State, PlayerId = game.Player.Id, IsHost = true };
        GameScreen screen = new(screens, session, false) { Left = _ => { } };
        TestScene.AddChild(screen);
        screen.SetProcess(false);
        await TestScene.Frames();
        screen._Process(0.02);
        WorldView world = screen.All<WorldView>().Single();

        foreach (AnimalState animal in game.State.Animals)
        {
            HashSet<Effect> before = [.. world.All<Effect>()];
            world.Spark("heart", animal.X, animal.Y - 1, 0);
            Effect heart = world.All<Effect>().Single(effect => !before.Contains(effect));
            float tall = screens.Art.Region(screens.Art.Beast(animal, game.World.Day)).Size.Y;
            float foot = heart.Position.Y + (heart.Texture.GetSize().Y / 2);
            foot.ShouldBeLessThanOrEqualTo((animal.Y * 16) - tall + 3, animal.Kind);
        }

        screen.QueueFree();
        await TestScene.Frames();
    }
}
