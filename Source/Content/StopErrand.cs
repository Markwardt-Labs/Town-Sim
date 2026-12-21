namespace Markwardt.TownSim;

/// <summary>What a stop's keeper asks for.</summary>
internal sealed record StopErrand
{
    /// <summary>Gets the item asked for.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how many.</summary>
    public required int Count { get; init; }

    /// <summary>Gets the money paid into the purse.</summary>
    public required int Gold { get; init; }

    /// <summary>Gets the item given to whoever hands it over.</summary>
    public required string Gift { get; init; }
}
