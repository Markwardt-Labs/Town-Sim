namespace Markwardt.TownSim;

/// <summary>What a building the settlement raises together is for once it stands: who it needs, what it does for visitors, when it is open and how it adds to the town's standing.</summary>
internal sealed record CivicInfo
{
    /// <summary>Gets the identifier, which is that of its project.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the standing it takes before the plot is offered, as the standing and the level it must have reached, or empty for none.</summary>
    public string Needs { get; init; } = "";

    /// <summary>Gets what visitors can do there: "shop", "read", "lesson", "heal", "hall", "harbour", "lookout", "bath" or "stage".</summary>
    public required string Service { get; init; }

    /// <summary>Gets the minute it opens.</summary>
    public int Opens { get; init; } = 480;

    /// <summary>Gets the minute it shuts.</summary>
    public int Closes { get; init; } = 1080;

    /// <summary>Gets what it sells, each thing from the level of its standing given as the tier, or nothing for a building that sells nothing.</summary>
    public IReadOnlyList<ShopItem> Stock { get; init; } = [];

    /// <summary>Gets the standing its stock and services grow with, or empty for none.</summary>
    public string Axis { get; init; } = "";

    /// <summary>Gets the standing it adds to when it is raised, as the standing and the points.</summary>
    public IReadOnlyList<(string Axis, int Points)> Gains { get; init; } = [];

    /// <summary>Gets the line it leaves in the town's chronicle when it is raised.</summary>
    public required string Chronicle { get; init; }

    /// <summary>Gets what is told to someone who comes while it is shut.</summary>
    public required string Shut { get; init; }
}
