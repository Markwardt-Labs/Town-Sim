namespace Markwardt.TownSim;

/// <summary>Tests of the garden pinwheel.</summary>
internal sealed class PinwheelTests(Node testScene) : TestClass(testScene)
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

    /// <summary>It can be made at a workbench, and every frame it turns through is drawn.</summary>
    [Test]
    public void ItIsMadeAndDrawn()
    {
        screens.Catalog.Items["pinwheel"].Kind.ShouldBe(ItemKind.Placeable);
        screens.Catalog.Recipes.ShouldContain(recipe => recipe.Output == "pinwheel" && screens.Catalog.StationOf(recipe) == "workbench" && recipe.Teacher == "rowan");

        foreach (string sprite in (ReadOnlySpan<string>)["pinwheel", "pinwheel_1", "pinwheel_2", "item_pinwheel"])
        {
            screens.Art.Has(sprite).ShouldBeTrue(sprite);
        }
    }

    /// <summary>It turns with the wind and stands still in a calm.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ItTurnsOnlyInAWind()
    {
        TestGame game = new();
        game.State.Phase = DayPhase.Morning;
        game.Stand(game.Player, TestAt.Of("settlement", 20, 22));
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 20, 20))] = new MapObject { Kind = ObjectKind.Placed, Item = "pinwheel" };
        WorldView world = new(screens.Art, screens.Catalog, screens.Characters);
        TestScene.AddChild(world);
        await TestScene.Frames();

        Dictionary<Rect2, string> pictures = ((string[])["pinwheel", "pinwheel_1", "pinwheel_2"]).ToDictionary(screens.Art.Region);
        int breezy = Enumerable.Range(1, 28).First(day => game.World.WindOn(day, Weather.Sunny) == Wind.Breezy);
        int revision = 0;

        foreach ((Weather weather, int frames) in (ReadOnlySpan<(Weather, int)>)[(Weather.Rain, 1), (Weather.Sunny, 3), (Weather.Storm, 3)])
        {
            game.World.Day = breezy;
            game.World.Weather = weather;
            HashSet<string> seen = [];
            revision++;

            for (int look = 0; look < 30; look++)
            {
                world.Refresh(game.State, game.Player.Id, revision, 0.05f);

                foreach (Sprite2D node in world.All<Sprite2D>().Where(node => !node.IsQueuedForDeletion()))
                {
                    if (node.Texture is AtlasTexture picture && pictures.TryGetValue(picture.Region, out string? name))
                    {
                        seen.Add(name);
                    }
                }
            }

            seen.Count.ShouldBe(frames, weather.ToString());
        }

        world.QueueFree();
        await TestScene.Frames();
    }
}
