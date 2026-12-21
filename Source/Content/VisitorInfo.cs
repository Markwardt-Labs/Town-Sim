namespace Markwardt.TownSim;

/// <summary>A wanderer who sets up on the plaza on certain days of the week, with a stock of their own and one thing they want.</summary>
internal sealed record VisitorInfo
{
    /// <summary>Gets the identifier, which also names the cart's picture.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the days of the week they call, as the day number modulo seven.</summary>
    public required IReadOnlyList<int> Weekdays { get; init; }

    /// <summary>Gets the parts of the day they keep their cart on the plaza, which is all of them for most.</summary>
    public IReadOnlyList<DayPhase> Phases { get; init; } = [DayPhase.Morning, DayPhase.Afternoon, DayPhase.Evening];

    /// <summary>Gets the seasons they call in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets what they say to a farmer who comes up.</summary>
    public required string Greeting { get; init; }

    /// <summary>Gets what they say once they have been given what they want.</summary>
    public required string Thanks { get; init; }

    /// <summary>Gets what they sell.</summary>
    public required IReadOnlyList<ShopItem> Stock { get; init; }

    /// <summary>Gets the item they want.</summary>
    public required string Wants { get; init; }

    /// <summary>Gets how many of it.</summary>
    public int WantsCount { get; init; } = 1;

    /// <summary>Gets what they give for it.</summary>
    public required string Gives { get; init; }

    /// <summary>Gets how many of it.</summary>
    public int GivesCount { get; init; } = 1;

    /// <summary>Gets the main color of their cart.</summary>
    public required string Color { get; init; }
}
