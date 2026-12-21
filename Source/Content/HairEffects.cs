namespace Markwardt.TownSim;

/// <summary>The parts of a hairstyle that an option sets, each left alone when null.</summary>
internal sealed record HairEffects : VariantEffects
{
    /// <summary>Gets whether the drawing is mirrored, so that a parting or braid is on the other side.</summary>
    public bool? Mirrored { get; init; }

    /// <summary>Gets what is worn in the hair.</summary>
    public HairAccessory? Accessory { get; init; }

    /// <summary>Gets what is worn in the hair as well as the accessory: a pin, leaf, feather or bell.</summary>
    public HairAccessory? Ornament { get; init; }

    /// <summary>Gets the name of the part drawn in the accent colour (a tie, ribbon or flower).</summary>
    public string? Accent { get; init; }

    /// <summary>Gets the name of the drawing that changes the hairstyle, such as a fringe or a tail, which is added to those the earlier axes chose.</summary>
    public string? Piece { get; init; }

    /// <summary>Gets which eye the hair hangs over.</summary>
    public EyeCover? Cover { get; init; }

    /// <summary>Puts what is set over a way of wearing the hairstyle.</summary>
    /// <param name="worn">What is worn so far.</param>
    /// <returns>The same with the parts this sets changed.</returns>
    public HairVariant Apply(HairVariant worn)
        => worn with
        {
            Mirrored = Mirrored ?? worn.Mirrored,
            Accessory = Accessory ?? worn.Accessory,
            Ornament = Ornament ?? worn.Ornament,
            Accent = Accent ?? worn.Accent,
            Cover = Cover ?? worn.Cover,
            Pieces = Piece is null ? worn.Pieces : [.. worn.Pieces, Piece],
        };
}
