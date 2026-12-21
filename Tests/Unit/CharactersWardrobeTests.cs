namespace Markwardt.TownSim;

/// <summary>Tests that every wardrobe entry is drawn, and that neighbouring entries look different.</summary>
internal sealed class CharactersWardrobeTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();
    private readonly Appearance appearance = new() { Hair = 3 };

    /// <summary>Every hairstyle looks different from the one before it.</summary>
    [Test]
    public void EveryHairstyleIsDrawn()
        => Neighbours(Wardrobe.Hairs.Count, i => appearance with { Hair = i }, "hairstyle");

    /// <summary>Every option of every axis of every hairstyle looks different from the one before it.</summary>
    [Test]
    public void EveryHairVariantIsDrawn()
    {
        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            for (int axis = 0; axis < Wardrobe.Hairs[hair].Axes.Count; axis++)
            {
                Neighbours(Wardrobe.Hairs[hair].Axes[axis].Options.Count, i => appearance with { Hair = hair, HairChoices = Choices.Usual.With(axis, i) }, $"{Wardrobe.Hairs[hair].Name} {Wardrobe.Hairs[hair].Axes[axis].Name}");
            }
        }
    }

    /// <summary>The accent colour shows on every way of wearing the hair that names an accented part, and on no other.</summary>
    [Test]
    public void TheAccentShowsWhereItIsNamed()
    {
        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            foreach (Choices variant in ChoiceCases.Of(Wardrobe.Hairs[hair]))
            {
                Appearance look = appearance with { Hair = hair, HairChoices = variant };
                bool changes = !painter.Paint(look with { HairAccent = 5 }, "idle").Pixels.SequenceEqual(painter.Paint(look with { HairAccent = 12 }, "idle").Pixels);

                changes.ShouldBe(look.Hairdo.Accent is not null, $"{Wardrobe.Hairs[hair].Name} {ChoiceCases.Name(Wardrobe.Hairs[hair], variant)}");
            }
        }
    }

    /// <summary>Every facial hair looks different from the one before it.</summary>
    [Test]
    public void EveryBeardIsDrawn()
        => Neighbours(Wardrobe.Beards.Count, i => appearance with { Beard = i }, "beard");

    /// <summary>Every outfit looks different from the one before it.</summary>
    [Test]
    public void EveryOutfitIsDrawn()
        => Neighbours(Wardrobe.Outfits.Count, i => appearance.Dressed(i), "outfit");

    /// <summary>Each colour an outfit names changes how it looks in some way of wearing it, and a colour it does not name changes nothing in any.</summary>
    [Test]
    public void EveryOutfitPartTakesItsColor()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];

            for (int part = 0; part < 3; part++)
            {
                bool changes = ChoiceCases.Of(info).Any(variant =>
                {
                    Appearance dressed = appearance.Dressed(outfit) with { OutfitChoices = variant };

                    return !painter.Paint(dressed.WithOutfitColor(part, 5), "idle").Pixels.SequenceEqual(painter.Paint(dressed.WithOutfitColor(part, 12), "idle").Pixels);
                });

                changes.ShouldBe(part < info.Parts.Count, $"{info.Name} colour {part + 1}");
            }
        }
    }

    /// <summary>An outfit names as many colours as it is made in, between one and three, all of them distinct names.</summary>
    [Test]
    public void OutfitsNameTheirParts()
    {
        foreach (OutfitInfo info in Wardrobe.Outfits)
        {
            info.Parts.Count.ShouldBeInRange(1, 3);
            info.Colors.Count.ShouldBe(info.Parts.Count);
            info.Parts.Distinct().Count().ShouldBe(info.Parts.Count);
        }
    }

    /// <summary>Every body looks different from every other, and the feminine ones have a bust that shows from the front.</summary>
    [Test]
    public void EveryBodyIsDrawn()
    {
        List<byte[]> bodies = [.. Enumerable.Range(0, Wardrobe.Bodies.Count).Select(i => painter.Paint(appearance with { Body = (BodyType)i }, "idle").Pixels)];

        for (int i = 0; i < bodies.Count; i++)
        {
            for (int j = i + 1; j < bodies.Count; j++)
            {
                bodies[i].SequenceEqual(bodies[j]).ShouldBeFalse($"{Wardrobe.Bodies[i]} looks like {Wardrobe.Bodies[j]}");
            }
        }

        Rig.For(appearance with { Body = BodyType.Feminine }).Bust.ShouldBeTrue();
        Rig.For(appearance with { Body = BodyType.Masculine }).Bust.ShouldBeFalse();
        Rig.For(appearance with { Body = BodyType.Feminine, Child = true }).Bust.ShouldBeFalse();
    }

    /// <summary>Every colour of skin, hair and eyes looks different from the one before it.</summary>
    [Test]
    public void EveryColorIsDrawn()
    {
        Neighbours(Wardrobe.SkinTones.Count, i => appearance with { Skin = i }, "skin");
        Neighbours(Wardrobe.HairColors.Count, i => appearance with { HairColor = i }, "hair colour");
        Neighbours(Wardrobe.EyeColors.Count, i => appearance with { Eyes = i }, "eyes");
        Neighbours(Wardrobe.ClothColors.Count, i => appearance with { OutfitColor = i }, "first colour");
    }

    /// <summary>Every body, hairstyle and outfit, as a grown-up and as a child, paints a whole strip in every animation.</summary>
    [Test]
    public void EverythingPaintsInEveryAnimation()
    {
        foreach (bool child in new[] { false, true })
        {
            for (int i = 0; i < Math.Max(Wardrobe.Hairs.Count, Wardrobe.Outfits.Count); i++)
            {
                int outfit = i % Wardrobe.Outfits.Count;
                int hair = i % Wardrobe.Hairs.Count;
                Appearance look = new()
                {
                    Child = child,
                    Body = (BodyType)(i % Wardrobe.Bodies.Count),
                    Hair = hair,
                    HairChoices = ChoiceCases.Of(Wardrobe.Hairs[hair])[i % ChoiceCases.Of(Wardrobe.Hairs[hair]).Count],
                    Beard = i % Wardrobe.Beards.Count,
                    Outfit = outfit,
                    OutfitChoices = ChoiceCases.Of(Wardrobe.Outfits[outfit])[i % ChoiceCases.Of(Wardrobe.Outfits[outfit]).Count],
                    Skin = i % Wardrobe.SkinTones.Count,
                    HairColor = i % Wardrobe.HairColors.Count,
                    Wrapped = i % 3 == 0,
                };

                foreach (AnimationInfo info in painter.Animations)
                {
                    painter.Paint(look, info.Name).Pixels.Length.ShouldBe(info.Frames * 16 * 128 * 4);
                }
            }
        }
    }

    private void Neighbours(int count, Func<int, Appearance> make, string what)
    {
        for (int i = 1; i < count; i++)
        {
            foreach (string animation in new[] { "idle", "walk" })
            {
                painter.Paint(make(i), animation).Pixels.ShouldNotBe(painter.Paint(make(i - 1), animation).Pixels, $"{what} {i} looks like {what} {i - 1} in {animation}");
            }
        }
    }
}
