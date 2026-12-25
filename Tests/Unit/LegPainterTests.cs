namespace Markwardt.TownSim;

/// <summary>What the legs wear is placed by how far along the leg it is, so that it is drawn from every side and on a seated leg as it is on one standing seen from the front, and no line of an outline is left lying across a leg.</summary>
internal sealed class LegPainterTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();
    private readonly BodyType[] bodies = [BodyType.Masculine, BodyType.Feminine];

    /// <summary>Every kind of footwear an outfit offers can be told from its others in profile alone, where laces, cuffs, buckles and straps are drawn as they are from the front.</summary>
    [Test]
    public void EveryFootwearShowsItsKindInProfile()
    {
        List<string> problems = [];

        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];
            int axis = info.AxisOf("Shoes");
            BodyType body = bodies.First(candidate => (info.Fit & candidate.Shown) != Presentation.None);
            Dictionary<string, string> seen = [];

            for (int option = 0; axis >= 0 && option < info.Axes[axis].Options.Count; option++)
            {
                Choices choices = Choices.Usual.With(axis, option);

                if (!info.Compatible(choices))
                {
                    continue;
                }

                CharacterStrip strip = painter.Paint(new Appearance { Body = body, Hair = 0 }.Dressed(outfit) with { OutfitChoices = choices }, "idle");
                string key = string.Join(",", Enumerable.Range(18, 14).SelectMany(y => Enumerable.Range(0, 16).Select(x => Pixel(strip, Direction.Right, x, y))));
                string name = info.Axes[axis].Options[option].Name;

                if (seen.TryGetValue(key, out string? twin))
                {
                    problems.Add($"{info.Name}: {name} looks like {twin}");
                }

                seen[key] = name;
            }
        }

        problems.ShouldBeEmpty();
    }

    /// <summary>The bare leg below the hem of a skirt is skin all the way down to the foot: the line under the hem does not lie across it.</summary>
    [Test]
    public void NoLineLiesAcrossALegBelowASkirt()
    {
        foreach (BodyType body in bodies)
        {
            Appearance look = Wearing("Summer", body, ("Bottoms", "Skirt"), ("Shoes", "Barefoot"));
            CharacterStrip strip = painter.Paint(look, "idle");
            Rgba skin = new Palette(look, null).Skin.Mid;
            int hem = Rig.For(look).HipY + 3;

            foreach (Direction direction in new[] { Direction.Down, Direction.Up })
            {
                foreach (int x in new[] { 5, 6, 9, 10 })
                {
                    for (int y = hem + 1; y <= 27; y++)
                    {
                        Pixel(strip, direction, x, y).ShouldBe(skin, $"{body} {direction} {x} {y}");
                    }
                }
            }
        }
    }

    /// <summary>A trouser leg goes on down to the shoe in its own colour: no line is drawn above the shoe.</summary>
    [Test]
    public void NoLineLiesAboveAShoe()
    {
        foreach (BodyType body in bodies)
        {
            Appearance look = Wearing("Farmhand", body, ("Bottoms", "Trousers"), ("Shoes", "Shoes"));
            CharacterStrip strip = painter.Paint(look, "idle");
            Rgba cloth = new Palette(look, null).Bottom.Mid;

            foreach (Direction direction in new[] { Direction.Down, Direction.Up })
            {
                foreach (int x in new[] { 5, 6, 9, 10 })
                {
                    Pixel(strip, direction, x, 27).ShouldBe(cloth, $"{body} {direction} {x}");
                }
            }
        }
    }

    /// <summary>A cut that is broader than the leg widens both legs alike, so that the figure stands the same on its left as on its right.</summary>
    [Test]
    public void BroadCutsWidenBothLegsAlike()
    {
        foreach ((string outfit, string cut) in new[] { ("Sailor", "Wide trousers"), ("Sailor", "Flared trousers"), ("Sailor", "Culottes"), ("Summer", "Harem trousers"), ("Summer", "Bloomers"), ("Farmhand", "Cargo"), ("Farmhand", "Joggers") })
        {
            foreach (BodyType body in bodies)
            {
                Appearance look = Wearing(outfit, body, ("Bottoms", cut), ("Shoes", "Shoes"));
                CharacterStrip strip = painter.Paint(look, "idle");

                for (int y = Rig.For(look).HipY + 3; y < 32; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        (Pixel(strip, Direction.Down, x, y).A > 0).ShouldBe(Pixel(strip, Direction.Down, 15 - x, y).A > 0, $"{cut} {body} {x} {y}");
                    }
                }
            }
        }
    }

    /// <summary>Seated in profile, where the legs are longer than standing, a cut that ends below the knee still reaches down the shin, and shorts cover the lap and leave the shin bare.</summary>
    [Test]
    public void ACutKeepsItsLengthOnASeatedLeg()
    {
        foreach (BodyType body in bodies)
        {
            Appearance capris = Wearing("Farmhand", body, ("Bottoms", "Capris"), ("Shoes", "Shoes"));
            Appearance shorts = Wearing("Farmhand", body, ("Bottoms", "Shorts"), ("Shoes", "Shoes"));
            int hip = Rig.For(capris).HipY;

            Count(capris, new Palette(capris, null).Bottom, hip + 2, 26).ShouldBeGreaterThan(0, $"{body} capris on the shin");
            Count(shorts, new Palette(shorts, null).Bottom, hip + 2, 26).ShouldBe(0, $"{body} shorts on the shin");
            Count(shorts, new Palette(shorts, null).Bottom, hip - 1, hip).ShouldBeGreaterThan(0, $"{body} shorts in the lap");
            Count(shorts, new Palette(shorts, null).Skin, hip + 2, 26).ShouldBeGreaterThan(0, $"{body} bare shin");
        }
    }

    /// <summary>Seated in profile a skirt lies in the lap and leaves the shins bare, a longer one hangs further down them, and a dress lies in the lap in its own colour.</summary>
    [Test]
    public void ASeatedSkirtLiesInTheLap()
    {
        foreach (BodyType body in bodies)
        {
            Appearance skirt = Wearing("Summer", body, ("Bottoms", "Skirt"), ("Shoes", "Barefoot"));
            Appearance longer = Wearing("Summer", body, ("Bottoms", "Long skirt"), ("Shoes", "Barefoot"));
            int hip = Rig.For(skirt).HipY;

            Count(skirt, new Palette(skirt, null).Bottom, hip - 1, hip + 1).ShouldBeGreaterThan(0, $"{body} lap");
            Count(skirt, new Palette(skirt, null).Bottom, hip + 2, 27).ShouldBe(0, $"{body} shins");
            Count(skirt, new Palette(skirt, null).Skin, hip + 2, 27).ShouldBeGreaterThan(0, $"{body} bare shins");
            Count(longer, new Palette(longer, null).Bottom, hip + 2, 27).ShouldBeGreaterThan(0, $"{body} longer skirt");
        }

        Appearance dress = Wearing("Sundress", BodyType.Feminine, ("Shoes", "Barefoot"));

        Count(dress, new Palette(dress, null).Top, Rig.For(dress).HipY - 1, Rig.For(dress).HipY).ShouldBeGreaterThan(0);
    }

    private Appearance Wearing(string outfit, BodyType body, params (string Axis, string Option)[] worn)
    {
        int index = Wardrobe.Outfits.ToList().FindIndex(candidate => candidate.Name == outfit);
        OutfitInfo info = Wardrobe.Outfits[index];
        Choices choices = Choices.Usual;

        foreach ((string axis, string option) in worn)
        {
            int at = info.AxisOf(axis);
            int chosen = info.Axes[at].Options.ToList().FindIndex(candidate => candidate.Name == option);

            chosen.ShouldBeGreaterThanOrEqualTo(0, $"{outfit} {axis} {option}");
            choices = choices.With(at, chosen);
        }

        return new Appearance { Body = body, Hair = 0 }.Dressed(index) with { OutfitChoices = choices };
    }

    // How many pixels in the lit tones of a material a sitter seen from the right shows ahead of the trunk, in the given rows.
    private int Count(Appearance look, Ramp ramp, int from, int to)
    {
        CharacterStrip strip = painter.Paint(look, "sit");

        return Enumerable.Range(from, to - from + 1).Sum(y => Enumerable.Range(10, 6).Count(x => Pixel(strip, Direction.Right, x, y) is Rgba pixel && (pixel == ramp.Mid || pixel == ramp.Light || pixel == ramp.Dark)));
    }

    private Rgba Pixel(CharacterStrip strip, Direction direction, int x, int y, int frame = 0)
    {
        int at = (((((int)direction * 32) + y) * strip.Frames * 16) + (frame * 16) + x) * 4;

        return new Rgba(strip.Pixels[at], strip.Pixels[at + 1], strip.Pixels[at + 2], strip.Pixels[at + 3]);
    }
}
