namespace Markwardt.TownSim;

/// <summary>How one great beast fights: its moves in each phase, what it does as it is worn down, the ground it fouls, and what is written of it in the journal.</summary>
internal sealed record BossScript
{
    /// <summary>Gets the kind of enemy.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the name of its lair, as the journal tells it.</summary>
    public required string Lair { get; init; }

    /// <summary>Gets the moves of each phase in turn; the pattern goes round them and starts over.</summary>
    public required IReadOnlyList<IReadOnlyList<EnemyMove>> Moves { get; init; }

    /// <summary>Gets the percent of health at which each later phase begins.</summary>
    public IReadOnlyList<int> Phases { get; init; } = [66, 33];

    /// <summary>Gets the percent of health below which it is enraged and moves faster, or 0 for never.</summary>
    public int Enrage { get; init; } = 20;

    /// <summary>Gets the kind of ground it fouls around its lair, or null for none.</summary>
    public string? Hazard { get; init; }

    /// <summary>Gets the kind that joins each time a phase begins, or null.</summary>
    public string? Adds { get; init; }

    /// <summary>Gets the shot it looses, which names its picture, or null to use the kind's own.</summary>
    public string? Shot { get; init; }

    /// <summary>Gets what is written of it in the journal once it has fallen.</summary>
    public required string Journal { get; init; }

    /// <summary>Gets the conditions that must hold for it to be about, as a wayfarer's are written: "cleared:obstacle", "day:n" or "total:key:n".</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];
}

/// <summary>Questions asked of a boss's script.</summary>
internal static class BossScriptExtensions
{
    extension(BossScript script)
    {
        /// <summary>Tells whether the world has come far enough for the great beast to be at its lair.</summary>
        /// <param name="world">The world's facts.</param>
        /// <returns>Whether everything it needs has happened.</returns>
        public bool Unlocked(WorldFacts world)
            => script.Needs.All(need => need.Split(':') is { } parts && parts[0] switch
            {
                "cleared" => world.Cleared.Contains(parts[1]),
                "day" => world.Day >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture),
                "total" => world.Total(parts[1]) >= int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture),
                "lore" => world.Lore.Contains(parts[1]),
                _ => false,
            });
    }
}
