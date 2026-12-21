namespace Markwardt.TownSim;

/// <summary>One way of wearing a hairstyle, as the painters read it: which side it falls to, the drawings that change it and what is worn in it. It is made from the hairstyle's choices by <see cref="HairInfo.Wear" />.</summary>
internal sealed record HairVariant
{
    /// <summary>Gets a value indicating whether the drawing is mirrored, so that a parting or braid is on the other side.</summary>
    public bool Mirrored { get; init; }

    /// <summary>Gets what is worn in the hair.</summary>
    public HairAccessory Accessory { get; init; }

    /// <summary>Gets what is worn in the hair as well as the accessory.</summary>
    public HairAccessory Ornament { get; init; }

    /// <summary>Gets the name of the part drawn in the accent colour (a tie, ribbon or flower), or null when there is none.</summary>
    public string? Accent { get; init; }

    /// <summary>Gets the names of the drawings put over the hairstyle's own, in the order of the axes that chose them.</summary>
    public IReadOnlyList<string> Pieces { get; init; } = [];

    /// <summary>Gets which eye the hair hangs over, before it is mirrored.</summary>
    public EyeCover Cover { get; init; }

    /// <summary>Gets which body types every option it is made of is drawn for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
