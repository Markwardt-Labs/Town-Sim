namespace Markwardt.TownSim;

/// <summary>Hats fit heads and hair gives way to them. A hat is a picture laid over the character, which sits on the same place of every head; <see cref="Hats.Covers" /> says how far down each one covers the head, and under it the hair keeps to the skull, so that none of it stands out over the hat or beside it. The pictures are those in the atlas, placed as <see cref="ActorSprite" /> places them.</summary>
internal sealed class HatFitTests(Node testScene) : TestClass(testScene)
{
    private readonly HatPictures hats = new();
    private readonly CharacterPainter painter = new();
    private readonly (string Name, BodyType Body, bool Child)[] bodies =
    [
        ("masculine", BodyType.Masculine, false),
        ("feminine", BodyType.Feminine, false),
        ("boy", BodyType.Masculine, true),
        ("girl", BodyType.Feminine, true),
    ];

    /// <summary>Every hat with a picture says how much of the head it covers, and nothing is said of a hat that has none.</summary>
    [Test]
    public void EveryHatSaysHowMuchItCovers()
    {
        hats.Ids.Where(hat => !Hats.Covers.ContainsKey(hat)).ShouldBeEmpty("a new hat is added to Hats.Covers");
        Hats.Covers.Keys.Where(hat => !hats.Ids.Contains(hat)).ShouldBeEmpty("a hat that is gone is taken out of Hats.Covers");
    }

