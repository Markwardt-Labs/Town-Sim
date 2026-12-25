namespace Markwardt.TownSim;

/// <summary>Builds the areas of the world.</summary>
internal interface IMapGenerator
{
    /// <summary>Builds the overworld: the settlement and the country round it, one map cut into areas.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Overworld(int seed);

    /// <summary>Builds the isles beyond the coast: Gull Isle and the volcano, one map cut into two areas.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Isles(int seed);

    /// <summary>Builds the settlement where players start.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Settlement(int seed);

    /// <summary>Builds the forest.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Forest(int seed);

    /// <summary>Builds the river.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState River(int seed);

    /// <summary>Builds the ruins.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Ruins(int seed);

    /// <summary>Builds the coast beyond the causeway.</summary>
    /// <param name="seed">The world seed.</param>
    /// <returns>The map.</returns>
    MapState Coast(int seed);

    /// <summary>Lays out the high country above the forest.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Highlands(int seed);

    /// <summary>Lays out the marsh below the forest.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Marsh(int seed);

    /// <summary>Lays out the desert south of the coast.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Dunes(int seed);

    /// <summary>Lays out the tropical island across the water from the coast.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Isle(int seed);

    /// <summary>Lays out the frozen peak above the highlands.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Frostpeak(int seed);

    /// <summary>Lays out the cliff-top headland with its lighthouse, which lies north of the coast.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Headland(int seed);

    /// <summary>Lays out the sea cave in the headland's cliff.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState SeaCave(int seed);

    /// <summary>Lays out the steaming hollow, a sunken bowl of warm rock with bathing pools and a bathhouse, which lies east of the highlands.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Hollow(int seed);

    /// <summary>Lays out Skyholm, four islets adrift above the clouds that updrafts join, with a pier at which the lift balloon waits.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Skyholm(int seed);

    /// <summary>Lays out the reed delta, a village stop in the mouths of a river that a ferry reaches.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Delta(int seed);

    /// <summary>Lays out the northern fjord, a snowbound landing under cliffs that a ferry reaches.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Fjord(int seed);

    /// <summary>Lays out an island across the sea: a coast of its own round a wild interior, a pier on its south shore where the ship ties up, and chests hidden where only the brave go.</summary>
    /// <param name="island">The island.</param>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Island(IslandInfo island, int seed);

    /// <summary>Lays out the open sea between the coast and the far islands: reefs, sandbars with a chest or a wreck, a home port at the south and a dock before every island.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Sea(int seed);

    /// <summary>Raises or washes away the drift isle on the sea: a sandbar of chests and a wreck that lies somewhere different each week.</summary>
    /// <param name="sea">The sea's map.</param>
    /// <param name="center">Where it lies.</param>
    /// <param name="raise">True to raise it, false to wash it away.</param>
    void Drift(MapState sea, Cell center, bool raise);

    /// <summary>Buries chests on an island, each where one can be walked to from the pier and well away from it.</summary>
    /// <param name="map">The island's map.</param>
    /// <param name="count">How many to bury.</param>
    /// <param name="seed">What decides where.</param>
    void Bury(MapState map, int count, int seed);

    /// <summary>Lays out the sunken reef that lies off Gull Isle.</summary>
    /// <param name="seed">The world's seed.</param>
    /// <returns>The map.</returns>
    MapState Reef(int seed);

    /// <summary>Lays out the volcano that rises east of Gull Isle.</summary>
    /// <param name="seed">The seed of what lies about.</param>
    /// <returns>The map.</returns>
    MapState Volcano(int seed);

    /// <summary>Clears away what scenery that never goes has walled in a tile, so that all that lies there can be reached.</summary>
    /// <param name="map">The map, new or from a save.</param>
    void Unwall(MapState map);

    /// <summary>Lays out the warden's arena, whose gate stands in the forest.</summary>
    /// <returns>The map.</returns>
    MapState Arena();

    /// <summary>Lays out the tavern's dining room, with its stove, counter and tables.</summary>
    /// <param name="outside">Where its door leads.</param>
    /// <returns>The map.</returns>
    MapState TavernRoom(Cell outside);

    /// <summary>Builds one floor of the mine.</summary>
    /// <param name="floor">The depth, from 1.</param>
    /// <param name="seed">The seed of this visit.</param>
    /// <returns>The map.</returns>
    MapState Mine(int floor, int seed);

    /// <summary>Builds one floor of the Sunken Barrow: rooms and passages, with the king's hall on the tenth.</summary>
    /// <param name="floor">The depth, from 1 to 10.</param>
    /// <param name="seed">The seed of this visit.</param>
    /// <returns>The map.</returns>
    MapState Barrow(int floor, int seed);

    /// <summary>Builds one floor of the Undervault: a great chamber with rooms about it, each floor with its old machine, and the heart of the works on the tenth.</summary>
    /// <param name="floor">The depth, from 1.</param>
    /// <param name="seed">The seed for this floor and day.</param>
    /// <returns>The map.</returns>
    MapState Vault(int floor, int seed);

    /// <summary>Builds the inside of a house.</summary>
    /// <param name="id">The map identifier.</param>
    /// <param name="tier">How grand it is, from 0 to 3.</param>
    /// <param name="outside">Where its door leads.</param>
    /// <returns>The map.</returns>
    MapState Interior(string id, int tier, Cell outside);

    /// <summary>Furnishes a villager's home with their own pieces along the back and side walls, as many as it has room for. What is already there is left as it was, and no piece stands in the way from the door to the middle of the room.</summary>
    /// <param name="room">The home.</param>
    /// <param name="pieces">What furnishes it, the most telling first.</param>
    /// <param name="free">Whether nobody stands on a tile.</param>
    void Furnish(MapState room, IReadOnlyList<string> pieces, Func<Cell, bool> free);

    /// <summary>Lays out the inside of the greenhouse.</summary>
    /// <param name="outside">Where its door leads.</param>
    /// <returns>The map.</returns>
    MapState Greenhouse(Cell outside);

    /// <summary>Lays out the inside of the coop or the barn, where the animals shelter.</summary>
    /// <param name="id">"coop" or "barn".</param>
    /// <param name="outside">Where its door leads.</param>
    /// <returns>The map.</returns>
    MapState Shelter(string id, Cell outside);

    /// <summary>Gets the footprint of a house, standing on its door tile.</summary>
    /// <param name="id">The building identifier.</param>
    /// <param name="sprite">The sprite without the tier.</param>
    /// <param name="tier">How grand it is.</param>
    /// <param name="door">The door tile.</param>
    /// <returns>The building.</returns>
    BuildingState House(string id, string sprite, int tier, Cell door);

    /// <summary>Gets the door tile of a house in the settlement.</summary>
    /// <param name="owner">"player" or a villager.</param>
    /// <returns>The tile.</returns>
    Cell DoorOf(string owner);

    /// <summary>Gets the door tile of a house in the settlement, which is where the owner's home was put up if a player chose the place.</summary>
    /// <param name="world">The facts of the world, which say where homes were put.</param>
    /// <param name="owner">"player" or a villager.</param>
    /// <returns>The tile.</returns>
    Cell DoorOf(WorldFacts world, string owner);
}

/// <inheritdoc />
internal sealed partial class MapGenerator(ICatalog catalog, IMapStitcher stitcher) : IMapGenerator
{
    private readonly Dictionary<string, Cell> doors = new Dictionary<string, Cell>
    {
        ["player"] = new(22, 16),
        ["rowan"] = new(40, 18),
        ["marigold"] = new(12, 20),
        ["bram"] = new(42, 9),
        ["sable"] = new(52, 9),
        ["finn"] = new(10, 9),
        ["elowen"] = new(19, 9),
        ["juniper"] = new(52, 19),
        ["cassius"] = new(55, 34),
        ["hazel"] = new(59, 15),
        ["tamsin"] = new(27, 9),
        ["wren"] = new(4, 18),
        ["orrin"] = new(53, 28),
        ["samira"] = new(47, 14),
        ["ione"] = new(36, 9),
        ["lark"] = new(27, 45),
        ["odile"] = new(18, 45),
        ["teasel"] = new(9, 45),
        ["halvard"] = new(58, 9),
        ["yarrow"] = new(4, 9),
        ["pell"] = new(28, 16),
        ["mags"] = new(1, 49),
        ["tobias"] = new(11, 49),
        ["isolde"] = new(21, 49),
        ["brindle"] = new(-4, 6),
        ["fenna"] = new(-4, 28),
        ["ottoline"] = new(-4, 37),
        ["soot"] = new(65, 11),
        ["varga"] = new(65, 32),
        ["pyra"] = new(47, 50),
        ["brisa"] = new(0, -2),
        ["ivar"] = new(47, -2),
        ["hilde"] = new(16, -9),
        ["ansel"] = new(53, 49),
        ["linden"] = new(60, 49),
        ["dace"] = new(66, 16),
        ["rue"] = new(66, 21),
    }.Concat(catalog.TownDoors.Select(door => KeyValuePair.Create(door.Key, new Cell(door.Value.X, door.Value.Y)))).ToDictionary();

    /// <inheritdoc />
    public Cell DoorOf(string owner)
        => catalog.Spot("settlement", doors[owner].X, doors[owner].Y);

    /// <inheritdoc />
    public Cell DoorOf(WorldFacts world, string owner)
        => world.Homes.TryGetValue(owner, out Cell door) ? door : DoorOf(owner);

    /// <inheritdoc />
    public BuildingState House(string id, string sprite, int tier, Cell door)
    {
        (int width, int height) = tier switch
        {
            0 => (3, 2),
            1 => (4, 3),
            2 => (5, 3),
            _ => (6, 4),
        };

        return new BuildingState { Id = id, Sprite = $"{sprite}_{tier}", X = door.X - (width / 2), Y = door.Y - height + 1, Width = width, Height = height };
    }

    /// <inheritdoc />
    public MapState Overworld(int seed)
    {
        MapState map = stitcher.Stitch("overworld", [Settlement(seed), Forest(seed), River(seed), Ruins(seed), Coast(seed), Highlands(seed), Marsh(seed), Dunes(seed), Frostpeak(seed), Headland(seed), Hollow(seed)], seed);
        map.WindRoads(seed);
        return Clumped(Winding(Strewn(Weathered(Hemmed(Broadened(Spaced(Drained(Ragged(Raised(map, seed), seed)), seed)), seed), seed), seed), seed), seed);
    }

    /// <inheritdoc />
    public MapState Isles(int seed)
    {
        MapState map = stitcher.Stitch("isles", [Isle(seed), Volcano(seed)], seed);
        map.WindRoads(seed);
        return Weathered(Broadened(Spaced(Drained(map), seed)), seed);
    }

    // The offsets of the tiles within a little over three of one, which is the ground looked over to tell the shape of a mountain's edge there.
    private readonly (int X, int Y)[] disc = [.. Enumerable.Range(-3, 7).SelectMany(y => Enumerable.Range(-3, 7).Where(x => (x * x) + (y * y) <= 11).Select(x => (x, y)))];

    private MapState Drained(MapState map)
    {
        map.DrainPuddles();
        // Rock left round a drained pool can stand out from its mountain as a speck.
        map.TrimSmallRock();
        map.PaveStrayDecks();
        return map;
    }

    /// <inheritdoc />
    public MapState Settlement(int seed)
    {
        Random random = new(seed);
        MapState map = Blank("settlement", 64, 48, Ground.Grass);

        // The land first, then the water on it, then what people have trodden and tilled.
        Ridge(map, seed);
        Waters(map);
        Field(map);
        Ways(map);

        map.Buildings.Add(House("home", "house_player", 0, doors["player"]));

        Put(map, new Cell(25, 18), ObjectKind.Placed, "campfire");
        Put(map, new Cell(20, 18), ObjectKind.Placed, "workbench");
        Put(map, new Cell(35, 21), ObjectKind.Board, "quest_board");

        foreach ((string owner, Cell door) in doors)
        {
            map.Places["door_" + owner] = new Cell(door.X, door.Y + 1);
            map.Places["work_" + owner] = new Cell(door.X + 3, door.Y + 1);
        }

        map.Places["home"] = new Cell(22, 17);
        map.Places["post"] = new Cell(18, 17);
        map.Places["plaza"] = new Cell(32, 25);
        map.Places["board"] = new Cell(35, 22);
        map.Places["well"] = new Cell(28, 28);
        map.Places["pond"] = new Cell(41, 37);
        map.Places["farm"] = new Cell(29, 34);
        map.Places["market"] = new Cell(36, 27);
        map.Places["tavern"] = new Cell(44, 33);
        map.Places["forest_edge"] = new Cell(4, 24);
        map.Places["mine_entrance"] = new Cell(32, 4);
        map.Places["river_path"] = new Cell(32, 43);
        map.Places["ruins_gate"] = new Cell(59, 24);
        map.Places["ranch"] = new Cell(53, 42);

        // The workshop and the great works built from it, each with the rows below it that a tree's crown would reach up from.
        (int Left, int Top, int Right, int Bottom)[] works = [(56, 17, 62, 24), (33, 4, 37, 9), (41, 33, 46, 39), (45, 35, 49, 41), (2, 42, 5, 46), (41, 24, 45, 30), (58, 28, 61, 34), (34, 28, 37, 34)];

        // Clear ground is kept for the farm, the paths, every house plot and the shared projects.
        bool Reserved(Cell cell)
            => map.GroundAt(cell) != Ground.Grass
                || works.Any(site => cell.X >= site.Left && cell.X <= site.Right && cell.Y >= site.Top && cell.Y <= site.Bottom)
                || doors.Values.Any(door => cell.X >= door.X - 4 && cell.X <= door.X + 4 && cell.Y >= door.Y - 4 && cell.Y <= door.Y + 2)
                || (cell.X is >= 17 and <= 27 && cell.Y is >= 17 and <= 22)
                || (cell.X is >= 38 and <= 47 && cell.Y is >= 26 and <= 34)
                || (cell.X is >= 24 and <= 38 && cell.Y is >= 18 and <= 30)
                || (cell.X is <= 3 or >= 60 && cell.Y is >= 21 and <= 26)
                || (cell.X is >= 29 and <= 34 && cell.Y is <= 4 or >= 43)
                || (cell.X is >= 49 and <= 62 && cell.Y is >= 38 and <= 46);

        // The greenhouse and stable may be built over wild growth, but never over the treeline.
        Treeline(map, seed, cell => Reserved(cell) || (cell.X <= 9 && cell.Y is >= 27 and <= 41));
        Exit(map, [new(31, 0), new(32, 0)], "mine", new Cell(15, 20), [new(31, 1), new(32, 1)], "rockslide");
        Exit(map, [new(0, 23), new(0, 24)], "forest", new Cell(45, 20), [new(1, 23), new(1, 24)], "log");
        Exit(map, [new(31, 47), new(32, 47)], "river", new Cell(23, 2), [new(31, 46), new(32, 46)], "bridge");
        Exit(map, [new(63, 23), new(63, 24)], "ruins", new Cell(3, 16), [new(62, 23), new(62, 24)], "bramble");

        // Trees stand in groves with glades between them, and only a few on their own.
        List<Cell> groves = Groves(map, random, 16, Reserved);
        // Crowns reach up over the rows behind them, so none stand where they would hide the water or the rock of the ridge.
        bool Treeless(Cell cell) => Reserved(cell) || Beside(map, cell, Ground.Water, 2) || Shades(map, cell, Ground.Cliff);
        bool Open(Cell cell) => Treeless(cell) || groves.All(grove => Math.Abs(grove.X - cell.X) + Math.Abs(grove.Y - cell.Y) > 4);
        MapObject Tree() => new() { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 };
        MapObject Rock() => new() { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        MapObject Weed() => new() { Kind = ObjectKind.Weed, Item = "weed", Health = 1 };
        Scatter(map, random, 150, Open, Tree);
        Scatter(map, random, 40, Treeless, Tree);
        // Fallen stone lies along the foot of the ridge.
        Scatter(map, random, 40, cell => Reserved(cell) || !Beside(map, cell, Ground.Cliff, 2), Rock);
        Scatter(map, random, 40, Reserved, Rock);
        Scatter(map, random, 130, Reserved, Weed);
        // A bush is two rows tall and two columns wide, and would hang over the rock of the ridge right below it.
        Scatter(map, random, 14, cell => Reserved(cell) || Beside(map, cell, Ground.Cliff, 1), () => new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 });
        Scatter(map, random, 18, cell => map.GroundAt(cell) != Ground.Grass || !Beside(map, cell, Ground.Water, 1), () => new MapObject { Kind = ObjectKind.Weed, Item = "reeds", Health = 1 });
        // The plot to be farmed starts out grown over.
        Scatter(map, random, 40, cell => map.GroundAt(cell) != Ground.Dirt, Weed);
        Scatter(map, random, 14, cell => map.GroundAt(cell) != Ground.Dirt, Rock);
        Flowers(map, random);
        // Much of the home ground is spoken for, so far more patches are tried here than take.
        Meadows(map, seed, 48, Reserved);
        Seal(map);
        return map;
    }

