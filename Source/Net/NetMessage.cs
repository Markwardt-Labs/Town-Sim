namespace Markwardt.TownSim;

/// <summary>One message between the host and another player; only the members it is about are set.</summary>
internal sealed record NetMessage
{
    /// <summary>Gets the protocol version, sent with the greeting.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the password of the game, sent with the greeting.</summary>
    public string? Password { get; init; }

    /// <summary>Gets a joining player's name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the secret of the joiner's machine, which keeps their character theirs.</summary>
    public string? Key { get; init; }

    /// <summary>Gets how a joining player wants a character they have not made in this game to look.</summary>
    public Attires? Look { get; init; }

    /// <summary>Gets whether the game has no character for the player who greeted, who must name and make one.</summary>
    public bool? Stranger { get; init; }

    /// <summary>Gets why a player was turned away.</summary>
    public string? Rejected { get; init; }

    /// <summary>Gets the identifier the player was given, sent with the whole game.</summary>
    public string? PlayerId { get; init; }

    /// <summary>Gets the whole game.</summary>
    public GameState? State { get; init; }

    /// <summary>Gets a player's request.</summary>
    public PlayerCommand? Command { get; init; }

    /// <summary>Gets what happened.</summary>
    public List<SimEvent>? Events { get; init; }

    /// <summary>Gets what moves.</summary>
    public Snapshot? Snapshot { get; init; }

    /// <summary>Gets the minute of the day as a new part of it begins or the day turns, sent ahead of everything the change of hour altered.</summary>
    public float? Minutes { get; init; }

    /// <summary>Gets the shared facts.</summary>
    public WorldFacts? World { get; init; }

    /// <summary>Gets what the villagers are to one another, the rumors that go round and the occasions of the day.</summary>
    public FolkState? Folk { get; init; }

    /// <summary>Gets a player character that changed.</summary>
    public PlayerState? Player { get; init; }

    /// <summary>Gets a villager that changed.</summary>
    public VillagerState? Villager { get; init; }

    /// <summary>Gets a map that changed as a whole.</summary>
    public MapState? Map { get; init; }

    /// <summary>Gets tiles that changed.</summary>
    public List<CellUpdate>? Cells { get; init; }

    /// <summary>Gets a map that has been thrown away.</summary>
    public string? Gone { get; init; }
}
