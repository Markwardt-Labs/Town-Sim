namespace Markwardt.TownSim;

/// <summary>A happening that takes in the whole town over several days, comes round again in its season and ends differently depending on what the farmers did before and during it.</summary>
internal sealed record TownEventInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the season it comes in.</summary>
    public required Season Season { get; init; }

    /// <summary>Gets the first day of the season it can begin on.</summary>
    public required int From { get; init; }

    /// <summary>Gets the last day of the season it can begin on.</summary>
    public required int To { get; init; }

    /// <summary>Gets what must hold for it to come, in the catalog's words for conditions.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the number of kinds of year it has, which one it is depending on the year; a stage can ask for one.</summary>
    public int Variants { get; init; } = 2;

    /// <summary>Gets the villager who brings the news, who is heard first when the farmers speak to them.</summary>
    public required string Herald { get; init; }

    /// <summary>Gets what happens on each day, in order of the day; of the stages for one day the first whose conditions hold is the one that takes place.</summary>
    public required IReadOnlyList<TownEventStage> Stages { get; init; }

    /// <summary>Gets how it is told in the chronicle once it is over.</summary>
    public required string Note { get; init; }

    /// <summary>Gets the facts its decisions and stages set or read, which are forgotten when it comes round again so that each year starts clean.</summary>
    public IReadOnlyList<string> Facts { get; init; } = [];
}
