namespace Markwardt.TownSim;

/// <summary>A helmet of the combat attire, drawn over the hair and, for the ones that close over the face, the face, with the axes it can be worn differently on.</summary>
internal sealed record HelmetInfo : IVariantSet
{
    /// <summary>Gets the metals helmets are made of, as hex colours: iron, steel, bronze, gilt and black.</summary>
    public static IReadOnlyList<string> Metals { get; } = ["7d8696", "b9c2d0", "b27a3c", "e0b848", "3c3c4c"];

    /// <summary>Gets the name shown in the wardrobe.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the shape the painter draws.</summary>
    public required HelmetStyle Style { get; init; }

    /// <summary>Gets a value indicating whether it covers the whole face, so that neither the face nor facial hair is drawn.</summary>
    public bool CoversFace { get; init; }

    /// <summary>Gets which body types randomizing draws it for.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;

    /// <inheritdoc />
    public AttireConcepts Concepts { get; init; } = AttireConcepts.Combat;

    /// <inheritdoc />
    public IReadOnlyList<VariantAxis> Axes { get; init; } = [];

    /// <inheritdoc />
    public IReadOnlyList<VariantConflict> Conflicts { get; init; } = [];

    /// <summary>Puts together how the helmet is worn from the option chosen on each axis, applied in the order of the axes.</summary>
    /// <param name="choices">The choices; an axis they do not reach takes its first option.</param>
    /// <returns>The way of wearing it that the painter reads.</returns>
    public HelmetVariant Wear(Choices choices)
    {
        HelmetVariant worn = new() { Style = Style };

        for (int axis = 0; axis < Axes.Count; axis++)
        {
            worn = this.Picked(axis, choices).Effects is HelmetEffects effects ? effects.Apply(worn) : worn;
        }

        return worn;
    }
}
