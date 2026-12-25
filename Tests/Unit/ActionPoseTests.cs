namespace Markwardt.TownSim;

/// <summary>Tests of what a character does with their hands: the key poses of strokes and gestures, and how the things they hold are drawn in each view.</summary>
internal sealed class ActionPoseTests(Node testScene) : TestClass(testScene)
{
    private readonly PoseBook book = new();
    private readonly CharacterPainter painter = new();
    private readonly Appearance appearance = new();

    /// <summary>Seen from behind, a pose that has another one for that view is painted as that one altogether: its arms, what it carries and its prop, and where its hand is.</summary>
    [Test]
    public void TheBackViewPaintsItsOwnPose()
    {
        Pose behind = new() { HandR = new Vec3(2f, -4f, 1f), HandL = new Vec3(2f, -4f, -1f) };
        Pose pose = new() { HandR = new Vec3(0.5f, 9f, 2f), ArmOver = true, Prop = Prop.Mug, FromBehind = behind };
        Figure figure = Figured(appearance);
        FigureFrame painted = figure.Draw(pose, Facing.Back);
        FigureFrame wanted = figure.Draw(behind, Facing.Back);

        painted.Image.Pixels.ShouldBe(wanted.Image.Pixels);
        (painted.HandX, painted.HandY).ShouldBe((wanted.HandX, wanted.HandY));
    }

    /// <summary>A hoe, an axe and a pickaxe go up over the head and come down with both hands together on the shaft, low before the body, which is at its lowest as the blow lands. Seen from behind the tool is beyond the body from the moment it comes down.</summary>
    [Test]
    public void AHeavyStrokeLandsLowWithBothHandsOnTheShaft()
    {
        foreach (string name in (string[])["hoe", "axe", "pickaxe"])
        {
            IReadOnlyList<Pose> frames = book.Frames(name)!;
            Pose struck = frames[3];

            frames[1].HandR.U.ShouldBeGreaterThan(8f, name);
            frames[1].ArmOver.ShouldBeTrue(name);
            struck.HandR.U.ShouldBeLessThan(-5f, name);
            struck.HandL.U.ShouldBeLessThan(-5f, name);
            MathF.Abs(struck.HandR.S - struck.HandL.S).ShouldBeLessThanOrEqualTo(1.5f, name);
            struck.HandR.F.ShouldBe(struck.HandL.F, name);
            struck.Crouch.ShouldBe(frames.Max(pose => pose.Crouch), name);
            frames.Skip(2).ShouldAllBe(pose => pose.FromBehind!.ToolBehind, name);
        }
    }

    /// <summary>The head of a tool is fixed on its shaft: however the shaft is turned, the bit of a hoe and the blade of an axe stand out to the same side of it, and never change sides between two frames of a stroke.</summary>
    [Test]
    public void AToolsHeadKeepsToItsSideOfTheShaft()
    {
        ToolPainter tools = new();
        Scene scene = Scened(appearance, new Pose(), Facing.Side);
        (float X, float Y) grip = (8f, 12f);

        foreach (string tool in (string[])["hoe", "axe"])
        {
            for (int turn = 0; turn < 12; turn++)
            {
                float angle = turn * MathF.PI / 6f;
                (float x, float y) = (MathF.Cos(angle), MathF.Sin(angle));
                Pixmap cell = new(tools.CellWidth, tools.CellHeight);
                tools.Paint(scene, tool, grip, (x, y), 1f, null, cell);

                Aside(cell, (grip.X + tools.Margin, grip.Y + tools.Margin), (-y, x)).ShouldBeGreaterThan(0.2f, $"{tool} turned {turn * 30} degrees");
            }
        }
    }

