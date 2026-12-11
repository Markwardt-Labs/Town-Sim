namespace Markwardt.TownSim;

/// <summary>Starts, continues and joins games.</summary>
internal interface IGameLauncher
{
    /// <summary>Gets the port games are hosted on.</summary>
    int Port { get; }

    /// <summary>Gets a name no save uses yet.</summary>
    /// <returns>The name.</returns>
    string FreshName();

    /// <summary>Hosts a game, new or saved.</summary>
    /// <param name="save">The save's name.</param>
    /// <param name="fresh">Whether to start a new world.</param>
    /// <param name="settings">The host's settings.</param>
    /// <returns>The session, or why there is none.</returns>
    (IGameSession? Session, string Problem) Host(string save, bool fresh, Settings settings);

    /// <summary>Joins a friend's game.</summary>
    /// <param name="address">The host's address, optionally with ":port".</param>
    /// <param name="settings">The joiner's settings: their name, how they look and the secret that keeps their character theirs.</param>
    /// <returns>The session, or why there is none.</returns>
    (IGameSession? Session, string Problem) Join(string address, Settings settings);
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
        return Enumerable.Range(1, 1000).Select(number => number == 1 ? "fernhollow" : $"fernhollow {number}").First(name => !used.Contains(name));
    }

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Host(string save, bool fresh, Settings settings)
    {
        GameState? state = fresh ? simulations.NewWorld(Random.Shared.Next()) : saves.Load(save);

        if (state is null)
        {
            return (null, $"The save '{save}' could not be read.");
        }

        ITransport? transport = null;

        if (settings.Open && (transport = transports.Host(Port)) is null)
        {
            return (null, $"Port {Port} is in use. Close the other game or turn off 'Let friends join'.");
        }

        IStoryDirector director = directors.Create(settings.Ai, Path.Combine(folder.Root, "ai", save));
        return (new HostSession(simulations.Create(state), director, transport, wire, json, saves, save, settings.Name, settings.Key, settings.Look), "");
    }

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Join(string address, Settings settings)
    {
        string[] parts = address.Trim().Split(':');

        if (parts[0].Length == 0 || parts.Length > 2 || (parts.Length == 2 && !int.TryParse(parts[1], out _)))
        {
            return (null, "Enter an address such as 192.168.1.20");
        }

        ITransport? transport = transports.Join(parts[0], parts.Length == 2 ? int.Parse(parts[1]) : Port);
        return transport is null ? (null, "That address cannot be reached.") : (new ClientSession(transport, wire, movement, settings.Name, settings.Key, settings.Look), "");
    }
}
