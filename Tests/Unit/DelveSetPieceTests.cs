namespace Markwardt.TownSim;

/// <summary>Tests that the floors of the mine, the barrow, the Undervault and the sea cave each carry a few set pieces, drawn true, made of what exists, laid the same way for a seed and never walling anything in.</summary>
internal sealed class DelveSetPieceTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>The set pieces are keyed by a kind of floor that exists, share no name with each other or a landmark, are rectangles using only dots and legend characters, and are made of what exists and has a picture.</summary>
    [Test]
    public void PiecesAreTrueAndMadeOfWhatExists()
    {
        List<LandmarkInfo> all = [.. catalog.SetPieces.Values.SelectMany(pieces => pieces)];
        all.Count.ShouldBeInRange(20, 32);
        List<string> names = [.. all.Select(piece => piece.Name), .. catalog.Landmarks.Values.SelectMany(landmarks => landmarks).Select(landmark => landmark.Name)];
        names.Distinct().Count().ShouldBe(names.Count);

        string[] kinds = ["mine", "barrow", "vault", "seacave"];
        string[] strata = [.. catalog.Depths.Select(depth => depth.Id)];
        string[] themes = ["grotto", "fossil", "infested", "flooded", "clockwork", "crystal"];

        foreach ((string key, IReadOnlyList<LandmarkInfo> pieces) in catalog.SetPieces)
        {
            (kinds.Contains(key) || (key == "mine_deep") || (key.StartsWith("mine_", StringComparison.Ordinal) && (strata.Contains(key[5..]) || themes.Contains(key[5..])))).ShouldBeTrue(key);

            foreach (LandmarkInfo piece in pieces)
            {
                string label = $"{key} {piece.Name}";
                piece.Layout.Select(row => row.Length).Distinct().Count().ShouldBe(1, label);
                piece.Layout.SelectMany(row => row).Where(letter => letter != '.').ShouldAllBe(letter => piece.Legend.ContainsKey(letter), label);
                piece.Legend.Keys.ShouldAllBe(letter => piece.Layout.Any(row => row.Contains(letter)), label);

                foreach (LandmarkPart part in piece.Legend.Values)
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
                }
            }
        }
    }

    /// <summary>Across several seeds, every ordinary floor of each kind carries set pieces, each kept as a named place with its first tile laid.</summary>
    [Test]
    public void FloorsCarrySetPieces()
    {
        MapGenerator generator = Generator();
        Dictionary<string, LandmarkInfo> pieces = catalog.SetPieces.Values.SelectMany(list => list).ToDictionary(piece => piece.Name);

        foreach (MapState map in Floors(generator))
        {
            List<string> stood = Stood(map, pieces);
            stood.Count.ShouldBeGreaterThanOrEqualTo(map.Id.StartsWith("mine", StringComparison.Ordinal) ? 1 : 2, map.Id);

            foreach (string name in stood)
            {
                map.Places.ContainsKey(name + "_0").ShouldBeTrue(map.Id);
            }
        }
    }

    /// <summary>On every floor, each way in can still be walked to from where one arrives, and so can every thing to gather or dig in a set piece.</summary>
    [Test]
    public void NothingIsWalledIn()
    {
        Dictionary<string, LandmarkInfo> pieces = catalog.SetPieces.Values.SelectMany(list => list).ToDictionary(piece => piece.Name);

        foreach (MapState map in Floors(Generator()))
        {
            Ground on = map.GroundAt(map.Places["spawn"]);
            HashSet<Cell> reached = [map.Places["spawn"]];
            Queue<Cell> queue = new(reached);

            while (queue.TryDequeue(out Cell at))
            {
                foreach (Cell next in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
                {
                    if (map.Contains(next) && map.GroundAt(next) == on && !map.IsBlocked(next) && reached.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            foreach (Warp warp in map.Warps)
            {
                reached.ShouldContain(warp.From, map.Id);
            }

            foreach (string name in Stood(map, pieces))
            {
                LandmarkInfo piece = pieces[name];
                Cell middle = map.Places[name + "_0"];
                Cell origin = new(middle.X - (piece.Layout[0].Length / 2), middle.Y - (piece.Layout.Count / 2));

                for (int y = 0; y < piece.Layout.Count; y++)
                {
                    for (int x = 0; x < piece.Layout[0].Length; x++)
                    {
                        if (piece.Legend.TryGetValue(piece.Layout[y][x], out LandmarkPart? part))
                        {
                            Cell cell = new(origin.X + x, origin.Y + y);
                            map.ObjectAt(cell)?.Item.ShouldBe(part.Item, $"{map.Id} {name}");

                            if (part.Kind is ObjectKind.Forage or ObjectKind.DigSpot)
                            {
                                reached.ShouldContain(cell, $"{map.Id} {name} {part.Item}");
                            }
                        }
                    }
                }
            }
        }
    }

    /// <summary>A floor made twice from one seed has the same set pieces in the same places.</summary>
    [Test]
    public void PiecesAreTheSameForASeed()
    {
        MapGenerator generator = Generator();

        foreach ((MapState first, MapState second) in Floors(generator).Zip(Floors(generator)))
        {
            first.Places.Count.ShouldBe(second.Places.Count, first.Id);
            first.Places.ShouldAllBe(pair => second.Places[pair.Key] == pair.Value, first.Id);
            first.Objects.Count.ShouldBe(second.Objects.Count, first.Id);
        }
    }

    /// <summary>The floors where a boss waits stay clear, since its fight needs the room.</summary>
    [Test]
    public void BossFloorsHaveNone()
    {
        MapGenerator generator = Generator();
        Dictionary<string, LandmarkInfo> pieces = catalog.SetPieces.Values.SelectMany(list => list).ToDictionary(piece => piece.Name);

        foreach (BossInfo boss in catalog.Bosses.Where(boss => boss.Place.StartsWith("mine", StringComparison.Ordinal)))
        {
            Stood(generator.Mine(int.Parse(boss.Place[4..]), 3), pieces).ShouldBeEmpty(boss.Place);
        }
    }

    private MapGenerator Generator()
        => new(catalog, new MapStitcher(catalog, new MapGrower(catalog)));

    private List<string> Stood(MapState map, Dictionary<string, LandmarkInfo> pieces)
        => [.. map.Places.Keys.Where(key => key.EndsWith("_0", StringComparison.Ordinal) && pieces.ContainsKey(key[..^2])).Select(key => key[..^2])];

    private IEnumerable<MapState> Floors(MapGenerator generator)
    {
        foreach (int seed in (int[])[1, 5, 23, 99])
        {
            foreach (int floor in (int[])[1, 2, 3, 4, 6, 7, 8, 12, 17, 23, 31, 37, 44])
            {
                yield return generator.Mine(floor, seed + floor);
            }

            foreach (int floor in (int[])[1, 2, 3, 4, 5, 6, 7, 8, 9])
            {
                yield return generator.Barrow(floor, seed + floor);
                yield return generator.Vault(floor, seed + floor);
            }

            yield return generator.SeaCave(seed);
        }
    }
}
