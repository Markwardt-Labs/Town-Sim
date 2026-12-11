namespace Markwardt.TownSim;

/// <summary>Something anyone might say about the weather, only while it lasts.</summary>
/// <param name="Weather">The weather that is on.</param>
/// <param name="Text">The words.</param>
internal sealed record WeatherLine(Weather Weather, string Text);
