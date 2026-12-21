namespace Markwardt.TownSim;

/// <summary>An event that runs over two or three mornings in an area, each with its own stage.</summary>
internal sealed record EpisodeInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name, which is the title of its journal page.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the area it begins in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the stages, one a morning.</summary>
    public required IReadOnlyList<EpisodeStage> Stages { get; init; }

    /// <summary>Gets the line it leaves in the journal once it has run its course.</summary>
    public required string Note { get; init; }

    /// <summary>Gets the seasons it may begin in, or none for any.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the weather it may begin in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets how likely it is next to the others that could begin.</summary>
    public int Weight { get; init; } = 2;

    /// <summary>Gets how many days must pass after it ends before it can begin again.</summary>
    public int Rest { get; init; } = 28;
}
