namespace Markwardt.TownSim;

/// <summary>One level of the outpost raised on an island's shore.</summary>
internal sealed record OutpostInfo
{
    /// <summary>Gets the level it raises the outpost to, from 1.</summary>
    public required int Level { get; init; }

    /// <summary>Gets the gold it takes.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the materials it takes.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }
}
