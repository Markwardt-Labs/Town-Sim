namespace Markwardt.TownSim;

/// <summary>A condition on one axis: its chosen option is one of some named options, or, when negated, none of them.</summary>
internal sealed record VariantPick
{
    /// <summary>Gets the name of the axis.</summary>
    public required string Axis { get; init; }

    /// <summary>Gets the names of the options.</summary>
    public required IReadOnlyList<string> Options { get; init; }

    /// <summary>Gets a value indicating whether the condition holds when the chosen option is none of <see cref="Options" />, which says that an option needs one of them.</summary>
    public bool Negated { get; init; }
}
