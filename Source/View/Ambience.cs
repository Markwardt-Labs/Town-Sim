namespace Markwardt.TownSim;

/// <summary>The small comings and goings of a map that only make it feel alive: smoke from chimneys, dust and ripples at every step, petals and leaves on the wind, drops from a watering can, a puff of dirt where a seed goes in and an item hopping up when it is picked up. Nothing here is state, so each machine draws its own.</summary>
internal interface IAmbience
{
    /// <summary>Forgets everything seen of a map.</summary>
    void Clear();

    /// <summary>Notes a tree that may let go of petals or leaves.</summary>
    /// <param name="node">The picture of the tree.</param>
    /// <param name="sprite">The name of the picture.</param>
    /// <param name="season">The season.</param>
    void Canopy(Sprite2D node, string sprite, Season season);

    /// <summary>Lets time pass, starting what the map is doing.</summary>
    /// <param name="layer">The node the effects are put in, which sorts them with everything else.</param>
    /// <param name="state">The game.</param>
    /// <param name="map">The map being shown.</param>
    /// <param name="waters">Where that map's open water is, which ripples keep to.</param>
    /// <param name="playerId">This machine's player.</param>
    /// <param name="view">The area seen, in pixels.</param>
    /// <param name="delta">The seconds since the last call.</param>
    void Step(Node2D layer, GameState state, MapState map, IWaters waters, string playerId, Rect2 view, float delta);
}

/// <inheritdoc />
internal sealed class Ambience(IArt art) : IAmbience
{
    // The mouth of each engine's exhaust in its 48 pixel cell, facing down, left, right and up, with the ground at (24, 46).
    private readonly Dictionary<string, Vector2[]> exhausts = new()
    {
        ["tractor"] = [new(12, 11), new(8, 11), new(39, 11), new(14, 10)],
        ["strider"] = [new(36, 10), new(38, 11), new(9, 11), new(35, 12)],
    };

    private readonly Dictionary<string, float> puffing = [];
    private readonly Dictionary<string, bool> airborne = [];
    private IReadOnlyList<Texture2D> clouds = [];
    private readonly Random random = new();
    private readonly Dictionary<string, (Vector2 Last, float Walked, bool Left)> walkers = [];
    private readonly Dictionary<string, int> swings = [];
    private readonly Dictionary<string, int> pack = [];
    private readonly Dictionary<string, int> counted = [];
    private readonly Dictionary<int, string> sown = [];
    private readonly List<(Sprite2D Node, bool Petals)> canopies = [];
    private readonly List<Effect> drifting = [];
    private readonly HashSet<string> present = [];
    private string owner = "";
    private string sownMap = "";
    private float smokeWait;
    private float driftWait;
    private float aetherWait;

    /// <inheritdoc />
    public void Clear()
    {
        walkers.Clear();
        puffing.Clear();
        airborne.Clear();
        swings.Clear();
        sown.Clear();
        sownMap = "";
        canopies.Clear();
        drifting.Clear();
    }

    /// <inheritdoc />
    public void Canopy(Sprite2D node, string sprite, Season season)
    {
        if (sprite == "tree_fruit_spring")
        {
            canopies.Add((node, true));
        }
        else if (sprite == "tree_oak_fall" || (sprite == "tree_fruit" && season == Season.Fall))
        {
            canopies.Add((node, false));
        }
    }

