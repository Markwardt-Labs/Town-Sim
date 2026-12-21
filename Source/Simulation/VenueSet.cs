namespace Markwardt.TownSim;

/// <summary>What the settlement has to offer a villager's day at one moment: the places they can go and what stands, grows and is open.</summary>
internal sealed class VenueSet
{
    /// <summary>Gets the named places of the settlement that can be gone to, with the building doors as "building:" and the building.</summary>
    public HashSet<string> Places { get; } = [];

    /// <summary>Gets the tile each named place stands on, for the places whose distance from a neighbor's door matters.</summary>
    public Dictionary<string, Cell> Spots { get; } = [];

    /// <summary>Gets the places that are small sights of the wild round the settlement, which can be reached from the plaza.</summary>
    public List<string> Landmarks { get; } = [];

    /// <summary>Gets what exists, as "project:", "building:", "area:", "villager:" and "work:" and the identifier.</summary>
    public HashSet<string> Facts { get; } = [];

    /// <summary>Tells whether everything an activity needs is there.</summary>
    /// <param name="needs">What it needs.</param>
    /// <returns>Whether it is.</returns>
    public bool Has(IEnumerable<string> needs)
        => needs.All(Facts.Contains);

    /// <summary>Finds the places a pattern stands for.</summary>
    /// <param name="pattern">A place, "landmark:*" for each small sight of the wild, or a name that ends in "*" for each place that begins so.</param>
    /// <returns>The places that exist, in a steady order.</returns>
    public IReadOnlyList<string> Resolve(string pattern)
        => pattern == "landmark:*" ? Landmarks
            : pattern.EndsWith('*') ? [.. Places.Where(place => place.StartsWith(pattern[..^1], StringComparison.Ordinal)).Order(StringComparer.Ordinal)]
            : Places.Contains(pattern) ? [pattern] : [];
}
