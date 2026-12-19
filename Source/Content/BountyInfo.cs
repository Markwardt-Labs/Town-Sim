namespace Markwardt.TownSim;

/// <summary>One of the weekly bounties the ships' chart posts: a deed counted from the day the week began.</summary>
internal sealed record BountyInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what is to be done, in words.</summary>
    public required string Deed { get; init; }

    /// <summary>Gets the world total that counts the deed.</summary>
    public required string Total { get; init; }

    /// <summary>Gets how much of the total must be added over the week.</summary>
    public required int Goal { get; init; }

    /// <summary>Gets the gold paid out.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the item given with it, if any.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of the item.</summary>
    public int Count { get; init; } = 1;
}
