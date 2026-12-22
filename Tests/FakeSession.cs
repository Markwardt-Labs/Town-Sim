namespace Markwardt.TownSim;

/// <summary>A session whose state and happenings a test decides, which records what is asked of it.</summary>
internal sealed class FakeSession : IGameSession
{
    /// <inheritdoc />
    public GameState? State { get; set; }

    /// <inheritdoc />
    public string PlayerId { get; set; } = "";

    /// <inheritdoc />
    public bool IsHost { get; set; }

    /// <inheritdoc />
    public bool IsShared { get; set; }

    /// <inheritdoc />
    public string? Failure { get; set; }

    /// <inheritdoc />
    public bool NeedsCharacter { get; set; }

    /// <summary>Gets the characters given when one was asked for.</summary>
    public List<Newcomer> Introduced { get; } = [];

    /// <inheritdoc />
    public string Trouble { get; set; } = "";

    /// <inheritdoc />
    public string Status { get; set; } = "A test game.";

    /// <inheritdoc />
    public int MapRevision { get; set; } = 1;

    /// <summary>Gets what was asked.</summary>
    public List<PlayerCommand> Sent { get; } = [];

    /// <summary>Gets what happens at the next update.</summary>
    public List<SimEvent> Pending { get; } = [];

    /// <summary>Gets a value indicating whether the session was closed.</summary>
    public bool Disposed { get; private set; }

    /// <summary>Gets or sets what goes wrong when the session is closed.</summary>
    public Exception? Failing { get; set; }

    /// <summary>Gets or sets what sharing is answered with.</summary>
    public string? Refusal { get; set; }

    /// <summary>Gets the ports and passwords the game was shared with.</summary>
    public List<(int Port, string Password)> Shared { get; } = [];

    /// <summary>Gets the players sent away.</summary>
    public List<string> Kicked { get; } = [];

    /// <inheritdoc />
    public string? Share(int port, string password)
    {
        if (Refusal is null)
        {
            IsShared = true;
            Shared.Add((port, password));
        }

        return Refusal;
    }

    /// <inheritdoc />
    public void Unshare()
        => IsShared = false;

    /// <inheritdoc />
    public void Kick(string player)
        => Kicked.Add(player);

    /// <inheritdoc />
    public void Send(PlayerCommand command)
        => Sent.Add(command);

    /// <summary>Gets the storytellers chosen.</summary>
    public List<AiSettings> Retold { get; } = [];

    /// <inheritdoc />
    public void Retell(AiSettings choice)
        => Retold.Add(choice);

    /// <inheritdoc />
    public void Introduce(Newcomer character)
    {
        NeedsCharacter = false;
        Introduced.Add(character);
    }

    /// <inheritdoc />
    public IReadOnlyList<SimEvent> Update(float seconds)
    {
        List<SimEvent> events = [.. Pending];
        Pending.Clear();
        return events;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        Disposed = true;
        return Failing is null ? ValueTask.CompletedTask : ValueTask.FromException(Failing);
    }
}
