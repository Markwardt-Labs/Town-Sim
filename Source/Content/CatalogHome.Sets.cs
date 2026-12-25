namespace Markwardt.TownSim;

/// <summary>The furniture sets, the rooms of the home, the recipe cards and the dishes found rather than taught.</summary>
internal sealed partial class Catalog
{
    private string[] HomeSetDefinitions { get; } =
    [
        "rustic|Rustic Set|rowan|MealFill|15|meals fill you more",
        "nautical|Nautical Set|halvard|BiteSpeed|8|fish take the bait sooner",
        "scholar|Scholar's Set|cassius|Studious|10|practice in every skill counts for more",
        "garden|Garden Set|elowen|HarvestLuck|4|harvests now and then give one more",
        "festival|Festival Set|lark|FoodPrice|5|cooked meals sell for a little more",
        "cozy|Cozy Set|teasel|Comfort|30|a night's sleep leaves you less hungry",
        "forge|Forge Set|bram|OreLuck|6|a seam now and then gives one more piece",
        "starlight|Starlight Set|ione|ArtisanLuck|5|a machine now and then gives one more",
    ];

    private string[] HomeRoomRows { get; } =
    [
        "cellar|1|Cellar|1|800|plank:40,stone:40|A cellar under the floor: 48 more places of storage.|",
        "cellar|2|Deep Cellar|2|2400|brick:60,beam:10,rope:10|The cellar goes deeper: 96 places in all.|",
        "attic|1|Attic|2|1500|plank:50,beam:8|An attic trunk: 36 more places of storage.|",
        "attic|2|Loft Attic|3|4000|hardwood:30,beam:20,slab:10|The attic is floored through: 72 places in all.|",
        "sunroom|1|Sunroom|2|1800|plank:40,blown_glass:8|A sun planter grows herbs, and harvests give one more now and then.|HarvestLuck:3",
        "sunroom|2|Glass Sunroom|3|4500|blown_glass:20,hardwood:20|The planter yields more, and harvests give an extra one more often.|HarvestLuck:3",
        "workshop|1|Workshop Room|2|2000|plank:40,iron_bar:6|A joiner's bench to craft at, and a machine now and then gives one more.|ArtisanLuck:4",
        "workshop|2|Master Workshop|3|5000|steel_bar:4,hardwood:20,iron_bar:10|A machine gives an extra one more often.|ArtisanLuck:4",
        "nursery|1|Pet Room|1|600|plank:20,cloth:2|A nook where pets rest: each grows 2 fonder every morning.|",
        "nursery|2|Pet Parlor|2|1800|plank:30,wool:10,cloth:4|Pets rest better: 4 fonder every morning.|",
        "library|1|Library Nook|1|900|plank:20,hardwood:6|A reading nook: practice in every skill counts for more.|Studious:5",
        "library|2|Reading Room|3|3000|hardwood:20,gold_bar:2,cloth:6|Practice counts for still more.|Studious:5",
    ];

    private List<FurnitureSet> HomeSets()
        => [.. HomeSetDefinitions.Select(row =>
        {
            string[] part = row.Split('|');
            return new FurnitureSet
            {
                Id = part[0],
                Name = part[1],
                Teacher = part[2],
                Pieces = [.. HomeSetRows.Select(piece => piece.Split('|')[0]).Where(piece => piece.StartsWith(part[0] + "_", StringComparison.Ordinal))],
                Needed = 4,
                Bonus = new BonusInfo(Enum.Parse<GearEffect>(part[3]), int.Parse(part[4])),
                Telling = part[5],
            };
        })];

    private List<RoomInfo> HomeRoomList()
        => [.. HomeRoomRows.Select(row =>
        {
            string[] part = row.Split('|');
            return new RoomInfo
            {
                Room = part[0],
                Level = int.Parse(part[1]),
                Name = part[2],
                Fixture = HomeFixtureOf(part[0]),
                Tier = int.Parse(part[3]),
                Gold = int.Parse(part[4]),
                Materials = Ingredients(part[5]),
                Telling = part[6],
                Bonus = part[7].Length == 0 ? null : new BonusInfo(Enum.Parse<GearEffect>(part[7].Split(':')[0]), int.Parse(part[7].Split(':')[1])),
            };
        })];

    private string HomeFixtureOf(string room)
        => room switch { "cellar" => "cellar_hatch", "attic" => "attic_trunk", "sunroom" => "sun_planter", "workshop" => "joiner_bench", "nursery" => "pet_nook", _ => "reading_nook" };

