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
        HairRim = skin.Luma < 80f && MathF.Abs(Hair.Mid.Luma - skin.Luma) < 35f ? Hair.Light : null;
        Streak = Ramp.From(Streaked(Wardrobe.HairColors[a.HairColor]));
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
                ClothSource.Steel => Rgba.Parse("8e98aa"),
                ClothSource.Stitch => Rgba.Mix(first, Rgba.Parse(first.Luma < 70f ? "f4efe0" : "241e2e"), 0.3f),
                _ => Rgba.Parse("3a3440"),
            };

        Rgba top = Cloth(clothes.TopCloth);
        Top = Ramp.From(top);
        Under = Ramp.From(Cloth(clothes.UnderCloth));
        Bottom = Ramp.From(Cloth(clothes.BottomCloth));
        Shoe = Ramp.From(Cloth(clothes.ShoeCloth));
        Print = Ramp.From(Cloth(clothes.PrintCloth));
        Over = Ramp.From(Cloth(clothes.OverCloth));
        Wrist = Ramp.From(Cloth(clothes.WristCloth));
        Hose = Ramp.From(Cloth(clothes.LegCloth));
        Waist = Ramp.From(Cloth(clothes.WaistCloth));
        Trim = Ramp.From(Cloth(clothes.TrimCloth));
        White = Ramp.From("f4f0e4");
        Gold = Ramp.From("e4bc4c");
        Silver = Ramp.From("b8c0cc");
        Hemp = Ramp.From("b89a62");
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

    /// <summary>Gets the lighter edge the hair takes where it meets skin as dark as itself, so that the hairline shows, or null where the two stand apart by themselves.</summary>
    public Rgba? HairRim { get; }

    /// <summary>Gets the colour of what is worn in the hair: ties, ribbons, bands, clips and flowers.</summary>
    public Ramp Accent { get; }

    /// <summary>Gets the second colour of dyed hair: the hair's colour lightened toward cream, or for pale hair a warm deep tone.</summary>
    public Ramp Streak { get; }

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

    /// <summary>Gets the garment worn over the top.</summary>
    public Ramp Over { get; }

    /// <summary>Gets the gloves and the wrist band.</summary>
    public Ramp Wrist { get; }

    /// <summary>Gets the tights, socks and stockings.</summary>
    public Ramp Hose { get; }

    /// <summary>Gets the sash, obi or rope at the waist.</summary>
    public Ramp Waist { get; }

    /// <summary>Gets the trim of a top.</summary>
    public Ramp Trim { get; }

    /// <summary>Gets gold, for buckles, bangles and pendants.</summary>
    public Ramp Gold { get; }

    /// <summary>Gets silver, for watches and clasps.</summary>
    public Ramp Silver { get; }

    /// <summary>Gets undyed rope.</summary>
    public Ramp Hemp { get; }

    /// <summary>Gets the leather of a belt.</summary>
    public Ramp Belt { get; }

    /// <summary>Gets off-white, for eye highlights and trim.</summary>
    public Ramp White { get; }

    private Rgba Streaked(string hair)
    {
        Rgba color = Rgba.Parse(hair);

        return color.Luma > 150f ? Rgba.Mix(color, Rgba.Parse("7a4a8c"), 0.55f) : Rgba.Mix(color, Rgba.Parse("fff4dc"), 0.6f);
    }
}
