namespace Markwardt.TownSim;

/// <summary>A hairstyle, drawn by the hair book entry of the same index, with the axes it can be worn differently on.</summary>
internal sealed record HairInfo : IVariantSet
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what the hairstyle is before any option is chosen, such as the accent it always has.</summary>
    public HairEffects Base { get; init; } = new();

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;

    /// <inheritdoc />
    public AttireConcepts Concepts { get; init; } = AttireConcepts.All;

    /// <inheritdoc />
    public IReadOnlyList<VariantAxis> Axes { get; init; } = [];

    /// <inheritdoc />
    public IReadOnlyList<VariantConflict> Conflicts { get; init; } = [];

    /// <summary>Puts together how the hairstyle is worn from its base and the option chosen on each axis, applied in the order of the axes.</summary>
    /// <param name="choices">The choices; an axis they do not reach takes its first option.</param>
    /// <returns>The way of wearing it that the painters read.</returns>
    public HairVariant Wear(Choices choices)
    {
        HairVariant worn = Base.Apply(new HairVariant());
        Presentation fit = Presentation.Both;

        for (int axis = 0; axis < Axes.Count; axis++)
        {
            VariantOption option = this.Picked(axis, choices);
            worn = option.Effects is HairEffects effects ? effects.Apply(worn) : worn;
            fit &= option.Fit;
        }

        return worn with { Fit = fit };
    }
}
