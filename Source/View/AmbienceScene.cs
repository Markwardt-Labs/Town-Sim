namespace Markwardt.TownSim;

/// <summary>What decides the sounds of the background where a player stands.</summary>
/// <param name="Phase">The part of the day.</param>
/// <param name="Season">The season.</param>
/// <param name="Weather">The weather where they stand.</param>
/// <param name="Wind">How hard the wind blows.</param>
/// <param name="Map">The map they are on.</param>
/// <param name="Area">The area of the map they are in.</param>
/// <param name="Indoors">Whether they are under a roof or underground.</param>
internal sealed record AmbienceScene(DayPhase Phase, Season Season, Weather Weather, Wind Wind, string Map, string Area, bool Indoors);
