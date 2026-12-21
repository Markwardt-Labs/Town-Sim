namespace Markwardt.TownSim;

/// <summary>Another way past an obstacle, tried when its helper cannot be asked or paid.</summary>
internal sealed record ObstacleWay
{
    /// <summary>Gets the kind of way.</summary>
    public required WayKind Kind { get; init; }

    /// <summary>Gets what is said when it is used, finishing "The obstacle is cleared".</summary>
    public required string Text { get; init; }

    /// <summary>Gets the materials spent in using it.</summary>
    public IReadOnlyDictionary<string, int> Materials { get; init; } = new Dictionary<string, int>();

    /// <summary>Gets the money spent in using it.</summary>
    public int Gold { get; init; }

    /// <summary>Gets the tool that must be held, by its plain name, or null for none.</summary>
    public string? Tool { get; init; }

    /// <summary>Gets the grade of tool that must be held, from 0 for the plain one to 4.</summary>
    public int Tier { get; init; }

    /// <summary>Gets the knack the friend out with the farmer must have, or null for none.</summary>
    public CompanionKnack? Knack { get; init; }

    /// <summary>Gets the favor that must already be done, or null for none.</summary>
    public string? Task { get; init; }
}

/// <summary>The ways past an obstacle.</summary>
internal static class ObstacleWayExtensions
{
    extension(ObstacleWay way)
    {
        /// <summary>Tells whether what a way asks besides its cost is true of a farmer now.</summary>
        /// <param name="context">The game.</param>
        /// <param name="player">The farmer.</param>
        /// <returns>True when the way can be tried.</returns>
        public bool Open(ISimContext context, PlayerState player)
            => (way.Tool is null || Grade(player.Held, way.Tool) >= way.Tier)
                && (way.Knack is not { } knack || context.Accompanied(player, knack))
                && (way.Task is null || context.State.World.Tasks.Contains(way.Task));
    }

    private static int Grade(string? held, string tool)
        => held == tool ? 0
            : held is not null && held.StartsWith(tool + "_", StringComparison.Ordinal) && int.TryParse(held[(tool.Length + 1)..], out int tier) ? tier
            : -1;
}
