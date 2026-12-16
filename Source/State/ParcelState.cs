namespace Markwardt.TownSim;

/// <summary>A present for a neighbor or a pack of goods for another farmer, carried by the courier and arriving in the morning.</summary>
internal sealed record ParcelState
{
    /// <summary>Gets the player who sent it.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the neighbor it is addressed to, or null when it is for a farmer.</summary>
    public string? Villager { get; init; }

    /// <summary>Gets the farmer it is addressed to, or null when it is for a neighbor.</summary>
    public string? Recipient { get; init; }

    /// <summary>Gets what is inside, or null for a note alone.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of it there are.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the words that go with it, for a farmer.</summary>
    public string Note { get; init; } = "";
}
