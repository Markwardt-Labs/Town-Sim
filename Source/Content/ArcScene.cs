namespace Markwardt.TownSim;

/// <summary>One scene of a villager's personal story: when it can be told and what the scene is called in the talk.</summary>
internal sealed record ArcScene
{
    /// <summary>Gets the identifier of the scene's play, villager_arc1 to villager_arc3.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name it has in the talk.</summary>
    public required string Title { get; init; }

    /// <summary>Gets how many hearts the player must have with the villager before it is told.</summary>
    public required int Hearts { get; init; }

    /// <summary>Gets the stretch of the day it is told in, or null for any time.</summary>
    public HourWindow? Window { get; init; }

    /// <summary>Gets the map it must be told on, or null for any place.</summary>
    public string? Map { get; init; }
}