    /// <inheritdoc />
    public void Step(Node2D layer, GameState state, MapState map, IWaters waters, string playerId, Rect2 view, float delta)
    {
        present.Clear();

        foreach (PlayerState player in state.Players.Values.Where(player => player.Connected && player.Map == map.Id))
        {
            Walk(layer, map, waters, state.World.Season, "player:" + player.Id, new Vector2(player.X, player.Y), player.Facing, player.Moving && !player.Flying && player.Activity != PlayerActivity.Soaking, player.Mounted ? player.Ride : null);
            Engine(layer, player, delta);
            Swing(layer, map, player);
        }

        // One who has gone elsewhere is met afresh, so that coming back throws up nothing.
        foreach (string gone in airborne.Keys.Where(id => !state.Players.TryGetValue(id, out PlayerState? player) || !player.Connected || player.Map != map.Id).ToList())
        {
            airborne.Remove(gone);
        }

        foreach (VillagerState villager in state.Villagers.Values.Where(villager => villager.Arrived && villager.Map == map.Id))
        {
            Walk(layer, map, waters, state.World.Season, "villager:" + villager.Id, new Vector2(villager.X, villager.Y), villager.Facing, villager.Moving, null);
        }

        if (walkers.Count > present.Count)
        {
            foreach (string gone in walkers.Keys.Where(id => !present.Contains(id)).ToList())
            {
                walkers.Remove(gone);
            }
        }

        if (state.Players.TryGetValue(playerId, out PlayerState? self))
        {
            Pickups(layer, self);
        }

        Sow(layer, map);
        smokeWait -= delta;
        driftWait -= delta;
        aetherWait -= delta;

        if (map.Id.IsVault && aetherWait <= 0)
        {
            aetherWait = 0.25f;
            Aether(layer, map, view);
        }

        if (map.IsIndoors)
        {
            return;
        }

        // Above the clouds no leaf or petal falls; wisps of cloud blow past instead.
        if (map.Id == "skyholm")
        {
            if (driftWait <= 0)
            {
                driftWait = 1.2f;
                Wisp(layer, view);
            }

            return;
        }

        if (smokeWait <= 0)
        {
            smokeWait = 0.5f;
            Smoke(layer, state, map, view);
        }

        if (driftWait <= 0)
        {
            driftWait = 0.3f;
            Drift(layer, state.World.Season, view);
        }
    }

    private Vector2 Toward(Direction facing)
        => facing switch
        {
            Direction.Left => Vector2.Left,
            Direction.Right => Vector2.Right,
            Direction.Up => Vector2.Up,
            _ => Vector2.Down,
        };

    // Where a chimney's mouth is on a house or the tavern, from the corner of its picture.
    private IEnumerable<Vector2> Chimneys(string sprite)
    {
        if (sprite == "tavern")
        {
            return [new Vector2(23, 4), new Vector2(96, 8)];
        }

        if (sprite == "workshop")
        {
            return [new Vector2(14.5f, 5), new Vector2(23.5f, 11), new Vector2(64.5f, 3)];
        }

        string[] parts = sprite.Split('_');

        if (parts.Length != 3 || parts[0] != "house" || !int.TryParse(parts[2], out int tier))
        {
            return [];
        }

        Vector2[] stacks = tier switch { 1 => [new Vector2(58, 2)], 2 => [new Vector2(70.5f, 4)], 3 => [new Vector2(19.5f, 2), new Vector2(82.5f, 2)], _ => [] };

        return tier > 0 && parts[1] == "bram" ? [.. stacks, tier switch { 1 => new Vector2(16.5f, 4), 2 => new Vector2(20.5f, 4), _ => new Vector2(35.5f, 2) }] : stacks;
    }

    // A boiler breathes out of its pipe, faster under way, and a gyrocopter's rotor throws up dust as it leaves or meets the ground.
    private void Engine(Node2D layer, PlayerState player, float delta)
    {
        Vector2 feet = new Vector2(player.X, player.Y) * 16;

        // Only a change seen happen raises dust, not the first sight of one already aloft.
        if (airborne.TryGetValue(player.Id, out bool was) && was != player.Flying)
        {
            foreach (Vector2 way in (Vector2[])[new(-1, 0), new(1, 0), new(-0.7f, 0.5f), new(0.7f, 0.5f), new(-0.7f, -0.5f), new(0.7f, -0.5f)])
            {
                Cloud(layer, feet + (way * 9), way * 22, new Color(1, 1, 1));
            }
        }

        airborne[player.Id] = player.Flying;

        if (player.Driving is not { } driven || !exhausts.TryGetValue(driven, out Vector2[]? mouths))
        {
            return;
        }

        float left = puffing.GetValueOrDefault(player.Id) - delta;

        if (left <= 0)
        {
            left = player.Moving ? 0.22f : 0.9f;
            Vector2 mouth = mouths[(int)player.Facing] - new Vector2(24, 46);
            layer.AddChild(new Effect
            {
                Texture = art.Get("fx_puff"),
                Position = feet + mouth - new Vector2(0, 2),
                Drift = new Vector2(random.Next(-4, 5), -14),
                Life = 1.1f,
                Linger = 0.3f,
                Grow = 0.7f,
                Scale = new Vector2(0.65f, 0.65f),
                Modulate = new Color(0.8f, 0.8f, 0.85f, 0.95f),
                ZIndex = 5,
            });
        }

        puffing[player.Id] = left;
    }

