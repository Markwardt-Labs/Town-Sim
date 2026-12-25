namespace Markwardt.TownSim;

/// <summary>Tests how the parts of a standing and walking body meet: that it is as broad from behind as from the front, that in profile the near arm hangs down the middle of the torso with nothing of the far one before the body, and that a single line or shade parts an arm, a sleeve or a chest from what is beside it.</summary>
internal sealed class BodyShapeTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();
    private readonly PoseBook poses = new();
    private readonly HeadBook heads = new();
    private readonly (BodyType Body, bool Child)[] bodies = [(BodyType.Masculine, false), (BodyType.Feminine, false), (BodyType.Masculine, true), (BodyType.Feminine, true)];

    /// <summary>Standing still, the outline from behind is the mirror image of the one from the front on every row of the torso and the arms, on every body and whatever the sleeves, and a bare arm shows as many columns of skin on each row from behind as from the front: two on a grown masculine body below the elbow and one on the slim ones.</summary>
    [Test]
    public void TheBackOfAStandingBodyMirrorsItsFront()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            foreach (string sleeves in (string[])["Default", "None", "Long"])
            {
                Appearance look = Dressed(body, child, "Farmhand", ("Sleeves", sleeves));
                Rig rig = Rig.For(look);
                Ramp skin = new Palette(look).Skin;
                CharacterStrip strip = painter.Paint(look, "idle");
                byte[] front = Cell(strip, Direction.Down, 0);
                byte[] behind = Cell(strip, Direction.Up, 0);

                for (int y = rig.ShoulderY; y <= rig.HipY; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Solid(behind, 15 - x, y).ShouldBe(Solid(front, x, y), $"{Describe(look)} row {y} column {x}");
                    }

                    if (sleeves == "None" && y > rig.ShoulderY)
                    {
                        Tinted(behind, skin, y, 10, 15).ShouldBe(Tinted(front, skin, y, 0, 5), $"{Describe(look)} row {y}");
                        Tinted(behind, skin, y, 0, 5).ShouldBe(Tinted(front, skin, y, 10, 15), $"{Describe(look)} row {y}");
                    }
                }

                if (sleeves == "None")
                {
                    Tinted(behind, skin, rig.HipY - 3, 0, 5).ShouldBe(rig.Slim ? 1 : 2, Describe(look));
                }
            }
        }
    }

    /// <summary>Standing in profile the far arm is behind the body: in every frame of standing still, whatever skin shows below the chest of a body in long sleeves, trousers and boots is the near hand, within the columns of the torso, and none of it is before the body.</summary>
    [Test]
    public void NoSkinShowsBeforeTheBodyAtRestInProfile()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = Dressed(body, child, "Farmhand", ("Sleeves", "Long"));
            Rig rig = Rig.For(look);
            Palette palette = new(look);
            CharacterStrip strip = painter.Paint(look, "idle");

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                Scene scene = new(look, rig, palette, Posed("idle", frame), Facing.Side, heads);
                byte[] cell = Cell(strip, Direction.Right, frame);
                (int left, int width) = scene.TorsoSpan(1);
                int[] skin = Columns(cell, scene.TorsoTop + 2, scene.TorsoTop + scene.TorsoRows + 1, palette.Skin, palette.Skin.Dimmed());

                skin.ShouldNotBeEmpty($"{Describe(look)} frame {frame}");
                skin.Min().ShouldBeGreaterThan(left, $"{Describe(look)} frame {frame}");
                skin.Max().ShouldBeLessThan(left + width, $"{Describe(look)} frame {frame}");
            }
        }
    }

    /// <summary>In profile the bare near arm hangs down the middle of the torso and takes no line there: on every row of it above the hand the pixel behind its skin and the one before it are the top's own cloth, so that the back keeps its column and no line beside the line of the back bands the body in dark stripes.</summary>
    [Test]
    public void TheNearArmLiesOnTheTorsoWithoutALine()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = Dressed(body, child, "Farmhand", ("Sleeves", "None"));
            Rig rig = Rig.For(look);
            Palette palette = new(look);
            byte[] cell = Cell(painter.Paint(look, "idle"), Direction.Right, 0);

            for (int y = rig.ShoulderY + 2; y <= rig.HipY - 3; y++)
            {
                int[] arm = Columns(cell, y, y, palette.Skin);

                arm.Length.ShouldBeInRange(1, 2, $"{Describe(look)} row {y}");
                PixelAt(cell, arm[0] - 1, y).ShouldBe(palette.Top.Mid, $"{Describe(look)} row {y}");
                PixelAt(cell, arm[^1] + 1, y).ShouldBe(palette.Top.Mid, $"{Describe(look)} row {y}");
            }
        }
    }

    /// <summary>In profile each stride of a walk reads as one arm forward and one back, against the legs: when the near foot leads, the near hand is behind the middle of the body and the fist of the far arm shows before the chest, and when it trails, the near hand is before the middle and the far arm is out of sight behind the body, as it is while the feet pass.</summary>
    [Test]
    public void AStrideInProfileSwingsTheArmsAgainstTheLegs()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = Dressed(body, child, "Farmhand", ("Sleeves", "Long"));
            Rig rig = Rig.For(look);
            Palette palette = new(look);
            CharacterStrip strip = painter.Paint(look, "walk");
            List<int> leads = [];

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                Scene scene = new(look, rig, palette, Posed("walk", frame), Facing.Side, heads);
                byte[] cell = Cell(strip, Direction.Right, frame);
                (int left, int width) = scene.TorsoSpan(1);
                float middle = left + ((width - 1) / 2f);
                int belt = scene.TorsoTop + scene.TorsoRows + 1;
                int[] hand = Columns(cell, scene.TorsoTop + 2, belt, palette.Skin.Mid);
                int[] fist = Columns(cell, scene.TorsoTop + 2, belt, palette.Skin.Dimmed().Dark);
                int[] near = Columns(cell, rig.FootY - 3, rig.FootY, palette.Shoe.Light);
                int[] far = Columns(cell, rig.FootY - 3, rig.FootY, palette.Shoe.Dimmed().Light);
                int lead = far.Length == 0 || Math.Abs(near.Max() - far.Max()) < 3 ? 0 : Math.Sign(near.Max() - far.Max());

                hand.ShouldNotBeEmpty($"{Describe(look)} frame {frame}");
                leads.Add(lead);

                if (lead > 0)
                {
                    hand.Average().ShouldBeLessThan(middle, $"{Describe(look)} frame {frame}");
                    fist.ShouldNotBeEmpty($"{Describe(look)} frame {frame}");
                    fist.Min().ShouldBeGreaterThanOrEqualTo(left + width, $"{Describe(look)} frame {frame}");
                }
                else
                {
                    fist.ShouldBeEmpty($"{Describe(look)} frame {frame}");
                    hand.Average().ShouldBeGreaterThan(lead < 0 ? middle : left, $"{Describe(look)} frame {frame}");
                }
            }

            string.Join(" ", leads.Order()).ShouldBe("-1 0 0 1", Describe(look));
        }
    }

    /// <summary>From the front and from behind, both columns of a broad arm in a long sleeve are the sleeve's one tone below the elbow: cloth shaded on the side toward the body is as dark as a line, and beside the line between arm and body it makes a band two pixels broad. Bare skin keeps the shade there, which is gentle.</summary>
    [Test]
    public void ASleeveIsNotShadedBesideTheBody()
    {
        Appearance sleeved = Dressed(BodyType.Masculine, false, "Farmhand", ("Sleeves", "Long"));
        Appearance bare = Dressed(BodyType.Masculine, false, "Farmhand", ("Sleeves", "None"));
        Rig rig = Rig.For(sleeved);
        Ramp cloth = new Palette(sleeved).Top;
        Ramp skin = new Palette(bare).Skin;

        foreach (Direction direction in new[] { Direction.Down, Direction.Up })
        {
            byte[] covered = Cell(painter.Paint(sleeved, "idle"), direction, 0);
            byte[] shown = Cell(painter.Paint(bare, "idle"), direction, 0);

            for (int y = rig.ShoulderY + 4; y <= rig.HipY - 3; y++)
            {
                (int left, int right) = Extent(covered, y);

                foreach ((int outer, int inner) in new[] { (left + 1, left + 2), (right - 1, right - 2) })
                {
                    PixelAt(covered, outer, y).ShouldBe(cloth.Mid, $"{direction} row {y}");
                    PixelAt(covered, inner, y).ShouldBe(cloth.Mid, $"{direction} row {y}");
                    PixelAt(shown, outer, y).ShouldBe(skin.Mid, $"{direction} row {y}");
                    PixelAt(shown, inner, y).ShouldBe(skin.Dark, $"{direction} row {y}");
                }
            }
        }
    }

    /// <summary>In profile a bust is the chest standing a column forward with its front lit: the frontmost pixel of its upper row is the cloth's light tone, and nothing of the chest before the arm is darker than the cloth itself, since a shade on two rows this small is a black block.</summary>
    [Test]
    public void TheBustIsLitInProfile()
    {
        Appearance look = Dressed(BodyType.Feminine, false, "Farmhand", ("Sleeves", "None"));
        Rig rig = Rig.For(look);
        Palette palette = new(look);
        byte[] cell = Cell(painter.Paint(look, "idle"), Direction.Right, 0);
        int waist = Extent(cell, rig.ShoulderY + 5).Right;

        foreach (int y in new[] { rig.ShoulderY + 2, rig.ShoulderY + 3 })
        {
            int front = Extent(cell, y).Right;

            front.ShouldBe(waist + 1, $"row {y}");

            for (int x = Columns(cell, y, y, palette.Skin)[^1] + 1; x < front; x++)
            {
                PixelAt(cell, x, y).ShouldBe(y == rig.ShoulderY + 2 && x == front - 1 ? palette.Top.Light : palette.Top.Mid, $"row {y} column {x}");
            }
        }
    }

    /// <summary>A child's arms are a column wide like a grown feminine body's, but its feet are as broad as a grown masculine body's, a column past the leg on each side from the front: feet as narrow as the leg are lost under a child's crouch.</summary>
    [Test]
    public void AChildHasSlimArmsAndBroadFeet()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = Dressed(body, child, "Farmhand");
            Rig rig = Rig.For(look);
            byte[] cell = Cell(painter.Paint(look, "idle"), Direction.Down, 0);
            (int left, int right) = Extent(cell, rig.FootY);
            (int shinLeft, int shinRight) = Extent(cell, rig.FootY - 3);

            rig.Slim.ShouldBe(body == BodyType.Feminine || child, Describe(look));
            (shinLeft - left, right - shinRight).ShouldBe(rig.Slim && !child ? (0, 0) : (1, 1), Describe(look));
        }
    }

    /// <summary>A cloak hangs from the shoulders over the arms at the sides, so from behind it covers the bare arms it falls over, and a poncho goes round the near arm in profile too. Seen from the front the arms lie over both.</summary>
    [Test]
    public void ADrapedGarmentCoversTheArmsItHangsOver()
    {
        foreach ((BodyType body, bool child) in bodies)
        {
            foreach ((string layer, Direction hidden) in new[] { ("Cloak", Direction.Up), ("Cape", Direction.Up), ("Shawl", Direction.Up), ("Poncho", Direction.Up), ("Poncho", Direction.Right), ("Shawl", Direction.Right) })
            {
                Appearance look = Dressed(body, child, "Tunic", ("Layer", layer), ("Sleeves", "None"));
                Rig rig = Rig.For(look);
                Palette palette = new(look);
                Ramp skin = palette.Skin;
                CharacterStrip strip = painter.Paint(look, "idle");
                (int left, int width) = new Scene(look, rig, palette, Posed("idle", 0), Facing.Side, heads).TorsoSpan(1);
                // In profile the collar leaves skin to see at the front of the chest, which is no arm.
                int reach = hidden == Direction.Right ? left + width - 2 : 15;

                Columns(Cell(strip, hidden, 0), rig.ShoulderY + 1, rig.ShoulderY + 2, skin).Where(x => x <= reach).ShouldBeEmpty($"{Describe(look)} {hidden}");
                Columns(Cell(strip, Direction.Down, 0), rig.ShoulderY + 1, rig.ShoulderY + 2, skin).Where(x => x is < 6 or > 9).ShouldNotBeEmpty(Describe(look));
            }
        }
    }

    private Pose Posed(string animation, int frame)
    {
        IReadOnlyList<Pose> frames = poses.Frames(animation)!;

        return frames[Math.Min(frame, frames.Count - 1)];
    }

    private string Describe(Appearance look)
        => $"{look.Body}{(look.Child ? " child" : "")} {Wardrobe.Outfits[look.Outfit].Name} [{ChoiceCases.Name(Wardrobe.Outfits[look.Outfit], look.OutfitChoices)}]";

    private Appearance Dressed(BodyType body, bool child, string outfit, params (string Axis, string Option)[] picks)
    {
        int index = Wardrobe.Outfits.ToList().FindIndex(info => info.Name == outfit);
        OutfitInfo info = Wardrobe.Outfits[index];
        Choices choices = picks.Aggregate(Choices.Usual, (made, pick) => made.With(info.AxisOf(pick.Axis), info.Axes[info.AxisOf(pick.Axis)].Options.ToList().FindIndex(option => option.Name == pick.Option)));

        return new Appearance { Body = body, Child = child, Hair = 0, Outfit = index, OutfitChoices = choices };
    }

    private bool Solid(byte[] cell, int x, int y)
        => cell[(((y * 16) + x) * 4) + 3] != 0;

    private (int Left, int Right) Extent(byte[] cell, int row)
    {
        int[] xs = [.. Enumerable.Range(0, 16).Where(x => Solid(cell, x, row))];

        return (xs[0], xs[^1]);
    }

    private int Tinted(byte[] cell, Ramp ramp, int row, int from, int to)
        => Columns(cell, row, row, ramp).Count(x => x >= from && x <= to);

    private int[] Columns(byte[] cell, int top, int bottom, params Ramp[] ramps)
        => Columns(cell, top, bottom, [.. ramps.SelectMany(ramp => new[] { ramp.Light, ramp.Mid, ramp.Dark })]);

    private int[] Columns(byte[] cell, int top, int bottom, params Rgba[] colors)
        => [.. Enumerable.Range(top, bottom - top + 1).SelectMany(y => Enumerable.Range(0, 16).Where(x => colors.Contains(PixelAt(cell, x, y))))];

    private Rgba PixelAt(byte[] cell, int x, int y)
    {
        int i = ((y * 16) + x) * 4;

        return new Rgba(cell[i], cell[i + 1], cell[i + 2], cell[i + 3]);
    }

    private byte[] Cell(CharacterStrip strip, Direction direction, int frame)
    {
        byte[] cell = new byte[16 * 32 * 4];

        for (int y = 0; y < 32; y++)
        {
            Array.Copy(strip.Pixels, (((((int)direction * 32) + y) * strip.Frames * 16) + (frame * 16)) * 4, cell, y * 16 * 4, 16 * 4);
        }

        return cell;
    }
}
