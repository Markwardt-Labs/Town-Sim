namespace Markwardt.TownSim;

/// <summary>A place in the settlement where something is built by bringing materials to its sign once construction has been started, and how far along it is.</summary>
internal sealed record PlotInfo
{
    /// <summary>Gets the identifier: a project, "tent_" and a villager, or "upgrade_" and a villager.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what is being built.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it is for.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the heading it is listed under.</summary>
    public required string Group { get; init; }

    /// <summary>Gets everything it takes.</summary>
    public required IReadOnlyDictionary<string, int> Materials { get; init; }

    /// <summary>Gets all the money it takes.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets what has been brought so far.</summary>
    public required IReadOnlyDictionary<string, int> Delivered { get; init; }

    /// <summary>Gets the money paid in so far.</summary>
    public required int Paid { get; init; }

    /// <summary>Gets the tile of the map where its sign stands.</summary>
    public required Cell Site { get; init; }

    /// <summary>Gets the ground fenced off for it once construction has been started, or null before that.</summary>
    public Footprint? Area { get; init; }

    /// <summary>Gets everything else that has to happen before the villager the tent is for can move in, met or not.</summary>
    public IReadOnlyList<PlotRequirement> Requirements { get; init; } = [];

    /// <summary>Gets a value indicating whether construction has been started, which is what puts its sign up.</summary>
    public bool Started { get; init; }

    /// <summary>Gets a value indicating whether anything has been brought to it yet.</summary>
    public bool Stocked => Paid > 0 || Delivered.Values.Any(count => count > 0);

    /// <summary>Gets what is still to bring.</summary>
    public IReadOnlyDictionary<string, int> Remaining => Materials.Where(cost => cost.Value > Delivered.GetValueOrDefault(cost.Key)).ToDictionary(cost => cost.Key, cost => cost.Value - Delivered.GetValueOrDefault(cost.Key));

    /// <summary>Gets the money still to pay.</summary>
    public int RemainingGold => Math.Max(0, Gold - Paid);
}
