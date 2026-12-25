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

    /// <summary>Lets the sheet and fonts go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>Every item has an icon.</summary>
    [Test]
    public void EveryItemHasAnIcon()
        => Have(services.Catalog.Items.Keys.Select(item => "item_" + item));

    /// <summary>No two items share a picture, so each can be told from the next in the pack.</summary>
    [Test]
    public void NoTwoItemsShareAnIcon()
    {
        using Image sheet = art.Sheet.GetImage();

        string[][] shared = [.. services.Catalog.Items.Keys
            .Where(item => art.Has("item_" + item))
            .GroupBy(item =>
            {
                using Image icon = sheet.GetRegion((Rect2I)art.Region("item_" + item));

                return Convert.ToBase64String(icon.GetData());
            })
            .Where(group => group.Count() > 1)
            .Select(group => group.ToArray())];

        shared.ShouldBeEmpty(string.Join("; ", shared.Select(group => string.Join(", ", group))));
    }

    /// <summary>A thing that can be restyled has a picture for each of its looks and none the cycle cannot reach.</summary>
    [Test]
    public void EveryLookCanBeReached()
    {
        foreach ((string item, int looks) in services.Catalog.Looks)
        {
            Have(Enumerable.Range(1, looks - 1).Select(look => $"{item}_look{look}"));
            art.Has($"{item}_look{looks}").ShouldBeFalse(item);
        }
    }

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

    /// <summary>Every fire on a map has the frames it flickers through.</summary>
    [Test]
    public void FiresHaveTheirFrames()
        => Have([.. ((string[])["campfire", "torch", "brazier", "fireplace"]).SelectMany(fire => (string[])[fire, fire + "_1", fire + "_2"])]);

    /// <summary>The orchard tree has a look for spring and winter besides its one in leaf.</summary>
    [Test]
    public void OrchardTreesHaveSeasonalLooks()
        => Have(["tree_fruit", "tree_fruit_spring", "tree_fruit_winter"]);

    /// <summary>Ordinary water never sparkles: no frame of it has a near white pixel, a lone bright dot or a small bright cross, so that glints are left to what means something.</summary>
    [Test]
    public void OrdinaryWaterHasNoSparkle()
    {
        Image sheet = art.Sheet.GetImage();

        foreach (string name in (ReadOnlySpan<string>)["water0", "water1", "water_crest0", "water_crest1", "spring_calm"])
        {
            Rect2 region = art.Region(name);
            float Light(int x, int y)
            {
                Color pixel = sheet.GetPixel((int)region.Position.X + ((x + 16) % 16), (int)region.Position.Y + ((y + 16) % 16));
                return (pixel.R + pixel.G + pixel.B) / 3;
            }

            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    Color pixel = sheet.GetPixel((int)region.Position.X + x, (int)region.Position.Y + y);
                    Math.Min(pixel.R, Math.Min(pixel.G, pixel.B)).ShouldBeLessThan(0.65f, $"{name} {x},{y} is near white");

                    float here = Light(x, y);
                    (int X, int Y)[] around = [(-1, -1), (0, -1), (1, -1), (-1, 0), (1, 0), (-1, 1), (0, 1), (1, 1)];
                    around.All(step => here - Light(x + step.X, y + step.Y) > 0.12f).ShouldBeFalse($"{name} {x},{y} is a lone bright dot");
                    (here - Light(x - 1, y - 1) > 0.08f && here - Light(x + 1, y - 1) > 0.08f && here - Light(x - 1, y + 1) > 0.08f && here - Light(x + 1, y + 1) > 0.08f
                        && Light(x - 1, y) - Light(x - 1, y - 1) > 0.08f && Light(x + 1, y) - Light(x + 1, y - 1) > 0.08f && Light(x, y - 1) - Light(x - 1, y - 1) > 0.08f && Light(x, y + 1) - Light(x - 1, y + 1) > 0.08f)
                        .ShouldBeFalse($"{name} {x},{y} is a bright cross");
                }
            }
        }
    }

    /// <summary>Every patch that is autotiled has all four shapes of all four quarters, and neighbouring quarters along a side leave the same ground showing where they meet, so no step shows.</summary>
    [Test]
    public void EveryPatchHasItsQuartersAndTheyJoinUp()
    {
        string[] patches = ["ice0", "ice1", "tilled", "tilled_wet", "crag", "cliff", "cliff1", "cliff2", "cliff3", "cliff4", "bluff",
            .. ((string[])["crag_face", "cliff_face", "bluff_face"]).SelectMany(face => Enumerable.Range(0, 9).Select(cut => cut == 0 ? face : face + cut))];
        Have(patches.SelectMany(patch => ((string[])["first", "second", "outer", "inner"]).SelectMany(piece => Enumerable.Range(0, 4).Select(quarter => $"{patch}_{piece}{quarter}"))));

        Image sheet = art.Sheet.GetImage();

        foreach (string patch in patches)
        {
            Rect2 left = art.Region(patch + "_first0");
            Rect2 right = art.Region(patch + "_second1");

            for (int y = 0; y < 8; y++)
            {
                bool Ground(Rect2 region, int x) => sheet.GetPixel((int)region.Position.X + x, (int)region.Position.Y + y).A < 0.5f;

                Ground(left, 7).ShouldBe(Ground(right, 0), patch);
                Ground(left, 0).ShouldBe(Ground(right, 7), patch);
            }
        }
    }

    /// <summary>Every rock face comes in nine cuts, one for each pair of the three joints at its left and right edges, and the stones at a joint are the same in every cut that has it, so that any two cuts sharing a joint meet without a seam.</summary>
    [Test]
    public void RockFacesMeetAtSharedJoints()
    {
        Image sheet = art.Sheet.GetImage();

        foreach (string face in (ReadOnlySpan<string>)["crag_face", "cliff_face", "bluff_face", "cave_face", "deep_face"])
        {
            string Cut(int left, int right) => (left * 3) + right == 0 ? face : face + ((left * 3) + right);
            Color Pixel(string cut, int x, int y) => sheet.GetPixel((int)art.Region(cut).Position.X + x, (int)art.Region(cut).Position.Y + y);

            for (int joint = 0; joint < 3; joint++)
            {
                for (int other = 1; other < 3; other++)
                {
                    for (int y = 9; y < 16; y++)
                    {
                        Pixel(Cut(other, joint), 15, y).ShouldBe(Pixel(Cut(0, joint), 15, y), $"{face} joint {joint}");
                        Pixel(Cut(joint, other), 0, y).ShouldBe(Pixel(Cut(joint, 0), 0, y), $"{face} joint {joint}");
                    }
                }
            }
        }
    }

    /// <summary>Every wild tree, bush, stone, weed and reed comes in several looks, each the size of the plain picture, so that one can stand for another.</summary>
    [Test]
    public void WildThingsComeInLooksOfOneSize()
    {
        foreach (string sprite in (ReadOnlySpan<string>)["tree_oak", "tree_oak_fall", "tree_oak_winter", "tree_pine", "tree_snow", "tree_fir", "tree_fir_snow", "tree_willow", "tree_willow_fall", "tree_willow_snow", "tree_palm", "bush", "bush_berry", "bush_snow", "weed", "weed_snow", "reeds", "reeds_snow", "rock"])
        {
            IReadOnlyList<string> looks = art.Looks(sprite);
            looks.Count.ShouldBeGreaterThanOrEqualTo(sprite == "rock" ? 8 : 4, sprite);
            looks.ShouldAllBe(look => art.Region(look).Size == art.Region(sprite).Size, sprite);
        }
    }

    /// <summary>Every ground tile and soil exists.</summary>
    [Test]
    public void EveryGroundTileExists()
        => Have(["grass0", "grass1", "grass2", "grass3", "grass_flowers", "snow0", "snow1", "snow2", "snow3", "dirt", "path", "sand", "water0", "water1", "water_crest0", "water_crest1", "stone_floor", "wood_floor",
            "rug", "wall", "cave_floor0", "cave_floor1", "cave_wall", "bridge_v0", "bridge_v3", "bridge_h0", "bridge_h3", "bridge_post_l", "bridge_post_b", "bridge_pier", "bridge_shade", "wood_floor1", "wood_floor3", "stone_floor1", "stone_floor3", "spring_calm", "tilled", "tilled_wet", "ladder_up", "ladder_down", "path_stone", "dune0", "dune1", "dune2", "dune3",
            "snow_path", "ice0", "ice1", "spring0", "spring1",
            "seabed0", "seabed1", "seabed_sand", "chasm", "vent0", "vent1", "bubbles0", "bubbles1", "anchor_line",
            "ash0", "ash1", "crag", "crag_face", "lava0", "lava1", "basalt0", "basalt1", "arena_sand0", "arena_sand1", "arena_wall", "arena_face",
            "heath0", "heath1", "heath_snow0", "heath_snow1", "shingle0", "shingle1", "cliff", "cliff1", "cliff2", "cliff_face", "brine0", "brine1",
            "tuff0", "tuff1", "tuff_wet0", "tuff_wet1", "tuff_snow0", "tuff_snow1", "onsen0", "onsen1", "bluff", "bluff_face", "soak_ripple", "bathhouse", "bamboo"]);

    /// <summary>The faces, shades, trim and scattered details the ground layer lays over the tiles exist.</summary>
    [Test]
    public void EveryTerrainDetailExists()
        => Have(["cave_face", "deep_face", "cave_floor2", "cave_floor3", "deep_floor2", "deep_floor3", "wallbase", "wallcap", "decor_weed0", "decor_weed1", "decor_pebble0", "decor_pebble1",
            .. Enumerable.Range(0, 6).Select(index => "decor_grass" + index), .. Enumerable.Range(0, 4).Select(index => "decor_flower" + index), .. Enumerable.Range(0, 3).Select(index => "decor_dry" + index)]);

    /// <summary>Sand laps over a path as grass, alpine grass and snow do, with a lip for every combination of sides, in two variants, and a corner notch.</summary>
    [Test]
    public void SandHasPathEdges()
        => Have([.. Enumerable.Range(1, 15).SelectMany(sides => Enumerable.Range(0, 2).Select(variant => $"edge_sand{sides}_{variant}")), .. Enumerable.Range(0, 4).Select(corner => $"edge_sand_notch{corner}")]);

    /// <summary>Every kind of ground that can hang over another has its lips and notches, and every wall, rug, paving and room frame has its corner quarters.</summary>
    [Test]
    public void EveryEdgeAndCornerExists()
    {
        string[] kinds = ["stone", "basalt", "brine", "dirt", "mud", "scree", "sand", "dune", "ash", "shingle", "seabed", "tuff", "heath", "alpine", "grass", "heath_snow", "tuff_snow", "snow"];
        string[] cornered = ["cave_wall", "cave_face", "deep_wall", "deep_face", "barrow_wall", "barrow_face", "arena_wall", "arena_face", "rug", "plank_path", "brick_path", "terracotta_tile", "roomframe"];
        Have([.. kinds.SelectMany(kind => Enumerable.Range(1, 15).SelectMany(sides => Enumerable.Range(0, 2).Select(variant => $"edge_{kind}{sides}_{variant}")))]);
        Have([.. kinds.SelectMany(kind => Enumerable.Range(0, 4).Select(corner => $"edge_{kind}_notch{corner}"))]);
        Have([.. cornered.SelectMany(name => ((string[])["first", "second", "outer", "inner"]).SelectMany(piece => Enumerable.Range(0, 4).Select(quarter => $"{name}_{piece}{quarter}")))]);
    }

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

        Have(onMaps.Concat(placeable).Concat(["tree_oak", "tree_pine", "tree_oak_fall", "tree_oak_winter", "tree_snow", "sapling", "stump", "bush", "bush_berry", "rock", "weed", "ore_copper", "ore_iron", "ore_gold", "ore_crystal", "chest", "ladder_down", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone", "lighthouse", "lighthouse_lit"]));
        Have(services.Catalog.Obstacles.Select(obstacle => obstacle.Id == "bridge" ? "bridge_broken" : "obstacle_" + obstacle.Id));
    }

    /// <summary>Every building at every tier exists.</summary>
    [Test]
    public void EveryBuildingExistsAtEveryTier()
        => Have(services.Catalog.Villagers.Select(villager => "house_" + villager.Id).Append("house_player")
            .SelectMany(house => Enumerable.Range(0, 4).Select(tier => services.Generator.House("x", house, tier, default).Sprite))
            .Concat(["well", "tavern", "market_stall", "caravan", "dive_raft", "wreck", "hat_diving_helmet", "wild_angelfish", "wild_bluetang", "wild_seahorse", "wild_turtle"]));

    /// <summary>Houses stand well above their footprints at every built tier, and their doors are painted under the tile the door is used from.</summary>
    [Test]
    public void HousesStandTallWithTheirDoorsUnderTheDoorTile()
    {
        Image sheet = art.Sheet.GetImage();
        HashSet<uint> wood = [.. new[] { "5c3028", "8c4c34", "b07048", "3a2434" }.Select(hex => Color.FromHtml(hex).ToRgba32())];

        foreach (string owner in services.Catalog.Villagers.Select(villager => villager.Id).Append("player"))
        {
            foreach (int tier in Enumerable.Range(1, 3))
            {
                BuildingState house = services.Generator.House("x", "house_" + owner, tier, new Cell(20, 20));
                Rect2 region = art.Region(house.Sprite);
                int eaves = ((int)region.Size.X - (house.Width * 16)) / 2;
                int door = (int)region.Position.X + eaves + ((house.Door.X - house.X) * 16) + 8;
                int row = (int)region.End.Y - 12;

                eaves.ShouldBeInRange(0, 4, house.Sprite);
                (region.Size.Y - (house.Height * 16)).ShouldBeGreaterThanOrEqualTo(32, house.Sprite);
                Enumerable.Range(door - 6, 12).Count(x => wood.Contains(sheet.GetPixel(x, row).ToRgba32())).ShouldBeGreaterThanOrEqualTo(10, house.Sprite);

                if (tier == 3)
                {
                    // Above the ridge only the two chimneys reach, where their smoke rises.
                    ((int[])[19, 82]).ShouldAllBe(x => sheet.GetPixel((int)region.Position.X + x, (int)region.Position.Y + 3).A > 0.9f, house.Sprite);
                }
            }
        }
    }

    /// <summary>The wells, stalls, shrine, gates and hutch stand well above their footprints, so that they read larger than a farmer.</summary>
    [Test]
    public void StructuresStandTallBesideTheFarmer()
    {
        foreach ((string sprite, int footprint, int rise) in (ReadOnlySpan<(string, int, int)>)
            [("well", 2, 16), ("market_stall", 2, 16), ("caravan", 2, 24), ("shrine", 3, 24), ("shrine_lit", 3, 24), ("arena_gate", 3, 32), ("barrow_gate", 3, 24), ("hutch", 3, 24)])
        {
            (art.Region(sprite).Size.Y - (footprint * 16)).ShouldBeGreaterThanOrEqualTo(rise, sprite);
        }
    }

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
        Have(["cursor", "shadow", "bobber", "heart", "fx_slash", "fx_hit", "fx_leaf", "fx_chip", "fx_steam", "fx_parcel", "quest_board", "campfire", "bed", "shelf", "table", "chair", "fireplace", "barrel", "flower_pot", "crate"]);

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
        Art fresh = new(new FileAsset<Texture2D>("res://Assets/Atlas.png"), new FileAsset<Json>("res://Assets/Atlas.json"), new FileAsset<FontFile>("res://Assets/PixelFont.ttf"), new FileAsset<FontFile>("res://Assets/SmallPixelFont.ttf"), new FileAsset<FontFile>("res://Assets/BoldPixelFont.ttf"), new FileAsset<Texture2D>("res://Assets/Title.png"));
        Should.Throw<InvalidOperationException>(() => fresh.Sheet);
        Should.Throw<InvalidOperationException>(() => fresh.Lettering(8));
        Should.Throw<InvalidOperationException>(() => fresh.Lettering(6));
        await fresh.Load();
        await fresh.Load();
        fresh.Sheet.ShouldNotBeNull();
    }

    /// <summary>Both pixel fonts have printable ASCII and accented Latin of their own, and hand the rest to the engine's font.</summary>
    [Test]
    public void ThePixelFontsCoverAsciiAndFallBack()
    {
        art.Lettering(6).ShouldNotBeSameAs(art.Lettering(7));

        foreach (Font font in (Font[])[art.Lettering(6), art.Lettering(8), art.Emphasis])
        {
            FontVariation backed = font.ShouldBeOfType<FontVariation>();
            FontFile own = backed.BaseFont.ShouldBeOfType<FontFile>();
            string latin = "\u2018\u2019\u201c\u201d\u2026ßçÇéñÜÅ←↑→↓";
            Enumerable.Range(' ', '~' - ' ' + 1).Select(code => (char)code).Concat(latin).Where(letter => !own.HasChar(letter)).ShouldBeEmpty(own.GetFontName());
            backed.Fallbacks.ShouldHaveSingleItem().ShouldBe(ThemeDB.FallbackFont);
            backed.HasChar('Ж').ShouldBeTrue("a name may be written in any alphabet the engine's font has");
        }
    }

    /// <summary>At the size the screens use, a pixel of a font is one unit: every width and line is whole.</summary>
    [Test]
    public void ThePixelFontsSitOnWholeUnits()
    {
        Width(art.Lettering(8), "A").ShouldBe(5);
        Width(art.Lettering(8), "Parsnip 12g").ShouldBe(49);
        Width(art.Lettering(6), "A").ShouldBe(4);
        Width(art.Emphasis, "A").ShouldBe(6);
        art.Emphasis.GetHeight(art.LetteringSize).ShouldBe(11);
        art.Lettering(8).GetHeight(art.LetteringSize).ShouldBe(11);
        art.Lettering(6).GetHeight(art.LetteringSize).ShouldBe(9);
    }

    private float Width(Font font, string text)
        => font.GetStringSize(text, HorizontalAlignment.Left, -1, art.LetteringSize).X;

    /// <summary>Every item, animal, fruit tree and festival decoration has a picture.</summary>
    [Test]
    public void EverythingOnTheFarmHasAPicture()
    {
        Have(services.Catalog.Items.Keys.Select(item => "item_" + item));
        Have(services.Catalog.Animals.Keys.Select(animal => "animal_" + animal));
        services.Catalog.Animals.Keys.ShouldAllBe(animal => art.Region("animal_" + animal).Size.X % 2 == 0);

        // Seen head on and from behind, a beast keeps the size of its side view, so that turning does not move it.
        foreach (string beast in services.Catalog.Animals.Keys.Select(animal => "animal_" + animal).Concat(services.Catalog.Pets.Select(pet => "pet_" + pet.Kind)))
        {
            art.Region(beast + "_down").Size.ShouldBe(art.Region(beast).Size, beast);
            art.Region(beast + "_up").Size.ShouldBe(art.Region(beast).Size, beast);
            art.Region(beast + "_sleep").Size.ShouldBe(art.Region(beast).Size, beast);
        }

        services.Catalog.Animals.Keys.ShouldAllBe(animal => art.Region("animal_" + animal + "_graze").Size == art.Region("animal_" + animal).Size);
        Have(["snooze", "recycling_machine"]);
        Have(((string[])["step_spring", "step_summer", "step_fall", "door_wreath"]).SelectMany(set => (string[])[set + "_0", set + "_1"]));
        Have(services.Catalog.Fruits.Keys.Select(fruit => "tree_" + fruit));
        Have(["fruit_sapling", "tree_fruit", "tree_palm", "coop", "barn", "boat", "driftwood", "bunting", "lantern_post", "banquet_table"]);
    }

    /// <summary>Every animal comes in four coats and every pet in five, each with all the poses of the plain one, and its identifier always picks the same.</summary>
    [Test]
    public void BeastsComeInSeveralCoats()
    {
        foreach (string beast in services.Catalog.Animals.Keys.Select(animal => "animal_" + animal).Concat(services.Catalog.Pets.Select(pet => "pet_" + pet.Kind)))
        {
            int count = beast.StartsWith("pet_", StringComparison.Ordinal) ? 5 : 4;
            string[] coats = [.. Enumerable.Range(0, count).Select(id => art.Coat(beast, id))];

            coats.ShouldBe([beast, .. Enumerable.Range(1, count - 1).Select(number => $"{beast}~{number}")]);
            art.Coat(beast, count + 1).ShouldBe(coats[1], beast);

            foreach (string pose in (string[])["", "_down", "_up", "_sleep", "_graze", "_sit", "_down_sit"])
            {
                foreach (string coat in coats.Where(_ => art.Has(beast + pose)))
                {
                    art.Has(coat + pose).ShouldBeTrue(coat + pose);
                    art.Region(coat + pose).Size.ShouldBe(art.Region(beast + pose).Size, coat + pose);
                }
            }
        }
    }

    private void Have(IEnumerable<string> names)
        => names.Distinct().Where(name => !art.Has(name)).ShouldBeEmpty();

    /// <summary>Every fish and insect has a small picture to live in a tank with.</summary>
    [Test]
    public async Task EveryCreatureHasATankPicture()
    {
        IArt art = (await TestScreens.Load()).Art;
        ICatalog catalog = new Catalog();

        catalog.Fish.Where(fish => fish.Id != "old_boot").Select(fish => fish.Id).Concat(catalog.Critters.Select(critter => critter.Id))
            .Where(id => !art.Has("tank_" + id))
            .ShouldBeEmpty();
    }

    /// <summary>Every cooked dish has a small picture to be set out on a picnic blanket with.</summary>
    [Test]
    public async Task EveryDishHasASpreadPicture()
    {
        IArt art = (await TestScreens.Load()).Art;

        new Catalog().Items.Values.Where(item => item.Kind == ItemKind.Food && !art.Has("spread_" + item.Id)).Select(item => item.Id).ShouldBeEmpty();
    }
}
