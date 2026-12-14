namespace Markwardt.TownSim;

/// <summary>Where and when a fish bites.</summary>
internal sealed record FishInfo
{
    /// <summary>Gets the item caught.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the maps it lives in; "mine" matches every mine floor.</summary>
    public required IReadOnlyList<string> Waters { get; init; }

    /// <summary>Gets the seasons it bites in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets how hard the catch is, from 1 to 100.</summary>
    public required int Difficulty { get; init; }

    /// <summary>Gets how long one usually is, in centimeters; each catch is a little shorter or longer.</summary>
    public required int Length { get; init; }

    /// <summary>Gets how common it is compared with the others.</summary>
    public int Weight { get; init; } = 10;

    /// <summary>Gets a value indicating whether it is one of the great fish, which never comes two at a time.</summary>
    public bool Legendary { get; init; }
}
