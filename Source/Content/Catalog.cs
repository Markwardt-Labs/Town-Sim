namespace Markwardt.TownSim;

/// <summary>All of the game's fixed content.</summary>
internal interface ICatalog
{
    /// <summary>Gets every item by identifier.</summary>
    IReadOnlyDictionary<string, ItemInfo> Items { get; }

    /// <summary>Gets every crop by identifier.</summary>
    IReadOnlyDictionary<string, CropInfo> Crops { get; }

    /// <summary>Gets the crafting recipes.</summary>
    IReadOnlyList<RecipeInfo> Recipes { get; }

    /// <summary>Gets every villager, in the order they are expected to arrive.</summary>
    IReadOnlyList<VillagerInfo> Villagers { get; }

    /// <summary>Gets every fish.</summary>
    IReadOnlyList<FishInfo> Fish { get; }

    /// <summary>Gets every enemy by identifier.</summary>
    IReadOnlyDictionary<string, EnemyInfo> Enemies { get; }

    /// <summary>Gets the shared building projects.</summary>
    IReadOnlyList<ProjectInfo> Projects { get; }

    /// <summary>Gets the obstacles.</summary>
    IReadOnlyList<ObstacleInfo> Obstacles { get; }

    /// <summary>Finds a villager.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns>The villager, or null.</returns>
    VillagerInfo? Villager(string id);
}

