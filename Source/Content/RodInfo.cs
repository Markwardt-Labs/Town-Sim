namespace Markwardt.TownSim;

/// <summary>How a fishing rod handles: how much easier it makes the fight, how large and quick its catch bar is and how long one bait stays on its hook.</summary>
internal sealed record RodInfo
{
    /// <summary>Gets the item.</summary>
    public required string Item { get; init; }

    /// <summary>Gets how many points of difficulty it takes off every fish.</summary>
    public required int Ease { get; init; }

    /// <summary>Gets how much larger it makes the catch bar, as a fraction.</summary>
    public float Bar { get; init; }

    /// <summary>Gets how quickly the bar answers the line, 1 for an even rod.</summary>
    public float Lift { get; init; } = 1;

    /// <summary>Gets how many bites one bait lasts on its hook.</summary>
    public int Capacity { get; init; } = 1;

    /// <summary>Gets what it is like to use, in a few words.</summary>
    public required string Telling { get; init; }
}

/// <summary>Questions asked of the rods.</summary>
internal static class RodInfoExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Finds how the rod in a farmer's hand handles.</summary>
        /// <param name="item">The item held, or null.</param>
        /// <returns>The rod's handling, that of the plain rod for anything else.</returns>
        public RodInfo RodOf(string? item)
            => catalog.Rods.FirstOrDefault(rod => rod.Item == item) ?? catalog.Rods[0];
    }
}
