namespace Markwardt.TownSim;

/// <summary>A song a villager teaches a friend, who may then play it once a day.</summary>
internal sealed record SongInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets who teaches it.</summary>
    public required string Teacher { get; init; }

    /// <summary>Gets the hearts with the teacher at which it is taught.</summary>
    public required int Hearts { get; init; }

    /// <summary>Gets what playing it does, for the song page.</summary>
    public required string Effect { get; init; }

    /// <summary>Gets what playing it does, read by the rules.</summary>
    public required SongEffect Kind { get; init; }

    /// <summary>Gets how much it does, in the unit the effect uses, if it needs one.</summary>
    public int Amount { get; init; }

    /// <summary>Gets the boost a boosting song gives.</summary>
    public BuffKind Buff { get; init; }
}
