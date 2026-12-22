namespace Markwardt.TownSim;

/// <summary>One thing an axis can be set to, such as shorts for the bottoms or a headband for the accessory.</summary>
internal sealed record VariantOption
{
    /// <summary>Gets the name shown in the wardrobe, which no other option of the axis shares.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what choosing it changes.</summary>
    public required VariantEffects Effects { get; init; }

    /// <summary>Gets which body types it is for, where the wardrobe keeps to what suits the body.</summary>
    public Presentation Fit { get; init; } = Presentation.Both;

    /// <summary>Gets which attires offer it.</summary>
    public AttireConcepts Concepts { get; init; } = AttireConcepts.All;
}
