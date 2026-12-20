namespace Markwardt.TownSim;

/// <summary>The deeds that pay two farmers who do them side by side, and a little to one alone.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<DuoInfo> Duos { get; } =
    [
        new() { Id = "net", Name = "Duo Net", Done = "landed a haul between them", Item = "river_shrimp", Count = 4, Money = 80 },
        new() { Id = "harvest", Name = "Paired Harvest", Done = "brought in a row side by side", Item = "fertilizer", Count = 3, Money = 60 },
        new() { Id = "meal", Name = "Shared Stove", Done = "cooked a big meal together", Item = "flour", Count = 3, Money = 80 },
        new() { Id = "dig", Name = "Two Spades", Done = "dug a find up between them", Item = "geode", Count = 1, Money = 100 },
        new() { Id = "rocks", Name = "Quarry Pair", Done = "split a rock between them", Item = "coal", Count = 4, Money = 60 },
        new() { Id = "dance", Name = "Paired Dance", Done = "danced a turn together", Item = "pressed_flower", Count = 1, Money = 120, Reach = 4 },
        new() { Id = "handoff", Name = "Bucket Line", Done = "passed a load hand to hand", Item = "hay", Count = 6, Money = 40, Reach = 5 },
        new() { Id = "festival", Name = "Festive Pair", Done = "joined the evening together", Item = "honey", Count = 2, Money = 0, Window = 40, Reach = 25 },
    ];
}
