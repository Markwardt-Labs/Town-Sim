namespace Markwardt.TownSim;

/// <summary>Cheap guards on how every option of every axis of every hairstyle is painted: each changes something, only where it plausibly can, leaves no stray pixel, and always paints the same.</summary>
internal sealed class HairQualityTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();

    /// <summary>Every option that goes with the usual way of wearing a hairstyle looks different from every other option of its axis, from the front, the back and in profile.</summary>
    [Test]
    public void EveryOptionOfAnAxisLooksDifferent()
    {
        List<string> problems = [];

        foreach ((HairInfo info, int hair, BodyType body) in Styled())
        {
            for (int axis = 0; axis < info.Axes.Count; axis++)
            {
                Dictionary<string, string> seen = [];

                for (int option = 0; option < info.Axes[axis].Options.Count; option++)
                {
                    Choices choices = Choices.Usual.With(axis, option);

                    if (!info.Compatible(choices) || (info.Axes[axis].Options[option].Fit & body.Shown) == Presentation.None)
                    {
                        continue;
                    }

                    string key = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(painter.Paint(Look(hair, body, choices), "idle").Pixels));
                    string name = info.Axes[axis].Options[option].Name;

                    if (seen.TryGetValue(key, out string? twin) && !Exempt(info, axis, name, twin))
                    {
                        problems.Add($"{info.Name} {body} {info.Axes[axis].Name}: {name} looks like {twin}");
                    }

                    seen[key] = name;
                }
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>Each option changes only the head and what hangs from it, and nothing reaches outside the cell.</summary>
    [Test]
    public void EveryOptionChangesOnlyWhereItBelongs()
    {
        List<string> problems = [];

        foreach ((HairInfo info, int hair, BodyType body) in Styled())
        {
            Rig rig = Rig.For(new Appearance { Body = body });
            CharacterStrip baseline = painter.Paint(Look(hair, body, Choices.Usual), "idle");

            for (int axis = 0; axis < info.Axes.Count; axis++)
            {
                bool hangs = info.Axes[axis].Name is "Length" or "Ties" or "Braids" or "Streaks" || (info.Axes[axis].Name == "Side" && info.Name.Contains("raid"));
                int last = hangs ? 31 : rig.HeadTop + 11;

                for (int option = 1; option < info.Axes[axis].Options.Count; option++)
                {
                    Choices choices = Choices.Usual.With(axis, option);

                    if (!info.Compatible(choices))
                    {
                        continue;
                    }

                    CharacterStrip strip = painter.Paint(Look(hair, body, choices), "idle");

                    for (int direction = 0; direction < 4; direction++)
                    {
                        for (int y = last + 1; y < 32; y++)
                        {
                            for (int x = 0; x < 16; x++)
                            {
                                int at = ((((direction * 32) + y) * strip.Frames * 16) + x) * 4;

                                if (!strip.Pixels.AsSpan(at, 4).SequenceEqual(baseline.Pixels.AsSpan(at, 4)))
                                {
                                    problems.Add($"{info.Name} {body} {info.Axes[axis].Name}: {info.Axes[axis].Options[option].Name} changes row {y} in direction {direction}");
                                }
                            }
                        }
                    }

                    if (OutsideTheCell(strip) > 0)
                    {
                        problems.Add($"{info.Name} {body} {info.Axes[axis].Name}: {info.Axes[axis].Options[option].Name} paints outside the cell");
                    }
                }
            }
        }

        problems.Distinct().ShouldBeEmpty();
    }

    /// <summary>No pixel of any option stands alone, with nothing at all around it, in a standing or a walking frame.</summary>
    [Test]
    public void NoOptionLeavesAStrayPixel()
    {
        foreach ((HairInfo info, int hair, BodyType body) in Styled())
        {
            foreach (Choices choices in ChoiceCases.Of(info))
            {
                foreach (string animation in (string[])["idle", "walk"])
                {
                    CharacterStrip strip = painter.Paint(Look(hair, body, choices), animation);
                    (int X, int Y, int Direction, int Frame)? stray = Stray(strip);

                    stray.ShouldBeNull($"{info.Name} {body} {ChoiceCases.Name(info, choices)} {animation} {stray}");
                }
            }
        }
    }

    /// <summary>Random combinations that go together paint the same twice, as a grown-up and as a child, in a standing and a walking frame, in light and dark hair, and never throw.</summary>
    [Test]
    public void RandomCombinationsPaintTheSameTwice()
    {
        Random random = new(7);

        foreach ((HairInfo info, int hair, BodyType body) in Styled())
        {
            for (int round = 0; round < 12; round++)
            {
                Choices choices = info.Drawn(random, body.Shown, 0.3);
                Appearance look = Look(hair, body, choices) with { Child = round % 4 == 3, HairColor = new[] { 0, 6, 12, 13 }[round % 4] };

                info.Valid(choices).ShouldBeTrue(info.Name);

                foreach (string animation in (string[])["idle", "walk"])
                {
                    CharacterStrip first = painter.Paint(look, animation);

                    first.Pixels.ShouldBe(painter.Paint(look, animation).Pixels, $"{info.Name} {look.Code}");
                    (int X, int Y, int Direction, int Frame)? stray = Stray(first);
                    stray.ShouldBeNull($"{info.Name} {look.Code} {animation} {stray}");
                    OutsideTheCell(first).ShouldBe(0, $"{info.Name} {look.Code} {animation}");
                }
            }
        }
    }

    /// <summary>Hair never covers the eyes except where an option says it hangs over one, and then only that eye, in the view that shows it.</summary>
    [Test]
    public void OnlyAnOverEyeFringeHidesAnEye()
    {
        for (int hair = 1; hair < Wardrobe.Hairs.Count; hair++)
        {
            HairInfo info = Wardrobe.Hairs[hair];

            foreach (Choices choices in ChoiceCases.Of(info))
            {
                Appearance look = Look(hair, BodyType.Feminine, choices);
                CharacterStrip strip = painter.Paint(look, "idle");
                Rig rig = Rig.For(look);

                if (ChoiceCases.Name(info, choices).Contains("Eye patch"))
                {
                    continue;
                }

                int eyeY = rig.HeadTop + rig.EyeRow;
                bool front = EyesShown(strip, 0, eyeY);

                (look.Hairdo.Cover == EyeCover.None).ShouldBe(front, $"{info.Name} {ChoiceCases.Name(info, choices)}");
            }
        }
    }

    private bool EyesShown(CharacterStrip strip, int direction, int eyeY)
    {
        int shown = 0;

        foreach (int x in (int[])[5, 10])
        {
            int at = ((((direction * 32) + eyeY) * strip.Frames * 16) + x) * 4;
            shown += strip.Pixels[at] > 200 && strip.Pixels[at + 1] > 200 && strip.Pixels[at + 2] > 200 ? 1 : 0;
        }

        return shown == 2;
    }

    private IEnumerable<(HairInfo Info, int Hair, BodyType Body)> Styled()
    {
        for (int hair = 1; hair < Wardrobe.Hairs.Count; hair++)
        {
            foreach (BodyType body in Enum.GetValues<BodyType>())
            {
                if ((Wardrobe.Hairs[hair].Fit & body.Shown) != Presentation.None)
                {
                    yield return (Wardrobe.Hairs[hair], hair, body);
                }
            }
        }
    }

    // Pairs that cannot look different: a tied-up hairstyle that already has the tail an option names, and the sides of a style that has no hair there.
    private bool Exempt(HairInfo info, int axis, string option, string twin)
        => false;

    private Appearance Look(int hair, BodyType body, Choices choices)
        => new() { Body = body, Hair = hair, HairChoices = choices, Skin = 2, HairColor = 2 };

    private int OutsideTheCell(CharacterStrip strip)
    {
        int count = 0;

        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < strip.Frames * CharacterStrip.CellWidth; x++)
            {
                int column = x % CharacterStrip.CellWidth;

                if ((column < CharacterStrip.Margin || column >= CharacterStrip.Margin + 16) && strip.Wide[(((y * strip.Frames * CharacterStrip.CellWidth) + x) * 4) + 3] != 0)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private (int X, int Y, int Direction, int Frame)? Stray(CharacterStrip strip)
    {
        int width = strip.Frames * 16;

        bool Painted(int x, int y)
            => x >= 0 && y >= 0 && x < width && y < 128 && strip.Pixels[(((y * width) + x) * 4) + 3] != 0;

        for (int y = 0; y < 128; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Painted(x, y) && !Enumerable.Range(-1, 3).SelectMany(dy => Enumerable.Range(-1, 3).Select(dx => (dx, dy))).Any(step => step != (0, 0) && Painted(x + step.dx, y + step.dy)))
                {
                    return (x % 16, y % 32, y / 32, x / 16);
                }
            }
        }

        return null;
    }
}
