namespace Markwardt.TownSim;

/// <summary>The real rules of the game, wired as the container wires them.</summary>
internal sealed class TestServices
{
    /// <summary>Builds the object graph.</summary>
    public TestServices()
    {
        Combat = new Combat(Movement);
        Settlement = new Settlement(Generator);
        Actions = new Actions(Generator, Combat, Fishing, Settlement, Social);
        Villagers = new VillagerLife(Pathfinder, Actions);
        Days = new DayCycle(Settlement, Combat, Villagers, Actions);
        Director = new DirectorActions(Settlement, Combat);
        Scripted = new ScriptedStoryteller(Director);
        Digest = new WorldDigest(Settlement);
        Wire = new Wire(Json);
        Simulations = new ISimulation.Factory(Catalog, Generator, Movement, Actions, Combat, Fishing, Settlement, Social, Economy, Villagers, Days);
    }

    /// <summary>Gets the content.</summary>
    public Catalog Catalog { get; } = new();

    /// <summary>Gets the map builder.</summary>
    public MapGenerator Generator { get; } = new();

    /// <summary>Gets walking.</summary>
    public Movement Movement { get; } = new();

    /// <summary>Gets way finding.</summary>
    public Pathfinder Pathfinder { get; } = new();

    /// <summary>Gets fishing.</summary>
    public Fishing Fishing { get; } = new();

    /// <summary>Gets friendship.</summary>
    public Social Social { get; } = new();

    /// <summary>Gets trade.</summary>
    public Economy Economy { get; } = new();

    /// <summary>Gets the writing of state.</summary>
    public GameJson Json { get; } = new();

    /// <summary>Gets fighting.</summary>
    public Combat Combat { get; }

    /// <summary>Gets progression.</summary>
    public Settlement Settlement { get; }

    /// <summary>Gets tools and interaction.</summary>
    public Actions Actions { get; }

    /// <summary>Gets the villagers' days.</summary>
    public VillagerLife Villagers { get; }

    /// <summary>Gets the day rollover.</summary>
    public DayCycle Days { get; }

    /// <summary>Gets what the storyteller may change.</summary>
    public DirectorActions Director { get; }

    /// <summary>Gets the authored storyteller.</summary>
    public ScriptedStoryteller Scripted { get; }

    /// <summary>Gets the description given to the AI.</summary>
    public WorldDigest Digest { get; }

    /// <summary>Gets message packing.</summary>
    public Wire Wire { get; }

    /// <summary>Gets what makes simulations.</summary>
    public ISimulation.IFactory Simulations { get; }
}