    // A billow of dust that spreads through its three pictures as it goes.
    private void Cloud(Node2D layer, Vector2 at, Vector2 drift, Color tint)
    {
        if (clouds.Count == 0)
        {
            Rect2 strip = art.Region("fx_dust");
            clouds = [.. Enumerable.Range(0, 3).Select(frame => new AtlasTexture { Atlas = art.Sheet, Region = new Rect2(strip.Position + new Vector2(frame * 16, 0), new Vector2(16, 16)) })];
        }

        layer.AddChild(new Effect { Texture = clouds[0], Frames = clouds, Position = at - new Vector2(0, 5), Drift = drift, Life = 0.55f, Linger = 0.3f, Modulate = tint });
    }

    // A footstep is felt about every stride, and what it raises depends on the ground.
    private void Walk(Node2D layer, MapState map, IWaters waters, Season season, string id, Vector2 tiles, Direction facing, bool moving, string? ride)
    {
        present.Add(id);
        Vector2 feet = tiles * 16;
        (Vector2 last, float walked, bool left) = walkers.GetValueOrDefault(id, (feet, 0f, false));
        float step = feet.DistanceTo(last);

        // A jump across the map is a teleport, not a stride.
        walked = moving && step < 24 ? walked + step : 0;

        // A wheel marks the ground all the way along, where a foot only does at each step.
        if (walked >= ride switch { "velocipede" => 5, "tractor" => 6, "strider" => 16, _ => 14 })
        {
            walked = 0;
            left = !left;
            Ground ground = map.GroundAt(new Cell((int)MathF.Floor(tiles.X), (int)MathF.Floor(tiles.Y)));
            Tread(layer, waters, feet, facing, ground);
            Print(layer, feet, facing, left, ground, map.Snowbound(season, map.AreaAt(tiles.X, tiles.Y)), ride);

            // The heavy machines raise a cloud of their own where the ground is loose.
            if (ride is "tractor" or "strider" && left && ground is Ground.Dirt or Ground.Path or Ground.Sand or Ground.Dune)
            {
                Cloud(layer, feet - (Toward(facing) * 10), new Vector2(random.Next(-4, 5), -6), new Color(1, 1, 1, 0.8f));
            }
        }

        walkers[id] = (feet, walked, left);
    }

    private void Tread(Node2D layer, IWaters waters, Vector2 feet, Direction facing, Ground ground)
    {
        Vector2 at = feet - (Toward(facing) * 4);

        switch (ground)
        {
            case Ground.Dirt:
                Dust(layer, at, new Color(0.92f, 0.78f, 0.6f));
                break;
            case Ground.Path:
                Dust(layer, at, new Color(0.98f, 0.88f, 0.7f));
                break;
            case Ground.Sand or Ground.Dune or Ground.Shingle:
                Dust(layer, at, new Color(0.95f, 0.87f, 0.66f));
                break;
            case Ground.Scree or Ground.Ash:
                Dust(layer, at, new Color(0.8f, 0.76f, 0.74f));
                break;
            case Ground.Mud:
                Dust(layer, at, new Color(0.32f, 0.26f, 0.22f));
                break;
            case Ground.Snow or Ground.Ice:
                Dust(layer, at, new Color(0.96f, 0.98f, 1));
                break;
            case Ground.Water:
                // A boat leaves a wake astern.
                layer.AddChild(new Ripple(art, waters) { Position = waters.Clear(feet - (Toward(facing) * 12) + new Vector2(0, 2), new Vector2(6, 3), 12), Life = 0.9f, Linger = 0.2f, Grow = 1.8f, Modulate = new Color(0.85f, 0.95f, 1) });
                break;
            case Ground.Spring or Ground.Onsen:
                layer.AddChild(new Ripple(art, waters) { Position = waters.Clear(feet + new Vector2(0, -0.5f), new Vector2(3, 2), 8), Life = 0.6f, Linger = 0.1f, Grow = 1.8f, Scale = new Vector2(0.5f, 0.5f), Modulate = new Color(0.85f, 0.95f, 1) });
                break;
            // Brine stands in a skin over flat ground, with no banks to keep to.
            case Ground.Brine:
                layer.AddChild(new Effect { Texture = art.Get("fx_ripple"), Position = feet + new Vector2(0, -0.5f), Life = 0.6f, Linger = 0.1f, Grow = 1.8f, Scale = new Vector2(0.5f, 0.5f), Modulate = new Color(0.85f, 0.95f, 1) });
                break;
        }
    }

