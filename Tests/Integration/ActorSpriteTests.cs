namespace Markwardt.TownSim;

/// <summary>Smoke tests of a character on screen: what it plays, where its hat and tool go.</summary>
internal sealed class ActorSpriteTests(Node testScene) : TestClass(testScene)
{
    private ScreenServices screens = null!;
    private ActorSprite actor = null!;
    private Appearance look = null!;

    /// <summary>Loads the art.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => screens = await TestScreens.Load();

    /// <summary>Puts a character in the scene.</summary>
    [Setup]
    public void Setup()
    {
        look = new Appearance();
        actor = new ActorSprite(screens.Art, screens.Characters, look);
        TestScene.AddChild(actor);
    }

    /// <summary>Takes the character away.</summary>
    /// <returns>A task for its removal.</returns>
    [Cleanup]
    public async Task Cleanup()
    {
        actor.QueueFree();
        await TestScene.Frames();
    }

    /// <summary>Standing idles and walking walks, and a walk is as long as the ground covered.</summary>
    [Test]
    public void StandingAndWalking()
    {
        Step(new ActorStatus(), Vector2.Zero, 0.1f);
        actor.Animation.ShouldBe("idle");

        Step(new ActorStatus { Moving = true }, new Vector2(1, 0), 0.1f);
        actor.Animation.ShouldBe("walk");
        Sprite2D body = Body();
        float first = body.RegionRect.Position.X;

        for (int step = 1; step <= 3; step++)
        {
            Step(new ActorStatus { Moving = true }, new Vector2(1 + (step * 8), 0), 0.1f);
        }

        body.RegionRect.Position.X.ShouldNotBe(first);
        body.RegionRect.Size.ShouldBe(new Vector2(16, 32));
    }

    /// <summary>A sword's two strokes alternate and each swing restarts the movement.</summary>
    [Test]
    public void SwordSwingsAlternate()
    {
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "sword", Swings = 1, Seconds = 0.32f };

        Step(swing, Vector2.Zero, 0.05f);
        string first = actor.Animation;
        Step(swing with { Swings = 2 }, Vector2.Zero, 0.05f);
        string second = actor.Animation;

        new[] { first, second }.Order().ShouldBe(["slash_a", "slash_b"]);
    }

    /// <summary>A movement that plays once is stretched over the seconds given and holds its last frame.</summary>
    [Test]
    public void AMovementIsStretchedOverItsSeconds()
    {
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "hoe", Seconds = 1 };
        Step(swing, Vector2.Zero, 0);
        Step(swing with { Seconds = 0.95f }, Vector2.Zero, 0.05f);
        float early = Body().RegionRect.Position.X;

        for (int count = 0; count < 12; count++)
        {
            Step(swing with { Seconds = 0.5f }, Vector2.Zero, 0.1f);
        }

        Body().RegionRect.Position.X.ShouldBeGreaterThanOrEqualTo(early);
        ((int)(Body().RegionRect.Position.X / 16)).ShouldBeLessThan(screens.Characters.Strip(look, "hoe", out CharacterStrip data).GetWidth() / 16);
        data.Info.Loops.ShouldBeFalse();
    }

    /// <summary>A hit makes them flinch for a moment, and only when the protection jumps up to a hit's one second.</summary>
    [Test]
    public void AHitMakesThemFlinch()
    {
        actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
        actor.Animate(new ActorStatus(), 0, 0.05f);
        actor.Animate(new ActorStatus(), 1, 0.05f);
        actor.Animation.ShouldBe("hurt");

        actor.Animate(new ActorStatus(), 0.7f, 0.5f);
        actor.Animation.ShouldBe("idle");

        actor.Animate(new ActorStatus(), 0, 0.05f);
        actor.Animate(new ActorStatus(), 3, 0.05f);
        actor.Animation.ShouldBe("idle");
    }

    /// <summary>Casting is a throw and then the wait.</summary>
    [Test]
    public void CastingThrowsThenWaits()
    {
        ActorStatus cast = new() { Activity = PlayerActivity.Casting, Held = "rod" };

        Step(cast, Vector2.Zero, 0.05f);
        actor.Animation.ShouldBe("cast");

        Step(cast, Vector2.Zero, 0.5f);
        Step(cast, Vector2.Zero, 0.05f);
        actor.Animation.ShouldBe("wait");
    }

    /// <summary>A hat follows the head and faces the way they do, and is hidden when they lie down.</summary>
    [Test]
    public void AHatSitsOnTheHead()
    {
        Sprite2D hat = actor.GetChild<Sprite2D>(5);
        Rect2 region = screens.Art.Region("hat_crown");

        foreach (Direction facing in Enum.GetValues<Direction>())
        {
            actor.Wear("crown");
            actor.Pose(Vector2.Zero, facing, "", "", 1);
            actor.Animate(new ActorStatus(), 0, 0.01f);

            hat.Visible.ShouldBeTrue();
            hat.RegionRect.ShouldBe(new Rect2(region.Position + new Vector2((int)facing * 16, 0), new Vector2(16, 20)));
            screens.Characters.Strip(look, "idle", out CharacterStrip idle);
            FrameAnchors head = idle.Anchors[(int)facing * idle.Frames];
            hat.Position.X.ShouldBe(head.HeadX - 16);
        }

        actor.Wear(null);
        actor.Animate(new ActorStatus(), 0, 0.01f);
        hat.Visible.ShouldBeFalse();

        actor.Wear("crown");
        actor.Animate(new ActorStatus { Activity = PlayerActivity.Sleeping }, 0, 0.01f);
        hat.Visible.ShouldBeFalse();
    }

    /// <summary>A rider is lifted onto the horse, which shows only while riding.</summary>
    [Test]
    public void ARiderShowsTheHorse()
    {
        Sprite2D horse = actor.GetChildren().OfType<Sprite2D>().First(sprite => sprite.Texture == screens.Art.Sheet);

        Step(new ActorStatus(), Vector2.Zero, 0.05f);
        horse.Visible.ShouldBeFalse();

        Step(new ActorStatus { Mounted = true }, Vector2.Zero, 0.05f);
        actor.Animation.ShouldBe("ride");
        horse.Visible.ShouldBeTrue();
    }

    /// <summary>The held tool is drawn only when the frame shows one.</summary>
    [Test]
    public void AToolIsDrawnWhereTheFrameSaysAndNowhereElse()
    {
        List<Sprite2D> tools = [.. actor.GetChildren().OfType<Sprite2D>().Where(sprite => sprite.Texture is null && sprite.RegionEnabled == false)];

        Step(new ActorStatus { Held = "hoe" }, Vector2.Zero, 0.05f);
        screens.Characters.Strip(look, actor.Animation, out CharacterStrip strip);
        bool shown = strip.Anchors[0].ToolVisible;

        tools.Count(tool => tool.Visible).ShouldBe(shown ? 1 : 0);
        Step(new ActorStatus(), Vector2.Zero, 0.05f);
        tools.Count(tool => tool.Visible).ShouldBe(0);
    }

    private Sprite2D Body()
        => actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.RegionEnabled && sprite.Texture is ImageTexture);

    private void Step(ActorStatus status, Vector2 at, float delta)
    {
        actor.Pose(at, Direction.Down, "", "", 1);
        actor.Animate(status, 0, delta);
    }
}
