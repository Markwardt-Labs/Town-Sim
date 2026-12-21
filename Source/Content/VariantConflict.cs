namespace Markwardt.TownSim;

/// <summary>A combination of options that cannot be worn together, as the conditions that must all hold at once for it to be one.</summary>
internal sealed record VariantConflict
{
    /// <summary>Gets the conditions, each on a different axis.</summary>
    public required IReadOnlyList<VariantPick> Picks { get; init; }
}
