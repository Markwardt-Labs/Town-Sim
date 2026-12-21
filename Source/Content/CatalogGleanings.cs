namespace Markwardt.TownSim;

/// <summary>The wild finds that come up by area and season, the dishes made of them, the old things dug up round the valley and the sets of them the scholar's collection pays for.</summary>
internal sealed partial class Catalog
{
    private static readonly string gleanMeals =
        """
        ramp_butter_toast: Speed
        morel_cream_soup: Hearty Sight
        fiddlehead_saute: Vigor
        chanterelle_toast: Fortune
        sloe_cordial: Warmth
        chestnut_stuffing: Hearty
        dune_date_cake: Speed
        """;

    /// <inheritdoc />
    public IReadOnlyList<CollectionSet> CollectionSets { get; private set; } =
    [
        new() { Id = "hearth_home", Name = "Hearth and Home", Items = ["pewter_cup", "clay_lamp", "bone_comb", "loom_weight"], Money = 1200, Reward = "honey_cake", Line = "A whole household, laid out on a shelf. I could weep." },
        new() { Id = "scribes_desk", Name = "The Scribe's Desk", Items = ["ink_pot", "signet_seal", "mosaic_tile", "rune_tablet"], Money = 1500, Reward = "gold_bar", Line = "Pot, seal, tile and tablet. Somebody wrote their whole life with these." },
        new() { Id = "old_games", Name = "Old Games", Items = ["game_piece", "votive_hare", "flint_arrowhead", "amber_fly"], Money = 1400, Reward = "geode", Line = "Play and prayer and a good flint. The old valley had its priorities straight." },
        new() { Id = "sea_hoard", Name = "The Sea Hoard", Items = ["doubloon", "pearl", "old_compass", "silver_ring"], Money = 2000, Reward = "pearl", Line = "Everything the sea would part with, in one case. I have never seen it so generous." },
        new() { Id = "brass_workshop", Name = "The Brass Workshop", Items = ["aurel_coin", "glass_eye", "tuning_fork", "windup_dancer", "star_plate"], Money = 3000, Reward = "brass_butterfly", Line = "The Aurel's own hands made all of these. You can almost hear the gears." },
        new() { Id = "gem_cabinet", Name = "The Gem Cabinet", Items = ["amethyst", "topaz", "emerald", "ruby"], Money = 1800, Reward = "diamond", Line = "Four colors on the one shelf. Do keep the lamp low, it dazzles." },
        new() { Id = "wayfarers_kit", Name = "The Wayfarer's Kit", Items = ["traveler_flask", "trail_marker", "field_lens", "pilgrim_badge"], Money = 1300, Reward = "old_compass", Line = "A flask, a marker, a lens and a badge. Somebody walked a very long way, and wrote nothing down." },
        new() { Id = "old_harvest", Name = "The Old Harvest", Items = ["harvest_idol", "sickle_blade", "seed_urn", "hearth_stone"], Money = 1300, Reward = "fertilizer", RewardCount = 10, Line = "The valley was farmed long before we came. These are the proof, and I am humbled." },
        new() { Id = "tideworn", Name = "Tideworn Things", Items = ["hook_bone", "whale_charm", "tide_tablet", "doubloon"], Money = 1600, Reward = "treasure_map", Line = "The sea gives and takes. The scholar gets to look." },
    ];

