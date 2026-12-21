namespace Markwardt.TownSim;

/// <summary>A whole outfit below the neck, worn as one choice, with the parts a player may colour and the axes it can be worn differently on.</summary>
internal sealed record OutfitInfo : IVariantSet
{
    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the names of the parts that take a colour of their own, one to three of them.</summary>
    public required IReadOnlyList<string> Parts { get; init; }

    /// <summary>Gets the colour each part is made in, as indices into the cloth colours.</summary>
    public required IReadOnlyList<int> Colors { get; init; }

    /// <summary>Gets what the outfit is before any option is chosen: its cut of top and the colours its pieces take.</summary>
    public required OutfitEffects Base { get; init; }

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;

    /// <inheritdoc />
    public AttireConcepts Concepts { get; init; } = AttireConcepts.All;

    /// <inheritdoc />
    public IReadOnlyList<VariantAxis> Axes { get; init; } = [];

    /// <inheritdoc />
    public IReadOnlyList<VariantConflict> Conflicts { get; init; } = [];

    /// <summary>Puts together how the outfit is worn from its base and the option chosen on each axis, applied in the order of the axes.</summary>
    /// <param name="choices">The choices; an axis they do not reach takes its first option.</param>
    /// <returns>The way of wearing it that the painters read.</returns>
    public OutfitVariant Wear(Choices choices)
    {
        OutfitVariant worn = Base.Apply(new OutfitVariant());
        Presentation fit = Presentation.Both;

        for (int axis = 0; axis < Axes.Count; axis++)
        {
            VariantOption option = this.Picked(axis, choices);
            worn = option.Effects is OutfitEffects effects ? effects.Apply(worn) : worn;
            fit &= option.Fit;
        }

        return worn with { Fit = fit };
    }
}
