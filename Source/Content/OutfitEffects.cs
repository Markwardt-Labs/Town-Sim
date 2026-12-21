namespace Markwardt.TownSim;

/// <summary>The pieces of an outfit that an option sets, each left alone when null.</summary>
internal sealed record OutfitEffects : VariantEffects
{
    /// <summary>Gets the cut of the top, as the painter numbers them.</summary>
    public int? Top { get; init; }

    /// <summary>Gets the cut of the trousers or skirt, as the painter numbers them.</summary>
    public int? Bottom { get; init; }

    /// <summary>Gets the footwear, as the painter numbers it.</summary>
    public int? Shoes { get; init; }

    /// <summary>Gets what is worn about the neck.</summary>
    public Neckwear? Neck { get; init; }

    /// <summary>Gets what is printed on the front of the top.</summary>
    public ShirtGraphic? Graphic { get; init; }

    /// <summary>Gets where the top's colour comes from.</summary>
    public ClothSource? TopCloth { get; init; }

    /// <summary>Gets where the colour of what shows under or beside the top comes from.</summary>
    public ClothSource? UnderCloth { get; init; }

    /// <summary>Gets where the trousers' or skirt's colour comes from.</summary>
    public ClothSource? BottomCloth { get; init; }

    /// <summary>Gets where the footwear's colour comes from.</summary>
    public ClothSource? ShoeCloth { get; init; }

    /// <summary>Gets where the neckwear's colour comes from.</summary>
    public ClothSource? NeckCloth { get; init; }

    /// <summary>Gets where the print's colour comes from.</summary>
    public ClothSource? PrintCloth { get; init; }

    /// <summary>Gets a garment worn over the top.</summary>
    public Overwear? Over { get; init; }

    /// <summary>Gets what is worn on the wrists and hands.</summary>
    public Wristwear? Wrists { get; init; }

    /// <summary>Gets what covers the bare part of the legs.</summary>
    public Legwear? Legs { get; init; }

    /// <summary>Gets what closes the top at the waist.</summary>
    public Waistwear? Waist { get; init; }

    /// <summary>Gets the detail worked into the top.</summary>
    public Trimming? Trim { get; init; }

    /// <summary>Gets how far the sleeves reach.</summary>
    public SleeveCut? Sleeve { get; init; }

    /// <summary>Gets where the colour of the over garment comes from.</summary>
    public ClothSource? OverCloth { get; init; }

    /// <summary>Gets where the colour of the gloves and wrist band comes from.</summary>
    public ClothSource? WristCloth { get; init; }

    /// <summary>Gets where the colour of the hosiery comes from.</summary>
    public ClothSource? LegCloth { get; init; }

    /// <summary>Gets where the colour of the sash, obi or rope comes from.</summary>
    public ClothSource? WaistCloth { get; init; }

    /// <summary>Gets where the colour of the trim comes from.</summary>
    public ClothSource? TrimCloth { get; init; }

    /// <summary>Puts what is set over a way of wearing the outfit.</summary>
    /// <param name="worn">What is worn so far.</param>
    /// <returns>The same with the pieces this sets changed.</returns>
    public OutfitVariant Apply(OutfitVariant worn)
        => worn with
        {
            Top = Top ?? worn.Top,
            Bottom = Bottom ?? worn.Bottom,
            Shoes = Shoes ?? worn.Shoes,
            Neck = Neck ?? worn.Neck,
            Graphic = Graphic ?? worn.Graphic,
            TopCloth = TopCloth ?? worn.TopCloth,
            UnderCloth = UnderCloth ?? worn.UnderCloth,
            BottomCloth = BottomCloth ?? worn.BottomCloth,
            ShoeCloth = ShoeCloth ?? worn.ShoeCloth,
            NeckCloth = NeckCloth ?? worn.NeckCloth,
            PrintCloth = PrintCloth ?? worn.PrintCloth,
            Over = Over ?? worn.Over,
            Wrists = Wrists ?? worn.Wrists,
            Legs = Legs ?? worn.Legs,
            Waist = Waist ?? worn.Waist,
            Trim = Trim ?? worn.Trim,
            Sleeve = Sleeve ?? worn.Sleeve,
            OverCloth = OverCloth ?? worn.OverCloth,
            WristCloth = WristCloth ?? worn.WristCloth,
            LegCloth = LegCloth ?? worn.LegCloth,
            WaistCloth = WaistCloth ?? worn.WaistCloth,
            TrimCloth = TrimCloth ?? worn.TrimCloth,
        };
}
