namespace Markwardt.TownSim;

/// <summary>Enemies: where they appear, how they chase, and how blows land both ways.</summary>
internal partial interface ICombat
{
    /// <summary>Adds an enemy.</summary>
    /// <param name="context">The game.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    void Spawn(ISimContext context, string kind, MapState map, Cell cell);

    /// <summary>Lays a mimic on a tile, shut and still until someone comes too near or strikes it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    void Ambush(ISimContext context, MapState map, Cell cell);

    /// <summary>Tells whether a wall or a rock stands between a farmer and an enemy, so that no blow can pass.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="enemy">The enemy, on the farmer's map.</param>
    /// <returns>Whether something is in the way.</returns>
    bool Shielded(ISimContext context, PlayerState player, EnemyState enemy);

    /// <summary>Adds several enemies on free tiles away from the players.</summary>
    /// <param name="context">The game.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="map">The map.</param>
    /// <param name="count">How many.</param>
    /// <param name="area">The area they are to come up in, or null for the whole map.</param>
    /// <returns>How many found a place.</returns>
    int Scatter(ISimContext context, string kind, MapState map, int count, string? area = null);

    /// <summary>Now and then makes a champion of one of the monsters on a floor.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The floor.</param>
    void Crown(ISimContext context, MapState map);

    /// <summary>Makes an enemy a champion: tougher, fiercer and with more to lose.</summary>
    /// <param name="enemy">The enemy.</param>
    void Promote(EnemyState enemy);

    /// <summary>Swings a sword in the direction the player faces.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="power">The damage.</param>
    /// <param name="reach">How far it hits, in tiles.</param>
    /// <param name="spread">How narrow it is: -1 hits all around, nearer 1 only straight ahead.</param>
    /// <returns>Whether it hit anything.</returns>
    bool Strike(ISimContext context, PlayerState player, int power, float reach = 1.8f, float spread = 0.35f);

    /// <summary>Hurts everything near an explosion, players included.</summary>
    /// <param name="context">The game.</param>
    /// <param name="owner">Who set it off, or null if they have left.</param>
    /// <param name="map">The map.</param>
    /// <param name="x">The middle, in tiles.</param>
    /// <param name="y">The middle, in tiles.</param>
    /// <param name="radius">The reach, in tiles.</param>
    void Blast(ISimContext context, PlayerState? owner, string map, float x, float y, float radius);

    /// <summary>Hurts one enemy, felling it if that is enough.</summary>
    /// <param name="context">The game.</param>
    /// <param name="owner">Who the deed counts for.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="power">The damage.</param>
    void Wound(ISimContext context, PlayerState owner, EnemyState enemy, int power);

    /// <summary>Takes an enemy off the field alive, which clears a floor as felling it would but counts as no kill.</summary>
    /// <param name="context">The game.</param>
    /// <param name="enemy">The enemy.</param>
    void Capture(ISimContext context, EnemyState enemy);

    /// <summary>Breaks an urn, which may hold a find, nothing or a spirit.</summary>
    /// <param name="context">The game.</param>
    /// <param name="owner">Who broke it, or null if they have left.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    void Smash(ISimContext context, PlayerState? owner, MapState map, Cell target);