    // Snow and sand keep the print of each foot for a while. A print is sorted as though it lay a tile further up, so that whoever walks over it is drawn on top.
    private void Print(Node2D layer, Vector2 feet, Direction facing, bool left, Ground ground, bool snowbound, string? ride)
    {
        Color? tint = ground == Ground.Snow || (snowbound && ground is Ground.Grass or Ground.Alpine or Ground.Heath or Ground.Sand) ? new Color(0.42f, 0.52f, 0.76f)
            : ground is Ground.Sand or Ground.Dune ? new Color(0.55f, 0.4f, 0.22f)
            : null;

        if (tint is not { } shade)
        {
            return;
        }

        Vector2 way = Toward(facing);
        string mark = ride switch { "horse" => "fx_hoof", "velocipede" => "fx_wheel", "tractor" => "fx_tread", "strider" => "fx_stomp", _ => "fx_print" };
        // Wheels run in one line, or one to each side; feet fall to one side and then the other.
        float aside = ride switch { "velocipede" => 0, "tractor" => 7, "strider" => 5, _ => 3 };
        Vector2 across = new(-way.Y, way.X);
        Vector2 beside = across * (ride == "tractor" ? aside : left ? aside : -aside);
        Vector2 sunk = new(0, 16);
        // A tractor leaves both its treads at once.
        foreach (Vector2 at in ride == "tractor" ? [beside, -beside] : (Vector2[])[beside])
        {
            layer.AddChild(new Effect
            {
                Texture = art.Get(way.X == 0 ? mark : mark + "_side"),
                Position = (feet + at - (way * 3) - new Vector2(0, 2)).Round() - sunk,
                Offset = sunk,
                Life = 9,
                Linger = 6,
                Modulate = shade,
            });
        }
    }

    private void Dust(Node2D layer, Vector2 at, Color tint, float size = 0.7f)
        => layer.AddChild(new Effect
        {
            Texture = art.Get("fx_mote"),
            Position = at + new Vector2(random.Next(-2, 3), random.Next(-1, 2)),
            Drift = new Vector2(random.Next(-4, 5), -5),
            Life = 0.5f,
            Linger = 0.05f,
            Grow = 1.1f,
            Scale = new Vector2(size, size),
            Modulate = tint,
        });

    // A tool swung makes a mark where it lands: water falls from a can's spout and a hoe throws up dirt.
    private void Swing(Node2D layer, MapState map, PlayerState player)
    {
        bool known = swings.TryGetValue(player.Id, out int before);
        swings[player.Id] = player.Swings;

        if (!known || before == player.Swings)
        {
            return;
        }

        Vector2 way = Toward(player.Facing);
        Vector2 feet = new Vector2(player.X, player.Y) * 16;
        string tool = new ActorStatus { Held = player.Held }.Tool;

        if (tool == "watering_can")
        {
            for (int drop = 0; drop < 6; drop++)
            {
                layer.AddChild(new Effect
                {
                    Texture = art.Get("fx_drop"),
                    Position = feet + (way * 9) + new Vector2(random.Next(-2, 3), -11),
                    Drift = (way * (10 + random.Next(14))) + new Vector2(random.Next(-8, 9), -10),
                    Gravity = 120,
                    Life = 0.35f + (random.NextSingle() * 0.15f),
                    Linger = 0.2f,
                    ZIndex = 4,
                    // Each splashes where it comes down.
                    Ended = landed => layer.AddChild(new Effect { Texture = art.Get("fx_ripple"), Position = landed, Life = 0.25f, Linger = 0.05f, Grow = 1.4f, Scale = new Vector2(0.3f, 0.3f), Modulate = new Color(0.75f, 0.9f, 1) }),
                });
            }
        }
        else if (tool == "hoe")
        {
            Cell under = map.Underfoot(player.X, player.Y);
            Cell target = new(under.X + (int)way.X, under.Y + (int)way.Y);

            for (int puff = 0; puff < 3; puff++)
            {
                Dust(layer, new Vector2((target.X * 16) + 8, (target.Y * 16) + 11), new Color(0.58f, 0.42f, 0.3f), 0.9f);
            }

            // Clods of earth are tossed back toward whoever swings.
            for (int clod = 0; clod < 4; clod++)
            {
                layer.AddChild(new Effect
                {
                    Texture = art.Get("fx_clod"),
                    Position = new Vector2((target.X * 16) + 5 + (clod * 2), (target.Y * 16) + 9),
                    Drift = (way * -(8 + random.Next(16))) + new Vector2(random.Next(-22, 23), -(34 + random.Next(30))),
                    Gravity = 230,
                    Life = 0.34f + (random.NextSingle() * 0.12f),
                    Linger = 0.26f,
                    ZIndex = 4,
                });
            }
        }
    }

