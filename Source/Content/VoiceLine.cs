namespace Markwardt.TownSim;

/// <summary>One thing a villager says in their own voice when the moment fits, with what has to hold for it to fit.</summary>
internal sealed record VoiceLine
{
    /// <summary>Gets the villager who says it.</summary>
    public required string Villager { get; init; }

    /// <summary>Gets what it is for.</summary>
    public required VoiceKind Kind { get; init; }

    /// <summary>Gets what has to hold, as the catalog words conditions: the more of them and the rarer the kind, the likelier it is chosen over a plainer line.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the words, with "{player}", "{meal}", "{held}", "{hat}", "{pet}", "{kin}" and "{season}" left for the game to fill in.</summary>
    public required string Text { get; init; }

    /// <summary>Gets how many days it rests after being said before it can be said again.</summary>
    public int Rest { get; init; } = 6;

    /// <summary>Gets how much it weighs against the others that fit, from how particular its conditions are.</summary>
    public int Weight
        => 1 + Needs.Sum(need => need.Split(':')[0] switch
        {
            "season" or "phase" or "weather" => 1,
            "fact" or "festival" or "hearts" or "skill" or "pets" or "role" or "tied" or "partner" or "meal" or "helmet" or "total" or "tier" or "home" => 4,
            _ => 2,
        });
}