    private List<ItemInfo> HomeFixtureItems()
        =>
        [
            new() { Id = "cellar_hatch", Name = "Cellar Hatch", Kind = ItemKind.Special },
            new() { Id = "attic_trunk", Name = "Attic Trunk", Kind = ItemKind.Special },
            new() { Id = "sun_planter", Name = "Sun Planter", Kind = ItemKind.Special },
            new() { Id = "joiner_bench", Name = "Joiner's Bench", Kind = ItemKind.Special },
            new() { Id = "pet_nook", Name = "Pet Nook", Kind = ItemKind.Special },
            new() { Id = "reading_nook", Name = "Reading Nook", Kind = ItemKind.Special },
        ];

    private List<(ItemInfo Dish, RecipeInfo Recipe)> HomeDishes()
    {
        (string Id, string Name, int Price, int Fill, int Health, BuffKind Buff, string Materials)[] rows =
        [
            ("honey_toast", "Honey Toast", 120, 220, 25, BuffKind.Speed, "bread:1,honey:1,butter:1"),
            ("herb_omelette", "Herb Omelette", 140, 300, 30, BuffKind.Vigor, "egg:2,mint_herb:1,butter:1"),
            ("stuffed_peppers", "Stuffed Peppers", 300, 480, 50, BuffKind.Guard, "pepper:2,rice:1,cheese:1"),
            ("pumpkin_gnocchi", "Pumpkin Gnocchi", 340, 520, 55, BuffKind.Might, "pumpkin:1,flour:1,cheese:1"),
            ("mushroom_pie", "Mushroom Pie", 360, 540, 55, BuffKind.Miner, "wild_mushroom:3,flour:1,butter:1"),
            ("berry_cobbler", "Berry Cobbler", 260, 440, 45, BuffKind.Fortune, "blackberry:3,flour:1,honey:1"),
            ("fisherman_pie", "Fisherman's Pie", 400, 560, 60, BuffKind.Angler, "trout:1,potato:2,flour:1"),
            ("clove_cider", "Clove Cider", 220, 300, 35, BuffKind.Hearty, "apple:3,honey:1"),
            ("cheddar_souffle", "Cheddar Souffle", 420, 580, 60, BuffKind.Fortune, "egg:3,cheese:2,flour:1"),
            ("garlic_noodles", "Garlic Noodles", 240, 420, 40, BuffKind.Speed, "flour:2,garlic:1,butter:1"),
            ("apple_strudel", "Apple Strudel", 320, 480, 50, BuffKind.Hearty, "apple:2,flour:1,butter:1,honey:1"),
            ("onion_tart", "Onion Tart", 280, 460, 45, BuffKind.Guard, "onion:3,flour:1,egg:1"),
            ("corn_chowder", "Corn Chowder", 300, 500, 50, BuffKind.Hearty, "corn:3,potato:1,milk:1"),
            ("glazed_carrots", "Glazed Carrots", 180, 300, 30, BuffKind.Sight, "carrot:3,honey:1"),
            ("maple_pancakes", "Maple Pancakes", 340, 520, 55, BuffKind.Speed, "flour:2,egg:1,milk:1,sap:1"),
            ("truffle_risotto", "Truffle Risotto", 700, 700, 80, BuffKind.Vigor, "rice:2,truffle:1,butter:1,cheese:1"),
        ];

        return [.. rows.Select(row => (Dish(row.Id, row.Name, row.Price, row.Fill, row.Health, row.Buff), new RecipeInfo { Output = row.Id, Ingredients = Ingredients(row.Materials), Found = true }))];
    }

    private IEnumerable<(string Item, string Recipe, string Hint)> HomeCardList()
        =>
        [
            ("card_honey_toast", "honey_toast", "Folded into the loot of a chest."),
            ("card_herb_omelette", "herb_omelette", "Folded into the loot of a chest."),
            ("card_stuffed_peppers", "stuffed_peppers", "Folded into the loot of a chest."),
            ("card_pumpkin_gnocchi", "pumpkin_gnocchi", "Left where something hidden was found."),
            ("card_mushroom_pie", "mushroom_pie", "Left where something hidden was found."),
            ("card_berry_cobbler", "berry_cobbler", "Left where something hidden was found."),
            ("card_fisherman_pie", "fisherman_pie", "Finn sells it."),
            ("card_clove_cider", "clove_cider", "Juniper sells it."),
            ("card_cheddar_souffle", "cheddar_souffle", "Juniper sells it once her home is better."),
            ("card_garlic_noodles", "garlic_noodles", "Samira sells it."),
        ];

