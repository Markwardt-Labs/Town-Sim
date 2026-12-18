namespace Markwardt.TownSim;

/// <summary>A finer material a place gives up now and then when a tree is felled or a plain rock is broken there.</summary>
internal sealed record SourceInfo
{
    /// <summary>Gets the area, or "mine" for the floors of the mine.</summary>
    public required string Area { get; init; }

    /// <summary>Gets what has to be felled or broken: a tree or a rock.</summary>
    public required ObjectKind Kind { get; init; }

    /// <summary>Gets the material.</summary>
    public required string Item { get; init; }

    /// <summary>Gets the chance in a hundred that it turns up.</summary>
    public required int Chance { get; init; }

    /// <summary>Gets the most that can turn up at once.</summary>
    public int Most { get; init; } = 2;

    /// <summary>Gets the first mine floor it turns up on, for the mine.</summary>
    public int Floor { get; init; }
}
