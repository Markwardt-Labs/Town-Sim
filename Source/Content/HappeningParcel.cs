namespace Markwardt.TownSim;

/// <summary>A letter with a small gift that a happening has the courier bring.</summary>
internal sealed record HappeningParcel
{
    /// <summary>Gets who wrote it.</summary>
    public required string From { get; init; }

    /// <summary>Gets what it says.</summary>
    public required string Text { get; init; }

    /// <summary>Gets the item that comes with it.</summary>
    public required string Gift { get; init; }
}
