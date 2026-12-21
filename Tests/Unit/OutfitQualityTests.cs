namespace Markwardt.TownSim;

/// <summary>Cheap guards on how every option of every axis of every outfit is painted: each changes something, only where it plausibly can, leaves no stray pixel, and always paints the same.</summary>
internal sealed class OutfitQualityTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();

    /// <summary>Every option that goes with the usual way of wearing an outfit looks different from every other option of its axis, from the front, the back and in profile.</summary>
    [Test]
    public void EveryOptionOfAnAxisLooksDifferent()
    {
        List<string> problems = [];

        foreach ((OutfitInfo info, int outfit, BodyType body) in Dressed())
        {
            for (int axis = 0; axis < info.Axes.Count; axis++)
            {
                Dictionary<string, string> seen = [];

                for (int option = 0; option < info.Axes[axis].Options.Count; option++)
                {
                    Choices choices = Context(info, axis).With(axis, option);

                    if (!info.Compatible(choices) || (info.Axes[axis].Options[option].Fit & body.Shown) == Presentation.None)
                    {
                        continue;
                    }

                    string key = Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(painter.Paint(Look(outfit, body, choices), "idle").Pixels));
                    string name = info.Axes[axis].Options[option].Name;

                    if (seen.TryGetValue(key, out string? twin) && !Exempt(info.Axes[axis].Name, body, name, twin))
                    {
                        problems.Add($"{info.Name} {body} {info.Axes[axis].Name}: {name} looks like {twin}");
                    }

                    seen[key] = name;
                }
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>Each option changes only the rows of the body it is about: footwear the feet, neckwear the chest, wrist wear the arms, and nothing reaches above the shoulders or outside the cell.</summary>
    [Test]
    public void EveryOptionChangesOnlyWhereItBelongs()
    {
        List<string> problems = [];

        foreach ((OutfitInfo info, int outfit, BodyType body) in Dressed())
        {
            Rig rig = Rig.For(new Appearance { Body = body });
            for (int axis = 0; axis < info.Axes.Count; axis++)
            {
                (int from, int to) = Rows(info.Axes[axis].Name, rig);
                CharacterStrip baseline = painter.Paint(Look(outfit, body, Context(info, axis).With(axis, 0)), "idle");

                for (int option = 1; option < info.Axes[axis].Options.Count; option++)
                {
                    Choices choices = Context(info, axis).With(axis, option);

                    if (!info.Compatible(choices))
                    {
                        continue;
                    }

                    CharacterStrip strip = painter.Paint(Look(outfit, body, choices), "idle");

                    for (int direction = 0; direction < 4; direction++)
                    {
                        for (int y = 0; y < 32; y++)
                        {
                            for (int x = 0; x < 16; x++)
                            {
                                int at = ((((direction * 32) + y) * strip.Frames * 16) + x) * 4;

                                if (!strip.Pixels.AsSpan(at, 4).SequenceEqual(baseline.Pixels.AsSpan(at, 4)) && (y < from || y > to))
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

    /// <summary>No pixel of any option stands alone, with nothing at all around it, in a standing or a walking frame, so every piece has a continuous outline.</summary>
    [Test]
    public void NoOptionLeavesAStrayPixel()
    {
        foreach ((OutfitInfo info, int outfit, BodyType body) in Dressed())
        {
            foreach (Choices choices in ChoiceCases.Of(info))
            {
                foreach (string animation in (string[])["idle", "walk"])
                {
                    CharacterStrip strip = painter.Paint(Look(outfit, body, choices), animation);
                    (int X, int Y, int Direction, int Frame)? stray = Stray(strip);

                    stray.ShouldBeNull($"{info.Name} {body} {ChoiceCases.Name(info, choices)} {animation} {stray}");
                }
            }
        }
    }

    /// <summary>Random combinations that go together paint the same twice, both as a grown-up and as a child, in a standing and a walking frame, and never throw.</summary>
    [Test]
    public void RandomCombinationsPaintTheSameTwice()
    {
        Random random = new(5);

        foreach ((OutfitInfo info, int outfit, BodyType body) in Dressed())
        {
            for (int round = 0; round < 12; round++)
            {
                Choices choices = info.Drawn(random, body.Shown, 0.3);
                Appearance look = Look(outfit, body, choices) with { Child = round % 4 == 3 };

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

    private IEnumerable<(OutfitInfo Info, int Outfit, BodyType Body)> Dressed()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            foreach (BodyType body in Enum.GetValues<BodyType>())
            {
                if ((Wardrobe.Outfits[outfit].Fit & body.Shown) != Presentation.None)
                {
                    yield return (Wardrobe.Outfits[outfit], outfit, body);
                }
            }
        }
    }

    // What the other axes are set to while one is tried: the usual way of wearing the outfit, but in plain low shoes, as tall boots hide what is below the knee, and for hosiery in a short skirt, as long trousers hide it.
    private Choices Context(OutfitInfo info, int axis)
    {
        Choices context = Choices.Usual;

        context = Plainest(info, axis, context, "Shoes", "Shoes", "Sneakers", "Clogs");

        return info.Axes[axis].Name == "Legwear" ? Plainest(info, axis, context, "Bottoms", "Skirt", "Shorts") : context;
    }

    private Choices Plainest(OutfitInfo info, int axis, Choices context, string axisName, params string[] names)
    {
        int other = info.AxisOf(axisName);

        if (other < 0 || other == axis)
        {
            return context;
        }

        foreach (string name in names)
        {
            int option = info.Axes[other].Options.ToList().FindIndex(candidate => candidate.Name == name);

            if (option >= 0 && info.Compatible(context.With(other, option)) && (info.Axes[other].Options[option].Fit & info.Fit) != Presentation.None)
            {
                return context.With(other, option);
            }
        }

        return context;
    }

    // The painter draws leggings as it draws trousers, and below the hem of a skirt a leg is only a row or two long, in which tights and stockings, and on a feminine body socks too, cannot be told apart.
    private bool Exempt(string axis, BodyType body, string option, string twin)
        => (axis == "Bottoms" && (option, twin) is ("Leggings", "Trousers") or ("Trousers", "Leggings"))
        || (axis == "Legwear" && (option, twin) is ("Stockings", "Tights") or ("Tights", "Stockings"))
        || (axis == "Legwear" && body == BodyType.Feminine && new[] { "Tights", "Stockings", "Socks" }.Contains(option) && new[] { "Tights", "Stockings", "Socks" }.Contains(twin));

    private Appearance Look(int outfit, BodyType body, Choices choices)
        => new Appearance { Body = body, Hair = 0, Skin = 2 }.Dressed(outfit) with { OutfitChoices = choices };

    // The rows of the cell an axis may change, going by the body.
    private (int From, int To) Rows(string axis, Rig rig)
        => axis switch
        {
            "Shoes" => (rig.FootY - 6, 31),
            "Neck" => (rig.ShoulderY - 1, rig.HipY),
            "Wrists" => (rig.ShoulderY + 2, rig.HipY + 3),
            "Legwear" => (rig.HipY - 1, 31),
            "Bottoms" => (rig.HipY - 2, 31),
            "Belt" => (rig.HipY - 4, rig.HipY + 3),
            "Sleeves" => (rig.ShoulderY, rig.HipY + 3),
            "Design" => (rig.ShoulderY, rig.HipY + 4),
            "Trim" => (rig.ShoulderY, rig.HipY + 6),
            _ => (rig.ShoulderY, 31),
        };

    // Counts the pixels painted in the margins the cell is cropped of.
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

    // Finds a pixel with nothing painted in the eight places around it.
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
