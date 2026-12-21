namespace Markwardt.TownSim;

/// <summary>One way to fight a bout in the warden's arena.</summary>
internal sealed record ArenaFormat
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets how many waves it lasts, or 0 for as long as anyone stands.</summary>
    public int Waves { get; init; }

    /// <summary>Gets the rule that bends its waves: "swift", "armored", "frail", "venom", "burning" or none.</summary>
    public string? Modifier { get; init; }

    /// <summary>Gets the great beast of each wave, for a rush of them, or empty.</summary>
    public IReadOnlyList<string> Bosses { get; init; } = [];

    /// <summary>Gets a value indicating whether it is on offer only in the weeks it comes round.</summary>
    public bool Weekly { get; init; }

    /// <summary>Gets what finishing it gives each farmer who stood to the end, once.</summary>
    public string? Reward { get; init; }

    /// <summary>Gets how much of the usual prize each wave is worth, in percent.</summary>
    public int Prize { get; init; } = 100;
}
