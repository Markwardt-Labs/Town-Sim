namespace Markwardt.TownSim;

/// <summary>Something that may turn up in an area on a random day, such as a flush of mushrooms after rain or a wolf pack coming down from the peak.</summary>
internal sealed record HappeningInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the area it happens in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the news the players see.</summary>
    public required string Text { get; init; }

    /// <summary>Gets how likely it is next to the others that can happen.</summary>
    public int Weight { get; init; } = 2;

    /// <summary>Gets for how many more mornings its enemies come again after the first, or none.</summary>
    public int Lingers { get; init; }

    /// <summary>Gets the news when its enemies come again, or null for a happening that does not linger.</summary>
    public string? Lingering { get; init; }

    /// <summary>Gets how many days must pass before it can happen again.</summary>
    public int Rest { get; init; } = 12;

    /// <summary>Gets the seasons it may happen in, or none for any.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the weather it may happen in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the earliest minute of the day it can take place at, or 0 for one that takes place when the day turns.</summary>
    public int From { get; init; }

    /// <summary>Gets the latest minute of the day it can take place at, which with <see cref="From" /> set is the end of its window.</summary>
    public int To { get; init; }

    /// <summary>Gets the running total that is counted for each time it takes place with someone out in the area to see it, or null for none.</summary>
    public string? Witness { get; init; }

    /// <summary>Gets what it leaves lying about.</summary>
    public IReadOnlyList<HappeningSpawn> Spawns { get; init; } = [];

    /// <summary>Gets the enemies it brings.</summary>
    public IReadOnlyList<HappeningBeast> Beasts { get; init; } = [];

    /// <summary>Gets what a villager says of it once it has taken place, or null for nothing.</summary>
    public HappeningVoice? Voice { get; init; }

    /// <summary>Gets the letter and gift it brings, or null for none.</summary>
    public HappeningParcel? Parcel { get; init; }

    /// <summary>Gets a value indicating whether what it leaves lies close together rather than spread over the area.</summary>
    public bool Clustered { get; init; }
}
