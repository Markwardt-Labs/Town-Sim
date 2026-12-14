namespace Markwardt.TownSim;

/// <summary>What the main scene stands on, going wrong at random: games that will not start, sessions that drop, saves and settings that cannot be written.</summary>
/// <param name="random">The source of chance.</param>
internal sealed class TitleChaos(Random random) : IGameLauncher, ISaveStore, ISettingsStore
{
    private readonly string[] campaigns = ["Fernhollow", "A very long campaign name that goes on and on past the edge", "b", "c", "d", "e", "f", "g"];
    private Settings settings = new() { Key = "key" };

    /// <summary>Gets every session started.</summary>
    public List<FakeSession> Sessions { get; } = [];

    /// <summary>Gets or sets a value indicating whether the settings file cannot be written.</summary>
    public bool Unwritable { get; set; }

    /// <inheritdoc />
    public int Port => 1;

    /// <inheritdoc />
    public string FreshName()
        => "Fernhollow " + random.Next(100);

    /// <inheritdoc />
    public bool Knows(string save, Settings settings)
        => random.Next(2) == 0;

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Host(string save, bool fresh, Settings settings, Newcomer? character)
        => Start(true);

    /// <inheritdoc />
    public (IGameSession? Session, string Problem) Join(string address, Settings settings, Newcomer? character)
        => Start(false);

    /// <inheritdoc />
    public IReadOnlyList<string> List()
        => [.. campaigns.Take(random.Next(campaigns.Length + 1))];

    /// <inheritdoc />
    public void Save(string name, GameState state)
    {
    }

    /// <inheritdoc />
    public GameState? Load(string name)
        => null;

    /// <inheritdoc />
    public Settings Load()
        => settings;

    /// <inheritdoc />
    public void Save(Settings settings)
    {
        if (Unwritable)
        {
            throw new IOException("The disk is full.");
        }

        this.settings = settings;
    }

    private (IGameSession? Session, string Problem) Start(bool host)
    {
        if (random.Next(4) == 0)
        {
            return (null, random.Next(2) == 0 ? "Port in use." : new string('x', 500));
        }

        TestGame game = new(random.Next(1000));
        bool waiting = !host && random.Next(2) == 0;
        FakeSession session = new()
        {
            State = !host && random.Next(2) == 0 ? null : game.State,
            PlayerId = game.Player.Id,
            IsHost = host,
            NeedsCharacter = waiting,
            Trouble = host && random.Next(3) == 0 ? "The game could not be saved. Check the disk and the saves folder." : "",
        };

        if (waiting)
        {
            session.State = null;
        }

        Sessions.Add(session);
        return (session, "");
    }
}