    /// <summary>What is said of a hat is true of its picture. On a bald head, standing, from every side and on every body, a hat that covers the head hides all of it down to its line: the top row of the skull for one on the crown, two rows lower for the others. A hat on the crown does not reach the brow all the way round, or it would be one pulled down to the brow, under which more of the hair gives way.</summary>
    [Test]
    public void AHatCoversTheHeadAsFarAsItSays()
    {
        List<string> problems = [];

        foreach (string hat in hats.Ids.Where(hat => Hats.Cover(hat) != HeadCover.None))
        {
            HeadCover cover = Hats.Cover(hat);
            string? bare = Bared(hat, cover == HeadCover.Crown ? 7 : 9);

            if (bare is not null)
            {
                problems.Add($"{hat} is said to cover the head as {cover} but leaves it bare: {bare}");
            }
            else if (cover == HeadCover.Crown && Bared(hat, 9) is null)
            {
                problems.Add($"{hat} reaches the brow all the way round, so it is not a hat on the crown");
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>No hat lies on an eye, from the front or in profile, on any body: the lid, the whites and the colour of each eye show as they do without it. Glass is no cover: the window of the diving helmet lets more of the eye through than it shows of itself.</summary>
    [Test]
    public void NoHatCoversAnEye()
    {
        List<string> problems = [];

        foreach ((string name, BodyType body, bool child) in bodies)
        {
            Appearance look = new() { Body = body, Child = child, Hair = 0, Skin = 2, Eyes = 0 };
            CharacterStrip strip = painter.Paint(look, "guard");
            CharacterStrip other = painter.Paint(look with { Eyes = 4 }, "guard");

            for (int view = 0; view < 3; view++)
            {
                FrameAnchors anchors = strip.Anchors[view * strip.Frames];
                HashSet<(int X, int Y)> eyes = [];

                for (int y = 0; y < anchors.HeadY + 8; y++)
                {
                    for (int x = 0; x < CharacterStrip.CellWidth; x++)
                    {
                        Rgba color = Pixel(strip, view, x, y);

                        if (color != Pixel(other, view, x, y) || color is { R: 255, G: 255, B: 255, A: 255 })
                        {
                            eyes.Add((x, y));
                        }
                    }
                }

                eyes.Count.ShouldBeGreaterThan(1, $"{name} view {view}");

                // The lid is the row over each eye, which no colour of eye changes.
                eyes.UnionWith([.. eyes.Select(eye => (eye.X, eye.Y - 1))]);

                foreach (string hat in hats.Ids)
                {
                    if (eyes.Any(eye => hats.Pixel(hat, view, eye.X - CharacterStrip.Margin - anchors.HeadX + 8, eye.Y - anchors.HeadY + 7).A > 127))
                    {
                        problems.Add($"{hat} on a {name} body, view {view}");
                    }
                }
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>Under a hat that covers the head, the hair gives way: above the line the hat covers the head to, every hairstyle leaves the outline of a bald head, on every body it is worn by and on a child, from every side; under a hat on the crown nothing stands out beside the head down to the brow either; and from the row under the brow the hair is as it is without a hat. What takes all of the hair in leaves the outline of a bald head altogether.</summary>
    [Test]
    public void HairGivesWayToAHat()
    {
        ConcurrentBag<string> problems = [];

        // Every hairstyle is painted under every kind of hat, which takes a second in a row: they are painted side by side, each worker with a painter of its own.
        Parallel.For(
            1,
            Wardrobe.Hairs.Count,
            () => new CharacterPainter(),
            (hair, _, worker) =>
            {
                foreach (string problem in Standing(worker, hair))
                {
                    problems.Add(problem);
                }

                return worker;
            },
            _ => { });

        problems.Order().ShouldBeEmpty();
    }

    /// <summary>A hat sits on the same place of every head of a body: where the head is, standing and in every frame of a movement, does not depend on the hair, nor on what the hat covers of it.</summary>
    [Test]
    public void AHatSitsOnTheSamePlaceOfEveryHairstyle()
    {
        ConcurrentBag<string> problems = [];

        Parallel.For(
            1,
            Wardrobe.Hairs.Count,
            () => new CharacterPainter(),
            (hair, _, worker) =>
            {
                foreach ((string name, BodyType body, bool child) in bodies)
                {
                    Appearance bald = new() { Body = body, Child = child, Hair = 0 };

                    // Standing is looked at for every hairstyle; a movement, which costs many frames, for every eighth.
                    foreach (string animation in hair % 8 == 1 ? (string[])["guard", "walk", "axe"] : ["guard"])
                    {
                        (int X, int Y)[] wanted = Heads(worker.Paint(bald, animation));

                        foreach (HeadCover cover in Enum.GetValues<HeadCover>())
                        {
                            if (!Heads(worker.Paint(bald with { Hair = hair, HeadCover = cover }, animation)).SequenceEqual(wanted))
                            {
                                problems.Add($"{Wardrobe.Hairs[hair].Name} on a {name} body under {cover}, {animation}");
                            }
                        }
                    }
                }

                return worker;
            },
            _ => { });

        problems.Order().ShouldBeEmpty();
    }

    /// <summary>What is worn in the hair is under a hat that covers the head, and is left out, but for a flower behind the ear; glasses and an eye patch are on the face and stay. A helmet takes the place of hair and hat alike, so under one a hat changes nothing.</summary>
    [Test]
    public void WhatIsWornInTheHairIsUnderTheHat()
    {
        int hair = Wardrobe.Hairs.ToList().FindIndex(info => info.Name == "Short crop");
        HairInfo info = Wardrobe.Hairs[hair];
        int axis = info.AxisOf("Accessory");
        Appearance look = new() { Hair = hair, Skin = 2, HairColor = 2, HairAccent = 5 };
        byte[] plain = painter.Paint(look with { HeadCover = HeadCover.Brow }, "guard").Wide;

        for (int option = 1; option < info.Axes[axis].Options.Count; option++)
        {
            Appearance worn = look with { HairChoices = Choices.Usual.With(axis, option) };
            HairAccessory accessory = worn.Hairdo.Accessory;
            bool stays = accessory is HairAccessory.Glasses or HairAccessory.EyePatch or HairAccessory.EarFlower;

            painter.Paint(worn, "guard").Wide.SequenceEqual(painter.Paint(look, "guard").Wide).ShouldBeFalse($"{accessory} shows without a hat");
            painter.Paint(worn with { HeadCover = HeadCover.Brow }, "guard").Wide.SequenceEqual(plain).ShouldBe(!stays, $"{accessory} under a hat");
        }

        Appearance helmeted = look with { Helmet = 1 };
        painter.Paint(helmeted with { HeadCover = HeadCover.Whole }, "guard").Wide.ShouldBe(painter.Paint(helmeted, "guard").Wide);
    }

    private IEnumerable<string> Standing(CharacterPainter worker, int hair)
    {
        HairInfo info = Wardrobe.Hairs[hair];

        foreach ((string name, BodyType body, bool child) in bodies.Where(entry => (info.Fit & entry.Body.Shown) != Presentation.None))
        {
            Appearance look = new() { Body = body, Child = child, Hair = hair, Skin = 2, HairColor = 2 };
            CharacterStrip bare = worker.Paint(look, "guard");
            CharacterStrip bald = worker.Paint(look with { Hair = 0 }, "guard");

            foreach (HeadCover cover in (HeadCover[])[HeadCover.Crown, HeadCover.Brow, HeadCover.Whole])
            {
                CharacterStrip strip = worker.Paint(look with { HeadCover = cover }, "guard");

                for (int view = 0; view < 4; view++)
                {
                    int top = strip.Anchors[view * strip.Frames].HeadY;
                    int line = cover switch { HeadCover.Crown => top, HeadCover.Brow => top + 2, _ => 31 };
                    int brow = Math.Max(line, top + 2);

                    for (int y = 0; y < 32; y++)
                    {
                        for (int x = 0; x < CharacterStrip.CellWidth; x++)
                        {
                            bool painted = Pixel(strip, view, x, y).A > 0;
                            bool head = Pixel(bald, view, x, y).A > 0;

                            // The line round the hair under the hat's own line may lie on that line, a row above the hair it goes round.
                            if (y < line && painted != head)
                            {
                                yield return $"{info.Name} on a {name} body under {cover}, view {view}: hair at {x - CharacterStrip.Margin},{y} above the line";
                            }

                            if (y >= line && y < brow && painted && !head && !Beside(bald, view, x, y))
                            {
                                yield return $"{info.Name} on a {name} body under {cover}, view {view}: hair at {x - CharacterStrip.Margin},{y} stands out above the brow";
                            }

                            if (y > brow + 1 && Pixel(strip, view, x, y) != Pixel(bare, view, x, y))
                            {
                                yield return $"{info.Name} on a {name} body under {cover}, view {view}: {x - CharacterStrip.Margin},{y} is not as without a hat";
                            }
                        }
                    }
                }
            }
        }
    }

    // Hair that lies close on the head, and the line round it, reach two columns past the head's own outline at most.
    private bool Beside(CharacterStrip bald, int view, int x, int y)
        => Enumerable.Range(-2, 5).Any(by => Pixel(bald, view, x + by, y).A > 0);

    private (int X, int Y)[] Heads(CharacterStrip strip)
        => [.. strip.Anchors.Select(anchors => (anchors.HeadX, anchors.HeadY))];

    private string? Bared(string hat, int line)
    {
        foreach ((string name, BodyType body, bool child) in bodies)
        {
            CharacterStrip strip = painter.Paint(new Appearance { Body = body, Child = child, Hair = 0 }, "guard");

            for (int view = 0; view < 4; view++)
            {
                FrameAnchors anchors = strip.Anchors[view * strip.Frames];

                for (int row = 0; row <= line; row++)
                {
                    for (int column = 0; column < 16; column++)
                    {
                        (int x, int y) = hats.Place(anchors, column, row);

                        if (Pixel(strip, view, x, y).A > 0 && hats.Pixel(hat, view, column, row).A == 0)
                        {
                            return $"column {column}, row {row} on a {name} body, view {view}";
                        }
                    }
                }
            }
        }

        return null;
    }

    private Rgba Pixel(CharacterStrip strip, int view, int x, int y)
    {
        if (x < 0 || y < 0 || x >= CharacterStrip.CellWidth || y >= 32)
        {
            return Rgba.Clear;
        }

        int at = ((((view * 32) + y) * strip.Frames * CharacterStrip.CellWidth) + x) * 4;

        return new Rgba(strip.Wide[at], strip.Wide[at + 1], strip.Wide[at + 2], strip.Wide[at + 3]);
    }
}
