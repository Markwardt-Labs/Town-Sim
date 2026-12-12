namespace Markwardt.TownSim;

/// <summary>A game as one machine takes part in it, whether it is the host or has joined one.</summary>
internal interface IGameSession : IAsyncDisposable
{
    /// <summary>Gets the game as this machine knows it, or null until the host has sent it.</summary>
    GameState? State { get; }

    /// <summary>Gets this machine's player.</summary>
    string PlayerId { get; }

    /// <summary>Gets a value indicating whether the game runs and is saved here.</summary>
    bool IsHost { get; }

    /// <summary>Gets a value indicating whether friends on the network can join the game run here.</summary>
    bool IsShared { get; }

    /// <summary>Gets why the game cannot go on, or null.</summary>
    string? Failure { get; }

    /// <summary>Gets what went wrong as the game was left, such as a save that failed, or empty.</summary>
    string Trouble { get; }

    /// <summary>Gets a value indicating whether the game waits for this player to make a character, having none of theirs.</summary>
    bool NeedsCharacter { get; }

    /// <summary>Gets a line about the connection and the storyteller.</summary>
    string Status { get; }

    /// <summary>Gets a number that grows whenever any map changes, so the view knows to redraw.</summary>
    int MapRevision { get; }

    /// <summary>Asks the host to do something.</summary>
    /// <param name="command">What.</param>
    void Send(PlayerCommand command);

    /// <summary>Gives the host the character asked for.</summary>
    /// <param name="character">The character.</param>
    void Introduce(Newcomer character);

    /// <summary>Advances the session; called every frame.</summary>
    /// <param name="seconds">The time passed.</param>
    /// <returns>What happened that concerns this player.</returns>
    IReadOnlyList<SimEvent> Update(float seconds);
}
