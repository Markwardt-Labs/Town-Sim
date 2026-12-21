namespace Markwardt.TownSim;

/// <summary>A notice pinned on the board by a villager, which any player can take up and fill once.</summary>
internal sealed record NoticeInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the kind of work it is.</summary>
    public required NoticeKind Kind { get; init; }

    /// <summary>Gets the villager who pinned it, who is thanked.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the heading, a few words.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what is wanted, as plain facts.</summary>
    public required string Wants { get; init; }

    /// <summary>Gets what the villager says when it is done.</summary>
    public required string Thanks { get; init; }

    /// <summary>Gets what has to be brought, as items and counts; empty for a notice that is filled by a deed counted in <see cref="Total" />.</summary>
    public IReadOnlyDictionary<string, int> Needs { get; init; } = new Dictionary<string, int>();

    /// <summary>Gets the running total of the world that measures a deed, or null for a notice that wants items.</summary>
    public string? Total { get; init; }

    /// <summary>Gets how much of <see cref="Total" /> must be added after the notice is taken up.</summary>
    public int Amount { get; init; }

    /// <summary>Gets what must hold for it to be pinned, as the catalog words conditions.</summary>
    public IReadOnlyList<string> Requires { get; init; } = [];

    /// <summary>Gets the money added to the shared purse.</summary>
    public int Gold { get; init; } = 300;

    /// <summary>Gets the item given with it, or null for none.</summary>
    public string? Reward { get; init; }

    /// <summary>Gets how many of the reward.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the friendship points the villager gives, as a number of points.</summary>
    public int Warmth { get; init; } = 40;
}