    /// <summary>A sword and a club are cut down across the body, from over the right shoulder to past the left hip, in every view: the hands cross from one side to the other seen from the front and from behind, the blade shows its length to the viewer on the way, and in profile the hands stay out ahead.</summary>
    [Test]
    public void ACutCrossesTheBody()
    {
        foreach (string name in (string[])["slash", "hammer"])
        {
            IReadOnlyList<Pose> frames = book.Frames(name)!;

            frames[2].HandR.S.ShouldBeGreaterThan(0f, name);
            frames[^1].HandR.S.ShouldBeLessThan(-3f, name);
            frames[2].FromBehind!.HandR.S.ShouldBeGreaterThan(0f, name);
            frames[^1].FromBehind!.HandR.S.ShouldBeLessThan(-3f, name);
            frames.Skip(2).ShouldAllBe(pose => pose.FrontTool != null && pose.ProfileR!.Value.F >= 4f, name);
            frames.ShouldAllBe(pose => pose.Eyes == EyeState.Open, name);
        }
    }

    /// <summary>A spear is drawn back behind the hip and driven out in a lunge: the body goes from leaning back to well forward over a long front step, and stays out there to the end.</summary>
    [Test]
    public void AThrustDrawsBackAndLunges()
    {
        IReadOnlyList<Pose> frames = book.Frames("thrust")!;

        frames[0].ProfileR!.Value.F.ShouldBeLessThan(0f);
        frames[0].Lean.ShouldBeLessThan(0f);
        frames[2].ProfileR!.Value.F.ShouldBeGreaterThan(5f);
        frames[2].Lean.ShouldBeGreaterThanOrEqualTo(3f);
        frames[2].ProfileFootL!.Value.F.ShouldBeGreaterThan(frames[0].ProfileFootL!.Value.F + 2f);
        frames[^1].ProfileR!.Value.F.ShouldBeGreaterThan(4f);
        frames[^1].Lean.ShouldBeGreaterThan(2f);
    }

    /// <summary>A rod held out over the water shows most of its length to a viewer it points at, rather than a stub: once the cast is thrown, and all through the wait and the reel.</summary>
    [Test]
    public void TheRodShowsItsLengthFacingTheViewer()
    {
        IReadOnlyList<Pose> held = [.. book.Frames("cast")!.Skip(2), .. book.Frames("wait")!, .. book.Frames("reel")!];

        held.ShouldAllBe(pose => pose.Extend >= 0.8f && pose.FrontTool != null && pose.FrontTool.Value.S > 0.5f);

        CharacterStrip wait = painter.Paint(appearance, "wait", null, "rod");
        ToolPainter tools = new();
        int first = (int)Direction.Down * tools.CellHeight;
        int[] columns = [.. Enumerable.Range(0, tools.CellWidth).Where(x => Enumerable.Range(0, tools.CellHeight).Any(y => wait.Tools![((((first + y) * wait.Frames * tools.CellWidth) + x) * 4) + 3] != 0))];

        (columns[^1] - columns[0]).ShouldBeGreaterThanOrEqualTo(9);
    }

    /// <summary>Food is shown held out beside the body, then bitten at the mouth, where the hand brings it up behind the cheek rather than over the face, and once it is eaten the hands are empty.</summary>
    [Test]
    public void FoodIsShownAndThenBittenAtTheMouth()
    {
        CharacterStrip eat = painter.Paint(appearance, "eat");
        FrameAnchors[] front = [.. eat.Anchors.Skip((int)Direction.Down * eat.Frames).Take(eat.Frames)];
        Rig rig = Rig.For(appearance);
        int mouth = rig.HeadTop + rig.MouthRow;

        front[0].ToolVisible.ShouldBeTrue();
        front[0].ToolBehind.ShouldBeFalse();
        front[0].HandY.ShouldBeGreaterThan(front[1].HandY + 2);

        foreach (int bite in (int[])[1, 3])
        {
            front[bite].ToolVisible.ShouldBeTrue();
            front[bite].ToolBehind.ShouldBeTrue();
            Math.Abs(front[bite].HandY - mouth).ShouldBeLessThanOrEqualTo(2, $"frame {bite}");
        }

        front.Skip(4).ShouldAllBe(anchor => !anchor.ToolVisible);
    }

