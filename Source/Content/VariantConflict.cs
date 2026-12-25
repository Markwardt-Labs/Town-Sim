namespace Markwardt.TownSim;

/// <summary>A combination of options that does not work, as the conditions that must all hold at once for it to be one. Either it cannot be worn at all, or it can although what the first condition names does not show while the others are worn.</summary>
internal sealed record VariantConflict
{
    /// <summary>Gets the conditions, each on a different axis.</summary>
    public required IReadOnlyList<VariantPick> Picks { get; init; }

    /// <summary>Gets a value indicating whether the combination can be worn although the options of the first condition are hidden by what the others name, as a print is under a cloak: such an option is kept when the cloak is put on and is only not offered while it is worn, and nothing is refused.</summary>
    public bool Hidden { get; init; }
}