    /// <inheritdoc />
    public MapState Forest(int seed)
    {
        Random random = new(seed + 1);
        MapState map = Blank("forest", 48, 40, Ground.Grass);
        Fill(map, 18, 19, 30, 2, Ground.Path);
        Fill(map, 24, 0, 2, 19, Ground.Path);
        Fill(map, 10, 19, 8, 2, Ground.Path);
        Fill(map, 10, 10, 2, 11, Ground.Path);
        Fill(map, 34, 21, 2, 19, Ground.Path);
        Pool(map, 12, 28, 6, 4);
        Border(map, Wall(map));
        Exit(map, [new(47, 19), new(47, 20)], "settlement", new Cell(2, 23), [], null);
        Exit(map, [new(24, 0), new(25, 0)], "highlands", new Cell(21, 31), [new(24, 1), new(25, 1)], "rockfall");
        Exit(map, [new(34, 39), new(35, 39)], "marsh", new Cell(21, 2), [new(34, 38), new(35, 38)], "boardwalk");
        map.Buildings.Add(new BuildingState { Id = "shrine", Sprite = "shrine", X = 9, Y = 7, Width = 4, Height = 3 });
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Grass || (cell.X > 40 && cell.Y is >= 17 and <= 22) || (cell.X is >= 7 and <= 14 && cell.Y is >= 5 and <= 11);
        Scatter(map, random, 330, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 90, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 25, Reserved, () => new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 });
        Scatter(map, random, 15, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        map.Places["spawn"] = new Cell(24, 20);
        map.Places["grove"] = new Cell(10, 10);
        Flowers(map, random);

        // The arena's gate stands above the road. Laid after the scatter, which it moves nothing of.
        map.Buildings.Add(new BuildingState { Id = "arena_gate", Sprite = "arena_gate", X = 39, Y = 15, Width = 5, Height = 3 });

        foreach (Cell cell in from y in Enumerable.Range(15, 4) from x in Enumerable.Range(39, 5) select new Cell(x, y))
        {
            map.Remove(cell);
        }

        Fill(map, 40, 18, 3, 1, Ground.Path);
        VaultGate(map);
        Meadows(map, seed, 16, cell => Reserved(cell) || (cell.X is >= 36 and <= 44 && cell.Y is >= 3 and <= 11));
        return map;
    }

    // The brass hatch of the Undervault, at the end of its own track off the north road, sealed until a tinker works it loose.
    private void VaultGate(MapState map)
    {
        foreach (Cell cell in from y in Enumerable.Range(3, 8) from x in Enumerable.Range(36, 9) select new Cell(x, y))
        {
            map.Remove(cell);
        }

        foreach (Cell cell in from y in Enumerable.Range(9, 2) from x in Enumerable.Range(26, 16) select new Cell(x, y))
        {
            map.Remove(cell);
        }

        Fill(map, 26, 9, 16, 2, Ground.Path);
        Fill(map, 39, 8, 3, 1, Ground.Path);
        map.Buildings.Add(new BuildingState { Id = "vault_gate", Sprite = "vault_gate", X = 38, Y = 5, Width = 5, Height = 3 });

        for (int column = 39; column <= 41; column++)
        {
            map.Objects[map.Index(new Cell(column, 8))] = new MapObject { Kind = ObjectKind.Obstacle, Item = "vaultdoor", Health = column == 40 ? 1 : 0 };
        }
    }

