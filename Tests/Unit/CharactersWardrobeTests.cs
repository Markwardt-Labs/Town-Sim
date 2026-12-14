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

    /// <summary>Every way of wearing every hairstyle looks different from the one before it.</summary>
    [Test]
    public void EveryHairVariantIsDrawn()
    {
        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            Neighbours(Wardrobe.Hairs[hair].Variants.Count, i => appearance with { Hair = hair, HairVariant = i }, $"{Wardrobe.Hairs[hair].Name} variant");
        }
    }

    /// <summary>The accent colour shows on every way of wearing the hair that names an accented part, and on no other.</summary>
    [Test]
    public void TheAccentShowsWhereItIsNamed()
    {
        for (int hair = 0; hair < Wardrobe.Hairs.Count; hair++)
        {
            for (int variant = 0; variant < Wardrobe.Hairs[hair].Variants.Count; variant++)
            {
                Appearance look = appearance with { Hair = hair, HairVariant = variant };
                bool changes = !painter.Paint(look with { HairAccent = 5 }, "idle").Pixels.SequenceEqual(painter.Paint(look with { HairAccent = 12 }, "idle").Pixels);

                changes.ShouldBe(Wardrobe.Hairs[hair].Variants[variant].Accent is not null, $"{Wardrobe.Hairs[hair].Name} {Wardrobe.Hairs[hair].Variants[variant].Name}");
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

    /// <summary>Every way of wearing every outfit looks different from the one before it.</summary>
    [Test]
    public void EveryOutfitVariantIsDrawn()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            Neighbours(Wardrobe.Outfits[outfit].Variants.Count, i => appearance.Dressed(outfit) with { OutfitVariant = i }, $"{Wardrobe.Outfits[outfit].Name} variant");
        }
    }

    /// <summary>Each colour an outfit names changes how it looks in every variant, and a colour it does not name changes nothing.</summary>
    [Test]
    public void EveryOutfitPartTakesItsColor()
    {
        for (int outfit = 0; outfit < Wardrobe.Outfits.Count; outfit++)
        {
            OutfitInfo info = Wardrobe.Outfits[outfit];

            for (int variant = 0; variant < info.Variants.Count; variant++)
            {
                for (int part = 0; part < 3; part++)
                {
                    Appearance dressed = appearance.Dressed(outfit) with { OutfitVariant = variant };
                    bool changes = !painter.Paint(dressed.WithOutfitColor(part, 5), "idle").Pixels.SequenceEqual(painter.Paint(dressed.WithOutfitColor(part, 12), "idle").Pixels);

                    changes.ShouldBe(part < info.Parts.Count, $"{info.Name} {info.Variants[variant].Name} colour {part + 1}");
                }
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
            info.Variants.ShouldNotBeEmpty();
            info.Variants.Select(variant => variant.Name).Distinct().Count().ShouldBe(info.Variants.Count);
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

        Rig.For(appearance with { Body = BodyType.Feminine }).Bust.ShouldBe(1);
        Rig.For(appearance with { Body = BodyType.Curvy }).Bust.ShouldBe(2);
        Rig.For(appearance with { Body = BodyType.Masculine }).Bust.ShouldBe(0);
        Rig.For(appearance with { Body = BodyType.Feminine, Child = true }).Bust.ShouldBe(0);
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
                    Brows = (BrowShape)(i % Wardrobe.BrowShapes.Count),
                    BrowColor = i % Wardrobe.HairColors.Count,
                    Hair = hair,
                    HairVariant = i % Wardrobe.Hairs[hair].Variants.Count,
                    Beard = i % Wardrobe.Beards.Count,
                    Outfit = outfit,
                    OutfitVariant = i % Wardrobe.Outfits[outfit].Variants.Count,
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
