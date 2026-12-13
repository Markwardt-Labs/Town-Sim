namespace Markwardt.TownSim;

/// <summary>The colour ramps an appearance is painted with, derived once per character from the wardrobe's base colours.</summary>
internal sealed class Palette
{
    /// <summary>Builds the ramps for an appearance.</summary>
    /// <param name="a">The appearance.</param>
    /// <param name="dye">A hex colour that replaces the top's own, or null.</param>
    public Palette(Appearance a, string? dye = null)
    {
        Rgba skin = Rgba.Parse(Wardrobe.SkinTones[a.Skin]);
        Skin = Ramp.ForSkin(skin);
        Blush = Ramp.From(Rgba.Mix(skin, Rgba.Parse("d8505c"), 0.32f));
        Lip = Ramp.From(Rgba.Mix(skin, Rgba.Parse("9c3c4c"), 0.55f));
        Hair = Ramp.From(Wardrobe.HairColors[a.HairColor]);
        HairHighlight = Rgba.Mix(Hair.Light, Rgba.Parse("fff8e6"), 0.5f);
        Eye = Ramp.From(Wardrobe.EyeColors[a.Eyes]);
        Brow = Rgba.Parse(Wardrobe.HairColors[a.BrowColor]);
        Rgba top = Rgba.Parse(dye ?? Wardrobe.ClothColors[a.TopColor]);
        Top = Ramp.From(top);
        Under = Ramp.From(Rgba.Mix(top, Rgba.Parse("f4efe0"), 0.6f));
        Bottom = Ramp.From(Wardrobe.ClothColors[a.BottomColor]);
        Shoe = Ramp.From(Wardrobe.ClothColors[a.ShoeColor]);
        White = Ramp.From("f4f0e4");
        // Whichever of red and green stands out against the top.
        Wool = Ramp.From(top.R > top.G + 50 && top.R > top.B + 30 ? "3c8c5c" : "d0483c");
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

    /// <summary>Gets the eyes.</summary>
    public Ramp Eye { get; }

    /// <summary>Gets the colour of the eyebrows.</summary>
    public Rgba Brow { get; }

    /// <summary>Gets the top.</summary>
    public Ramp Top { get; }

    /// <summary>Gets a paler tone of the top's colour, for what is worn under or over it.</summary>
    public Ramp Under { get; }

    /// <summary>Gets the bright wool of a muffler.</summary>
    public Ramp Wool { get; }

    /// <summary>Gets the bottom.</summary>
    public Ramp Bottom { get; }

    /// <summary>Gets the footwear.</summary>
    public Ramp Shoe { get; }

    /// <summary>Gets off-white, for eye highlights and trim.</summary>
    public Ramp White { get; }
}
