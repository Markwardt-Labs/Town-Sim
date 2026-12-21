namespace Markwardt.TownSim;

/// <summary>The depth added to the home, the farm's layout, fishing, cooking and crafting: how it is put together.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<RodInfo> Rods { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<FurnitureSet> FurnitureSets { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyList<RoomInfo> Rooms { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlySet<string> Fixtures { get; private set; } = new HashSet<string>();

    /// <inheritdoc />
    public ReforgeInfo Reforging { get; } = new() { Gold = 500, Materials = new Dictionary<string, int> { ["steel_bar"] = 3 } };

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Tanks { get; private set; } = new Dictionary<string, int>();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> Cards { get; private set; } = new Dictionary<string, string>();

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> CardHints { get; private set; } = new Dictionary<string, string>();

    private IEnumerable<string[]> HomeRows
        => new[] { HomeSetRows, HomeOutdoorRows, HomeDisplayRows, HomeFarmRows }.SelectMany(rows => rows).Select(row => row.Split('|'));

    private void HomeContent(List<ItemInfo> items)
    {
        items.AddRange(HomeRows.Select(part => new ItemInfo { Id = part[0], Name = part[1], Kind = ItemKind.Placeable, Price = int.Parse(part[2]) }));
        items.AddRange(HomeRodItems());
        items.AddRange(HomeFixtureItems());
        items.AddRange(HomeGearPieces().Select(piece => piece.Item));
        items.AddRange(HomeDishes().Select(piece => piece.Dish));
        items.AddRange(HomeCardItems());
        items.Add(new ItemInfo { Id = "fruit_leather", Name = "Fruit Leather", Kind = ItemKind.Artisan, Price = 320, Fill = 120, Health = 12 });
        items.Add(new ItemInfo { Id = "ledger_page", Name = "Ledger Page", Kind = ItemKind.Special, Price = 0 });
    }

    private void HomeLate()
    {
        FarmTroubles = [.. FarmTroubles.Select(HomeWarded)];
        AnimalBarks = AnimalBarkList();
        Rods = HomeRodList();
        FurnitureSets = HomeSets();
        Rooms = HomeRoomList();
        Fixtures = new HashSet<string>(Rooms.Select(room => HomeFixtureOf(room.Room)).Distinct());
        Tanks = new Dictionary<string, int> { ["aquarium"] = 3, ["large_aquarium"] = 6, ["reef_tank"] = 9 };
        Dyeable = new HashSet<string>(Dyeable.Concat(HomeDyeable()));
        Sprinklers = new Dictionary<string, int>(Sprinklers) { ["misting_pipe"] = 2, ["cistern"] = 4, ["well_house"] = 5 };
        Fish = [.. Fish.Select(fish => fish with { Behavior = HomeBehaviorOf(fish) })];
        Gear = Gear.Concat(HomeGearPieces().Select(piece => KeyValuePair.Create(piece.Gear.Item, piece.Gear))).ToDictionary();
        Enchants = [.. Enchants, .. HomeEnchants()];
        Books = [.. Books, .. HomeBooks()];
        Achievements = [.. Achievements.Select(goal => goal.Id == "books" ? goal with { Goal = Books.Count } : goal), .. HomeAchievements()];
        Cards = HomeCardList().ToDictionary(card => card.Item, card => card.Recipe);
        CardHints = HomeCardList().ToDictionary(card => card.Item, card => card.Hint);

        Dictionary<string, IReadOnlyList<BonusInfo>> bonuses = new(Bonuses);

        foreach (FurnitureSet set in FurnitureSets)
        {
            bonuses["set:" + set.Id] = [set.Bonus];
        }

        foreach (RoomInfo room in Rooms.Where(room => room.Bonus is not null))
        {
            bonuses["room:" + room.Id] = [room.Bonus!];
        }

        foreach ((string id, BonusInfo bonus) in HomeEnchantBonuses())
        {
            bonuses[id] = [bonus];
        }

        Bonuses = bonuses;
        Secrets = [.. HomeSecrets()];
        Recipes = [.. Levelled([.. Recipes.Select(HomeQuested), .. HomeRecipes()])];
        Dictionary<string, List<ShopItem>> shelves = HomeStock();
        Villagers = [.. Villagers.Select(villager => shelves.TryGetValue(villager.Id, out List<ShopItem>? stock) ? villager with { Stock = [.. villager.Stock, .. stock] } : villager)];
        Caravan = [.. Caravan, .. Cards.Keys.Take(4).Select(card => Sells(card, 600))];
    }

    private List<RecipeInfo> HomeRecipes()
        =>
        [
            .. HomeRows.Select(part => new RecipeInfo
            {
                Output = part[0],
                Ingredients = Ingredients(part[3]),
                Teacher = part[4],
                Home = int.Parse(part[5]),
            }),
            .. HomeRodRecipes(),
            .. HomeGearPieces().Select(piece => piece.Recipe),
            .. HomeDishes().Select(piece => piece.Recipe),
        ];

    private Dictionary<string, int> Ingredients(string text)
        => text.Split(',').Select(entry => entry.Split(':')).ToDictionary(entry => entry[0], entry => int.Parse(entry[1]));

    private IEnumerable<string> HomeDyeable()
        => HomeRows.Select(part => part[0]).Where(id => id.EndsWith("_rug", StringComparison.Ordinal) || id is "festival_banner" or "cozy_sampler" or "garden_wreath" or "scholar_map" or "starlight_chart");

    private FarmTroubleInfo HomeWarded(FarmTroubleInfo trouble)
        => trouble.Id switch
        {
            "heat_wave" => trouble with { Wards = [.. trouble.Wards, "misting_pipe", "cistern", "well_house"] },
            "frost_snap" => trouble with { Wards = [.. trouble.Wards, "cold_frame", "grow_lamp"] },
            "slugs" or "cutworms" => trouble with { Wards = [.. trouble.Wards, "hedgehog_burrow"] },
            "voles" => trouble with { Wards = [.. trouble.Wards, "dog_house", "cat_tree"] },
            "crows" => trouble with { Wards = [.. trouble.Wards, "bird_perch"] },
            _ => trouble,
        };
}
