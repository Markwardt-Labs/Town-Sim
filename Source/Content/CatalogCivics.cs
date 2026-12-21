namespace Markwardt.TownSim;

/// <summary>The buildings the whole town raises as it grows, and what each is for once it stands.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<CivicInfo> Civics { get; } =
    [
        new() { Id = "town_hall", Needs = "prosperity:0", Axis = "prosperity", Service = "hall", Opens = 480, Closes = 1080, Gains = [("prosperity", 10), ("hospitality", 10)], Chronicle = "The town hall was raised, and the ledger moved into it.", Shut = "The hall is shut for the night." },
        new() { Id = "market_hall", Needs = "prosperity:1", Service = "shop", Axis = "prosperity", Opens = 480, Closes = 1020, Gains = [("prosperity", 20)], Chronicle = "The market hall opened its doors to the stalls.", Shut = "The market hall is shut until morning.",
            Stock = [new() { Item = "rope", Price = 24 }, new() { Item = "plank", Price = 16 }, new() { Item = "brick", Price = 20 }, new() { Item = "parchment", Price = 40 }, new() { Item = "sailcloth", Price = 220, Tier = 1 }, new() { Item = "linen_wrap", Price = 60, Tier = 1 }, new() { Item = "lavender_soap", Price = 110, Tier = 1 }, new() { Item = "beeswax_candle", Price = 280, Tier = 2 }, new() { Item = "reed_basket", Price = 300, Tier = 2 }, new() { Item = "fur_mittens", Price = 520, Tier = 2 }, new() { Item = "hearth_blanket", Price = 1100, Tier = 3 }, new() { Item = "blown_glass", Price = 520, Tier = 3 }, new() { Item = "celadon_bowl", Price = 520, Tier = 3 }] },
        new() { Id = "bakery", Needs = "hospitality:1", Service = "shop", Axis = "hospitality", Opens = 360, Closes = 840, Gains = [("hospitality", 15)], Chronicle = "The bakery lit its ovens for the first time.", Shut = "The ovens are banked until dawn.",
            Stock = [new() { Item = "bread", Price = 45 }, new() { Item = "blueberry_muffin", Price = 200 }, new() { Item = "garlic_bread", Price = 320, Tier = 1 }, new() { Item = "carrot_cake", Price = 380, Tier = 1 }, new() { Item = "saffron_buns", Price = 520, Tier = 2 }, new() { Item = "berry_tart", Price = 210, Tier = 2 }, new() { Item = "pumpkin_pie", Price = 700, Tier = 3 }, new() { Item = "cheesecake", Price = 720, Tier = 3 }] },
        new() { Id = "town_library", Needs = "culture:1", Service = "read", Axis = "culture", Opens = 540, Closes = 1140, Gains = [("culture", 20)], Chronicle = "The library took its first shelf of lent books.", Shut = "The library is shut for the night." },
        new() { Id = "school", Needs = "hospitality:2", Service = "lesson", Axis = "hospitality", Opens = 540, Closes = 960, Gains = [("culture", 10), ("hospitality", 10)], Chronicle = "The school rang its bell for the first lesson.", Shut = "The school is out for the day." },
        new() { Id = "clinic", Needs = "safety:1", Service = "heal", Axis = "safety", Opens = 420, Closes = 1200, Gains = [("safety", 20)], Chronicle = "The clinic hung out its lamp.", Shut = "The clinic is dark until morning." },
        new() { Id = "baths", Needs = "prosperity:1", Service = "bath", Axis = "prosperity", Opens = 600, Closes = 1260, Gains = [("hospitality", 15), ("prosperity", 5)], Chronicle = "The public baths filled their first pool.", Shut = "The baths are drained for the night." },
        new() { Id = "stage", Needs = "culture:2", Service = "stage", Axis = "culture", Opens = 600, Closes = 1260, Gains = [("culture", 25)], Chronicle = "The open-air stage had its first curtain.", Shut = "The stage is dark." },
        new() { Id = "harbour", Needs = "renown:1", Service = "harbour", Axis = "renown", Opens = 420, Closes = 1080, Gains = [("renown", 20)], Chronicle = "The harbour office opened its ledger of crossings.", Shut = "The harbour office is shut." },
        new() { Id = "watchtower", Needs = "safety:2", Service = "lookout", Axis = "safety", Opens = 360, Closes = 1380, Gains = [("safety", 25)], Chronicle = "The watchtower was manned for the first time.", Shut = "The tower is shut." },
    ];

    /// <summary>Gets the ground of the wild country beside the settlement that is cleared for the town's new buildings and homes, as the column, row, width and height in the settlement's own coordinates.</summary>
    public IReadOnlyList<(int X, int Y, int Width, int Height)> TownGrounds { get; } =
    [
        (61, 34, 17, 34), (46, 51, 15, 12), (69, 22, 9, 12), (38, 0, 16, 7),
    ];

    /// <summary>Gets the doors of the neighbors who come to the town as it grows, in the settlement's own coordinates.</summary>
    public IReadOnlyDictionary<string, (int X, int Y)> TownDoors { get; } = new Dictionary<string, (int X, int Y)>
    {
        ["pilar"] = (65, 59),
        ["thessaly"] = (73, 59),
        ["mercy"] = (65, 65),
        ["wynn"] = (73, 65),
        ["osric"] = (73, 28),
        ["nerys"] = (56, 59),
        ["garrick"] = (56, 65),
        ["calla"] = (47, 65),
    };

    private List<ProjectInfo> TownProjects()
        =>
        [
            new() { Id = "town_hall", Name = "Town Hall", Description = "Where the town keeps its ledger and weighs its choices.", Gold = 2500, Materials = Cost(("plank", 90), ("brick", 70), ("beam", 20)), Requires = "well", Needs = "rowan", Site = (62, 36, 6, 3) },
            new() { Id = "town_library", Name = "Town Library", Description = "Shelves of lent books, and a quiet table.", Gold = 3000, Materials = Cost(("plank", 80), ("brick", 50), ("parchment", 30), ("beam", 15)), Requires = "town_hall", Needs = "cassius", Site = (70, 36, 5, 3) },
            new() { Id = "market_hall", Name = "Market Hall", Description = "A roofed hall of counters, stocked as the market thrives.", Gold = 5000, Materials = Cost(("plank", 120), ("brick", 90), ("rope", 20), ("iron_bar", 8)), Requires = "market", Needs = "samira", Site = (62, 41, 6, 3) },
            new() { Id = "school", Name = "School", Description = "A bell, a stove and rows of small benches.", Gold = 2800, Materials = Cost(("plank", 80), ("brick", 40), ("beam", 12)), Requires = "town_hall", Needs = "elowen", Site = (70, 41, 5, 3) },
            new() { Id = "clinic", Name = "Clinic", Description = "A lamp, a cot and a shelf of tinctures.", Gold = 2600, Materials = Cost(("plank", 70), ("brick", 40), ("linen_wrap", 10)), Requires = "town_hall", Needs = "odile", Site = (62, 46, 4, 3) },
            new() { Id = "bakery", Name = "Bakery", Description = "Ovens, a long counter and the smell of bread before dawn.", Gold = 1800, Materials = Cost(("plank", 60), ("brick", 80), ("stone", 40)), Requires = "well", Needs = "juniper", Site = (70, 46, 4, 3) },
            new() { Id = "baths", Name = "Public Baths", Description = "A steaming pool and benches for the whole town.", Gold = 2400, Materials = Cost(("plank", 60), ("brick", 60), ("granite", 30), ("copper_bar", 4)), Requires = "tavern", Needs = "yarrow", Site = (62, 51, 5, 3) },
            new() { Id = "stage", Name = "Open-Air Stage", Description = "Boards, a curtain and benches for a crowd.", Gold = 3500, Materials = Cost(("plank", 100), ("beam", 20), ("cloth", 12), ("rope", 12)), Requires = "market", Needs = "lark", Site = (70, 51, 6, 3) },
            new() { Id = "harbour", Name = "Harbour Office", Description = "A counter by the water where crossings are booked and logged.", Gold = 3000, Materials = Cost(("plank", 70), ("rope", 20), ("tarred_rope", 6), ("brick", 30)), Requires = "market", Needs = "finn", Site = (48, 53, 4, 3) },
            new() { Id = "watchtower", Name = "Watchtower", Description = "A tall frame with a lamp, a bell and a view of every road.", Gold = 2200, Materials = Cost(("plank", 40), ("beam", 24), ("iron_bar", 6), ("rope", 10)), Requires = "town_hall", Needs = "sable", Site = (72, 31, 2, 3) },
        ];

    private List<MissionInfo> TownMissions()
        =>
        [
            new() { Title = "Raise the town hall", Counter = "built_town_hall", Target = 1 },
            new() { Title = "Open the town library", Counter = "built_town_library", Target = 1 },
            new() { Title = "Raise the harbour office", Counter = "built_harbour", Target = 1 },
            new() { Title = "Man the watchtower", Counter = "built_watchtower", Target = 1 },
            new() { Title = "Weather a town happening", Counter = "tev_weathered", Target = 1 },
        ];

    private IEnumerable<LoreInfo> LibraryPages()
        =>
        [
            Page("shelf_1", "The Valley Almanac", "Town Library", "Frost comes to the low fields a week before the high ones. The old hands plant by the fog on the river, not by the date."),
            Page("shelf_2", "A Ledger of Weather", "Town Library", "Eleven springs of rain are kept here in a careful hand. The wettest spring was followed every time by a fat autumn."),
            Page("shelf_3", "Notes on the Old Road", "Town Library", "The road to the ruins was laid in three summers by people who disagreed on every bend. It still holds in the worst thaw."),
            Page("shelf_4", "The Fisher's Companion", "Town Library", "Fish take the lure at the turn of the light, dawn and dusk. A flat calm on a grey day is the best hour of the year."),
            Page("shelf_5", "A Short Book of Bread", "Town Library", "A loaf wants a warm room, a long wait and a hard crust. Nothing else in it is a secret."),
            Page("shelf_6", "Songs of the Valley", "Town Library", "The harvest songs were never written down until the library took them from whoever could still sing them through."),
        ];

    /// <inheritdoc />
    public CivicInfo? CivicOf(string id)
        => Civics.FirstOrDefault(known => known.Id == id);

    /// <inheritdoc />
    public bool CivicOpen(WorldFacts world, string project)
    {
        string[] parts = CivicOf(project)?.Needs.Split(':') ?? [];
        return parts.Length != 2 || StandingLevel(world, parts[0]) >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <inheritdoc />
    public IReadOnlyList<ShopItem> CivicShelves(WorldFacts world, string project)
        => CivicOf(project) is { } civic ? [.. civic.Stock.Where(item => item.Tier <= (civic.Axis.Length == 0 ? 0 : StandingLevel(world, civic.Axis)))] : [];
}
