namespace Markwardt.TownSim;

/// <summary>A lost book of the valley's library, turned up by a kind of work and good for everyone once found.</summary>
internal sealed record BookInfo
{
    /// <summary>Gets the identifier, which also names the work that turns it up.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets what having it does.</summary>
    public required string Effect { get; init; }

    /// <summary>Gets where it is said to lie, shown while it is lost.</summary>
    public required string Hint { get; init; }

    /// <summary>Gets about how many times the work is done before it turns up.</summary>
    public required int Pace { get; init; }
}
