namespace Markwardt.TownSim;

/// <summary>One way of wearing an outfit, as the painters read it: the cut of each piece and which of the outfit's colours each one takes. It is made from the outfit's choices by <see cref="OutfitInfo.Wear" />.</summary>
internal sealed record OutfitVariant
{
    /// <summary>Gets the cut of the top, as the painter numbers them.</summary>
    public int Top { get; init; }

    /// <summary>Gets the cut of the trousers or skirt, as the painter numbers them.</summary>
    public int Bottom { get; init; }

    /// <summary>Gets the footwear, as the painter numbers it.</summary>
    public int Shoes { get; init; }

    /// <summary>Gets what is worn about the neck.</summary>
    public Neckwear Neck { get; init; }

    /// <summary>Gets what is printed on the front of the top.</summary>
    public ShirtGraphic Graphic { get; init; }

    /// <summary>Gets where the top's colour comes from.</summary>
    public ClothSource TopCloth { get; init; } = ClothSource.First;

    /// <summary>Gets where the colour of what shows under or beside the top (a shirt, lining or sash) comes from.</summary>
    public ClothSource UnderCloth { get; init; } = ClothSource.Pale;

    /// <summary>Gets where the trousers' or skirt's colour comes from.</summary>
    public ClothSource BottomCloth { get; init; } = ClothSource.Second;

    /// <summary>Gets where the footwear's colour comes from.</summary>
    public ClothSource ShoeCloth { get; init; } = ClothSource.Third;

    /// <summary>Gets where the neckwear's colour comes from.</summary>
    public ClothSource NeckCloth { get; init; } = ClothSource.Second;

    /// <summary>Gets where the print's colour comes from.</summary>
    public ClothSource PrintCloth { get; init; } = ClothSource.Third;

    /// <summary>Gets a garment worn over the top.</summary>
    public Overwear Over { get; init; }

    /// <summary>Gets what is worn on the wrists and hands.</summary>
    public Wristwear Wrists { get; init; }

    /// <summary>Gets what covers the bare part of the legs.</summary>
    public Legwear Legs { get; init; }

    /// <summary>Gets what closes the top at the waist.</summary>
    public Waistwear Waist { get; init; }

    /// <summary>Gets the detail worked into the top.</summary>
    public Trimming Trim { get; init; }

    /// <summary>Gets how far the sleeves reach.</summary>
    public SleeveCut Sleeve { get; init; }

    /// <summary>Gets where the colour of the over garment comes from.</summary>
    public ClothSource OverCloth { get; init; } = ClothSource.Third;

    /// <summary>Gets where the colour of the gloves and wrist band comes from.</summary>
    public ClothSource WristCloth { get; init; } = ClothSource.Third;

    /// <summary>Gets where the colour of the hosiery comes from.</summary>
    public ClothSource LegCloth { get; init; } = ClothSource.Cream;

    /// <summary>Gets where the colour of the sash, obi or rope comes from.</summary>
    public ClothSource WaistCloth { get; init; } = ClothSource.Third;

    /// <summary>Gets where the colour of the trim comes from.</summary>
    public ClothSource TrimCloth { get; init; } = ClothSource.Pale;

    /// <summary>Gets which body types every option it is made of is drawn for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