    /// <summary>A tankard is small in the hand, and tipped up to drink it covers the mouth and chin but none of the face from the eyes up.</summary>
    [Test]
    public void ATippedTankardLeavesTheEyesClear()
    {
        IReadOnlyList<Pose> frames = book.Frames("drink")!;
        Figure figure = Figured(appearance);

        foreach (Pose pose in frames.Where(pose => pose.Phase > 0f).Distinct())
        {
            Scene scene = Scened(appearance, pose, Facing.Front);
            (int X, int Y)[] tankard = Changed(figure.Draw(pose, Facing.Front), figure.Draw(pose with { Prop = Prop.None }, Facing.Front));

            tankard.ShouldNotBeEmpty();
            tankard.Min(at => at.Y).ShouldBeGreaterThan(scene.HeadY + scene.Rig.EyeRow, $"phase {pose.Phase}");
        }

        Changed(figure.Draw(frames[0], Facing.Front), figure.Draw(frames[0] with { Prop = Prop.None }, Facing.Front)).Length.ShouldBeInRange(10, 42);
        frames.ShouldAllBe(pose => pose.HandL.U <= -4.5f && MathF.Abs(pose.HandL.S) <= 0.6f);
    }

    /// <summary>A drawn bow is held level before the belly of an archer facing the viewer, below the face, and stands upright past the shoulder of one seen from behind, where the string comes back no further than the body's edge.</summary>
    [Test]
    public void TheBowIsHeldBeforeTheBellyAndUprightFromBehind()
    {
        Pose drawn = book.Frames("bow")![1];
        Pose bare = drawn with { Prop = Prop.None, FromBehind = drawn.FromBehind! with { Prop = Prop.None } };
        Figure figure = Figured(appearance);
        Scene scene = Scened(appearance, drawn, Facing.Front);

        (int X, int Y)[] front = Changed(figure.Draw(drawn, Facing.Front), figure.Draw(bare, Facing.Front));
        front.Min(at => at.Y).ShouldBeGreaterThan(scene.HeadY + scene.Rig.MouthRow);
        (front.Max(at => at.X) - front.Min(at => at.X)).ShouldBeGreaterThanOrEqualTo(8);

        (int X, int Y)[] back = Changed(figure.Draw(drawn, Facing.Back), figure.Draw(bare, Facing.Back));
        back.Min(at => at.X).ShouldBeGreaterThanOrEqualTo(11);
        (back.Max(at => at.Y) - back.Min(at => at.Y)).ShouldBeGreaterThanOrEqualTo(10);
    }

    /// <summary>Seen from behind, the arms of someone sitting hang beside the body as they do standing, rather than flaring out at the hips, and the forearms of a diner at rest lie on the table before the body, so that only the elbows stand out a little past it.</summary>
    [Test]
    public void ASittersArmsHangFromBehind()
    {
        int standing = Widest(painter.Paint(appearance, "idle"), Direction.Up, 0);
        CharacterStrip sit = painter.Paint(appearance, "sit");
        CharacterStrip dine = painter.Paint(appearance, "dine");

        Enumerable.Range(0, sit.Frames).ShouldAllBe(frame => Widest(sit, Direction.Up, frame) <= standing);
        ((int[])[0, 4, 5]).ShouldAllBe(frame => Widest(dine, Direction.Up, frame) <= standing + 2);
    }

    /// <summary>Using something reaches out and down with it as the body bows after it, and from behind the reaching hand is before the body, which hides it.</summary>
    [Test]
    public void UsingReachesOutAndBowsAfterIt()
    {
        IReadOnlyList<Pose> frames = book.Frames("use")!;

        frames[1].ProfileR!.Value.F.ShouldBeGreaterThan(frames[0].ProfileR!.Value.F + 4f);
        frames[1].Lean.ShouldBeGreaterThan(frames[0].Lean);
        frames[1].Crouch.ShouldBeGreaterThan(frames[0].Crouch);
        frames.Skip(1).ShouldAllBe(pose => pose.FromBehind!.HandR.S < 0f);
        frames.ShouldAllBe(pose => pose.Ahead);
    }

