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

    /// <summary>Tall crops stand two tiles high once grown and every other crop stays one tile, as does any young crop.</summary>
    [Test]
    public void TallCropsStandTwoTilesHigh()
    {
        foreach (string crop in services.Catalog.Crops.Keys)
        {
            foreach (int stage in (ReadOnlySpan<int>)[0, 1])
            {
                art.Region($"crop_{crop}_{stage}").Size.ShouldBe(new Vector2(16, 16));
            }
        }

        foreach (string crop in (ReadOnlySpan<string>)["corn", "wheat", "sunflower", "tomato", "hops", "grape"])
        {
            art.Region($"crop_{crop}_2").Size.ShouldBe(new Vector2(16, 32));
            art.Region($"crop_{crop}_3").Size.ShouldBe(new Vector2(16, 32));
        }

        art.Region("crop_parsnip_3").Size.ShouldBe(new Vector2(16, 16));
    }

    /// <summary>The orchard tree has a look for spring and winter besides its one in leaf.</summary>
    [Test]
    public void OrchardTreesHaveSeasonalLooks()
        => Have(["tree_fruit", "tree_fruit_spring", "tree_fruit_winter"]);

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

    /// <summary>The faces, shades, trim and scattered details the ground layer lays over the tiles exist.</summary>
    [Test]
    public void EveryTerrainDetailExists()
        => Have(["cave_face", "deep_face", "cave_floor2", "cave_floor3", "deep_floor2", "deep_floor3", "wallshade_n", "wallshade_w", "wallbase", "wallcap", "decor_weed0", "decor_weed1", "decor_pebble0", "decor_pebble1",
            .. Enumerable.Range(0, 6).Select(index => "decor_grass" + index), .. Enumerable.Range(0, 4).Select(index => "decor_flower" + index), .. Enumerable.Range(0, 3).Select(index => "decor_dry" + index)]);

    /// <summary>Sand laps over a path as grass, alpine grass and snow do, with a lip for every combination of sides, in two variants, and a corner notch.</summary>
    [Test]
    public void SandHasPathEdges()
        => Have([.. Enumerable.Range(1, 15).SelectMany(sides => Enumerable.Range(0, 2).Select(variant => $"pathedge_sand{sides}_{variant}")), .. Enumerable.Range(0, 4).Select(corner => $"pathedge_sand_notch{corner}")]);

    /// <summary>The cauldron and the bamboo screen keep their one by one and a half tile size when redrawn smaller to make room for a baked contact shadow.</summary>
    [Test]
    public void StandingPropsKeepTheirSize()
    {
        foreach (string name in (ReadOnlySpan<string>)["cauldron", "cauldron_brewing", "bamboo_screen"])
        {
            art.Region(name).Size.ShouldBe(new Vector2(16, 24));
        }
    }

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

    /// <summary>Villagers have portraits, and the old walk sheets and outfit overlays are gone since characters are painted at run time.</summary>
    [Test]
    public void EveryVillagerHasAPortraitAndNoSheet()
    {
        Have(services.Catalog.Villagers.Select(villager => "portrait_" + villager.Id));
        services.Catalog.Villagers.ShouldAllBe(villager => !art.Has("char_" + villager.Id));
        Enumerable.Range(0, 8).ShouldAllBe(look => !art.Has("char_player" + look) && !art.Has("outfit_player" + look) && !art.Has("portrait_player" + look));
    }

    /// <summary>Every villager portrait is a 48 by 48 bust, so the hairstyles added to the portrait painter never change the size.</summary>
    [Test]
    public void EveryVillagerPortraitIsFortyEightSquare()
        => services.Catalog.Villagers.ShouldAllBe(villager => art.Region("portrait_" + villager.Id).Size == new Vector2(48, 48));

    /// <summary>The iron fence is light wrought iron with gaps between its bars in every join, not a dark block.</summary>
    [Test]
    public void TheIronFenceIsLightWithGapsBetweenItsBars()
    {
        Image sheet = art.Sheet.GetImage();
        Have(Enumerable.Range(0, 16).Select(mask => "iron_fence_" + mask).Append("iron_fence"));

        Rect2 run = art.Region("iron_fence_10");
        int light = 0;
        int gaps = 0;

        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                Color pixel = sheet.GetPixel((int)run.Position.X + x, (int)run.Position.Y + y);
                light += pixel.A > 0 && pixel.Luminance > 0.6f ? 1 : 0;
                gaps += y == 8 && pixel.A == 0 ? 1 : 0;
            }
        }

        light.ShouldBeGreaterThan(40);
        gaps.ShouldBeGreaterThan(4);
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
