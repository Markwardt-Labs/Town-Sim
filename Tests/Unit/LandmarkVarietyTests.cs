namespace Markwardt.TownSim;

/// <summary>Tests that every wild place has a good few small sights laid in it, made only of what exists and has a picture, drawn true and never walling anything in.</summary>
internal sealed class LandmarkVarietyTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Every area of the overworld and the isles has at least six landmarks and every far island at least three, and nothing else has any.</summary>
    [Test]
    public void EveryAreaHasSeveralLandmarks()
    {
        foreach (RegionInfo region in catalog.Regions)
        {
            catalog.Landmarks.TryGetValue(region.Area, out IReadOnlyList<LandmarkInfo>? landmarks).ShouldBeTrue(region.Area);
            landmarks!.Count.ShouldBeGreaterThanOrEqualTo(6, region.Area);
        }

        foreach (IslandInfo island in catalog.Islands)
        {
            catalog.Landmarks.TryGetValue(island.Id, out IReadOnlyList<LandmarkInfo>? landmarks).ShouldBeTrue(island.Id);
            landmarks!.Count.ShouldBeGreaterThanOrEqualTo(3, island.Id);
        }

        catalog.Landmarks.Keys.Where(area => catalog.Region(area) is null && catalog.Islands.All(island => island.Id != area)).ShouldBeEmpty();
    }

    /// <summary>No two landmarks share a name, since the name is what its tiles are kept under.</summary>
    [Test]
    public void NamesAreUnique()
    {
        List<string> names = [.. catalog.Landmarks.Values.SelectMany(landmarks => landmarks).Select(landmark => landmark.Name)];
        names.Distinct().Count().ShouldBe(names.Count);
        names.ShouldAllBe(name => name.Length > 0 && name == name.ToLowerInvariant() && !name.Contains(' ') && !name.Contains(':'));
    }

    /// <summary>Every layout is a rectangle that uses only dots and legend characters, with no legend character going unused, and every piece is something that exists and has a picture.</summary>
    [Test]
    public void LayoutsAreTrueAndMadeOfWhatExists()
    {
        foreach ((string area, IReadOnlyList<LandmarkInfo> landmarks) in catalog.Landmarks)
        {
            foreach (LandmarkInfo landmark in landmarks)
            {
                string label = $"{area} {landmark.Name}";
                landmark.Count.ShouldBeGreaterThan(0, label);
                landmark.Layout.ShouldNotBeEmpty(label);
                landmark.Layout.Select(row => row.Length).Distinct().Count().ShouldBe(1, label);
                landmark.Layout[0].Length.ShouldBeGreaterThan(0, label);
                landmark.Layout.SelectMany(row => row).Where(letter => letter != '.').ShouldAllBe(letter => landmark.Legend.ContainsKey(letter), label);
                landmark.Legend.Keys.ShouldAllBe(letter => landmark.Layout.Any(row => row.Contains(letter)), label);

                foreach (LandmarkPart part in landmark.Legend.Values)
                {
                    part.Health.ShouldBeGreaterThan(0, label);

                    if (part.Kind == ObjectKind.Forage)
                    {
                        catalog.Items.ContainsKey(part.Item).ShouldBeTrue($"{label} {part.Item}");
                        art.Has("item_" + part.Item).ShouldBeTrue($"{label} {part.Item}");
                    }
                    else
                    {
                        art.Has(part.Item).ShouldBeTrue($"{label} {part.Item}");
                    }

                    if (part.Kind == ObjectKind.Tree)
                    {
                        catalog.Biomes.TryGetValue(area, out BiomeInfo? biome).ShouldBeTrue($"{label} grows no trees");
                        part.Item.ShouldBe(biome!.Tree, label);
                    }
                }
            }
        }
    }

    /// <summary>Whatever is to be gathered, dug or mined in a landmark can be walked to from outside it, going round what no tool takes away.</summary>
    [Test]
    public void NothingInALandmarkIsWalledIn()
    {
        foreach ((string area, IReadOnlyList<LandmarkInfo> landmarks) in catalog.Landmarks)
        {
            foreach (LandmarkInfo landmark in landmarks)
            {
                int width = landmark.Layout[0].Length;
                int height = landmark.Layout.Count;

                bool Open(int x, int y)
                    => x < 0 || y < 0 || x >= width || y >= height || !landmark.Legend.TryGetValue(landmark.Layout[y][x], out LandmarkPart? part) || part.Kind != ObjectKind.Scenery || part.Item == "desert_bones";

                HashSet<(int X, int Y)> reached = [(-1, -1)];
                Queue<(int X, int Y)> queue = new(reached);

                while (queue.TryDequeue(out (int X, int Y) at))
                {
                    foreach ((int x, int y) in ((int, int)[])[(at.X - 1, at.Y), (at.X + 1, at.Y), (at.X, at.Y - 1), (at.X, at.Y + 1)])
                    {
                        if (x >= -1 && y >= -1 && x <= width && y <= height && Open(x, y) && reached.Add((x, y)))
                        {
                            queue.Enqueue((x, y));
                        }
                    }
                }

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (landmark.Legend.TryGetValue(landmark.Layout[y][x], out LandmarkPart? part) && part.Kind is ObjectKind.Forage or ObjectKind.DigSpot or ObjectKind.Ore)
                        {
                            reached.ShouldContain((x, y), $"{area} {landmark.Name} at {x},{y}");
                        }
                    }
                }
            }
        }
    }

    /// <summary>On other seeds than the one the growth tests use, the overworld stands at least four kinds of landmark in each area of open country and one in each of the sea's, each kept as a named place within its area, and every far island stands all of its own.</summary>
    [Test]
    public void LandmarksFindRoomToBeStood()
    {
        MapGenerator generator = new(catalog, new MapStitcher(catalog, new MapGrower(catalog)));

        foreach (int seed in (int[])[1, 12])
        {
            MapState overworld = generator.Overworld(seed);

            foreach ((string area, IReadOnlyList<LandmarkInfo> landmarks) in catalog.Landmarks.Where(pair => catalog.Region(pair.Key) is { Map: "overworld" }))
            {
                List<Cell> stood = [.. landmarks.Where(landmark => overworld.TryPlace(area, landmark.Name + "_0", out Cell _)).Select(landmark => overworld.PlaceOf(area, landmark.Name + "_0"))];
                stood.Count.ShouldBeGreaterThanOrEqualTo(catalog.Growths[area].Sea ? 1 : 4, $"{area} of seed {seed}");
                stood.ShouldAllBe(at => overworld.AreaAt(at) == area, $"{area} of seed {seed}");
            }

            foreach (IslandInfo island in catalog.Islands)
            {
                MapState map = generator.Island(island, seed);

                foreach (LandmarkInfo landmark in catalog.Landmarks[island.Id])
                {
                    map.Places.ContainsKey(landmark.Name + "_0").ShouldBeTrue($"{island.Id} {landmark.Name} of seed {seed}");
                }
            }
        }
    }
}
