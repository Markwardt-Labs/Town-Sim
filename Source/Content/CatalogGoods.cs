namespace Markwardt.TownSim;

/// <summary>The depth added to farming, fishing, cooking, artisan work, gear, skills, collections and the settlement's goals: how it is put together and the helpers the lists share.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<BonusInfo>> Bonuses { get; private set; } = new Dictionary<string, IReadOnlyList<BonusInfo>>();

    /// <inheritdoc />
    public IReadOnlyList<GearSet> GearSets { get; private set; } = [];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Sprinklers { get; private set; } = new Dictionary<string, int>();

    /// <inheritdoc />
    public IReadOnlySet<string> Pots { get; private set; } = new HashSet<string>();

    private Season[] Seasons(string codes)
        => [.. codes.Select(code => code switch { 'S' => Season.Spring, 'M' => Season.Summer, 'F' => Season.Fall, _ => Season.Winter })];

    private ItemInfo Meal(string id, string name, int price, int fill, int health, string kinds)
    {
        ItemInfo dish = new() { Id = id, Name = name, Kind = ItemKind.Food, Price = price, Fill = fill, Health = health };
        int[] potencies = MealPotencies(dish);
        BuffKind[] named = [.. kinds.Split(' ').Select(Enum.Parse<BuffKind>)];

        if (named.Length != potencies.Length)
        {
            throw new InvalidOperationException($"{id} names {named.Length} meal buffs but its worth gives {potencies.Length}.");
        }

        return dish with { Buffs = [.. named.Select((kind, slot) => new MealBuff(kind, potencies[slot]))] };
    }

    private void GoodsContent(List<ItemInfo> items, List<MachineRecipe> machines)
    {
        Fish = [.. Fish.Take(Fish.Count - 1), .. GoodsFish(), Fish[^1]];
        Fruits = Fruits.Concat(GoodsFruits().Select(fruit => KeyValuePair.Create(fruit.Id, fruit))).ToDictionary();
        Animals = Animals.Concat(GoodsAnimals().Select(animal => KeyValuePair.Create(animal.Id, animal))).ToDictionary();
        Sprinklers = new Dictionary<string, int> { ["sprinkler"] = 1, ["great_sprinkler"] = 2, ["clockwork_sprinkler"] = 3, ["bamboo_sprinkler"] = 1, ["brass_sprinkler"] = 3, ["aether_sprinkler"] = 4 };
        Pots = new HashSet<string> { "crab_pot", "eel_trap", "creel_pot", "trawl_net" };
        FarmTroubles = [.. FarmTroubles.Select(GoodsWarded), .. GoodsTroubles()];
        items.AddRange(GoodsItems());
        machines.AddRange(GoodsMachines());
        GoodsPreserves(items, machines);
        Collectibles = [.. Collectibles, .. GoodsCollectibles()];
    }

    private void GoodsLate()
    {
        Bonuses = GoodsBonuses();
        GearSets = GoodsGearSets();
        Gear = Gear.Concat(GoodsGear().Select(gear => KeyValuePair.Create(gear.Item, gear))).ToDictionary();
        Enchants = [.. Enchants, .. GoodsEnchants()];
        Perks = [.. Perks, .. GoodsPerks()];
        Books = [.. Books, .. GoodsBooks()];
        Achievements = [.. Achievements.Select(goal => goal.Id == "books" ? goal with { Goal = Books.Count } : goal), .. GoodsAchievements()];
        CollectionSets = [.. CollectionSets, .. GoodsSets()];
        CrewProjects = [.. CrewProjects, .. GoodsCrewProjects()];
        Tasks = [.. Tasks, .. GoodsTasks()];
        Chronicle = [.. Chronicle, .. GoodsLegends()];
        Caravan = [.. Caravan, .. GoodsCaravan()];
        Dictionary<string, List<ShopItem>> shelves = GoodsStock();
        Villagers = [.. Villagers.Select(villager => shelves.TryGetValue(villager.Id, out List<ShopItem>? stock) ? villager with { Stock = [.. villager.Stock, .. stock] } : villager)];
    }

    private FarmTroubleInfo GoodsWarded(FarmTroubleInfo trouble)
        => trouble.Id switch
        {
            "crows" => trouble with { Wards = [.. trouble.Wards, "tin_scarecrow", "lantern_scarecrow"] },
            "aphids" => trouble with { Wards = [.. trouble.Wards, "sticky_trap"] },
            "blight" => trouble with { Wards = [.. trouble.Wards, "drain_tile"] },
            "heat_wave" => trouble with { Wards = [.. trouble.Wards, "bamboo_sprinkler", "brass_sprinkler", "aether_sprinkler"] },
            "frost_snap" => trouble with { Wards = [.. trouble.Wards, "glass_cloche"] },
            "slugs" => trouble with { Wards = [.. trouble.Wards, "sticky_trap", "tin_scarecrow"] },
            _ => trouble,
        };
}
