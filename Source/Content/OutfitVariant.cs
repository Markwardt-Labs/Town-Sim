namespace Markwardt.TownSim;

/// <summary>One way of wearing an outfit: the cut of each piece and which of the outfit's colours each one takes.</summary>
internal sealed record OutfitVariant
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the cut of the top, as the painter numbers them.</summary>
    public required int Top { get; init; }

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

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