    /// <summary>Moves the enemies and lets them hit, and springs the floor traps.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed partial class Combat(ILibrary library, IMovement movement, ISkills skills, IEnemyMoves moves, IWards wards) : ICombat
{
    private readonly List<(EnemyState Enemy, float X, float Y)> outside = [];

    /// <inheritdoc />
    public void Spawn(ISimContext context, string kind, MapState map, Cell cell)
    {
        int others = Math.Max(0, context.Active.Count() - 1);
        int health = context.Catalog.Enemies[kind].Health * (4 + (3 * others)) / 4;
        context.State.Enemies.Add(new EnemyState
        {
            Id = context.State.World.NextId++,
            Kind = kind,
            Map = map.Id,
            X = cell.X + 0.5f,
            Y = cell.Y + 0.6f,
            Health = health,
            Vigor = health,
            Fierce = context.Catalog.ScriptOf(kind) is null ? 0 : 8 * others,
        });
    }

    /// <inheritdoc />
    public void Ambush(ISimContext context, MapState map, Cell cell)
    {
        Spawn(context, "mimic", map, cell);
        context.State.Enemies[^1].Dozing = EnemyState.Lying;
    }

    /// <inheritdoc />
    public int Scatter(ISimContext context, string kind, MapState map, int count, string? area = null)
    {
        int placed = 0;
        int attempts = count * 40;
        List<Cell> within = area is null ? [] : map.LandOf(area);

        if (area is not null && within.Count == 0)
        {
            return 0;
        }

        for (int attempt = 0; attempt < attempts && placed < count; attempt++)
        {
            Cell cell = area is null ? new Cell(context.Random.Next(1, map.Width - 1), context.Random.Next(1, map.Height - 1)) : within[context.Random.Next(within.Count)];

            // Whoever is on the way down counts as much as whoever is there, so nothing comes up by the way in to a mine or the reef.
            bool doorstep = (map.Id.IsUnderground || map.Id is "reef" or "skyholm" || context.Catalog.Islands.Any(island => island.Id == map.Id)) && map.Places.TryGetValue("spawn", out Cell way) && Math.Abs(way.X - cell.X) + Math.Abs(way.Y - cell.Y) < 8;

            if (!doorstep && !map.IsBlocked(cell) && !context.Active.Any(player => player.Map == map.Id && MathF.Abs(player.X - cell.X) + MathF.Abs(player.Y - cell.Y) < 9))
            {
                Spawn(context, kind, map, cell);
                placed++;
            }
        }

        return placed;
    }

    /// <inheritdoc />
    public void Crown(ISimContext context, MapState map)
    {
        List<EnemyState> plain = [.. context.State.Enemies.Where(enemy => enemy.Map == map.Id && !enemy.Champion && !enemy.Disguised && !context.Catalog.Enemies[enemy.Kind].IsHeavy)];

        if (plain.Count == 0 || context.Random.Next(5) != 0)
        {
            return;
        }

        Promote(plain[context.Random.Next(plain.Count)]);
    }

    /// <inheritdoc />
    public void Promote(EnemyState enemy)
    {
        enemy.Champion = true;
        enemy.Health = enemy.Health * 5 / 2;
        enemy.Vigor = enemy.Health;
        enemy.Fierce += 25;
    }

    /// <inheritdoc />
    public bool Strike(ISimContext context, PlayerState player, int power, float reach = 1.8f, float spread = 0.35f)
        => Sweep(context, player, power, reach, spread, new Blow());

    /// <inheritdoc />
    public void Blast(ISimContext context, PlayerState? owner, string map, float x, float y, float radius)
    {
        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => enemy.Map == map).ToList())
        {
            float dx = enemy.X - x;
            float dy = enemy.Y - y;

            if (MathF.Sqrt((dx * dx) + (dy * dy)) > radius)
            {
                continue;
            }

            Rouse(enemy);
            enemy.Health -= 60;
            enemy.Hurt = 0.25f;
            context.Effect("hit", enemy.Map, enemy.X, enemy.Y - 0.4f);
            context.Effect("damage", enemy.Map, enemy.X, enemy.Y - 1, 60);

            if (enemy.Health <= 0)
            {
                Defeat(context, owner, enemy);
            }
        }

