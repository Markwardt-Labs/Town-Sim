namespace Markwardt.TownSim;

/// <summary>What a villager asks of the settlement before they will move in, listed on the message board once those who come before them live here.</summary>
internal sealed record RecruitInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the villagers who have to live here before the board lists them, or an empty list for one listed from the start.</summary>
    public IReadOnlyList<string> After { get; init; } = [];

    /// <summary>Gets the few words the villager has pinned to the board to introduce themselves.</summary>
    public required string Intro { get; init; }

    /// <summary>Gets the favor that must be done for the board to list them, or null when none is asked.</summary>
    public string? Task { get; init; }

    /// <summary>Gets what the tent they will live in costs to put up.</summary>
    public required IReadOnlyDictionary<string, int> Tent { get; init; }

    /// <summary>Gets the money the tent costs.</summary>
    public int TentGold { get; init; }

    /// <summary>Gets the supplies they want handed over when they are recruited.</summary>
    public required IReadOnlyDictionary<string, int> Supplies { get; init; }

    /// <summary>Gets what they bring with them, which is left by their door, or an empty list.</summary>
    public IReadOnlyDictionary<string, int> Brings { get; init; } = new Dictionary<string, int>();
}
