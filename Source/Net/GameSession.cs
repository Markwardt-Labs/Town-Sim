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

    /// <summary>Gets a value indicating whether other players can join the game run here, which it is not until the host lets them.</summary>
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

    /// <summary>Lets other players join the game, or changes the password they need.</summary>
    /// <param name="port">The port to wait on.</param>
    /// <param name="password">What a joiner must give, or empty for nothing.</param>
    /// <returns>Why it could not be done, or null.</returns>
    string? Share(int port, string password);

    /// <summary>Stops other players joining and sends those who have joined away.</summary>
    void Unshare();

    /// <summary>Sends a joined player away.</summary>
    /// <param name="player">The player's identifier.</param>
    void Kick(string player);

    /// <summary>Asks the host to do something.</summary>
    /// <param name="command">What.</param>
    void Send(PlayerCommand command);

    /// <summary>Changes the storyteller of a game run here; a joined player has none to change.</summary>
    /// <param name="choice">The host's choice of AI.</param>
    void Retell(AiSettings choice);

    /// <summary>Gives the host the character asked for.</summary>
    /// <param name="character">The character.</param>
    void Introduce(Newcomer character);

    /// <summary>Advances the session; called every frame.</summary>
    /// <param name="seconds">The time passed.</param>
    /// <returns>What happened that concerns this player.</returns>
    IReadOnlyList<SimEvent> Update(float seconds);
}
