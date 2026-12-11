namespace Markwardt.TownSim;

/// <summary>Tests that every sprite the code can ask for is on the sheet.</summary>
internal sealed class ArtTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Every item has an icon.</summary>
    [Test]
    public void EveryItemHasAnIcon()
        => Have(services.Catalog.Items.Keys.Select(item => "item_" + item));

    /// <summary>Every bird has its picture.</summary>
    [Test]
    public void EveryBirdHasAPicture()
        => Have(services.Catalog.Birds.Select(bird => "bird_" + bird.Id));

    /// <summary>Every crop has its four stages.</summary>
    [Test]
    public void EveryCropHasItsStages()
        => Have(services.Catalog.Crops.Keys.SelectMany(crop => Enumerable.Range(0, 4).Select(stage => $"crop_{crop}_{stage}")));

    /// <summary>Every ground tile, shore and soil exists.</summary>
    [Test]
    public void EveryGroundTileExists()
        => Have(["grass0", "grass1", "grass2", "grass3", "grass_flowers", "snow0", "snow1", "dirt", "path", "sand", "water0", "water1", "stone_floor", "wood_floor",
            "rug", "wall", "cave_floor0", "cave_floor1", "cave_wall", "bridge", "shore_n", "shore_e", "shore_s", "shore_w", "tilled", "tilled_wet", "ladder_up", "ladder_down", "path_stone", "dune0", "dune1",
            "snow_path", "ice0", "ice1", "spring0", "spring1", "icelip_n", "icelip_e", "icelip_s", "icelip_w", "springlip_n", "springlip_e", "springlip_s", "springlip_w",
            "seabed0", "seabed1", "seabed_sand", "chasm", "chasmlip_n", "chasmlip_e", "chasmlip_s", "chasmlip_w", "vent0", "vent1", "bubbles0", "bubbles1", "anchor_line",
            "ash0", "ash1", "crag", "crag_face", "lava0", "lava1", "lavalip_n", "lavalip_e", "lavalip_s", "lavalip_w", "basalt0", "basalt1", "arena_sand0", "arena_sand1", "arena_wall", "arena_face",
            "heath0", "heath1", "shingle0", "shingle1", "cliff", "cliff_face", "brine0", "brine1",
            "tuff0", "tuff1", "tuff_wet0", "tuff_wet1", "tuff_snow0", "tuff_snow1", "onsen0", "onsen1", "onsenlip_n", "onsenlip_e", "onsenlip_s", "onsenlip_w", "onsenlipsnow_n", "onsenlipsnow_e", "onsenlipsnow_s", "onsenlipsnow_w", "bluff", "bluff_face", "soak_ripple", "bathhouse", "bamboo"]);

    /// <summary>Every object the generator, director and players can put on a map has a picture.</summary>
    [Test]
    public void EveryObjectHasAPicture()
    {
        List<MapState> maps = [services.Generator.Settlement(1), services.Generator.Forest(1), services.Generator.River(1), services.Generator.Ruins(1), services.Generator.Dunes(1), services.Generator.Isle(1), services.Generator.Frostpeak(1), services.Generator.Reef(1), services.Generator.Volcano(1), services.Generator.Headland(1), services.Generator.SeaCave(1), services.Generator.Hollow(1), services.Generator.Arena(), services.Generator.TavernRoom(default)];
        maps.AddRange(Enumerable.Range(1, 12).Select(floor => services.Generator.Mine(floor, floor)));
        maps.AddRange(Enumerable.Range(0, 4).SelectMany(tier => (MapState[])[services.Generator.Interior("home", tier, default), services.Generator.Interior("house_finn", tier, default)]));
        IEnumerable<string> onMaps = maps.SelectMany(map => map.Objects.Values)
            .Where(found => found.Kind != ObjectKind.Obstacle)
            .Select(found => found.Kind == ObjectKind.Forage ? "item_" + found.Item : found.Item);
        IEnumerable<string> placeable = services.Catalog.Items.Values.Where(item => item.Kind == ItemKind.Placeable).Select(item => item.Id);

        Have(onMaps.Concat(placeable).Concat(["tree_oak", "tree_pine", "tree_oak_fall", "tree_snow", "sapling", "stump", "bush", "bush_berry", "rock", "weed", "ore_copper", "ore_iron", "ore_gold", "ore_crystal", "chest", "ladder_down", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone", "lighthouse", "lighthouse_lit"]));
        Have(services.Catalog.Obstacles.Select(obstacle => obstacle.Id == "bridge" ? "bridge_broken" : "obstacle_" + obstacle.Id));
    }

    /// <summary>Every building at every tier exists.</summary>
    [Test]
    public void EveryBuildingExistsAtEveryTier()
        => Have(services.Catalog.Villagers.Select(villager => "house_" + villager.Id).Append("house_player")
            .SelectMany(house => Enumerable.Range(0, 4).Select(tier => services.Generator.House("x", house, tier, default).Sprite))
            .Concat(["well", "tavern", "market_stall", "caravan", "dive_raft", "wreck", "hat_diving_helmet", "wild_angelfish", "wild_bluetang", "wild_seahorse", "wild_turtle"]));

    /// <summary>Villagers and players have walk sheets of four frames by four directions, and portraits.</summary>
    [Test]
    public void EveryCharacterHasASheetAndPortrait()
    {
        List<string> who = [.. services.Catalog.Villagers.Select(villager => villager.Id).Concat(Enumerable.Range(0, 4).Select(look => "player" + look))];

        Have(who.Select(id => "char_" + id));
        Have(who.Select(id => "portrait_" + id));
        who.ShouldAllBe(id => art.Region("char_" + id).Size == new Vector2(64, 96));
        services.Catalog.SupperGuests.Select(guest => guest.Sprite).ShouldAllBe(sprite => art.Region(sprite).Size == new Vector2(64, 96));
    }

    /// <summary>Every enemy has two frames.</summary>
    [Test]
    public void EveryEnemyExists()
    {
        Have(services.Catalog.Enemies.Keys.Select(enemy => "enemy_" + enemy));
        services.Catalog.Enemies.Keys.ShouldAllBe(enemy => art.Region("enemy_" + enemy).Size.X % 2 == 0);
    }

    /// <summary>The cursor, effects and other small things exist, every region lies on the sheet, and unknown names fall back.</summary>
    [Test]
    public void EverythingElseExists()
    {
        Have(["cursor", "shadow", "bobber", "heart", "fx_slash", "fx_hit", "fx_leaf", "fx_chip", "fx_steam", "mailbox", "quest_board", "shipping_bin", "campfire", "bed", "shelf", "table", "chair", "fireplace", "barrel", "flower_pot", "crate"]);

        using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
        Rect2 sheet = new(Vector2.Zero, art.Sheet.GetSize());

        foreach (string name in JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!.Keys)
        {
            sheet.Encloses(art.Region(name)).ShouldBeTrue(name);
        }

        art.Has("unicorn").ShouldBeFalse();
        art.Region("unicorn").ShouldBe(art.Region("cursor"));
        art.Get("cursor").ShouldBeSameAs(art.Get("cursor"));
    }

    /// <summary>The art cannot be used before it is loaded, and loading twice is harmless.</summary>
    [Test]
    public async Task TheSheetIsLoadedOnce()
    {
        Art fresh = new(new FileAsset<Texture2D>("res://Assets/Atlas.png"), new FileAsset<Json>("res://Assets/Atlas.json"));
        Should.Throw<InvalidOperationException>(() => fresh.Sheet);
        await fresh.Load();
        await fresh.Load();
        fresh.Sheet.ShouldNotBeNull();
    }

    /// <summary>Every item, animal, fruit tree and festival decoration has a picture.</summary>
    [Test]
    public void EverythingOnTheFarmHasAPicture()
    {
        Have(services.Catalog.Items.Keys.Select(item => "item_" + item));
        Have(services.Catalog.Animals.Keys.Select(animal => "animal_" + animal));
        services.Catalog.Animals.Keys.ShouldAllBe(animal => art.Region("animal_" + animal).Size.X % 2 == 0);
        Have(services.Catalog.Fruits.Keys.Select(fruit => "tree_" + fruit));
        Have(["fruit_sapling", "tree_fruit", "tree_palm", "coop", "barn", "boat", "driftwood", "bunting", "lantern_post", "banquet_table"]);
    }

    private void Have(IEnumerable<string> names)
        => names.Distinct().Where(name => !art.Has(name)).ShouldBeEmpty();
}
