namespace Markwardt.TownSim;

/// <summary>Tests of the pictures made from the painter's strips.</summary>
internal sealed class CharacterArtTests(Node testScene) : TestClass(testScene)
{
    private CharacterArt art = null!;
    private Appearance look = null!;

    /// <summary>Makes the art over a real painter.</summary>
    [Setup]
    public void Setup()
    {
        art = new CharacterArt(new CharacterPainter());
        look = new Appearance();
    }

    /// <summary>A strip is painted once and kept, per appearance, animation and dye.</summary>
    [Test]
    public void StripsAreCached()
    {
        Texture2D first = art.Strip(look, "walk", out CharacterStrip data);

        art.Strip(look, "walk", out CharacterStrip again).ShouldBeSameAs(first);
        again.ShouldBeSameAs(data);
        art.Strip(look, "idle", out _).ShouldNotBeSameAs(first);
        art.Strip(look with { Hair = 5 }, "walk", out _).ShouldNotBeSameAs(first);
        art.Strip(look, "walk", out _, "ff0000").ShouldNotBeSameAs(first);
        art.Strip(look, "walk", out _, "ff0000").ShouldBeSameAs(art.Strip(look, "walk", out _, "ff0000"));
    }

    /// <summary>A strip is as wide as its frames and four directions high.</summary>
    [Test]
    public void StripsHaveTheirFramesAndFourRows()
    {
        Texture2D strip = art.Strip(look, "walk", out CharacterStrip data);

        strip.GetWidth().ShouldBe(data.Frames * CharacterStrip.CellWidth);
        strip.GetHeight().ShouldBe(128);
        data.Anchors.Length.ShouldBe(data.Frames * 4);
    }

    /// <summary>An animation that does not exist is shown as idle.</summary>
    [Test]
    public void UnknownAnimationsAreIdle()
    {
        art.Strip(look, "backflip", out CharacterStrip data);

        data.Info.Name.ShouldBe("idle");
        art.Strip(look, "backflip", out _).ShouldBeSameAs(art.Strip(look, "idle", out _));
    }

    /// <summary>A dyed top is painted another colour than the same top undyed.</summary>
    [Test]
    public void ADyeChangesThePicture()
    {
        art.Strip(look, "idle", out _);
        byte[] plain = art.Strip(look, "idle", out _).GetImage().GetData();
        byte[] dyed = art.Strip(look, "idle", out _, "20c0f0").GetImage().GetData();

        dyed.SequenceEqual(plain).ShouldBeFalse();
    }

    /// <summary>A portrait is a square bust three times the size, kept for next time.</summary>
    [Test]
    public void PortraitsAreBustsOfFortyEightPixels()
    {
        Texture2D portrait = art.Portrait(look);

        portrait.GetWidth().ShouldBe(48);
        portrait.GetHeight().ShouldBe(48);
        art.Portrait(look).ShouldBeSameAs(portrait);
        art.Portrait(look with { Skin = 5 }).ShouldNotBeSameAs(portrait);
        portrait.GetImage().GetData().Any(value => value != 0).ShouldBeTrue();
    }

    /// <summary>A tool's prop sheet is painted once and kept, and there is none for an item without a prop or an animation that shows no tool.</summary>
    [Test]
    public void ToolSheetsAreCachedAndOnlyForProps()
    {
        Texture2D sheet = art.Tool(look, "hoe", "hoe_2").ShouldNotBeNull();

        art.Tool(look, "hoe", "hoe_2").ShouldBeSameAs(sheet);
        art.Tool(look, "hoe", "hoe_3").ShouldNotBeSameAs(sheet);
        art.Strip(look, "hoe", out CharacterStrip data);
        sheet.GetWidth().ShouldBe(data.Frames * data.ToolWidth);
        sheet.GetHeight().ShouldBe(4 * data.ToolHeight);
        art.Tool(look, "hoe", "bread").ShouldBeNull();
        art.Tool(look, "idle", "hoe").ShouldBeNull();
    }

    /// <summary>A grip is passed through from the painter.</summary>
    [Test]
    public void GripsComeFromThePainter()
        => art.Grip("hoe").ShouldBe(new CharacterPainter().Grip("hoe"));

    /// <summary>The placement of a held item turns it by the angle, plus 45 degrees, less the icon's own angle, about the grip pixel, the one way every screen draws it.</summary>
    [Test]
    public void AHeldItemIsPlacedByOneFormula()
    {
        FrameAnchors anchors = new(8, 4, 11, 17, 30f, true, false);
        ToolGrip grip = art.Grip("watering_can");

        ToolPlacement placement = art.Place(anchors, "watering_can");

        placement.Hand.ShouldBe(new Vector2(11, 17));
        placement.Offset.ShouldBe(new Vector2(-grip.X, -grip.Y));
        placement.Degrees.ShouldBe(30f + 45f - grip.BaseAngle);
    }
    /// <summary>A rod is painted with or without its line, and the place of its tip is known either way.</summary>
    [Test]
    public void ABareRodHasATipToHangALineFrom()
    {
        CharacterArt art = new(new CharacterPainter());
        Appearance look = Appearances.Plain;

        byte[] tackled = art.Tool(look, "wait", "rod").ShouldNotBeNull().GetImage().GetData();
        byte[] bare = art.Tool(look, "wait", "rod_bare").ShouldNotBeNull().GetImage().GetData();

        bare.ShouldNotBe(tackled);
        art.Tips(look, "wait", "rod_bare").ShouldNotBeNull().ShouldBe(art.Tips(look, "wait", "rod")!);
        art.Tips(look, "idle", "hoe").ShouldBeNull();
    }

    /// <summary>A villager's face shows the attire they wear now, one picture for each attire.</summary>
    [Test]
    public void AVillagersFaceFollowsWhatTheyWear()
    {
        TestGame game = new(7, "Ada");
        VillagerInfo info = game.Services.Catalog.Villager("rowan")!;
        game.Arrive("rowan");

        game.World.Day = 57;
        Texture2D warm = art.Face(game.State, info);
        game.State.Attire(game.State.Villagers["rowan"]).ShouldBe(AttireKind.Warm);
        art.Face(game.State, info).ShouldBeSameAs(warm);
        warm.ShouldBeSameAs(art.Portrait(info.Attires.Worn(AttireKind.Warm, false)));

        game.World.Day = 85;
        game.State.Attire(game.State.Villagers["rowan"]).ShouldBe(AttireKind.Cold);
        art.Face(game.State, info).ShouldNotBeSameAs(warm);
        art.Face(game.State, info).ShouldBeSameAs(art.Portrait(info.Attires.Worn(AttireKind.Cold, false)));
    }
}
