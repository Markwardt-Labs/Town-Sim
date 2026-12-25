namespace Markwardt.TownSim;

/// <summary>How one move of a monster is begun, gathered and run.</summary>
internal sealed record EnemyGait
{
    /// <summary>Gets the least distance it starts from, in tiles.</summary>
    public float Near { get; init; }

    /// <summary>Gets the greatest distance it starts from, in tiles.</summary>
    public float Far { get; init; }

    /// <summary>Gets how long it gathers itself, in seconds.</summary>
    public required float Windup { get; init; }

    /// <summary>Gets how long it runs, in seconds.</summary>
    public float Run { get; init; }

    /// <summary>Gets how many times its own speed it runs at.</summary>
    public float Pace { get; init; }

    /// <summary>Gets how long it waits before the next, in seconds.</summary>
    public required float Wait { get; init; }
}
