namespace Markwardt.TownSim;

/// <summary>The input of the weather tool.</summary>
internal sealed record ForecastInput
{
    /// <summary>Gets the weather.</summary>
    public required string Weather { get; init; }
}