/// <inheritdoc />
internal sealed class Catalog : ICatalog
{
    /// <summary>Builds the content tables.</summary>
    public Catalog()
    {
        Season[] spring = [Season.Spring];
        Season[] summer = [Season.Summer];
        Season[] fall = [Season.Fall];
        Season[] warm = [Season.Spring, Season.Summer, Season.Fall];
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        Crops = new CropInfo[]
        {
            new() { Id = "parsnip", Name = "Parsnip", Days = 3, Seasons = spring, SeedPrice = 20, Price = 40 },
            new() { Id = "potato", Name = "Potato", Days = 5, Seasons = spring, SeedPrice = 45, Price = 90 },
            new() { Id = "cauliflower", Name = "Cauliflower", Days = 8, Seasons = spring, SeedPrice = 80, Price = 190 },
            new() { Id = "wheat", Name = "Wheat", Days = 4, Seasons = [Season.Summer, Season.Fall], SeedPrice = 15, Price = 35 },
            new() { Id = "strawberry", Name = "Strawberry", Days = 6, Regrow = 3, Seasons = spring, SeedPrice = 100, Price = 70 },
            new() { Id = "tomato", Name = "Tomato", Days = 7, Regrow = 3, Seasons = summer, SeedPrice = 60, Price = 65 },
            new() { Id = "blueberry", Name = "Blueberry", Days = 9, Regrow = 3, Seasons = summer, SeedPrice = 90, Price = 80 },
            new() { Id = "corn", Name = "Corn", Days = 8, Regrow = 4, Seasons = [Season.Summer, Season.Fall], SeedPrice = 100, Price = 75 },
            new() { Id = "pumpkin", Name = "Pumpkin", Days = 9, Seasons = fall, SeedPrice = 100, Price = 280 },
            new() { Id = "winterroot", Name = "Winter Root", Days = 5, Seasons = [Season.Winter], SeedPrice = 40, Price = 100 },
        }.ToDictionary(crop => crop.Id);

        List<ItemInfo> items = [];
        void Add(string id, string name, ItemKind kind, int price = 0, int energy = 0, int health = 0)
            => items.Add(new ItemInfo { Id = id, Name = name, Kind = kind, Price = price, Energy = energy, Health = health });

        (string Id, string Name)[] tools = [("hoe", "Hoe"), ("watering_can", "Watering Can"), ("axe", "Axe"), ("pickaxe", "Pickaxe"), ("rod", "Fishing Rod"), ("sword", "Sword")];

        foreach ((string id, string name) in tools)
        {
            Add(id, name, ItemKind.Tool);
            Add(id + "_1", "Copper " + name, ItemKind.Tool);
            Add(id + "_2", "Iron " + name, ItemKind.Tool);
        }

        foreach (CropInfo crop in Crops.Values)
        {
            Add(crop.Id + "_seeds", crop.Name + " Seeds", ItemKind.Seed, crop.SeedPrice / 2);
            Add(crop.Id, crop.Name, ItemKind.Produce, crop.Price, 15, 6);
        }

        Add("wood", "Wood", ItemKind.Resource, 2);
        Add("stone", "Stone", ItemKind.Resource, 2);
        Add("fiber", "Fiber", ItemKind.Resource, 1);
        Add("sap", "Sap", ItemKind.Resource, 2);
        Add("coal", "Coal", ItemKind.Resource, 15);
        Add("copper_ore", "Copper Ore", ItemKind.Resource, 5);
        Add("iron_ore", "Iron Ore", ItemKind.Resource, 10);
        Add("gold_ore", "Gold Ore", ItemKind.Resource, 25);
        Add("crystal", "Crystal", ItemKind.Resource, 80);
        Add("copper_bar", "Copper Bar", ItemKind.Resource, 60);
        Add("iron_bar", "Iron Bar", ItemKind.Resource, 120);
        Add("gold_bar", "Gold Bar", ItemKind.Resource, 250);
        Add("slime_gel", "Slime Gel", ItemKind.Resource, 8);
        Add("bat_wing", "Bat Wing", ItemKind.Resource, 15);
        Add("bone", "Bone", ItemKind.Resource, 18);
        Add("wisp_dust", "Wisp Dust", ItemKind.Resource, 40);
        Add("golem_core", "Golem Core", ItemKind.Resource, 600);
        Add("boar_hide", "Boar Hide", ItemKind.Resource, 30);
        Add("wild_mushroom", "Wild Mushroom", ItemKind.Forage, 40, 18, 8);
        Add("daffodil", "Daffodil", ItemKind.Forage, 30);
        Add("blackberry", "Blackberry", ItemKind.Forage, 20, 15, 6);
        Add("mint_herb", "Wild Mint", ItemKind.Forage, 35, 10, 5);
        Add("glowcap", "Glowcap", ItemKind.Forage, 90, 20, 10);
        Add("snow_flower", "Snow Flower", ItemKind.Forage, 70);
        Add("shell", "River Shell", ItemKind.Forage, 25);
        Add("sunfish", "Sunfish", ItemKind.Fish, 30, 10, 5);
        Add("carp", "Carp", ItemKind.Fish, 30, 10, 5);
        Add("trout", "Rainbow Trout", ItemKind.Fish, 65, 15, 8);
        Add("salmon", "Salmon", ItemKind.Fish, 75, 15, 8);
        Add("catfish", "Catfish", ItemKind.Fish, 120, 15, 8);
        Add("bass", "Bass", ItemKind.Fish, 90, 15, 8);
        Add("eel", "Eel", ItemKind.Fish, 85, 15, 8);
        Add("icefish", "Icefish", ItemKind.Fish, 100, 15, 8);
        Add("cave_fish", "Blind Cavefish", ItemKind.Fish, 140, 15, 8);
        Add("legend_fish", "Moonfin", ItemKind.Fish, 900, 40, 20);
        Add("old_boot", "Old Boot", ItemKind.Resource, 1);
        Add("bread", "Bread", ItemKind.Food, 30, 45, 20);
        Add("mushroom_soup", "Mushroom Soup", ItemKind.Food, 120, 90, 40);
        Add("fish_stew", "Fish Stew", ItemKind.Food, 160, 110, 50);
        Add("berry_tart", "Berry Tart", ItemKind.Food, 140, 80, 30);
        Add("salad", "Spring Salad", ItemKind.Food, 90, 60, 30);
        Add("pumpkin_pie", "Pumpkin Pie", ItemKind.Food, 450, 150, 70);
        Add("health_potion", "Health Potion", ItemKind.Food, 80, 0, 75);
        Add("energy_tonic", "Energy Tonic", ItemKind.Food, 80, 120, 0);
        Add("fence", "Fence", ItemKind.Placeable, 2);
        Add("chest", "Chest", ItemKind.Placeable, 10);
        Add("sprinkler", "Sprinkler", ItemKind.Placeable, 40);
        Add("scarecrow", "Scarecrow", ItemKind.Placeable, 30);
        Add("furnace", "Furnace", ItemKind.Placeable, 20);
        Add("workbench", "Workbench", ItemKind.Placeable, 10);
        Add("torch", "Lamp Torch", ItemKind.Placeable, 3);
        Add("path_stone", "Stone Path", ItemKind.Placeable, 1);
        Add("bench", "Bench", ItemKind.Placeable, 20);
        Add("flower_pot", "Flower Pot", ItemKind.Placeable, 15);
        Add("campfire", "Campfire", ItemKind.Placeable, 5);
        Add("bouquet", "Bouquet", ItemKind.Special, 50);
        Add("lantern_pendant", "Lantern Pendant", ItemKind.Special, 500);
        Add("bait", "Bait", ItemKind.Special, 1);
        Items = items.ToDictionary(item => item.Id);

        Recipes =
        [
            new() { Output = "chest", Ingredients = Cost(("wood", 30)) },
            new() { Output = "fence", Count = 4, Ingredients = Cost(("wood", 8)) },
            new() { Output = "path_stone", Count = 4, Ingredients = Cost(("stone", 4)) },
            new() { Output = "torch", Count = 2, Ingredients = Cost(("wood", 2), ("sap", 2)) },
            new() { Output = "workbench", Ingredients = Cost(("wood", 25), ("stone", 5)) },
            new() { Output = "campfire", Ingredients = Cost(("wood", 10), ("stone", 8)) },
            new() { Output = "bread", Ingredients = Cost(("wheat", 2)) },
            new() { Output = "salad", Ingredients = Cost(("parsnip", 1), ("mint_herb", 1)) },
            new() { Output = "bench", NeedsWorkbench = true, Ingredients = Cost(("wood", 20)), Teacher = "rowan" },
            new() { Output = "flower_pot", NeedsWorkbench = true, Ingredients = Cost(("stone", 6), ("daffodil", 1)), Teacher = "marigold" },
            new() { Output = "sprinkler", NeedsWorkbench = true, Ingredients = Cost(("copper_bar", 1), ("iron_bar", 1)), Teacher = "marigold" },
            new() { Output = "scarecrow", NeedsWorkbench = true, Ingredients = Cost(("wood", 30), ("fiber", 15), ("coal", 1)), Teacher = "marigold" },
            new() { Output = "furnace", NeedsWorkbench = true, Ingredients = Cost(("stone", 25), ("copper_ore", 10)), Teacher = "bram" },
            new() { Output = "copper_bar", Ingredients = Cost(("copper_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "iron_bar", Ingredients = Cost(("iron_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "gold_bar", Ingredients = Cost(("gold_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "bait", Count = 5, Ingredients = Cost(("slime_gel", 1), ("fiber", 2)), Teacher = "finn" },
            new() { Output = "health_potion", Ingredients = Cost(("mint_herb", 2), ("slime_gel", 2)), Teacher = "elowen" },
            new() { Output = "energy_tonic", Ingredients = Cost(("mint_herb", 1), ("blackberry", 3)), Teacher = "elowen" },
            new() { Output = "mushroom_soup", Ingredients = Cost(("wild_mushroom", 3)), Teacher = "juniper" },
            new() { Output = "fish_stew", Ingredients = Cost(("carp", 1), ("potato", 1)), Teacher = "juniper" },
            new() { Output = "berry_tart", Ingredients = Cost(("blackberry", 4), ("wheat", 2)), Teacher = "juniper" },
            new() { Output = "pumpkin_pie", Ingredients = Cost(("pumpkin", 1), ("wheat", 3)), Teacher = "juniper" },
        ];

        Fish =
        [
            new() { Id = "sunfish", Waters = ["settlement", "river"], Seasons = [Season.Spring, Season.Summer], Difficulty = 20, Weight = 20 },
            new() { Id = "carp", Waters = ["settlement", "river", "forest"], Seasons = all, Difficulty = 25, Weight = 20 },
            new() { Id = "trout", Waters = ["river", "forest"], Seasons = [Season.Summer], Difficulty = 40 },
            new() { Id = "salmon", Waters = ["river"], Seasons = fall, Difficulty = 50 },
            new() { Id = "catfish", Waters = ["river", "forest"], Seasons = warm, Difficulty = 70, Weight = 5 },
            new() { Id = "bass", Waters = ["river"], Seasons = warm, Difficulty = 45 },
            new() { Id = "eel", Waters = ["river", "ruins"], Seasons = [Season.Spring, Season.Fall], Difficulty = 60, Weight = 6 },
            new() { Id = "icefish", Waters = ["settlement", "river", "forest"], Seasons = [Season.Winter], Difficulty = 45 },
            new() { Id = "cave_fish", Waters = ["mine"], Seasons = all, Difficulty = 65 },
            new() { Id = "legend_fish", Waters = ["ruins"], Seasons = all, Difficulty = 90, Weight = 2 },
            new() { Id = "old_boot", Waters = ["settlement", "river", "forest", "ruins", "mine"], Seasons = all, Difficulty = 5, Weight = 3 },
        ];

        Enemies = new EnemyInfo[]
        {
            new() { Id = "slime", Name = "Slime", Health = 24, Damage = 6, Speed = 1.4f, Drops = Loot(("slime_gel", 0.8f), ("sap", 0.2f)) },
            new() { Id = "bat", Name = "Cave Bat", Health = 18, Damage = 7, Speed = 2.8f, Drops = Loot(("bat_wing", 0.5f), ("coal", 0.2f)) },
            new() { Id = "boar", Name = "Wild Boar", Health = 45, Damage = 11, Speed = 2.2f, Drops = Loot(("boar_hide", 0.7f), ("wild_mushroom", 0.3f)) },
            new() { Id = "skeleton", Name = "Skeleton", Health = 60, Damage = 14, Speed = 1.8f, Drops = Loot(("bone", 0.7f), ("iron_ore", 0.3f)) },
            new() { Id = "wisp", Name = "Wisp", Health = 40, Damage = 13, Speed = 2.5f, Drops = Loot(("wisp_dust", 0.7f), ("crystal", 0.2f)) },
            new() { Id = "golem", Name = "Ruin Golem", Health = 360, Damage = 22, Speed = 1.1f, Drops = Loot(("golem_core", 1f), ("crystal", 1f), ("gold_bar", 1f)) },
        }.ToDictionary(enemy => enemy.Id);

        Projects =
        [
            new() { Id = "home_1", Name = "Cabin", Description = "Turns your tent into a wooden cabin, which can hold a spouse.", Gold = 500, Materials = Cost(("wood", 60), ("stone", 20)) },
            new() { Id = "home_2", Name = "Farmhouse", Description = "A roomy farmhouse with a kitchen.", Gold = 3000, Materials = Cost(("wood", 150), ("stone", 100)), Requires = "home_1" },
            new() { Id = "home_3", Name = "Manor", Description = "The finest home in the valley.", Gold = 12000, Materials = Cost(("wood", 300), ("stone", 200), ("gold_bar", 5)), Requires = "home_2" },
            new() { Id = "well", Name = "Village Well", Description = "Clean water in the square. A village needs one.", Gold = 600, Materials = Cost(("stone", 60), ("wood", 20)) },
            new() { Id = "tavern", Name = "Tavern", Description = "A place to gather in the evenings and hold festivals.", Gold = 2000, Materials = Cost(("wood", 160), ("stone", 80)), Requires = "well" },
            new() { Id = "market", Name = "Market Square", Description = "Stalls that raise the price of everything you sell.", Gold = 4000, Materials = Cost(("wood", 100), ("stone", 100), ("iron_bar", 5)), Requires = "tavern" },
        ];

        Obstacles =
        [
            new() { Id = "bridge", Name = "Broken Bridge", Area = "river", Helper = "rowan", Materials = Cost(("wood", 50), ("stone", 15)) },
            new() { Id = "rockslide", Name = "Rockslide", Area = "mine1", Helper = "bram", Gold = 150, Materials = Cost(("stone", 40), ("wood", 20)) },
            new() { Id = "log", Name = "Ancient Fallen Log", Area = "forest", Helper = "rowan", Materials = Cost(("copper_bar", 3), ("wood", 20)) },
            new() { Id = "bramble", Name = "Thorn Ward", Area = "ruins", Helper = "cassius", Gold = 1000, Materials = Cost(("crystal", 5), ("gold_bar", 2)) },
        ];

        Villagers = BuildVillagers();
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, ItemInfo> Items { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, CropInfo> Crops { get; }

    /// <inheritdoc />
    public IReadOnlyList<RecipeInfo> Recipes { get; }

    /// <inheritdoc />
    public IReadOnlyList<VillagerInfo> Villagers { get; }

    /// <inheritdoc />
    public IReadOnlyList<FishInfo> Fish { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, EnemyInfo> Enemies { get; }

    /// <inheritdoc />
    public IReadOnlyList<ProjectInfo> Projects { get; }

    /// <inheritdoc />
    public IReadOnlyList<ObstacleInfo> Obstacles { get; }

    /// <inheritdoc />
    public VillagerInfo? Villager(string id)
        => Villagers.FirstOrDefault(villager => villager.Id == id);

    private Dictionary<string, int> Cost(params (string Item, int Count)[] costs)
        => costs.ToDictionary(cost => cost.Item, cost => cost.Count);

    private Dictionary<string, float> Loot(params (string Item, float Chance)[] drops)
        => drops.ToDictionary(drop => drop.Item, drop => drop.Chance);

    private ShopItem Sells(string item, int price, int tier = 0)
        => new() { Item = item, Price = price, Tier = tier };

    private IReadOnlyList<VillagerInfo> BuildVillagers()
        =>
        [
            new()
            {
                Id = "rowan", Name = "Rowan", Role = "Carpenter",
                Personality = "Warm, practical, slow-spoken, loves a bad pun, proud of honest joinery. Shy about feelings and fiddles with a pencil when nervous.",
                Backstory = "Left a big city workshop after it started making flat-pack furniture. Wants to build one town properly before getting old.",
                Offers = "Home upgrades, settlement projects, the broken bridge and the fallen log.",
                ArrivalHint = "Gather 20 wood so there is something to build with.",
                Loved = ["pumpkin_pie", "iron_bar", "berry_tart"], Liked = ["wood", "bread", "sap", "salad"], Disliked = ["slime_gel", "old_boot", "bat_wing"],
                Stock = [Sells("wood", 10), Sells("stone", 20), Sells("fence", 12)],
                Lines = ["Measure twice, cut once. Then measure again, because I never trust myself.", "That tent of yours has character. A roof would have more.", "Good timber out here. I could live in a place like this.", "If you hear hammering at dawn, that is me. Sorry in advance."],
            },
            new()
            {
                Id = "marigold", Name = "Marigold", Role = "Seed Merchant",
                Personality = "Bright, chatty, fiercely optimistic, talks to plants and expects an answer, competitive about vegetables.",
                Backstory = "Youngest of nine from an orchard family, travelling with a cart of seeds to find soil of her own.",
                Offers = "Seeds, farming know-how, bouquets, sprinklers and scarecrows.",
                ArrivalHint = "Harvest 4 crops to show the soil here is good.",
                Loved = ["cauliflower", "strawberry", "pumpkin"], Liked = ["daffodil", "parsnip", "blueberry", "salad"], Disliked = ["stone", "coal", "bone"],
                Stock = [Sells("parsnip_seeds", 20), Sells("potato_seeds", 45), Sells("cauliflower_seeds", 80), Sells("strawberry_seeds", 100), Sells("tomato_seeds", 60), Sells("blueberry_seeds", 90), Sells("wheat_seeds", 15), Sells("corn_seeds", 100), Sells("pumpkin_seeds", 100), Sells("winterroot_seeds", 40), Sells("bouquet", 200)],
                Lines = ["Did you water them today? They can tell, you know.", "I named your parsnips. I hope that is all right.", "Rain is just the sky doing my chores for me.", "One day this whole valley will smell like strawberries."],
            },
            new()
            {
                Id = "bram", Name = "Bram", Role = "Blacksmith",
                Personality = "Gruff, blunt, secretly tender, writes poetry he hides, respects hard work more than charm.",
                Backstory = "Forged weapons for a war he stopped believing in. Now he only makes tools, and means to keep it that way.",
                Offers = "Tool upgrades, smelting, and clearing the rockslide to the mine.",
                ArrivalHint = "After Rowan arrives, gather 40 stone.",
                Loved = ["gold_bar", "crystal", "fish_stew"], Liked = ["copper_bar", "iron_bar", "coal", "bread"], Disliked = ["daffodil", "salad", "flower_pot"],
                Stock = [Sells("coal", 40), Sells("copper_ore", 25), Sells("iron_ore", 60, 3), Sells("torch", 15)],
                Lines = ["Hm. You again. Good.", "A dull tool is an insult to the arm that swings it.", "The forge is hot. State your business.", "Stone does not lie. People could learn from stone."],
            },
            new()
            {
                Id = "sable", Name = "Sable", Role = "Warden",
                Personality = "Dry, watchful, fearless, loyal once trusted, terrible at small talk, soft spot for animals.",
                Backstory = "A former caravan guard who lost a caravan and has not forgiven herself.",
                Offers = "Weapons, remedies and safety at night.",
                ArrivalHint = "Open the forest by clearing the fallen log.",
                Loved = ["boar_hide", "pumpkin_pie", "golem_core"], Liked = ["bread", "health_potion", "bone", "blackberry"], Disliked = ["bouquet", "daffodil", "berry_tart"],
                Stock = [Sells("sword", 150), Sells("health_potion", 150), Sells("bread", 60)],
                Lines = ["Keep your sword where you can reach it.", "Forest was quiet last night. I do not like quiet.", "You fight like someone who has only fought slimes.", "I checked the perimeter. Twice."],
            },
            new()
            {
                Id = "finn", Name = "Finn", Role = "Fisher",
                Personality = "Easygoing, daydreaming, tells enormous fish stories, kind, hates conflict, hums constantly.",
                Backstory = "Chasing the Moonfin, the fish his grandmother swore she saw in the ruins' black pool.",
                Offers = "Bait and fishing lore that makes every catch easier.",
                ArrivalHint = "Repair the broken bridge to the river.",
                Loved = ["legend_fish", "catfish", "mushroom_soup"], Liked = ["carp", "trout", "salmon", "bass", "shell"], Disliked = ["iron_bar", "bone", "torch"],
                Stock = [Sells("bait", 5), Sells("fish_stew", 300, 3)],
                Lines = ["The river was talking this morning. Mostly about carp.", "I once caught a trout so big it caught me back.", "No rush. The fish are not in one.", "Patience is just napping with a purpose."],
            },
            new()
            {
                Id = "elowen", Name = "Elowen", Role = "Herbalist",
                Personality = "Serene, mischievous, precise about plants, vague about herself, listens more than she speaks.",
                Backstory = "Raised by a hermit healer, she is searching for the glowcap grove her teacher spoke of while dying.",
                Offers = "Potions, healing and foraging wisdom.",
                ArrivalHint = "With the forest open, forage 8 wild things.",
                Loved = ["glowcap", "snow_flower", "wisp_dust"], Liked = ["mint_herb", "wild_mushroom", "daffodil", "blackberry"], Disliked = ["boar_hide", "coal", "bat_wing"],
                Stock = [Sells("health_potion", 120), Sells("energy_tonic", 120), Sells("mint_herb", 70)],
                Lines = ["You smell of mine dust. Chew some mint.", "The forest gives to those who do not grab.", "I was just listening to the moss.", "Rest is also medicine. I prescribe it."],
            },
            new()
            {
                Id = "juniper", Name = "Juniper", Role = "Innkeeper",
                Personality = "Boisterous, generous, nosy, remembers everyone's order and everyone's gossip, cries at festivals.",
                Backstory = "Ran a roadside inn until the road moved. She has been looking for a crowd ever since.",
                Offers = "Hot meals, recipes and festivals.",
                ArrivalHint = "Grow the settlement to a village: four neighbors and the well.",
                Loved = ["pumpkin_pie", "legend_fish", "cauliflower"], Liked = ["blackberry", "tomato", "wild_mushroom", "eel", "wheat"], Disliked = ["slime_gel", "old_boot", "sap"],
                Stock = [Sells("bread", 50), Sells("mushroom_soup", 220), Sells("berry_tart", 260), Sells("lantern_pendant", 2500)],
                Lines = ["Sit! Eat! Tell me everything.", "I heard something about you. All good. Mostly.", "A town is not a town until someone burns a pie in it.", "You look thin. That is an emergency."],
            },
            new()
            {
                Id = "cassius", Name = "Cassius", Role = "Scholar",
                Personality = "Eloquent, absent-minded, vain about his handwriting, genuinely awed by small wonders, lonely.",
                Backstory = "Expelled from an academy for insisting the valley's ruins are still awake.",
                Offers = "Lore of the ruins, arcane help and the thorn ward.",
                ArrivalHint = "Reach the fifth floor of the mine.",
                Loved = ["crystal", "golem_core", "legend_fish"], Liked = ["gold_bar", "energy_tonic", "glowcap", "salad"], Disliked = ["fiber", "old_boot", "boar_hide"],
                Stock = [Sells("crystal", 400, 4), Sells("energy_tonic", 140), Sells("lantern_pendant", 2000)],
                Lines = ["Extraordinary! A completely ordinary pebble. Look at it.", "The ruins hummed in B flat at midnight. Troubling.", "I have been rude to the academy in a very long letter.", "Do you ever feel the ground is remembering something?"],
            },
        ];
}
