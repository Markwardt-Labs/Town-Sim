namespace Markwardt.TownSim;

/// <summary>Tests that the foot of every sprite drawn for an object on a map stays within the tiles it takes up.</summary>
internal sealed class ObjectFootprintArtTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();
    private readonly Regex looks = new(@"^(_v\d+|_snow|_snowcap|_\d+|_work\d|_look\d+|_plain|_wall|_paint\d)*$", RegexOptions.Compiled);
    private IArt art = null!;
    private Image sheet = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
    {
        art = (await TestScreens.Load()).Art;
        sheet = art.Sheet.GetImage();
    }

    /// <summary>Lets the sheet go while the engine is still up, which otherwise may crash as it quits.</summary>
    [CleanupAll]
    public void Release()
    {
        sheet = null!;
        art = null!;
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    /// <summary>The foot of an object picture, its bottom 16 rows, stays inside the columns of its footprint and above its bottom edge. What rises above the foot may spread wider.</summary>
    [Test]
    public void ObjectsStayWithinTheirFootprints()
    {
        List<string> problems = Violations();

        foreach (string problem in problems)
        {
            GD.Print("FOOTPRINT " + problem);
        }

        problems.Take(40).ShouldBeEmpty($"{problems.Count} too wide: " + string.Join("; ", problems.Take(40)));
    }

    /// <summary>The crown of every tall tree ends below the top of its picture, so none is sliced off flat.</summary>
    [Test]
    public void TreeTopsAreNotCutOff()
        => AtlasNames()
            .Where(name => name.StartsWith("tree_", StringComparison.Ordinal) && art.Region(name).Size.Y >= 48)
            .Where(name =>
            {
                Rect2I region = (Rect2I)art.Region(name);
                return Enumerable.Range(0, region.Size.X).Any(x => sheet.GetPixel(region.Position.X + x, region.Position.Y).A > 0);
            })
            .ShouldBeEmpty();

    /// <summary>Bushes are pictures two tiles wide, matching the two tiles they stand on.</summary>
    [Test]
    public void BushesFillTwoTiles()
    {
        foreach (string bush in (string[])["bush", "bush_berry", "bush_snow", "bush_tea", "tree_tea"])
        {
            Rect2I region = (Rect2I)art.Region(bush);
            int[] columns = [.. Enumerable.Range(0, region.Size.X).Where(x => Enumerable.Range(0, region.Size.Y).Any(y => sheet.GetPixel(region.Position.X + x, region.Position.Y + y).A > 0.9f))];
            region.Size.X.ShouldBe(32, bush);
            (columns[^1] - columns[0]).ShouldBeGreaterThan(24, bush);
        }
    }

    /// <summary>The broad trees have crowns wider than the tile their trunk stands on.</summary>
    [Test]
    public void TreeCrownsAreFull()
    {
        foreach (string tree in (string[])["tree_oak", "tree_oak_fall", "tree_oak_winter", "tree_willow", "tree_pine", "tree_fir", "tree_fruit", "tree_apple", "tree_palm"])
        {
            Rect2I region = (Rect2I)art.Region(tree);
            int[] columns = [.. Enumerable.Range(0, region.Size.X).Where(x => Enumerable.Range(0, region.Size.Y - 16).Any(y => sheet.GetPixel(region.Position.X + x, region.Position.Y + y).A > 0.9f))];
            (columns[^1] - columns[0]).ShouldBeGreaterThan(30, tree);
        }
    }

    /// <summary>No tree or bush is wide enough to be sliced off flat at a side of its picture.</summary>
    [Test]
    public void TreeSidesAreNotCutOff()
        => AtlasNames()
            .Where(name => name.StartsWith("tree_", StringComparison.Ordinal) || name.StartsWith("bush", StringComparison.Ordinal))
            .Where(name =>
            {
                Rect2I region = (Rect2I)art.Region(name);
                return ((int[])[0, region.Size.X - 1]).Any(x => string.Concat(Enumerable.Range(0, region.Size.Y).Select(y => sheet.GetPixel(region.Position.X + x, region.Position.Y + y).A > 0.9f ? '#' : '.')).Contains("######"));
            })
            .ShouldBeEmpty();

    private List<string> Violations()
    {
        List<string> problems = [];
        IReadOnlyDictionary<string, int> wide = Footprints();

        foreach (string sprite in Sprites(wide))
        {
            Rect2I region = (Rect2I)art.Region(sprite);
            int tiles = wide.GetValueOrDefault(Plain(sprite, wide), 1);
            int left = (region.Size.X - (tiles * 16)) / 2;
            int over = 0;

            for (int y = Math.Max(0, region.Size.Y - 16); y < region.Size.Y; y++)
            {
                for (int x = 0; x < region.Size.X; x++)
                {
                    if (sheet.GetPixel(region.Position.X + x, region.Position.Y + y).A > 0)
                    {
                        over = Math.Max(over, Math.Max(left - x, x - (left + (tiles * 16) - 1)));
                    }
                }
            }

            if (over > 0)
            {
                problems.Add($"{sprite} by {over}");
            }
        }

        return problems;
    }

    private string Plain(string sprite, IReadOnlyDictionary<string, int> wide)
    {
        string name = sprite;

        while (!wide.ContainsKey(name))
        {
            Match found = Regex.Match(name, @"_(v\d+|snow|snowcap|\d+|work\d|look\d+|plain|wall|paint\d)$");

            if (!found.Success)
            {
                return name;
            }

            name = name[..found.Index];
        }

        return name;
    }

    private IEnumerable<string> Sprites(IReadOnlyDictionary<string, int> wide)
    {
        HashSet<string> names = [.. Bases(wide).Distinct()];
        foreach (string name in AtlasNames())
        {
            foreach (string plain in names.Where(plain => name.Length >= plain.Length && name.StartsWith(plain, StringComparison.Ordinal)))
            {
                if (looks.IsMatch(name[plain.Length..]))
                {
                    yield return name;
                    break;
                }
            }
        }
    }

    private IEnumerable<string> AtlasNames()
    {
        using Godot.FileAccess file = Godot.FileAccess.Open("res://Assets/Atlas.json", Godot.FileAccess.ModeFlags.Read);
        return JsonSerializer.Deserialize<Dictionary<string, float[]>>(file.GetAsText())!.Keys;
    }

    private IEnumerable<string> Bases(IReadOnlyDictionary<string, int> wide)
    {
        List<MapState> maps = Maps();

        foreach (MapObject found in maps.SelectMany(map => map.Objects.Values).Where(found => found.Kind != ObjectKind.Obstacle))
        {
            yield return found.Kind switch
            {
                ObjectKind.Forage => "item_" + found.Item,
                ObjectKind.Keepsake => "item_keepsake_" + found.Item,
                ObjectKind.Fixture => "fixture_" + found.Item,
                ObjectKind.GiantCrop => "giant_" + found.Item,
                ObjectKind.TidePool => "tidepool_" + found.Item,
                ObjectKind.Figure => found.Item,
                ObjectKind.FairyRing => "fairy_ring",
                ObjectKind.RainbowEnd => "rainbow_end",
                _ => found.Item,
            };
        }

        foreach (ItemInfo item in services.Catalog.Items.Values.Where(item => item.Kind == ItemKind.Placeable))
        {
            yield return item.Id;
        }

        foreach (string crop in services.Catalog.Crops.Keys)
        {
            yield return "crop_" + crop;
            yield return "giant_" + crop;
        }

        foreach (string fruit in services.Catalog.Fruits.Keys)
        {
            yield return "tree_" + fruit;
        }

        foreach (ObstacleInfo obstacle in services.Catalog.Obstacles)
        {
            yield return obstacle.Id == "bridge" ? "bridge_broken" : "obstacle_" + obstacle.Id;
        }

        foreach (string building in wide.Keys)
        {
            yield return building;
        }

        foreach (string sprite in (string[])["tree_oak", "tree_oak_fall", "tree_oak_winter", "tree_pine", "tree_snow", "tree_fir", "tree_fir_snow", "tree_willow", "tree_willow_fall", "tree_willow_snow", "tree_palm", "tree_fruit", "tree_fruit_spring", "tree_fruit_winter", "fruit_sapling", "sapling", "stump", "bush", "bush_berry", "bush_snow", "bush_tea", "rock", "weed", "weed_snow", "reeds", "reeds_snow", "tall_grass", "tall_grass_summer", "tall_grass_fall", "tall_grass_winter", "kelp", "cactus", "ladder_down", "chest", "dig_spot", "boat_afloat", "merchant_ship", "ship_sloop", "ship_brigantine", "ship_galleon", "ship_icebreaker", "outpost_hut", "outpost_hall", "shrine_lit", "lighthouse_lit", "rainbow_end", "rainbow_end_ruby", "rainbow_end_emerald", "rainbow_end_amethyst", "rainbow_end_topaz", "rainbow_end_bouquet", "lift_balloon", "sky_tree", "root_arch", "ship_wreck"])
        {
            yield return sprite;
        }

        foreach (string kind in (string[])["ore_copper", "ore_iron", "ore_gold", "ore_crystal", "ore_obsidian", "ore_opal", "ore_lodestone", "ore_moonstone"])
        {
            yield return kind;
        }
    }

    private List<MapState> Maps()
    {
        List<MapState> maps = [services.Generator.Settlement(1), services.Generator.Forest(1), services.Generator.River(1), services.Generator.Ruins(1), services.Generator.Dunes(1), services.Generator.Isle(1), services.Generator.Frostpeak(1), services.Generator.Reef(1), services.Generator.Volcano(1), services.Generator.Headland(1), services.Generator.SeaCave(1), services.Generator.Hollow(1), services.Generator.Arena(), services.Generator.TavernRoom(default)];
        maps.AddRange([services.Generator.Coast(1), services.Generator.Highlands(1), services.Generator.Marsh(1), services.Generator.Skyholm(1), services.Generator.Sea(1), services.Generator.Overworld(1), services.Generator.Isles(1), services.Generator.Greenhouse(default), services.Generator.Shelter("home", default)]);
        maps.AddRange(services.Catalog.Islands.Select(island => services.Generator.Island(island, 1)));
        maps.AddRange(Enumerable.Range(1, 6).SelectMany(floor => (MapState[])[services.Generator.Barrow(floor, floor), services.Generator.Vault(floor, floor)]));
        maps.AddRange(Enumerable.Range(1, 12).Select(floor => services.Generator.Mine(floor, floor)));
        maps.AddRange(Enumerable.Range(0, 5).Select(depth => services.Generator.Mine(20 + (depth * 10), 1)));
        maps.AddRange(Enumerable.Range(0, 4).SelectMany(tier => (MapState[])[services.Generator.Interior("home", tier, default), services.Generator.Interior("house_finn", tier, default)]));
        return maps;
    }

    private Dictionary<string, int> Footprints()
    {
        Dictionary<string, int> wide = [];

        foreach (BuildingState building in Maps().SelectMany(map => map.Buildings).Where(building => building.Sprite != "site"))
        {
            wide[building.Sprite] = building.Width;
        }

        foreach (string owner in services.Catalog.Villagers.Select(villager => villager.Id).Append("player"))
        {
            foreach (int tier in Enumerable.Range(0, 4))
            {
                BuildingState house = services.Generator.House("x", "house_" + owner, tier, new Cell(20, 20));
                wide[house.Sprite] = house.Width;
            }
        }

        foreach (ProjectInfo project in services.Catalog.Projects.Where(project => project.Site is not null))
        {
            wide[project.Id] = project.BuildingWidth;
        }

        foreach (string stall in (string[])["market_stall", "market_stall_b", "merchant_cart"])
        {
            wide[stall] = 3;
        }

        foreach (VisitorInfo visitor in services.Catalog.Visitors)
        {
            wide["visitor_" + visitor.Id] = 3;
        }

        foreach (string kind in services.Catalog.Crops.Keys)
        {
            wide["giant_" + kind] = 3;
        }

        wide["fairy_ring"] = 3;
        wide["bush"] = 2;
        wide["bush_berry"] = 2;
        wide["bush_tea"] = 2;
        wide["tree_tea"] = 2;
        wide["shrine_lit"] = wide["shrine"];
        wide["lighthouse_lit"] = wide["lighthouse"];
        wide["outpost_hut"] = 2;
        wide["outpost_hall"] = 3;

        // A moored ship takes its slip, the tile west of it and the two east of it, which its berth holds.
        foreach (string hull in (string[])["sloop", "brigantine", "galleon", "icebreaker"])
        {
            wide["ship_" + hull] = 4;
        }

        foreach (string item in (string[])["bench", "boat", "fireplace", "garden_swing", "hammock", "merchant_ship", "root_arch", "ship_wreck", "war_gong"])
        {
            wide[item] = new MapObject { Kind = ObjectKind.Scenery, Item = item }.Width;
        }

        foreach (string layer in (string[])["garden_swing_frame", "garden_swing_seat", "garden_swing_ropes"])
        {
            wide[layer] = wide["garden_swing"];
        }

        foreach (string layer in (string[])["hammock_posts", "hammock_bed", "hammock_edge"])
        {
            wide[layer] = wide["hammock"];
        }

        wide["boat_afloat"] = wide["boat"];
        wide["quest_board"] = new MapObject { Kind = ObjectKind.Board }.Width;

        foreach (string hoard in (string[])["", "_ruby", "_emerald", "_amethyst", "_topaz", "_bouquet"])
        {
            wide["rainbow_end" + hoard] = new MapObject { Kind = ObjectKind.RainbowEnd }.Width;
        }

        foreach (MapState map in Maps())
        {
            foreach (IGrouping<string, Cell> group in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle).GroupBy(pair => pair.Value.Item, pair => map.CellAt(pair.Key)))
            {
                wide["obstacle_" + group.Key] = Math.Max(wide.GetValueOrDefault("obstacle_" + group.Key), group.Max(cell => cell.X) - group.Min(cell => cell.X) + 1);
            }
        }

        foreach (ObstacleInfo obstacle in services.Catalog.Obstacles.Where(obstacle => !wide.ContainsKey("obstacle_" + obstacle.Id)))
        {
            wide["obstacle_" + obstacle.Id] = 2;
        }

        wide["bridge_broken"] = wide["obstacle_bridge"];
        return wide;
    }
}