    /// <summary>In profile a gift is held out further frame by frame, to end at arm's length.</summary>
    [Test]
    public void AGiftIsHeldOutFurtherFrameByFrame()
    {
        float[] reach = [.. book.Frames("gift")!.Select(pose => pose.ProfileR!.Value.F)];

        reach.ShouldBe(reach.Order());
        reach.Distinct().Count().ShouldBe(reach.Length);
        reach[^1].ShouldBeGreaterThanOrEqualTo(5f);
    }

    /// <summary>A cheer draws the fists in on bent knees and throws the arms up wide with a hop, twice over.</summary>
    [Test]
    public void ACheerDrawsTheFistsInAndThrowsThemUp()
    {
        IReadOnlyList<Pose> frames = book.Frames("cheer")!;

        foreach (int gathered in (int[])[0, 2])
        {
            Pose thrown = frames[gathered + 1];

            thrown.HandR.U.ShouldBeGreaterThan(frames[gathered].HandR.U + 3f);
            thrown.HandL.U.ShouldBe(thrown.HandR.U);
            thrown.FootR.U.ShouldBeGreaterThan(0f);
            thrown.FootL.U.ShouldBeGreaterThan(0f);
            frames[gathered].Crouch.ShouldBeGreaterThan(thrown.Crouch);
        }
    }

    /// <summary>A warning waves both arms over the head, which in profile would lie over the face: there they flail ahead of the chest by turns instead, and nothing of them covers the eyes or the mouth's own row, where it opens: an arm held out level under the chin only lays its line along the lower lip.</summary>
    [Test]
    public void AWarningLeavesTheFaceClearInProfile()
    {
        IReadOnlyList<Pose> frames = book.Frames("alarm")!;
        Vec3 hung = new(0f, -5f, 0.5f);

        foreach (Appearance look in (Appearance[])[appearance, appearance with { Body = BodyType.Feminine }, appearance with { Child = true }])
        {
            Figure figure = Figured(look);

            foreach (Pose pose in frames)
            {
                Scene scene = Scened(look, pose, Facing.Side);
                Pose rest = pose with { HandR = hung, HandL = hung, ProfileR = null, ProfileL = null, ArmOver = false };
                FigureFrame waved = figure.Draw(pose, Facing.Side);
                FigureFrame still = figure.Draw(rest, Facing.Side);
                (int X, int Y)[] lips = Changed(still, figure.Draw(rest with { Mouth = MouthState.Closed }, Facing.Side));
                (int X, int Y)[] covered = Changed(waved, still);
                int eyes = scene.HeadY + scene.Rig.EyeRow;
                int mouth = scene.HeadY + scene.Rig.MouthRow;

                lips.ShouldContain(at => at.Y == mouth);
                covered.Intersect(lips.Where(at => at.Y == mouth)).ShouldBeEmpty();
                // The line round the face is not the face: it softens where the far hand shows past it.
                covered.Where(at => at.Y >= eyes && at.Y < mouth).ShouldAllBe(at => still.Image.Get(at.X + CharacterStrip.Margin, at.Y).IsClear || still.Image.Get(at.X + CharacterStrip.Margin + 1, at.Y).IsClear);
            }
        }

        (frames[0].ProfileR!.Value.U > frames[0].ProfileL!.Value.U).ShouldNotBe(frames[1].ProfileR!.Value.U > frames[1].ProfileL!.Value.U);
    }

