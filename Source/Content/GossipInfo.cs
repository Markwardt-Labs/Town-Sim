namespace Markwardt.TownSim;

/// <summary>A story that goes round the settlement, told a little differently by each who passes it on.</summary>
internal sealed record GossipInfo
{
    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets what it is about.</summary>
    public required GossipKind Kind { get; init; }

    /// <summary>Gets the short fact it is listed as for someone who has heard it.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the ways it is told: the first as it happened, the others as it grows in the telling.</summary>
    public required IReadOnlyList<string> Variants { get; init; }

    /// <summary>Gets the villagers it is about.</summary>
    public IReadOnlyList<string> About { get; init; } = [];

    /// <summary>Gets the villagers who know it first, the first of them who lives here being the one it starts with.</summary>
    public required IReadOnlyList<string> Tellers { get; init; }

    /// <summary>Gets what must hold for it to start: "total:" a count of the world and a least number, "villager:", "project:", "area:", "season:" or "tie:" two villagers, a kind and a least warmth.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets a value indicating whether it is about the players, so that those who know it greet them with it.</summary>
    public bool Players { get; init; }

    /// <summary>Gets what is said in greeting by one who has heard it, if it is about the players.</summary>
    public string? Greeting { get; init; }

    /// <summary>Gets how much it warms (or chills) the players' friendship with the one who hears it from them, as a share of a heart.</summary>
    public int Warmth { get; init; }

    /// <summary>Gets how much it moves the tie between the villagers it is about when it reaches the second of them.</summary>
    public int Stir { get; init; }

    /// <summary>Gets what sets it straight, or null for a rumor that only runs its course.</summary>
    public ClearInfo? Clear { get; init; }

    /// <summary>Gets a value indicating whether it only begins when something happens, such as a quarrel breaking out, and is never started from a condition or by the storyteller.</summary>
    public bool Event { get; init; }

    /// <summary>Gets how many days it goes on being told before it is forgotten.</summary>
    public int Lasts { get; init; } = 14;

    /// <summary>Tells whether a villager is named in it.</summary>
    /// <param name="villager">The villager.</param>
    /// <returns>True when it is about them.</returns>
    public bool Concerns(string villager)
        => About.Contains(villager);
}
