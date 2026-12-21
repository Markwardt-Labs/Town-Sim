namespace Markwardt.TownSim;

/// <summary>The monsters that may be met on a band of mine floors above the deep strata, either on any floor of the band or only on floors of one theme.</summary>
internal sealed record MineTier
{
    /// <summary>Gets the first floor of the band.</summary>
    public required int FromFloor { get; init; }

    /// <summary>Gets the last floor of the band.</summary>
    public required int ToFloor { get; init; }

    /// <summary>Gets the theme whose floors it adds to, or null for every floor of the band.</summary>
    public string? Theme { get; init; }

    /// <summary>Gets a value indicating whether this is a side pool added over the bands and themes rather than one of them.</summary>
    public bool Extra { get; init; }

    /// <summary>Gets each kind of monster and how often it is drawn next to the others.</summary>
    public required IReadOnlyDictionary<string, int> Kinds { get; init; }
}
