namespace Markwardt.TownSim;

/// <summary>Tests that every helmet is painted over every body in every view and frame, hides all of the hair, and stays about the size of the head.</summary>
internal sealed class HelmetTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();

    /// <summary>Whatever hair or head accessory is worn, a helmet is painted over all of it: the picture is the same as under a bald head, in every view and frame of the animations.</summary>
    [Test]
    public void AHelmetHidesAllHair()
    {
        int[] hairs = [2, 9, 11, 16, 18, 28, 45];

        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (int helmet in Enumerable.Range(1, Wardrobe.Helmets.Count - 1))
            {
                Choices choices = ChoiceCases.Of(Wardrobe.Helmets[helmet]).Last();
                Appearance plain = Dressed(body, helmet, choices);

                foreach (string animation in new[] { "idle", "walk", "run", "sword" })
                {
                    byte[] bare = painter.Paint(plain with { Hair = body == BodyType.Masculine ? 1 : 10 }, animation).Wide;

                    foreach (int hair in hairs.Where(hair => Wardrobe.Hairs[hair].Fit.HasFlag(body.Shown)))
                    {
                        painter.Paint(plain with { Hair = hair, HairChoices = Choices.Usual, HairColor = plain.HairColor, HairAccent = plain.HairAccent }, animation).Wide.SequenceEqual(bare).ShouldBeTrue($"{Wardrobe.Helmets[helmet].Name} {body} {animation} hair {Wardrobe.Hairs[hair].Name} shows");
                    }
                }
            }
        }
    }

    /// <summary>Every helmet changes the picture in all four views, on both bodies and as a child, and only where the head is.</summary>
    [Test]
    public void EveryHelmetIsSeenInEveryView()
    {
        foreach (bool child in new[] { false, true })
        {
            foreach (BodyType body in Enum.GetValues<BodyType>())
            {
                CharacterStrip none = painter.Paint(Dressed(body, 0, default) with { Child = child }, "idle");

                for (int helmet = 1; helmet < Wardrobe.Helmets.Count; helmet++)
                {
                    foreach (Choices choices in ChoiceCases.Of(Wardrobe.Helmets[helmet]))
                    {
                        CharacterStrip worn = painter.Paint(Dressed(body, helmet, choices) with { Child = child }, "idle");

                        for (int view = 0; view < 4; view++)
                        {
                            (int rows, int top, int bottom) = Differs(none, worn, view);

                            rows.ShouldBeGreaterThan(0, $"{Wardrobe.Helmets[helmet].Name} {ChoiceCases.Name(Wardrobe.Helmets[helmet], choices)} {body} child {child} view {view} is not seen");
                            top.ShouldBeLessThan(9, $"{Wardrobe.Helmets[helmet].Name} view {view} starts below the head");
                            bottom.ShouldBeLessThan(23, $"{Wardrobe.Helmets[helmet].Name} {ChoiceCases.Name(Wardrobe.Helmets[helmet], choices)} {body} child {child} view {view} reaches the chest");
                        }
                    }
                }
            }
        }
    }

    /// <summary>A helmet never sticks out of the head by more than a short crest, and a plain one by no more than three columns on either side in any view.</summary>
    [Test]
    public void HelmetsStayAboutTheSizeOfTheHead()
    {
        CharacterStrip bald = painter.Paint(Dressed(BodyType.Masculine, 0, default) with { Hair = 0 }, "idle");

        for (int helmet = 1; helmet < Wardrobe.Helmets.Count; helmet++)
        {
            bool broad = Wardrobe.Helmets[helmet].Name == "Crested helm";

            foreach (Choices choices in ChoiceCases.Of(Wardrobe.Helmets[helmet]))
            {
                CharacterStrip worn = painter.Paint(Dressed(BodyType.Masculine, helmet, choices) with { Hair = 0 }, "idle");

                for (int view = 0; view < 4; view++)
                {
                    int allowed = broad ? 5 : 3;

                    for (int y = 0; y < 22; y++)
                    {
                        (int left, int right) = Extent(bald, view, y, 0);
                        (int wornLeft, int wornRight) = Extent(worn, view, y, 0);

                        if (wornLeft == int.MaxValue || left == int.MaxValue)
                        {
                            continue;
                        }

                        (left - wornLeft).ShouldBeLessThanOrEqualTo(allowed, $"{Wardrobe.Helmets[helmet].Name} {ChoiceCases.Name(Wardrobe.Helmets[helmet], choices)} view {view} row {y} sticks out on the left");
                        (wornRight - right).ShouldBeLessThanOrEqualTo(allowed, $"{Wardrobe.Helmets[helmet].Name} {ChoiceCases.Name(Wardrobe.Helmets[helmet], choices)} view {view} row {y} sticks out on the right");
                    }
                }
            }
        }
    }

    /// <summary>A helmet that covers the face covers any beard too, and one that leaves it open shows it.</summary>
    [Test]
    public void OnlyAFaceHelmetCoversTheFace()
    {
        for (int helmet = 1; helmet < Wardrobe.Helmets.Count; helmet++)
        {
            HelmetInfo info = (HelmetInfo)Wardrobe.Helmets[helmet];

            foreach (Choices choices in ChoiceCases.Of(info))
            {
                Appearance look = Dressed(BodyType.Masculine, helmet, choices);
                bool covers = info.CoversFace && info.Wear(choices).Face != HelmetFace.Raised;
                bool same = painter.Paint(look with { Beard = 4 }, "idle").Wide.AsSpan().SequenceEqual(painter.Paint(look, "idle").Wide);

                same.ShouldBe(covers, $"{info.Name} {ChoiceCases.Name(info, choices)} covers the face: {covers}");
            }
        }
    }

    /// <summary>The helmet is part of the look's code and comes back from it.</summary>
    [Test]
    public void ACodeKeepsItsHelmet()
    {
        Appearance look = Dressed(BodyType.Feminine, 5, new Choices("13101")) with { Hair = 10 };

        Appearance.Parse(look.Code)!.ShouldBe(look);
    }

    private Appearance Dressed(BodyType body, int helmet, Choices choices)
        => new() { Body = body, Skin = 2, Eyes = 3, Hair = body == BodyType.Masculine ? 2 : 10, HairColor = 3, Outfit = 40, OutfitChoices = Choices.Usual, Helmet = helmet, HelmetChoices = choices };

    private (int Left, int Right) Extent(CharacterStrip strip, int view, int y, int frame)
    {
        int cell = CharacterStrip.CellWidth;
        int left = int.MaxValue;
        int right = int.MinValue;

        for (int x = 0; x < cell; x++)
        {
            if (strip.Wide[((((view * 32) + y) * strip.Frames * cell) + (frame * cell) + x) * 4 + 3] > 0)
            {
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        return (left, right);
    }

    private (int Rows, int Top, int Bottom) Differs(CharacterStrip before, CharacterStrip after, int view, int from = 0, int to = 32)
    {
        int cell = CharacterStrip.CellWidth;
        int rows = 0;
        int top = int.MaxValue;
        int bottom = -1;

        for (int y = from; y < to; y++)
        {
            bool changed = false;

            for (int x = 0; x < cell && !changed; x++)
            {
                int at = ((((view * 32) + y) * before.Frames * cell) + x) * 4;
                changed = !before.Wide.AsSpan(at, 4).SequenceEqual(after.Wide.AsSpan(at, 4));
            }

            if (changed)
            {
                rows++;
                top = Math.Min(top, y);
                bottom = Math.Max(bottom, y);
            }
        }

        return (rows, top, bottom);
    }
}
