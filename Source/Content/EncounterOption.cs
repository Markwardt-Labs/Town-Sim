namespace Markwardt.TownSim;

/// <summary>One thing a player may do at an encounter, what it costs and what comes of it.</summary>
internal sealed record EncounterOption
{
    /// <summary>Gets what the choice is called, without its cost.</summary>
    public required string Label { get; init; }

    /// <summary>Gets what is said once it is chosen.</summary>
    public required string Reply { get; init; }

    /// <summary>Gets the money it costs from the shared purse, or 0.</summary>
    public int Gold { get; init; }

    /// <summary>Gets the item it takes from the pack, or null for none.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of the item it takes.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets what comes of it, as the catalog words it: "item:id", "item:id:count", "gold:n", "lose:n", "lore:id", "fight:kind:count", "fight:kind:count:champion", "heal:n", "feed:kind:n", "points:villager:n", "skill:kind:n", "letter:from:item", "count:name" or "hurt:n".</summary>
    public IReadOnlyList<string> Outcomes { get; init; } = [];

    /// <summary>Gets a value indicating whether the encounter stays after this is chosen.</summary>
    public bool Stays { get; init; }

    /// <summary>Gets a value indicating whether the cost is only asked to be held and is not taken, as for a wrong answer to a riddle.</summary>
    public bool Spare { get; init; }
}
