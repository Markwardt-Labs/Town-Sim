namespace Markwardt.TownSim;

/// <summary>A piece of work for several players at once, with steps for different roles, shared progress and a reward for everyone who took part.</summary>
internal sealed record CrewProjectInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the name shown.</summary>
    public required string Name { get; init; }

    /// <summary>Gets what it is, in a few words.</summary>
    public required string Text { get; init; }

    /// <summary>Gets how many days it may take once begun, or 0 for no limit.</summary>
    public int Days { get; init; }

    /// <summary>Gets how many days after it is done it can be begun again, or 0 for once only.</summary>
    public int Again { get; init; }

    /// <summary>Gets what must have happened before it is offered: an obstacle cleared as "cleared:", a neighbor living here as "villager:", a mine floor reached as "depth:", or a decision the town made as "fact:"; empty for none.</summary>
    public string Requires { get; init; } = "";

    /// <summary>Gets the steps, which may be done in any order.</summary>
    public required IReadOnlyList<CrewStepInfo> Steps { get; init; }

    /// <summary>Gets the money the purse gains when it is done.</summary>
    public int Gold { get; init; }

    /// <summary>Gets what each player who took part is given, by item.</summary>
    public IReadOnlyDictionary<string, int> Gives { get; init; } = new Dictionary<string, int>();

    /// <summary>Gets what else it does: "beacon", "feast", "fare" or "pot", or empty for nothing more.</summary>
    public string? Effect { get; init; }
}
