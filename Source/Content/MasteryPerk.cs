namespace Markwardt.TownSim;

/// <summary>What using a class of weapon for long enough gives, once its mastery has reached a level.</summary>
internal sealed record MasteryPerk
{
    /// <summary>Gets the class of weapon.</summary>
    public required string Class { get; init; }

    /// <summary>Gets the mastery level it opens at.</summary>
    public required int Level { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it does: "power", "reach", "charge", "status", "stagger", "parry" or "speed".</summary>
    public required string Effect { get; init; }

    /// <summary>Gets how much of it, in percent or in tenths of a tile or second.</summary>
    public required int Amount { get; init; }
}
