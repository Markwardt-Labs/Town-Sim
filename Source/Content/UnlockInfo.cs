namespace Markwardt.TownSim;

/// <summary>Something a level of the town's standing opens up.</summary>
internal sealed record UnlockInfo
{
    /// <summary>Gets the identifier, which content names in an "unlock:" condition.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the standing it belongs to.</summary>
    public required string Axis { get; init; }

    /// <summary>Gets the level it is opened at.</summary>
    public required int Level { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it gives, in a few words.</summary>
    public required string Text { get; init; }

    /// <summary>Gets what the game does with it: "fare:" and a percentage off ferry and caravan fares, "wares:" and how many more things the cart brings, "stock:" and the level of the civic shelves, "decor:" and a kind of festival dressing, "monument:" and an object put up on the plaza, or "gate:" and what it lets in (a project, a villager, an event, a notice or a stall).</summary>
    public required string Effect { get; init; }
}
