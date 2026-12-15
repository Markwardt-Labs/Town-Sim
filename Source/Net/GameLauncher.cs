namespace Markwardt.TownSim;

/// <summary>Starts, continues and joins games.</summary>
internal interface IGameLauncher
{
    /// <summary>Gets the port games are hosted on.</summary>
    int Port { get; }

    /// <summary>Gets a name no save uses yet.</summary>
    /// <returns>The name.</returns>
    string FreshName();

    /// <summary>Gets whether a saved campaign has a character for this machine to take up.</summary>
    /// <param name="save">The save's name.</param>
    /// <param name="settings">The host's settings.</param>
    /// <returns>False when one has to be made first; true also for a save that cannot be read, which hosting reports.</returns>
    bool Knows(string save, Settings settings);

    /// <summary>Hosts a game, new or saved.</summary>
    /// <param name="save">The save's name.</param>
    /// <param name="fresh">Whether to start a new world.</param>
    /// <param name="settings">The host's settings.</param>
    /// <param name="character">The character to play, or null to take up the host's own.</param>
    /// <returns>The session, or why there is none.</returns>
    (IGameSession? Session, string Problem) Host(string save, bool fresh, Settings settings, Newcomer? character);

    /// <summary>Joins a friend's game.</summary>
    /// <param name="address">The host's address, optionally with ":port".</param>
    /// <param name="settings">The joiner's settings, with the secret that keeps their character theirs.</param>
    /// <param name="character">The character to ask for, or null for the one the campaign has, which the host asks to be made when there is none.</param>
    /// <returns>The session, or why there is none.</returns>
    (IGameSession? Session, string Problem) Join(string address, Settings settings, Newcomer? character);
}

/// <inheritdoc />
internal sealed class GameLauncher(ISimulation.IFactory simulations, IStoryDirector.IFactory directors, ITransport.IFactory transports,
    IWire wire, IGameJson json, ISaveStore saves, IMovement movement, DataFolder folder) : IGameLauncher
{
    /// <inheritdoc />
    public int Port => 24680;

    /// <inheritdoc />
    public string FreshName()
    {
        IReadOnlyList<string> used = saves.List();
        return Enumerable.Range(1, 1000).Select(number => number == 1 ? "Fernhollow" : $"Fernhollow {number}").First(name => !used.Contains(name, StringComparer.OrdinalIgnoreCase));
    }

    /// <inheritdoc />
    public bool Knows(string save, Settings settings)
    {
        if (saves.Load(save) is not { } state || Run(save, state) is not { } simulation)
        {
            return true;
        }

        return simulation.Own(settings.Key) is not null || state.Players.Values.Any(player => player.Key is null);
    }

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Host(string save, bool fresh, Settings settings, Newcomer? character)
    {
        GameState? state = fresh ? simulations.NewWorld(Random.Shared.Next()) : saves.Load(save);

        // Before the port is taken, so that a game that cannot be run leaves it free.
        if (state is null || Run(save, state) is not { } simulation)
        {
            return (null, $"The save '{save}' could not be read.");
        }

        ITransport? transport = null;

        if (settings.Open && (transport = transports.Host(Port)) is null)
        {
            return (null, $"Port {Port} is in use. Close the other game or turn off 'Let friends join'.");
        }

        try
        {
            IStoryDirector director = directors.Create(settings.Ai, Path.Combine(folder.Root, "ai", save));
            return (new HostSession(simulation, director, transport, wire, json, saves, save, character?.Name, settings.Key, character?.Look), "");
        }
        catch (Exception)
        {
            transport?.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Join(string address, Settings settings, Newcomer? character)
    {
        string text = address.Trim();
        int split = text.StartsWith('[') ? text.IndexOf("]:", StringComparison.Ordinal) : text.Count(letter => letter == ':') == 1 ? text.IndexOf(':') : -1;
        string host = split < 0 ? text.Trim('[', ']') : text[..split].Trim('[', ']');

        if (!text.StartsWith('[') && text.Count(letter => letter == ':') > 1 && !System.Net.IPAddress.TryParse(text, out _))
        {
            host = "";
        }

        string? port = split < 0 ? null : text[(split + (text.StartsWith('[') ? 2 : 1))..];

        if (host.Length == 0 || (port is not null && (!int.TryParse(port, out int chosen) || chosen is < 1 or > 65535)))
        {
            return (null, "Enter an address such as 192.168.1.20");
        }

        ITransport? transport = transports.Join(host, port is null ? Port : int.Parse(port));
        return transport is null ? (null, "That address cannot be reached.") : (new ClientSession(transport, wire, movement, character?.Name, settings.Key, character?.Look), "");
    }

    // A file can be read and still hold what the rules trip over; whatever it is, there has to be a title screen to say so on.
    private ISimulation? Run(string save, GameState state)
    {
        try
        {
            return simulations.Create(state);
        }
        catch (Exception failure)
        {
            GD.PushWarning($"The save '{save}' could not be run: {failure}");
            return null;
        }
    }
}
