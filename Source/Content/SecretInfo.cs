namespace Markwardt.TownSim;

/// <summary>Something hidden in the country: found once for the whole settlement, when its condition is met, for a reward and a page of the journal.</summary>
internal sealed record SecretInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name, which is also the title of its journal page.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the area it lies in.</summary>
    public required string Area { get; init; }

    /// <summary>Gets the kind, which gives its look.</summary>
    public required SecretKind Kind { get; init; }

    /// <summary>Gets the seasons it opens in, or none for any.</summary>
    public IReadOnlyList<Season> Seasons { get; init; } = [];

    /// <summary>Gets the stretches of the clock it opens in, or none for any.</summary>
    public IReadOnlyList<HourWindow> Hours { get; init; } = [];

    /// <summary>Gets the phases of the moon it opens in, or none for any.</summary>
    public IReadOnlyList<MoonPhase> Moons { get; init; } = [];

    /// <summary>Gets the secret that must be found before this one shows itself, or null for none.</summary>
    public string? After { get; init; }

    /// <summary>Gets the weather it opens in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the item that must be held to open it, or null for none.</summary>
    public string? Gives { get; init; }

    /// <summary>Gets the meal effect that must be running to open it, or none.</summary>
    public BuffKind Ward { get; init; }

    /// <summary>Gets what is said when it is tried while closed.</summary>
    public required string Shut { get; init; }

    /// <summary>Gets what is found, as the journal page.</summary>
    public required string Page { get; init; }

    /// <summary>Gets the reward item.</summary>
    public string? Item { get; init; }

    /// <summary>Gets how many of the reward item.</summary>
    public int Count { get; init; } = 1;

    /// <summary>Gets the money added to the shared purse.</summary>
    public int Money { get; init; }
}
