namespace Markwardt.TownSim;

/// <summary>Something the whole settlement may be asked to raise together within a week.</summary>
internal sealed record OrderInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets who asks.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the name it is posted under.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the words of the notice.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the item wanted.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how many are wanted in all.</summary>
    public required int Count { get; init; }

    /// <summary>Gets the money paid when it is filled.</summary>
    public required int Reward { get; init; }

    /// <summary>Gets the seasons it may be posted in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets the building project that must stand first, or null.</summary>
    public string? Project { get; init; }
}
