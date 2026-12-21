namespace Markwardt.TownSim;

/// <summary>A way across the land that the season or the weather opens, closes or changes.</summary>
internal sealed record PassageInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the area it lies in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets what it is, for the journal and the stops.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what is said when it opens or closes, and what a stop says while it is so.</summary>
    public required string Words { get; init; }

    /// <summary>Gets the season it is so in.</summary>
    public required Season Season { get; init; }

    /// <summary>Gets the first day of the season from which it is so.</summary>
    public int From { get; init; } = 1;
}
