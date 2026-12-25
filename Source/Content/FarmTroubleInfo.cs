namespace Markwardt.TownSim;

/// <summary>Something that goes wrong in the fields overnight now and then, and the things a farmer can keep about to turn it away.</summary>
internal sealed record FarmTroubleInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the seasons it happens in.</summary>
    public required IReadOnlyList<Season> Seasons { get; init; }

    /// <summary>Gets the weather of the morning it happens in, or none for any.</summary>
    public IReadOnlyList<Weather> Weathers { get; init; } = [];

    /// <summary>Gets the percent chance on a morning that suits it.</summary>
    public required int Chance { get; init; }

    /// <summary>Gets what it does.</summary>
    public required TroubleEffect Effect { get; init; }

    /// <summary>Gets the percent of the plants it reaches that suffer, when nothing turns it away.</summary>
    public required int Share { get; init; }

    /// <summary>Gets the days of growth a stunted plant loses.</summary>
    public int Setback { get; init; } = 1;

    /// <summary>Gets the placed things that keep it off a plant standing within <see cref="Reach" /> of one.</summary>
    public required IReadOnlyList<string> Wards { get; init; }

    /// <summary>Gets how many tiles a ward reaches.</summary>
    public int Reach { get; init; } = 7;

    /// <summary>Gets the news when it does harm.</summary>
    public required string Harm { get; init; }

    /// <summary>Gets the news when a ward turned it away.</summary>
    public required string Turned { get; init; }

    /// <summary>Gets the running total of the plants it has harmed, from which the morning after tells what it did.</summary>
    public string Total => "struck_" + Id;
}
