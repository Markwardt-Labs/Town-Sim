namespace Markwardt.TownSim;

/// <summary>The colour ramps an appearance is painted with, derived once per character from the wardrobe's base colours.</summary>
internal sealed class Palette
{
    /// <summary>Builds the ramps for an appearance.</summary>
    /// <param name="a">The appearance.</param>
    /// <param name="dye">A hex colour that replaces the outfit's first colour, or null.</param>
    public Palette(Appearance a, string? dye = null)
    {
        Rgba skin = Rgba.Parse(Wardrobe.SkinTones[a.Skin]);
        Skin = Ramp.ForSkin(skin);
        Blush = Ramp.From(Rgba.Mix(skin, Rgba.Parse("d8505c"), 0.32f));
        Lip = Ramp.From(Rgba.Mix(skin, Rgba.Parse("9c3c4c"), 0.55f));
        Hair = Ramp.From(Wardrobe.HairColors[a.HairColor]);
        HairHighlight = Rgba.Mix(Hair.Light, Rgba.Parse("fff8e6"), 0.5f);
        Eye = Ramp.From(Wardrobe.EyeColors[a.Eyes]);
        Brow = Rgba.Mix(Rgba.Parse(Wardrobe.HairColors[a.HairColor]), Rgba.Parse("0e0c0e"), 0.88f);
        Accent = Ramp.From(Wardrobe.ClothColors[Math.Clamp(a.HairAccent, 0, Wardrobe.ClothColors.Count - 1)]);

        OutfitVariant clothes = a.Clothes;
        Rgba first = Rgba.Parse(dye ?? Wardrobe.ClothColors[a.OutfitColor]);

        Rgba Cloth(ClothSource source)
            => source switch
            {
                ClothSource.First => first,
                ClothSource.Second => Rgba.Parse(Wardrobe.ClothColors[a.OutfitColor2]),
                ClothSource.Third => Rgba.Parse(Wardrobe.ClothColors[a.OutfitColor3]),
                ClothSource.Pale => Rgba.Mix(first, Rgba.Parse("f4efe0"), 0.6f),
                ClothSource.Leather => Rgba.Parse("7a4a2a"),
                ClothSource.Cream => Rgba.Parse("f4efe0"),
                _ => Rgba.Parse("3a3440"),
            };

        Rgba top = Cloth(clothes.TopCloth);
        Top = Ramp.From(top);
        Under = Ramp.From(Cloth(clothes.UnderCloth));
        Bottom = Ramp.From(Cloth(clothes.BottomCloth));
        Shoe = Ramp.From(Cloth(clothes.ShoeCloth));
        Print = Ramp.From(Cloth(clothes.PrintCloth));
        White = Ramp.From("f4f0e4");
        Belt = Ramp.From("6a4426");
        // Whichever of red and green stands out against the top, for a muffler put on against the snow.
        Neck = a.Wrapped && clothes.Neck == Neckwear.None
            ? Ramp.From(top.R > top.G + 50 && top.R > top.B + 30 ? "3c8c5c" : "d0483c")
            : Ramp.From(Cloth(clothes.NeckCloth));
    }

    /// <summary>Gets the skin.</summary>
    public Ramp Skin { get; }

    /// <summary>Gets the pink of cheeks.</summary>
    public Ramp Blush { get; }

    /// <summary>Gets the colour of the mouth.</summary>
    public Ramp Lip { get; }

    /// <summary>Gets the hair and beard.</summary>
    public Ramp Hair { get; }

    /// <summary>Gets the fourth, brightest tone of the hair, the hair's own lit tone lifted toward warm cream, used sparingly for strands on the crown and beside the face.</summary>
    public Rgba HairHighlight { get; }

    /// <summary>Gets the colour of what is worn in the hair: ties, ribbons, bands, clips and flowers.</summary>
    public Ramp Accent { get; }

    /// <summary>Gets the eyes.</summary>
    public Ramp Eye { get; }

    /// <summary>Gets the colour of the eyebrows.</summary>
    public Rgba Brow { get; }

    /// <summary>Gets the top.</summary>
    public Ramp Top { get; }

    /// <summary>Gets what shows under, over or beside the top: a shirt under a waistcoat, apron or overalls, a lining, trim or a sash.</summary>
    public Ramp Under { get; }

    /// <summary>Gets the scarf or muffler.</summary>
    public Ramp Neck { get; }

    /// <summary>Gets what is printed on the top.</summary>
    public Ramp Print { get; }

    /// <summary>Gets the trousers or skirt.</summary>
    public Ramp Bottom { get; }

    /// <summary>Gets the footwear.</summary>
    public Ramp Shoe { get; }

    /// <summary>Gets the leather of a belt.</summary>
    public Ramp Belt { get; }

    /// <summary>Gets off-white, for eye highlights and trim.</summary>
    public Ramp White { get; }
}
