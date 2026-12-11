namespace Markwardt.TownSim;

/// <summary>A tally the valley's wardens keep of one kind of monster, and what they send for reaching it.</summary>
internal sealed record HuntInfo
{
    /// <summary>Gets the monster.</summary>
    public required string Enemy { get; init; }

    /// <summary>Gets how many must be defeated, by anyone.</summary>
    public required int Goal { get; init; }

    /// <summary>Gets the item sent by mail.</summary>
    public required string Gift { get; init; }
}
