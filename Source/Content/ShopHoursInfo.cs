namespace Markwardt.TownSim;

/// <summary>When a villager's shop or service is open: in which parts of the day, and where they have to be to keep it.</summary>
internal sealed record ShopHoursInfo
{
    /// <summary>Gets the villager who keeps it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the parts of the day it is open in.</summary>
    public required IReadOnlyList<DayPhase> Phases { get; init; }

    /// <summary>Gets the named places that count as their post, where they keep it.</summary>
    public required IReadOnlyList<string> Posts { get; init; }

    /// <summary>Gets the places they are out and about at, where they sell only what they carry with them, or none for a keeper who never does.</summary>
    public IReadOnlyList<string> Roads { get; init; } = [];

    /// <summary>Gets the dearest price of what they carry with them out and about.</summary>
    public int Pocket { get; init; } = 120;
}