    // A crop that turns up in soil that had none throws up a puff of dirt, whoever sowed it; what stood when the map was first seen is only remembered.
    private void Sow(Node2D layer, MapState map)
    {
        bool known = sownMap == map.Id;
        sownMap = map.Id;

        if (sown.Count > map.Soil.Count)
        {
            foreach (int gone in sown.Keys.Where(index => !map.Soil.ContainsKey(index)).ToList())
            {
                sown.Remove(gone);
            }
        }

        foreach ((int index, SoilState soil) in map.Soil)
        {
            if (soil.Crop is null)
            {
                sown.Remove(index);
            }
            else if (sown.TryAdd(index, soil.Crop) && known)
            {
                Cell cell = map.CellAt(index);

                for (int puff = 0; puff < 2; puff++)
                {
                    Dust(layer, new Vector2((cell.X * 16) + 8, (cell.Y * 16) + 11), new Color(0.58f, 0.42f, 0.3f), 0.8f);
                }
            }
        }
    }

    // Whatever the farmer has more of than a moment ago hops up in front of them.
    private void Pickups(Node2D layer, PlayerState self)
    {
        counted.Clear();

        foreach (ItemStack? slot in self.Inventory)
        {
            if (slot is not null)
            {
                counted[slot.Item] = counted.GetValueOrDefault(slot.Item) + slot.Count;
            }
        }

        if (owner == self.Id)
        {
            int hops = 0;

            foreach ((string item, int count) in counted)
            {
                if (count > pack.GetValueOrDefault(item) && hops < 3 && art.Has("item_" + item))
                {
                    layer.AddChild(new Effect
                    {
                        Texture = art.Get("item_" + item),
                        Position = new Vector2(self.X * 16, (self.Y * 16) - 18),
                        Drift = new Vector2(0, -55),
                        Gravity = 150,
                        Life = 0.85f,
                        Linger = 0.5f,
                        Delay = hops * 0.12f,
                        Visible = hops == 0,
                        ZIndex = 8,
                        Scale = new Vector2(0.7f, 0.7f),
                    });
                    hops++;
                }
            }
        }

        owner = self.Id;
        pack.Clear();

        foreach ((string item, int count) in counted)
        {
            pack[item] = count;
        }
    }

    // Hearths are lit of an evening, through the winter and on a wet day.
    private void Smoke(Node2D layer, GameState state, MapState map, Rect2 view)
    {
        if (state.Phase != DayPhase.Evening && state.World.Season != Season.Winter && state.World.Weather == Weather.Sunny)
        {
            return;
        }

        Rect2 near = view.Grow(40);

        foreach (BuildingState building in map.Buildings)
        {
            Vector2 size = art.Region(building.Sprite).Size;
            Vector2 corner = new(((building.X + (building.Width / 2f)) * 16) - (size.X / 2), ((building.Y + building.Height) * 16) - size.Y);

            foreach (Vector2 mouth in Chimneys(building.Sprite))
            {
                if (near.HasPoint(corner + mouth))
                {
                    layer.AddChild(new Effect
                    {
                        Texture = art.Get("fx_puff"),
                        Position = corner + mouth + new Vector2(random.Next(-1, 2), 0),
                        Drift = new Vector2(4, -9),
                        Wobble = 3,
                        Phase = random.NextSingle() * MathF.Tau,
                        Life = 2.8f,
                        Linger = 0.3f,
                        Grow = 0.45f,
                        Scale = new Vector2(0.5f, 0.5f),
                        ZIndex = 6,
                    });
                }
            }
        }
    }

