namespace Markwardt.TownSim;

/// <summary>What the garments worn above the belt must keep true of how they are painted: a cut for every outfit, the same half of a top in halves from every side, a sash that stays on a small body, a jacket that leaves the top to see, mail that does not shimmer, sleeves that carry what is worn on them and a watch on one wrist.</summary>
internal sealed class GarmentTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();

    /// <summary>Every outfit is made of a cut of top that the painter draws.</summary>
    [Test]
    public void EveryOutfitHasACutOfTopThatIsDrawn()
    {
        TopPainter tops = new();

        foreach (OutfitInfo info in Wardrobe.Outfits)
        {
            info.Wear(Choices.Usual).Top.ShouldBeInRange(0, tops.Cuts - 1, info.Name);
        }
    }

    /// <summary>A top in halves has its other colour on the wearer's left whichever way they face: the right of the picture from the front, the left of it from behind, and only the profile that faces left.</summary>
    [Test]
    public void ATopInHalvesKeepsItsHalfOnTheSameSideOfTheWearer()
    {
        foreach (BodyType body in (BodyType[])[BodyType.Masculine, BodyType.Feminine])
        {
            Appearance look = Look("Polo", body, false, ("Design", "Halves"));
            Rgba print = new Palette(look, null).Print.Mid;
            Rgba cloth = new Palette(look, null).Top.Mid;
            CharacterStrip strip = painter.Paint(look, "idle");
            int chest = Rig.For(look).ShoulderY + 3;

            print.ShouldNotBe(cloth);
            At(strip, 0, 9, chest).ShouldBe(print);
            At(strip, 0, 6, chest).ShouldBe(cloth);
            At(strip, 3, 6, chest).ShouldBe(print);
            At(strip, 3, 9, chest).ShouldBe(cloth);
            Count(strip, 1, print).ShouldBeGreaterThan(8);
            Count(strip, 2, print).ShouldBe(0);
        }
    }

    /// <summary>A shoulder sash lies on the body: it changes the outline of nobody, not even a child, whose torso is too short for its usual slant.</summary>
    [Test]
    public void AShoulderSashStaysOnTheBody()
    {
        foreach ((BodyType body, bool child) in ((BodyType, bool)[])[(BodyType.Masculine, false), (BodyType.Feminine, false), (BodyType.Masculine, true), (BodyType.Feminine, true)])
        {
            CharacterStrip plain = painter.Paint(Look("Hoodie", body, child), "idle");
            CharacterStrip sashed = painter.Paint(Look("Hoodie", body, child, ("Layer", "Shoulder sash")), "idle");

            Enumerable.Range(0, plain.Wide.Length / 4).All(pixel => plain.Wide[(pixel * 4) + 3] == sashed.Wide[(pixel * 4) + 3]).ShouldBeTrue($"{body} {(child ? "child" : "adult")}");
            sashed.Wide.SequenceEqual(plain.Wide).ShouldBeFalse();
        }
    }

    /// <summary>A short jacket leaves the top beneath it to see in its own colour down the opening, and is itself what shows beside that.</summary>
    [Test]
    public void AJacketLeavesTheTopToSeeInItsOpening()
    {
        foreach (BodyType body in (BodyType[])[BodyType.Masculine, BodyType.Feminine])
        {
            Appearance look = Look("Leather jacket", body, false);
            Palette palette = new(look, null);
            CharacterStrip strip = painter.Paint(look, "idle");
            int shoulder = Rig.For(look).ShoulderY;

            palette.Top.Mid.ShouldNotBe(palette.Over.Mid);
            At(strip, 0, 7, shoulder + 3).ShouldBe(palette.Top.Mid);
            At(strip, 0, 8, shoulder + 5).ShouldBe(palette.Top.Mid);
            At(strip, 0, 6, shoulder + 5).ShouldBe(palette.Over.Mid);
            At(strip, 0, 9, shoulder + 5).ShouldBe(palette.Over.Mid);
            Count(strip, 3, palette.Top.Mid).ShouldBe(0);
        }
    }

    /// <summary>Mail is rows of rings with a plain row between them: a chequerboard of single pixels shimmers when the figure moves.</summary>
    [Test]
    public void MailIsNotAChequerboard()
    {
        Appearance look = Look("Chain mail", BodyType.Masculine, false);
        CharacterStrip strip = painter.Paint(look, "idle");
        int shoulder = Rig.For(look).ShoulderY;
        bool[] broken = [.. Enumerable.Range(shoulder + 2, 5).Select(y => Enumerable.Range(6, 4).Select(x => At(strip, 0, x, y)).Distinct().Count() > 1)];

        broken.ShouldContain(true);
        Enumerable.Range(0, broken.Length - 1).Any(row => broken[row] && broken[row + 1]).ShouldBeFalse();
    }

    /// <summary>A band round the end of a long sleeve sits above what is worn on the wrist rather than under it, so both show.</summary>
    [Test]
    public void ASleeveBandShowsAboveWhatIsWornOnTheWrist()
    {
        Appearance banded = Look("Tracksuit", BodyType.Masculine, false, ("Design", "Sleeve bands"), ("Wrists", "Watch"));
        Appearance plain = Look("Tracksuit", BodyType.Masculine, false, ("Wrists", "Watch"));
        Rgba band = new Palette(banded, null).Print.Light;

        Count(painter.Paint(banded, "idle"), 3, band).ShouldBeGreaterThan(Count(painter.Paint(plain, "idle"), 3, band));
    }

    /// <summary>A watch is on the wearer's left wrist alone whichever way they face: the right of the picture from the front, the left of it from behind, and the near arm of the profile that faces left only.</summary>
    [Test]
    public void AWatchIsOnTheLeftWristAlone()
    {
        foreach (BodyType body in (BodyType[])[BodyType.Masculine, BodyType.Feminine])
        {
            Appearance look = Look("Polo", body, false, ("Wrists", "Watch"));
            Rgba face = new Palette(look, null).Silver.Mid;
            CharacterStrip watch = painter.Paint(look, "idle");
            CharacterStrip bare = painter.Paint(Look("Polo", body, false), "idle");

            int Added(int view, int from)
                => Enumerable.Range(0, 32).Sum(y => Enumerable.Range(from, 8).Count(x => At(watch, view, x, y) == face)) - Enumerable.Range(0, 32).Sum(y => Enumerable.Range(from, 8).Count(x => At(bare, view, x, y) == face));

            Added(0, 8).ShouldBeGreaterThan(0, $"{body} front");
            Added(0, 0).ShouldBe(0, $"{body} front");
            Added(3, 0).ShouldBeGreaterThan(0, $"{body} behind");
            Added(3, 8).ShouldBe(0, $"{body} behind");
            (Added(1, 0) + Added(1, 8)).ShouldBeGreaterThan(0, $"{body} facing left");
            (Added(2, 0) + Added(2, 8)).ShouldBe(0, $"{body} facing right");
        }
    }

    /// <summary>A puffed sleeve stands out from the arm, so the figure is wider at the shoulders than in the sleeve the dress has by itself.</summary>
    [Test]
    public void APuffedSleeveStandsOutFromTheArm()
    {
        CharacterStrip puffed = painter.Paint(Look("Sundress", BodyType.Feminine, false, ("Sleeves", "Puffed")), "idle");
        CharacterStrip usual = painter.Paint(Look("Sundress", BodyType.Feminine, false), "idle");
        int row = Rig.For(new Appearance { Body = BodyType.Feminine }).ShoulderY + 1;

        Width(puffed, row).ShouldBeGreaterThan(Width(usual, row));
    }

    private Appearance Look(string outfit, BodyType body, bool child, params (string Axis, string Option)[] picks)
    {
        int index = Enumerable.Range(0, Wardrobe.Outfits.Count).First(at => Wardrobe.Outfits[at].Name == outfit);
        OutfitInfo info = Wardrobe.Outfits[index];
        Choices choices = Choices.Usual;

        foreach ((string axis, string option) in picks)
        {
            int at = Enumerable.Range(0, info.Axes.Count).First(candidate => info.Axes[candidate].Name == axis);
            choices = choices.With(at, Enumerable.Range(0, info.Axes[at].Options.Count).First(candidate => info.Axes[at].Options[candidate].Name == option));
        }

        return new Appearance { Body = body, Child = child, Hair = 0, Skin = 2 }.Dressed(index) with { OutfitChoices = choices };
    }

    // The views of a strip are stacked: front, facing left, facing right, back.
    private Rgba At(CharacterStrip strip, int view, int x, int y)
    {
        int at = ((((view * 32) + y) * strip.Frames * 16) + x) * 4;

        return new Rgba(strip.Pixels[at], strip.Pixels[at + 1], strip.Pixels[at + 2], strip.Pixels[at + 3]);
    }

    private int Count(CharacterStrip strip, int view, Rgba color)
        => Enumerable.Range(0, 32).Sum(y => Enumerable.Range(0, 16).Count(x => At(strip, view, x, y) == color));

    // How wide the front view of the first frame is painted on a row of its cell.
    private int Width(CharacterStrip strip, int y)
        => Enumerable.Range(0, CharacterStrip.CellWidth).Count(x => strip.Wide[(((y * strip.Frames * CharacterStrip.CellWidth) + x) * 4) + 3] != 0);
}
