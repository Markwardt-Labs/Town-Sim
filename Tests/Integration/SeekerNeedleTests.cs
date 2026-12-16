namespace Markwardt.TownSim;

/// <summary>Tests the arrow of the seeker's needle.</summary>
internal sealed class SeekerNeedleTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;

    /// <summary>Loads the art.</summary>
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

    /// <summary>The needle shows only in hand, and points to the nearest thing to be found.</summary>
    [Test]
    public void TheNeedleFindsTheNearest()
    {
        TestGame game = new();
        Cell field = TestAt.Of("settlement", 20, 30);
        game.Clear(game.Farm, field, 8);
        game.Stand(game.Player, field);

        foreach (int index in game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.DigSpot).Select(pair => pair.Key).ToList())
        {
            game.Farm.Objects.Remove(index);
        }

        SeekerNeedle needle = new(screens.Art);
        needle.Step(game.State, game.Player, game.Farm, 0.1f);
        needle.Visible.ShouldBeFalse();

        game.Hold(game.Player, "seekers_needle");
        needle.Step(game.State, game.Player, game.Farm, 0.1f);
        needle.Visible.ShouldBeTrue();
        needle.Sought.ShouldBeNull("nothing lies hidden");

        game.Farm.Objects[game.Farm.Index(new Cell(field.X + 6, field.Y))] = new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 };
        game.Player.Treasure = new TreasureState { Map = game.Farm.Id, X = field.X - 3, Y = field.Y };
        needle.Step(game.State, game.Player, game.Farm, 0.1f);

        needle.Sought.ShouldBe(new Vector2(((field.X - 3) * 16) + 8, (field.Y * 16) + 8));
        needle.Position.X.ShouldBeLessThan(game.Player.X * 16);
        needle.Free();
    }
}
