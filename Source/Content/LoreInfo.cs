namespace Markwardt.TownSim;

/// <summary>A page of the valley's lore, turned up by a story or a place and read in the journal by everyone once found.</summary>
internal sealed record LoreInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the heading.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the words.</summary>
    public required string Text { get; init; }

    /// <summary>Gets where it belongs: a villager's identifier for a story, or "mine", "barrow" or "vault".</summary>
    public required string Source { get; init; }
}
