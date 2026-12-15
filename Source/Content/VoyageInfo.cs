namespace Markwardt.TownSim;

/// <summary>A course the settlement's airship can fly, and what it brings home.</summary>
internal sealed record VoyageInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name of the place she flies to.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what is to be had there.</summary>
    public required string Draw { get; init; }

    /// <summary>Gets the least money her cargo fetches.</summary>
    public required int LeastGold { get; init; }

    /// <summary>Gets the most money her cargo fetches.</summary>
    public required int MostGold { get; init; }

    /// <summary>Gets the things one of which she brings back, each with how many of it; empty when she brings only money.</summary>
    public required IReadOnlyDictionary<string, int> Cargo { get; init; }
}