        foreach (PlayerState player in context.Active.Where(player => player.Map == map && player.Activity != PlayerActivity.Downed && player.Invulnerable <= 0).ToList())
        {
            float dx = player.X - x;
            float dy = player.Y - y;

            if (MathF.Sqrt((dx * dx) + (dy * dy)) <= radius - 0.5f)
            {
                Hurt(context, player, 20);
            }
        }
    }

    /// <inheritdoc />
    public void Wound(ISimContext context, PlayerState owner, EnemyState enemy, int power)
    {
        power = Soak(enemy, Plated(context, enemy, power));
        Rouse(enemy);
        enemy.Health -= power;
        enemy.Hurt = 0.25f;
        Mark(context, enemy, power);

        if (enemy.Health <= 0)
        {
            Defeat(context, owner, enemy);
        }
        else if (!enemy.Phased && context.Catalog.MiniBosses.FirstOrDefault(lair => lair.Kind == enemy.Kind)?.Phase is { } add && enemy.Health * 2 <= context.Catalog.Enemies[enemy.Kind].Health && context.State.Maps.TryGetValue(enemy.Map, out MapState? floor))
        {
            enemy.Phased = true;
            context.Sound("hit", enemy.Map, enemy.X, enemy.Y);

            foreach ((int x, int y) in ((int, int)[])[(-2, 0), (2, 0), (0, 2)])
            {
                Spawn(context, add, floor, floor.OpenNear(new Cell((int)enemy.X + x, (int)enemy.Y + y)));
            }
        }
    }

    /// <inheritdoc />
    public void Capture(ISimContext context, EnemyState enemy)
    {
        context.State.Enemies.Remove(enemy);
        Cleared(context, enemy.Map);
    }

    /// <inheritdoc />
    public void Smash(ISimContext context, PlayerState? owner, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.Urn } heap)
        {
            return;
        }

        // The same heaps of old scrap turn up where the makers' works break into the mine.
        if (map.Id.IsVault || heap.Item == "salvage")
        {
            Salvage(context, map, target);
            return;
        }

        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        context.Sound("smash", map.Id, target.X, target.Y);
        context.Effect("chip", map.Id, target.X + 0.5f, target.Y + 0.4f);
        context.State.World.Count("urns");
        int roll = context.Random.Next(100);

        if (roll < 6 && map.Id.IsBarrow && map.Id.FloorNumber >= 4)
        {
            Spawn(context, "urn_spirit", map, target);
            return;
        }

        string[] gems = ["amethyst", "topaz", "emerald"];
        (string Item, int Count)? find = roll switch
        {
            < 26 => ("coal", context.Random.Next(1, 3)),
            < 41 => ("bone", 1),
            < 51 => ("scarab_shell", 1),
            < 61 => ("linen_wrap", 1),
            < 65 => (gems[context.Random.Next(gems.Length)], 1),
            < 67 => ("ancient_coin", 1),
            _ => null,
        };

        if (find is { } held)
        {
            context.Drop(held.Item, held.Count, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }
    }

    // What a heap of the old works' scrap gives up, finer the deeper it lies; now and then something in it is still running.
    private void Salvage(ISimContext context, MapState map, Cell target)
    {
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        context.Sound("smash", map.Id, target.X, target.Y);
        context.Effect("chip", map.Id, target.X + 0.5f, target.Y + 0.4f);
        context.State.World.Count("urns");
        int roll = context.Random.Next(100);

        if (roll < 5)
        {
            Spawn(context, "cog_beetle", map, target);
            return;
        }

        int floor = map.Id.FloorNumber;
        (string Item, int Count)? find = roll switch
        {
            // The rarest thing a crate holds is some small thing its makers cherished, a finer one the deeper it lies.
            < 9 when roll >= 5 => (floor >= 7 ? "star_plate" : floor >= 4 ? (roll < 7 ? "tuning_fork" : "windup_dancer") : (roll < 7 ? "aurel_coin" : "glass_eye"), 1),
            < 35 => ("scrap_brass", context.Random.Next(1, 4)),
            < 55 => ("brass_cog", context.Random.Next(1, 3)),
            < 70 => ("coil_spring", context.Random.Next(1, 3)),
            < 80 when floor >= 4 => ("pressure_valve", 1),
            < 88 when floor >= 4 => ("piston_rod", 1),
            < 93 when floor >= 7 => ("aether_cell", 1),
            < 97 when floor >= 7 => ("logic_drum", 1),
            // What the deeper floors alone hold is made up with common parts above them.
            < 85 => ("scrap_brass", 2),
            < 97 => ("brass_cog", 1),
            97 => ("ancient_coin", 1),
            _ => ("coal", 2),
        };

        if (find is { } held)
        {
            context.Drop(held.Item, held.Count, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        List<PlayerState> players = [.. context.Active];
        context.State.TrapSeconds += seconds;
        Tend(context, seconds);
        Cure(context, seconds);
        Shatter(context, seconds);

        // Whoever is called comes once all have had their turn, so as not to change who is being gone through.
        List<(string Kind, MapState Map, Cell Cell)> called = [];

        // Nothing walks or flies into the settlement from outside it, so each beast outside is put back where it stood if it ended up in.
        outside.Clear();

        foreach (EnemyState beast in context.State.Enemies)
        {
            string area = context.State.AreaOf(beast);

            if (area != "settlement" && context.Live.Contains(area))
            {
                outside.Add((beast, beast.X, beast.Y));
            }
        }

        MapState current = null!;
        Action<PlayerState, int, string> strike = (player, damage, element) => Hurt(context, player, damage, Learned(context), element);
        Action<string, Cell> summon = (kind, cell) => called.Add((kind, current, cell));

        foreach (EnemyState enemy in context.State.Enemies)
        {
            if (!context.State.Maps.TryGetValue(enemy.Map, out MapState? map) || !context.IsLive(enemy))
            {
                continue;
            }

            EnemyInfo info = context.Catalog.Enemies[enemy.Kind];
            enemy.Hurt = MathF.Max(0, enemy.Hurt - seconds);
            Mend(enemy, info, enemy.Ailments.ContainsKey("poison") ? 0 : seconds);

            current = map;

            if (context.Catalog.ScriptOf(enemy.Kind) is { } script && enemy.Dozing == 0 && !enemy.Disguised)
            {
                Direct(context, map, enemy, script, players, seconds, summon);
            }

            if (enemy.PushX != 0 || enemy.PushY != 0)
            {
                Step(map, enemy, enemy.PushX * seconds, enemy.PushY * seconds);
                float decay = MathF.Max(0, 1 - (seconds * 9));
                enemy.PushX = MathF.Abs(enemy.PushX * decay) < 0.2f ? 0 : enemy.PushX * decay;
                enemy.PushY = MathF.Abs(enemy.PushY * decay) < 0.2f ? 0 : enemy.PushY * decay;
            }

            if (enemy.Disguised)
            {
                Spring(context, enemy, players);
                continue;
            }

            if (enemy.Dozing >= EnemyState.Guarding - 1 && players.Any(player => player.Map == enemy.Map && player.Activity != PlayerActivity.Downed && Distance(enemy, player) < 2.2f))
            {
                enemy.Dozing = 0;
                context.Effect("alarm", enemy.Map, enemy.X, enemy.Y - 1f);
            }

            if (enemy.Dozing > 0)
            {
                moves.Break(enemy);
                Doze(context, enemy, seconds);
                continue;
            }

            // A great beast does not flinch, so a crowd swinging at it cannot hold it still.
            if (enemy.Hurt > 0 && !info.IsHeavy)
            {
                moves.Break(enemy);
                continue;
            }

            PlayerState? target = null;
            float nearest = float.MaxValue;
            bool home = context.State.AreaOf(enemy) == "settlement";

            foreach (PlayerState player in players)
            {
                if (player.Map == enemy.Map && player.Activity != PlayerActivity.Downed && player.Activity != PlayerActivity.Sleeping && (home || context.State.AreaOf(player) != "settlement") && Distance(enemy, player) is float away && away < nearest)
                {
                    target = player;
                    nearest = away;
                }
            }

            current = map;

            if (moves.Busy(context, map, enemy, target, seconds, strike, summon))
            {
                continue;
            }

            // There is nowhere on the arena's sand to lie low.
            if (target is not null && (Distance(enemy, target) < 7 || enemy.Map == "arena"))
            {
                float dx = target.X - enemy.X;
                float dy = target.Y - enemy.Y;
                float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));
                Step(map, enemy, dx / length * info.Speed * seconds * Tempo(enemy), dy / length * info.Speed * seconds * Tempo(enemy));

                // A bite that was slipped, turned or soaked leaves nothing behind.
                if (length < 0.75f && target.Invulnerable <= 0 && Hurt(context, target, info.Damage * (100 + enemy.Fierce) / 100 * (100 - Weakness(enemy)) / 100, Learned(context), info.Element ?? ""))
                {
                    Infect(context, target, enemy);
                }

                continue;
            }

            enemy.DriftSeconds -= seconds;

            if (enemy.DriftSeconds <= 0)
            {
                enemy.DriftSeconds = 1 + (context.Random.NextSingle() * 2);
                enemy.DriftX = context.Random.Next(-1, 2) * info.Speed * 0.35f;
                enemy.DriftY = context.Random.Next(-1, 2) * info.Speed * 0.35f;
            }

            Step(map, enemy, enemy.DriftX * seconds, enemy.DriftY * seconds);
        }

        moves.Part(context, seconds, Step);

        foreach ((EnemyState enemy, float x, float y) in outside)
        {
            if (context.State.AreaOf(enemy) != "settlement")
            {
                continue;
            }

            (enemy.X, enemy.Y) = (x, y);
            (enemy.DriftX, enemy.DriftY) = (-enemy.DriftX, -enemy.DriftY);
            enemy.PushX = 0;
            enemy.PushY = 0;
            moves.Break(enemy);
        }

        foreach ((string kind, MapState map, Cell cell) in called)
        {
            Spawn(context, kind, map, cell);
        }

        moves.Fly(context, seconds, strike);

        foreach (PlayerState player in players.Where(player => player.Map.IsBarrow || player.Map.IsVault))
        {
            Trip(context, player);
        }
    }

    // Plates turn aside a share of every sword or arrow, and bombs, which do their own harm, go through them.
    private int Plated(ISimContext context, EnemyState enemy, int power, int pierce = 0)
        => (context.Catalog.Enemies[enemy.Kind].Armor + enemy.Plate) * (100 - pierce) / 100 is > 0 and int armor ? Math.Max(1, power * (100 - Math.Min(90, armor)) / 100) : power;

    // One that mends does so only once it has been left alone for a moment, so a steady attacker out-damages it.
    private void Mend(EnemyState enemy, EnemyInfo info, float seconds)
    {
        if (info.Mend <= 0 || enemy.Hurt > 0 || enemy.Vigor <= 0 || enemy.Health >= enemy.Vigor)
        {
            return;
        }

        enemy.Mended += info.Mend * seconds;
        int whole = (int)enemy.Mended;
        enemy.Mended -= whole;
        enemy.Health = Math.Min(enemy.Vigor, enemy.Health + whole);
    }

    // A volatile beast bursts when it falls, hurting whoever stands close, which a bow or a bomb thrown from afar spares.
    private void Burst(ISimContext context, EnemyState enemy, int hurt)
    {
        context.Effect("blast", enemy.Map, enemy.X, enemy.Y);
        context.Sound("blast", enemy.Map, enemy.X, enemy.Y);

        foreach (PlayerState near in context.Active.Where(player => player.Map == enemy.Map && player.Activity != PlayerActivity.Downed && player.Invulnerable <= 0 && MathF.Abs(player.X - enemy.X) + MathF.Abs(player.Y - enemy.Y) < 3))
        {
            Hurt(context, near, hurt);
        }
    }

    // The bestiary teaches about monsters, and nothing about traps or one's own bombs.
    private int Learned(ISimContext context)
        => context.Catalog.Lore(context.State.World, BookEffect.Guard);

    // Spikes, saws, flames and steam hurt whoever stands on them while they are sprung. A scarab ring turns the barrow's aside.
    private void Trip(ISimContext context, PlayerState player)
    {
        if (player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping || player.Invulnerable > 0 || (player.Ring == "scarab_ring" && player.Map.IsBarrow)
            || !context.State.Maps.TryGetValue(player.Map, out MapState? map))
        {
            return;
        }

        Cell under = map.Underfoot(player.X, player.Y);

        if (map.ObjectAt(under) is { Kind: ObjectKind.Trap } trap && under.TrapPhaseAt(context.State.TrapSeconds) == TrapPhase.Sprung)
        {
            Hurt(context, player, trap.Item is "flame_trap" or "steam_trap" ? 16 : 12);
        }
    }

    // What lies in wait stirs for whoever comes within reach of its lid, or strikes it from farther off.
    private void Spring(ISimContext context, EnemyState enemy, List<PlayerState> players)
    {
        PlayerState? near = players.FirstOrDefault(player => player.Map == enemy.Map && player.Activity != PlayerActivity.Downed && Distance(enemy, player) < 1.6f);

        if (near is null && enemy.Health >= enemy.Vigor)
        {
            return;
        }

        // A moment's pause with its mouth open, to draw a blade or step back.
        enemy.Dozing = 0;
        enemy.Hurt = 0.6f;
        context.Sound("hit", enemy.Map, enemy.X, enemy.Y);

        if (near is not null)
        {
            context.Toast(near.Id, "That chest has teeth!");
        }
    }

    // A sleeper murmurs now and then, so that players can tell it from one standing still.
    private void Doze(ISimContext context, EnemyState enemy, float seconds)
    {
        float left = MathF.Max(0, enemy.Dozing - seconds);

        if (left > 0 && (int)(left / 1.5f) != (int)(enemy.Dozing / 1.5f))
        {
            context.Effect("note", enemy.Map, enemy.X, enemy.Y - 0.8f);
        }

        enemy.Dozing = left;
    }

    // A blow wakes a guard; one hummed to sleep sleeps on, and a mimic springs by its own rule.
    private void Rouse(EnemyState enemy)
        => enemy.Dozing = enemy.Dozing >= EnemyState.Guarding - 1 && !enemy.Disguised ? 0 : enemy.Dozing;

    // A blow that a foe's shield swallows whole looks and sounds turned aside, as one on a farmer's does.
    private void Mark(ISimContext context, EnemyState enemy, int dealt)
    {
        if (dealt <= 0)
        {
            context.Effect("block", enemy.Map, enemy.X, enemy.Y - 0.4f);
            context.Sound("knock", enemy.Map, enemy.X, enemy.Y);
            return;
        }

        context.Effect("hit", enemy.Map, enemy.X, enemy.Y - 0.4f);
        context.Effect("damage", enemy.Map, enemy.X, enemy.Y - 1, dealt);
        context.Sound("hit", enemy.Map, enemy.X, enemy.Y);
    }

    private void Step(MapState map, EnemyState enemy, float dx, float dy)
    {
        // Flying things cross water and rocks.
        if (enemy.Kind is "cinder_bat" or "bat" or "wisp" or "ghost" or "shade" or "hawk" or "mosquito" or "urn_spirit" or "thunder_roc" or "petrel" or "vapor_wisp" or "gustling")
        {
            enemy.X = Math.Clamp(enemy.X + dx, 1, map.Width - 1);
            enemy.Y = Math.Clamp(enemy.Y + dy, 1, map.Height - 1);
        }
        else if (enemy.Kind is "sea_serpent" or "raider")
        {
            (enemy.X, enemy.Y) = movement.Move(map, enemy.X, enemy.Y, dx, dy, true);
        }
        // A salamander is as much at home in lava as out of it.
        else if (enemy.Kind == "salamander")
        {
            if (Swims(map, enemy.X + dx, enemy.Y))
            {
                enemy.X += dx;
            }

            if (Swims(map, enemy.X, enemy.Y + dy))
            {
                enemy.Y += dy;
            }
        }
        else
        {
            (enemy.X, enemy.Y) = movement.Move(map, enemy.X, enemy.Y, dx, dy);
        }
    }

    private bool Swims(MapState map, float x, float y)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y));
        return map.GroundAt(cell) == Ground.Lava || !map.IsBlocked(cell);
    }

    private void Cleared(ISimContext context, string map)
    {
        if (context.State.Maps.GetValueOrDefault(map) is { Theme: "infested" } floor && !context.State.Enemies.Any(other => other.Map == map))
        {
            Reward(context, floor);
        }
    }

    // A cleared floor opens the way down and gives up what the monsters sat on, both beside the way in.
    private void Reward(ISimContext context, MapState floor)
    {
        Cell entrance = floor.Places["spawn"];
        Cell chest = new(entrance.X - 1, entrance.Y - 2);
        Cell ladder = new(entrance.X + 1, entrance.Y - 2);

        // A chest is solid, so it keeps off whoever fought their way back to its spot.
        if (context.Occupied(floor, chest))
        {
            Cell wanted = chest;
            chest = Enumerable.Range(0, floor.Width * floor.Height)
                .Select(floor.CellAt)
                .Where(cell => cell != ladder && !floor.IsBlocked(cell) && floor.ObjectAt(cell) is null && !context.Occupied(floor, cell))
                .MinBy(cell => Math.Abs(cell.X - wanted.X) + Math.Abs(cell.Y - wanted.Y));
        }

        // The storyteller can set more monsters on a floor already cleared, which must not pay again.
        if (floor.ObjectAt(ladder)?.Kind == ObjectKind.LadderDown)
        {
            return;
        }

        floor.Objects[floor.Index(chest)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1 };
        floor.Objects[floor.Index(ladder)] = new MapObject { Kind = ObjectKind.LadderDown, Item = "ladder_down", Health = 1 };
        context.Touch(floor, chest);
        context.Touch(floor, ladder);
        context.State.World.Count("cleared_floors");
        context.Toast(null, "The floor is clear! A chest and a ladder wait by the way in.");
    }

    // A farmer with an empty jar pulls their blows, so that a lively slime is left weak rather than felled.
    private int Pulled(ISimContext context, PlayerState player, EnemyState enemy, int power)
        => enemy.Map != "arena" && power >= enemy.Health && enemy.Health > 1 && enemy.Health * 2 > context.Catalog.Enemies[enemy.Kind].Health
            && player.Inventory.CountOf("slime_jar") > 0 && context.Catalog.Slimes.Any(slime => slime.Wild == enemy.Kind)
            ? enemy.Health - 1
            : power;

    private float Distance(EnemyState enemy, PlayerState player)
        => MathF.Sqrt(((enemy.X - player.X) * (enemy.X - player.X)) + ((enemy.Y - player.Y) * (enemy.Y - player.Y)));

    private bool Hurt(ISimContext context, PlayerState player, int damage, int learned = 0, string? foe = null)
    {
        // Nothing on the ground reaches a gyrocopter, and a strider's plate takes half of what gets through.
        if (player.Flying || Evaded(context, player))
        {
            return false;
        }

        int dulled = player.Ring == "topaz_ring" ? damage * 7 / 10 : damage;
        dulled = player.Driving == "strider" ? dulled / 2 : dulled;
        dulled = player.ActiveBrew(context.State.Minutes) == BrewKind.Stoneskin ? dulled * 7 / 10 : dulled;
        dulled = dulled * (100 - player.Warding()) / 100;
        dulled = foe is null ? dulled : dulled * wards.Bane(player, wards.ElementOf(player.Map, foe)) / 100;
        int lamplit = context.Accompanied(player, CompanionKnack.Lantern) && (context.State.Phase == DayPhase.Evening || player.Map.IsUnderground || player.Map == "seacave") ? 20 : 0;
        int bristled = context.State.Pets.Any(pet => pet.Kind == "hedgehog" && pet.Follows == player.Id && pet.Map == player.Map && pet.Affection >= 60) ? 15 : 0;
        if (player.Afloat && player.Map == "sea")
        {
            dulled = dulled * (100 - (8 * Math.Min(4, context.State.World.Total("ship_level")))) / 100;
        }

        if (player.Ring == "leviathan_ring" && player.Map is "sea" or "reef")
        {
            dulled = dulled * 7 / 10;
        }

        int before = player.Health;
        int worn = Math.Min(60, player.Guard + context.Bonus(player, GearEffect.Guard));
        int taken = dulled * Math.Max(20, 100 - worn - learned - lamplit - bristled) / 100;
        taken = Braced(context, player, taken);

        if (taken <= 0)
        {
            return false;
        }

        player.Health = Math.Max(0, player.Health - taken);
        player.Invulnerable = 1;
        player.Charge = 0;
        player.Pending.Clear();

        if (player.Activity is PlayerActivity.Soaking or PlayerActivity.Sitting)
        {
            player.Activity = PlayerActivity.Idle;
        }

        context.Sound("hurt", player.Map, player.X, player.Y);
        context.Effect("hit", player.Map, player.X, player.Y - 0.7f);
        context.Effect("harm", player.Map, player.X, player.Y - 1.6f, before - player.Health);

        if (player.Health == 0)
        {
            player.Activity = PlayerActivity.Downed;
            player.ActivitySeconds = 25;
            player.Moving = false;
            player.Mounted = false;

            // Whoever falls in the boat is washed up on the nearest bank, where a friend can reach them.
            if (player.Afloat && context.State.Maps.TryGetValue(player.Map, out MapState? water))
            {
                player.Afloat = false;
                (player.X, player.Y) = movement.Move(water, player.X, player.Y, 0, 0, close: true);
            }

            player.Conversation = null;
            // There is only someone to do the reaching when another is still on their feet.
            bool reachable = context.Active.Any(other => other.Id != player.Id && other.Activity != PlayerActivity.Downed);
            context.Toast(null, reachable ? $"{player.Name} is down! Reach them to help them up." : $"{player.Name} is down!");
        }

        return true;
    }

    /// <inheritdoc />
    public bool Shielded(ISimContext context, PlayerState player, EnemyState enemy)
        => Walled(context, player, enemy, MathF.Sqrt(((enemy.X - player.X) * (enemy.X - player.X)) + ((enemy.Y - player.Y) * (enemy.Y - player.Y))));

    // A blow does not go through a wall or a rock. Only the middle of its path is looked at, and the thirds of a long one, so that a swing past the corner of a stone still lands.
    private bool Walled(ISimContext context, PlayerState player, EnemyState enemy, float distance)
    {
        MapState map = context.State.Maps[player.Map];
        Cell from = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
        float height = player.Y;

        // One who has stepped up behind a thing strikes from the tile above it, or the thing would not be in the way.
        if (map.Behind(from, height))
        {
            height = from.Y - 0.15f;
            from = new Cell(from.X, from.Y - 1);
        }

        Cell to = new((int)MathF.Floor(enemy.X), (int)MathF.Floor(enemy.Y));

        return ((float[])(distance > 2 ? [1f / 3, 0.5f, 2f / 3] : [0.5f])).Any(along =>
        {
            Cell between = new((int)MathF.Floor(player.X + ((enemy.X - player.X) * along)), (int)MathF.Floor(height + ((enemy.Y - height) * along)));
            return between != from && between != to && map.Shields(between);
        });
    }

    // What would fall into lava or water comes to the feet of whoever felled it, or else to the nearest open tile.
    private (float X, float Y) Landing(ISimContext context, PlayerState? player, EnemyState enemy, float x)
    {
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(enemy.Y));

        if (!context.State.Maps.TryGetValue(enemy.Map, out MapState? map) || !map.IsBlocked(cell))
        {
            return (x, enemy.Y);
        }

        if (player?.Map == enemy.Map)
        {
            return (player.X, player.Y);
        }

        Cell open = map.OpenNear(cell);
        return (open.X + 0.5f, open.Y + 0.5f);
    }

    private void Feed(ISimContext context, PlayerState? player)
    {
        if (player is not null && player.Activity != PlayerActivity.Downed && (player.Perks.Contains("lifedrinker") ? 5 : 0) + context.Catalog.Bonus(player, GearEffect.Lifesteal) is > 0 and int healed)
        {
            player.Health = Math.Min(player.MaxHealth, player.Health + healed);
        }
    }

    private void Plunder(ISimContext context, PlayerState? player, EnemyState enemy)
    {
        int purse = 50 + context.Random.Next(101);
        context.State.World.Money += purse;
        context.State.World.Count("champions");
        context.Toast(null, $"A champion has fallen, and left a purse of {purse}g.");

        if (context.Random.Next(3) == 0)
        {
            string[] gems = ["amethyst", "topaz", "emerald", "ruby"];
            (float x, float y) = Landing(context, player, enemy, enemy.X);
            context.Drop(gems[context.Random.Next(gems.Length)], 1, enemy.Map, x, y);
        }
    }

    private void Defeat(ISimContext context, PlayerState? player, EnemyState enemy)
    {
        context.State.Enemies.Remove(enemy);
        context.Effect("defeat", enemy.Map, enemy.X, enemy.Y - 0.4f);
        context.Sound("felled", enemy.Map, enemy.X, enemy.Y);

        // What a great beast had marked on the ground goes with it, so that nothing breaks under whoever has just won.
        if (context.Catalog.ScriptOf(enemy.Kind) is not null)
        {
            context.State.Zones.RemoveAll(zone => zone.Map == enemy.Map);
        }

        // Sable's beasts leave nothing behind and count toward no tally, so a bout can never be farmed.
        if (enemy.Map == "arena")
        {
            Feed(context, player);
            return;
        }

        if (player is not null)
        {
            skills.Practice(context, player, SkillKind.Combat, Math.Max(2, context.Catalog.Enemies[enemy.Kind].Health / 5));
        }

        library.Seek(context, player, "bestiary");
        library.Seek(context, player, "duelists_notes");
        context.State.World.Count("slain");
        context.State.World.Count("slain_" + enemy.Kind);

        if (context.State.World.Total("slain_" + enemy.Kind) == 1)
        {
            context.State.World.Count("beast_kinds");
        }

        if (enemy.Kind == "spirit" && player is not null && context.State.World.Holiday == "Spirit Night" && !context.State.World.FestivalClosed)
        {
            context.State.World.Derby[player.Id] = context.State.World.Derby.GetValueOrDefault(player.Id) + 1;
        }

        // A scavenger now and then finds there is more to take than there seemed, and so does the lucky.
        int share = (player?.Perks.Contains("scavenger") == true && context.Random.Next(4) == 0)
            || (player?.ActiveBrew(context.State.Minutes) == BrewKind.Fortune && context.Random.Next(100) < 30) ? 2 : 1;

        if (enemy.Champion && player?.Perks.Contains("crownbreaker") == true)
        {
            share++;
        }

        if (enemy.Champion)
        {
            Plunder(context, player, enemy);
        }

        int plunder = player is null ? 0 : context.Bonus(player, GearEffect.Plunder);

        if (context.Catalog.Enemies[enemy.Kind].Burst is > 0 and int burst)
        {
            Burst(context, enemy, burst);
        }

        foreach ((string item, float chance) in context.Catalog.Enemies[enemy.Kind].Drops)
        {
            // A champion has had longer to gather things up.
            if (context.Random.NextSingle() < (enemy.Champion ? chance * 2 : chance) * (100 + plunder) / 100)
            {
                (float x, float y) = Landing(context, player, enemy, enemy.X + context.Random.NextSingle() - 0.5f);
                context.Drop(item, share, enemy.Map, x, y);

                if (player is not null)
                {
                    DropState won = context.State.Drops[^1];
                    won.Owner = player.Id;
                    won.Reserve = 6;
                }

                if (item == "pearl")
                {
                    context.State.World.Count("pearls", share);
                }
            }
        }

        Feed(context, player);
        Cleared(context, enemy.Map);

        if (enemy.Kind == "golem")
        {
            context.State.World.Count("golem_day", context.State.World.Day - context.State.World.Total("golem_day"));
            context.Announce("The Ruin Golem has fallen!");
        }
        else if (enemy.Kind == "barrow_king")
        {
            context.State.World.Count("barrow_king_day", context.State.World.Day - context.State.World.Total("barrow_king_day"));
            context.Announce("The Barrow King has been laid to rest!");

            // The chest he sat on is left where the throne stood.
            if (context.State.Maps.GetValueOrDefault(enemy.Map) is { } hall && hall.Places.TryGetValue("throne", out Cell throne))
            {
                hall.Objects[hall.Index(throne)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 1 };
                context.Touch(hall, throne);
            }

            foreach (PlayerState victor in context.Active.Where(other => other.Map == enemy.Map && other.Hat != "barrow_crown" && other.Inventory.CountOf("barrow_crown") == 0 && other.Honors.Add("barrow_crown")))
            {
                context.Give(victor, "barrow_crown");
            }
        }
        else if (enemy.Kind == "brass_colossus")
        {
            context.State.World.Count("colossus_day", context.State.World.Day - context.State.World.Total("colossus_day"));
            context.Announce("The Brass Colossus has wound down!");
        }
        else if (enemy.Kind == "wyrm")
        {
            string slain = "wyrm_day_" + enemy.Map[4..];
            context.State.World.Count(slain, context.State.World.Day - context.State.World.Total(slain));
            context.Announce("A cave wyrm has fallen!");

            // Everyone who stood against it gets a trophy, once.
            foreach (PlayerState slayer in context.Active.Where(other => other.Map == enemy.Map && other.Hat != "horned_helm" && other.Inventory.CountOf("horned_helm") == 0 && other.Honors.Add("horned_helm")))
            {
                context.Give(slayer, "horned_helm");
            }
        }
        else if (context.Catalog.MiniBosses.FirstOrDefault(boss => boss.Kind == enemy.Kind) is { } lesser)
        {
            string day = "mini_day_" + lesser.Kind;
            context.State.World.Count(day, context.State.World.Day - context.State.World.Total(day));
            context.State.World.Money += lesser.Purse;
            context.State.World.Count("mini_bosses");

            if (context.State.World.Total("slain_" + lesser.Kind) == 1)
            {
                context.State.World.Count("mini_kinds");
            }

            context.Announce($"{context.Catalog.Enemies[lesser.Kind].Name} has fallen!");
            (float x, float y) = Landing(context, player, enemy, enemy.X);
            context.Drop(lesser.Trophy, share, enemy.Map, x, y);
        }
        else if (context.Catalog.Bosses.FirstOrDefault(boss => boss.Kind == enemy.Kind) is { } fallen)
        {
            string day = "boss_day_" + fallen.Kind;
            Vanquished(context, enemy, fallen.Kind);
            context.State.World.Count(day, context.State.World.Day - context.State.World.Total(day));
            context.State.World.Money += fallen.Purse;
            context.Announce($"{context.Catalog.Enemies[fallen.Kind].Name} has fallen!");

            if (context.State.World.Total("slain_" + fallen.Kind) == 1)
            {
                context.State.World.Count("bosses");
            }

            string element = wards.ElementOf(enemy.Map, context.Catalog.Enemies[fallen.Kind].Element ?? "");

            foreach (PlayerState warded in context.Active.Where(other => other.Map == enemy.Map && element is "heat" or "cold" or "dark" && wards.Bane(other, element) <= 100))
            {
                context.State.World.Count("ward_bosses");
            }

            foreach (PlayerState victor in context.Active.Where(other => other.Map == enemy.Map && other.Honors.Add(fallen.Trophy)))
            {
                context.Give(victor, fallen.Trophy);
            }
        }
    }
}