    /// <summary>Under a cardigan or a coat the torso seen from the side or from behind is the garment's own from its first row down, so a lean that carries the head forward or an arm that reaches shows none of the top worn underneath along the shoulders. From the front the top still shows in the opening.</summary>
    [Test]
    public void ASleevedGarmentCoversTheTopFromTheSideAndBehind()
    {
        TopPainter tops = new();
        Pose reaching = new() { Lean = 2f, HandR = new Vec3(5f, 0f) };
        Appearance cardigan = Wearing(Overwear.Cardigan);

        foreach (Appearance look in (Appearance[])[cardigan, Wearing(Overwear.Coat), cardigan with { Child = true }])
        {
            Palette palette = new(look, null);
            palette.Top.Mid.ShouldNotBe(palette.Over.Mid);
            Shows(tops.Torso(Scened(look, reaching, Facing.Side)), palette.Top).ShouldBeFalse();
            Shows(tops.Torso(Scened(look, reaching, Facing.Back)), palette.Top).ShouldBeFalse();
            Shows(tops.Torso(Scened(look, reaching, Facing.Front)), palette.Top).ShouldBeTrue();
        }

        Shows(tops.Torso(Scened(appearance, reaching, Facing.Side)), new Palette(appearance, null).Top).ShouldBeTrue();
    }

    // Whether a layer has anything in a cloth's base tone, the tone a torso is filled with.
    private bool Shows(Layer layer, Ramp cloth)
    {
        Pixmap cell = new(CharacterStrip.CellWidth, 32);
        layer.Commit(cell, null, false, false);

        return Enumerable.Range(0, cell.Height).Any(y => Enumerable.Range(0, cell.Width).Any(x => cell.Get(x, y) == cloth.Mid));
    }

    private Figure Figured(Appearance look)
        => new(null, look, new HeadBook(), new FacePainter(), new HairPainter(), new TopPainter(), new LegPainter(), new ArmPainter(new TopPainter()), new DetailPainter());

    private Scene Scened(Appearance look, Pose pose, Facing view)
        => new(look, Rig.For(look), new Palette(look, null), pose, view, new HeadBook());

    private Appearance Wearing(Overwear over)
    {
        (int outfit, Choices cut) = Wardrobe.Outfits.SelectMany((info, index) => ChoiceCases.Of(info).Select(choice => (Index: index, Cut: choice, info.Wear(choice).Over))).Where(entry => entry.Over == over).Select(entry => (entry.Index, entry.Cut)).First();

        return appearance.Dressed(outfit) with { OutfitChoices = cut };
    }

    // How far the painted pixels lie to one side of a point, on average.
    private float Aside(Pixmap cell, (float X, float Y) from, (float X, float Y) toward)
    {
        List<float> offsets = [];

        for (int y = 0; y < cell.Height; y++)
        {
            for (int x = 0; x < cell.Width; x++)
            {
                if (!cell.Get(x, y).IsClear)
                {
                    offsets.Add(((x + 0.5f - from.X) * toward.X) + ((y + 0.5f - from.Y) * toward.Y));
                }
            }
        }

        return offsets.Count == 0 ? 0f : offsets.Average();
    }

    // The pixels in which two pictures of the same size differ, in the columns of the figure's own cell.
    private (int X, int Y)[] Changed(FigureFrame one, FigureFrame other)
        => [.. Enumerable.Range(0, one.Image.Height).SelectMany(y => Enumerable.Range(0, one.Image.Width).Select(x => (X: x, Y: y))).Where(at => one.Image.Get(at.X, at.Y) != other.Image.Get(at.X, at.Y)).Select(at => (at.X - CharacterStrip.Margin, at.Y))];

    // The most columns any row of a frame spans, as it is drawn with its margins.
    private int Widest(CharacterStrip strip, Direction direction, int frame)
    {
        int width = CharacterStrip.CellWidth;
        int widest = 0;

        for (int y = 0; y < 32; y++)
        {
            int[] painted = [.. Enumerable.Range(0, width).Where(x => strip.Wide[((((((int)direction * 32) + y) * strip.Frames * width) + (frame * width) + x) * 4) + 3] != 0)];
            widest = Math.Max(widest, painted.Length == 0 ? 0 : painted[^1] - painted[0] + 1);
        }

        return widest;
    }
}
