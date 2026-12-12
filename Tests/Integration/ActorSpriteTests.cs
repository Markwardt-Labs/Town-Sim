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

    /// <summary>The shadow under the feet leans with the sun and stretches with the other shadows.</summary>
    [Test]
    public void TheShadowFollowsTheSun()
    {
        Sprite2D shadow = actor.GetChildren().OfType<Sprite2D>().First();
        Vector2 plain = shadow.Position;

        actor.Cast(1, 1.25f);
        shadow.Position.X.ShouldBeGreaterThan(plain.X);

        float morning = shadow.Scale.X;
        actor.Cast(-1, 1.7f);
        shadow.Position.X.ShouldBeLessThan(plain.X);
        shadow.Scale.X.ShouldBeGreaterThan(morning);

        actor.Cast(0, 1);
        shadow.Position.ShouldBe(plain);
        shadow.Scale.ShouldBe(Vector2.One);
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

    /// <summary>A sprint plays its own run, whose frames follow the ground covered.</summary>
    [Test]
    public void Sprinting()
    {
        ActorStatus running = new() { Moving = true, Sprinting = true };
        Step(running, Vector2.Zero, 0.1f);
        actor.Animation.ShouldBe("sprint");
        Sprite2D body = Body();
        float first = body.RegionRect.Position.X;

        Step(running, new Vector2(8, 0), 0.1f);

        body.RegionRect.Position.X.ShouldNotBe(first);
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
        Sprite2D hat = actor.GetChild<Sprite2D>(7);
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

    /// <summary>A rower sits between the two sides of the boat, with no shadow on the water, until they step out.</summary>
    [Test]
    public void ARowerSitsInTheBoat()
    {
        Sprite2D shadow = actor.GetChildren().OfType<Sprite2D>().First();
        Sprite2D back = actor.GetChild<Sprite2D>(1);
        Sprite2D front = actor.GetChild<Sprite2D>(4).GetChild<Sprite2D>(0);

        actor.Pose(new Vector2(8, 8), Direction.Right, "", "", 0.1f);
        actor.Animate(new ActorStatus { Afloat = true, Moving = true }, 0, 0.1f);

        actor.Animation.ShouldBe("sit");
        back.Visible.ShouldBeTrue();
        front.Visible.ShouldBeTrue();
        shadow.Visible.ShouldBeFalse();
        front.RegionRect.Size.ShouldBe(new Vector2(32, 32));

        actor.Animate(new ActorStatus(), 0, 0.1f);

        back.Visible.ShouldBeFalse();
        front.Visible.ShouldBeFalse();
        shadow.Visible.ShouldBeTrue();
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

    /// <summary>A hit that lands mid stroke keeps the stroke playing and shakes the figure instead of replacing it.</summary>
    [Test]
    public void AHitMidStrokeShakesInsteadOfRecoiling()
    {
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "hoe", Seconds = 0.5f };

        actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
        actor.Animate(swing, 0, 0.05f);
        actor.Animate(swing, 1, 0.01f);

        actor.Animation.ShouldBe("hoe");
        HashSet<float> offsets = [];

        for (int step = 0; step < 6; step++)
        {
            actor.Animate(swing, 0.9f, 0.04f);
            offsets.Add(Body().Position.X);
        }

        offsets.Count.ShouldBeGreaterThan(1);
        actor.Animate(swing, 0, 0.5f);
        Body().Position.X.ShouldBe(0f);
    }

    /// <summary>A tool with a prop is drawn from its own sheet in larger cells, and food is held at half size, upright.</summary>
    [Test]
    public void ToolsAreDrawnAsPropsAndFoodSmall()
    {
        List<Sprite2D> tools = [.. actor.GetChildren().OfType<Sprite2D>().Where(sprite => sprite.Texture is null && sprite.RegionEnabled == false)];

        Step(new ActorStatus { Activity = PlayerActivity.Swinging, Held = "hoe_2", Seconds = 0.5f }, Vector2.Zero, 0.01f);
        Sprite2D prop = tools.First(tool => tool.Visible);
        prop.RegionRect.Size.ShouldBe(new Vector2(48, 56));
        prop.Scale.ShouldBe(Vector2.One);

        Step(new ActorStatus { Activity = PlayerActivity.Swinging, Held = "snowball", Seconds = 0.5f }, Vector2.Zero, 0.01f);
        Sprite2D small = tools.First(tool => tool.Visible);
        small.RegionEnabled.ShouldBeFalse();
        small.Scale.ShouldBe(new Vector2(0.5f, 0.5f));
        small.RotationDegrees.ShouldBe(0f);
    }

    /// <summary>A caught fish is held up small over the head once the reaction has begun, and only while catching.</summary>
    [Test]
    public void ACatchIsHeldUpOverTheHead()
    {
        Sprite2D prize = actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.ZIndex == 21 && sprite.Scale == new Vector2(0.5f, 0.5f));
        ActorStatus catching = new() { Act = PlayerAct.Catching, Held = "rod", Prize = "carp", Seconds = 0.9f };

        Step(catching, Vector2.Zero, 0.01f);
        prize.Visible.ShouldBeFalse();

        Step(catching with { Seconds = 0.6f }, Vector2.Zero, 0.4f);
        actor.Animation.ShouldBe("catch");
        prize.Visible.ShouldBeTrue();

        Step(new ActorStatus(), Vector2.Zero, 0.05f);
        prize.Visible.ShouldBeFalse();
    }

    /// <summary>A seated figure sits, and a villager who stands still now and then turns to look to the side and back.</summary>
    [Test]
    public void SeatedFiguresSitAndVillagersGlanceAround()
    {
        Step(new ActorStatus { Seated = true }, Vector2.Zero, 0.05f);
        actor.Animation.ShouldBe("sit");

        HashSet<float> rows = [];

        for (int step = 0; step < 400; step++)
        {
            Step(new ActorStatus { Fidgets = true }, Vector2.Zero, 0.1f);
            rows.Add(Body().RegionRect.Position.Y);
        }

        rows.ShouldContain(0f);
        rows.Any(row => row > 0f).ShouldBeTrue();

        rows.Clear();

        for (int step = 0; step < 400; step++)
        {
            Step(new ActorStatus(), Vector2.Zero, 0.1f);
            rows.Add(Body().RegionRect.Position.Y);
        }

        rows.Count.ShouldBe(1);
    }

    private Sprite2D Body()
        => actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.RegionEnabled && sprite.Texture is ImageTexture && sprite.RegionRect.Size == new Vector2(16, 32));

    private void Step(ActorStatus status, Vector2 at, float delta)
    {
        actor.Pose(at, Direction.Down, "", "", 1);
        actor.Animate(status, 0, delta);
    }
}
