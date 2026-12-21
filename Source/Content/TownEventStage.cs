namespace Markwardt.TownSim;

/// <summary>One day of a town event: the news, who says what, and what it does to the town.</summary>
internal sealed record TownEventStage
{
    /// <summary>Gets the day of the event it is on, counted from 0 on the morning it begins.</summary>
    public required int Day { get; init; }

    /// <summary>Gets what must hold for this stage rather than another of the same day.</summary>
    public IReadOnlyList<string> Needs { get; init; } = [];

    /// <summary>Gets the news the town wakes to.</summary>
    public required string Text { get; init; }

    /// <summary>Gets what it does, as effects the town life carries out: "fact:" and "unfact:" a fact, "rep:" a standing and points, "gold:" money, "give:" an item and how many to each farmer, "ring:" an item, how many and a named place to dress round, "mud:" a place and how far, "tidy" to clear the dressing, "mend" to dry the mud, "beasts:" a kind, how many and an area, "ware:" an item and its price for the cart, "say:" a villager and what they say.</summary>
    public IReadOnlyList<string> Effects { get; init; } = [];
}
