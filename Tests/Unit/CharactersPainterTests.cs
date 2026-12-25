namespace Markwardt.TownSim;

/// <summary>Tests that the character painter makes complete, deterministic strips for every animation.</summary>
internal sealed class CharactersPainterTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();
    private readonly Appearance appearance = new();

    /// <summary>Hair that hangs to the shoulders ends on the same row in front, in profile and behind, and the back and sides of anything shorter are never shorter than what hangs in front.</summary>
    [Test]
    public void HairHangsAsLongInEveryView()
    {
        int Lowest(IReadOnlyList<string> rows)
            => rows.Select((row, at) => (row, at)).Where(pair => pair.row.Any(letter => letter != '.')).Select(pair => pair.at).DefaultIfEmpty(-1).Max();

        foreach ((HairArt style, int at) in new HairBook(new HairPieces()).Styles.Select((style, at) => (style, at)).Skip(1))
        {
            int front = Lowest(style.Front);
            int side = Lowest(style.Side);
            int back = Lowest(style.Back);

            if (front >= 10)
            {
                side.ShouldBe(front, Wardrobe.Hairs[at].Name);
                back.ShouldBe(front, Wardrobe.Hairs[at].Name);
            }
            else
            {
                side.ShouldBeGreaterThanOrEqualTo(front);
                back.ShouldBeGreaterThanOrEqualTo(front);
            }
        }
    }

    /// <summary>The front painted alone, which portraits are cut from, is pixel for pixel the first cell of standing still.</summary>
    [Test]
    public void TheFrontAloneIsTheFirstFrameOfStandingStill()
    {
        foreach (Appearance look in new[] { appearance, appearance with { Child = true }, appearance with { Hair = 3, Outfit = 2 } })
        {
            CharacterStrip strip = painter.Paint(look, "idle");
            byte[] front = painter.Front(look);

            for (int row = 0; row < 32; row++)
            {
                front.AsSpan(row * 64, 64).SequenceEqual(strip.Pixels.AsSpan(row * strip.Frames * 64, 64)).ShouldBeTrue($"row {row}");
            }
        }
    }

    /// <summary>Boots and ankle shoes come as far up the leg in profile as they do from the front and the back, so that an outfit's footwear reads the same from every side.</summary>
    [Test]
    public void FootwearRisesAsHighInEveryView()
    {
        int tunic = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Tunic");

        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            foreach (Choices variant in new[] { Choices.Usual, new("11") })
            {
                Appearance look = appearance with { Body = body, Hair = 0, Outfit = tunic, OutfitChoices = variant, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };
                CharacterStrip strip = painter.Paint(look, "idle");
                Rgba shoe = new Palette(look, null).Shoe.Mid;

                int Top(Direction direction)
                    => Enumerable.Range(24, 7).First(y => Enumerable.Range(0, 16).Any(x =>
                    {
                        int at = ((((((int)direction * 32) + y) * strip.Frames * 16) + x) * 4);
                        return new Rgba(strip.Pixels[at], strip.Pixels[at + 1], strip.Pixels[at + 2], strip.Pixels[at + 3]) == shoe;
                    }));

                Top(Direction.Right).ShouldBe(Top(Direction.Down), $"{body} variant {variant} in profile");
                Top(Direction.Up).ShouldBe(Top(Direction.Down), $"{body} variant {variant} from behind");
            }
        }
    }

    /// <summary>Every outfit's footwear is as many rows tall from the front and the back as in profile when standing, and a walk lifts a stepping foot by at most the one row it already does for plain shoes.</summary>
    [Test]
    public void FootwearIsAsTallInEveryViewForEveryOutfit()
    {
        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
            {
                foreach (Choices variant in ChoiceCases.Of(Wardrobe.Outfits[outfit]))
                {
                    Appearance look = appearance with { Body = body, Hair = 0, Outfit = outfit, OutfitChoices = variant, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };
                    string where = $"{body} {Wardrobe.Outfits[outfit].Name} {ChoiceCases.Name(Wardrobe.Outfits[outfit], variant)}";
                    int standing = FootwearRows(look, "idle", Direction.Right, 0);

                    foreach (Direction direction in new[] { Direction.Down, Direction.Up })
                    {
                        FootwearRows(look, "idle", direction, 0).ShouldBe(standing, $"{where} standing {direction}");

                        foreach (string animation in (string[])["idle", "walk"])
                        {
                            CharacterStrip strip = painter.Paint(look, animation);

                            for (int frame = 0; frame < strip.Frames; frame++)
                            {
                                FootwearRows(strip, look, direction, frame).ShouldBeInRange(standing, standing + 1, $"{where} {animation} {direction} {frame}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>The jacket with trousers wears tall boots whose shaft is no longer from the front and the back than in profile.</summary>
    [Test]
    public void TheJacketWithTrousersWearsBootsAsTallInEveryView()
    {
        int jacket = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Jacket");

        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            Appearance look = appearance with { Body = body, Hair = 0, Outfit = jacket, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };

            FootwearRows(look, "idle", Direction.Right, 0).ShouldBe(4);
            FootwearRows(look, "idle", Direction.Down, 0).ShouldBe(4, $"{body} from the front");
            FootwearRows(look, "idle", Direction.Up, 0).ShouldBe(4, $"{body} from behind");
        }
    }

    /// <summary>In profile nothing at the waist or hips, an arm, a hand or a skirt (a scarf may hang), reaches back past the back of the torso, where it would read as a butt sticking out. A cape or a cloak is the one thing that hangs there: a single straight column behind the back.</summary>
    [Test]
    public void NothingSticksOutBehindTheBackInProfile()
    {
        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
            {
                Choices variant = ChoiceCases.Of(Wardrobe.Outfits[outfit]).First(candidate => Wardrobe.Outfits[outfit].Wear(candidate).Neck == Neckwear.None);
                int clear = Wardrobe.Outfits[outfit].Wear(variant).Over is Overwear.Cape or Overwear.Cloak ? 3 : 4;

                Appearance look = appearance with { Body = body, Hair = 0, Outfit = outfit, OutfitChoices = variant, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };

                foreach (string animation in new[] { "idle", "walk" })
                {
                    CharacterStrip strip = painter.Paint(look, animation);

                    for (int frame = 0; frame < strip.Frames; frame++)
                    {
                        for (int y = 19; y <= 24; y++)
                        {
                            for (int x = 0; x < clear; x++)
                            {
                                int at = ((((((int)Direction.Right * 32) + y) * strip.Frames * 16) + (frame * 16) + x) * 4) + 3;
                                strip.Pixels[at].ShouldBe((byte)0, $"{body} {Wardrobe.Outfits[outfit].Name} {animation} {frame} at {x},{y}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>In a walk, run or sprint the body never sinks toward its feet, so no leg is drawn up into the torso, and when it rises a row nothing of it, hair included, is cut off at the top of the cell.</summary>
    [Test]
    public void AGaitNeverSinksTheBodyAndNothingIsCutOffAbove()
    {
        int tunic = Wardrobe.Outfits.ToList().FindIndex(outfit => outfit.Name == "Tunic");

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in (bool[])[false, true])
            {
                for (int style = 0; style < Wardrobe.Hairs.Count; style++)
                {
                    Appearance look = appearance with { Body = body, Child = child, Hair = style, Outfit = tunic };
                    CharacterStrip idle = painter.Paint(look, "idle");

                    int Top(CharacterStrip strip, Direction direction, int frame)
                    {
                        byte[] cell = Cell(strip, (int)direction, frame);

                        return Enumerable.Range(0, 32).First(y => Enumerable.Range(0, 16).Any(x => !PixelAt(cell, x, y).IsClear));
                    }

                    foreach (string animation in (string[])["walk", "run", "sprint"])
                    {
                        CharacterStrip strip = painter.Paint(look, animation);

                        foreach (Direction direction in Enum.GetValues<Direction>())
                        {
                            int stand = idle.Anchors[(int)direction * idle.Frames].HeadY;

                            for (int frame = 0; frame < strip.Frames; frame++)
                            {
                                int rise = stand - strip.Anchors[((int)direction * strip.Frames) + frame].HeadY;
                                string where = $"{body} {child} hair {style} {animation} {direction} {frame}";
                                rise.ShouldBeGreaterThanOrEqualTo(0, where);

                                if (rise > 0 && direction != Direction.Right && direction != Direction.Left)
                                {
                                    Top(strip, direction, frame).ShouldBe(Top(idle, direction, 0) - rise, where);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>No animation reaches the outermost column of its cell, so nothing a pose throws out wide is cut off.</summary>
    [Test]
    public void NoPoseIsCutOffAtTheSides()
    {
        int width = CharacterStrip.CellWidth;

        foreach (AnimationInfo info in painter.Animations)
        {
            CharacterStrip strip = painter.Paint(appearance, info.Name);
            int widest = 0;

            for (int y = 0; y < 128; y++)
            {
                for (int x = 0; x < strip.Frames * width; x++)
                {
                    if (strip.Wide[(((y * strip.Frames * width) + x) * 4) + 3] != 0)
                    {
                        int column = x % width;
                        widest = Math.Max(widest, Math.Max(CharacterStrip.Margin - column, column - (CharacterStrip.Margin + 15)));
                    }
                }
            }

            widest.ShouldBeLessThan(CharacterStrip.Margin, info.Name + " reaches the edge of its cell");
        }
    }

    /// <summary>The catalog has every animation with the frame count, rate and looping it was specified with.</summary>
    [Test]
    public void CatalogMatchesTheSpecification()
    {
        (string Name, int Frames, float Fps, bool Loops)[] expected =
        [
            ("idle", 6, 3f, true), ("walk", 4, 7f, true), ("run", 10, 10f / 0.66f, true), ("sprint", 6, 12f, true), ("carry_idle", 6, 3f, true), ("carry_walk", 4, 7f, true), ("carry_run", 10, 10f / 0.66f, true), ("carry_sprint", 6, 12f, true), ("hoe", 5, 0f, false), ("water", 4, 0f, false), ("axe", 5, 0f, false), ("pickaxe", 5, 0f, false),
            ("slash", 6, 0f, false), ("thrust", 4, 0f, false), ("hammer", 6, 0f, false), ("bow", 4, 0f, false), ("staff", 4, 0f, false), ("crossbow", 4, 0f, false), ("bash", 4, 0f, false), ("dodge", 3, 0f, false), ("guard", 1, 1f, true), ("guard_walk", 4, 7f, true),
            ("charge", 1, 1f, true), ("charge_walk", 4, 7f, true), ("charge_thrust", 1, 1f, true), ("charge_thrust_walk", 4, 7f, true), ("charge_bow", 1, 1f, true), ("charge_bow_walk", 4, 7f, true), ("charge_staff", 1, 1f, true), ("charge_staff_walk", 4, 7f, true), ("charge_crossbow", 1, 1f, true), ("charge_crossbow_walk", 4, 7f, true), ("net", 4, 0f, false),
            ("cast", 4, 0f, false), ("wait", 2, 2f, true), ("reel", 4, 8f, true), ("catch", 3, 0f, false), ("eat", 7, 0f, false), ("use", 3, 0f, false),
            ("pickup", 4, 0f, false), ("play", 4, 6f, true), ("gift", 3, 0f, false), ("hurt", 2, 0f, false), ("down", 2, 2f, true), ("fall", 3, 0f, false), ("pan", 4, 8f, true), ("drink", 10, 0f, false), ("laugh", 2, 6f, true), ("sleep", 2, 1f, true),
            ("swim", 4, 6f, true), ("soak", 2, 1f, true), ("ride", 4, 8f, true), ("wave", 4, 6f, true), ("cheer", 4, 6f, true), ("angel", 4, 5f, true), ("alarm", 4, 8f, true), ("sit", 4, 1.5f, true), ("dine", 6, 3f, true), ("perform", 4, 6f, true), ("roast", 4, 3f, true), ("paint", 4, 3f, true),
        ];

        painter.Animations.Count.ShouldBe(expected.Length);

        foreach ((string name, int frames, float fps, bool loops) in expected)
        {
            AnimationInfo info = painter.Find(name).ShouldNotBeNull();
            info.Frames.ShouldBe(frames);
            info.Loops.ShouldBe(loops);
            info.Fps.ShouldBeGreaterThan(0f);

            if (loops)
            {
                info.Fps.ShouldBe(fps);
            }
        }
    }

    /// <summary>Carrying raises both arms beside the head over the same legs, from the front and behind, and the near arm behind the head in profile.</summary>
    [Test]
    public void CarryingRaisesTheArms()
    {
        foreach (string gait in (string[])["idle", "walk", "run", "sprint"])
        {
            CharacterStrip plain = painter.Paint(appearance, gait);
            CharacterStrip carried = painter.Paint(appearance, "carry_" + gait);

            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                for (int frame = 0; frame < plain.Frames; frame++)
                {
                    byte[] raised = Cell(carried, (int)direction, frame);
                    byte[] lowered = Cell(plain, (int)direction, frame);
                    Width(raised, 9, 12).ShouldBeGreaterThanOrEqualTo(Width(lowered, 9, 12), $"{gait} {direction} {frame}");
                    raised.AsSpan(27 * 16 * 4).SequenceEqual(lowered.AsSpan(27 * 16 * 4)).ShouldBeTrue($"{gait} {direction} {frame} legs");

                    if (direction is Direction.Down or Direction.Up)
                    {
                        Width(raised, 9, 12).ShouldBeGreaterThan(Width(lowered, 9, 12) + 1, $"{gait} {direction} {frame}");
                    }
                }
            }
        }
    }

    /// <summary>A farmer knocked out drops the head, gives at the knees and slumps, each lower than the last.</summary>
    [Test]
    public void ACollapseSinksFrameByFrame()
    {
        CharacterStrip fall = painter.Paint(appearance, "fall");
        int[] heads = [.. fall.Anchors.Take(fall.Frames).Select(anchor => anchor.HeadY)];

        heads[1].ShouldBeGreaterThan(heads[0]);
        heads[2].ShouldBeGreaterThan(heads[1]);
    }

    /// <summary>Panning shows the pan and its water from every side, going round.</summary>
    [Test]
    public void ThePanGoesRoundInSight()
    {
        CharacterStrip pan = painter.Paint(appearance, "pan");

        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            for (int frame = 0; frame < pan.Frames; frame++)
            {
                byte[] cell = Cell(pan, (int)direction, frame);
                Enumerable.Range(0, 16 * 32).Any(i => cell[i * 4] == 0x3c && cell[(i * 4) + 1] == 0x90 && cell[(i * 4) + 2] == 0xd0).ShouldBeTrue($"{direction} {frame}");
            }

            Cell(pan, (int)direction, 0).ShouldNotBe(Cell(pan, (int)direction, 2), direction.ToString());
        }
    }

    /// <summary>A drink is raised from the waist and tipped up over the face, then brought down again.</summary>
    [Test]
    public void AMugIsTippedOverTheFaceAndSetDown()
    {
        CharacterStrip drink = painter.Paint(appearance, "drink");
        int down = (int)Direction.Down;

        Cell(drink, down, 0).ShouldBe(Cell(drink, down, 9));
        Cell(drink, down, 1).ShouldBe(Cell(drink, down, 8));
        Cell(drink, down, 2).ShouldNotBe(Cell(drink, down, 3));
        Enumerable.Range(0, drink.Frames).Select(frame => Convert.ToBase64String(Cell(drink, down, frame))).Distinct().Count().ShouldBe(4);
        drink.Anchors.ShouldAllBe(anchor => !anchor.ToolVisible);
    }

    /// <summary>A diner sits, shows the dish except while it is at the mouth, and lifts the hand to eat it.</summary>
    [Test]
    public void DiningLiftsTheDishToTheMouth()
    {
        CharacterStrip dine = painter.Paint(appearance, "dine");
        FrameAnchors[] side = [.. dine.Anchors.Skip((int)Direction.Right * dine.Frames).Take(dine.Frames)];

        dine.Anchors[0].HeadY.ShouldBe(painter.Paint(appearance, "sit").Anchors[0].HeadY);
        side.Count(anchor => anchor.ToolVisible).ShouldBe(5);
        side[2].ToolVisible.ShouldBeFalse();
        side[2].HandY.ShouldBeLessThan(side[0].HandY);
    }

    /// <summary>An unknown name has no animation, and painting it gives idle.</summary>
    [Test]
    public void UnknownAnimationFallsBackToIdle()
    {
        painter.Find("nonsense").ShouldBeNull();
        CharacterStrip strip = painter.Paint(appearance, "nonsense");
        strip.Info.Name.ShouldBe("idle");
        strip.Pixels.ShouldBe(painter.Paint(appearance, "idle").Pixels);
    }

    /// <summary>Every strip is the right size and has an anchor for every direction and frame.</summary>
    [Test]
    public void EveryStripHasTheRightShape()
    {
        foreach (AnimationInfo info in painter.Animations)
        {
            CharacterStrip strip = painter.Paint(appearance, info.Name);
            strip.Info.Name.ShouldBe(info.Name);
            strip.Frames.ShouldBe(info.Frames);
            strip.Pixels.Length.ShouldBe(info.Frames * 16 * 4 * 32 * 4);
            strip.Anchors.Length.ShouldBe(4 * info.Frames);
        }
    }

    /// <summary>Painting the same thing twice gives the same pixels.</summary>
    [Test]
    public void PaintingIsDeterministic()
    {
        Appearance other = new() { Body = BodyType.Feminine, Hair = 14, HairChoices = new("1"), HairColor = 9, Outfit = 7 };

        foreach (AnimationInfo info in painter.Animations)
        {
            CharacterStrip a = painter.Paint(other, info.Name);
            CharacterStrip b = new CharacterPainter().Paint(other, info.Name);
            a.Pixels.ShouldBe(b.Pixels);
            a.Anchors.ShouldBe(b.Anchors);
        }
    }

    /// <summary>Every pixel is either clear or solid, the figure is there in every cell, and the bottom row of the cell stays free for a shadow.</summary>
    [Test]
    public void CellsAreCleanAndFilled()
    {
        foreach (AnimationInfo info in painter.Animations)
        {
            CharacterStrip strip = painter.Paint(appearance, info.Name);
            int width = strip.Frames * 16;

            for (int dir = 0; dir < 4; dir++)
            {
                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    int solid = 0;

                    for (int y = 0; y < 32; y++)
                    {
                        for (int x = 0; x < 16; x++)
                        {
                            byte alpha = strip.Pixels[((((dir * 32) + y) * width) + (frame * 16) + x) * 4 + 3];
                            (alpha is 0 or 255).ShouldBeTrue($"{info.Name} has a half transparent pixel");
                            solid += alpha == 255 ? 1 : 0;

                            if (y == 31)
                            {
                                alpha.ShouldBe((byte)0, $"{info.Name} draws on the slack row");
                            }
                        }
                    }

                    solid.ShouldBeGreaterThan(60, $"{info.Name} direction {dir} frame {frame} is nearly empty");
                }
            }
        }
    }

    /// <summary>The left strip is the right strip turned around, cell for cell, for a look with nothing worn on one side.</summary>
    [Test]
    public void LeftIsTheMirrorOfRight()
    {
        foreach (AnimationInfo info in painter.Animations)
        {
            CharacterStrip strip = painter.Paint(new Appearance { Hair = 4, HairChoices = new("1") }, info.Name);
            int width = strip.Frames * 16;

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        int left = ((((((int)Direction.Left * 32) + y) * width) + (frame * 16) + x) * 4);
                        int right = ((((((int)Direction.Right * 32) + y) * width) + (frame * 16) + (15 - x)) * 4);
                        strip.Pixels.AsSpan(left, 4).SequenceEqual(strip.Pixels.AsSpan(right, 4)).ShouldBeTrue($"{info.Name} frame {frame} is not mirrored at {x},{y}");
                    }
                }

                FrameAnchors l = strip.Anchors[((int)Direction.Left * strip.Frames) + frame];
                FrameAnchors r = strip.Anchors[((int)Direction.Right * strip.Frames) + frame];
                l.HeadX.ShouldBe(16 - r.HeadX);
                l.HandX.ShouldBe(15 - r.HandX);
                l.HandY.ShouldBe(r.HandY);
                l.ToolVisible.ShouldBe(r.ToolVisible);
                l.ToolBehind.ShouldBe(r.ToolBehind);
            }
        }
    }

    /// <summary>A hairstyle that is not the same on both sides (a side part, a pixie's swept fringe, a braid over one shoulder) shows its other side facing left, where the rest of the figure is still the right turned around; every other style is turned around whole.</summary>
    [Test]
    public void OneSidedHairShowsItsOtherSideFacingLeft()
    {
        HairPainter hair = new();
        string[] sided = ["Side part", "Pixie", "Braid", "Fishtail braid", "Asymmetric bob"];

        for (int style = 0; style < Wardrobe.Hairs.Count; style++)
        {
            hair.Sided(appearance with { Hair = style }).ShouldBe(sided.Contains(Wardrobe.Hairs[style].Name), Wardrobe.Hairs[style].Name);
            CharacterStrip strip = painter.Paint(appearance with { Hair = style }, "idle");
            int different = 0;

            for (int y = 0; y < 32; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int left = (((((int)Direction.Left * 32) + y) * strip.Frames * 16) + x) * 4;
                    int right = (((((int)Direction.Right * 32) + y) * strip.Frames * 16) + (15 - x)) * 4;

                    if (!strip.Pixels.AsSpan(left, 4).SequenceEqual(strip.Pixels.AsSpan(right, 4)))
                    {
                        different++;

                        // Only the hair and what it covers differ: nothing below the chest.
                        y.ShouldBeLessThan(20, Wardrobe.Hairs[style].Name);
                    }
                }
            }

            (different > 4).ShouldBe(hair.Sided(appearance with { Hair = style }), Wardrobe.Hairs[style].Name);
        }
    }

    /// <summary>A bow, flower, clip or eye patch is worn on one side of the head, so it shows facing one way only, while a headband and a plain style look alike from both sides.</summary>
    [Test]
    public void AnAccessoryOnOneSideShowsFromOneSideOnly()
    {
        HairPainter hair = new();
        DetailPainter details = new();

        for (int style = 0; style < Wardrobe.Hairs.Count; style++)
        {
            foreach (Choices variant in ChoiceCases.Of(Wardrobe.Hairs[style]))
            {
                Appearance look = appearance with { Hair = style, HairChoices = variant };

                if (hair.Sided(look))
                {
                    continue;
                }

                CharacterStrip strip = painter.Paint(look, "idle");
                int different = 0;

                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        int left = (((((int)Direction.Left * 32) + y) * strip.Frames * 16) + x) * 4;
                        int right = (((((int)Direction.Right * 32) + y) * strip.Frames * 16) + (15 - x)) * 4;
                        different += strip.Pixels.AsSpan(left, 4).SequenceEqual(strip.Pixels.AsSpan(right, 4)) ? 0 : 1;
                    }
                }

                (different > 0).ShouldBe(details.Sided(look), $"{Wardrobe.Hairs[style].Name} {ChoiceCases.Name(Wardrobe.Hairs[style], variant)}");
            }
        }
    }

    /// <summary>Seen from behind, an arm that hangs or swings is beside the body just as it is from the front, so that below the sleeves a row shows as much skin from either side, standing and walking, and never more of it running or sprinting, where a pumping arm is on the far side of the body.</summary>
    [Test]
    public void FacingAwayShowsTheArmsBesideTheBody()
    {
        int Widest(BodyType body, string animation, Direction direction)
        {
            Appearance look = appearance with { Body = body, Hair = 0, Outfit = 0 };
            Rig rig = Rig.For(look);
            Ramp skin = new Palette(look, null).Skin;
            CharacterStrip strip = painter.Paint(look, animation);

            return Enumerable.Range(0, strip.Frames).Max(frame =>
            {
                byte[] cell = Cell(strip, (int)direction, frame);

                return Enumerable.Range(rig.ShoulderY + 5, rig.HipY - rig.ShoulderY - 7).Max(y => Enumerable.Range(0, 16).Count(x => PixelAt(cell, x, y) is { } pixel && (pixel == skin.Light || pixel == skin.Mid || pixel == skin.Dark)));
            });
        }

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (string animation in (string[])["idle", "walk"])
            {
                Widest(body, animation, Direction.Up).ShouldBe(Widest(body, animation, Direction.Down), $"{body} {animation}");
            }

            foreach (string animation in (string[])["run", "sprint"])
            {
                Widest(body, animation, Direction.Up).ShouldBeLessThanOrEqualTo(Widest(body, "idle", Direction.Down), $"{body} {animation}");
            }

            Widest(body, "idle", Direction.Down).ShouldBe(body == BodyType.Masculine ? 4 : 2, body.ToString());
        }
    }

    /// <summary>No outfit hides the feet: a skirt, a dress or a long coat leaves some of the shoes showing in every frame of the gaits, bending and crouching work, a jump and a fall, from every side, as hems stay put when the body dips and the feet are painted over cloth.</summary>
    [Test]
    public void NoOutfitHidesTheFeet()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in (bool[])[false, true])
            {
                for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
                {
                    foreach (Choices variant in ChoiceCases.Of(Wardrobe.Outfits[outfit]))
                    {
                        Appearance look = appearance with { Body = body, Child = child, Hair = 0, Outfit = outfit, OutfitChoices = variant };

                        // Sandals and bare feet are skin, which is not told from the legs by colour.
                        if (look.Clothes.Shoes is 2 or 4 or 10 or 14)
                        {
                            continue;
                        }

                        Ramp shoe = new Palette(look, null).Shoe;

                        foreach (string animation in (string[])["run", "carry_run", "pickup", "water", "hoe", "axe", "cheer", "fall"])
                        {
                            CharacterStrip strip = painter.Paint(look, animation);

                            for (int direction = 0; direction < 4; direction++)
                            {
                                for (int frame = 0; frame < strip.Frames; frame++)
                                {
                                    byte[] cell = Cell(strip, direction, frame);

                                    Enumerable.Range(0, 32).Any(y => Enumerable.Range(0, 16).Any(x => PixelAt(cell, x, y) is { } pixel && (pixel == shoe.Light || pixel == shoe.Mid || pixel == shoe.Dark))).ShouldBeTrue($"{body} child {child} {Wardrobe.Outfits[outfit].Name} {ChoiceCases.Name(Wardrobe.Outfits[outfit], variant)} {animation} {direction} {frame}");
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>The arms of a feminine body hang straight down past its waist, front and back, rather than bending in with it.</summary>
    [Test]
    public void FeminineArmsHangStraightPastTheWaist()
    {
        Appearance look = appearance with { Body = BodyType.Feminine, Hair = 0 };
        Rig rig = Rig.For(look);
        CharacterStrip strip = painter.Paint(look, "idle");

        foreach (Direction direction in (Direction[])[Direction.Down, Direction.Up])
        {
            byte[] cell = Cell(strip, (int)direction, 0);
            int[] edges = [.. Enumerable.Range(rig.ShoulderY + 3, rig.HipY - rig.ShoulderY - 4).Select(y => Enumerable.Range(0, 16).First(x => PixelAt(cell, x, y).A > 0))];

            edges.Distinct().Count().ShouldBe(1, $"{direction} {string.Join(',', edges)}");
        }
    }

    /// <summary>Anchors lie inside the cell and angles are in a sane range.</summary>
    [Test]
    public void AnchorsAreInsideTheCell()
    {
        foreach (AnimationInfo info in painter.Animations)
        {
            foreach (Appearance who in new[] { appearance, new Appearance { Child = true }, new Appearance { Body = BodyType.Feminine } })
            {
                foreach (FrameAnchors a in painter.Paint(who, info.Name).Anchors)
                {
                    a.HeadX.ShouldBeInRange(0, 15);
                    a.HeadY.ShouldBeInRange(0, 31);
                    a.HandX.ShouldBeInRange(0, 15);
                    a.HandY.ShouldBeInRange(0, 31);
                    a.ToolAngle.ShouldBeInRange(-180f, 180f);
                }
            }
        }
    }

    /// <summary>The hat anchor sits on the head and the child's head is lower than an adult's.</summary>
    [Test]
    public void HeadAnchorFollowsTheBody()
    {
        FrameAnchors adult = painter.Paint(appearance, "idle").Anchors[0];
        FrameAnchors child = painter.Paint(new Appearance { Child = true }, "idle").Anchors[0];
        adult.HeadX.ShouldBe(8);
        child.HeadY.ShouldBeGreaterThan(adult.HeadY);
        painter.Paint(appearance, "soak").Anchors[0].HeadY.ShouldBeGreaterThan(adult.HeadY);
    }

    /// <summary>Tool animations show the held tool and sweep it through a believable arc; idle shows none.</summary>
    [Test]
    public void ToolAnimationsSweepTheTool()
    {
        painter.Paint(appearance, "idle").Anchors.ShouldAllBe(a => !a.ToolVisible);
        painter.Paint(appearance, "walk").Anchors.ShouldAllBe(a => !a.ToolVisible);
        painter.Paint(appearance, "sprint").Anchors.ShouldAllBe(a => !a.ToolVisible);

        foreach (string name in new[] { "hoe", "water", "axe", "pickaxe", "slash", "thrust", "hammer", "net", "cast", "wait", "reel" })
        {
            CharacterStrip strip = painter.Paint(appearance, name);
            FrameAnchors[] side = [.. strip.Anchors.Skip((int)Direction.Right * strip.Frames).Take(strip.Frames)];
            side.ShouldAllBe(a => a.ToolVisible, name);
            (side.Max(a => a.ToolAngle) - side.Min(a => a.ToolAngle) > 5f || side.Max(a => a.HandX) - side.Min(a => a.HandX) >= 1 || side.Max(a => a.HandY) - side.Min(a => a.HandY) >= 1).ShouldBeTrue(name + " never moves its tool");
        }

        FrameAnchors[] axe = [.. painter.Paint(appearance, "axe").Anchors.Skip((int)Direction.Right * 5).Take(5)];
        axe[0].ToolBehind.ShouldBeTrue();
        axe[3].ToolBehind.ShouldBeFalse();
        axe[3].HandX.ShouldBeGreaterThan(axe[0].HandX);
    }

    /// <summary>In profile a sprint pumps the fist from the back of the hip to out past the chest, and both feet leave the ground in the spring of each stride.</summary>
    [Test]
    public void ASprintInProfilePumpsAndSprings()
    {
        CharacterStrip sprint = painter.Paint(appearance, "sprint");
        FrameAnchors[] right = [.. sprint.Anchors.Skip((int)Direction.Right * sprint.Frames).Take(sprint.Frames)];

        (right[2].HandX - right[0].HandX).ShouldBeGreaterThanOrEqualTo(5);
        right[3].HandX.ShouldBe(right[2].HandX);

        bool Grounded(int frame)
        {
            // The row under the soles, which takes the line round a planted foot.
            int ground = ((int)Direction.Right * 32) + 30;

            return Enumerable.Range(frame * 16, 16).Any(x => sprint.Pixels[(((ground * sprint.Frames * 16) + x) * 4) + 3] > 0);
        }

        Enumerable.Range(0, sprint.Frames).Select(Grounded).ShouldBe([true, true, false, true, true, false]);
    }

    /// <summary>A run starts and turns about standing from the front and behind, mirrors its two strides there, and in profile passes, drives, springs with both feet off the ground and lands on bent knees.</summary>
    [Test]
    public void ARunStandsStridesAndSprings()
    {
        CharacterStrip run = painter.Paint(appearance, "run");
        CharacterStrip idle = painter.Paint(appearance, "idle");

        foreach (Direction direction in (Direction[])[Direction.Down, Direction.Up])
        {
            Cell(run, (int)direction, 0).ShouldBe(Cell(idle, (int)direction, 0), direction.ToString());
            Cell(run, (int)direction, 5).ShouldBe(Cell(run, (int)direction, 0), direction.ToString());
            Cell(run, (int)direction, 2).ShouldNotBe(Cell(run, (int)direction, 0), direction.ToString());
        }

        bool Grounded(int frame)
        {
            // The row under the soles, which takes the line round a planted foot.
            int ground = ((int)Direction.Right * 32) + 30;

            return Enumerable.Range(frame * 16, 16).Any(x => run.Pixels[(((ground * run.Frames * 16) + x) * 4) + 3] > 0);
        }

        // From the front each leg strides, springs for two frames and strides; in profile every frame is its own.
        foreach (int half in (int[])[1, 6])
        {
            foreach (Direction direction in (Direction[])[Direction.Down, Direction.Up])
            {
                Cell(run, (int)direction, half + 3).ShouldBe(Cell(run, (int)direction, half), direction.ToString());
                Cell(run, (int)direction, half + 2).ShouldBe(Cell(run, (int)direction, half + 1), direction.ToString());
            }

            for (int frame = half; frame < half + 3; frame++)
            {
                Cell(run, (int)Direction.Right, frame + 1).ShouldNotBe(Cell(run, (int)Direction.Right, frame), frame.ToString());
            }

            Grounded(half + 1).ShouldBeFalse();
            Grounded(half + 3).ShouldBeTrue();
        }

        Grounded(0).ShouldBeTrue();
        new PoseBook().Frames("run")!.ShouldAllBe(pose => pose.KneeR != null && pose.KneeL != null);
    }

    /// <summary>From behind a sprint's arms keep close by the body, with no scraps of sleeve sticking out, and the fist driven back hangs lower than the one thrown forward.</summary>
    [Test]
    public void ASprintFromBehindKeepsItsArmsIn()
    {
        CharacterStrip sprint = painter.Paint(appearance, "sprint");
        FrameAnchors[] up = [.. sprint.Anchors.Skip((int)Direction.Up * sprint.Frames).Take(sprint.Frames)];

        for (int frame = 0; frame < sprint.Frames; frame++)
        {
            foreach (int column in (int[])[0, 15])
            {
                Enumerable.Range(13, 8).ShouldAllBe(row => sprint.Pixels[(((((((int)Direction.Up * 32) + row) * sprint.Frames) * 16) + (frame * 16) + column) * 4) + 3] == 0, $"frame {frame} column {column}");
            }
        }

        up[0].HandY.ShouldBeGreaterThan(up[3].HandY);
    }

    /// <summary>Each body has its own shoulders, waist and depth.</summary>
    [Test]
    public void BodiesDifferWhereTheyShould()
    {
        int Width(BodyType body, Direction direction, int torsoRow)
        {
            Appearance look = appearance with { Body = body, Hair = 0 };
            CharacterStrip idle = painter.Paint(look, "idle");
            int row = ((int)direction * 32) + Rig.For(look).ShoulderY + torsoRow;

            return Enumerable.Range(0, 16).Count(x => idle.Pixels[(((row * idle.Frames * 16) + x) * 4) + 3] > 0);
        }

        Width(BodyType.Masculine, Direction.Down, 6).ShouldBe(12);
        Width(BodyType.Masculine, Direction.Down, 2).ShouldBeGreaterThan(Width(BodyType.Feminine, Direction.Down, 2));
        Rig.For(appearance with { Body = BodyType.Feminine }).Depth(2).Width.ShouldBeGreaterThan(Rig.For(appearance with { Body = BodyType.Feminine }).Depth(4).Width);

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Width(body, Direction.Down, 6).ShouldBeInRange(body == BodyType.Feminine ? 10 : 12, 14, body.ToString());
        }
    }

    /// <summary>A feminine body stands two rows shorter than a masculine one, all of it in the legs, with the same torso and its feet on the same row.</summary>
    [Test]
    public void AFeminineBodyHasAShorterTorso()
    {
        int Top(BodyType body)
            => Extent(painter.Paint(appearance with { Body = body, Hair = 0 }, "idle")).Item1;

        Rig masculine = Rig.For(appearance with { Body = BodyType.Masculine });
        Rig feminine = Rig.For(appearance with { Body = BodyType.Feminine });

        Top(BodyType.Feminine).ShouldBe(Top(BodyType.Masculine) + 2);
        feminine.TorsoRows.ShouldBe(masculine.TorsoRows);
        (feminine.FootY - feminine.HipY).ShouldBe(masculine.FootY - masculine.HipY - 2);
    }

    /// <summary>A hanging hand shows alike from the front and from behind: two columns of it on a grown masculine body, and one on a feminine body and on every child, whose hands hang straight down under their arms whichever the body.</summary>
    [Test]
    public void HangingHandsShowAlikeFromFrontAndBehind()
    {
        // The columns of one side's skin below the chest, which in long sleeves and trousers is the hand and wrist.
        int[] Columns(BodyType body, bool child, Direction direction, int from)
        {
            Appearance look = appearance with { Body = body, Child = child, Hair = 0, Outfit = 5 };
            Ramp skin = new Palette(look, null).Skin;
            byte[] cell = Cell(painter.Paint(look, "idle"), (int)direction, 0);
            int top = Rig.For(look).ShoulderY + 3;

            return [.. Enumerable.Range(from, 8).Where(x => Enumerable.Range(top, 30 - top).Select(y => PixelAt(cell, x, y)).Any(pixel => pixel == skin.Light || pixel == skin.Mid || pixel == skin.Dark))];
        }

        foreach (Direction direction in (Direction[])[Direction.Down, Direction.Up])
        {
            foreach (int from in (int[])[0, 8])
            {
                Columns(BodyType.Masculine, false, direction, from).Length.ShouldBe(2, $"{direction} from {from}");
                Columns(BodyType.Feminine, false, direction, from).Length.ShouldBe(1, $"{direction} from {from}");

                foreach (BodyType body in Enum.GetValues<BodyType>())
                {
                    Columns(body, true, direction, from).Length.ShouldBe(1, $"{body} child {direction} from {from}");
                }

                Columns(BodyType.Feminine, true, direction, from).ShouldBe(Columns(BodyType.Masculine, true, direction, from), $"child {direction} from {from}");
            }
        }
    }

    /// <summary>A masculine body's arms stay within the width it has at rest all through a sprint seen from the front, rather than throwing an elbow out past the shoulders.</summary>
    [Test]
    public void AMasculineSprintKeepsTheElbowsIn()
    {
        Appearance look = appearance with { Body = BodyType.Masculine, Hair = 0 };
        byte[] still = Cell(painter.Paint(look, "idle"), (int)Direction.Down, 0);
        int[] rows = [.. Enumerable.Range(15, 8)];
        (int left, int right) = (rows.Min(row => Extent(still, row).Left), rows.Max(row => Extent(still, row).Right));
        CharacterStrip sprint = painter.Paint(look, "sprint");

        for (int frame = 0; frame < sprint.Frames; frame++)
        {
            byte[] cell = Cell(sprint, (int)Direction.Down, frame);

            foreach (int row in rows)
            {
                Extent(cell, row).Left.ShouldBeGreaterThanOrEqualTo(left, $"{frame} row {row}");
                Extent(cell, row).Right.ShouldBeLessThanOrEqualTo(right, $"{frame} row {row}");
            }
        }
    }

    /// <summary>Profile legs are longer than they are from the front: the belt sits a row higher from the side, while the head and a dress's hem stay at the same height.</summary>
    [Test]
    public void ProfileLegsAreLonger()
    {
        int First(CharacterStrip strip, Direction direction, Rgba colour)
            => Enumerable.Range(0, 32).First(y => Enumerable.Range(0, 16).Any(x => PixelAt(Cell(strip, (int)direction, 0), x, y) == colour));

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in (bool[])[false, true])
            {
                Appearance look = appearance with { Body = body, Child = child, Hair = 0 };
                CharacterStrip idle = painter.Paint(look, "idle");
                Rgba leather = new Palette(look, null).Belt.Mid;

                (First(idle, Direction.Down, leather) - First(idle, Direction.Right, leather)).ShouldBe(1, $"{body} {child}");
                idle.Anchors[(int)Direction.Right * idle.Frames].HeadY.ShouldBe(idle.Anchors[(int)Direction.Down * idle.Frames].HeadY, $"{body} {child}");
            }
        }

        Appearance dressed = appearance with { Outfit = 7, Hair = 0 };
        Ramp dress = new Palette(dressed, null).Top;
        CharacterStrip worn = painter.Paint(dressed, "idle");

        int Hem(Direction direction)
            => Enumerable.Range(0, 32).Last(y => Enumerable.Range(0, 16).Select(x => PixelAt(Cell(worn, (int)direction, 0), x, y)).Any(pixel => pixel == dress.Light || pixel == dress.Mid || pixel == dress.Dark));

        Hem(Direction.Right).ShouldBe(Hem(Direction.Down));
    }

    /// <summary>Seen from the side, a sitter's hands stay above the seat, though the shoulders come down towards it.</summary>
    [Test]
    public void SeatedHandsStayAboveTheSeat()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Appearance look = appearance with { Body = body, Hair = 0, Outfit = 0 };
            Ramp skin = new Palette(look, null).Skin;

            foreach (string animation in (string[])["sit", "dine", "ride"])
            {
                CharacterStrip strip = painter.Paint(look, animation);

                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    byte[] cell = Cell(strip, (int)Direction.Right, frame);

                    for (int y = Rig.For(look).HipY + 1; y < 32; y++)
                    {
                        for (int x = 0; x < 16; x++)
                        {
                            Rgba pixel = PixelAt(cell, x, y);
                            (pixel == skin.Light || pixel == skin.Mid || pixel == skin.Dark).ShouldBeFalse($"{body} {animation} {frame} at {x},{y}");
                        }
                    }
                }
            }
        }
    }

    /// <summary>A walk swings the arms gently, from the front and from behind alike: each hand keeps the size it has at rest and in each stride one ends a row below the other.</summary>
    [Test]
    public void WalkingSwingsTheArmsGently()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Appearance look = appearance with { Body = body, Hair = 0, Outfit = 5 };
            Ramp skin = new Palette(look, null).Skin;
            CharacterStrip walk = painter.Paint(look, "walk");
            int top = Rig.For(look).ShoulderY + 3;

            // Long sleeves and trousers leave the hands as the only skin below the chest; this gives the rows of one side's.
            int[] Hand(Direction direction, int frame, int from)
            {
                byte[] cell = Cell(walk, (int)direction, frame);

                return [.. Enumerable.Range(top, 30 - top).SelectMany(y => Enumerable.Range(from, 8).Select(x => PixelAt(cell, x, y)).Where(pixel => pixel == skin.Light || pixel == skin.Mid || pixel == skin.Dark).Select(_ => y))];
            }

            foreach (Direction direction in (Direction[])[Direction.Down, Direction.Up])
            {
                int rest = Hand(direction, 0, 0).Length;
                rest.ShouldBeGreaterThanOrEqualTo(1, $"{body} {direction}");

                foreach (int frame in (int[])[1, 3])
                {
                    (int[] left, int[] right) = (Hand(direction, frame, 0), Hand(direction, frame, 8));
                    left.Length.ShouldBe(rest, $"{body} {direction} {frame}");
                    right.Length.ShouldBe(rest, $"{body} {direction} {frame}");
                    Math.Abs(left.Max() - right.Max()).ShouldBe(1, $"{body} {direction} {frame}");
                }
            }
        }
    }

    /// <summary>Held items in use and gift hang at the hip and food is held up beside the head, all clear of the face in the front view, and the bow is a drawn prop, never an icon over the face.</summary>
    [Test]
    public void HeldItemsStayOffTheFace()
    {
        ToolGrip held = painter.Grip("parsnip");
        int lowestEyeRow = 4 + 5 + 2;

        foreach (string name in new[] { "use", "gift", "eat" })
        {
            CharacterStrip strip = painter.Paint(appearance, name);

            for (int direction = 0; direction < 4; direction++)
            {
                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    FrameAnchors anchor = strip.Anchors[(direction * strip.Frames) + frame];

                    if (name == "eat" && anchor.ToolVisible && direction == (int)Direction.Down)
                    {
                        anchor.HandX.ShouldBeLessThan(4, $"frame {frame} holds the food before the face");
                    }
                    else if (name != "eat" && anchor.ToolVisible && (Direction)direction != Direction.Up)
                    {
                        (anchor.HandY - held.Y).ShouldBeGreaterThanOrEqualTo(lowestEyeRow, $"{name} direction {direction} frame {frame} holds the item over the face");
                    }
                }
            }
        }

        CharacterStrip bow = painter.Paint(appearance, "bow");
        bow.Anchors.ShouldAllBe(a => !a.ToolVisible);
        painter.Paint(appearance, "gift").Anchors.Count(a => a.ToolVisible).ShouldBe(12);
        painter.Paint(appearance, "use").Anchors.Skip((int)Direction.Up * 3).Take(3).ShouldAllBe(a => a.ToolBehind);
    }

    /// <summary>The eyes of a face a helmet leaves open are as bright as on a bare head, rather than dimmed by the helmet's line.</summary>
    [Test]
    public void OpenHelmetsLeaveTheEyesBright()
    {
        Rgba white = new(255, 255, 255);

        foreach (int helmet in Enumerable.Range(1, Wardrobe.Helmets.Count - 1))
        {
            foreach (Choices choices in ChoiceCases.Of(Wardrobe.Helmets[helmet]))
            {
                Appearance look = new() { Helmet = helmet, HelmetChoices = choices };

                if (look.Helm.CoversFace && look.Helmeted.Face != HelmetFace.Raised)
                {
                    continue;
                }

                CharacterStrip strip = painter.Paint(look, "idle");

                foreach ((Direction direction, int whites) in new[] { (Direction.Down, 4), (Direction.Left, 2), (Direction.Right, 2) })
                {
                    Inked(Cell(strip, (int)direction, 0), white).Count(at => at.Y is 10 or 11).ShouldBe(whites, $"{Wardrobe.Helmets[helmet].Name} {direction}");
                }
            }
        }
    }

    /// <summary>In profile nothing crosses the face: what is gathered is held up behind it, a landed fish's rod is held out ahead of it, and a pick is wound up behind the head.</summary>
    [Test]
    public void RaisedArmsAndToolsStayOffTheFaceInProfile()
    {
        CharacterStrip idle = painter.Paint(appearance, "idle");
        CharacterStrip pickup = painter.Paint(appearance, "pickup");

        foreach (int frame in (int[])[2, 3])
        {
            // The head is a row higher than at rest, as the chin comes up.
            for (int y = 7; y <= 10; y++)
            {
                for (int x = 8; x <= 11; x++)
                {
                    PixelAt(Cell(pickup, (int)Direction.Right, frame), x, y).ShouldBe(PixelAt(Cell(idle, (int)Direction.Right, 0), x, y + 1), $"pickup {frame} at {x},{y}");
                }
            }
        }

        CharacterStrip landed = painter.Paint(appearance, "catch", tool: "rod");
        int margin = (landed.ToolWidth - 16) / 2;

        foreach (int frame in (int[])[1, 2])
        {
            FrameAnchors anchors = landed.Anchors[((int)Direction.Right * landed.Frames) + frame];

            for (int y = anchors.HeadY + 5; y <= anchors.HeadY + 7; y++)
            {
                for (int x = anchors.HeadX; x <= anchors.HeadX + 2; x++)
                {
                    int at = ((((((int)Direction.Right * landed.ToolHeight) + y + margin) * landed.Frames) + frame) * landed.ToolWidth) + x + margin;
                    landed.Tools![(at * 4) + 3].ShouldBe((byte)0, $"catch {frame} at {x},{y}");
                }
            }
        }

        painter.Paint(appearance, "pickaxe").Anchors[(int)Direction.Right * 5].ToolBehind.ShouldBeTrue();
    }

    /// <summary>Only the tools and weapons with a prop are painted as props, which come on their own sheet, only when asked for, and whose cells reach past the body's.</summary>
    [Test]
    public void ToolPropsComeOnTheirOwnSheet()
    {
        painter.Paint(appearance, "hoe").Tools.ShouldBeNull();
        painter.Paint(appearance, "hoe", null, "bread").Tools.ShouldBeNull();
        painter.HasProp("hoe_2").ShouldBeTrue();
        painter.HasProp("bread").ShouldBeFalse();
        painter.HasProp("bow").ShouldBeFalse();

        CharacterStrip strip = painter.Paint(appearance, "hoe", null, "hoe_2");
        strip.Tools.ShouldNotBeNull();
        strip.Tools!.Length.ShouldBe(strip.Frames * strip.ToolWidth * 4 * strip.ToolHeight * 4);
        painter.Paint(appearance, "hoe", null, "hoe_3").Tools.ShouldNotBe(strip.Tools);

        bool beyond = false;

        for (int frame = 0; frame < strip.Frames; frame++)
        {
            for (int y = 0; y < strip.ToolHeight && !beyond; y++)
            {
                for (int x = 0; x < strip.ToolWidth; x++)
                {
                    int at = ((((2 * strip.ToolHeight) + y) * strip.Frames * strip.ToolWidth) + (frame * strip.ToolWidth) + x) * 4;
                    beyond |= strip.Tools[at + 3] != 0 && (x < 16 || x >= 32 || y < 16);
                }
            }
        }

        beyond.ShouldBeTrue();
    }

    /// <summary>A pickaxe's head lies along the swing, so seen from the front or behind its spikes point at the viewer or away and it is no wider than the shaft and its block, where in profile the two spikes spread wide.</summary>
    [Test]
    public void APickaxeHeadPointsOutwardSeenFromFrontAndBehind()
    {
        CharacterStrip strip = painter.Paint(appearance, "pickaxe", null, "pickaxe_2");

        int Spread(Direction row, int frame)
        {
            int low = strip.ToolWidth;
            int high = -1;

            for (int y = 0; y < strip.ToolHeight; y++)
            {
                for (int x = 0; x < strip.ToolWidth; x++)
                {
                    int at = ((((((int)row * strip.ToolHeight) + y) * strip.Frames * strip.ToolWidth)) + (frame * strip.ToolWidth) + x) * 4;

                    if (strip.Tools![at + 3] != 0)
                    {
                        low = Math.Min(low, x);
                        high = Math.Max(high, x);
                    }
                }
            }

            return high - low + 1;
        }

        IEnumerable<int> frames = Enumerable.Range(0, strip.Frames);
        frames.Max(frame => Spread(Direction.Left, frame)).ShouldBeGreaterThan(10);

        foreach (Direction row in new[] { Direction.Down, Direction.Up })
        {
            frames.Max(frame => Spread(row, frame)).ShouldBeLessThan(8);
        }
    }

    /// <summary>Every tool and weapon with a prop shows in the side view of the animation that swings it, in every frame it is shown, and its left view is the mirror of its right.</summary>
    [Test]
    public void EveryToolPropIsPainted()
    {
        (string Item, string Animation)[] tools =
        [
            ("hoe", "hoe"), ("axe_1", "axe"), ("pickaxe_3", "pickaxe"), ("sword_2", "slash"), ("sword", "slash"), ("gladius", "slash"), ("khopesh", "slash"), ("obsidian_blade", "slash"),
            ("spear", "thrust"), ("war_hammer", "hammer"), ("net", "net"), ("watering_can", "water"), ("rod", "cast"), ("rod_1", "wait"), ("rod_2", "reel"),
        ];

        foreach ((string item, string animation) in tools)
        {
            CharacterStrip strip = painter.Paint(appearance, animation, null, item);
            int width = strip.Frames * strip.ToolWidth;

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                int visible = 0;

                for (int y = 0; y < strip.ToolHeight; y++)
                {
                    for (int x = 0; x < strip.ToolWidth; x++)
                    {
                        int right = ((((2 * strip.ToolHeight) + y) * width) + (frame * strip.ToolWidth) + x) * 4;
                        int left = ((((1 * strip.ToolHeight) + y) * width) + (frame * strip.ToolWidth) + (strip.ToolWidth - 1 - x)) * 4;
                        visible += strip.Tools![right + 3] != 0 ? 1 : 0;
                        strip.Tools[left + 3].ShouldBe(strip.Tools[right + 3], $"{item} {animation} frame {frame}");
                    }
                }

                visible.ShouldBeGreaterThan(8, $"{item} {animation} frame {frame}");
            }
        }
    }

    /// <summary>A seated figure keeps its height with its legs bent, the game lowering it onto the seat, and a swimmer's strokes differ from frame to frame in every view.</summary>
    [Test]
    public void SeatedAndSwimmingFiguresAreDrawn()
    {
        CharacterStrip sit = painter.Paint(appearance, "sit");
        CharacterStrip idle = painter.Paint(appearance, "idle");
        sit.Anchors[0].HeadY.ShouldBe(idle.Anchors[0].HeadY);
        Cell(sit, (int)Direction.Right, 0).ShouldNotBe(Cell(idle, (int)Direction.Right, 0));

        CharacterStrip swim = painter.Paint(appearance, "swim");

        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            Enumerable.Range(0, 4).Select(f => Convert.ToBase64String(Cell(swim, (int)direction, f))).Distinct().Count().ShouldBeGreaterThan(2);
        }
    }

    /// <summary>The bow draws back and lets go, so every frame of its side view is a different picture.</summary>
    [Test]
    public void TheBowDrawsAndReleases()
    {
        CharacterStrip bow = painter.Paint(appearance, "bow");
        byte[][] side = [.. Enumerable.Range(0, 4).Select(f => Cell(bow, (int)Direction.Right, f))];

        side.Select(Convert.ToBase64String).Distinct().Count().ShouldBe(4);
    }

    /// <summary>A wave moves the raised hand a clear distance from side to side while the arm stays out of the face, and a cheer raises both arms.</summary>
    [Test]
    public void WavingSweepsTheHand()
    {
        CharacterStrip wave = painter.Paint(appearance, "wave");
        // The hand sweeps out past the figure's own sixteen columns, which an anchor is held to, so the sweep is measured on what is drawn: the first painted column above the shoulders.
        int[] xs = [.. Enumerable.Range(0, 4).Select(f => FirstColumn(wave, Direction.Down, f, 13))];
        int[] ys = [.. Enumerable.Range(0, 4).Select(f => wave.Anchors[((int)Direction.Down * 4) + f].HandY)];

        (xs.Max() - xs.Min()).ShouldBeGreaterThanOrEqualTo(2);
        ys.Max().ShouldBeLessThan(20);
        wave.Anchors.ShouldAllBe(a => !a.ToolVisible);

        CharacterStrip cheer = painter.Paint(appearance, "cheer");
        cheer.Anchors.Skip((int)Direction.Down * 4).Take(4).ShouldAllBe(a => a.HandY < 17);
    }

    /// <summary>The darkest skin tones keep their eyes: the lit eye pixels stand out against the skin around them.</summary>
    [Test]
    public void DeepSkinKeepsReadableEyes()
    {
        foreach (int skin in new[] { 7, 8, 9 })
        {
            CharacterStrip strip = painter.Paint(new Appearance { Skin = skin }, "idle");
            int bright = 0;

            for (int y = 8; y < 16; y++)
            {
                for (int x = 2; x < 14; x++)
                {
                    int i = ((y * strip.Frames * 16) + x) * 4;

                    if (strip.Pixels[i + 3] > 0 && (0.299f * strip.Pixels[i]) + (0.587f * strip.Pixels[i + 1]) + (0.114f * strip.Pixels[i + 2]) > 200f)
                    {
                        bright++;
                    }
                }
            }

            bright.ShouldBeGreaterThanOrEqualTo(2, $"skin {skin}");
        }
    }

    /// <summary>A walk goes from standing into a stride on one foot, back, and into a stride on the other, and each drawn animation differs from idle.</summary>
    [Test]
    public void AnimationsActuallyAnimate()
    {
        CharacterStrip walk = painter.Paint(appearance, "walk");

        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            // In profile each passing has its own leg swinging through, so only the front and back pass alike.
            if (direction is Direction.Down or Direction.Up)
            {
                Cell(walk, (int)direction, 0).ShouldBe(Cell(walk, (int)direction, 2), direction.ToString());
            }

            Cell(walk, (int)direction, 1).ShouldNotBe(Cell(walk, (int)direction, 0), direction.ToString());
            Cell(walk, (int)direction, 3).ShouldNotBe(Cell(walk, (int)direction, 0), direction.ToString());
        }

        Cell(walk, (int)Direction.Down, 1).ShouldNotBe(Cell(walk, (int)Direction.Down, 3));
        byte[] idle = painter.Paint(appearance, "idle").Pixels;

        foreach (AnimationInfo info in painter.Animations.Where(a => a.Name != "idle"))
        {
            CharacterStrip strip = painter.Paint(appearance, info.Name);
            (strip.Pixels.Length != idle.Length || !strip.Pixels.AsSpan().SequenceEqual(idle)).ShouldBeTrue(info.Name + " is just idle");
        }
    }

    /// <summary>Different appearances give different pixels, and a dye changes the top.</summary>
    [Test]
    public void AppearancesDiffer()
    {
        byte[] baseline = painter.Paint(appearance, "idle").Pixels;
        painter.Paint(appearance with { Skin = 6 }, "idle").Pixels.ShouldNotBe(baseline);
        painter.Paint(appearance with { HairColor = 9 }, "idle").Pixels.ShouldNotBe(baseline);
        painter.Paint(appearance with { Child = true }, "idle").Pixels.ShouldNotBe(baseline);
        painter.Paint(appearance, "idle", "3c78c8").Pixels.ShouldNotBe(baseline);
        painter.Paint(appearance, "idle", null).Pixels.ShouldBe(baseline);
    }

    /// <summary>Every body type looks different from the front, in profile and from behind.</summary>
    [Test]
    public void EveryBodyIsDistinct()
    {
        List<CharacterStrip> strips = [.. Enum.GetValues<BodyType>().Select(body => painter.Paint(appearance with { Body = body, Hair = 0 }, "idle"))];

        foreach (Direction direction in new[] { Direction.Down, Direction.Right, Direction.Up })
        {
            strips.Select(strip => Convert.ToBase64String(Cell(strip, (int)direction, 0))).Distinct().Count().ShouldBe(strips.Count, direction.ToString());
        }

        strips.ShouldAllBe(strip => strip.Anchors[0].HeadX == 8);
    }

    /// <summary>Every head has the same eyes: two boxes of two by two, each a column of white outside a column of the eye's color.</summary>
    [Test]
    public void EveryHeadHasTheSameEyes()
    {
        Rgba white = Rgba.Parse("ffffff");
        Rgba iris = Ramp.From(Wardrobe.EyeColors[appearance.Eyes]).Mid;

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in new[] { false, true })
            {
                Appearance look = appearance with { Body = body, Child = child };
                CharacterStrip strip = painter.Paint(look, "idle");
                byte[] front = Cell(strip, (int)Direction.Down, 0);
                byte[] side = Cell(strip, (int)Direction.Right, 0);
                int top = Rig.For(look).HeadTop + Rig.For(look).EyeRow;

                for (int y = top; y <= top + 1; y++)
                {
                    new[] { PixelAt(front, 5, y), PixelAt(front, 10, y), PixelAt(side, 8, y) }.ShouldAllBe(pixel => pixel == white, body.ToString());
                    new[] { PixelAt(front, 6, y), PixelAt(front, 9, y), PixelAt(side, 9, y) }.ShouldAllBe(pixel => pixel == iris, body.ToString());
                }
            }
        }
    }

    /// <summary>A masculine body has two pixels of eyebrow over each eye and a feminine one has one more turned down on the outer side, in a much darker shade of the hair color, nothing from behind.</summary>
    [Test]
    public void EyebrowsFollowTheBodyAndTheHair()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Appearance look = appearance with { Body = body, Hair = 0, HairColor = 13 };
            Rgba ink = new Palette(look).Brow;
            int brow = Rig.For(look).HeadTop + Rig.For(look).EyeRow - 1;
            bool feminine = body == BodyType.Feminine;
            (int X, int Y)[] front = feminine ? [(5, brow), (6, brow), (9, brow), (10, brow), (4, brow + 1), (11, brow + 1)] : [(5, brow), (6, brow), (9, brow), (10, brow)];
            (int X, int Y)[] profile = feminine ? [(8, brow), (9, brow), (7, brow + 1)] : [(8, brow), (9, brow)];
            CharacterStrip strip = painter.Paint(look, "idle");

            Inked(Cell(strip, (int)Direction.Down, 0), ink).ShouldBe(front, true, body.ToString());
            Inked(Cell(strip, (int)Direction.Right, 0), ink).ShouldBe(profile, true, body.ToString());
            Inked(Cell(strip, (int)Direction.Up, 0), ink).ShouldBeEmpty(body.ToString());
        }
    }

    /// <summary>Eyebrows are always almost black with a slight tint of the hair color.</summary>
    [Test]
    public void EyebrowsAreAMuchDarkerHair()
    {
        List<Rgba> brows = [];

        for (int color = 0; color < Wardrobe.HairColors.Count; color++)
        {
            Rgba hair = Rgba.Parse(Wardrobe.HairColors[color]);
            Rgba brow = new Palette(appearance with { HairColor = color }).Brow;

            brow.R.ShouldBeLessThanOrEqualTo((byte)48, color.ToString());
            brow.G.ShouldBeLessThanOrEqualTo((byte)48, color.ToString());
            brow.B.ShouldBeLessThanOrEqualTo((byte)48, color.ToString());
            (brow.R + brow.G + brow.B).ShouldBeLessThanOrEqualTo(hair.R + hair.G + hair.B, color.ToString());
            brows.Add(brow);
        }

        brows.Distinct().Count().ShouldBeGreaterThan(Wardrobe.HairColors.Count / 2);
    }

    /// <summary>Hair sits on every head, its top following the crown.</summary>
    [Test]
    public void HairFitsEveryHead()
    {
        HairPainter hair = new();
        HeadBook heads = new();
        Pose pose = new PoseBook().Frames("idle")![0];

        Layer Over(BodyType body, int style)
        {
            Appearance look = appearance with { Body = body, Hair = style };

            return hair.Over(new Scene(look, Rig.For(look), new Palette(look, null), pose, Facing.Front, heads)).ShouldNotBeNull();
        }

        // Measured from where the drawings of the body start, to leave aside how high each one stands.
        int Top(BodyType body)
            => Enumerable.Range(0, 32).First(y => Enumerable.Range(0, 16).Any(x => Over(body, 2).Has(x, y))) - Rig.For(appearance with { Body = body }).HeadTop;

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            Top(body).ShouldBe(Top(BodyType.Masculine), body.ToString());
        }
    }

    /// <summary>Seen from behind, every hairstyle covers the back of the head down to the nape on every body, so that no one looks bald from behind.</summary>
    [Test]
    public void HairCoversTheBackOfTheHead()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in (bool[])[false, true])
            {
                Appearance look = appearance with { Body = body, Child = child };
                CharacterStrip baldStrip = painter.Paint(look with { Hair = 0 }, "idle");
                byte[] bald = Cell(baldStrip, (int)Direction.Up, 0);
                int skull = baldStrip.Anchors[(int)Direction.Up * baldStrip.Frames].HeadY;

                bool Opaque(byte[] cell, int x, int y)
                    => x is >= 0 and < 16 && cell[((y * 16) + x) * 4 + 3] != 0;

                for (int style = 1; style < Wardrobe.Hairs.Count; style++)
                {
                    byte[] cell = Cell(painter.Paint(look with { Hair = style }, "idle"), (int)Direction.Up, 0);

                    // The row at the bottom of the skull is left for the nape, and the head's own outline for the hair's edge.
                    for (int y = skull; y < skull + 7; y++)
                    {
                        for (int x = 0; x < 16; x++)
                        {
                            int at = ((y * 16) + x) * 4;
                            bool inside = Opaque(bald, x, y) && Opaque(bald, x - 1, y) && Opaque(bald, x + 1, y);

                            if (inside)
                            {
                                cell.AsSpan(at, 4).SequenceEqual(bald.AsSpan(at, 4)).ShouldBeFalse($"{Wardrobe.Hairs[style].Name} on {body}{(child ? " child" : "")} at {x},{y}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>A child is drawn shorter than an adult.</summary>
    [Test]
    public void ChildIsShorter()
    {
        (int top, int _) = Extent(painter.Paint(appearance, "idle"));
        (int childTop, int _) = Extent(painter.Paint(appearance with { Child = true }, "idle"));
        childTop.ShouldBeGreaterThan(top + 1);
    }

    /// <summary>Every tool and weapon has its own grip inside its icon, and anything else is held upright.</summary>
    [Test]
    public void GripsFitTheIcons()
    {
        foreach (string item in new[] { "hoe", "axe", "pickaxe", "rod", "sword", "hoe_1", "axe_3", "pickaxe_2", "rod_2", "sword_3", "watering_can", "watering_can_2", "net", "bow", "spear", "war_hammer", "khopesh", "gladius", "obsidian_blade" })
        {
            ToolGrip grip = painter.Grip(item);
            grip.X.ShouldBeInRange(0, 15);
            grip.Y.ShouldBeInRange(0, 15);
            grip.BaseAngle.ShouldNotBe(0f, item);
        }

        painter.Grip("sword_2").ShouldBe(painter.Grip("sword"));
        painter.Grip("parsnip").BaseAngle.ShouldBe(0f);
        painter.Grip("bow").ShouldNotBe(painter.Grip("sword"));
    }

    /// <summary>Every weapon of the catalog is held by a grip of its own kind, so that one with no prop is shown as its picture at full size rather than carried like food: a shield is never turned, a pair is held by the middle of its foot and a crossbow by its stock, pointing across.</summary>
    [Test]
    public void EveryWeaponIsHeldByItsGrip()
    {
        Catalog catalog = new();

        foreach (WeaponInfo weapon in catalog.Weapons.Values)
        {
            ToolGrip grip = painter.Grip(weapon.Item);

            grip.ShouldNotBe(painter.Grip("parsnip"), weapon.Item);
            grip.Wielded.ShouldBeTrue(weapon.Item);
            grip.Upright.ShouldBe(weapon.Class == "shield", weapon.Item);
            (grip.BaseAngle == 0f).ShouldBe(weapon.Class is "dagger" or "shield", weapon.Item);
            (grip.BaseAngle == 90f).ShouldBe(weapon.Class == "crossbow", weapon.Item);
        }

        painter.Grip("parsnip").Wielded.ShouldBeFalse();
        painter.Grip("stormlance").ShouldBe(painter.Grip("spear"));
        painter.Grip("emberbrand").ShouldBe(painter.Grip("sword"));
    }

    /// <summary>Knocked out and asleep are standing figures the game lays down, with no tool, closed or crossed eyes and the feet where they stand.</summary>
    [Test]
    public void LyingAnimationsAreStandingFigures()
    {
        (int top, int bottom) = Extent(painter.Paint(appearance, "idle"));

        foreach (string name in new[] { "down", "sleep" })
        {
            CharacterStrip strip = painter.Paint(appearance, name);
            strip.Anchors.ShouldAllBe(a => !a.ToolVisible, name);
            (int lyingTop, int lyingBottom) = Extent(strip);
            lyingBottom.ShouldBe(bottom, name);
            lyingTop.ShouldBeInRange(top, top + 3);
            Cell(strip, 0, 0).ShouldNotBe(Cell(painter.Paint(appearance, "idle"), 0, 0));
        }
    }

    /// <summary>The walk shows its steps from the front and the back as well as the side: the legs differ between standing and each stride in every view.</summary>
    [Test]
    public void WalkShowsLegMotionFromEveryView()
    {
        CharacterStrip walk = painter.Paint(appearance, "walk");

        foreach (Direction direction in new[] { Direction.Down, Direction.Right, Direction.Up })
        {
            HashSet<string> legs = [.. Enumerable.Range(0, 4).Select(frame => Convert.ToBase64String(Cell(walk, (int)direction, frame)[(23 * 16 * 4)..]))];
            legs.Count.ShouldBeGreaterThanOrEqualTo(2, direction.ToString());
        }
    }

    /// <summary>Every beard changes the lower face, none of them hides more than the jaw and neck, and the heavy ones leave the mouth to show.</summary>
    [Test]
    public void BeardsShadeTheJawAndLeaveTheMouth()
    {
        Appearance bare = appearance;
        byte[] none = Cell(painter.Paint(bare, "idle"), 0, 0);

        for (int beard = 1; beard < Wardrobe.Beards.Count; beard++)
        {
            byte[] cell = Cell(painter.Paint(bare with { Beard = beard }, "idle"), 0, 0);
            int changed = 0;

            for (int i = 0; i < cell.Length; i += 4)
            {
                changed += cell.AsSpan(i, 4).SequenceEqual(none.AsSpan(i, 4)) ? 0 : 1;
            }

            changed.ShouldBeGreaterThan(beard >= 5 ? 2 : 4, "beard " + beard);
            changed.ShouldBeLessThan(beard == 9 ? 130 : 80, "beard " + beard);

            if (beard is 3 or 4)
            {
                PixelAt(cell, 7, 11).ShouldBe(PixelAt(none, 7, 11), "beard " + beard);
                PixelAt(cell, 8, 11).ShouldBe(PixelAt(none, 8, 11), "beard " + beard);
            }
        }
    }

    /// <summary>In profile the opening of every top, worn with nothing round the neck, is the front edge of the chest itself, with no cloth ahead of it, and narrower than from the front: two pixels at the collar and at most two below it. A turtleneck is the one top with no opening, its collar closing round the neck, and the collar of a doublet or a track jacket stands at the back of the neck, behind the throat.</summary>
    [Test]
    public void TheNeckOpensToTheFrontInProfile()
    {
        Ramp skin = Ramp.ForSkin(Rgba.Parse(Wardrobe.SkinTones[appearance.Skin]));
        int turtleneck = Wardrobe.Outfits.First(outfit => outfit.Name == "Turtleneck").Wear(Choices.Usual).Top;
        int[] standing = [.. new[] { "Doublet", "Tracksuit" }.Select(name => Wardrobe.Outfits.First(outfit => outfit.Name == name).Wear(Choices.Usual).Top)];
        Rgba[]? neck = null;

        for (int top = 0; top < Tops; top++)
        {
            byte[] cell = Cell(painter.Paint(Wearing(top, worn => worn.Neck == Neckwear.None) with { Hair = 0, Body = BodyType.Masculine }, "idle"), (int)Direction.Right, 0);

            int[] Bare(int y)
                => [.. Enumerable.Range(0, 16).Where(x => PixelAt(cell, x, y) is Rgba pixel && (pixel == skin.Mid || pixel == skin.Light))];

            // An average adult's torso starts at row 13, under the chin, and its front edge is column 9; a bare arm's shoulder fills columns 5 and 6 from that row down. The neck there and the chin's outline ahead of it are the same whatever the top, which has no cloth ahead of the neck.
            Rgba[] throat = [PixelAt(cell, 8, 13), PixelAt(cell, 9, 13), PixelAt(cell, 10, 13)];

            if (top == turtleneck)
            {
                Bare(13).ShouldBeEmpty($"top {top}");
                Bare(14).ShouldBeEmpty($"top {top}");
                continue;
            }

            neck ??= throat;
            throat[1..].ShouldBe(neck[1..], $"top {top}");

            if (standing.Contains(top))
            {
                throat[0].ShouldNotBe(neck[0], $"top {top}");
            }
            else
            {
                throat[0].ShouldBe(throat[1], $"top {top}");
            }

            int[] below = [.. Bare(14).Where(x => x >= 7)];
            below.ShouldAllBe(x => x >= 8, $"top {top}");

            if (below.Length > 0)
            {
                below.ShouldContain(9, $"top {top}");
            }
        }
    }

    /// <summary>In profile the shoulder holds its place through a walk and a run, wherever the body dips or rises: only the arm below it swings. The run leans a column forward all through, so it is held to its own first frame.</summary>
    [Test]
    public void TheShoulderHoldsStillInProfile()
    {
        Appearance bald = appearance with { Hair = 0 };
        byte[] rest = Cell(painter.Paint(bald, "idle"), (int)Direction.Right, 0);
        // An average adult's torso starts at row 13, and the arm's shoulder a row below that.
        int shoulder = 14;

        // The shoulder's two rows across the torso; the outline behind it follows the arm, and the far fist's in front. A pumping arm also shades the column behind the shoulder, so the run's are read from the next column in.
        string Rows(byte[] cell, int from, int left)
            => string.Join("|", Enumerable.Range(from, 2).Select(y => Convert.ToBase64String(cell[(((y * 16) + left) * 4)..(((y * 16) + 10) * 4)])));

        foreach (string name in (string[])["walk", "run"])
        {
            CharacterStrip strip = painter.Paint(bald, name);
            byte[] start = name == "run" ? Cell(strip, (int)Direction.Right, 0) : rest;
            int left = name == "run" ? 6 : 5;

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                byte[] cell = Cell(strip, (int)Direction.Right, frame);
                Enumerable.Range(-1, 4).Any(dip => Rows(cell, shoulder + dip, left) == Rows(start, shoulder, left)).ShouldBeTrue($"{name} {frame}");
            }
        }
    }

    /// <summary>Every hairstyle with a fringe, which all but the cropped, slicked back and shaved ones have, brings it down to just above the eyes from the front, leaving at most a row of forehead under the line of the hair.</summary>
    [Test]
    public void FringesComeDownToTheBrow()
    {
        Appearance bare = appearance with { Hair = 0 };
        byte[] bald = Cell(painter.Paint(bare, "idle"), (int)Direction.Down, 0);

        foreach (int hair in Enumerable.Range(1, Wardrobe.Hairs.Count - 1).Where(hair => Wardrobe.Hairs[hair].Name is not ("Buzz" or "Spiky" or "Slicked back" or "Mohawk" or "Pompadour" or "Quiff" or "Top knot" or "Fauxhawk" or "French twist" or "Monk tonsure" or "Elder" or "Flat top" or "Undercut" or "Cornrows" or "Afro puffs" or "Bantu knots" or "Crew cut" or "High top" or "Receding" or "Low tail" or "Victory rolls")))
        {
            byte[] cell = Cell(painter.Paint(bare with { Hair = hair }, "idle"), (int)Direction.Down, 0);
            int eye = Enumerable.Range(0, 32).First(y => Enumerable.Range(0, 16).Any(x => PixelAt(cell, x, y) == Rgba.Parse("ffffff")));
            int line = Enumerable.Range(0, eye).Last(y => Enumerable.Range(6, 4).Any(x => PixelAt(cell, x, y) != PixelAt(bald, x, y)));

            (eye - line).ShouldBeLessThanOrEqualTo(2, Wardrobe.Hairs[hair].Name);
        }
    }

    /// <summary>The outline of every hairstyle fits in the cell: nothing but outline is ever drawn on the top row, even when a jump lifts the head.</summary>
    [Test]
    public void HairNeverRunsOffTheTop()
    {
        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            foreach (string name in new[] { "idle", "cheer", "walk" })
            {
                CharacterStrip strip = painter.Paint(appearance with { Hair = hair }, name);

                for (int dir = 0; dir < 4; dir++)
                {
                    for (int frame = 0; frame < strip.Frames; frame++)
                    {
                        byte[] cell = Cell(strip, dir, frame);

                        for (int x = 0; x < 16; x++)
                        {
                            if (cell[(x * 4) + 3] != 0)
                            {
                                new Rgba(cell[x * 4], cell[(x * 4) + 1], cell[(x * 4) + 2]).Luma.ShouldBeLessThanOrEqualTo(Ramp.Outline.Luma + 1f, $"hair {hair} {name} {dir} {frame}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>Every hairstyle but the buzz cut and bald head catches a few bright strands of the hair's fourth tone on the crown or beside the face (in front or in profile), never more than a handful of pixels.</summary>
    [Test]
    public void HairCatchesSparseHighlights()
    {
        for (int color = 0; color < Wardrobe.HairColors.Count; color++)
        {
            Rgba highlight = new Palette(appearance with { HairColor = color }).HairHighlight;

            for (int hair = 2; hair < Wardrobe.Hairs.Count; hair++)
            {
                CharacterStrip strip = painter.Paint(appearance with { Hair = hair, HairColor = color }, "idle");
                int front = Matching(strip, (int)Direction.Down, highlight);
                int side = Matching(strip, (int)Direction.Right, highlight);
                (front + side).ShouldBeGreaterThan(0, $"hair {hair} color {color}");
                front.ShouldBeLessThanOrEqualTo(14, $"hair {hair} color {color}");
                side.ShouldBeLessThanOrEqualTo(14, $"hair {hair} color {color} side");
            }
        }

    }

    /// <summary>A bald head, a body and a face never take the hair's highlight colour in any view or frame.</summary>
    [Test]
    public void OnlyHairIsHighlighted()
    {
        for (int color = 0; color < Wardrobe.HairColors.Count; color++)
        {
            Appearance bare = appearance with { Hair = 0, HairColor = color };
            Rgba highlight = new Palette(bare).HairHighlight;
            CharacterStrip strip = painter.Paint(bare, "walk");

            for (int dir = 0; dir < 4; dir++)
            {
                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    Matching(strip, dir, highlight, frame).ShouldBe(0, $"color {color} {dir} {frame}");
                }
            }
        }
    }

    /// <summary>Every adult body has a head that meets its neck and legs down to the foot row, and a child has a shorter body under the head it takes after.</summary>
    [Test]
    public void ProportionsFitTogether()
    {
        HeadBook heads = new();

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in new[] { false, true })
            {
                Rig rig = Rig.For(appearance with { Body = body, Child = child });
                HeadArt head = heads.For(rig.Head);

                (rig.HeadTop + head.Top + head.Front.Count).ShouldBeInRange(rig.ShoulderY, rig.ShoulderY + (child ? 1 : 0), $"{body} {child}");
                head.Side.Count.ShouldBe(head.Front.Count, body.ToString());
                rig.TorsoRows.ShouldBe(child ? 6 : 9, body.ToString());
                rig.FootY.ShouldBe(29);
            }
        }
    }

    /// <summary>Bobs, shaggy cuts, long hair and pigtails reach past the eight pixel head in front view, and no hair is ever drawn on the outer columns of the cell the head stands in, which are left for the outline: a head that leans in profile takes that cell with it.</summary>
    [Test]
    public void HairReachesPastTheHeadWithinTheCell()
    {
        HairPainter hair = new();
        PoseBook book = new();
        Pose pose = book.Frames("idle")![0];

        foreach (int style in new[] { 8, 9, 11, 12, 14 })
        {
            Appearance look = appearance with { Hair = style };
            Layer layer = hair.Over(new Scene(look, Rig.For(look), new Palette(look, null), pose, Facing.Front, new HeadBook())).ShouldNotBeNull();
            int left = Enumerable.Range(0, 16).First(x => Enumerable.Range(0, 32).Any(y => layer.Has(x, y)));
            int right = Enumerable.Range(0, 16).Last(x => Enumerable.Range(0, 32).Any(y => layer.Has(x, y)));

            left.ShouldBeLessThanOrEqualTo(3, "hair " + style);
            right.ShouldBeGreaterThanOrEqualTo(12, "hair " + style);
        }

        foreach (string name in new[] { "idle", "walk", "cheer", "hoe", "ride", "hurt" })
        {
            foreach (Pose frame in book.Frames(name)!)
            {
                for (int style = 1; style < Wardrobe.Hairs.Count; style++)
                {
                    foreach (bool child in new[] { false, true })
                    {
                        Appearance look = appearance with { Hair = style, Child = child };

                        foreach (Facing view in Enum.GetValues<Facing>())
                        {
                            Scene scene = new(look, Rig.For(look), new Palette(look, null), frame, view, new HeadBook());

                            foreach (Layer? layer in new[] { hair.Over(scene), hair.Behind(scene) })
                            {
                                for (int y = 0; y < 32; y++)
                                {
                                    (layer?.Has(scene.HeadX, y) ?? false).ShouldBeFalse($"hair {style} {name} {view}");
                                    (layer?.Has(scene.HeadX + 15, y) ?? false).ShouldBeFalse($"hair {style} {name} {view}");
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>The eyes are drawn over the hair, so no style, head or size ever hides them from the front or in profile.</summary>
    [Test]
    public void HairLeavesTheEyesClear()
    {
        for (int style = 0; style < Wardrobe.Hairs.Count; style++)
        {
            foreach (BodyType body in Enum.GetValues<BodyType>())
            {
                foreach (bool child in new[] { false, true })
                {
                    Appearance look = appearance with { Hair = style, Child = child, Body = body };
                    CharacterStrip strip = painter.Paint(look, "walk");
                    int eyeY = Rig.For(look).HeadTop + Rig.For(look).EyeRow;

                    for (int frame = 0; frame < strip.Frames; frame++)
                    {
                        // A stride raises the body a row from the front.
                        int y = eyeY + (frame % 2);
                        byte[] front = Cell(strip, (int)Direction.Down, frame);
                        PixelAt(front, 5, eyeY - (frame % 2)).ShouldBe(Rgba.Parse("ffffff"), $"hair {style} {body} {frame}");
                        PixelAt(front, 10, eyeY - (frame % 2)).ShouldBe(Rgba.Parse("ffffff"), $"hair {style} {body} {frame}");
                        PixelAt(Cell(strip, (int)Direction.Right, frame), 8, y).ShouldBe(Rgba.Parse("ffffff"), $"hair {style} {body} {frame}");
                    }
                }
            }
        }
    }

    /// <summary>A bald head is ten pixels wide with its outline from the crown to the eyes, which is what the hats are drawn to, and narrows below them to a small chin.</summary>
    [Test]
    public void TheHeadNarrowsBelowTheEyes()
    {
        byte[] cell = Cell(painter.Paint(appearance with { Hair = 0 }, "idle"), (int)Direction.Down, 0);
        int[] widths = [.. Enumerable.Range(0, 32).Select(y => Enumerable.Range(0, 16).Count(x => cell[(((y * 16) + x) * 4) + 3] != 0))];

        widths[..4].ShouldAllBe(width => width == 0);
        widths[4].ShouldBe(6);
        widths[5..7].ShouldAllBe(width => width == 8);
        widths[7..12].ShouldAllBe(width => width == 10);
        widths[12].ShouldBe(8);
    }

    /// <summary>Long hair falls to the shoulder blades and no further, so the shirt still shows from behind.</summary>
    [Test]
    public void LongHairLeavesTheShirtVisible()
    {
        Rgba shirt = Ramp.From(Wardrobe.ClothColors[appearance.OutfitColor]).Mid;

        foreach (int hair in new[] { 11, 12 })
        {
            byte[] cell = Cell(painter.Paint(appearance with { Hair = hair }, "idle"), (int)Direction.Up, 0);
            int visible = 0;

            for (int y = 17; y < 22; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int i = ((y * 16) + x) * 4;
                    visible += cell[i] == shirt.R && cell[i + 1] == shirt.G && cell[i + 2] == shirt.B ? 1 : 0;
                }
            }

            visible.ShouldBeGreaterThan(3, "hair " + hair);
        }
    }

    /// <summary>Messy hair is a wide, puffy mop and spiky hair is narrow with tall points, so the two never read as one style.</summary>
    [Test]
    public void MessyAndSpikyHairLookDifferent()
    {
        byte[] messy = Cell(painter.Paint(appearance with { Hair = 4 }, "idle"), (int)Direction.Down, 0);
        byte[] spiky = Cell(painter.Paint(appearance with { Hair = 5 }, "idle"), (int)Direction.Down, 0);
        int differing = 0;

        for (int i = 0; i < messy.Length; i += 4)
        {
            differing += messy[i] != spiky[i] || messy[i + 1] != spiky[i + 1] || messy[i + 2] != spiky[i + 2] || messy[i + 3] != spiky[i + 3] ? 1 : 0;
        }

        differing.ShouldBeGreaterThan(30);
        WidestRow(messy).ShouldBeGreaterThan(WidestRow(spiky));
    }

    /// <summary>A standing character shows bare skin where each arm ends, whatever the sleeves, so that hands read as in the reference art.</summary>
    [Test]
    public void EveryArmEndsInABareHand()
    {
        Ramp skin = Ramp.ForSkin(Rgba.Parse(Wardrobe.SkinTones[appearance.Skin]));

        for (int top = 0; top < Tops; top++)
        {
            byte[] cell = Cell(painter.Paint(Wearing(top) with { OutfitColor = 8, Body = BodyType.Masculine }, "idle"), (int)Direction.Down, 0);
            int hands = 0;

            for (int y = 15; y <= 22; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    int i = ((y * 16) + x) * 4;
                    Rgba pixel = new(cell[i], cell[i + 1], cell[i + 2], cell[i + 3]);
                    hands += pixel.A != 0 && (x <= 4 || x >= 11) && (pixel == skin.Mid || pixel == skin.Light || pixel == skin.Dark) ? 1 : 0;
                }
            }

            hands.ShouldBeGreaterThanOrEqualTo(4, $"top {top}");
        }
    }

    /// <summary>Each eye shows a pixel of white and at least two of iris on every skin tone, even the deepest, so eyes never vanish into the face.</summary>
    [Test]
    public void EyesShowWhiteAndIrisOnEverySkinTone()
    {
        Rgba white = Rgba.Parse("ffffff");

        for (int tone = 0; tone < Wardrobe.SkinTones.Count; tone++)
        {
            for (int eyes = 0; eyes < Wardrobe.EyeColors.Count; eyes++)
            {
                Appearance look = appearance with { Skin = tone, Eyes = eyes, Hair = 0 };
                Ramp skin = Ramp.ForSkin(Rgba.Parse(Wardrobe.SkinTones[tone]));
                byte[] cell = Cell(painter.Paint(look, "idle"), (int)Direction.Down, 0);

                foreach ((int from, int to) in new[] { (5, 6), (9, 10) })
                {
                    int whites = 0;
                    int others = 0;

                    for (int y = 9; y <= 10; y++)
                    {
                        for (int x = from; x <= to; x++)
                        {
                            Rgba pixel = PixelAt(cell, x, y);
                            whites += pixel == white ? 1 : 0;
                            others += pixel != white && pixel != skin.Mid && pixel != skin.Light && pixel != skin.Dark ? 1 : 0;
                        }
                    }

                    whites.ShouldBe(1, $"skin {tone} eyes {eyes} columns {from} to {to}");
                    others.ShouldBeGreaterThanOrEqualTo(2, $"skin {tone} eyes {eyes} columns {from} to {to}");
                }
            }
        }
    }

    /// <summary>A resting face has eyes and no mouth or nose, with shaded sides, and its profile is flat below the eyes.</summary>
    [Test]
    public void ARestingFaceHasOnlyEyes()
    {
        Appearance look = appearance with { Skin = 2, Hair = 0 };
        Ramp skin = Ramp.ForSkin(Rgba.Parse(Wardrobe.SkinTones[look.Skin]));
        CharacterStrip strip = painter.Paint(look, "idle");
        byte[] cell = Cell(strip, (int)Direction.Down, 0);
        byte[] side = Cell(strip, (int)Direction.Right, 0);

        // Between the eyes and down to the chin there is nothing but skin.
        for (int y = 9; y <= 11; y++)
        {
            new[] { PixelAt(cell, 7, y), PixelAt(cell, 8, y) }.ShouldAllBe(pixel => pixel == skin.Mid, y.ToString());
        }

        PixelAt(cell, 4, 9).Luma.ShouldBeLessThan(skin.Mid.Luma);
        PixelAt(cell, 11, 9).Luma.ShouldBeLessThan(skin.Mid.Luma);
        int Edge(int y)
            => Enumerable.Range(0, 16).Last(x => PixelAt(side, x, y).A > 0);

        Edge(10).ShouldBe(Edge(9));
        Edge(11).ShouldBeLessThanOrEqualTo(Edge(9));
    }

    /// <summary>Every top that leaves the waist showing has, worn with a belt, its brass buckle on the pelvis row, and the tops that hang over the hips have none.</summary>
    [Test]
    public void BareWaistsWearABelt()
    {
        Rgba brass = Rgba.Parse("e4bc4c");
        int[] covered = [3, 6, 8, 10, 11, 13, 16, 18, 19, 20, 21, 22];

        for (int top = 0; top < Tops; top++)
        {
            byte[] cell = Cell(painter.Paint(Wearing(top, worn => worn.Waist == Waistwear.Belt) with { Body = BodyType.Masculine }, "idle"), (int)Direction.Down, 0);
            int buckles = 0;

            for (int y = 19; y <= 23; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    buckles += PixelAt(cell, x, y) == brass ? 1 : 0;
                }
            }

            if (covered.Contains(top))
            {
                buckles.ShouldBe(0, $"top {top}");
            }
            else
            {
                buckles.ShouldBeGreaterThanOrEqualTo(2, $"top {top}");
            }
        }
    }

    /// <summary>Standing still nothing bobs or bends: every frame of idle is the same picture but for the blink.</summary>
    [Test]
    public void IdleHoldsStill()
    {
        CharacterStrip idle = painter.Paint(appearance, "idle");

        foreach (Direction direction in Enum.GetValues<Direction>())
        {
            byte[] first = Cell(idle, (int)direction, 0);

            for (int frame = 1; frame < idle.Frames; frame++)
            {
                byte[] cell = Cell(idle, (int)direction, frame);
                int rows = Enumerable.Range(0, 32).Count(y => !cell.AsSpan(y * 64, 64).SequenceEqual(first.AsSpan(y * 64, 64)));
                rows.ShouldBeLessThanOrEqualTo(frame == idle.Frames - 1 ? 2 : 0, $"{direction} frame {frame}");
            }
        }
    }

    /// <summary>Seen from the front the feet stick out past the legs on both sides, and a stride brings one foot in under the body while the other comes off the ground.</summary>
    [Test]
    public void FeetStickOutAndCrossInAStride()
    {
        CharacterStrip walk = painter.Paint(appearance, "walk");
        byte[] stand = Cell(walk, (int)Direction.Down, 0);

        // The legs stand close at the top and spread to the feet.
        (Extent(stand, 29).Left).ShouldBeLessThan(Extent(stand, 24).Left);
        (Extent(stand, 29).Right).ShouldBeGreaterThan(Extent(stand, 24).Right);

        foreach (int frame in new[] { 1, 3 })
        {
            byte[] stride = Cell(walk, (int)Direction.Down, frame);
            (int left, int right) = Extent(stride, 29);
            (right - left).ShouldBeLessThan(Extent(stand, 29).Right - Extent(stand, 29).Left, $"frame {frame}");
        }
    }

    /// <summary>A stride keeps one foot on the ground from the front and from behind, the feet taking turns and both views making the same picture, so that nobody hops.</summary>
    [Test]
    public void AStrideLiftsOneFootAtATime()
    {
        CharacterStrip walk = painter.Paint(appearance, "walk");

        // Which half of the picture has a foot on the lowest row.
        (bool Left, bool Right) Grounded(Direction direction, int frame)
        {
            byte[] cell = Cell(walk, (int)direction, frame);
            return (Enumerable.Range(0, 8).Any(x => cell[((30 * 16) + x) * 4 + 3] != 0), Enumerable.Range(8, 8).Any(x => cell[((30 * 16) + x) * 4 + 3] != 0));
        }

        Grounded(Direction.Up, 0).ShouldBe((true, true));

        foreach (int frame in (int[])[1, 3])
        {
            (bool left, bool right) = Grounded(Direction.Up, frame);
            left.ShouldNotBe(right, $"one foot down in frame {frame}");
            // As in Stardew Valley, the foot on the same side of the picture is down from either way.
            Grounded(Direction.Down, frame).ShouldBe((left, right), $"frame {frame}");
        }

        Grounded(Direction.Up, 1).ShouldNotBe(Grounded(Direction.Up, 3));
    }

    /// <summary>Walking away, a stride swings the arms as it does walking toward the viewer: one hangs a row lower than the other, and which one changes with each stride.</summary>
    [Test]
    public void AStrideSwingsOneArmLowerAway()
    {
        CharacterStrip walk = painter.Paint(appearance, "walk");

        // The lowest row drawn in the outer columns on either side, where the arms hang, above the feet.
        (int Left, int Right) Lowest(int frame)
        {
            byte[] cell = Cell(walk, (int)Direction.Up, frame);
            int Edge(int from, int to)
                => Enumerable.Range(0, 26).Last(y => Enumerable.Range(from, to - from).Any(x => cell[((y * 16) + x) * 4 + 3] != 0));
            return (Edge(0, 3), Edge(13, 16));
        }

        foreach (int frame in (int[])[1, 3])
        {
            (int left, int right) = Lowest(frame);
            Math.Abs(left - right).ShouldBe(1, $"frame {frame}");
        }

        (Lowest(1).Left > Lowest(1).Right).ShouldNotBe(Lowest(3).Left > Lowest(3).Right);
    }

    /// <summary>A stride is not the same picture from behind as from the front: from the front a run's arm swung toward the viewer flares out past the body and a walk's planted foot spreads its toe, while from behind the arm swung back hardly leaves the body and each foot is the square end of its leg.</summary>
    [Test]
    public void AStrideFlaresFromTheFrontButNotFromBehind()
    {
        CharacterStrip walk = painter.Paint(appearance with { Hair = 0 }, "walk");
        CharacterStrip run = painter.Paint(appearance with { Hair = 0 }, "run");

        // How many pixels of the arms reach the outermost columns, and how wide the feet are on the ground, on the lowest row.
        (int Flare, int Feet) Measure(CharacterStrip strip, Direction direction, int frame)
        {
            byte[] cell = Cell(strip, (int)direction, frame);
            bool Solid(int x, int y)
                => cell[(((y * 16) + x) * 4) + 3] != 0;
            int flare = Enumerable.Range(14, 12).Sum(y => Enumerable.Range(0, 16).Count(x => (x <= 1 || x >= 14) && Solid(x, y)));
            return (flare, Enumerable.Range(0, 16).Count(x => Solid(x, 30)));
        }

        foreach (int frame in (int[])[1, 3])
        {
            Measure(walk, Direction.Down, frame).Feet.ShouldBeGreaterThan(Measure(walk, Direction.Up, frame).Feet, $"frame {frame}");
        }

        foreach (int frame in (int[])[4, 9])
        {
            Measure(run, Direction.Down, frame).Flare.ShouldBeGreaterThan(Measure(run, Direction.Up, frame).Flare, $"frame {frame}");
        }
    }

    /// <summary>Seen from the side, walking and running keep the feet in from the edges of the cell, even in the run's leap.</summary>
    [Test]
    public void StridesInProfileStayShort()
    {
        foreach (string name in (string[])["walk", "run"])
        {
            CharacterStrip strip = painter.Paint(appearance, name);

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                byte[] cell = Cell(strip, (int)Direction.Right, frame);

                for (int y = 24; y < 31; y++)
                {
                    foreach (int x in (int[])[0, 15])
                    {
                        cell[(((y * 16) + x) * 4) + 3].ShouldBe((byte)0, $"{name} {frame} at {x}, {y}");
                    }
                }
            }
        }
    }

    /// <summary>A feminine body's arm swung back in profile stays close to the narrow torso, so that no hand or elbow stands out behind the hips like a hip of its own.</summary>
    [Test]
    public void AFeminineHandSwungBackDoesNotStandOutBehindTheHips()
    {
        foreach ((string name, int columns) in ((string, int)[])[("walk", 3), ("run", 2)])
        {
            CharacterStrip strip = painter.Paint(appearance with { Body = BodyType.Feminine, Hair = 0 }, name);

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                byte[] cell = Cell(strip, (int)Direction.Right, frame);

                for (int y = 18; y < 26; y++)
                {
                    for (int x = 0; x < columns; x++)
                    {
                        cell[(((y * 16) + x) * 4) + 3].ShouldBe((byte)0, $"{name} {frame} at {x}, {y}");
                    }
                }
            }
        }
    }

    /// <summary>In profile an arm swung back on a walk or a run stays close behind the body, never reaching the cell's back edge.</summary>
    [Test]
    public void ArmsSwingShortBehindInProfile()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (string name in (string[])["walk", "run"])
            {
                CharacterStrip strip = painter.Paint(appearance with { Body = body }, name);

                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    byte[] cell = Cell(strip, (int)Direction.Right, frame);

                    for (int y = 12; y < 24; y++)
                    {
                        cell[((y * 16) * 4) + 3].ShouldBe((byte)0, $"{body} {name} {frame} at 0, {y}");
                    }
                }
            }
        }
    }

    /// <summary>In profile the resting arm hangs straight down the middle of the body: behind it are the line of the back, which is straight too, and a column of the back itself.</summary>
    [Test]
    public void TheRestingArmHangsStraightInProfile()
    {
        byte[] cell = Cell(painter.Paint(appearance, "idle"), (int)Direction.Right, 0);
        Rgba skin = new Palette(appearance, null).Skin.Mid;
        int[] rows = [.. Enumerable.Range(16, 4)];
        int[] backs = [.. rows.Select(y => Enumerable.Range(0, 16).First(x => cell[((y * 16) + x) * 4 + 3] != 0))];
        int[] arms = [.. rows.Select(y => Enumerable.Range(0, 16).First(x => PixelAt(cell, x, y) == skin))];

        backs.Distinct().Count().ShouldBe(1, string.Join(",", backs));
        arms.Distinct().Count().ShouldBe(1, string.Join(",", arms));
        (arms[0] - backs[0]).ShouldBe(2);
    }

    /// <summary>Seen from the side a walk's stride comes down on the leading heel with the knees bent a little and the trailing heel up, and the arms swing whole from the shoulder rather than pumping.</summary>
    [Test]
    public void AProfileStrideStandsOnBothFeet()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("walk")!;

        foreach ((Pose pose, bool right) in ((Pose, bool)[])[(frames[1], true), (frames[3], false)])
        {
            (right ? pose.ProfileFootR : pose.ProfileFootL)!.Value.U.ShouldBe(0f);
            (right ? pose.ProfileFootL : pose.ProfileFootR)!.Value.U.ShouldBeGreaterThan(0f);
            pose.KneeR.ShouldNotBeNull();
            pose.KneeL.ShouldNotBeNull();
            pose.PumpR.ShouldBeNull();
            pose.PumpL.ShouldBeNull();
        }
    }

    /// <summary>Seen from the side, an arm that reaches starts a column behind where it hangs, against the line of the back and never past it, so that it shows longer than the pose's reach from the middle.</summary>
    [Test]
    public void AReachingArmInProfileStartsAtTheBack()
    {
        Scene scene = new(appearance, Rig.For(appearance), new Palette(appearance, null), new Pose { HandR = new(5f, 0f) }, Facing.Side, new HeadBook());

        ((float X, float Y) shoulder, (float X, float Y) hand) = new ArmPainter(new TopPainter()).Points(scene, true);

        (hand.X - shoulder.X).ShouldBeGreaterThan(5f);
        (shoulder.X - 1f).ShouldBeGreaterThanOrEqualTo(scene.BackX(1));
    }

    /// <summary>Both hands are on the watering can from the front, and the can is held out from behind.</summary>
    [Test]
    public void WateringTakesBothHands()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("water")!;

        frames.ShouldAllBe(pose => pose.HandR.S < 0f && pose.HandL.S == pose.HandR.S);
        frames.ShouldAllBe(pose => pose.FromBehind!.HandR.S > 0f);
    }

    /// <summary>A masculine body's arms hang straight beside the torso down to the hands, which round off a pixel narrower at the end, with the shirt showing between them.</summary>
    [Test]
    public void ArmsHangStraightBesideTheTorso()
    {
        Appearance look = appearance with { Hair = 0, OutfitColor = 9 };
        byte[] cell = Cell(painter.Paint(look, "idle"), (int)Direction.Down, 0);
        Ramp shirt = Ramp.From(Wardrobe.ClothColors[look.OutfitColor]);

        foreach (int row in (int[])[17, 18, 19, 20])
        {
            (Extent(cell, row).Left, Extent(cell, row).Right).ShouldBe((2, 13), $"arm {row}");
        }

        (Extent(cell, 21).Left, Extent(cell, 21).Right).ShouldBe((3, 12), "hands");
        Enumerable.Range(6, 4).Count(x => PixelAt(cell, x, 17) == shirt.Mid || PixelAt(cell, x, 17) == shirt.Dark || PixelAt(cell, x, 17) == shirt.Light).ShouldBe(4);
    }

    /// <summary>Seen from behind, what the hands do in front of the body is hidden by it.</summary>
    [Test]
    public void HandsInFrontAreHiddenFromBehind()
    {
        Appearance look = Wearing(1) with { Hair = 0 };
        Ramp skin = Ramp.ForSkin(Rgba.Parse(Wardrobe.SkinTones[look.Skin]));

        foreach (string name in new[] { "idle", "use", "gift", "eat" })
        {
            CharacterStrip strip = painter.Paint(look, name);

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                byte[] cell = Cell(strip, (int)Direction.Up, frame);

                for (int y = 15; y < 22; y++)
                {
                    for (int x = 5; x < 11; x++)
                    {
                        PixelAt(cell, x, y).ShouldNotBe(skin.Mid, $"{name} {frame} at {x},{y}");
                    }
                }
            }
        }
    }

    /// <summary>The line around a part is a darker shade of it, however deep the skin, and never a single black for everything.</summary>
    [Test]
    public void EveryOutlineIsDarkerThanWhatItOutlines()
    {
        foreach (string tone in Wardrobe.SkinTones)
        {
            Ramp skin = Ramp.ForSkin(Rgba.Parse(tone));
            skin.Dark.Luma.ShouldBeLessThan(skin.Mid.Luma, tone);
            skin.Line.Luma.ShouldBeLessThan(skin.Dark.Luma, tone);
            skin.Soft.Luma.ShouldBeLessThan(skin.Mid.Luma, tone);
            skin.Dimmed().Mid.Luma.ShouldBeLessThan(skin.Mid.Luma, tone);
        }

        foreach (string color in Wardrobe.HairColors.Concat(Wardrobe.ClothColors))
        {
            Ramp ramp = Ramp.From(color);
            ramp.Line.Luma.ShouldBeLessThan(ramp.Mid.Luma, color);
            ramp.Soft.Luma.ShouldBeLessThan(ramp.Mid.Luma, color);
        }

        for (int tone = 0; tone < Wardrobe.SkinTones.Count; tone++)
        {
            Rgba skin = Rgba.Parse(Wardrobe.SkinTones[tone]);
            byte[] cell = Cell(painter.Paint(appearance with { Skin = tone, Hair = 0 }, "idle"), (int)Direction.Down, 0);

            foreach (int y in new[] { 6, 8, 10 })
            {
                PixelAt(cell, Extent(cell, y).Left, y).Luma.ShouldBeLessThan(skin.Luma, $"skin {tone} row {y}");
                PixelAt(cell, Extent(cell, y).Right, y).Luma.ShouldBeLessThan(skin.Luma, $"skin {tone} row {y}");
            }
        }
    }

    private static (int Left, int Right) Extent(byte[] cell, int row)
    {
        int[] xs = [.. Enumerable.Range(0, 16).Where(x => cell[(((row * 16) + x) * 4) + 3] != 0)];

        return (xs[0], xs[^1]);
    }

    private static (int X, int Y)[] Inked(byte[] cell, Rgba ink)
        => [.. Enumerable.Range(0, 32).SelectMany(y => Enumerable.Range(0, 16).Select(x => (X: x, Y: y))).Where(at => PixelAt(cell, at.X, at.Y) == ink)];

    private int FootwearRows(Appearance look, string animation, Direction direction, int frame)
        => FootwearRows(painter.Paint(look, animation), look, direction, frame);

    private static int FootwearRows(CharacterStrip strip, Appearance look, Direction direction, int frame)
    {
        Ramp shoe = new Palette(look, null).Shoe;
        byte[] cell = Cell(strip, (int)direction, frame);

        return Enumerable.Range(26, 6).Count(y => Enumerable.Range(0, 16).Any(x => PixelAt(cell, x, y) == shoe.Light || PixelAt(cell, x, y) == shoe.Mid));
    }

    private static Rgba PixelAt(byte[] cell, int x, int y)
    {
        int i = ((y * 16) + x) * 4;

        return new Rgba(cell[i], cell[i + 1], cell[i + 2], cell[i + 3]);
    }

    private static int WidestRow(byte[] cell)
    {
        int widest = 0;

        for (int y = 0; y < 12; y++)
        {
            int count = 0;

            for (int x = 0; x < 16; x++)
            {
                count += cell[(((y * 16) + x) * 4) + 3] != 0 ? 1 : 0;
            }

            widest = Math.Max(widest, count);
        }

        return widest;
    }

    private static byte[] Cell(CharacterStrip strip, int direction, int frame)
    {
        byte[] cell = new byte[16 * 32 * 4];

        for (int y = 0; y < 32; y++)
        {
            Array.Copy(strip.Pixels, ((((direction * 32) + y) * strip.Frames * 16) + (frame * 16)) * 4, cell, y * 16 * 4, 16 * 4);
        }

        return cell;
    }

    /// <summary>A fishing line hangs from the rod's tip to a red and white bobber in every frame of the cast, the wait and the reel.</summary>
    [Test]
    public void TheRodHasALineAndABobber()
    {
        foreach (string animation in (string[])["cast", "wait", "reel"])
        {
            CharacterStrip strip = painter.Paint(appearance, animation, null, "rod");

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                int line = animation == "cast" && frame == 0 ? 0 : 1;
                Count(strip, frame, 0xe0, 0x44, 0x3c).ShouldBe(line, $"{animation} frame {frame}");
                Count(strip, frame, 0xfa, 0xfa, 0xf2).ShouldBe(line, $"{animation} frame {frame}");
                (Count(strip, frame, 0xec, 0xe8, 0xda) > 2).ShouldBe(line == 1, $"{animation} frame {frame}");
            }
        }

        painter.Paint(appearance, "hoe", null, "hoe").Tools.ShouldNotBeNull();
        Count(painter.Paint(appearance, "hoe", null, "hoe"), 2, 0xe0, 0x44, 0x3c).ShouldBe(0);
    }

    /// <summary>The watering can pours droplets only once it is tipped, more of them as it tips further.</summary>
    [Test]
    public void TheWateringCanPours()
    {
        CharacterStrip strip = painter.Paint(appearance, "water", null, "watering_can");
        int[] drops = [.. Enumerable.Range(0, strip.Frames).Select(frame => Count(strip, frame, 0xdf, 0xf4, 0xff) + Count(strip, frame, 0x6c, 0xb8, 0xf0))];

        drops[0].ShouldBe(0);
        drops[1].ShouldBeGreaterThan(0);
        drops[2].ShouldBeGreaterThan(drops[1]);
        drops[3].ShouldBeLessThan(drops[2]);
    }

    /// <summary>A seated or riding figure brings its knees forward, so that in profile the legs reach further ahead than a standing figure's.</summary>
    [Test]
    public void SeatedKneesComeForward()
    {
        foreach (string animation in (string[])["sit", "ride"])
        {
            CharacterStrip seated = painter.Paint(appearance, animation);
            CharacterStrip standing = painter.Paint(appearance, "idle");
            Front(seated).ShouldBeGreaterThan(Front(standing) + 1, animation);
        }
    }

    /// <summary>From the front and the back the rod leaves the hand to the side, so it never lies across the eyes.</summary>
    [Test]
    public void TheRodPointsOutwardFromTheBody()
    {
        foreach (string animation in (string[])["cast", "wait", "reel"])
        {
            CharacterStrip strip = painter.Paint(appearance, animation, null, "rod");

            for (int frame = 0; frame < strip.Frames; frame++)
            {
                ToolPixelsOverTheFace(strip, 0, frame).ShouldBe(0, $"{animation} {frame}");
            }
        }

        PoseBook book = new();
        book.Frames("cast")!.Concat(book.Frames("wait")!).Concat(book.Frames("reel")!).ShouldAllBe(pose => pose.ToolDir.S > 0.5f);
    }

    /// <summary>Facing the viewer, no tool or weapon painted before the body lies over the eyes in any frame, on any body: it goes up beside the head and comes down before the chest. A weapon shown as its picture, turned from the hand the way the stroke points, stays off them too.</summary>
    [Test]
    public void HeldToolsNeverCrossTheEyesFacingTheViewer()
    {
        (string Animation, string Tool)[] held =
        [
            ("hoe", "hoe"), ("axe", "axe"), ("pickaxe", "pickaxe"), ("water", "watering_can"), ("slash", "sword"), ("slash", "khopesh"), ("hammer", "war_hammer"),
            ("thrust", "spear"), ("net", "net"), ("cast", "rod"), ("wait", "rod"), ("reel", "rod"), ("catch", "rod"), ("roast", "skewer_corn"),
        ];

        foreach (Appearance who in new[] { appearance, new Appearance { Body = BodyType.Feminine }, new Appearance { Child = true } })
        {
            foreach ((string animation, string tool) in held)
            {
                CharacterStrip strip = painter.Paint(who, animation, null, tool);

                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    FrameAnchors anchors = strip.Anchors[((int)Direction.Down * strip.Frames) + frame];

                    if (anchors.ToolVisible && !anchors.ToolBehind)
                    {
                        ToolPixelsOverTheFace(strip, (int)Direction.Down, frame).ShouldBe(0, $"{who.Body} {(who.Child ? "child " : "")}{animation} {tool} {frame}");
                    }

                    // A weapon without a prop is its picture, which runs from the hand the way the anchor turns it.
                    if (animation is "slash" or "hammer" or "thrust")
                    {
                        float turn = (anchors.ToolAngle + 45f) * MathF.PI / 180f;

                        for (int along = 2; along < 16; along++)
                        {
                            float x = anchors.HandX + 0.5f + (along * MathF.Sin(turn));
                            float y = anchors.HandY + 0.5f - (along * MathF.Cos(turn));
                            bool eyes = x >= anchors.HeadX - 3 && x < anchors.HeadX + 3 && y >= anchors.HeadY + 5 && y < anchors.HeadY + 7;
                            eyes.ShouldBeFalse($"{who.Body} {(who.Child ? "child " : "")}{animation} {frame} turns a picture across the eyes");
                        }
                    }
                }
            }
        }
    }

    /// <summary>The cast winds the rod up behind the shoulder with no line out, then swings it forward, so that in profile the tip and the line are ahead of the hand, on the side the bobber lands.</summary>
    [Test]
    public void TheCastSwingsTheRodForward()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("cast")!;
        frames[0].Line.ShouldBe(0f);
        frames[0].ToolDir.F.ShouldBeLessThan(0f);
        frames.Skip(1).ShouldAllBe(pose => pose.Line > 0f && pose.ToolDir.F > 0.5f);

        CharacterStrip strip = painter.Paint(appearance, "cast", null, "rod");

        foreach (Direction direction in (Direction[])[Direction.Left, Direction.Right])
        {
            float forward = direction == Direction.Right ? 1f : -1f;

            for (int frame = 1; frame < strip.Frames; frame++)
            {
                int hand = strip.Anchors[((int)direction * strip.Frames) + frame].HandX + 8;
                (int first, int last) = ThreadColumns(strip, (int)direction, frame);
                (forward > 0f ? first : -last).ShouldBeGreaterThanOrEqualTo(forward > 0f ? hand : -hand, $"{direction} frame {frame} hangs the line behind the hand");
            }
        }
    }

    /// <summary>However long the hair, a sword stroke in profile never lifts any of it above the crown, which rises only as far as the body itself does at the top of the wind-up, so that nothing but the weapon reads as a blade.</summary>
    [Test]
    public void SwordSwingsKeepTailsHanging()
    {
        foreach (int hair in (int[])[11, 12, 13, 14, 16])
        {
            Appearance look = appearance with { Hair = hair, HairColor = 11 };
            CharacterStrip idle = painter.Paint(look, "idle");
            int rest = TopRow(Cell(idle, (int)Direction.Right, 0));
            int crown = idle.Anchors[(int)Direction.Right * idle.Frames].HeadY;

            foreach (string name in (string[])["slash", "hammer"])
            {
                CharacterStrip strip = painter.Paint(look, name);

                foreach (Direction direction in (Direction[])[Direction.Left, Direction.Right])
                {
                    for (int frame = 0; frame < strip.Frames; frame++)
                    {
                        int rise = Math.Max(0, crown - strip.Anchors[((int)direction * strip.Frames) + frame].HeadY);

                        TopRow(Cell(strip, (int)direction, frame)).ShouldBeGreaterThanOrEqualTo(rest - rise, $"hair {hair} {name} {direction} {frame}");
                    }
                }
            }
        }
    }

    /// <summary>A gift is offered with both hands in front of the belly, not crossed over it, and ends with a small bow.</summary>
    [Test]
    public void AGiftIsOfferedWithBothHandsAndABow()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("gift")!;
        frames.ShouldAllBe(pose => pose.HandR.S >= -2f && pose.HandR.S <= 0f && pose.HandL.S >= -2f && pose.HandL.S <= 0f);
        frames.ShouldAllBe(pose => pose.HandR.F > 0f && pose.HandL.F > 0f);
        frames[^1].Crouch.ShouldBeGreaterThan(0f);
        frames[^1].HeadF.ShouldBeGreaterThan(frames[0].HeadF);
    }

    /// <summary>Picking something up crouches to take it, then lifts it past the chest and holds it over the head.</summary>
    [Test]
    public void PickingUpLiftsOverTheHead()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("pickup")!;

        frames[0].Crouch.ShouldBe(frames.Max(pose => pose.Crouch));
        frames.Select(pose => pose.HandR.U).ShouldBeInOrder();
        frames[^1].HandR.U.ShouldBeGreaterThan(4f);
        frames[^1].Crouch.ShouldBe(0f);
        frames[2].FootR.U.ShouldBeGreaterThan(0f);
        frames.ShouldAllBe(pose => !pose.ToolVisible);
    }

    /// <summary>A sword and a club chop from over the head down into a crouch with the feet set wide.</summary>
    [Test]
    public void AChopDropsIntoAWideCrouch()
    {
        foreach (string name in (string[])["slash", "hammer"])
        {
            IReadOnlyList<Pose> frames = new PoseBook().Frames(name)!;

            frames[0].HandR.U.ShouldBeGreaterThan(3f, name);
            frames[^1].HandR.U.ShouldBeLessThan(-2f, name);
            frames[^1].Crouch.ShouldBeGreaterThan(frames[0].Crouch, name);
            frames[^1].FootR.S.ShouldBeGreaterThan(frames[0].FootR.S, name);
        }
    }

    /// <summary>A hit throws the head back with the eyes shut and squashes the body down for a single frame.</summary>
    [Test]
    public void HurtLeansBackAndSquashesForOneFrame()
    {
        IReadOnlyList<Pose> frames = new PoseBook().Frames("hurt")!;
        frames.ShouldAllBe(pose => pose.Eyes == EyeState.Closed && pose.Lean < 0f);
        frames.Count(pose => pose.Crouch > 0f).ShouldBe(1);
        frames[0].Crouch.ShouldBeGreaterThan(0f);
    }

    // How many columns are painted anywhere in some rows of one frame.
    private static int Width(byte[] cell, int top, int bottom)
        => Enumerable.Range(0, 16).Count(x => Enumerable.Range(top, bottom - top + 1).Any(y => cell[(((y * 16) + x) * 4) + 3] != 0));

    private static int Front(CharacterStrip strip)
        => Enumerable.Range(0, 16).Last(x => Enumerable.Range(24, 7).Any(y => strip.Pixels[((((2 * 32) + y) * strip.Frames * 16) + x) * 4 + 3] != 0));

    private static int Count(CharacterStrip strip, int frame, int red, int green, int blue)
    {
        int count = 0;

        for (int y = 0; y < strip.ToolHeight; y++)
        {
            for (int x = 0; x < strip.ToolWidth; x++)
            {
                int at = ((((2 * strip.ToolHeight) + y) * strip.Frames * strip.ToolWidth) + (frame * strip.ToolWidth) + x) * 4;
                count += strip.Tools![at + 3] != 0 && strip.Tools[at] == red && strip.Tools[at + 1] == green && strip.Tools[at + 2] == blue ? 1 : 0;
            }
        }

        return count;
    }

    // Counts the pixels of the held tool that lie over the two rows of the eyes, from the outer edge of one eye to that of the other, seen from the front.
    private static int ToolPixelsOverTheFace(CharacterStrip strip, int direction, int frame)
    {
        FrameAnchors anchors = strip.Anchors[(direction * strip.Frames) + frame];
        int margin = (strip.ToolWidth - 16) / 2;
        int count = 0;

        for (int y = anchors.HeadY + 5; y <= anchors.HeadY + 6; y++)
        {
            for (int x = anchors.HeadX - 3; x <= anchors.HeadX + 2; x++)
            {
                int at = ((((direction * strip.ToolHeight) + y + margin) * strip.Frames * strip.ToolWidth) + (frame * strip.ToolWidth) + x + margin) * 4;
                count += strip.Tools![at + 3] != 0 ? 1 : 0;
            }
        }

        return count;
    }

    private static int TopRow(byte[] cell)
        => Enumerable.Range(0, 32).First(y => Enumerable.Range(0, 16).Any(x => cell[(((y * 16) + x) * 4) + 3] != 0));

    // The first painted column of a frame as it is drawn, margins and all, in its rows above one: a column left of the figure's own sixteen is negative.
    private static int FirstColumn(CharacterStrip strip, Direction direction, int frame, int rows)
    {
        int width = CharacterStrip.CellWidth;

        return Enumerable.Range(0, width).First(x => Enumerable.Range(0, rows).Any(y => strip.Wide[((((((int)direction * 32) + y) * strip.Frames * width) + (frame * width) + x) * 4) + 3] != 0)) - CharacterStrip.Margin;
    }

    private static (int First, int Last) ThreadColumns(CharacterStrip strip, int direction, int frame)
    {
        List<int> columns = [];

        for (int y = 0; y < strip.ToolHeight; y++)
        {
            for (int x = 0; x < strip.ToolWidth; x++)
            {
                int at = ((((direction * strip.ToolHeight) + y) * strip.Frames * strip.ToolWidth) + (frame * strip.ToolWidth) + x) * 4;

                if (strip.Tools![at + 3] != 0 && strip.Tools[at] == 0xec && strip.Tools[at + 1] == 0xe8 && strip.Tools[at + 2] == 0xda)
                {
                    columns.Add(x);
                }
            }
        }

        return (columns.Min(), columns.Max());
    }

    private static int Matching(CharacterStrip strip, int dir, Rgba color, int frame = 0)
    {
        byte[] cell = Cell(strip, dir, frame);
        int count = 0;

        for (int i = 0; i < cell.Length; i += 4)
        {
            if (cell[i + 3] != 0 && new Rgba(cell[i], cell[i + 1], cell[i + 2]) == color)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Walking toward the viewer, each hand keeps its columns and joins the body, never moves more than a row between frames, and the arm swinging forward hangs a row lower than the one swinging back, opposite the leg that steps forward.</summary>
    [Test]
    public void WalkingTowardTheViewerSwingsTheArmsAgainstTheLegs()
    {
        foreach (BodyType body in new[] { BodyType.Masculine, BodyType.Feminine })
        {
            foreach (int skin in new[] { 0, 2, 5 })
            {
                Appearance look = appearance with { Body = body, Skin = skin, Hair = 0, Outfit = 0, OutfitColor = 5, OutfitColor2 = 12, OutfitColor3 = 7 };
                CharacterStrip strip = painter.Paint(look, "walk");
                Palette palette = new(look, null);
                Rgba shoe = palette.Shoe.Mid;
                (int Left, int Right)[] columns = new (int, int)[strip.Frames];
                (int Left, int Right)[] hands = new (int, int)[strip.Frames];
                (int Left, int Right)[] feet = new (int, int)[strip.Frames];

                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    Rgba At(int x, int y)
                    {
                        int at = (((y * strip.Frames * 16) + (frame * 16) + x) * 4);

                        return new Rgba(strip.Pixels[at], strip.Pixels[at + 1], strip.Pixels[at + 2], strip.Pixels[at + 3]);
                    }

                    int Hand(bool left)
                    {
                        List<(int X, int Y)> found = [.. Enumerable.Range(19, 6).SelectMany(y => Enumerable.Range(left ? 0 : 8, 8).Select(x => (X: x, Y: y))).Where(point => At(point.X, point.Y) == palette.Skin.Mid)];

                        found.ShouldNotBeEmpty($"{body} skin {skin} frame {frame} has a hand on the {(left ? "left" : "right")}");

                        foreach ((int x, int y) in found)
                        {
                            for (int column = left ? x : 8; column <= (left ? 7 : x); column++)
                            {
                                (At(column, y).A != 0).ShouldBeTrue($"{body} skin {skin} frame {frame} hand at {x},{y} joins the body");
                            }
                        }

                        int outer = left ? found.Min(point => point.X) : found.Max(point => point.X);
                        columns[frame] = left ? (outer, columns[frame].Right) : (columns[frame].Left, outer);

                        return found.Max(point => point.Y);
                    }

                    int Foot(bool left)
                        => Enumerable.Range(24, 8).Last(y => Enumerable.Range(left ? 0 : 8, 8).Any(x => At(x, y) == shoe));

                    hands[frame] = (Hand(true), Hand(false));
                    feet[frame] = (Foot(true), Foot(false));
                }

                for (int frame = 0; frame < strip.Frames; frame++)
                {
                    int next = (frame + 1) % strip.Frames;
                    Math.Abs(hands[frame].Left - hands[next].Left).ShouldBeLessThanOrEqualTo(1, $"{body} skin {skin} left hand frames {frame} and {next}");
                    Math.Abs(hands[frame].Right - hands[next].Right).ShouldBeLessThanOrEqualTo(1, $"{body} skin {skin} right hand frames {frame} and {next}");
                }

                for (int frame = 1; frame < strip.Frames; frame++)
                {
                    columns[frame].Left.ShouldBe(columns[0].Left, $"{body} skin {skin} left hand column in frame {frame}");
                    columns[frame].Right.ShouldBe(columns[0].Right, $"{body} skin {skin} right hand column in frame {frame}");
                }

                foreach (int frame in new[] { 1, 3 })
                {
                    bool leftLegLeads = feet[frame].Left > feet[frame].Right;
                    (int forward, int back) = leftLegLeads ? (hands[frame].Right, hands[frame].Left) : (hands[frame].Left, hands[frame].Right);
                    forward.ShouldBe(back + 1, $"{body} skin {skin} frame {frame}: the arm opposite the leading leg hangs a row lower");
                }

                hands[0].Left.ShouldBe(hands[0].Right);
                hands[2].Left.ShouldBe(hands[2].Right);
            }
        }
    }

    private static (int Top, int Bottom) Extent(CharacterStrip strip)
    {
        int top = 32;
        int bottom = -1;

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (strip.Pixels[((y * strip.Frames * 16) + x) * 4 + 3] != 0)
                {
                    top = Math.Min(top, y);
                    bottom = Math.Max(bottom, y);
                }
            }
        }

        return (top, bottom);
    }

    // The cuts of top the outfits are made from, each worn by the first outfit that has it.
    private int Tops => Wardrobe.Outfits.Max(outfit => ChoiceCases.Of(outfit).Max(cut => outfit.Wear(cut).Top)) + 1;

    // The first look with a cut of top, or the first of them that is worn the way a test wants where there is one: a cut may only come in an outfit whose usual look has a tie at the throat or no belt.
    private Appearance Wearing(int top, Func<OutfitVariant, bool>? wanted = null)
    {
        (int outfit, Choices variant) = Wardrobe.Outfits.SelectMany((info, index) => ChoiceCases.Of(info).Select(cut => (Index: index, Cut: cut, Worn: info.Wear(cut)))).Where(entry => entry.Worn.Top == top).OrderBy(entry => wanted is null || wanted(entry.Worn) ? 0 : 1).Select(entry => (entry.Index, entry.Cut)).First();

        return appearance.Dressed(outfit) with { OutfitChoices = variant };
    }
}