    /// <inheritdoc />
    public MapState River(int seed)
    {
        Random random = new(seed + 2);
        MapState map = Blank("river", 48, 32, Ground.Grass);
        Fill(map, 0, 11, 48, 2, Ground.Sand);
        Fill(map, 0, 13, 48, 7, Ground.Water);
        Fill(map, 0, 20, 48, 2, Ground.Sand);
        Meander(map, seed);
        Fill(map, 23, 0, 2, 12, Ground.Path);
        Fill(map, 23, 11, 2, 11, Ground.Bridge);
        Pool(map, 38, 26, 5, 3);
        Border(map, Wall(map));
        Exit(map, [new(23, 0), new(24, 0)], "settlement", new Cell(31, 45), [], null);
        Exit(map, [new(47, 10), new(47, 11)], "coast", new Cell(2, 15), [new(46, 10), new(46, 11)], "causeway");
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Grass || (cell.X is >= 21 and <= 26) || (cell.X >= 43 && cell.Y is >= 8 and <= 12);
        Scatter(map, random, 80, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 60, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 20, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        map.Places["spawn"] = new Cell(24, 26);
        map.Places["dock"] = new Cell(18, 11);
        Flowers(map, random);
        Meadows(map, seed, 8, Reserved);
        return map;
    }

    // The river's banks wander a tile or two, each on its own, and run true only by the dock and the bridge.
    private void Meander(MapState map, int seed)
    {
        Random bend = new(seed + 31);
        int north = 0;
        int south = 0;

        for (int column = 0; column < map.Width; column++)
        {
            if (column is >= 16 and <= 28)
            {
                (north, south) = (0, 0);
            }
            else if (column % 3 == 0)
            {
                north = Math.Clamp(north + bend.Next(-1, 2), -1, 2);
                south = Math.Clamp(south + bend.Next(-1, 2), -2, 1);
            }

            for (int row = 10; row <= 23; row++)
            {
                Ground ground = row < 11 + north || row > 21 + south ? Ground.Grass
                    : row < 13 + north || row > 19 + south ? Ground.Sand
                    : Ground.Water;
                map.SetGround(new Cell(column, row), ground);
            }
        }
    }

    /// <inheritdoc />
    public MapState Ruins(int seed)
    {
        Random random = new(seed + 3);
        MapState map = Blank("ruins", 40, 32, Ground.Grass);
        Fill(map, 0, 15, 20, 2, Ground.Path);
        Fill(map, 20, 6, 17, 20, Ground.Stone);
        Crumble(map, 20, 6, 17, 20);
        Pool(map, 12, 25, 5, 3);
        Border(map, Wall(map));
        Exit(map, [new(0, 15), new(0, 16)], "settlement", new Cell(61, 23), [], null);
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Grass || (cell.X < 8 && cell.Y is >= 13 and <= 18);
        Scatter(map, random, 70, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 50, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 18, cell => map.GroundAt(cell) != Ground.Stone, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 10, cell => map.GroundAt(cell) != Ground.Stone, () => new MapObject { Kind = ObjectKind.Ore, Item = random.Next(2) == 0 ? "ore_gold" : "ore_crystal", Health = 5 });
        Put(map, new Cell(35, 8), ObjectKind.Treasure, "chest");
        Put(map, new Cell(35, 23), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(10, 16);
        map.Places["boss"] = new Cell(30, 15);
        Meadows(map, seed, 6, Reserved);
        return map;
    }

    // An old floor has broken up round its edges: here the grass has eaten into it, there a flag or two lies out in the turf. The way in off the path is left whole, and no dice are thrown, so that all else lies as it would have.
    private void Crumble(MapState map, int left, int top, int width, int height)
    {
        int right = left + width - 1;
        int bottom = top + height - 1;

        for (int y = top; y <= bottom; y++)
        {
            Wear(new Cell(left, y), -1, 0, y / 2);
            Wear(new Cell(right, y), 1, 0, (y / 2) + 7);
        }

        for (int x = left + 1; x < right; x++)
        {
            Wear(new Cell(x, top), 0, -1, (x / 2) + 13);
            Wear(new Cell(x, bottom), 0, 1, (x / 2) + 23);
        }

        void Wear(Cell edge, int outX, int outY, int stretch)
        {
            Cell beyond = new(edge.X + outX, edge.Y + outY);

            if (map.GroundAt(beyond) == Ground.Path)
            {
                return;
            }

            switch ((((stretch * 374761393) ^ (width * 668265263)) & 0x7fffffff) % 3)
            {
                case 0:
                    map.SetGround(beyond, Ground.Stone);
                    break;
                case 1:
                    map.SetGround(edge, Ground.Grass);
                    break;
            }
        }
    }

    /// <inheritdoc />
    public MapState Coast(int seed)
    {
        Random random = new(seed + 4);
        MapState map = Blank("coast", 48, 32, Ground.Sand);
        Fill(map, 0, 0, 11, 22, Ground.Grass);
        Fill(map, 0, 22, 48, 10, Ground.Water);
        Fill(map, 34, 0, 14, 32, Ground.Water);
        Fill(map, 0, 15, 14, 2, Ground.Path);
        Fill(map, 20, 22, 2, 5, Ground.Bridge);
        // The old caravan road runs south across the shallows to the desert.
        Fill(map, 6, 17, 2, 15, Ground.Path);
        // A track climbs north from the shore road to the headland, past a stair the sea has washed out.
        Fill(map, 14, 15, 8, 2, Ground.Path);
        Fill(map, 20, 0, 2, 15, Ground.Path);
        // The landing runs out past the old jetty to where the sailboat lies.
        Fill(map, 20, 27, 2, 2, Ground.Bridge);
        Border(map, Wall(map));
        Exit(map, [new(0, 15), new(0, 16)], "river", new Cell(45, 10), [], null);
        Exit(map, [new(6, 31), new(7, 31)], "dunes", new Cell(21, 2), [new(6, 30), new(7, 30)], "dunegate");
        Exit(map, [new(20, 28), new(21, 28)], "isle", new Cell(23, 2), [new(20, 27), new(21, 27)], "skiff");
        Exit(map, [new(20, 0), new(21, 0)], "headland", new Cell(20, 33), [new(20, 1), new(21, 1)], "seastair");
        Put(map, new Cell(17, 20), ObjectKind.Scenery, "boat");

        // Each hull on its slip is two beach tiles of one obstacle.
        foreach (IslandInfo island in catalog.Islands)
        {
            map.Objects[map.Index(island.Slip)] = new MapObject { Kind = ObjectKind.Obstacle, Item = island.Hull, Health = 1 };
            map.Objects[map.Index(new Cell(island.Slip.X + 1, island.Slip.Y))] = new MapObject { Kind = ObjectKind.Obstacle, Item = island.Hull, Health = 0 };
        }

        Put(map, new Cell(29, 7), ObjectKind.Scenery, "driftwood");
        Put(map, new Cell(13, 19), ObjectKind.Scenery, "driftwood");
        bool Reserved(Cell cell) => map.GroundAt(cell) is not (Ground.Sand or Ground.Grass) || (cell.X < 8 && cell.Y is >= 13 and <= 18) || (cell.X is >= 19 and <= 22 && cell.Y >= 17) || (cell.X is >= 9 and <= 34 && cell.Y >= 18);
        Scatter(map, random, 34, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 18, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 30, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        string[] tide = ["shell", "coral", "seaweed", "coconut"];
        Scatter(map, random, 9, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = tide[random.Next(tide.Length)], Health = 1 });
        Scatter(map, random, 2, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        map.Places["spawn"] = new Cell(3, 16);
        return map;
    }

    /// <inheritdoc />
    public MapState Highlands(int seed)
    {
        Random random = new(seed + 5);
        MapState map = Blank("highlands", 44, 34, Ground.Alpine);

        // Slopes of loose rock lie across the thin grass.
        for (int patch = 0; patch < 14; patch++)
        {
            Fill(map, random.Next(2, 38), random.Next(2, 28), random.Next(2, 6), random.Next(1, 4), Ground.Scree);
        }

        Pool(map, 11, 9, 7, 4);
        Fill(map, 21, 10, 2, 24, Ground.Path);
        Fill(map, 23, 10, 11, 2, Ground.Path);
        Fill(map, 19, 9, 2, 3, Ground.Path);
        Fill(map, 21, 0, 2, 10, Ground.Path);
        Border(map, Wall(map));
        Exit(map, [new(21, 33), new(22, 33)], "forest", new Cell(24, 2), [], null);
        Exit(map, [new(21, 0), new(22, 0)], "frostpeak", new Cell(21, 31), [new(21, 1), new(22, 1)], "icefall");
        Fill(map, 23, 20, 21, 2, Ground.Path);
        Exit(map, [new(43, 20), new(43, 21)], "hollow", new Cell(2, 14), [new(42, 20), new(42, 21)], "hollowfall");
        map.Buildings.Add(new BuildingState { Id = "hot_spring", Sprite = "hot_spring", X = 30, Y = 7, Width = 4, Height = 3 });
        bool Reserved(Cell cell) => map.GroundAt(cell) is not (Ground.Alpine or Ground.Scree) || (cell.X is >= 19 and <= 24 && cell.Y >= 26) || (cell.X is >= 28 and <= 35 && cell.Y is >= 5 and <= 11);
        Scatter(map, random, 110, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 60, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 16, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = random.Next(3) == 0 ? "ore_gold" : "ore_iron", Health = 4 });
        Scatter(map, random, 40, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = random.Next(2) == 0 ? "edelweiss" : "mint_herb", Health = 1 });
        Put(map, new Cell(39, 3), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(21, 30);
        return map;
    }

    /// <inheritdoc />
    public MapState Marsh(int seed)
    {
        Random random = new(seed + 6);
        MapState map = Blank("marsh", 44, 34, Ground.Mud);

        // Tussocks of grass stand out of the mud.
        for (int patch = 0; patch < 22; patch++)
        {
            Fill(map, random.Next(2, 37), random.Next(2, 29), random.Next(2, 6), random.Next(2, 4), Ground.Grass);
        }

        Pool(map, 8, 9, 6, 4);
        Pool(map, 34, 12, 5, 5);
        Pool(map, 14, 26, 8, 4);
        Pool(map, 29, 27, 4, 3);
        Pool(map, 38, 23, 3, 2);
        Fill(map, 21, 0, 2, 18, Ground.Path);
        Fill(map, 6, 17, 32, 2, Ground.Bridge);
        Fill(map, 32, 17, 2, 9, Ground.Bridge);
        Border(map, Wall(map));
        Exit(map, [new(21, 0), new(22, 0)], "forest", new Cell(34, 37), [], null);
        bool Reserved(Cell cell) => map.GroundAt(cell) is not (Ground.Mud or Ground.Grass) || (cell.X is >= 19 and <= 24 && cell.Y <= 6);
        Scatter(map, random, 55, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 70, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "reeds", Health = 1 });
        Scatter(map, random, 40, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        string[] finds = ["cattail", "lotus", "bog_myrtle"];
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[random.Next(finds.Length)], Health = 1 });
        Scatter(map, random, 2, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(40, 30), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(21, 3);
        return map;
    }

    /// <inheritdoc />
    public MapState Dunes(int seed)
    {
        Random random = new(seed + 7);
        MapState map = Blank("dunes", 44, 34, Ground.Dune);
        Oval(map, 11, 20, 8, 6, Ground.Grass);
        Pool(map, 11, 20, 5, 3);

        // The buried road, which nothing grows or stands on, leads to the far corner.
        Fill(map, 21, 0, 2, 30, Ground.Path);
        Fill(map, 23, 8, 14, 2, Ground.Path);
        Fill(map, 34, 7, 3, 1, Ground.Path);
        Fill(map, 23, 28, 16, 2, Ground.Path);
        Border(map, Wall(map));
        Exit(map, [new(21, 0), new(22, 0)], "coast", new Cell(6, 29), [], null);
        // Where the caravan master's stall goes up once she lives in the valley; nothing is scattered this close to the road.
        map.Places["stall"] = new Cell(25, 6);

        // The way down into the barrow, sealed behind a slab one of whose tiles draws it.
        map.Buildings.Add(new BuildingState { Id = "barrow", Sprite = "barrow_gate", X = 33, Y = 3, Width = 5, Height = 3 });

        for (int column = 34; column <= 36; column++)
        {
            map.Objects[map.Index(new Cell(column, 6))] = new MapObject { Kind = ObjectKind.Obstacle, Item = "barrowdoor", Health = column == 35 ? 1 : 0 };
        }

        bool Bank(Cell cell) => cell.Y == 20 && cell.X is >= 17 and <= 20;
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Dune || Bank(cell) || (cell.X is >= 19 and <= 30 && cell.Y <= 11) || (cell.X is >= 31 and <= 39 && cell.Y <= 9);
        Scatter(map, random, 18, cell => map.GroundAt(cell) != Ground.Grass || Bank(cell), () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 45, Reserved, () => new MapObject { Kind = ObjectKind.Scenery, Item = "cactus", Health = 1 });
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Scenery, Item = "desert_bones", Health = 1 });
        Scatter(map, random, 35, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = random.Next(3) == 0 ? "ore_crystal" : "ore_gold", Health = 5 });
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = random.Next(4) == 0 ? "desert_rose" : "cactus_fruit", Health = 1 });
        Scatter(map, random, 9, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(39, 28), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(21, 3);
        Unwall(map);
        return map;
    }

    /// <inheritdoc />
    public MapState Isle(int seed)
    {
        Random random = new(seed + 8);
        MapState map = Blank("isle", 46, 36, Ground.Water);
        Oval(map, 23, 20, 19, 13, Ground.Sand);
        Oval(map, 23, 20, 14, 9, Ground.Grass);
        Pool(map, 31, 24, 4, 3);
        Fill(map, 23, 0, 2, 7, Ground.Bridge);

        // Winding tracks, which nothing grows or stands on, lead from the landing to every shore. Each is two wide and steps aside by no more than one at a time, so it never breaks.
        for (int row = 7; row <= 30; row++)
        {
            Fill(map, 23 + (int)MathF.Round(MathF.Sin((row - 7) / 3f)), row, 2, 1, Ground.Path);
        }

        for (int column = 8; column <= 38; column++)
        {
            Fill(map, column, 18 + (int)MathF.Round(MathF.Sin((column - 38) / 3f)), 1, 2, Ground.Path);
        }

        map.Warps.Add(Way(new Cell(23, 0), "coast", new Cell(20, 26)));
        map.Warps.Add(Way(new Cell(24, 0), "coast", new Cell(21, 26)));
        Put(map, new Cell(21, 3), ObjectKind.Scenery, "boat");

        bool Landing(Cell cell) => cell.X is >= 20 and <= 27 && cell.Y <= 10;
        bool Wild(Cell cell) => map.GroundAt(cell) is not (Ground.Grass or Ground.Sand) || Landing(cell);
        Scatter(map, random, 40, cell => map.GroundAt(cell) != Ground.Grass || Landing(cell), () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 26, cell => map.GroundAt(cell) != Ground.Grass || Landing(cell), () => new MapObject { Kind = ObjectKind.Scenery, Item = "banana_plant", Health = 1 });
        Scatter(map, random, 14, Wild, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 5, Wild, () => new MapObject { Kind = ObjectKind.Scenery, Item = "tiki", Health = 1 });
        Scatter(map, random, 14, Wild, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 30, Wild, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        Scatter(map, random, 12, Wild, () => new MapObject { Kind = ObjectKind.Forage, Item = random.Next(2) == 0 ? "pineapple" : "banana", Health = 1 });
        Scatter(map, random, 8, cell => map.GroundAt(cell) != Ground.Sand || Landing(cell), () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(38, 18), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(23, 3);

        // A short pier runs west off the beach to the raft one dives from. Laid after the scatter, which it moves nothing of.
        map.Buildings.Add(new BuildingState { Id = "dive_raft", Sprite = "dive_raft", X = 1, Y = 19, Width = 2, Height = 2 });

        foreach (Cell cell in from y in Enumerable.Range(19, 2) from x in Enumerable.Range(3, 5) select new Cell(x, y))
        {
            map.Remove(cell);

            if (cell.X <= 5)
            {
                map.SetGround(cell, Ground.Bridge);
            }
        }

        map.Places["pier"] = new Cell(5, 19);
        map.Places["surface"] = new Cell(3, 20);

        // A causeway of old basalt runs east off the beach to the volcano. Laid after the scatter too.
        foreach (Cell cell in from y in Enumerable.Range(18, 2) from x in Enumerable.Range(39, 7) select new Cell(x, y))
        {
            map.Remove(cell);
            map.SetGround(cell, Ground.Basalt);
        }

        Exit(map, [new(45, 18), new(45, 19)], "volcano", new Cell(2, 16), [new(42, 18), new(42, 19)], "craterpath");
        Unwall(map);
        return map;
    }

    /// <inheritdoc />
    public void Furnish(MapState room, IReadOnlyList<string> pieces, Func<Cell, bool> free)
    {
        int right = room.Width - 2;
        int low = room.Height - 3;

        // The back wall from the right, leaving the bed its corner and the windows their light.
        List<Cell> back = [.. Enumerable.Range(3, right - 2).Reverse().Where(column => (column - 2) % 4 != 0).Select(column => new Cell(column, 2)).Where(Open)];
        List<Cell> spots = [.. back.Take(2), .. new Cell[] { new(1, low), new(right, low) }.Where(Open), .. back.Skip(2).Take(1), .. new Cell[] { new(right, low - 3), new(1, low - 3) }.Where(Open)];

        // A cottage holds five pieces and anything larger all of them.
        int space = room.Width < 15 ? 5 : spots.Count;

        foreach (string item in pieces.Take(space))
        {
            // Each takes the first spot with room for it, a wide piece reaching from the spot to either side.
            MapObject piece = new() { Kind = ObjectKind.Scenery, Item = item, Health = 1 };

            foreach (Cell anchor in spots.SelectMany(spot => Enumerable.Range(0, piece.Width).Select(back => spot with { X = spot.X - back })))
            {
                if (Enumerable.Range(0, piece.Width).All(step => Open(anchor with { X = anchor.X + step })))
                {
                    room.SetDown(anchor, piece);
                    break;
                }
            }
        }

        bool Open(Cell cell)
            => room.ObjectAt(cell) is null && !room.IsBlocked(cell) && free(cell);
    }

    /// <inheritdoc />
    public MapState TavernRoom(Cell outside)
    {
        MapState map = Blank("tavern_room", 20, 13, Ground.Void);
        Fill(map, 1, 0, 18, 2, Ground.Wall);
        Fill(map, 1, 2, 18, 10, Ground.Floor);
        Fill(map, 9, 12, 2, 1, Ground.Floor);
        map.Warps.Add(new Warp { From = new Cell(9, 12), Map = catalog.MapOf("settlement"), To = outside });
        map.Warps.Add(new Warp { From = new Cell(10, 12), Map = catalog.MapOf("settlement"), To = outside });
        map.Places["spawn"] = new Cell(9, 11);
        map.Places["middle"] = new Cell(9, 7);
        map.Places["host"] = new Cell(8, 2);

        Put(map, new Cell(2, 2), ObjectKind.Scenery, "fireplace");

        foreach (int column in (int[])[6, 7, 8, 9, 10])
        {
            Put(map, new Cell(column, 3), ObjectKind.Scenery, "tavern_counter");
        }

        Put(map, new Cell(13, 2), ObjectKind.Scenery, "shelf");
        Put(map, new Cell(16, 2), ObjectKind.Scenery, "barrel");
        Put(map, new Cell(17, 2), ObjectKind.Scenery, "barrel");
        Put(map, new Cell(17, 7), ObjectKind.Scenery, "game_table");
        Put(map, new Cell(16, 7), ObjectKind.Scenery, "tavern_chair");
        Put(map, new Cell(18, 7), ObjectKind.Scenery, "tavern_chair");

        // Two chairs to a table, numbered across and then down: the even seat of a pair is on the left. The way from the door up to the counter is left open.
        int seat = 0;

        foreach (int row in (int[])[5, 9])
        {
            foreach (int column in (int[])[4, 7, 14])
            {
                Put(map, new Cell(column, row), ObjectKind.Scenery, "tavern_table");

                foreach (int side in (int[])[-1, 1])
                {
                    Cell chair = new(column + side, row);
                    Put(map, chair, ObjectKind.Scenery, "tavern_chair");
                    map.Places["seat_" + seat++] = chair;
                }
            }
        }

        return map;
    }

    /// <inheritdoc />
    public MapState Arena()
    {
        MapState map = Blank("arena", 26, 20, Ground.Wall);
        Fill(map, 2, 3, 22, 15, Ground.Sand);

        // The way out runs down through the wall.
        Fill(map, 12, 18, 2, 2, Ground.Sand);
        map.Warps.Add(Way(new Cell(12, 19), "forest", new Cell(41, 18)));
        map.Warps.Add(Way(new Cell(13, 19), "forest", new Cell(41, 18)));

        foreach (Cell pillar in (Cell[])[new(7, 8), new(18, 8), new(7, 13), new(18, 13)])
        {
            Put(map, pillar, ObjectKind.Scenery, "arena_pillar");
        }

        foreach (Cell lamp in (Cell[])[new(3, 3), new(22, 3), new(2, 10), new(23, 10), new(3, 17), new(22, 17)])
        {
            Put(map, lamp, ObjectKind.Scenery, "brazier");
        }

        Put(map, new Cell(10, 4), ObjectKind.Scenery, "war_gong");
        Put(map, new Cell(15, 4), ObjectKind.Scenery, "prize_chest");

        // Where the beasts come out from.
        Cell[] gates = [new(5, 5), new(20, 5), new(4, 10), new(21, 10), new(5, 15), new(20, 15)];

        for (int index = 0; index < gates.Length; index++)
        {
            map.Places["gate_" + index] = gates[index];
        }

        map.Places["spawn"] = new Cell(12, 16);
        return map;
    }

    /// <inheritdoc />
    public MapState Volcano(int seed)
    {
        Random random = new(seed + 11);
        MapState map = Blank("volcano", 44, 34, Ground.Ash);
        Fill(map, 0, 0, 44, 2, Ground.Crag);
        Fill(map, 0, 32, 44, 2, Ground.Crag);
        Fill(map, 0, 0, 2, 34, Ground.Crag);
        Fill(map, 42, 0, 2, 34, Ground.Crag);

        // Pools of lava lie about the slopes, the largest round an island with a fire opal on it.
        Oval(map, 7, 7, 2, 2, Ground.Lava);
        Oval(map, 7, 27, 3, 2, Ground.Lava);
        Oval(map, 22, 6, 3, 2, Ground.Lava);
        Oval(map, 21, 26, 4, 3, Ground.Lava);
        Fill(map, 21, 26, 2, 1, Ground.Ash);

        // A river of lava runs from cliff to cliff, so there is no way past it but across.
        for (int row = 2; row < 32; row++)
        {
            Fill(map, 13 + (int)MathF.Round(MathF.Sin(row / 4f)), row, 3, 1, Ground.Lava);
        }

        // The summit stands inside a moat of lava, with the open crater in the middle of it.
        Oval(map, 33, 16, 8, 9, Ground.Lava);
        Oval(map, 33, 16, 5, 6, Ground.Ash);
        Oval(map, 33, 16, 2, 2, Ground.Lava);

        // A trail of loose rock, which nothing grows or stands on, leads from the causeway toward the top.
        Fill(map, 0, 16, 12, 2, Ground.Scree);
        Fill(map, 15, 16, 10, 2, Ground.Scree);

        // A tile jutting alone from a pool or the river looks like a mistake once the banks are rounded.
        Cell[] spurs = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Lava
            && ((Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)]).Count(side => map.GroundAt(side) == Ground.Lava) < 2)];

        foreach (Cell spur in spurs)
        {
            map.SetGround(spur, Ground.Ash);
        }

        Exit(map, [new(0, 16), new(0, 17)], "isle", new Cell(44, 18), [], null);
        map.Places["summit"] = new Cell(37, 16);
        map.Places["boss"] = new Cell(37, 17);

        foreach (Cell vent in (Cell[])[new(5, 11), new(10, 23), new(19, 12), new(24, 22), new(30, 12), new(36, 20)])
        {
            Put(map, vent, ObjectKind.Scenery, "fumarole");
        }

        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Ash || (cell.X <= 6 && cell.Y is >= 12 and <= 21) || (cell.Y is >= 15 and <= 18)
            || (cell.X is >= 36 and <= 38 && cell.Y is >= 14 and <= 18);
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Scenery, Item = "basalt_columns", Health = 1 });
        Scatter(map, random, 34, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 10, cell => Reserved(cell) || cell.X <= 16, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_obsidian", Health = 6 });
        Scatter(map, random, 4, cell => Reserved(cell) || cell.X >= 12, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_gold", Health = 5 });
        Scatter(map, random, 2, cell => Reserved(cell) || cell.X <= 27, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_opal", Health = 8 });
        Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = "sulfur", Health = 1 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        map.Objects[map.Index(new Cell(21, 26))] = new MapObject { Kind = ObjectKind.Ore, Item = "ore_opal", Health = 8 };
        Put(map, map.Places["summit"], ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(3, 16);
        Unwall(map);
        return map;
    }

    /// <inheritdoc />
    public MapState Reef(int seed)
    {
        Random random = new(seed + 10);
        MapState map = Blank("reef", 44, 34, Ground.Seabed);

        // Deep water cuts into the reef here and there.
        Oval(map, 10, 25, 5, 3, Ground.Chasm);
        Oval(map, 9, 8, 4, 3, Ground.Chasm);
        Oval(map, 34, 8, 5, 3, Ground.Chasm);
        Oval(map, 19, 29, 2, 2, Ground.Chasm);

        // Channels of clean sand, which nothing grows or stands on, lead from the anchor line to every corner and the wreck.
        // They bend as they go, a tile at a time, and run straight only by the anchor line.
        int Bend(int along, float length, float reach) => (int)MathF.Round(MathF.Sin(along / length) * reach);

        for (int row = 1; row < 32; row++)
        {
            Fill(map, 21 + (row < 6 ? 0 : Bend(row - 6, 3.5f, 1.5f)), row, 2, 1, Ground.Sand);
        }

        for (int column = 4; column < 40; column++)
        {
            Fill(map, column, 16 + Bend(column - 21, 4, 1.5f), 1, 2, Ground.Sand);
        }

        for (int row = 17; row < 28; row++)
        {
            Fill(map, 26 + Bend(row - 17, 2.5f, 1), row, 2, 1, Ground.Sand);
        }

        for (int column = 25; column < 40; column++)
        {
            Fill(map, column, 26 + Bend(column - 25, 3, 1), 1, 2, Ground.Sand);
        }

        Border(map, "reef_rock");
        map.Buildings.Add(new BuildingState { Id = "wreck", Sprite = "wreck", X = 30, Y = 20, Width = 7, Height = 4 });

        Cell[] vents = [new(18, 6), new(7, 14), new(15, 20), new(24, 29), new(37, 15), new(39, 29)];
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Seabed || vents.Any(vent => Math.Abs(vent.X - cell.X) <= 1 && Math.Abs(vent.Y - cell.Y) <= 1)
            || (cell.X is >= 19 and <= 24 && cell.Y <= 6) || (cell.X is >= 29 and <= 38 && cell.Y is >= 19 and <= 25);
        string[] corals = ["coral_red", "coral_gold", "coral_fan", "giant_clam"];
        Scatter(map, random, 60, Reserved, () => new MapObject { Kind = ObjectKind.Scenery, Item = corals[random.Next(corals.Length)], Health = 1 });
        Scatter(map, random, 110, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "kelp", Health = 1 });
        Scatter(map, random, 22, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = random.Next(3) == 0 ? "ore_gold" : "ore_iron", Health = 4 });
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = random.Next(2) == 0 ? "sea_urchin" : "starfish", Health = 1 });
        Scatter(map, random, 1, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = "pearl", Health = 1 });
        Scatter(map, random, 2, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });

        foreach (Cell vent in vents)
        {
            map.SetGround(vent, Ground.Vent);
        }

        map.Warps.Add(Way(new Cell(21, 1), "isle", new Cell(3, 20)));
        map.Warps.Add(Way(new Cell(22, 1), "isle", new Cell(3, 20)));
        map.Places["wreck"] = new Cell(38, 22);
        Put(map, map.Places["wreck"], ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(21, 4);
        Unwall(map);
        return map;
    }

    /// <inheritdoc />
    public void Unwall(MapState map)
    {
        // The natural scenery that may go; the rim of a map stays whole.
        bool Growth(Cell cell)
            => cell.X > 0 && cell.Y > 0 && cell.X < map.Width - 1 && cell.Y < map.Height - 1
                && map.ObjectAt(cell) is { Kind: ObjectKind.Scenery, Item: "banana_plant" or "tiki" or "cactus" or "coral_red" or "coral_gold" or "coral_fan" or "giant_clam" or "bamboo" or "basalt_columns" };

        // Whatever a tool or a hand takes away is as good as open ground.
        bool Open(Cell cell)
            => cell.X >= 0 && cell.Y >= 0 && cell.X < map.Width && cell.Y < map.Height && map.BuildingAt(cell) is null
                && map.GroundAt(cell) is not (Ground.Water or Ground.Chasm or Ground.Bluff or Ground.Crag)
                && map.ObjectAt(cell) is not { Kind: ObjectKind.Scenery, Item: not "desert_bones" };

        // Searched from the ways in, going around growth where that can be done at all.
        Dictionary<Cell, (int Cost, Cell From)> best = map.Warps.Select(warp => warp.From).ToDictionary(cell => cell, cell => (0, cell));
        LinkedList<Cell> queue = new(best.Keys);

        while (queue.First is { } node)
        {
            queue.RemoveFirst();
            Cell at = node.Value;

            foreach (Cell next in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                bool growth = Growth(next);
                int cost = best[at].Cost + (growth ? 1 : 0);

                if ((growth || Open(next)) && (!best.TryGetValue(next, out (int Cost, Cell From) known) || cost < known.Cost))
                {
                    best[next] = (cost, at);

                    if (growth)
                    {
                        queue.AddLast(next);
                    }
                    else
                    {
                        queue.AddFirst(next);
                    }
                }
            }
        }

        foreach (Cell walled in best.Where(pair => pair.Value.Cost > 0 && Open(pair.Key)).Select(pair => pair.Key).ToList())
        {
            for (Cell step = walled; best[step].From != step; step = best[step].From)
            {
                if (Growth(step))
                {
                    map.Remove(step);
                }
            }
        }
    }

    /// <inheritdoc />
    public MapState Frostpeak(int seed)
    {
        Random random = new(seed + 9);
        MapState map = Blank("frostpeak", 44, 34, Ground.Snow);

        // A frozen lake with holes cut in it, and a warm pool that never freezes.
        Oval(map, 11, 13, 9, 7, Ground.Ice);

        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(6, 11), (12, 8), (15, 13), (9, 16)])
        {
            Fill(map, x, y, 2, 2, Ground.Water);
        }

        Oval(map, 32, 21, 4, 3, Ground.Spring);

        // Trodden tracks, which nothing grows or stands on, lead to the lake, the spring and the far corner.
        Fill(map, 21, 6, 2, 28, Ground.Path);
        Fill(map, 19, 13, 2, 2, Ground.Path);
        Fill(map, 23, 21, 5, 2, Ground.Path);
        Fill(map, 23, 6, 17, 2, Ground.Path);
        Border(map, Wall(map));
        Exit(map, [new(21, 33), new(22, 33)], "highlands", new Cell(21, 2), [], null);
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Snow || (cell.X is >= 19 and <= 24 && cell.Y >= 26) || (cell.X is >= 26 and <= 38 && cell.Y is >= 16 and <= 26) || (cell.X is >= 36 and <= 41 && cell.Y <= 6);
        Scatter(map, random, 80, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = Native(map), Health = 6 });
        Scatter(map, random, 45, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 18, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_frost", Health = 5 });
        string[] finds = ["frostberry", "pine_nut", "frostberry", "pine_nut", "ice_bloom"];
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[random.Next(finds.Length)], Health = 1 });
        Scatter(map, random, 2, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(39, 5), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(21, 30);
        map.Places["boss"] = new Cell(31, 17);
        return map;
    }

    /// <inheritdoc />
    public MapState Headland(int seed)
    {
        Random random = new(seed + 12);
        MapState map = Blank("headland", 48, 36, Ground.Water);

        // The land is a broad shelf with a point reaching north, wrapped in a band of shingle where it meets the sea.
        Fill(map, 5, 19, 38, 17, Ground.Heath);
        Oval(map, 10, 25, 8, 7, Ground.Heath);
        Oval(map, 38, 26, 7, 7, Ground.Heath);
        Oval(map, 33, 11, 10, 9, Ground.Heath);

        for (int band = 0; band < 2; band++)
        {
            List<Cell> shore = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Water
                && Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) is Ground.Heath or Ground.Shingle)))];

            foreach (Cell cell in shore)
            {
                map.SetGround(cell, Ground.Shingle);
            }
        }

        // Pools the tide leaves behind, and the sea stacks off the point.
        foreach ((int x, int y, int rx, int ry) in (ReadOnlySpan<(int, int, int, int)>)[(9, 31, 2, 1), (14, 27, 2, 1), (39, 31, 2, 1), (43, 24, 1, 1)])
        {
            Oval(map, x, y, rx, ry, Ground.Water);
        }

        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(41, 1), (36, 0), (12, 14)])
        {
            Oval(map, x, y, 1, 1, Ground.Cliff);
        }

        // The cliff the sea cave runs into, and the bare rock of the point's edge.
        Fill(map, 11, 16, 8, 4, Ground.Cliff);
        Fill(map, 14, 19, 2, 1, Ground.Brine);
        Fill(map, 0, 35, 48, 1, Ground.Cliff);

        // A trodden way runs from the stair up to the lighthouse, and a spur to the cave.
        Fill(map, 20, 20, 2, 15, Ground.Path);
        Fill(map, 20, 20, 14, 2, Ground.Path);
        Fill(map, 32, 9, 2, 12, Ground.Path);
        Fill(map, 14, 20, 7, 2, Ground.Path);
        Fill(map, 20, 35, 2, 1, Ground.Path);

        map.Buildings.Add(new BuildingState { Id = "lighthouse", Sprite = "lighthouse", X = 31, Y = 3, Width = 4, Height = 6 });
        Exit(map, [new(20, 35), new(21, 35)], "coast", new Cell(20, 2), [], null);
        Exit(map, [new(14, 19), new(15, 19)], "seacave", new Cell(15, 20), [], null);
        Put(map, new Cell(28, 7), ObjectKind.Scenery, "lookout_glass");
        Put(map, new Cell(5, 33), ObjectKind.Scenery, "driftwood");
        Put(map, new Cell(41, 33), ObjectKind.Scenery, "driftwood");
        Put(map, new Cell(39, 8), ObjectKind.Treasure, "chest");

        bool Open(Cell cell) => map.GroundAt(cell) is Ground.Heath or Ground.Shingle;
        bool Reserved(Cell cell) => !Open(cell) || map.BuildingAt(cell) is not null || (cell.X is >= 30 and <= 35 && cell.Y <= 10) || (cell.X is >= 13 and <= 16 && cell.Y is >= 19 and <= 22) || (cell.X is >= 27 and <= 29 && cell.Y is >= 6 and <= 9) || (cell.X is >= 38 and <= 40 && cell.Y is >= 7 and <= 9);
        bool Shore(Cell cell) => Reserved(cell) || map.GroundAt(cell) != Ground.Shingle;
        Scatter(map, random, 16, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 6, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 });
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 });
        Scatter(map, random, 26, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        string[] wild = ["samphire", "sea_thrift", "samphire", "gannet_egg"];
        Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = wild[random.Next(wild.Length)], Health = 1 });
        Scatter(map, random, 6, Shore, () => new MapObject { Kind = ObjectKind.Forage, Item = "limpet", Health = 1 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        map.Places["spawn"] = new Cell(20, 33);
        map.Places["lookout"] = new Cell(28, 8);
        map.Places["beacon"] = map.Buildings[0].Door;
        return map;
    }

    /// <inheritdoc />
    public MapState SeaCave(int seed)
    {
        Random random = new(seed + 13);
        MapState map = Blank("seacave", 36, 24, Ground.Cliff);

        // A mouth, a shaft of wet rock and two chambers off it, one to the west and a larger one to the east.
        Fill(map, 10, 17, 12, 5, Ground.Brine);
        Fill(map, 15, 12, 3, 5, Ground.Brine);
        Fill(map, 3, 6, 13, 8, Ground.Brine);
        Fill(map, 16, 9, 3, 4, Ground.Brine);
        Fill(map, 19, 3, 14, 10, Ground.Brine);
        Exit(map, [new(15, 22), new(16, 22)], "headland", new Cell(14, 21), [], null);
        map.SetGround(new Cell(15, 22), Ground.Brine);
        map.SetGround(new Cell(16, 22), Ground.Brine);

        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Brine || (cell.X is >= 13 and <= 18 && cell.Y >= 15);
        Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 7, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_lodestone", Health = 5 });
        Scatter(map, random, 3, cell => Reserved(cell) || cell.X < 19, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_moonstone", Health = 8 });
        Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = "limpet", Health = 1 });
        Scatter(map, random, 2, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(31, 4), ObjectKind.Treasure, "chest");
        map.Places["spawn"] = new Cell(15, 20);
        Stage(map, new Random(unchecked(seed * 41 + 7)), Ground.Brine, 4, [.. catalog.SetPieces["seacave"]], [], _ => true);
        return map;
    }

    /// <inheritdoc />
    public MapState Hollow(int seed)
    {
        Random random = new(seed + 14);
        MapState map = Blank("hollow", 42, 32, Ground.Bluff);

        // A bowl of warm rock, with a cold tarn at its southeast and three hot pools, the largest to the northeast.
        Oval(map, 21, 16, 19, 12, Ground.Tuff);
        Fill(map, 0, 14, 6, 2, Ground.Tuff);
        Oval(map, 11, 9, 4, 3, Ground.Onsen);
        Oval(map, 31, 9, 5, 3, Ground.Onsen);
        Oval(map, 14, 22, 5, 3, Ground.Onsen);
        Oval(map, 31, 23, 4, 2, Ground.Water);

        // A trodden road runs in from the highlands with a spur to each pool, the tarn and the chest, and a way up to the bathhouse.
        Fill(map, 0, 14, 38, 2, Ground.Path);
        Fill(map, 21, 7, 2, 7, Ground.Path);
        Fill(map, 13, 14, 2, 5, Ground.Path);
        Fill(map, 28, 14, 2, 7, Ground.Path);
        Fill(map, 36, 14, 2, 6, Ground.Path);

        map.Buildings.Add(new BuildingState { Id = "bathhouse", Sprite = "bathhouse", X = 19, Y = 3, Width = 7, Height = 4 });
        Exit(map, [new(0, 14), new(0, 15)], "highlands", new Cell(41, 20), [], null);
        Put(map, new Cell(38, 19), ObjectKind.Treasure, "chest");

        bool Onsen(Cell cell) => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) is Ground.Onsen or Ground.Water));
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Tuff || Onsen(cell) || map.BuildingAt(cell) is not null || (cell.X is >= 17 and <= 26 && cell.Y <= 8);
        bool Edge(Cell cell) => Reserved(cell) || !Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) == Ground.Bluff));

        // Bamboo grows thick along the foot of the bluff.
        Scatter(map, random, 34, Edge, () => new MapObject { Kind = ObjectKind.Scenery, Item = "bamboo", Health = 1 });
        Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 5, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_sulphur", Health = 4 });
        Scatter(map, random, 4, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_saltcrust", Health = 4 });
        Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 });
        Scatter(map, random, 24, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        string[] wild = ["steam_fern", "yuzu", "steam_fern", "onsen_cress"];
        Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = wild[random.Next(wild.Length)], Health = 1 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Unwall(map);
        map.Places["spawn"] = new Cell(3, 14);
        map.Places["bathhouse"] = new Cell(map.Buildings[0].Door.X, map.Buildings[0].Door.Y + 1);
        return map;
    }

    /// <inheritdoc />
    public MapState Skyholm(int seed)
    {
        Random random = new(seed + 21);
        // Open sky is a drop like any other, and nothing walks on it.
        MapState map = Blank("skyholm", 48, 36, Ground.Chasm);

        // The landing to the south, the orchard to the west, the tarn to the east and the aerie to the north.
        foreach ((int x, int y, int across, int down) in (ReadOnlySpan<(int, int, int, int)>)[(24, 25, 9, 6), (19, 27, 4, 3), (29, 23, 4, 3),
            (7, 15, 6, 5), (5, 18, 3, 3), (40, 16, 6, 6), (42, 20, 3, 3), (24, 7, 9, 4), (18, 8, 4, 3), (31, 6, 3, 3)])
        {
            Oval(map, x, y, across, down, Ground.Grass);
        }

        Oval(map, 40, 14, 3, 2, Ground.Water);

        // The pier runs out over the drop to where the lift balloon waits to go down.
        Fill(map, 23, 31, 2, 4, Ground.Bridge);
        Fill(map, 23, 21, 2, 10, Ground.Path);
        Fill(map, 17, 24, 15, 2, Ground.Path);
        map.Warps.Add(Way(new Cell(23, 34), "settlement", new Cell(59, 31)));
        map.Warps.Add(Way(new Cell(24, 34), "settlement", new Cell(59, 31)));

        // Each updraft sets a traveller down beside the one that blows back.
        Draft(new(17, 24), new(10, 16), new(11, 16), new(18, 24));
        Draft(new(31, 25), new(37, 18), new(36, 18), new(30, 25));
        Draft(new(24, 21), new(24, 8), new(24, 9), new(24, 22));

        Put(map, new Cell(30, 6), ObjectKind.Treasure, "chest");
        Put(map, new Cell(21, 30), ObjectKind.Scenery, "lift_balloon");

        foreach (Cell pillar in (Cell[])[new(21, 5), new(28, 5), new(19, 21), new(5, 12), new(43, 21)])
        {
            Put(map, pillar, ObjectKind.Scenery, "aurel_pillar");
        }

        bool Near(Cell cell, Func<Cell, bool> found) => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => found(new Cell(cell.X + x, cell.Y + y))));
        // Kept clear: the ways, the banks of the tarn and the rim of every islet, so that nothing solid walls anything off.
        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Grass
            || Near(cell, beside => map.GroundAt(beside) is not Ground.Grass || map.Warps.Any(warp => warp.From == beside || (warp.Map == map.Id && warp.To == beside)));
        bool Loose(Cell cell) => map.GroundAt(cell) != Ground.Grass || map.Warps.Any(warp => warp.From == cell || (warp.Map == map.Id && warp.To == cell));
        bool Lofty(Cell cell) => Reserved(cell) || cell.Y > 12;

        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Scenery, Item = "sky_tree", Health = 1 });
        Scatter(map, random, 5, Lofty, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_skystone", Health = 6 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_skystone", Health = 6 });
        Scatter(map, random, 6, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 6, Reserved, () => new MapObject { Kind = ObjectKind.Bush, Item = "bush", Health = 4 });
        Scatter(map, random, 22, Loose, () => new MapObject { Kind = ObjectKind.Weed, Item = "weed", Health = 1 });
        string[] wild = ["skyberry", "cloud_cap", "drift_down", "skyberry"];
        Scatter(map, random, 14, Loose, () => new MapObject { Kind = ObjectKind.Forage, Item = wild[random.Next(wild.Length)], Health = 1 });
        Scatter(map, random, 2, Loose, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Unwall(map);
        map.Places["spawn"] = new Cell(23, 29);
        Waver(map, false, 24, 18, 22, Ground.Grass, seed);
        Waver(map, false, 24, 26, 30, Ground.Grass, seed);
        Waver(map, true, 23, 25, 28, Ground.Grass, seed);
        return map;

        void Draft(Cell here, Cell beyond, Cell there, Cell back)
        {
            map.Warps.Add(new Warp { From = here, Map = map.Id, To = beyond });
            map.Warps.Add(new Warp { From = there, Map = map.Id, To = back });
        }
    }

    /// <inheritdoc />
    public MapState Island(IslandInfo island, int seed)
    {
        Random random = new(seed + 77 + island.Id.Sum(letter => letter));
        GrowthInfo style = island.Land;
        MapState map = Blank(island.Id, island.Width, island.Height, Ground.Water);
        double[] phase = [.. Enumerable.Range(0, 5).Select(_ => random.NextDouble() * Math.PI * 2)];
        (float centreX, float centreY) = (island.Width / 2f, island.Height * 0.42f);
        (float radiusX, float radiusY) = (island.Width * 0.36f, island.Height * 0.3f);

        for (int y = 2; y < island.Height - 2; y++)
        {
            for (int x = 2; x < island.Width - 2; x++)
            {
                double across = (x + 0.5 - centreX) / radiusX;
                double down = (y + 0.5 - centreY) / radiusY;
                double angle = Math.Atan2(down, across);
                double reach = 1 + (0.12 * Math.Sin((3 * angle) + phase[0])) + (0.08 * Math.Sin((5 * angle) + phase[1])) + (0.04 * Math.Sin((8 * angle) + phase[2]));

                if (Math.Sqrt((across * across) + (down * down)) <= reach)
                {
                    map.SetGround(new Cell(x, y), style.Land);
                }
            }
        }

        if (island.Shore is { } shore)
        {
            foreach (Cell cell in Enumerable.Range(0, map.Tiles.Length).Select(map.CellAt).Where(cell => map.GroundAt(cell) == style.Land && Beside(map, cell, Ground.Water, 2)).ToList())
            {
                map.SetGround(cell, shore);
            }
        }

        bool Inland(Cell cell) => map.GroundAt(cell) == style.Land && !Beside(map, cell, Ground.Water, 4);

        for (int ridge = 0; style.Hills is { } hills && ridge < 3; ridge++)
        {
            Cell middle = new(random.Next(8, island.Width - 8), (int)(centreY - (radiusY * 0.5f)) + random.Next(-3, 4));

            if (Inland(middle))
            {
                Oval(map, middle.X, middle.Y, random.Next(3, 6), random.Next(2, 4), hills);
            }
        }

        for (int pond = 0; style.Pond is { } water && pond < 3; pond++)
        {
            Cell middle = new(random.Next(8, island.Width - 8), (int)centreY + random.Next(-6, 5));

            if (Inland(middle))
            {
                Oval(map, middle.X, middle.Y, random.Next(2, 5), random.Next(2, 4), water);
            }
        }

        for (int patch = 0; style.Patch is { } ground && patch < 4; patch++)
        {
            Cell middle = new(random.Next(6, island.Width - 6), (int)centreY + random.Next(-8, 9));

            if (map.GroundAt(middle) == style.Land)
            {
                Oval(map, middle.X, middle.Y, random.Next(3, 6), random.Next(2, 4), ground);
            }
        }

        int landing = island.Spawn.X;
        int shoreRow = island.ShoreRow;
        int middleRow = (int)centreY;

        // The way up from the pier to the middle is always open ground, with room by it for the outpost's camp, hut and hall and for the islanders.
        Fill(map, landing - 1, middleRow, 4, shoreRow - middleRow + 1, style.Land);
        Fill(map, landing + 3, middleRow, 5, 5, style.Land);
        Fill(map, landing - 1, shoreRow - 1, 4, 2, island.Shore ?? style.Land);
        Fill(map, landing, shoreRow + 1, 2, 4, Ground.Bridge);
        map.TrimSmallRock();
        map.Warps.Add(Way(new Cell(landing, shoreRow + 4), "sea", island.Dock));
        map.Warps.Add(Way(new Cell(landing + 1, shoreRow + 4), "sea", new Cell(island.Dock.X + 1, island.Dock.Y)));
        map.Places["spawn"] = island.Spawn;
        map.Places["hut"] = new Cell(landing + 4, middleRow);
        map.Places["hall"] = new Cell(landing + 4, middleRow + 3);

        for (int slot = 0; slot < 3; slot++)
        {
            map.Places["res" + slot] = new Cell(landing + 2, shoreRow - 3 - (slot * 2));
        }

        map.Places["camp"] = new Cell(landing - 1, shoreRow - 3);
        Put(map, map.Places["camp"], ObjectKind.Scenery, "camp_site");

        bool Kept(Cell cell) => (Math.Abs(cell.X - landing - 0.5) < 3 && cell.Y >= middleRow - 2) || (cell.X >= landing + 3 && cell.X <= landing + 8 && cell.Y >= middleRow && cell.Y <= middleRow + 5);

        HashSet<Cell> yards = Stand(map, island, random, Kept);

        foreach (GrowthScatter scatter in style.Scatter)
        {
            Ground on = scatter.On ?? style.Land;

            for (int index = 0; index < map.Tiles.Length; index++)
            {
                Cell cell = map.CellAt(index);

                if ((Ground)map.Tiles[index] != on || Kept(cell) || yards.Contains(cell) || map.ObjectAt(cell) is not null || (scatter.Near is { } near && !Beside(map, cell, near, 1)))
                {
                    continue;
                }

                double density = scatter.Per / 1000.0;

                if (scatter.Clustered)
                {
                    density *= Math.Sin((cell.X * 0.37) + phase[3]) * Math.Sin((cell.Y * 0.33) + phase[4]) > 0.15 ? 2.2 : 0.3;
                }

                if (random.NextDouble() >= density)
                {
                    continue;
                }

                MapObject made = new() { Kind = scatter.Kind, Item = scatter.Items[random.Next(scatter.Items.Count)], Health = scatter.Health };

                if (made.IsWide && (!map.Fits(cell, made) || Enumerable.Range(1, made.Width - 1).Select(step => cell with { X = cell.X + step }).Any(east => map.GroundAt(east) != on || Kept(east) || yards.Contains(east))))
                {
                    continue;
                }

                if (made.Kind == ObjectKind.Tree && (!map.Fits(cell, made) || Shades(map, cell, Ground.Cliff) || Shades(map, cell, Ground.Water)))
                {
                    continue;
                }

                map.Objects[index] = made;
            }
        }

        Unwall(map);
        Bury(map, island.Chests, seed);
        map.Places["boss"] = Farthest(map, island.Spawn);
        return map;
    }

    /// <inheritdoc />
    public MapState Sea(int seed)
    {
        Random random = new(seed + 123);
        MapState map = Blank("sea", 100, 70, Ground.Water);
        List<Cell> docks = [new Cell(48, 65), .. catalog.Islands.Select(island => island.Dock)];

        // Sandbars, some with a chest, some with the wreck of an older ship.
        for (int bar = 0; bar < 7; bar++)
        {
            for (int attempt = 0; attempt < 50; attempt++)
            {
                Cell middle = new(random.Next(8, 92), random.Next(8, 60));

                if (docks.Any(dock => Math.Abs(dock.X - middle.X) + Math.Abs(dock.Y - middle.Y) < 14) || map.Places.Values.Any(place => Math.Abs(place.X - middle.X) + Math.Abs(place.Y - middle.Y) < 16))
                {
                    continue;
                }

                Oval(map, middle.X, middle.Y, random.Next(3, 6), random.Next(2, 4), Ground.Sand);
                map.Places["bar" + bar] = middle;
                Put(map, middle, bar % 3 == 2 ? ObjectKind.Scenery : ObjectKind.Treasure, bar % 3 == 2 ? "ship_wreck" : "chest");
                break;
            }
        }

        // The home port at the south, and a dock before every island.
        Oval(map, 48, 64, 3, 3, Ground.Sand);
        Fill(map, 48, 64, 2, 4, Ground.Bridge);
        map.Warps.Add(Way(new Cell(48, 67), "coast", new Cell(22, 20)));
        map.Warps.Add(Way(new Cell(49, 67), "coast", new Cell(23, 20)));
        map.Places["spawn"] = new Cell(48, 65);

        foreach (IslandInfo island in catalog.Islands)
        {
            Oval(map, island.Dock.X, island.Dock.Y, 3, 3, Ground.Sand);
            Fill(map, island.Dock.X, island.Dock.Y - 2, 2, 4, Ground.Bridge);
            map.Warps.Add(Way(new Cell(island.Dock.X, island.Dock.Y - 2), island.Id, island.Spawn));
            map.Warps.Add(Way(new Cell(island.Dock.X + 1, island.Dock.Y - 2), island.Id, new Cell(island.Spawn.X + 1, island.Spawn.Y)));
            Put(map, new Cell(island.Dock.X - 2, island.Dock.Y), ObjectKind.Scenery, "sea_dock");
            map.Places["dock_" + island.Id] = island.Dock;
        }

        // Reefs lie where the sea is shallow, never near a dock or a sandbar, and no ship can pass through them.
        for (int reef = 0; reef < 60; reef++)
        {
            Cell at = new(random.Next(2, 98), random.Next(2, 68));

            if (map.GroundAt(at) == Ground.Water && map.ObjectAt(at) is null && docks.All(dock => Math.Abs(dock.X - at.X) + Math.Abs(dock.Y - at.Y) > 9)
                && map.Places.Where(place => place.Key.StartsWith("bar", StringComparison.Ordinal)).All(place => Math.Abs(place.Value.X - at.X) + Math.Abs(place.Value.Y - at.Y) > 8))
            {
                Put(map, at, ObjectKind.Scenery, "reef_rock");
            }
        }

        return map;
    }

    /// <inheritdoc />
    public void Drift(MapState sea, Cell center, bool raise)
    {
        for (int row = center.Y - 5; row <= center.Y + 5; row++)
        {
            for (int column = center.X - 7; column <= center.X + 7; column++)
            {
                Cell cell = new(column, row);

                if (sea.Contains(cell))
                {
                    sea.Remove(cell);
                }
            }
        }

        Oval(sea, center.X, center.Y, raise ? 5 : 6, raise ? 3 : 4, raise ? Ground.Sand : Ground.Water);

        if (raise)
        {
            Put(sea, new Cell(center.X - 3, center.Y), ObjectKind.Treasure, "chest");
            Put(sea, new Cell(center.X + 3, center.Y), ObjectKind.Treasure, "chest");
            Put(sea, new Cell(center.X, center.Y + 2), ObjectKind.Treasure, "chest");
            Put(sea, new Cell(center.X, center.Y - 1), ObjectKind.Scenery, "ship_wreck");
            sea.Places["drift"] = center;
        }
        else
        {
            sea.Places.Remove("drift");
        }
    }

    // The island's landmarks, stood on bare open land with a tile of clearance, off the way up from the pier and away from its places and one another; the tiles they and their clearance take are returned, to be left bare of scatter.
    private HashSet<Cell> Stand(MapState map, IslandInfo island, Random random, Func<Cell, bool> kept)
    {
        HashSet<Cell> yards = [];

        if (!catalog.Landmarks.TryGetValue(island.Id, out IReadOnlyList<LandmarkInfo>? landmarks))
        {
            return yards;
        }

        for (int round = 0; round < landmarks.Max(landmark => landmark.Count); round++)
        {
            foreach (LandmarkInfo landmark in landmarks.Where(landmark => landmark.Count > round))
            {
                Ground on = landmark.On ?? island.Land.Land;
                int width = landmark.Layout.Max(row => row.Length);
                int height = landmark.Layout.Count;

                for (int attempt = 0; attempt < 4000; attempt++)
                {
                    Cell origin = new(random.Next(2, map.Width - width - 2), random.Next(2, map.Height - height - 2));
                    bool room = true;

                    for (int y = origin.Y - 1; room && y <= origin.Y + height; y++)
                    {
                        for (int x = origin.X - 1; room && x <= origin.X + width; x++)
                        {
                            Cell cell = new(x, y);
                            room = map.GroundAt(cell) == on && !kept(cell) && map.ObjectAt(cell) is null && !map.Places.Values.Any(place => Math.Abs(place.X - x) + Math.Abs(place.Y - y) < 3);
                        }
                    }

                    if (!room)
                    {
                        continue;
                    }

                    for (int row = 0; row < height; row++)
                    {
                        for (int column = 0; column < landmark.Layout[row].Length; column++)
                        {
                            if (landmark.Legend.TryGetValue(landmark.Layout[row][column], out LandmarkPart? part))
                            {
                                map.Objects[map.Index(new Cell(origin.X + column, origin.Y + row))] = new MapObject { Kind = part.Kind, Item = part.Item, Health = part.Health };
                            }
                        }
                    }

                    for (int y = origin.Y - 1; y <= origin.Y + height; y++)
                    {
                        for (int x = origin.X - 1; x <= origin.X + width; x++)
                        {
                            yards.Add(new Cell(x, y));
                        }
                    }

                    map.Places[$"{landmark.Name}_{round}"] = new Cell(origin.X + (width / 2), origin.Y + (height / 2));
                    break;
                }
            }
        }

        return yards;
    }

    // The tile farthest to walk to from a tile, over what can be walked on.
    private Cell Farthest(MapState map, Cell from)
    {
        Dictionary<Cell, int> far = new() { [from] = 0 };
        Queue<Cell> next = new([from]);
        Cell last = from;

        while (next.TryDequeue(out Cell at))
        {
            last = at;

            foreach (Cell side in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(side) && !map.IsBlocked(side) && far.TryAdd(side, far[at] + 1))
                {
                    next.Enqueue(side);
                }
            }
        }

        return last;
    }

    /// <inheritdoc />
    public void Bury(MapState map, int count, int seed)
    {
        Random random = new(seed + 91 + map.Objects.Count);
        Cell spawn = map.Places["spawn"];
        HashSet<Cell> reached = [spawn];
        Queue<Cell> next = new([spawn]);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell side in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(side) && !map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        List<Cell> chests = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => map.CellAt(pair.Key))];
        List<Cell> far = [.. reached.Where(cell => map.ObjectAt(cell) is null && map.GroundAt(cell) != Ground.Bridge && Math.Abs(cell.X - spawn.X) + Math.Abs(cell.Y - spawn.Y) >= 14)];

        for (int attempt = 0; attempt < 400 && count > 0 && far.Count > 0; attempt++)
        {
            Cell cell = far[random.Next(far.Count)];

            // A chest is solid, and two are never found together.
            if (map.ObjectAt(cell) is not null || chests.Any(other => Math.Abs(other.X - cell.X) + Math.Abs(other.Y - cell.Y) < 10) || Beside(map, cell, Ground.Water, 1))
            {
                continue;
            }

            Put(map, cell, ObjectKind.Treasure, "chest");
            chests.Add(cell);
            count--;
        }
    }

    /// <inheritdoc />
    public MapState Mine(int floor, int seed)
    {
        Random random = new(seed);
        MapState map = Blank($"mine{floor}", 32, 24, Ground.Cave);
        Fill(map, 0, 0, 32, 2, Ground.CaveWall);
        Fill(map, 0, 23, 32, 1, Ground.CaveWall);
        Fill(map, 0, 0, 1, 24, Ground.CaveWall);
        Fill(map, 31, 0, 1, 24, Ground.CaveWall);

        for (int blob = 0; blob < 7; blob++)
        {
            // Two or three rows deep, so that a mass of rock shows a top above its face.
            Fill(map, random.Next(2, 27), random.Next(3, 16), random.Next(2, 5), random.Next(2, 4), Ground.CaveWall);
        }

        // The way in and out, and a corridor up from it, so no blob can seal the floor off.
        Fill(map, 14, 18, 3, 5, Ground.Cave);
        Fill(map, 15, 5, 1, 15, Ground.Cave);
        Fill(map, 15, 23, 2, 1, Ground.Cave);
        Thicken(map);
        map.Warps.Add(Gate(new Cell(15, 23), "settlement", new Cell(31, 3)));
        map.Warps.Add(Gate(new Cell(16, 23), "settlement", new Cell(31, 3)));

        bool Reserved(Cell cell) => map.GroundAt(cell) != Ground.Cave || (cell.X is >= 13 and <= 17 && cell.Y >= 17);
        // Drawn apart from the layout, so that what sets a floor apart does not move its walls.
        map.Theme = Theme(floor, new Random(unchecked(seed * 31 + 17)));

        // Poured before anything is strewn about, so that no rock or ladder ends up standing in it.
        DepthInfo? stratum = catalog.Depths.LastOrDefault(depth => floor >= depth.From);

        if (stratum?.Pools is { } molten)
        {
            Oval(map, 25, 18, 3, 2, molten);
            Oval(map, 6, 19, 2, 1, molten);
        }
        else if (floor >= 3)
        {
            Pool(map, 25, 18, 3, 2);
        }

        if (map.Theme == "flooded")
        {
            Flood(map, random);
        }

        Scatter(map, random, map.Theme == "grotto" ? 35 : 70, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, map.Theme == "grotto" ? 7 : 14, Reserved, () => Ore(floor, random));

        if (map.Theme == "flooded")
        {
            Scatter(map, random, 5, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = "glowcap", Health = 1 });
        }
        else if (map.Theme == "clockwork")
        {
            Scatter(map, random, 8, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_cogs", Health = 5 });
            Scatter(map, random, 4, Reserved, () => new MapObject { Kind = ObjectKind.Urn, Item = "salvage", Health = 1 });
        }
        else if (map.Theme == "grotto")
        {
            Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = random.Next(4) == 0 ? "glowcap" : "wild_mushroom", Health = 1 });
        }
        else if (map.Theme == "crystal")
        {
            Scatter(map, random, 12, Reserved, () => new MapObject { Kind = ObjectKind.Ore, Item = "ore_crystal", Health = 5 });
        }
        else if (map.Theme == "fossil")
        {
            Scatter(map, random, 7, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        }

        if (floor % 5 == 0)
        {
            Put(map, new Cell(15, 5), ObjectKind.Treasure, "chest");
        }

        map.Places["spawn"] = new Cell(15, 20);

        if (catalog.Bosses.All(boss => boss.Place != map.Id))
        {
            List<LandmarkInfo> featured = [.. new[] { map.Theme == "" ? "" : "mine_" + map.Theme, stratum is null ? "" : "mine_" + stratum.Id, floor >= 10 ? "mine_deep" : "" }.Where(catalog.SetPieces.ContainsKey).SelectMany(key => catalog.SetPieces[key])];
            Stage(map, new Random(unchecked(seed * 41 + 7)), Ground.Cave, 3, [.. catalog.SetPieces["mine"]], featured, _ => true);
        }

        return map;
    }

    /// <inheritdoc />
    public MapState Barrow(int floor, int seed)
    {
        Random random = new(seed);
        MapState map = Blank($"barrow{floor}", 32, 24, Ground.SandWall);

        if (floor == 10)
        {
            Hall(map, random);
        }
        else
        {
            Halls(map, floor, random);
        }

        return map;
    }

    /// <inheritdoc />
    public MapState Vault(int floor, int seed)
    {
        Random random = new(seed);
        MapState map = Blank($"vault{floor}", 36, 28, Ground.Bulkhead);

        if (floor == 10)
        {
            Heart(map, random);
        }
        else
        {
            Chambers(map, floor, random);
        }

        return map;
    }

    // A great chamber holds the floor's old machine; six rooms stand about it, each with its own way in.
    private void Chambers(MapState map, int floor, Random random)
    {
        (int X, int Y, int Width, int Height) middle = (13, 10, 10, 8);
        Fill(map, middle.X, middle.Y, middle.Width, middle.Height, Ground.Plating);
        List<(int X, int Y, int Width, int Height)> rooms = [];

        foreach ((int left, int top) in (ReadOnlySpan<(int, int)>)[(2, 2), (14, 1), (25, 2), (2, 15), (25, 15)])
        {
            int width = random.Next(5, 9);
            int height = random.Next(4, 7);
            (int X, int Y, int Width, int Height) room = (left + random.Next(0, 10 - width), top + random.Next(0, 8 - height), width, height);
            rooms.Add(room);
            Fill(map, room.X, room.Y, room.Width, room.Height, Ground.Plating);
            Corridor(map, middle, room, Ground.Plating);
        }

        // A second way between two neighbouring rooms, often enough that there is another way round.
        foreach ((int from, int to) in (ReadOnlySpan<(int, int)>)[(0, 3), (2, 4)])
        {
            if (random.Next(2) == 0)
            {
                Corridor(map, rooms[from], rooms[to], Ground.Plating);
            }
        }

        (int X, int Y, int Width, int Height) landing = (15, 20, 6, 4);
        Fill(map, landing.X, landing.Y, landing.Width, landing.Height, Ground.Plating);
        Corridor(map, landing, middle, Ground.Plating);
        Cell spawn = Descend(map, 17, landing.Y + landing.Height);
        Dictionary<Cell, int> paces = Distances(map, spawn);
        List<Cell> far = [.. rooms.Select(room => new Cell(room.X + (room.Width / 2), room.Y + (room.Height / 2))).OrderByDescending(cell => paces[cell])];
        Put(map, far[0], ObjectKind.LadderDown, "vault_stair");

        if (floor is 5 or 9)
        {
            Put(map, far[1], ObjectKind.Treasure, "chest");
        }

        foreach (StudyInfo study in catalog.Studies.Where(study => study.Floor == floor))
        {
            Put(map, new Cell(middle.X + (middle.Width / 2), middle.Y + 3), ObjectKind.Scenery, "relic_" + study.Id);
        }

        Cell[] floors = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Plating)];
        bool Within(Cell cell, (int X, int Y, int Width, int Height) room) => cell.X >= room.X && cell.X < room.X + room.Width && cell.Y >= room.Y && cell.Y < room.Y + room.Height;
        bool Free(Cell cell) => map.GroundAt(cell) == Ground.Plating && map.ObjectAt(cell) is null && Math.Abs(cell.X - spawn.X) + Math.Abs(cell.Y - spawn.Y) >= 6
            && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4);

        List<Cell> passages = [.. floors.Where(cell => Free(cell) && !Within(cell, middle) && !Within(cell, landing) && !rooms.Any(room => Within(cell, room)))];

        for (int strip = 2 + (floor / 3); strip > 0 && passages.Count > 0; strip--)
        {
            Cell at = passages[random.Next(passages.Count)];
            string kind = Gadget(floor, random);
            bool level = map.GroundAt(new Cell(at.X - 1, at.Y)) == Ground.Plating && map.GroundAt(new Cell(at.X + 1, at.Y)) == Ground.Plating;

            foreach (Cell cell in (Cell[])[at, level ? new Cell(at.X, at.Y + 1) : new Cell(at.X + 1, at.Y)])
            {
                if (Free(cell))
                {
                    Put(map, cell, ObjectKind.Trap, kind);
                }
            }
        }

        List<Cell> inside = [.. floors.Where(cell => Within(cell, middle) || rooms.Any(room => Within(cell, room)))];

        for (int snare = 2 + (floor / 2); snare > 0; snare--)
        {
            Cell at = inside[random.Next(inside.Count)];

            if (Free(at))
            {
                Put(map, at, ObjectKind.Trap, Gadget(floor, random));
            }
        }

        List<Cell> sides = [.. floors.Where(cell => (Within(cell, middle) || rooms.Any(room => Within(cell, room))) && Walled(map, cell, Ground.Bulkhead))];
        Furnish(map, random, sides, 4, ObjectKind.Scenery, "aether_brazier");
        Furnish(map, random, sides, 3, ObjectKind.Scenery, "pipe_stack");
        Furnish(map, random, sides, 2, ObjectKind.Scenery, "gear_pile");
        Furnish(map, random, sides, 1, ObjectKind.Scenery, "broken_automaton");
        Furnish(map, random, sides, 7 + (floor / 2), ObjectKind.Urn, "salvage");
        Cistern(map, random, rooms);
        Stage(map, new Random(random.Next()), Ground.Plating, 3, [.. catalog.SetPieces["vault"]], [], cell => Within(cell, middle) || rooms.Any(room => Within(cell, room)));
    }

    // A square of black water stands in one of the rooms, with a clear walk all round it, so that nothing is cut off and it can be fished from any side.
    private void Cistern(MapState map, Random random, List<(int X, int Y, int Width, int Height)> rooms)
    {
        bool Clear(Cell corner)
            => Enumerable.Range(corner.X - 1, 4).All(x => Enumerable.Range(corner.Y - 1, 4).All(y => map.GroundAt(new Cell(x, y)) == Ground.Plating && map.ObjectAt(new Cell(x, y)) is null))
                && !map.Warps.Any(warp => Math.Abs(warp.From.X - corner.X) + Math.Abs(warp.From.Y - corner.Y) < 4);

        List<Cell> corners = [.. rooms.SelectMany(room => from y in Enumerable.Range(room.Y, room.Height) from x in Enumerable.Range(room.X, room.Width) select new Cell(x, y)).Where(Clear)];

        // Where the side rooms are too full or too small, it stands in the middle chamber.
        if (corners.Count == 0)
        {
            corners = [.. (from y in Enumerable.Range(11, 4) from x in Enumerable.Range(14, 8) select new Cell(x, y)).Where(Clear)];
        }

        if (corners.Count > 0)
        {
            Cell corner = corners[random.Next(corners.Count)];
            Fill(map, corner.X, corner.Y, 2, 2, Ground.Water);
        }
    }

    // The tenth floor: a landing, a gallery and the pillared chamber where the great machine still walks.
    private void Heart(MapState map, Random random)
    {
        Fill(map, 7, 3, 22, 14, Ground.Plating);
        Fill(map, 9, 2, 18, 1, Ground.Plating);

        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(10, 6), (24, 6), (10, 12), (24, 12)])
        {
            Fill(map, x, y, 2, 2, Ground.Bulkhead);
        }

        Fill(map, 17, 17, 2, 4, Ground.Plating);
        Fill(map, 14, 20, 8, 4, Ground.Plating);
        Descend(map, 17, 24);
        map.Places["core"] = new Cell(18, 6);

        foreach (Cell cell in (Cell[])[new(17, 18), new(18, 18)])
        {
            Put(map, cell, ObjectKind.Trap, "saw_trap");
        }

        foreach (Cell cell in (Cell[])[new(14, 8), new(21, 8), new(13, 13), new(22, 13), new(17, 14), new(18, 14)])
        {
            Put(map, cell, ObjectKind.Trap, "steam_trap");
        }

        foreach (Cell cell in (Cell[])[new(7, 3), new(28, 3), new(7, 16), new(28, 16), new(14, 20), new(21, 20)])
        {
            Put(map, cell, ObjectKind.Scenery, "aether_brazier");
        }

        foreach (Cell cell in (Cell[])[new(11, 2), new(14, 2), new(21, 2), new(24, 2)])
        {
            Put(map, cell, ObjectKind.Scenery, "pipe_stack");
        }

        List<Cell> sides = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => cell.Y <= 16 && map.GroundAt(cell) == Ground.Plating && Walled(map, cell, Ground.Bulkhead))];
        Furnish(map, random, sides, 10, ObjectKind.Urn, "salvage");
    }

    // Lays a few of a floor's set pieces, one of the featured ones first, on bare floor with a clear tile all round, away from the ways in and the spawn and from one another; a piece that would shut off any tile that could be walked to before, or leave a thing to gather out of reach, is taken up again.
    private void Stage(MapState map, Random random, Ground on, int count, List<LandmarkInfo> pool, List<LandmarkInfo> featured, Func<Cell, bool> allowed)
    {
        Cell spawn = map.Places["spawn"];
        HashSet<Cell> yards = [];
        HashSet<Cell> reached = Reach(map, spawn, on);

        for (int piece = 0; piece < count && pool.Count > 0; piece++)
        {
            LandmarkInfo set = piece == 0 && featured.Count > 0 ? featured[random.Next(featured.Count)] : pool[random.Next(pool.Count)];
            pool.Remove(set);
            int width = set.Layout[0].Length;
            int height = set.Layout.Count;

            for (int attempt = 0; attempt < 400; attempt++)
            {
                Cell origin = new(random.Next(1, map.Width - width - 1), random.Next(1, map.Height - height - 1));
                bool room = true;

                for (int y = origin.Y - 1; room && y <= origin.Y + height; y++)
                {
                    for (int x = origin.X - 1; room && x <= origin.X + width; x++)
                    {
                        Cell cell = new(x, y);
                        bool within = x >= origin.X && y >= origin.Y && x < origin.X + width && y < origin.Y + height;
                        // A sarcophagus is taller than its tile, so no piece is laid right up against one.
                        room = map.GroundAt(cell) == on && !yards.Contains(cell) && map.ObjectAt(cell) is not { Item: "sarcophagus" } && (!within || (map.ObjectAt(cell) is null && allowed(cell))) && Math.Abs(x - spawn.X) + Math.Abs(y - spawn.Y) >= 6
                            && !map.Warps.Any(warp => Math.Abs(warp.From.X - x) + Math.Abs(warp.From.Y - y) < 4);
                    }
                }

                if (!room)
                {
                    continue;
                }

                List<Cell> laid = [];

                for (int row = 0; row < height; row++)
                {
                    for (int column = 0; column < width; column++)
                    {
                        if (set.Legend.TryGetValue(set.Layout[row][column], out LandmarkPart? part))
                        {
                            Cell cell = new(origin.X + column, origin.Y + row);
                            map.Objects[map.Index(cell)] = new MapObject { Kind = part.Kind, Item = part.Item, Health = part.Health };
                            laid.Add(cell);
                        }
                    }
                }

                HashSet<Cell> after = Reach(map, spawn, on);

                if (!reached.All(cell => after.Contains(cell) || laid.Contains(map.Anchor(cell))) || laid.Any(cell => map.ObjectAt(cell) is { Kind: ObjectKind.Forage or ObjectKind.DigSpot } && !after.Contains(cell)))
                {
                    foreach (Cell cell in laid)
                    {
                        map.Remove(cell);
                    }

                    continue;
                }

                reached = after;
                yards.UnionWith(from y in Enumerable.Range(origin.Y - 1, height + 2) from x in Enumerable.Range(origin.X - 1, width + 2) select new Cell(x, y));
                map.Places[$"{set.Name}_0"] = new Cell(origin.X + (width / 2), origin.Y + (height / 2));
                break;
            }
        }
    }

    // Rock one tile across, left where the corridor splits a mass of it, is no more than a sliver of wall, so it goes.
    private void Thicken(MapState map)
    {
        for (int y = 2; y < map.Height - 1; y++)
        {
            for (int x = 1; x < map.Width - 1; x++)
            {
                if (map.GroundAt(new Cell(x, y)) == Ground.CaveWall && map.GroundAt(new Cell(x - 1, y)) == Ground.Cave && map.GroundAt(new Cell(x + 1, y)) == Ground.Cave)
                {
                    map.SetGround(new Cell(x, y), Ground.Cave);
                }
            }
        }
    }

    // What can be walked to from a tile on a floor.
    private HashSet<Cell> Reach(MapState map, Cell from, Ground on)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell side in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(side) && map.GroundAt(side) == on && !map.IsBlocked(side) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }

    // The foot of the stair up, below a room, which leads back out to the forest.
    private Cell Descend(MapState map, int x, int y)
    {
        Fill(map, x, y, 2, 1, Ground.Plating);
        map.Warps.Add(Way(new Cell(x, y), "forest", new Cell(40, 9)));
        map.Warps.Add(Way(new Cell(x + 1, y), "forest", new Cell(40, 9)));
        return map.Places["spawn"] = new Cell(x, y - 2);
    }

    private string Gadget(int floor, Random random)
        => floor >= 3 && random.Next(2) == 0 ? "steam_trap" : "saw_trap";

    /// <inheritdoc />
    public MapState Interior(string id, int tier, Cell outside)
    {
        if (tier == 0)
        {
            return Tent(id, outside);
        }

        (int width, int height) = tier switch
        {
            1 => (12, 9),
            2 => (15, 11),
            _ => (19, 13),
        };

        MapState map = Blank(id, width, height, Ground.Void);
        Fill(map, 1, 0, width - 2, 2, Ground.Wall);
        Fill(map, 1, 2, width - 2, height - 3, Ground.Floor);
        int door = width / 2;
        map.SetGround(new Cell(door, height - 1), Ground.Floor);
        map.Warps.Add(new Warp { From = new Cell(door, height - 1), Map = catalog.MapOf("settlement"), To = outside });
        map.Places["spawn"] = new Cell(door, height - 2);
        map.Places["middle"] = new Cell(door, height / 2);

        Put(map, new Cell(1, 2), ObjectKind.Bed, "bed");

        if (id == "home")
        {
            Put(map, new Cell(2, 2), ObjectKind.Bed, "bed");
            map.Objects[map.Index(new Cell(width - 2, 2))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        }

        if (tier >= 1)
        {
            // The rug lies in the middle of the floor, which is an even number of tiles wide in a cabin, and stops short of the chair.
            Fill(map, door - 1 - tier, height / 2, 3 + (2 * tier) - (width % 2 == 0 ? 1 : 0), 1 + tier, Ground.Rug);
            Put(map, new Cell(door - 1, 2), ObjectKind.Scenery, "shelf");
            Put(map, new Cell(width - 3, height - 4), ObjectKind.Scenery, "table");
            Put(map, new Cell(width - 4, height - 4), ObjectKind.Scenery, "chair");
        }

        if (tier >= 2)
        {
            Put(map, new Cell(door + 2, 2), ObjectKind.Scenery, "fireplace");
            Put(map, new Cell(1, height - 2), ObjectKind.Scenery, "barrel");
            Put(map, new Cell(width - 2, height - 2), ObjectKind.Scenery, "flower_pot");
        }

        if (tier >= 3)
        {
            Put(map, new Cell(1, height - 3), ObjectKind.Scenery, "crate");
            Put(map, new Cell(width - 5, 2), ObjectKind.Scenery, "shelf");
        }

        return map;
    }

    // The inside of a tent is a peaked shape of canvas round a groundsheet, with a bedroll and nothing else.
    private MapState Tent(string id, Cell outside)
    {
        MapState map = Blank(id, 5, 6, Ground.Void);
        map.Tent = true;
        map.SetGround(new Cell(2, 0), Ground.Wall);
        Fill(map, 1, 1, 3, 1, Ground.Wall);
        Fill(map, 0, 2, 5, 3, Ground.Wall);
        Fill(map, 1, 2, 3, 3, Ground.Dirt);
        map.SetGround(new Cell(2, 5), Ground.Dirt);
        map.Warps.Add(new Warp { From = new Cell(2, 5), Map = catalog.MapOf("settlement"), To = outside });
        // Whoever comes in stands at the foot of the bedroll, in line with the way out: straight on is the bed and straight back is the door.
        map.Places["spawn"] = new Cell(2, 4);
        map.Places["middle"] = new Cell(3, 3);
        Put(map, new Cell(2, 2), ObjectKind.Bed, "sleeping_bag");
        return map;
    }

    /// <inheritdoc />
    public MapState Greenhouse(Cell outside)
    {
        MapState map = Blank("greenhouse", 16, 12, Ground.Void);
        Fill(map, 1, 0, 14, 2, Ground.Wall);
        Fill(map, 1, 2, 14, 9, Ground.Floor);
        Fill(map, 2, 3, 12, 7, Ground.Dirt);
        map.SetGround(new Cell(8, 11), Ground.Floor);
        map.Warps.Add(new Warp { From = new Cell(8, 11), Map = catalog.MapOf("settlement"), To = outside });
        map.Places["spawn"] = new Cell(8, 10);

        // Pots and casks stand along the boards round the beds, clear of every bed's near side from at least one tile.
        foreach ((int x, string piece) in (ReadOnlySpan<(int, string)>)[(1, "potted_fern"), (2, "flower_pot"), (7, "flower_pot"), (8, "potted_fern"), (13, "barrel"), (14, "potted_fern")])
        {
            Put(map, new Cell(x, 2), ObjectKind.Scenery, piece);
        }

        foreach ((int x, int y, string piece) in (ReadOnlySpan<(int, int, string)>)[(1, 6, "flower_pot"), (14, 6, "flower_pot"), (1, 10, "barrel"), (14, 10, "potted_fern")])
        {
            Put(map, new Cell(x, y), ObjectKind.Scenery, piece);
        }

        return map;
    }

    /// <inheritdoc />
    public MapState Shelter(string id, Cell outside)
    {
        bool coop = id == "coop";
        int width = coop ? 12 : 16;
        int height = coop ? 11 : 12;
        MapState map = Blank(id, width, height, Ground.Void);
        Fill(map, 1, 0, width - 2, 2, Ground.Wall);
        Fill(map, 1, 2, width - 2, height - 3, Ground.Floor);
        Cell door = new(width / 2, height - 1);
        map.SetGround(door, Ground.Floor);
        map.Warps.Add(new Warp { From = door, Map = catalog.MapOf("settlement"), To = outside });
        map.Places["spawn"] = new Cell(door.X, door.Y - 1);

        // Fittings stand along the walls, so that the middle is left to the animals.
        (int X, int Y, string Piece)[] fittings = coop
            ? [(1, 2, "hay_rack"), (3, 2, "nest_box"), (4, 2, "nest_box"), (5, 2, "nest_box"), (8, 2, "water_trough"), (10, 2, "feed_sack"), (1, 9, "hay_bale"), (10, 9, "barrel"), (10, 8, "crate")]
            : [(1, 2, "hay_rack"), (2, 2, "hay_rack"), (5, 2, "milk_churn"), (6, 2, "milk_churn"), (10, 2, "water_trough"), (13, 2, "hay_bale"), (14, 2, "hay_bale"), (1, 10, "feed_sack"), (2, 10, "barrel"), (14, 10, "hay_bale"), (14, 9, "crate")];

        foreach ((int x, int y, string piece) in fittings)
        {
            Put(map, new Cell(x, y), ObjectKind.Scenery, piece);
        }

        return map;
    }

    // Rooms are dug in a snake through six parts of the floor, the first at the bottom, and joined in turn by passages.
    private void Halls(MapState map, int floor, Random random)
    {
        bool mirrored = random.Next(2) == 0;
        List<(int X, int Y, int Width, int Height)> rooms = [];

        foreach ((int column, int row) in (ReadOnlySpan<(int, int)>)[(0, 1), (1, 1), (2, 1), (2, 0), (1, 0), (0, 0)])
        {
            int width = random.Next(5, 9);
            int height = random.Next(4, 8);
            int x = 1 + ((mirrored ? 2 - column : column) * 10) + random.Next(0, 10 - width);
            int y = 1 + (row * 11) + random.Next(0, 10 - height);
            rooms.Add((x, y, width, height));
            Fill(map, x, y, width, height, Ground.Sandstone);
        }

        for (int index = 1; index < rooms.Count; index++)
        {
            Passage(map, rooms[index - 1], rooms[index]);
        }

        // One more passage across the middle, so that there is often a second way round.
        if (random.Next(2) == 0)
        {
            Passage(map, rooms[1], rooms[4]);
        }

        Knock(map);
        (int X, int Y, int Width, int Height) first = rooms[0];
        Cell spawn = Arrive(map, first.X + (first.Width / 2) - 1, first.Y + first.Height);
        Dictionary<Cell, int> paces = Distances(map, spawn);
        List<Cell> far = [.. rooms.Skip(1).Select(room => new Cell(room.X + (room.Width / 2), room.Y + (room.Height / 2))).OrderByDescending(cell => paces[cell])];
        Put(map, far[0], ObjectKind.LadderDown, "barrow_stair");

        if (floor == 5)
        {
            Put(map, far[1], ObjectKind.Treasure, "chest");
        }

        Cell[] floors = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => map.GroundAt(cell) == Ground.Sandstone)];
        bool Within(Cell cell, (int X, int Y, int Width, int Height) room) => cell.X >= room.X && cell.X < room.X + room.Width && cell.Y >= room.Y && cell.Y < room.Y + room.Height;
        bool Free(Cell cell) => map.GroundAt(cell) == Ground.Sandstone && map.ObjectAt(cell) is null && Math.Abs(cell.X - spawn.X) + Math.Abs(cell.Y - spawn.Y) >= 5
            && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4);

        List<Cell> passages = [.. floors.Where(cell => Free(cell) && !rooms.Any(room => Within(cell, room)))];

        for (int strip = 2 + (floor / 3); strip > 0 && passages.Count > 0; strip--)
        {
            Cell at = passages[random.Next(passages.Count)];
            string kind = Snare(floor, random);

            // A trap lies right across a passage, so there is no walking round it.
            bool level = map.GroundAt(new Cell(at.X - 1, at.Y)) == Ground.Sandstone && map.GroundAt(new Cell(at.X + 1, at.Y)) == Ground.Sandstone;

            foreach (Cell cell in (Cell[])[at, level ? new Cell(at.X, at.Y + 1) : new Cell(at.X + 1, at.Y), level ? new Cell(at.X, at.Y - 1) : new Cell(at.X - 1, at.Y)])
            {
                if (Free(cell))
                {
                    Put(map, cell, ObjectKind.Trap, kind);
                }
            }
        }

        List<Cell> inside = [.. floors.Where(cell => rooms.Skip(1).Any(room => Within(cell, room)))];

        for (int snare = 2 + (floor / 2); snare > 0; snare--)
        {
            Cell at = inside[random.Next(inside.Count)];

            if (Free(at))
            {
                Put(map, at, ObjectKind.Trap, Snare(floor, random));
            }
        }

        List<Cell> sides = [.. floors.Where(cell => rooms.Any(room => Within(cell, room)) && Walled(map, cell, Ground.SandWall))];
        Furnish(map, random, sides, 4, ObjectKind.Scenery, "brazier");
        Furnish(map, random, sides, 2, ObjectKind.Scenery, "sarcophagus");
        Furnish(map, random, sides, 6 + (floor / 2), ObjectKind.Urn, "urn");
        Stage(map, new Random(random.Next()), Ground.Sandstone, 3, [.. catalog.SetPieces["barrow"]], [], cell => rooms.Any(room => Within(cell, room)));
    }

    // The tenth floor: a landing, a short passage and the pillared hall where the king waits.
    private void Hall(MapState map, Random random)
    {
        Fill(map, 6, 2, 20, 12, Ground.Sandstone);

        foreach ((int x, int y) in (ReadOnlySpan<(int, int)>)[(9, 5), (21, 5), (9, 9), (21, 9)])
        {
            Fill(map, x, y, 2, 2, Ground.SandWall);
        }

        Fill(map, 15, 14, 2, 3, Ground.Sandstone);
        Fill(map, 12, 17, 8, 5, Ground.Sandstone);
        Arrive(map, 15, 22);
        map.Places["throne"] = new Cell(15, 4);

        foreach (Cell cell in (Cell[])[new(15, 15), new(16, 15)])
        {
            Put(map, cell, ObjectKind.Trap, "spike_trap");
        }

        foreach (Cell cell in (Cell[])[new(13, 7), new(18, 7), new(12, 10), new(19, 10), new(15, 11), new(16, 11)])
        {
            Put(map, cell, ObjectKind.Trap, "flame_trap");
        }

        foreach (Cell cell in (Cell[])[new(6, 2), new(25, 2), new(6, 13), new(25, 13), new(12, 17), new(19, 17)])
        {
            Put(map, cell, ObjectKind.Scenery, "brazier");
        }

        foreach (Cell cell in (Cell[])[new(9, 2), new(12, 2), new(19, 2), new(22, 2)])
        {
            Put(map, cell, ObjectKind.Scenery, "sarcophagus");
        }

        List<Cell> sides = [.. Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => cell.Y <= 13 && map.GroundAt(cell) == Ground.Sandstone && Walled(map, cell, Ground.SandWall))];
        Furnish(map, random, sides, 8, ObjectKind.Urn, "urn");
    }

    // Digs the niche the stair up stands in, below a room, and returns where one steps off it.
    private Cell Arrive(MapState map, int x, int y)
    {
        Fill(map, x, y, 2, 1, Ground.Sandstone);
        map.Warps.Add(Way(new Cell(x, y), "dunes", new Cell(35, 6)));
        map.Warps.Add(Way(new Cell(x + 1, y), "dunes", new Cell(35, 6)));
        return map.Places["spawn"] = new Cell(x, y - 2);
    }

    private void Passage(MapState map, (int X, int Y, int Width, int Height) from, (int X, int Y, int Width, int Height) to)
        => Corridor(map, from, to, Ground.Sandstone);

    // Rooms and passages that all but meet leave slivers of wall between them, which fall in.
    private void Knock(MapState map)
    {
        bool Open(int x, int y) => map.GroundAt(new Cell(x, y)) == Ground.Sandstone;

        for (bool fell = true; fell;)
        {
            fell = false;

            foreach (Cell cell in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => !Open(cell.X, cell.Y)))
            {
                if ((Open(cell.X - 1, cell.Y) && Open(cell.X + 1, cell.Y)) || (Open(cell.X, cell.Y - 1) && Open(cell.X, cell.Y + 1)))
                {
                    map.SetGround(cell, Ground.Sandstone);
                    fell = true;
                }
            }
        }
    }

    // A passage two wide from the middle of one room to the middle of another, along and then up or down.
    private void Corridor(MapState map, (int X, int Y, int Width, int Height) from, (int X, int Y, int Width, int Height) to, Ground floor)
    {
        (int x, int y) = (from.X + (from.Width / 2) - 1, from.Y + (from.Height / 2) - 1);
        (int endX, int endY) = (to.X + (to.Width / 2) - 1, to.Y + (to.Height / 2) - 1);
        Fill(map, Math.Min(x, endX), y, Math.Abs(endX - x) + 2, 2, floor);
        Fill(map, endX, Math.Min(y, endY), 2, Math.Abs(endY - y) + 2, floor);
    }

    private string Snare(int floor, Random random)
        => floor >= 3 && random.Next(3) == 0 ? "flame_trap" : "spike_trap";

    private bool Walled(MapState map, Cell at, Ground wall)
        => ((Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)]).Any(cell => map.GroundAt(cell) == wall);

    // How many steps it is to each tile that can be walked to.
    private Dictionary<Cell, int> Distances(MapState map, Cell from)
    {
        Dictionary<Cell, int> paces = new() { [from] = 0 };
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell cell))
        {
            foreach (Cell side in (Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
            {
                if (!map.IsBlocked(side) && paces.TryAdd(side, paces[cell] + 1))
                {
                    next.Enqueue(side);
                }
            }
        }

        return paces;
    }

    // Solid things are only stood where they cut nothing off.
    private void Furnish(MapState map, Random random, List<Cell> spots, int count, ObjectKind kind, string item)
    {
        Cell spawn = map.Places["spawn"];
        int open = Distances(map, spawn).Count;

        for (int attempt = 0; attempt < count * 20 && count > 0; attempt++)
        {
            Cell cell = spots[random.Next(spots.Count)];

            // Nothing solid is stood against another, which could hem one in where no blow reaches it.
            bool crowded = Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.ObjectAt(new Cell(cell.X + x, cell.Y + y)) is { Kind: ObjectKind.Urn or ObjectKind.Scenery or ObjectKind.Treasure }));

            if (crowded || map.ObjectAt(cell) is not null || Math.Abs(cell.X - spawn.X) + Math.Abs(cell.Y - spawn.Y) < 4 || map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4))
            {
                continue;
            }

            Put(map, cell, kind, item);

            if (Distances(map, spawn).Count == open - 1)
            {
                open--;
                count--;
            }
            else
            {
                map.Remove(cell);
            }
        }
    }

    // The settlement backs on to hills: a ridge of uneven depth along the north, broken only where the road goes up to the mine, with rock right up to the road on both sides so that nothing grows beside it in the pass. It stops short of every house plot.
    private void Ridge(MapState map, int seed)
    {
        float phase = seed % 100;

        // The pass has square shoulders on both sides; elsewhere the brink wanders in short, uneven runs, since long ones read as a wall.
        int[] depths = [.. Enumerable.Range(0, map.Width).Select(x => x is >= 27 and <= 36 ? 3
            : Math.Clamp((int)MathF.Round(2.9f + (0.9f * MathF.Sin((x * 0.7f) + phase)) + (0.6f * MathF.Sin((x * 0.29f) + (phase * 2.3f))) + (0.45f * MathF.Sin((x * 1.9f) + (phase * 0.7f)))), 2, 4))];

        // A notch or spur a single column wide would be all rim and no face.
        for (int x = 1; x < map.Width - 1; x++)
        {
            if (depths[x] != depths[x - 1] && depths[x] != depths[x + 1] && x is not (>= 27 and <= 36))
            {
                depths[x] = depths[x - 1];
            }
        }

        for (int x = 0; x < map.Width; x++)
        {
            if (x is not (31 or 32))
            {
                Fill(map, x, 0, 1, depths[x], Ground.Cliff);
            }
        }
    }

    // A lake in the south east drains by two brooks, to the east and to the south, and a spring pool lies in the west.
    private void Waters(MapState map)
    {
        Pool(map, 43, 41, 6, 3);
        Pool(map, 46, 43, 3, 2);
        Pool(map, 15, 14, 2, 1);
        Trace(map, 1, Ground.Water, [new(48, 39), new(49, 37), new(55, 37), new(58, 36), new(63, 35)]);
        Trace(map, 2, Ground.Water, [new(42, 43), new(41, 45), new(39, 47)]);
    }

    // The old field: squarish enough to farm, with its corners worn off and its edges wandering.
    private void Field(MapState map)
    {
        Fill(map, 10, 29, 16, 13, Ground.Dirt);
        Fill(map, 8, 31, 20, 9, Ground.Dirt);
        Fill(map, 9, 30, 18, 11, Ground.Dirt);
        Fill(map, 11, 28, 7, 1, Ground.Dirt);
        Fill(map, 28, 33, 1, 4, Ground.Dirt);
    }

    // Four roads wind in to a rounded green, and footpaths run from them past the house plots and down to the ranch.
    private void Ways(MapState map)
    {
        Oval(map, 32, 24, 6, 3, Ground.Path);
        Oval(map, 32, 25, 4, 4, Ground.Path);
        Trace(map, 2, Ground.Path, [new(0, 23), new(4, 23), new(8, 25), new(13, 26), new(18, 25), new(22, 23), new(27, 23)]);
        Trace(map, 2, Ground.Path, [new(36, 24), new(40, 23), new(43, 21), new(47, 21), new(51, 22), new(55, 23), new(63, 23)]);
        Trace(map, 2, Ground.Path, [new(31, 0), new(31, 8), new(32, 13), new(33, 16), new(32, 19), new(31, 21)]);
        Trace(map, 2, Ground.Path, [new(31, 28), new(30, 31), new(30, 35), new(31, 38), new(32, 41), new(31, 44), new(31, 46)]);
        Trace(map, 2, Ground.Path, [new(21, 17), new(21, 19), new(23, 21), new(27, 23)]);
        Trace(map, 1, Ground.Path, [new(30, 12), new(27, 11), new(23, 11), new(17, 12), new(12, 11), new(8, 12), new(4, 11)]);
        Trace(map, 1, Ground.Path, [new(33, 11), new(37, 12), new(40, 11), new(43, 11)]);
        Trace(map, 1, Ground.Path, [new(55, 23), new(55, 11), new(50, 11)]);
        Trace(map, 1, Ground.Path, [new(55, 11), new(58, 11)]);
        Trace(map, 1, Ground.Path, [new(49, 23), new(48, 27), new(50, 33), new(51, 35), new(51, 38)]);
    }

    // Lays ground from point to point, each step sharing a side with the last so that nothing is joined only corner to corner. A path that meets water crosses it on planks.
    private void Trace(MapState map, int width, Ground ground, Cell[] way)
    {
        for (int leg = 1; leg < way.Length; leg++)
        {
            Cell from = way[leg - 1];
            Cell to = way[leg];
            int across = Math.Abs(to.X - from.X);
            int down = Math.Abs(to.Y - from.Y);
            (int x, int y) = (from.X, from.Y);

            for (int sideways = 0, downward = 0; ;)
            {
                for (int row = y; row < y + width; row++)
                {
                    for (int column = x; column < x + width; column++)
                    {
                        Cell cell = new(column, row);

                        if (map.Contains(cell))
                        {
                            map.SetGround(cell, ground == Ground.Path && map.GroundAt(cell) is Ground.Water or Ground.Bridge ? Ground.Bridge : ground);
                        }
                    }
                }

                if (sideways == across && downward == down)
                {
                    break;
                }

                if (downward == down || (sideways < across && (sideways + 0.5f) / across < (downward + 0.5f) / down))
                {
                    x += Math.Sign(to.X - from.X);
                    sideways++;
                }
                else
                {
                    y += Math.Sign(to.Y - from.Y);
                    downward++;
                }
            }
        }
    }

    // The wall of trees round the map, which bulges into it here and thins there on the west, east and south, so that no side is ruled.
    private void Treeline(MapState map, int seed, Func<Cell, bool> reserved)
    {
        float phase = seed % 100;

        int Depth(int along, float side)
            => Math.Clamp((int)MathF.Round(1.8f + (1.2f * MathF.Sin((along * 0.55f) + phase + side)) + MathF.Sin((along * 0.23f) + (side * 3))), 1, 4);

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Cell cell = new(x, y);
                bool edge = x == 0 || y == 0 || x == map.Width - 1 || y == map.Height - 1;
                bool deep = x < Depth(y, 0) || x >= map.Width - Depth(y, 2) || y >= map.Height - Depth(x, 4);

                if (map.GroundAt(cell) is not (Ground.Water or Ground.Bridge) && !Shades(map, cell, Ground.Cliff) && (edge || (deep && !reserved(cell))))
                {
                    Put(map, cell, ObjectKind.Scenery, Native(map));
                }
            }
        }
    }

    // Land only a boat comes near is flooded or wooded, so forage cannot come up there; no dice, so all else lies as before.
    private void Seal(MapState map)
    {
        Cell[] Beside(Cell at) => [new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)];
        bool Land(Cell cell) => map.Contains(cell) && map.GroundAt(cell) is not (Ground.Water or Ground.Cliff) && map.BuildingAt(cell) is null && map.ObjectAt(cell) is not { Kind: ObjectKind.Scenery };

        HashSet<Cell> reached = [.. map.Warps.Select(warp => warp.From)];
        Queue<Cell> queue = new(reached);

        while (queue.TryDequeue(out Cell at))
        {
            foreach (Cell next in Beside(at))
            {
                if (Land(next) && reached.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        foreach (Cell cut in Enumerable.Range(0, map.Width * map.Height).Select(map.CellAt).Where(cell => Land(cell) && !reached.Contains(cell)).ToList())
        {
            if (Beside(cut).All(side => map.GroundAt(side) == Ground.Water))
            {
                map.Remove(cut);
                map.SetGround(cut, Ground.Water);
            }
            else
            {
                Put(map, cut, ObjectKind.Scenery, Native(map));
            }
        }
    }

    // Picks where the groves stand: spread apart, and only where there is room.
    private List<Cell> Groves(MapState map, Random random, int count, Func<Cell, bool> reserved)
    {
        List<Cell> groves = [];

        for (int attempt = 0; attempt < count * 100 && groves.Count < count; attempt++)
        {
            Cell cell = new(random.Next(3, map.Width - 3), random.Next(3, map.Height - 3));

            if (!reserved(cell) && groves.All(grove => Math.Abs(grove.X - cell.X) + Math.Abs(grove.Y - cell.Y) >= 8))
            {
                groves.Add(cell);
            }
        }

        return groves;
    }

    // Whether a tree's crown, which reaches four rows above its foot and a column to either side, would hang over some ground.
    private bool Shades(MapState map, Cell cell, Ground ground)
        => Enumerable.Range(-4, 5).Any(y => Enumerable.Range(-1, 3).Any(x => map.GroundAt(new Cell(cell.X + x, cell.Y + y)) == ground));

    private bool Beside(MapState map, Cell cell, Ground ground, int reach)
        => Enumerable.Range(-reach, (reach * 2) + 1).Any(y => Enumerable.Range(-reach, (reach * 2) + 1).Any(x => map.Contains(new Cell(cell.X + x, cell.Y + y)) && map.GroundAt(new Cell(cell.X + x, cell.Y + y)) == ground));

    private MapState Blank(string id, int width, int height, Ground ground)
        => new() { Id = id, Width = width, Height = height, Tiles = [.. Enumerable.Repeat((byte)ground, width * height)] };

    private void Fill(MapState map, int x, int y, int width, int height, Ground ground)
    {
        for (int row = y; row < y + height; row++)
        {
            for (int column = x; column < x + width; column++)
            {
                map.SetGround(new Cell(column, row), ground);
            }
        }
    }

    // Pools lie about a flooded floor, though never so as to cut off any of it from the way in.
    private void Flood(MapState map, Random random)
    {
        int poured = 0;

        for (int attempt = 0; attempt < 40 && poured < 4; attempt++)
        {
            Cell centre = new(random.Next(4, map.Width - 4), random.Next(4, 16));

            // The corridor up from the way in is left dry.
            if (Math.Abs(centre.X - 15) < 5)
            {
                continue;
            }

            List<(Cell Cell, Ground Ground)> before = [.. from y in Enumerable.Range(centre.Y - 2, 5) from x in Enumerable.Range(centre.X - 3, 7) select (new Cell(x, y), map.GroundAt(new Cell(x, y)))];
            HashSet<Cell> reached = Walkable(map, new Cell(15, 20));
            Pool(map, centre.X, centre.Y, 2, 1);
            reached.RemoveWhere(cell => map.GroundAt(cell) != Ground.Cave);

            if (reached.IsSubsetOf(Walkable(map, new Cell(15, 20))))
            {
                poured++;
                continue;
            }

            foreach ((Cell cell, Ground ground) in before)
            {
                map.SetGround(cell, ground);
            }
        }
    }

    // The bare floor that can be walked to from a tile of it.
    private HashSet<Cell> Walkable(MapState map, Cell from)
    {
        HashSet<Cell> reached = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell side in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (map.Contains(side) && map.GroundAt(side) == Ground.Cave && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached;
    }

    private void Pool(MapState map, int centerX, int centerY, int radiusX, int radiusY)
        => Oval(map, centerX, centerY, radiusX, radiusY, Ground.Water);

    private void Oval(MapState map, int centerX, int centerY, int radiusX, int radiusY, Ground ground)
    {
        // A true oval leaves a small pool shaped like a cross, so water also takes most of the corners, unevenly.
        bool wet = ground is Ground.Water or Ground.Chasm;
        // A pond of any size bulges and pinches its own way, so that no two are one shape.
        bool wobbles = ground == Ground.Water && radiusX >= 3 && radiusY >= 2;
        float lean = (centerX * 1.7f) + (centerY * 0.9f);
        float ripple = (centerX * 0.6f) + (centerY * 2.3f);

        for (int row = centerY - radiusY - 1; row <= centerY + radiusY + 1; row++)
        {
            for (int column = centerX - radiusX - 1; column <= centerX + radiusX + 1; column++)
            {
                float dx = MathF.Abs(column - centerX);
                float dy = MathF.Abs(row - centerY);
                float around = MathF.Atan2((row - centerY) / (float)Math.Max(1, radiusY), (column - centerX) / (float)Math.Max(1, radiusX));
                float swell = wobbles ? 1 + (0.17f * MathF.Sin((2 * around) + lean)) + (0.13f * MathF.Sin((3 * around) + ripple)) : 1;
                bool within = MathF.Pow(dx / ((radiusX + 0.3f) * swell), 2) + MathF.Pow(dy / ((radiusY + 0.3f) * swell), 2) <= 1;
                bool shore = wet && ((column * 5) + (row * 11)) % 4 != 0 && MathF.Pow(dx / ((radiusX + 0.45f) * swell), 2.6f) + MathF.Pow(dy / ((radiusY + 0.45f) * swell), 2.6f) <= 1;
                // The middle stays wet however the rim wanders.
                bool heart = wobbles && MathF.Pow(dx / radiusX, 2) + MathF.Pow(dy / radiusY, 2) <= 0.6f;

                if (within || shore || heart)
                {
                    map.SetGround(new Cell(column, row), ground);
                }
            }
        }
    }

    // Set down over whatever was there.
    private void Put(MapState map, Cell cell, ObjectKind kind, string item)
        => map.SetDown(cell, new MapObject { Kind = kind, Item = item, Health = 1 });

    // The one kind of tree that grows wild in an area, by its kind of country.
    private string Native(MapState map)
        => catalog.Biomes[map.Id].Tree;

    // What walls an area in, by its kind of country.
    private string Wall(MapState map)
        => catalog.Biomes[map.Id].Wall ?? catalog.Biomes[map.Id].Tree;

    private void Border(MapState map, string sprite)
    {
        for (int row = 0; row < map.Height; row++)
        {
            for (int column = 0; column < map.Width; column++)
            {
                Cell cell = new(column, row);

                if ((row == 0 || column == 0 || row == map.Height - 1 || column == map.Width - 1) && map.GroundAt(cell) != Ground.Water)
                {
                    Put(map, cell, ObjectKind.Scenery, sprite);
                }
            }
        }
    }

    // A way to a place, whose tile is given in the coordinates the place was authored in and set down on the map the place is part of.
    private Warp Way(Cell from, string area, Cell at)
        => new() { From = from, Map = catalog.MapOf(area), To = catalog.Spot(area, at.X, at.Y) };

    // A way to the country just inside the edge of a place, which once the place is grown is the edge of the whole area.
    private Warp Gate(Cell from, string area, Cell at)
        => new() { From = from, Map = catalog.MapOf(area), To = catalog.Entry(area, at.X, at.Y) };

    private void Exit(MapState map, Cell[] exits, string target, Cell arrive, Cell[] blocked, string? obstacle)
    {
        for (int index = 0; index < exits.Length; index++)
        {
            map.Remove(exits[index]);
            bool vertical = exits.Length > 1 && exits[0].Y == exits[1].Y;
            map.Warps.Add(Gate(exits[index], target, vertical ? new Cell(arrive.X + index, arrive.Y) : new Cell(arrive.X, arrive.Y + index)));
        }

        for (int index = 0; index < blocked.Length; index++)
        {
            map.Objects[map.Index(blocked[index])] = new MapObject { Kind = ObjectKind.Obstacle, Item = obstacle!, Health = index == 0 ? 1 : 0 };
        }
    }

    // What bars a way is pictured wider than the way, so it takes a column more on either side, which keeps the picture centred where it was.
    private MapState Broadened(MapState map)
    {
        foreach (IGrouping<string, Cell> gate in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle).GroupBy(pair => pair.Value.Item, pair => map.CellAt(pair.Key)).ToList())
        {
            int left = gate.Min(cell => cell.X);
            int right = gate.Max(cell => cell.X);

            if (right - left >= 2)
            {
                continue;
            }

            foreach (Cell side in gate.Select(cell => cell.Y).Distinct().SelectMany(row => (Cell[])[new(left - 1, row), new(right + 1, row)]))
            {
                if (map.Contains(side) && map.GroundAt(side) != Ground.Void && map.BuildingAt(side) is null && !map.Warps.Any(warp => warp.From == side))
                {
                    MapObject? cut = map.ObjectAt(side) is { Kind: ObjectKind.Scenery, IsWide: true } wall ? wall : null;
                    Cell anchor = map.Anchor(side);
                    map.SetDown(side, new MapObject { Kind = ObjectKind.Obstacle, Item = gate.Key, Health = 0 });

                    // A bush of the tree wall that reached in from beside the barrier leaves no gap in the wall.
                    foreach (Cell bare in Enumerable.Range(0, cut?.Width ?? 0).Select(step => anchor with { X = anchor.X + step }).Where(cell => map.ObjectAt(cell) is null))
                    {
                        string low = (catalog.Biomes.GetValueOrDefault(map.AreaAt(bare))?.Underwood ?? underwood)[0];
                        Put(map, bare, ObjectKind.Scenery, map.GroundAt(bare) == Ground.Water ? shallows[0] : low);
                    }
                }
            }
        }

        return map;
    }

    private void Scatter(MapState map, Random random, int count, Func<Cell, bool> reserved, Func<MapObject> make)
    {
        for (int attempt = 0; attempt < count * 20 && count > 0; attempt++)
        {
            Cell cell = new(random.Next(1, map.Width - 1), random.Next(1, map.Height - 1));

            if (!reserved(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && map.GroundAt(cell) != Ground.Water && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4))
            {
                MapObject made = make();

                if (((made.IsTree || made.IsWide) && !map.Fits(cell, made)) || Enumerable.Range(1, made.Width - 1).Any(step => reserved(cell with { X = cell.X + step })))
                {
                    continue;
                }

                map.Objects[map.Index(cell)] = made;
                count--;
            }
        }
    }

    private void Flowers(MapState map, Random random)
    {
        string[] finds = ["daffodil", "wild_mushroom", "blackberry", "mint_herb"];
        Scatter(map, random, 6, cell => map.GroundAt(cell) != Ground.Grass, () => new MapObject { Kind = ObjectKind.Forage, Item = finds[random.Next(finds.Length)], Health = 1 });
    }

    // Patches of tall grass, drawn by their own chance so that nothing else a seed lays out is moved by them.
    private void Meadows(MapState map, int seed, int patches, Func<Cell, bool> reserved)
    {
        Random random = new((seed * 31) + map.Width + (patches * 977));
        bool Taken(Cell cell) => reserved(cell) || map.GroundAt(cell) != Ground.Grass || cell.X < 2 || cell.Y < 2 || cell.X >= map.Width - 2 || cell.Y >= map.Height - 2;

        for (int patch = 0; patch < patches; patch++)
        {
            Cell middle = new(random.Next(3, map.Width - 3), random.Next(3, map.Height - 3));

            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    Cell cell = new(middle.X + x, middle.Y + y);

                    if (random.Next(3) > 0 && !Taken(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 4))
                    {
                        map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Weed, Item = "tall_grass", Health = 1 };
                    }
                }
            }
        }
    }

    // Floors with a landing chest, and the way in, are always plain.
    private string Theme(int floor, Random random)
    {
        if (floor < 2 || floor % 5 == 0 || random.Next(100) >= 32)
        {
            return "";
        }

        List<string> themes = ["grotto", "fossil"];

        if (floor >= 3)
        {
            themes.Add("infested");
            themes.Add("flooded");
        }

        if (floor >= 4)
        {
            themes.Add("clockwork");
        }

        if (floor >= 6)
        {
            themes.Add("crystal");
        }

        return themes[random.Next(themes.Count)];
    }

    private MapObject Ore(int floor, Random random)
    {
        int roll = random.Next(100);

        if (catalog.Depths.LastOrDefault(depth => floor >= depth.From) is { } stratum && random.Next(100) < stratum.Mythril)
        {
            return new MapObject { Kind = ObjectKind.Ore, Item = "ore_mythril", Health = 8 };
        }

        string ore = floor switch
        {
            > 10 when roll < 30 => "ore_crystal",
            > 10 when roll < 75 => "ore_gold",
            > 10 when roll < 90 => "ore_iron",
            >= 10 when roll < 15 => "ore_crystal",
            >= 8 when roll < 45 => "ore_gold",
            >= 4 when roll < 70 => "ore_iron",
            _ => "ore_copper",
        };

        return new MapObject { Kind = ObjectKind.Ore, Item = ore, Health = ore == "ore_copper" ? 3 : ore == "ore_iron" ? 4 : 5 };
    }
}