    private List<(string Item, string Name, int Price, string Area, string Seasons)> GleaningTable { get; } =
    [
        ("wild_garlic", "Wild Garlic", 40, "settlement forest", "Spring"),
        ("ramps", "Ramps", 55, "forest", "Spring"),
        ("morel", "Morel", 120, "forest", "Spring"),
        ("fiddlehead", "Fiddlehead", 60, "river", "Spring"),
        ("sorrel", "Sorrel", 35, "river settlement", "Spring Summer"),
        ("wild_strawberry", "Wild Strawberry", 60, "settlement forest", "Summer"),
        ("chanterelle", "Chanterelle", 110, "forest", "Summer Fall"),
        ("elderberry", "Elderberry", 50, "river forest", "Fall"),
        ("crab_apple", "Crab Apple", 45, "settlement", "Fall"),
        ("sweet_chestnut", "Sweet Chestnut", 70, "forest", "Fall"),
        ("sloe", "Sloe", 55, "forest ruins", "Fall"),
        ("juniper_berry", "Juniper Berry", 65, "highlands", "Fall Winter"),
        ("frost_cress", "Frost Cress", 50, "river", "Winter"),
        ("bladderwrack", "Bladderwrack", 30, "coast", "Spring Winter"),
        ("sea_beet", "Sea Beet", 45, "headland", "Spring Summer"),
        ("glasswort", "Glasswort", 50, "marsh", "Summer Fall"),
        ("bulrush_shoot", "Bulrush Shoot", 40, "marsh", "Spring"),
        ("dune_dates", "Dune Dates", 90, "dunes", "Fall Winter"),
        ("desert_sage", "Desert Sage", 45, "dunes", "Spring Summer"),
        ("alpine_thyme", "Alpine Thyme", 70, "highlands", "Summer"),
        ("ice_moss", "Ice Moss", 80, "frostpeak", "Winter"),
        ("sky_orchid", "Sky Orchid", 150, "skyholm", "Spring Summer Fall Winter"),
        ("hot_spring_moss", "Hot Spring Moss", 55, "hollow", "Spring Summer Fall Winter"),
        ("sea_grape", "Sea Grape", 65, "isle", "Summer Fall"),
    ];

    private List<(string Id, string Name, int Price)> SetRelics()
        =>
        [
            ("traveler_flask", "Traveler's Flask", 110),
            ("trail_marker", "Carved Trail Marker", 90),
            ("field_lens", "Surveyor's Lens", 170),
            ("pilgrim_badge", "Pilgrim Badge", 130),
            ("harvest_idol", "Harvest Idol", 150),
            ("sickle_blade", "Bronze Sickle", 120),
            ("seed_urn", "Seed Urn", 100),
            ("hearth_stone", "Hearth Stone", 80),
            ("hook_bone", "Bone Fish Hook", 70),
            ("whale_charm", "Carved Whale Charm", 190),
            ("tide_tablet", "Tide Tablet", 230),
            ("sea_lantern", "Sea Lantern Glass", 160),
        ];

    private List<GleaningInfo> BuildGleanings()
        => [.. GleaningTable.SelectMany(row => row.Area.Split(' ').Select(area => new GleaningInfo { Item = row.Item, Area = area, Seasons = [.. row.Seasons.Split(' ').Select(Enum.Parse<Season>)] }))];

    private List<ItemInfo> GleaningItems()
        =>
        [
            .. GleaningTable.Select(row => new ItemInfo { Id = row.Item, Name = row.Name, Kind = ItemKind.Forage, Price = row.Price, Fill = 40, Health = 4 }),
            Dish("ramp_butter_toast", "Ramp Butter Toast", 240, 300, 26),
            Dish("morel_cream_soup", "Morel Cream Soup", 400, 440, 42),
            Dish("fiddlehead_saute", "Fiddlehead Saute", 200, 280, 24),
            Dish("chanterelle_toast", "Chanterelle Toast", 260, 320, 28),
            Dish("sloe_cordial", "Sloe Cordial", 240, 200, 30),
            Dish("chestnut_stuffing", "Chestnut Stuffing", 280, 400, 34),
            Dish("dune_date_cake", "Dune Date Cake", 270, 380, 32),
        ];

    private List<RecipeInfo> GleaningRecipes()
        =>
        [
            new() { Output = "ramp_butter_toast", Ingredients = Cost(("ramps", 2), ("bread", 1), ("butter", 1)), Teacher = "elowen" },
            new() { Output = "morel_cream_soup", Ingredients = Cost(("morel", 2), ("milk", 1), ("onion", 1)), Teacher = "juniper", Home = 1 },
            new() { Output = "fiddlehead_saute", Ingredients = Cost(("fiddlehead", 3), ("garlic", 1)), Teacher = "elowen" },
            new() { Output = "chanterelle_toast", Ingredients = Cost(("chanterelle", 2), ("bread", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "sloe_cordial", Ingredients = Cost(("sloe", 3), ("honey", 1)), Teacher = "odile" },
            new() { Output = "chestnut_stuffing", Ingredients = Cost(("sweet_chestnut", 3), ("bread", 1), ("onion", 1)), Teacher = "hazel" },
            new() { Output = "dune_date_cake", Ingredients = Cost(("dune_dates", 2), ("flour", 1), ("egg", 1)), Teacher = "samira" },
        ];
}
