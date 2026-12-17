namespace Markwardt.TownSim;

/// <summary>One way of wearing a hairstyle: which side it falls to and what is worn in it.</summary>
internal sealed record HairVariant
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets a value indicating whether the drawing is mirrored, so that a parting or braid is on the other side.</summary>
    public bool Mirrored { get; init; }

    /// <summary>Gets what is worn in the hair.</summary>
    public HairAccessory Accessory { get; init; }

    /// <summary>Gets the name of the part drawn in the accent colour (a tie, ribbon or flower), or null when there is none.</summary>
    public string? Accent { get; init; }

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
