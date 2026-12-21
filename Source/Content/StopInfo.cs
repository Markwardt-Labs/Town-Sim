namespace Markwardt.TownSim;

/// <summary>A place where a ferry or a caravan waits at set parts of the day to take passengers to the other stops of its kind.</summary>
internal sealed record StopInfo
{
    /// <summary>Gets the identifier, which is also that of its stall's wares, if it has one.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the kind of service.</summary>
    public required StopKind Kind { get; init; }

    /// <summary>Gets the map the stop is on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets the named place of that map the post is set down beside.</summary>
    public required string Place { get; init; }

    /// <summary>Gets the obstacles that must be cleared before the stop can be used, and gone to.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the gold a traveler pays for each person taken here.</summary>
    public int Fare { get; init; }

    /// <summary>Gets the item each traveler also gives to be taken here, or empty for none.</summary>
    public string? Token { get; init; }

    /// <summary>Gets how many of the item.</summary>
    public int Tokens { get; init; }

    /// <summary>Gets the stop whose skiff takes anyone back from here at any hour and in any weather, free, or empty when the stop is one that is walked away from.</summary>
    public string? Back { get; init; }

    /// <summary>Gets who minds the stop, or empty when nobody does.</summary>
    public string? Keeper { get; init; }

    /// <summary>Gets what the keeper asks for, once, in return for a reward.</summary>
    public StopErrand? Errand { get; init; }
}
