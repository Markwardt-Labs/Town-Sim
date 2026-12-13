namespace Markwardt.TownSim;

/// <summary>Tests the colour ramps and the pixel helpers the painter is built from.</summary>
internal sealed class CharactersRampTests(Node testScene) : TestClass(testScene)
{
    /// <summary>For every colour in the wardrobe the tones get lighter from dark to light and the line is darker than the middle, so every palette entry stays readable.</summary>
    [Test]
    public void RampsKeepTheirTonesApart()
    {
        foreach (string hex in Wardrobe.SkinTones.Concat(Wardrobe.HairColors).Concat(Wardrobe.EyeColors).Concat(Wardrobe.ClothColors))
        {
            Ramp ramp = Ramp.From(hex);
            ramp.Dark.Luma.ShouldBeLessThan(ramp.Mid.Luma - 5f, hex);
            ramp.Mid.Luma.ShouldBeLessThan(ramp.Light.Luma - 5f, hex);
            ramp.Line.Luma.ShouldBeLessThan(ramp.Mid.Luma, hex);
            new[] { ramp.Dark.A, ramp.Mid.A, ramp.Light.A, ramp.Line.A }.ShouldAllBe(a => a == 255);
        }
    }

    /// <summary>The hair's highlight is brighter than its lit tone for every hair colour, and is the same every time.</summary>
    [Test]
    public void HairHighlightsAreBrighterThanTheLitTone()
    {
        for (int color = 0; color < Wardrobe.HairColors.Count; color++)
        {
            Palette palette = new(new Appearance { HairColor = color });
            palette.HairHighlight.Luma.ShouldBeGreaterThan(palette.Hair.Light.Luma + 3f, color.ToString());
            palette.HairHighlight.A.ShouldBe((byte)255);
            new Palette(new Appearance { HairColor = color }).HairHighlight.ShouldBe(palette.HairHighlight);
        }
    }

    /// <summary>The same colour always gives the same ramp, shade leans cool and light leans warm.</summary>
    [Test]
    public void RampsAreDeterministicAndShiftHue()
    {
        Ramp.From("c8403c").ShouldBe(Ramp.From("c8403c"));
        (float h, _, _) = Rgba.Parse("c8403c").ToHsv();
        (float dark, _, _) = Ramp.From("c8403c").Dark.ToHsv();
        (float light, _, _) = Ramp.From("c8403c").Light.ToHsv();
        Hue(dark - h).ShouldBeLessThan(0f);
        Hue(light - h).ShouldBeGreaterThan(0f);
    }

    /// <summary>Hex parsing and the hue conversion round trip.</summary>
    [Test]
    public void ColorsConvert()
    {
        Rgba.Parse("3a2434").ShouldBe(new Rgba(0x3a, 0x24, 0x34));
        Rgba c = Rgba.Parse("48a84c");
        (float h, float s, float v) = c.ToHsv();
        Rgba back = Rgba.FromHsv(h, s, v);
        Math.Abs(back.R - c.R).ShouldBeLessThanOrEqualTo(1);
        Math.Abs(back.G - c.G).ShouldBeLessThanOrEqualTo(1);
        Math.Abs(back.B - c.B).ShouldBeLessThanOrEqualTo(1);
        Rgba.Mix(new Rgba(0, 0, 0), new Rgba(200, 100, 50), 0.5f).ShouldBe(new Rgba(100, 50, 25));
    }

    /// <summary>A part is outlined on clear canvas in its own colour, gentler on the top and left, and lit on its top left and shaded on its bottom right.</summary>
    [Test]
    public void LayersShadeAndOutline()
    {
        Layer layer = new(16, 32);
        Ramp ramp = Ramp.From("48a84c");
        int mat = layer.Register(ramp);
        layer.Register(ramp).ShouldBe(mat);
        layer.Rect(4, 4, 5, 5, mat);
        Pixmap canvas = new(16, 32);
        layer.Commit(canvas);
        canvas.Get(3, 6).ShouldBe(ramp.Soft);
        canvas.Get(6, 3).ShouldBe(ramp.Soft);
        canvas.Get(9, 6).ShouldBe(ramp.Line);
        canvas.Get(6, 9).ShouldBe(ramp.Line);
        canvas.Get(4, 4).ShouldBe(ramp.Light);
        canvas.Get(8, 4).ShouldBe(ramp.Mid);
        canvas.Get(8, 8).ShouldBe(ramp.Dark);
        canvas.Get(4, 6).ShouldBe(ramp.Light);
        canvas.Get(8, 6).ShouldBe(ramp.Dark);
        canvas.Get(6, 6).ShouldBe(ramp.Mid);
        canvas.Get(0, 0).IsClear.ShouldBeTrue();
        layer.Count().ShouldBe(25);
    }

    /// <summary>Painting outside the canvas is ignored and a mirrored copy is a true mirror.</summary>
    [Test]
    public void PixmapsClipAndMirror()
    {
        Pixmap canvas = new(16, 32);
        canvas.Set(-1, 0, new Rgba(1, 2, 3));
        canvas.Set(16, 0, new Rgba(1, 2, 3));
        canvas.Pixels.ShouldAllBe(b => b == 0);
        canvas.Set(2, 5, new Rgba(9, 8, 7));
        Pixmap mirrored = canvas.Mirrored();
        mirrored.Get(13, 5).ShouldBe(new Rgba(9, 8, 7));
        mirrored.Get(2, 5).IsClear.ShouldBeTrue();
    }

    /// <summary>The body measurements keep widths even and inside the cell.</summary>
    [Test]
    public void RigsFitTheCell()
    {
        foreach (BodyType body in Enum.GetValues<BodyType>())
        {
            foreach (bool child in new[] { false, true })
            {
                Rig rig = Rig.For(new Appearance { Body = body, Child = child });

                for (int row = 0; row < rig.TorsoRows; row++)
                {
                    int width = rig.Width(row);
                    (width % 2).ShouldBe(0);
                    width.ShouldBeInRange(4, 12);

                    (int left, int depth) = rig.Depth(row);
                    left.ShouldBeGreaterThanOrEqualTo(2);
                    (left + depth).ShouldBeLessThanOrEqualTo(14);
                }

                rig.FootY.ShouldBe(29);
                (rig.HipY < rig.FootY).ShouldBeTrue();
            }
        }
    }

    private static float Hue(float diff)
        => ((diff + 540f) % 360f) - 180f;
}
