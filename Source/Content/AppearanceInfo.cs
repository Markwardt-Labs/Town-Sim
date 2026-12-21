namespace Markwardt.TownSim;

/// <summary>A villager who is to be found somewhere only at some time of day: the fisher on the pier at first light, the watch on their round, the stargazer on a clear night.</summary>
internal sealed record AppearanceInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the villager.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the named place.</summary>
    public required string Place { get; init; }

    /// <summary>Gets what they are doing there, in a few words.</summary>
    public required string Doing { get; init; }

    /// <summary>Gets the minute they arrive.</summary>
    public required int From { get; init; }

    /// <summary>Gets the minute they leave.</summary>
    public required int To { get; init; }

    /// <summary>Gets the days of the week, as the day number modulo seven, or none for every day.</summary>
    public IReadOnlyList<int> Weekdays { get; init; } = [];

    /// <summary>Gets the seasons, or none for all of them.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the weather it needs, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets what must hold in the settlement for them to be there.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];
}
