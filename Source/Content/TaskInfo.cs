namespace Markwardt.TownSim;

/// <summary>A favor a villager asks for once they live here: some things brought to them, which opens something up and, often, more favors.</summary>
internal sealed record TaskInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager who asks.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the short name of the favor.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the favors, of any villager, that must be done before this one is shown.</summary>
    public IReadOnlyList<string> After { get; init; } = [];

    /// <summary>Gets the home level the villager must have reached before this is shown.</summary>
    public int Home { get; init; }

    /// <summary>Gets what must be brought.</summary>
    public required IReadOnlyDictionary<string, int> Needs { get; init; }

    /// <summary>Gets the home level that doing this allows to be built, or 0 when it is not one of the favors for a home.</summary>
    public int Raises { get; init; }
}
