namespace Markwardt.TownSim;

/// <summary>A milestone of the settlement, which pays a reward when reached.</summary>
internal sealed record AchievementInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what has to be done.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the running total that counts toward it.</summary>
    public required string Total { get; init; }

    /// <summary>Gets the total to reach.</summary>
    public required int Goal { get; init; }

    /// <summary>Gets the money paid.</summary>
    public required int Reward { get; init; }

    /// <summary>Gets what is sent to the world in a letter when the goal is met, a cosmetic or a utility piece, or nothing.</summary>
    public string? Gift { get; init; }
}
