namespace Markwardt.TownSim;

/// <summary>Tests of how the finished figure holds together when it moves: what follows the head, how far each leg strides, and where cloth ends from one view and one frame to the next.</summary>
internal sealed class MotionTests(Node testScene) : TestClass(testScene)
{
    private readonly PoseBook poses = new();
    private readonly HeadBook heads = new();
    private readonly TopPainter tops = new();
    private readonly LegPainter legs = new();
    private readonly OverPainter overs = new();
    private readonly HairPainter hair = new();
    private readonly AnimationTable table = new();
    private readonly (BodyType Body, bool Child)[] bodies = [(BodyType.Masculine, false), (BodyType.Feminine, false), (BodyType.Masculine, true), (BodyType.Feminine, true)];
    private readonly Facing[] views = [Facing.Front, Facing.Side, Facing.Back];
    private readonly int dress = 11;
    private readonly string[] bent = ["idle", "hoe", "water", "thrust", "bash", "dodge", "hurt", "use", "sit", "ride", "soak", "fall"];

    /// <summary>A head that leans in profile takes all of its hair with it, moved as one piece: none of it is held back at the edge of the figure's own columns, which squashed big hair flat behind a head thrown back.</summary>
    [Test]
    public void ALeaningHeadTakesItsHairWithIt()
    {
        Pose upright = poses.Frames("idle")![0];

        foreach ((BodyType body, bool child) in ((BodyType, bool)[])[(BodyType.Masculine, false), (BodyType.Feminine, true)])
        {
            for (int style = 1; style < Wardrobe.Hairs.Count; style++)
            {
                foreach (Choices choices in ChoiceCases.Of(Wardrobe.Hairs[style]))
                {
                    Appearance look = new Appearance() with { Body = body, Child = child, Hair = style, HairChoices = choices };
                    Scene rest = Standing(look, upright, Facing.Side);
                    Layer? still = hair.Over(rest);

                    foreach (float lean in (float[])[-2f, 2f])
                    {
                        Scene leant = Standing(look, upright with { ProfileLean = lean }, Facing.Side);
                        Layer? moved = hair.Over(leant);
                        int across = leant.HeadX - rest.HeadX;
                        int down = leant.HeadY - rest.HeadY;
                        string what = $"{body}{(child ? " child" : "")} {Wardrobe.Hairs[style].Name} [{ChoiceCases.Name(Wardrobe.Hairs[style], choices)}] lean {lean}";

                        across.ShouldBe((int)lean, what);

                        for (int y = 0; y < 32; y++)
                        {
                            for (int x = -CharacterStrip.Margin; x < 16 + CharacterStrip.Margin; x++)
                            {
                                (moved?.Has(x + across, y + down) ?? false).ShouldBe(still?.Has(x, y) ?? false, $"{what} at {x},{y}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>In profile each foot comes down where the other did half a cycle before, in every gait and on every body, so that neither leg strides further than the other. The far hip stands two pixels ahead of the near one, which a gait's legs make up for.</summary>
    [Test]
    public void EveryGaitStridesAsFarOnEitherLeg()
    {
        foreach (AnimationInfo info in table.All.Where(info => info.Name is "walk" or "run" or "sprint" || info.Name.EndsWith("_walk", StringComparison.Ordinal) || info.Name.EndsWith("_run", StringComparison.Ordinal) || info.Name.EndsWith("_sprint", StringComparison.Ordinal)))
        {
            IReadOnlyList<Pose> frames = poses.Frames(info.Name)!;
            int half = frames.Count / 2;

            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child };

                for (int frame = 0; frame < half; frame++)
                {
                    Scene one = Standing(look, frames[frame], Facing.Side);
                    Scene other = Standing(look, frames[frame + half], Facing.Side);
                    string what = $"{info.Name} {body}{(child ? " child" : "")} frame {frame}";

                    foreach (bool right in (bool[])[true, false])
                    {
                        (float footX, float footY) = legs.Points(one, right).Foot;
                        (float otherX, float otherY) = legs.Points(other, !right).Foot;

                        footX.ShouldBe(otherX, 0.01f, what);
                        footY.ShouldBe(otherY, 0.01f, what);
                    }
                }
            }
        }
    }

    /// <summary>Seen from behind, hair that sways in a movement that repeats sways as far to one side as to the other, and hangs straight in a dodge: what streams back in profile would otherwise hang to one side of the back for the whole of a sprint.</summary>
    [Test]
    public void HairSwaysAsFarEitherWaySeenFromBehind()
    {
        foreach (AnimationInfo info in table.All.Where(info => info.Loops))
        {
            poses.Frames(info.Name)!.Sum(pose => (pose.FromBehind ?? pose).Sway).ShouldBe(0f, info.Name);
        }

        poses.Frames("dodge")!.ShouldAllBe(pose => (pose.FromBehind ?? pose).Sway == 0f);
        poses.Frames("sprint")!.ShouldContain(pose => (pose.FromBehind ?? pose).Sway != 0f);
    }

    /// <summary>Whatever hangs below the hips or from the shoulders ends on the same row from the front, the side and behind, on every body: a coat, a cloak, a tabard, a cardigan, mail and scales, a poncho, a cape (whose corners the front hides) and an apron (which has no back).</summary>
    [Test]
    public void WhatIsWornOverTheTopEndsAtOneHeightFromEverySide()
    {
        foreach (Overwear over in Worn().Select(worn => worn.Wear.Over).Distinct().Where(over => overs.Hang(over) > 0 || over is Overwear.Poncho or Overwear.Cape))
        {
            (int outfit, Choices choices, OutfitVariant _) = Worn().First(worn => worn.Wear.Over == over);

            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };
                int[] ends = [.. views.Select(view => Lowest(overs.Paint(Standing(look, poses.Frames("idle")![0], view))))];
                string what = $"{over} {body}{(child ? " child" : "")}";

                if (over != Overwear.Cape)
                {
                    ends[1].ShouldBe(ends[0], what);
                }

                if (over != Overwear.Apron)
                {
                    ends[2].ShouldBe(ends[1], what);
                }
            }
        }
    }

    /// <summary>What hangs below the hips over the top never ends higher than it does standing, in any frame in which the body is not lifted: a crouch leaves the hem where it was, and so does a lean away from the viewer, which lifts the torso off the hips and used to take the hem of a coat two rows up the legs with it.</summary>
    [Test]
    public void WhatHangsOverTheTopNeverRidesUp()
    {
        foreach (Overwear over in Worn().Select(worn => worn.Wear.Over).Distinct().Where(over => overs.Hang(over) > 0))
        {
            (int outfit, Choices choices, OutfitVariant _) = Worn().First(worn => worn.Wear.Over == over);

            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

                foreach (Facing view in views.Where(view => over != Overwear.Apron || view != Facing.Back))
                {
                    int standing = Lowest(overs.Paint(Standing(look, poses.Frames("idle")![0], view)));

                    foreach (string animation in bent)
                    {
                        foreach (Pose pose in poses.Frames(animation)!)
                        {
                            Scene scene = Standing(look, pose, view);

                            if (scene.Crouch >= 0)
                            {
                                Lowest(overs.Paint(scene)).ShouldBeGreaterThanOrEqualTo(standing, $"{over} {body}{(child ? " child" : "")} {animation} {view}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>A dress and every top that hangs one row below the hips end on the same row from every side on every body, and so does a longer top on the long legs of the masculine body. On shorter legs a tunic, a smock, a long coat and a robe end a row higher in profile, where that row is all that shows of the bottoms between them and tall boots.</summary>
    [Test]
    public void HemsEndAtOneHeightFromEverySide()
    {
        foreach (int top in Worn().Select(worn => worn.Wear.Top).Distinct())
        {
            (int outfit, Choices choices, OutfitVariant _) = Worn().First(worn => worn.Wear.Top == top);

            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

                if (tops.HemRows(look) == 0 || (tops.HemRows(look) > 1 && top != dress && (child || body != BodyType.Masculine)))
                {
                    continue;
                }

                int[] ends = [.. views.Select(view => Lowest(tops.Torso(Standing(look, poses.Frames("idle")![0], view))))];

                ends[1].ShouldBe(ends[0], $"top {top} {body}{(child ? " child" : "")}");
                ends[2].ShouldBe(ends[0], $"top {top} {body}{(child ? " child" : "")}");
            }
        }
    }

    /// <summary>Seated in profile, the skirt of a dress lies over the lap as a skirt does, in the dress's own cloth, and none of it hangs straight down from the hips beside the seat.</summary>
    [Test]
    public void ASeatedDressLiesOverTheLapInProfile()
    {
        (int outfit, Choices choices, OutfitVariant _) = Worn().First(worn => worn.Wear.Top == dress);

        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

            foreach (string animation in (string[])["sit", "dine", "ride"])
            {
                foreach (Pose pose in poses.Frames(animation)!)
                {
                    Scene seated = Standing(look, pose, Facing.Side);
                    string what = $"{animation} {body}{(child ? " child" : "")}";

                    if (seated.Pose.Mode != BodyMode.Sitting)
                    {
                        continue;
                    }

                    Layer torso = tops.Torso(seated);
                    Layer lap = legs.Skirt(seated).ShouldNotBeNull(what);

                    tops.Hanging(seated).ShouldBe(0, what);
                    Lowest(torso).ShouldBeLessThanOrEqualTo(seated.TorsoTop + seated.TorsoRows - 1, what);
                    Lowest(lap).ShouldBeLessThanOrEqualTo(Lowest(torso) + 1, what);
                    lap.At(8, Lowest(lap)).ShouldBe(lap.Register(seated.Palette.Top), what);
                    tops.Hanging(Standing(look, pose, Facing.Front)).ShouldBeGreaterThan(0, what);
                }
            }
        }
    }

    /// <summary>Seated and seen from the front or from behind, with the feet set alike, each leg is the other's mirror image: neither thigh is a pixel broader at the knee, as the one on the right of the picture was, which put a bump on that hip.</summary>
    [Test]
    public void SeatedLegsMirrorEachOther()
    {
        int found = 0;

        foreach (string animation in (string[])["sit", "dine", "ride"])
        {
            foreach (Pose pose in poses.Frames(animation)!)
            {
                foreach ((BodyType body, bool child) in bodies)
                {
                    Appearance look = new Appearance() with { Body = body, Child = child };

                    foreach (Facing view in (Facing[])[Facing.Front, Facing.Back])
                    {
                        Scene scene = Standing(look, pose, view);

                        if (scene.Pose.Mode != BodyMode.Sitting || scene.Pose.FootR.S != scene.Pose.FootL.S || scene.Pose.FootR.U != scene.Pose.FootL.U)
                        {
                            continue;
                        }

                        Layer right = legs.Leg(scene, true, false);
                        Layer left = legs.Leg(scene, false, false);

                        for (int y = 0; y < 32; y++)
                        {
                            for (int x = -CharacterStrip.Margin; x < 16 + CharacterStrip.Margin; x++)
                            {
                                right.Has(x, y).ShouldBe(left.Has(15 - x, y), $"{animation} {body}{(child ? " child" : "")} {view} at {x},{y}");
                            }
                        }

                        found++;
                    }
                }
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    /// <summary>No line is drawn across the first row of a skirt that hangs from a top ending at the waist: down the middle of the body that row is in the skirt's own colours, as it is when the skirt is painted alone. A short skirt has only three rows, and the line took one of them.</summary>
    [Test]
    public void NoLineCrossesASkirtThatHangsFromTheTop()
    {
        CharacterPainter painter = new();
        int found = 0;

        foreach ((int outfit, Choices choices, OutfitVariant wear) in Worn().Where(worn => worn.Wear is { Over: Overwear.None, Waist: Waistwear.None }).DistinctBy(worn => (worn.Wear.Top, worn.Wear.Bottom)))
        {
            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Hair = 0, Outfit = outfit, OutfitChoices = choices };
                CharacterStrip? strip = null;

                foreach ((Facing view, int row) in ((Facing, int)[])[(Facing.Front, 0), (Facing.Back, 3)])
                {
                    Scene scene = Standing(look, poses.Frames("idle")![0], view);

                    if (legs.Skirt(scene) is not { } skirt || !tops.Joined(scene))
                    {
                        continue;
                    }

                    strip ??= painter.Paint(look, "idle");
                    Pixmap alone = new(CharacterStrip.CellWidth, 32);
                    skirt.Commit(alone);
                    int y = scene.HipRow + 1;
                    (int x, int w) = scene.TorsoSpan(scene.TorsoRows - 1);

                    for (int at = x + 2; at <= x + w - 3; at++)
                    {
                        if (skirt.Has(at, y))
                        {
                            int i = ((((row * 32) + y) * strip.Frames * CharacterStrip.CellWidth) + at + CharacterStrip.Margin) * 4;
                            Rgba drawn = new(strip.Wide[i], strip.Wide[i + 1], strip.Wide[i + 2], strip.Wide[i + 3]);

                            drawn.ShouldBe(alone.Get(at + CharacterStrip.Margin, y), $"{Wardrobe.Outfits[outfit].Name} [{ChoiceCases.Name(Wardrobe.Outfits[outfit], choices)}] {body}{(child ? " child" : "")} {view} column {at}");
                            found++;
                        }
                    }
                }
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    /// <summary>A hairstyle cut to a length ends on the row that length ends on, whichever style it is cut from: nothing of the style's own longer hair is left below it, as the tips of long waves were beside the cheeks of the short cut.</summary>
    [Test]
    public void EveryStyleCutToALengthEndsOnTheSameRow()
    {
        Dictionary<(string Length, Facing View), (int Row, string Style)> ends = [];
        Pose pose = poses.Frames("idle")![0];

        for (int style = 0; style < Wardrobe.Hairs.Count; style++)
        {
            HairInfo info = Wardrobe.Hairs[style];

            for (int axis = 0; axis < info.Axes.Count; axis++)
            {
                if (info.Axes[axis].Name != "Length")
                {
                    continue;
                }

                for (int option = 1; option < info.Axes[axis].Options.Count; option++)
                {
                    Choices choices = Choices.Usual.With(axis, option);
                    string length = info.Axes[axis].Options[option].Name;

                    if (!info.Compatible(choices) || length == "Default")
                    {
                        continue;
                    }

                    Appearance look = new Appearance() with { Body = BodyType.Feminine, Hair = style, HairChoices = choices };

                    foreach (Facing view in views)
                    {
                        Scene scene = Standing(look, pose, view);
                        int end = Math.Max(Lowest(hair.Over(scene)), Lowest(hair.Behind(scene)));

                        if (ends.TryGetValue((length, view), out (int Row, string Style) first))
                        {
                            end.ShouldBe(first.Row, $"{info.Name} cut to {length} seen from the {view}, against {first.Style}");
                        }
                        else
                        {
                            ends[(length, view)] = (end, info.Name);
                        }
                    }
                }
            }
        }

        ends.Keys.Select(key => key.Length).ShouldContain("Short");
    }

    /// <summary>What trims a hem stays on the lowest row of the top through every frame of a stroke that crouches, from the front and from behind, rather than going out for the frames in which the crouch takes up some or all of the hem.</summary>
    [Test]
    public void AHemKeepsItsTrimThroughACrouch()
    {
        int found = 0;

        foreach ((int outfit, Choices choices, OutfitVariant wear) in Worn().Where(worn => worn.Wear.Trim is Trimming.Piping or Trimming.Lace).DistinctBy(worn => (worn.Wear.Top, worn.Wear.Trim)))
        {
            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

                if (tops.HemRows(look) == 0)
                {
                    continue;
                }

                foreach (string animation in (string[])["hoe", "axe", "slash", "thrust", "pickup"])
                {
                    foreach (Pose pose in poses.Frames(animation)!)
                    {
                        foreach (Facing view in (Facing[])[Facing.Front, Facing.Back])
                        {
                            Scene scene = Standing(look, pose, view);
                            Layer torso = tops.Torso(scene);
                            int trim = torso.Register(scene.Palette.Trim);
                            int edge = scene.HipRow + tops.Hanging(scene);

                            Enumerable.Range(0, 16).Any(x => torso.At(x, edge) == trim).ShouldBeTrue($"{Wardrobe.Outfits[outfit].Name} {wear.Trim} {body}{(child ? " child" : "")} {animation} {view} crouch {scene.Crouch}");
                            found++;
                        }
                    }
                }
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    /// <summary>Nothing of a top is painted below its own last row, in any frame: the fronts, laces and bands drawn for a grown figure standing do not hang below a child's shorter torso, or below a hem that a crouch or a seat has shortened.</summary>
    [Test]
    public void NothingOfATopHangsBelowItsHem()
    {
        foreach ((int outfit, Choices choices, OutfitVariant wear) in Worn().Where(worn => worn.Wear.Waist == Waistwear.None && worn.Wear.Trim != Trimming.Fringe).DistinctBy(worn => worn.Wear.Top))
        {
            foreach ((BodyType body, bool child) in ((BodyType, bool)[])[(BodyType.Masculine, false), (BodyType.Feminine, false), (BodyType.Masculine, true)])
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

                foreach (string animation in bent)
                {
                    foreach (Pose pose in poses.Frames(animation)!)
                    {
                        foreach (Facing view in views)
                        {
                            Scene scene = Standing(look, pose, view);

                            Lowest(tops.Torso(scene)).ShouldBeLessThanOrEqualTo(Math.Max(scene.TorsoTop + scene.TorsoRows - 1, scene.HipRow + tops.Hanging(scene)), $"top {wear.Top} of {Wardrobe.Outfits[outfit].Name} {body}{(child ? " child" : "")} {animation} {view}");
                        }
                    }
                }
            }
        }
    }

    /// <summary>A top that hangs below the hips is one piece of cloth from the collar to its hem in every frame, from the front and from behind: where a lean away from the viewer lifts the torso off the hips, no row is left open between them for the legs to show through as a band.</summary>
    [Test]
    public void ATopThatHangsIsWholeDownToItsHem()
    {
        int found = 0;

        foreach ((int outfit, Choices choices, OutfitVariant wear) in Worn().DistinctBy(worn => worn.Wear.Top))
        {
            foreach ((BodyType body, bool child) in bodies)
            {
                Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };

                if (tops.HemRows(look) == 0)
                {
                    continue;
                }

                foreach (string animation in bent)
                {
                    foreach (Pose pose in poses.Frames(animation)!)
                    {
                        foreach (Facing view in (Facing[])[Facing.Front, Facing.Back])
                        {
                            Scene scene = Standing(look, pose, view);
                            Layer torso = tops.Torso(scene);

                            for (int y = scene.TorsoTop + 1; y <= Lowest(torso); y++)
                            {
                                (torso.Has(7, y) || torso.Has(8, y)).ShouldBeTrue($"top {wear.Top} of {Wardrobe.Outfits[outfit].Name} {body}{(child ? " child" : "")} {animation} {view} row {y}");
                            }

                            found += scene.HipRow > scene.TorsoTop + scene.TorsoRows - 1 ? 1 : 0;
                        }
                    }
                }
            }
        }

        found.ShouldBeGreaterThan(0);
    }

    /// <summary>The pocket of an apron lies on the apron: on a child's short one it is not the grown cut hanging below the hem.</summary>
    [Test]
    public void AnApronEndsAtItsHem()
    {
        (int outfit, Choices choices, OutfitVariant _) = Worn().First(worn => worn.Wear.Over == Overwear.Apron);

        foreach ((BodyType body, bool child) in bodies)
        {
            Appearance look = new Appearance() with { Body = body, Child = child, Outfit = outfit, OutfitChoices = choices };
            Layer apron = overs.Paint(Standing(look, poses.Frames("idle")![0], Facing.Front)).ShouldNotBeNull();
            int end = Lowest(apron);

            Enumerable.Range(0, 16).Count(x => apron.Has(x, end)).ShouldBeGreaterThanOrEqualTo(6, $"{body}{(child ? " child" : "")}");
        }
    }

    private int Lowest(Layer? layer)
        => layer is null ? -1 : Enumerable.Range(0, 32).LastOrDefault(y => Enumerable.Range(-CharacterStrip.Margin, CharacterStrip.CellWidth).Any(x => layer.Has(x, y)), -1);

    private IEnumerable<(int Outfit, Choices Choices, OutfitVariant Wear)> Worn()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];

            foreach (Choices choices in ChoiceCases.Of(info))
            {
                yield return (outfit, choices, info.Wear(choices));
            }
        }
    }

    private Scene Standing(Appearance look, Pose pose, Facing view)
        => new(look, Rig.For(look), new Palette(look), pose, view, heads);
}
