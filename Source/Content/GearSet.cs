namespace Markwardt.TownSim;

/// <summary>Pieces of gear that give something more when enough of them are worn together.</summary>
internal sealed record GearSet
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the pieces that belong to it.</summary>
    public required IReadOnlyList<string> Pieces { get; init; }

    /// <summary>Gets how many of the pieces must be worn at once.</summary>
    public required int Needed { get; init; }

    /// <summary>Gets what wearing enough of it gives.</summary>
    public required BonusInfo Bonus { get; init; }

    /// <summary>Gets what it does, in a few words, as the pack tells it.</summary>
    public required string Telling { get; init; }
}
