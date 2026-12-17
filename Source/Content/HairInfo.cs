namespace Markwardt.TownSim;

/// <summary>A hairstyle, drawn by the hair book entry of the same index, with its variants.</summary>
internal sealed record HairInfo
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the ways of wearing it, the first being the usual one.</summary>
    public required IReadOnlyList<HairVariant> Variants { get; init; }

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
