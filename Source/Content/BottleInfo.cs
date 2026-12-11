namespace Markwardt.TownSim;

/// <summary>A note that comes up in a bottle.</summary>
internal sealed record BottleInfo
{
    /// <summary>Gets the words.</summary>
    public required string Text { get; init; }

    /// <summary>Gets what was rolled up with it, or null.</summary>
    public string? Gift { get; init; }

    /// <summary>Gets how many of the present there are.</summary>
    public int Count { get; init; } = 1;
}
