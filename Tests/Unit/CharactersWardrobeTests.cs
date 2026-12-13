namespace Markwardt.TownSim;

/// <summary>Tests that every wardrobe entry is drawn, and that neighbouring entries look different.</summary>
internal sealed class CharactersWardrobeTests(Node testScene) : TestClass(testScene)
{
    private readonly CharacterPainter painter = new();
    private readonly Appearance appearance = new() { Hair = 3 };

    /// <summary>Every hairstyle paints in every animation and differs from the one before it.</summary>
    [Test]
    public void EveryHairstyleIsDrawn()
        => Neighbours(Wardrobe.HairStyles.Count, i => appearance with { Hair = i }, "hairstyle");

    /// <summary>Every facial hair style differs from the one before it.</summary>
    [Test]
    public void EveryBeardIsDrawn()
        => Neighbours(Wardrobe.Beards.Count, i => appearance with { Beard = i }, "beard");

    /// <summary>Every top differs from the one before it.</summary>
    [Test]
    public void EveryTopIsDrawn()
        => Neighbours(Wardrobe.Tops.Count, i => appearance with { Top = i }, "top");

    /// <summary>Every bottom differs from the one before it.</summary>
    [Test]
    public void EveryBottomIsDrawn()
        => Neighbours(Wardrobe.Bottoms.Count, i => appearance with { Bottom = i }, "bottom");

    /// <summary>Every kind of footwear differs from the one before it.</summary>
    [Test]
    public void EveryShoeIsDrawn()
        => Neighbours(Wardrobe.Shoes.Count, i => appearance with { Shoes = i }, "shoes");

    /// <summary>Every accessory differs from the one before it.</summary>
    [Test]
    public void EveryAccessoryIsDrawn()
        => Neighbours(Wardrobe.Accessories.Count, i => appearance with { Accessory = i }, "accessory");

    /// <summary>A dress replaces the bottom, so changing the bottom under it changes nothing.</summary>
    [Test]
    public void DressReplacesTheBottom()
    {
        Appearance dress = appearance with { Top = 11 };
        painter.Paint(dress with { Bottom = 0 }, "idle").Pixels.ShouldBe(painter.Paint(dress with { Bottom = 3 }, "idle").Pixels);
        painter.Paint(dress with { Bottom = 0, BottomColor = 5 }, "idle").Pixels.ShouldBe(painter.Paint(dress with { Bottom = 0, BottomColor = 8 }, "idle").Pixels);
    }

    /// <summary>Every colour of every list gives a different picture from the one before it, at the extremes too.</summary>
    [Test]
    public void EveryColorIsDrawn()
    {
        Neighbours(Wardrobe.SkinTones.Count, i => appearance with { Skin = i }, "skin");
        Neighbours(Wardrobe.HairColors.Count, i => appearance with { HairColor = i }, "hair colour");
        Neighbours(Wardrobe.EyeColors.Count, i => appearance with { Eyes = i }, "eyes");
        Neighbours(Wardrobe.ClothColors.Count, i => appearance with { TopColor = i }, "top colour");
        Neighbours(Wardrobe.ClothColors.Count, i => appearance with { BottomColor = i }, "bottom colour");
        Neighbours(Wardrobe.ClothColors.Count, i => appearance with { ShoeColor = i }, "shoe colour");
    }

    /// <summary>Every wardrobe entry paints in every animation without failing, for an adult and a child.</summary>
    [Test]
    public void EverythingPaintsInEveryAnimation()
    {
        foreach (bool child in new[] { false, true })
        {
            for (int i = 0; i < 18; i++)
            {
                Appearance look = new()
                {
                    Child = child,
                    Head = (HeadShape)(i % Wardrobe.HeadShapes.Count),
                    Brows = (BrowShape)(i % Wardrobe.BrowShapes.Count),
                    BrowColor = i % Wardrobe.HairColors.Count,
                    Build = (Build)(i / 3 % 3),
                    Hair = i,
                    Beard = i % Wardrobe.Beards.Count,
                    Top = i % Wardrobe.Tops.Count,
                    Bottom = i % Wardrobe.Bottoms.Count,
                    Shoes = i % Wardrobe.Shoes.Count,
                    Accessory = i % Wardrobe.Accessories.Count,
                    Skin = i % Wardrobe.SkinTones.Count,
                    HairColor = i % Wardrobe.HairColors.Count,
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
