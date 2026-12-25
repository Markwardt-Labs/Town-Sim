namespace Markwardt.TownSim;

/// <summary>A hat on a character on screen, and the hair under it: the figure drawn is the one whose hair gives way to the hat only while a hat that covers the head is on, and the hat lies on it where the tests of the hats' pictures put it.</summary>
internal sealed class HatWearTests(Node testScene) : TestClass(testScene)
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

    /// <summary>Under a hat that covers the head the figure shown is the one whose hair gives way to it, as far as that hat covers; with no hat, and under one that is worn on the hair, it is the figure as it is.</summary>
    /// <returns>A task for the character's removal.</returns>
    [Test]
    public async Task TheHairGivesWayToAHatThatCoversTheHead()
    {
        Appearance look = Haired();
        ActorSprite actor = Placed(look);

        Shown(actor, null).ShouldBe(Strip(look, "idle"));
        Shown(actor, "flower_crown").ShouldBe(Strip(look, "idle"));
        Shown(actor, "flat_cap").ShouldBe(Strip(look with { HeadCover = HeadCover.Crown }, "idle"));
        Shown(actor, "straw_hat").ShouldBe(Strip(look with { HeadCover = HeadCover.Brow }, "idle"));
        Shown(actor, "warden_hood").ShouldBe(Strip(look with { HeadCover = HeadCover.Whole }, "idle"));
        Shown(actor, null).ShouldBe(Strip(look, "idle"));

        Strip(look with { HeadCover = HeadCover.Brow }, "idle").ShouldNotBe(Strip(look, "idle"));
        await Removed(actor);
    }

    /// <summary>Lying down the hat is off, and the hair is as it is without one.</summary>
    /// <returns>A task for the character's removal.</returns>
    [Test]
    public async Task TheHairIsItselfWhenTheHatIsOff()
    {
        Appearance look = Haired();
        ActorSprite actor = Placed(look);
        actor.Wear("straw_hat");
        actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
        actor.Animate(new ActorStatus { Activity = PlayerActivity.Sleeping }, 0, 0.01f);

        actor.Animation.ShouldBe("sleep");
        Body(actor).Texture.ShouldBe(Strip(look, "sleep"));

        actor.Animate(new ActorStatus(), 0, 0.01f);
        Body(actor).Texture.ShouldBe(Strip(look with { HeadCover = HeadCover.Brow }, actor.Animation));
        await Removed(actor);
    }

    /// <summary>A helmet takes the place of hair and hat alike: under one a hat changes nothing of the figure.</summary>
    /// <returns>A task for the character's removal.</returns>
    [Test]
    public async Task AHelmetLeavesAHatNothingToCover()
    {
        Appearance look = Haired() with { Helmet = 1 };
        ActorSprite actor = Placed(look);

        Shown(actor, "straw_hat").ShouldBe(Strip(look, "idle"));
        await Removed(actor);
    }

    /// <summary>The hat is drawn on the figure where <see cref="HatPictures" /> puts it, so what the tests of the hats' pictures look at is what the game shows.</summary>
    /// <returns>A task for the character's removal.</returns>
    [Test]
    public async Task AHatIsDrawnWhereItsPictureIsJudged()
    {
        Appearance look = Haired();
        ActorSprite actor = Placed(look);
        HatPictures pictures = new();
        screens.Characters.Strip(look with { HeadCover = HeadCover.Brow }, "idle", out CharacterStrip idle);
        actor.Wear("straw_hat");

        foreach (Direction facing in Enum.GetValues<Direction>())
        {
            actor.Pose(Vector2.Zero, facing, "", "", 1);
            actor.Animate(new ActorStatus(), 0, 0.01f);
            Sprite2D body = Body(actor);
            Sprite2D hat = actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.Visible && sprite.RegionEnabled && sprite.RegionRect.Size == new Vector2(16, 20));
            int frame = (int)body.RegionRect.Position.X / CharacterStrip.CellWidth;
            (int x, int y) = pictures.Place(idle.Anchors[((int)facing * idle.Frames) + frame], 0, 0);

            actor.Animation.ShouldBe("idle");
            (hat.Position + hat.Offset - body.Position - body.Offset).ShouldBe(new Vector2(x, y));
        }

        await Removed(actor);
    }

    private Appearance Haired()
        => new() { Hair = Wardrobe.Hairs.ToList().FindIndex(hair => hair.Name == "Afro") };

    private ActorSprite Placed(Appearance look)
    {
        ActorSprite actor = new(screens.Art, screens.Characters, look);
        TestScene.AddChild(actor);
        return actor;
    }

    private async Task Removed(ActorSprite actor)
    {
        actor.QueueFree();
        await TestScene.Frames();
    }

    private Texture2D Shown(ActorSprite actor, string? hat)
    {
        actor.Wear(hat);
        actor.Pose(Vector2.Zero, Direction.Down, "", "", 1);
        actor.Animate(new ActorStatus(), 0, 0.01f);
        return Body(actor).Texture;
    }

    private Texture2D Strip(Appearance look, string animation)
        => screens.Characters.Strip(look, animation, out _);

    private Sprite2D Body(ActorSprite actor)
        => actor.GetChildren().OfType<Sprite2D>().Single(sprite => sprite.RegionEnabled && sprite.Texture is ImageTexture && sprite.RegionRect.Size == new Vector2(CharacterStrip.CellWidth, 32));
}
