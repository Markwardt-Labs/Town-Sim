namespace Markwardt.TownSim;

/// <summary>A condition the underground floors are in for a day, such as a rich seam in the mine or a restless barrow.</summary>
internal sealed record DelveInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets which floors it touches: "mine", "barrow" or "vault".</summary>
    public required string Floors { get; init; }

    /// <summary>Gets the news of it, told in the morning.</summary>
    public required string Text { get; init; }

    /// <summary>Gets how likely it is next to the others.</summary>
    public int Weight { get; init; } = 2;

    /// <summary>Gets what it leaves lying about on each floor.</summary>
    public IReadOnlyList<HappeningSpawn> Spawns { get; init; } = [];

    /// <summary>Gets the enemies it brings to each floor.</summary>
    public IReadOnlyList<HappeningBeast> Beasts { get; init; } = [];
}
