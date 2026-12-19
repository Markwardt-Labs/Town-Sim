namespace Markwardt.TownSim;

/// <summary>A refit that raises every ship in the harbor one level.</summary>
internal sealed record RefitInfo
{
    /// <summary>Gets the level it raises the fleet to.</summary>
    public required int Level { get; init; }

    /// <summary>Gets what the shipwright is paid.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets what it takes in materials.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }
}