    // Motes of spent aether hang in the Undervault, and its old pipes still let off steam.
    private void Aether(Node2D layer, MapState map, Rect2 view)
    {
        Vector2 at = view.Position + new Vector2(random.NextSingle() * view.Size.X, random.NextSingle() * view.Size.Y);

        if (map.GroundAt(new Cell((int)MathF.Floor(at.X / 16), (int)MathF.Floor(at.Y / 16))) is Ground.Plating or Ground.Water)
        {
            layer.AddChild(new Effect
            {
                Texture = art.Get("fx_sparkle"),
                Position = at,
                Drift = new Vector2(0, -3),
                Wobble = 4,
                Phase = random.NextSingle() * MathF.Tau,
                Life = 3.2f,
                Linger = 1.2f,
                Scale = new Vector2(0.45f, 0.45f),
                Modulate = new Color(0.55f, 0.95f, 0.88f, 0.7f),
                ZIndex = 6,
            });
        }

        Vector2[] vents = [.. map.Objects.Where(pair => pair.Value.Item == "pipe_stack").Select(pair => map.CellAt(pair.Key)).Select(cell => new Vector2((cell.X * 16) + 8, (cell.Y * 16) - 4)).Where(view.HasPoint)];

        if (vents.Length > 0 && random.Next(4) == 0)
        {
            layer.AddChild(new Effect
            {
                Texture = art.Get("fx_puff"),
                Position = vents[random.Next(vents.Length)],
                Drift = new Vector2(1, -8),
                Wobble = 2,
                Phase = random.NextSingle() * MathF.Tau,
                Life = 1.8f,
                Linger = 0.4f,
                Grow = 0.4f,
                Scale = new Vector2(0.4f, 0.4f),
                Modulate = Colors.White with { A = 0.6f },
                ZIndex = 6,
            });
        }
    }

    // Blossom petals in spring and fallen leaves in the fall let go of a tree now and then, and are carried a little by the wind as they sink.
    private void Wisp(Node2D layer, Rect2 view)
        => layer.AddChild(new Effect
        {
            Texture = art.Get("cloud_wisp_" + random.Next(3)),
            Position = view.Position + new Vector2((random.NextSingle() * view.Size.X) - 32, random.NextSingle() * view.Size.Y),
            Drift = new Vector2(14 + (random.NextSingle() * 10), 0),
            Life = 7,
            Linger = 2.5f,
            Modulate = new Color(1, 1, 1, 0.85f),
            ZIndex = 6,
        });

    private void Drift(Node2D layer, Season season, Rect2 view)
    {
        canopies.RemoveAll(canopy => !GodotObject.IsInstanceValid(canopy.Node));
        drifting.RemoveAll(effect => !GodotObject.IsInstanceValid(effect));

        if (drifting.Count >= 24 || season is not (Season.Spring or Season.Fall))
        {
            return;
        }

        Rect2 near = view.Grow(16);
        List<(Sprite2D Node, bool Petals)> candidates = [.. canopies.Where(canopy => canopy.Petals == (season == Season.Spring) && near.HasPoint(canopy.Node.Position))];

        if (candidates.Count == 0)
        {
            return;
        }

        (Sprite2D tree, bool petals) = candidates[random.Next(candidates.Count)];
        float height = tree.Texture?.GetHeight() ?? 48;
        Color[] leaves = [new Color(0.96f, 0.56f, 0.2f), new Color(0.86f, 0.36f, 0.16f), new Color(0.96f, 0.8f, 0.28f), new Color(0.66f, 0.36f, 0.16f)];
        Effect piece = new()
        {
            Texture = art.Get(petals ? "fx_petal" : "fx_fall_leaf"),
            Position = tree.Position + new Vector2(random.Next(-14, 15), -(height * (0.3f + (random.NextSingle() * 0.4f)))),
            Drift = new Vector2(random.Next(-2, 9), petals ? 9 : 13),
            Wobble = petals ? 5 : 8,
            Phase = random.NextSingle() * MathF.Tau,
            Life = 3.4f,
            Linger = 2.4f,
            ZIndex = 6,
            Modulate = petals ? Colors.White : leaves[random.Next(leaves.Length)],
        };
        layer.AddChild(piece);
        drifting.Add(piece);
    }
}
