namespace Markwardt.TownSim;

/// <summary>A milestone that earns a farmer a sunpetal, and with it more strength for good.</summary>
internal sealed record PetalInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what earns it.</summary>
    public required string Deed { get; init; }
}
