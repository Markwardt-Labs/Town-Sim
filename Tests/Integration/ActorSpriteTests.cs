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

    /// <summary>Lets the art go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        screens = null!;
        actor = null!;
        look = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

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

    /// <summary>A long speech bubble is its wrapped height from the first frame it shows, not only from the next.</summary>
    /// <returns>A task for the frames.</returns>
    [Test]
    public async Task ABubbleIsItsRightHeightAtOnce()
    {
        string words = "A very long thing to say that must wrap across several lines of the bubble, and then a little more of it.";
        Label bubble = actor.GetChildren().OfType<Label>().Last();

        foreach (string said in (string[])["Hi.", words, "Yes.", words])
        {
            actor.Pose(Vector2.Zero, Direction.Down, "Name", said, 0.1f);
            actor.Animate(new ActorStatus(), 0, 0.1f);
            float first = bubble.Size.Y;

            await TestScene.Frames(1);
            actor.Animate(new ActorStatus(), 0, 0.1f);

            first.ShouldBe(bubble.Size.Y, said);
        }
    }

    /// <summary>What is said over a head is lettered at the player's text size, and changes with it while it shows.</summary>
    [Test]
    public void ABubbleFollowsTheTextSize()
    {
        Label bubble = actor.GetChildren().OfType<Label>().Last();
        actor.Pose(Vector2.Zero, Direction.Down, "Name", "Good morning to you.", 0.1f);
        float usual = bubble.Size.X;

        screens.Art.Access.Apply(new Settings { TextScale = 200 });
        actor.Pose(Vector2.Zero, Direction.Down, "Name", "Good morning to you.", 0.1f);
        actor.Animate(new ActorStatus(), 0, 0.1f);
        screens.Art.Access.Apply(new Settings());

        bubble.LabelSettings.FontSize.ShouldBe(screens.Art.LetteringSize * 2);
        bubble.Size.X.ShouldBeGreaterThan(usual);
    }

    /// <summary>The shadow under the feet stretches with the other shadows and stays centred under them.</summary>
    [Test]
    public void TheShadowFollowsTheSun()
    {
        Sprite2D shadow = actor.GetChildren().OfType<Sprite2D>().First();
        Vector2 plain = shadow.Position;

        actor.Cast(1.25f);
        shadow.Position.ShouldBe(plain);
        shadow.Position.X.ShouldBe(0f);

        float morning = shadow.Scale.X;
        actor.Cast(1.7f);
        shadow.Position.ShouldBe(plain);
        shadow.Scale.X.ShouldBeGreaterThan(morning);

        actor.Cast(1);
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
        body.RegionRect.Size.ShouldBe(new Vector2(CharacterStrip.CellWidth, 32));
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

    /// <summary>A run keeps to the ground covered and lingers in its spring, which lasts twice as long as the strides about it.</summary>
    [Test]
    public void RunningLingersInItsSpring()
    {
        ActorStatus running = new() { Moving = true, Runs = true };
        Step(running, Vector2.Zero, 0.1f);
        actor.Animation.ShouldBe("run");
        Sprite2D body = Body();
        List<int> frames = [];

        // A cycle is 0.66 seconds at 80 pixels a second, so each step here is 10 milliseconds of it.
        for (int step = 1; step <= 66; step++)
        {
            Step(running, new Vector2(step * 0.8f, 0), 0.01f);
            frames.Add((int)(body.RegionRect.Position.X / CharacterStrip.CellWidth));
        }

        frames.Distinct().Order().ShouldBe(Enumerable.Range(0, 10));
        frames.Count(frame => frame is 2 or 3).ShouldBeInRange(11, 13);
        frames.Count(frame => frame == 1).ShouldBeInRange(5, 7);
    }

    /// <summary>Each swing of a sword restarts the movement.</summary>
    [Test]
    public void EachSwordSwingStartsOver()
    {
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "sword", Swings = 1, Seconds = 0.32f };

        Step(swing, Vector2.Zero, 0);
        float start = Body().RegionRect.Position.X;
        Step(swing with { Seconds = 0.02f }, Vector2.Zero, 0.3f);
        Body().RegionRect.Position.X.ShouldNotBe(start);
        Step(swing with { Swings = 2 }, Vector2.Zero, 0);

        actor.Animation.ShouldBe("slash");
        Body().RegionRect.Position.X.ShouldBe(start);
    }

    /// <summary>Food is eaten facing the viewer, whichever way they were turned.</summary>
    [Test]
    public void EatingFacesTheViewer()
    {
        actor.Pose(Vector2.Zero, Direction.Left, "", "", 1);
        actor.Animate(new ActorStatus(), 0, 0.05f);
        Body().RegionRect.Position.Y.ShouldBe((int)Direction.Left * 32);

        actor.Animate(new ActorStatus { Act = PlayerAct.Eating, Held = "bread", Seconds = 2 }, 0, 0.05f);

        actor.Animation.ShouldBe("eat");
        Body().RegionRect.Position.Y.ShouldBe((int)Direction.Down * 32);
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
        ((int)(Body().RegionRect.Position.X / CharacterStrip.CellWidth)).ShouldBeLessThan(screens.Characters.Strip(look, "hoe", out CharacterStrip data).GetWidth() / CharacterStrip.CellWidth);
        data.Info.Loops.ShouldBeFalse();
    }

    /// <summary>What is gathered goes up over the head only when there is something to show there.</summary>
    [Test]
    public void EmptyHandsAreNotRaisedOverTheHead()
    {
        ActorStatus gathering = new() { Act = PlayerAct.Gathering, Seconds = 1 };

        Step(gathering, Vector2.Zero, 0);
        Step(gathering, Vector2.Zero, 0.9f);
        ((int)(Body().RegionRect.Position.X / CharacterStrip.CellWidth)).ShouldBe(1);

        Step(gathering with { Prize = "parsnip" }, Vector2.Zero, 0);
        ((int)(Body().RegionRect.Position.X / CharacterStrip.CellWidth)).ShouldBeGreaterThan(1);
    }

    /// <summary>Someone hit in the middle of a stroke is shaken, which is left out where less is to move.</summary>
    [Test]
    public void AHitMidStrokeShakesUnlessMotionIsReduced()
    {
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "hoe", Seconds = 1 };

        bool Shaken()
        {
            actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
            actor.Animate(swing, 0, 0.01f);
            float still = Body().Position.X;
            actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
            actor.Animate(swing, 1, 0.01f);
            return Body().Position.X != still;
        }

        Shaken().ShouldBeTrue();

        try
        {
            screens.Art.Access.Apply(new Settings { ReducedMotion = true });
            Shaken().ShouldBeFalse();
        }
        finally
        {
            screens.Art.Access.Apply(new Settings());
        }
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

    /// <summary>A hat faces the viewer when the body does, as when eating, whichever way the farmer was turned.</summary>
    [Test]
    public void AHatFacesTheViewerWithTheBody()
    {
        Sprite2D hat = actor.GetChild<Sprite2D>(7);
        Rect2 region = screens.Art.Region("hat_crown");
        actor.Wear("crown");
        actor.Pose(Vector2.Zero, Direction.Left, "", "", 1);
        actor.Animate(new ActorStatus { Act = PlayerAct.Eating, Held = "bread" }, 0, 0.01f);

        actor.Animation.ShouldBe("eat");
        hat.RegionRect.Position.X.ShouldBe(region.Position.X + ((int)Direction.Down * 16));
    }

    /// <summary>Whoever is in a boat stays as low in it when they fish or eat as when they row.</summary>
    [Test]
    public void ARowerKeepsDownInTheBoat()
    {
        Step(new ActorStatus { Afloat = true }, Vector2.Zero, 0.05f);
        float rowing = Body().Offset.Y;

        Step(new ActorStatus { Afloat = true, Act = PlayerAct.Eating, Held = "bread" }, Vector2.Zero, 0.05f);

        Body().Offset.Y.ShouldBe(rowing);
    }

    /// <summary>A seated figure is painted as tall as a standing one and drawn lower, so that its hips come to the seat.</summary>
    [Test]
    public void ASeatedFigureIsDrawnLower()
    {
        Step(new ActorStatus(), Vector2.Zero, 0.05f);
        float standing = Body().Offset.Y;

        Step(new ActorStatus { Seated = true }, Vector2.Zero, 0.05f);
        Body().Offset.Y.ShouldBe(standing + 4);

        Step(new ActorStatus { Seated = true, Dining = true }, Vector2.Zero, 0.05f);
        Body().Offset.Y.ShouldBe(standing + 4);

        Step(new ActorStatus { Seated = true, Lift = 3 }, Vector2.Zero, 0.05f);
        Body().Offset.Y.ShouldBe(standing + 1);
    }

    /// <summary>What is carried goes over the head while standing or moving, and the name above it; hands that are busy put it out of sight.</summary>
    [Test]
    public void ACarriedThingGoesOverTheHead()
    {
        ActorStatus carrying = new() { Held = "salad", Carries = true };
        Label name = actor.GetChildren().OfType<Label>().First();
        Step(new ActorStatus { Held = "salad" }, Vector2.Zero, 0.05f);
        float plain = name.Position.Y;
        actor.GetChildren().OfType<Sprite2D>().Any(Loaded).ShouldBeFalse();

        foreach (ActorStatus status in (ActorStatus[])[carrying, carrying with { Moving = true }, carrying with { Moving = true, Runs = true }, carrying with { Moving = true, Sprinting = true }])
        {
            Step(status, Vector2.Zero, 0.05f);
            Sprite2D load = actor.GetChildren().OfType<Sprite2D>().Single(Loaded);
            load.Position.Y.ShouldBeLessThan(-24);
            name.Position.Y.ShouldBeLessThan(plain);
            screens.Characters.Strip(look, "carry_" + actor.Animation, out _).ShouldBe(Body().Texture);
        }

        actor.Wear("straw_hat");
        Step(carrying, Vector2.Zero, 0.05f);
        float hatted = actor.GetChildren().OfType<Sprite2D>().Single(Loaded).Position.Y;
        actor.Wear(null);
        Step(carrying, Vector2.Zero, 0.05f);
        actor.GetChildren().OfType<Sprite2D>().Single(Loaded).Position.Y.ShouldBeGreaterThan(hatted);

        Step(carrying with { Seated = true }, Vector2.Zero, 0.05f);
        actor.GetChildren().OfType<Sprite2D>().Any(Loaded).ShouldBeFalse();

        bool Loaded(Sprite2D sprite)
            => sprite.Visible && sprite.Texture == screens.Art.Get("item_salad") && sprite.Scale == Vector2.One;
    }

    /// <summary>A farmer knocked out collapses facing the viewer before lying down; one first seen already down is simply lying there.</summary>
    [Test]
    public void AKnockoutIsLedIntoByACollapse()
    {
        ActorStatus down = new() { Activity = PlayerActivity.Downed };

        Step(down, Vector2.Zero, 0.05f);
        actor.Animation.ShouldBe("down");

        Step(new ActorStatus(), Vector2.Zero, 0.05f);
        actor.Pose(Vector2.Zero, Direction.Left, "", "", 1);
        actor.Animate(down, 0, 0.05f);
        actor.Animation.ShouldBe("fall");
        Body().RegionRect.Position.Y.ShouldBe((int)Direction.Down * 32);
        Body().RotationDegrees.ShouldBe(0);

        for (int step = 0; step < 24; step++)
        {
            actor.Animate(down, 0, 0.05f);
        }

        actor.Animation.ShouldBe("down");
        Body().RotationDegrees.ShouldBe(-90);
    }

    /// <summary>Playing, laughing and drinking are done facing the viewer, whichever way the farmer was turned.</summary>
    [Test]
    public void PlayingAndLaughingFaceTheViewer()
    {
        foreach (ActorStatus status in (ActorStatus[])[new ActorStatus { Act = PlayerAct.Playing }, new ActorStatus { Gesture = "laugh" }, new ActorStatus { Act = PlayerAct.Eating, Drinking = true }])
        {
            actor.Pose(Vector2.Zero, Direction.Up, "", "", 1);
            actor.Animate(status, 0, 0.05f);

            Body().RegionRect.Position.Y.ShouldBe((int)Direction.Down * 32);
        }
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

    /// <summary>A weapon with no prop is its picture at full size, turned about the hand as the stroke goes, while the same picture held by someone who is not armed with it stays small and upright.</summary>
    [Test]
    public void AWeaponWithoutAPropIsSwungAsItsPicture()
    {
        List<Sprite2D> tools = [.. actor.GetChildren().OfType<Sprite2D>().Where(sprite => sprite.Texture is null && sprite.RegionEnabled == false)];
        ActorStatus swing = new() { Activity = PlayerActivity.Swinging, Held = "bog_cutlass", Style = "slash", Seconds = 0.6f };
        HashSet<float> turns = [];

        // Seen from the side the blade comes over in an arc; from the front it only points up and then down.
        for (int step = 0; step < 12; step++)
        {
            actor.Pose(Vector2.Zero, Direction.Right, "", "", 1);
            actor.Animate(swing, 0, 0.05f);
            Sprite2D blade = tools.First(tool => tool.Visible);
            blade.Texture.ShouldBe(screens.Art.Get("item_bog_cutlass"));
            blade.RegionEnabled.ShouldBeFalse();
            blade.Scale.ShouldBe(Vector2.One);
            turns.Add(blade.RotationDegrees);
        }

        turns.Count.ShouldBeGreaterThan(2);

        Step(new ActorStatus { Activity = PlayerActivity.Swinging, Held = "kite_shield", Style = "bash", Seconds = 0.5f, Swings = 1 }, Vector2.Zero, 0.01f);
        Sprite2D shield = tools.First(tool => tool.Visible);
        shield.Scale.ShouldBe(Vector2.One);
        shield.RotationDegrees.ShouldBe(0f);

        Step(new ActorStatus { Activity = PlayerActivity.Swinging, Held = "bog_cutlass", Seconds = 0.5f, Swings = 2 }, Vector2.Zero, 0.01f);
        Sprite2D carried = tools.First(tool => tool.Visible);
        carried.Scale.ShouldBe(new Vector2(0.5f, 0.5f));
        carried.RotationDegrees.ShouldBe(0f);
    }

    /// <summary>A dodge, a raised shield and a held charge each have a posture, standing or walking, and the charge is held the way the weapon is swung.</summary>
    [Test]
    public void DodgingGuardingAndChargingShow()
    {
        Step(new ActorStatus { Rolling = 0.35f, Seconds = 0.35f, Held = "sword", Style = "slash" }, Vector2.Zero, 0.01f);
        actor.Animation.ShouldBe("dodge");

        foreach ((ActorStatus status, string shown) in (ReadOnlySpan<(ActorStatus, string)>)[
            (new() { Guarding = true, Held = "buckler", Style = "bash" }, "guard"),
            (new() { Charging = true, Held = "sword", Style = "slash" }, "charge"),
            (new() { Charging = true, Held = "spear", Style = "thrust" }, "charge_thrust"),
            (new() { Charging = true, Held = "longbow", Style = "bow" }, "charge_bow"),
            (new() { Charging = true, Held = "ember_rod", Style = "staff" }, "charge_staff"),
            (new() { Charging = true, Held = "hand_crossbow", Style = "crossbow" }, "charge_crossbow")])
        {
            Step(status, Vector2.Zero, 0.01f);
            actor.Animation.ShouldBe(shown);
            Step(status with { Moving = true }, new Vector2(2, 0), 0.01f);
            actor.Animation.ShouldBe(shown + "_walk");
        }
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

    /// <summary>What has been picked is held up over the head once the farmer has stood up with it.</summary>
    [Test]
    public void APickingIsHeldUpOverTheHead()
    {
        Sprite2D prize = actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.ZIndex == 21 && sprite.Scale == new Vector2(0.5f, 0.5f));
        ActorStatus picking = new() { Act = PlayerAct.Gathering, Prize = "parsnip", Seconds = 0.5f };

        Step(picking, Vector2.Zero, 0.01f);
        actor.Animation.ShouldBe("pickup");
        prize.Visible.ShouldBeFalse();

        Step(picking with { Seconds = 0.2f }, Vector2.Zero, 0.3f);
        prize.Visible.ShouldBeTrue();
    }

    /// <summary>A wave is given facing the viewer, whichever way the figure was turned.</summary>
    [Test]
    public void AWaveFacesTheViewer()
    {
        actor.Pose(Vector2.Zero, Direction.Left, "", "", 1);
        Step(new ActorStatus { Gesture = "wave" }, Vector2.Zero, 0.05f);

        actor.Animation.ShouldBe("wave");
        Body().RegionRect.Position.Y.ShouldBe((int)Direction.Down * 32);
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
        => actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.RegionEnabled && sprite.Texture is ImageTexture && sprite.RegionRect.Size == new Vector2(CharacterStrip.CellWidth, 32));

    private void Step(ActorStatus status, Vector2 at, float delta)
    {
        actor.Pose(at, Direction.Down, "", "", 1);
        actor.Animate(status, 0, delta);
    }
}
