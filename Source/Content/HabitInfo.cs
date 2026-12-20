namespace Markwardt.TownSim;

/// <summary>What a villager likes to do with a day, from which their days are put together: a villager with none still gets a good one, worked out from their trade and routine.</summary>
internal sealed record HabitInfo
{
    /// <summary>Gets the villager.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the interests: the tags of the activities they are drawn to and of the ones they are drawn to do together.</summary>
    public required IReadOnlyList<string> Tags { get; init; }

    /// <summary>Gets when in the day they keep.</summary>
    public Chronotype Chronotype { get; init; } = Chronotype.Steady;

    /// <summary>Gets how readily they join others, from 0 to 100.</summary>
    public int Sociability { get; init; } = 50;

    /// <summary>Gets the neighbors they are fondest of, who they are most often found with.</summary>
    public IReadOnlyList<string> Friends { get; init; } = [];
}
