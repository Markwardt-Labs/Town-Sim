namespace Markwardt.TownSim;

/// <summary>Pieces of furniture that give something to the home when enough of them stand in it together.</summary>
internal sealed record FurnitureSet
{
    /// <summary>Gets the identifier, which is also the source of its bonus in <see cref="ICatalog.Bonuses" /> with "set:" before it.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the villager who teaches how to make the pieces.</summary>
    public required string Teacher { get; init; }

    /// <summary>Gets the pieces that belong to it.</summary>
    public required IReadOnlyList<string> Pieces { get; init; }

    /// <summary>Gets how many different pieces must stand in the home.</summary>
    public required int Needed { get; init; }

    /// <summary>Gets what a home furnished with enough of it gives.</summary>
    public required BonusInfo Bonus { get; init; }

    /// <summary>Gets what it does, in a few words, as the pack tells it.</summary>
    public required string Telling { get; init; }
}
