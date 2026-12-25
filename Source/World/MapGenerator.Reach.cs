namespace Markwardt.TownSim;

/// <summary>The stops that only a ferry reaches.</summary>
internal sealed partial class MapGenerator
{
    /// <inheritdoc />
    public MapState Delta(int seed)
    {
        Random random = new(seed + 301);
        MapState map = Blank("delta", 56, 40, Ground.Water);
        Oval(map, 28, 16, 24, 11, Ground.Sand);
        Oval(map, 28, 15, 21, 9, Ground.Mud);
        Oval(map, 28, 14, 17, 7, Ground.Grass);

        // Two channels cut the delta into three, each crossed by a bridge.
        foreach ((int channel, int north, int south) in ((int, int, int)[])[(19, -1, 1), (37, 1, 1)])
        {
            // Each runs straight under its bridge and wanders off from there.
            for (int y = 6; y < 25; y++)
            {
                int beyond = y < 14 ? 14 - y : y > 16 ? y - 16 : 0;
                Fill(map, channel + (Math.Min(beyond / 3, 2) * (y < 14 ? north : south)), y, 2, 1, Ground.Water);
            }

            Fill(map, channel, 14, 2, 3, Ground.Bridge);
        }

        // The pier runs out from the south shore, and a track leads up from it.
        Fill(map, 27, 25, 3, 9, Ground.Bridge);
        Fill(map, 28, 14, 2, 11, Ground.Path);
        Fill(map, 12, 15, 32, 2, Ground.Path);
        Cell post = new(31, 24);
        Raise(map, post, "ferry_post", "delta_landing");
        map.Places["spawn"] = new Cell(post.X, post.Y + 1);
        map.Places["landing"] = new Cell(post.X, post.Y + 1);

        map.WindRoads(seed);

        Place(map, "reed_bed_0", new Cell(28, 7), 10, "reeds", ObjectKind.Weed);
        Place(map, "reed_bed_1", new Cell(10, 18), 8, "reeds", ObjectKind.Weed);
        Place(map, "willow_stand_0", new Cell(15, 11), 3, "tree_willow", ObjectKind.Tree);
        Place(map, "willow_stand_1", new Cell(42, 11), 3, "tree_willow", ObjectKind.Tree);
        Place(map, "net_yard_0", new Cell(23, 21), 4, "rock", ObjectKind.Rock);
        Place(map, "bush_yard_0", new Cell(35, 21), 4, "bush", ObjectKind.Bush);

        bool Reserved(Cell cell) => map.GroundAt(cell) is not (Ground.Grass or Ground.Mud or Ground.Sand) || Near(map, cell, 2);
        string[] wild = ["watercress", "cattail", "water_chestnut", "cattail"];
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = wild[random.Next(wild.Length)], Health = 1 });
        Scatter(map, random, 10, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = "tree_willow", Health = 6 });
        Scatter(map, random, 30, Reserved, () => new MapObject { Kind = ObjectKind.Weed, Item = "reeds", Health = 1 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(8, 17), ObjectKind.Treasure, "chest");
        Unwall(map);
        return map;
    }

    /// <inheritdoc />
    public MapState Fjord(int seed)
    {
        Random random = new(seed + 509);
        MapState map = Blank("fjord", 60, 40, Ground.Water);
        Oval(map, 30, 14, 27, 13, Ground.Snow);
        Oval(map, 9, 11, 7, 10, Ground.Bluff);
        Oval(map, 7, 21, 4, 3, Ground.Bluff);
        Oval(map, 52, 14, 6, 9, Ground.Bluff);
        Oval(map, 48, 7, 5, 4, Ground.Bluff);
        Oval(map, 30, 7, 12, 4, Ground.Alpine);
        Oval(map, 38, 18, 5, 3, Ground.Ice);
        Oval(map, 22, 15, 3, 2, Ground.Water);
        Oval(map, 30, 25, 5, 2, Ground.Shingle);

        // The pier runs out into the water, and a track of trodden snow leads up from it.
        Fill(map, 29, 26, 3, 9, Ground.Bridge);
        Fill(map, 29, 12, 2, 14, Ground.Path);
        Fill(map, 12, 13, 36, 2, Ground.Path);
        Cell post = new(33, 24);
        Raise(map, post, "ferry_post", "fjord_landing");
        map.Places["spawn"] = new Cell(post.X, post.Y + 1);
        map.Places["landing"] = new Cell(post.X, post.Y + 1);

        map.WindRoads(seed);

        Place(map, "pine_stand_0", new Cell(18, 9), 5, "tree_snow", ObjectKind.Tree);
        Place(map, "pine_stand_1", new Cell(44, 9), 5, "tree_snow", ObjectKind.Tree);
        Place(map, "drying_rack_0", new Cell(24, 21), 4, "rock", ObjectKind.Rock);
        Place(map, "frost_nook_0", new Cell(36, 8), 4, "bush", ObjectKind.Bush);

        bool Reserved(Cell cell) => map.GroundAt(cell) is not (Ground.Snow or Ground.Alpine) || Near(map, cell, 2);
        string[] wild = ["frostberry", "spruce_tips", "pine_nut", "ice_bloom", "frostberry"];
        Scatter(map, random, 14, Reserved, () => new MapObject { Kind = ObjectKind.Forage, Item = wild[random.Next(wild.Length)], Health = 1 });
        Scatter(map, random, 40, Reserved, () => new MapObject { Kind = ObjectKind.Tree, Item = "tree_snow", Health = 6 });
        Scatter(map, random, 6, Reserved, () => new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 });
        Scatter(map, random, 3, Reserved, () => new MapObject { Kind = ObjectKind.DigSpot, Item = "dig_spot", Health = 1 });
        Put(map, new Cell(14, 16), ObjectKind.Treasure, "chest");
        Unwall(map);
        // Laid after all else, which the drift of the trodden tracks moves nothing of.
        Waver(map, false, 13, 13, 27, Ground.Snow, seed);
        Waver(map, false, 13, 32, 45, Ground.Snow, seed);
        Waver(map, true, 29, 15, 24, Ground.Snow, seed);
        return map;
    }

    // The post of a stop, and the tile below it that whoever steps off the ferry arrives on.
    private void Raise(MapState map, Cell post, string sprite, string stop)
    {
        map.Objects[map.Index(post)] = new MapObject { Kind = ObjectKind.Scenery, Item = sprite, Health = 1, Text = stop };
        map.Places["stop_" + stop] = post;
    }

    // A few things of one kind gathered round a tile, kept as a named place.
    private void Place(MapState map, string name, Cell middle, int count, string item, ObjectKind kind)
    {
        map.Places[name] = middle;

        for (int index = 0; index < count; index++)
        {
            // Bushes are two tiles wide, so they stand twice as far apart.
            int apart = kind == ObjectKind.Bush ? 2 : 1;
            Cell cell = new(middle.X + (((index % 3) - 1) * apart), middle.Y + (index / 3) - 1);

            MapObject made = new() { Kind = kind, Item = item, Health = kind == ObjectKind.Tree ? 6 : kind == ObjectKind.Rock ? 2 : 1 };

            if (map.Contains(cell) && map.GroundAt(cell) is Ground.Grass or Ground.Mud or Ground.Sand or Ground.Snow or Ground.Alpine && map.ObjectAt(cell) is null && (!(made.IsTree || made.IsWide) || map.Fits(cell, made)))
            {
                map.Objects[map.Index(cell)] = made;
            }
        }
    }

    private bool Near(MapState map, Cell cell, int reach)
        => map.Places.Values.Any(place => Math.Abs(place.X - cell.X) <= reach && Math.Abs(place.Y - cell.Y) <= reach) || map.Warps.Any(warp => warp.From == cell);
}