    private List<ItemInfo> HomeCardItems()
        => [.. HomeCardList().Select(card => new ItemInfo { Id = card.Item, Name = "Recipe Card: " + HomeDishes().First(dish => dish.Dish.Id == card.Recipe).Dish.Name, Kind = ItemKind.Special, Price = 40 })];

    private List<BookInfo> HomeBooks()
        =>
        [
            new() { Id = "cook_notes", Title = "Pantry Notes", Effect = "Two recipes are written in the margins.", Kind = BookEffect.Recipes, Amount = 2, Hint = "It turns up beside the stove.", Pace = 30, Recipes = ["apple_strudel", "onion_tart"] },
            new() { Id = "spice_notes", Title = "A Spice Merchant's Ledger", Effect = "Two recipes are pinned inside the cover.", Kind = BookEffect.Recipes, Amount = 2, Hint = "It is wedged in a rack of jars.", Pace = 20, Recipes = ["corn_chowder", "maple_pancakes"] },
            new() { Id = "larder_notes", Title = "The Larder Book", Effect = "Two recipes are copied out on its last pages.", Kind = BookEffect.Recipes, Amount = 2, Hint = "It sits on a high shelf in the cool.", Pace = 25, Recipes = ["glazed_carrots", "truffle_risotto"] },
        ];

    private List<AchievementInfo> HomeAchievements()
        =>
        [
            Goal("home_rooms", "Room to Grow", "Add 3 levels of rooms to the home", "rooms", 3, 800),
            Goal("home_all_rooms", "Every Room", "Build every room at its best", "rooms", 12, 4000),
            Goal("set_one", "Matching Pieces", "Furnish the home with a whole set", "sets_done", 1, 600),
            Goal("set_all", "A Style for Every Season", "Furnish the home with every set", "sets_done", 8, 5000),
            Goal("recipes_found", "Page by Page", "Learn 5 recipes from cards and books", "recipes_found", 5, 700),
            Goal("recipes_all", "The Whole Cookbook", "Learn every recipe that cards and books teach", "recipes_found", 16, 4000),
            Goal("reforged", "Second Thoughts", "Reforge 5 settings", "reforged", 5, 900),
            Goal("queued", "Always Busy", "Queue 20 batches in machines", "queued", 20, 700),
            Goal("fights_all", "Every Way of Fighting", "Land a fish of each way of fighting", "fights_met", 8, 1500),
            Goal("cup_themed", "Cup Contender", "Score in 4 themed cups", "cups_scored", 4, 1200),
            Goal("prepped", "Breakfast Is Ready", "Cook the day's meal 10 times", "prepped", 10, 600),
        ];

    private List<SecretInfo> HomeSecrets()
    {
        string[] cards = ["card_pumpkin_gnocchi", "card_mushroom_pie", "card_berry_cobbler"];
        int next = 0;
        return [.. Secrets.Select(secret => secret.Item is null && next < cards.Length ? secret with { Item = cards[next++] } : secret)];
    }

    private Dictionary<string, List<ShopItem>> HomeStock()
        => new()
        {
            ["finn"] = [Sells("card_fisherman_pie", 500), Sells("tide_charm", 1800, 3), Sells("quick_hook", 650, 1), Sells("baited_barb", 320, 1)],
            ["juniper"] = [Sells("card_clove_cider", 450), Sells("card_cheddar_souffle", 700, 2)],
            ["samira"] = [Sells("card_garlic_noodles", 380)],
            ["wren"] = [Sells("cat_tree", 320, 1), Sells("pet_gate", 110), Sells("hedgehog_burrow", 140)],
            ["sable"] = [Sells("trophy_shelf", 400, 1)],
            ["marigold"] = [Sells("crop_sign", 70), Sells("wildflower_patch", 90), Sells("cold_frame", 240, 1)],
        };

    private List<MachineRecipe> HomeMachines(IReadOnlyList<MachineRecipe> existing)
        =>
        [
            .. existing.Where(known => known.Machine == "mill" && known.Input is not null).Select(known => known with { Machine = "water_mill", Count = known.Count * 2, Weight = 1 }).ToList(),
            .. existing.Where(known => known.Machine == "fish_smoker" && known.Input is not null).Select(known => known with { Machine = "smoke_shed", InputCount = 3, Count = 4 }).ToList(),
            new() { Machine = "apiary", Output = "honey", Count = 3, Days = 3 },
            .. new[] { "apple", "cherry", "apricot", "peach", "plum", "pear", "fig", "orange", "lemon", "pomegranate" }.Select(fruit => new MachineRecipe { Machine = "orchard_shed", Input = fruit, InputCount = 3, Output = "fruit_leather", Count = 2, Days = 2 }),
        ];
}
