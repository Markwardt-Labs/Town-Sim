namespace Markwardt.TownSim;

/// <summary>What a villager makes of a great beast's fall: a short scene told the next time the farmer who felled it talks to them.</summary>
internal sealed record BossReaction
{
    /// <summary>Gets the kind of enemy.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the villager who reacts.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets the title the scene has in the talk.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the identifier of the scene's play.</summary>
    public string Play => "boss_" + Kind;

    /// <summary>Gets the world fact it sets, which other stories read.</summary>
    public string Fact => "fact_boss_" + Kind;
}
