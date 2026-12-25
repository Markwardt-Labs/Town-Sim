namespace Markwardt.TownSim;

/// <summary>One thing about how an outfit or hairstyle is worn that is chosen on its own, such as the bottoms, the shoes or the accessory. Standard names are shared by every outfit the same idea applies to.</summary>
internal sealed record VariantAxis
{
    /// <summary>Gets the name shown beside the options, which no other axis of the outfit or hairstyle shares.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it can be set to, the first being the usual one.</summary>
    public required IReadOnlyList<VariantOption> Options { get; init; }

    /// <summary>Gets whether its options are named by what the thing is like (long, rolled) and not as things of their own, so that one is spoken of with the axis's name after it.</summary>
    public bool Describes { get; init; }
}
