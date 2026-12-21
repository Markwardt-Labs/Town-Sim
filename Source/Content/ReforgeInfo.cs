namespace Markwardt.TownSim;

/// <summary>What it costs the blacksmith to take the setting out of a tool and set another in.</summary>
internal sealed record ReforgeInfo
{
    /// <summary>Gets the gold paid.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the materials used up.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }
}
