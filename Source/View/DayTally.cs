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
internal sealed class DayTally : IDayTally
{
    private readonly (string Icon, string One, string Many, string[] Totals)[] counted =
    [
        ("item_parsnip", "crop harvested", "crops harvested", ["harvest"]),
        ("item_egg", "animal good gathered", "animal goods gathered", ["animal_goods", "slime_goods"]),
        ("item_rod", "fish landed", "fish landed", ["fish"]),
        ("item_wild_mushroom", "wild find", "wild finds", ["forage"]),
        ("item_sword", "monster seen off", "monsters seen off", ["slain"]),
        ("item_bread", "dish cooked", "dishes cooked", ["meals"]),
        ("heart", "neighbor helped", "neighbors helped", ["requests", "errands"]),
    ];

    private Dictionary<string, int>? start;
    private Dictionary<string, int> now = [];
    private int startMoney;
    private int money;

    /// <inheritdoc />
    public void Watch(WorldFacts world)
    {
        money = world.Money;

        foreach (string total in counted.SelectMany(row => row.Totals))
        {
            now[total] = world.Total(total);
        }

        if (start is null)
        {
            start = new Dictionary<string, int>(now);
            startMoney = money;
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

        if (money != startMoney)
        {
            lines.Add(("ui_coin", money > startMoney ? $"+{money - startMoney:N0}g in the purse" : $"{startMoney - money:N0}g spent"));
        }

        foreach ((string icon, string one, string many, string[] totals) in counted)
        {
            int done = totals.Sum(total => now.GetValueOrDefault(total) - start.GetValueOrDefault(total));

            if (done > 0)
            {
                lines.Add((icon, $"{done} {(done == 1 ? one : many)}"));
            }
        }

        start = new Dictionary<string, int>(now);
        startMoney = money;
        return lines;
    }
}
