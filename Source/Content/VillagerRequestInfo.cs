namespace Markwardt.TownSim;

/// <summary>What a villager asks for before their home can be raised another level.</summary>
internal sealed record VillagerRequestInfo
{
    /// <summary>Gets the villager who asks.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the home level they have, which the request is for raising: 0 for a tent.</summary>
    public required int Level { get; init; }

    /// <summary>Gets the item asked for.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how many of it.</summary>
    public required int Count { get; init; }
}
