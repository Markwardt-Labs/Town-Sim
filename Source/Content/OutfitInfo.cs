namespace Markwardt.TownSim;

/// <summary>A whole outfit below the neck, worn as one choice, with the parts a player may colour and its variants.</summary>
internal sealed record OutfitInfo
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the names of the parts that take a colour of their own, one to three of them.</summary>
    public required IReadOnlyList<string> Parts { get; init; }

    /// <summary>Gets the colour each part is made in, as indices into the cloth colours.</summary>
    public required IReadOnlyList<int> Colors { get; init; }

    /// <summary>Gets the ways of wearing it, the first being the usual one.</summary>
    public required IReadOnlyList<OutfitVariant> Variants { get; init; }

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;
}
