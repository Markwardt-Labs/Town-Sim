namespace Markwardt.TownSim;

/// <summary>Adds up what the settlement did between one morning and the next, from the running totals everyone can see.</summary>
internal interface IDayTally
{
    /// <summary>Notes how things stand, as often as they are looked at.</summary>
    /// <param name="world">The shared facts.</param>
    void Watch(WorldFacts world);

    /// <summary>Closes the day, and starts counting the next from how things stand now.</summary>
    /// <returns>A picture and a line for each thing that happened since the count began, or nothing after a quiet day.</returns>
    IReadOnlyList<(string Icon, string Text)> Close();
}

/// <inheritdoc />
/// <param name="troubles">What can go wrong in the fields overnight, which the morning after tells of since nothing else does.</param>
internal sealed class DayTally(IReadOnlyList<FarmTroubleInfo> troubles) : IDayTally
{
    private readonly (string Icon, string One, string Many, string[] Totals)[] counted =
    [
        ("item_parsnip", "crop harvested", "crops harvested", ["harvest"]),
        ("item_egg", "animal good gathered", "animal goods gathered", ["animal_goods", "slime_goods"]),
        ("item_rod", "fish landed", "fish landed", ["fish"]),
        ("item_wild_mushroom", "wild find", "wild finds", ["forage"]),
        ("item_sword", "monster seen off", "monsters seen off", ["slain"]),
        ("item_bread", "dish cooked", "dishes cooked", ["meals"]),
        ("heart", "neighbor helped", "neighbors helped", ["errands"]),
    ];

    private Dictionary<string, int>? start;
    private Dictionary<string, int> now = [];
    private int startMoney;
    private int money;
    private int startRewards;
    private int rewards;

    /// <inheritdoc />
    public void Watch(WorldFacts world)
    {
        money = world.Money;
        rewards = world.Total("achievement_gold");

        foreach (string total in counted.SelectMany(row => row.Totals).Concat(troubles.Select(trouble => trouble.Total)))
        {
            now[total] = world.Total(total);
        }

        if (start is null)
        {
            start = new Dictionary<string, int>(now);
            startMoney = money;
            startRewards = rewards;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<(string Icon, string Text)> Close()
    {
        List<(string Icon, string Text)> lines = [];

        if (start is null)
        {
            return lines;
        }

        int paid = rewards - startRewards;
        int traded = money - startMoney - paid;

        if (traded != 0)
        {
            lines.Add(("ui_coin", traded > 0 ? $"+{traded:N0}g in the purse" : $"{-traded:N0}g spent"));
        }

        if (paid > 0)
        {
            lines.Add(("ui_coin", $"+{paid:N0}g from achievements"));
        }

        foreach ((string icon, string one, string many, string[] totals) in counted)
        {
            int done = totals.Sum(total => now.GetValueOrDefault(total) - start.GetValueOrDefault(total));

            if (done > 0)
            {
                lines.Add((icon, $"{done} {(done == 1 ? one : many)}"));
            }
        }

        foreach (FarmTroubleInfo trouble in troubles)
        {
            int harmed = now.GetValueOrDefault(trouble.Total) - start.GetValueOrDefault(trouble.Total);

            if (harmed > 0)
            {
                lines.Add(trouble.Effect switch
                {
                    TroubleEffect.Eat => ("tilled", $"{trouble.Name}: {harmed} {(harmed == 1 ? "crop" : "crops")} lost"),
                    TroubleEffect.Stunt => ("crop_parsnip_0", $"{trouble.Name}: {harmed} {(harmed == 1 ? "crop" : "crops")} set back"),
                    _ => ("tilled", $"{trouble.Name}: {harmed} {(harmed == 1 ? "bed" : "beds")} dried"),
                });
            }
        }

        start = new Dictionary<string, int>(now);
        startMoney = money;
        startRewards = rewards;
        return lines;
    }
}
