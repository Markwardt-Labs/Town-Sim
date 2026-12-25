namespace Markwardt.TownSim;

/// <summary>Play with what lies underfoot: snow to throw and to build snowmen of, and wet sand for castles.</summary>
internal interface IPastimes
{
    /// <summary>Gathers a handful of snow or wet sand from clear ground, with the hand empty or already holding some.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile, which is within reach.</param>
    /// <returns>Whether there was anything to gather.</returns>
    bool Gather(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Sends a stone skipping from a tile of water away from the farmer, as far as the throw and the water allow.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, facing the way of the throw.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile of water the stone first touches.</param>
    void Skip(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Blows a wand's worth of bubbles, which a neighbor or a pet close by comes to enjoy.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, facing the way the bubbles go.</param>
    void Bubbles(ISimContext context, PlayerState player);

    /// <summary>Lies a player down to sweep an angel into the snow or sand under their feet.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <returns>Whether there was anywhere to make one.</returns>
    bool Angel(ISimContext context, PlayerState player);

    /// <summary>Sets a bark boat on the water, which sails the way the player faces, farther the harder the wind blows.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">Their map.</param>
    /// <param name="water">The tile of water it is set on.</param>
    void Sail(ISimContext context, PlayerState player, MapState map, Cell water);

    /// <summary>Lets a bark boat sail on, and says which got farther once a race between two is over.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player whose boat it is.</param>
    /// <param name="seconds">The time passed.</param>
    void Drift(ISimContext context, PlayerState player, float seconds);

    /// <summary>Sets another stone on a cairn. The taller it stands the likelier the lot comes down, and twice as likely in a gale.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, who holds the stone.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile of the cairn.</param>
    /// <param name="cairn">The cairn.</param>
    void Stack(ISimContext context, PlayerState player, MapState map, Cell target, MapObject cairn);

    /// <summary>Uses a handful: on a tile within reach it starts or heaps up a figure, and otherwise a snowball is thrown.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, who holds it.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile aimed at.</param>
    /// <param name="material">The snowball or wet sand held.</param>
    /// <param name="near">Whether the tile is within reach.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, string material, bool near);

    /// <summary>Puts the hat held on a finished snowman or a scarecrow, or takes back the one it wears.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">Their map.</param>
    /// <param name="target">The tile of the figure.</param>
    /// <param name="figure">The snowman or scarecrow.</param>
    /// <returns>Whether a hat changed hands; when none did, interacting goes on to whatever else is there.</returns>
    bool Dress(ISimContext context, PlayerState player, MapState map, Cell target, MapObject figure);

    /// <summary>Knocks a figure down, leaving any hat it wore lying there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile of the figure.</param>
    void Topple(ISimContext context, MapState map, Cell target);

    /// <summary>Melts and washes away what does not last the night, once the day has turned.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Pastimes(ISocial social) : IPastimes
{
    private readonly int finished = 3;
    private readonly int armful = 20;
    private readonly int longest = 9;
    // How close a neighbor or a pet has to be to enjoy bubbles, in tiles, and how much a neighbor warms for it.
    private readonly float enjoyed = 6;
    private readonly int delight = 20;
    // How far a bark boat gets in a gale, the hardest wind there is, in tiles, and the seconds it sails.
    private readonly int voyage = 9;
    private readonly float afloat = 5;
    // How many stones a cairn stands safely with, and the added chance in a hundred of a fall with each one above those.
    private readonly int steady = 3;
    private readonly int wobble = 6;

    /// <inheritdoc />
    public bool Gather(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        Season season = context.State.World.Season;
        string? material = map.SnowLies(target, season) ? "snowball" : map.SandLies(target, season) ? "wet_sand" : null;

        if (material is null || (player.Held is not null && player.Held != material) || !Clear(map, target))
        {
            return false;
        }

        if (player.Inventory.CountOf(material) >= armful)
        {
            context.Refuse(player, "Your arms are full.");
            return true;
        }

        context.Give(player, material);
        player.Do(PlayerAct.Gathering, 0.5f, material);
        context.Sound("pick", map.Id, target.X, target.Y);
        context.Effect(material == "snowball" ? "flurry" : "grit", map.Id, target.X + 0.5f, target.Y + 0.5f);
        return true;
    }

    /// <inheritdoc />
    public void Skip(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        (int x, int y) = player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };
        int room = 0;

        while (room < longest && map.Contains(new Cell(target.X + (x * room), target.Y + (y * room))) && map.GroundAt(new Cell(target.X + (x * room), target.Y + (y * room))) == Ground.Water)
        {
            room++;
        }

        if (!player.Inventory.Remove("stone"))
        {
            return;
        }

        // A throw is good for some hops, but the stone runs aground when the water runs out.
        int hops = Math.Min(room, 1 + context.Random.Next(5) + context.Random.Next(5));
        context.Sound("swing", map.Id, player.X, player.Y);
        context.Effect("skip", map.Id, target.X + 0.5f, target.Y + 0.5f, (hops * 4) + (int)player.Facing);
        WorldFacts world = context.State.World;
        int best = world.Total("best_skips");

        if (hops > best)
        {
            world.Count("best_skips", hops - best);
        }

        if (hops > best && hops >= 5)
        {
            context.Announce($"{player.Name} skips a stone {hops} times, the best throw yet!");
        }
        else
        {
            context.Toast(player.Id, hops == 1 ? "Plop. Once." : $"The stone skips {hops} times.");
        }
    }

    /// <inheritdoc />
    public bool Angel(ISimContext context, PlayerState player)
    {
        MapState map = context.State.Maps[player.Map];
        Cell under = map.Underfoot(player.X, player.Y);
        Season season = context.State.World.Season;
        bool snow = map.SnowLies(under, season);

        if (player is not { Activity: PlayerActivity.Idle, Moving: false, Mounted: false, Afloat: false, Act: PlayerAct.None }
            || (!snow && !map.SandLies(under, season)) || !Clear(map, under))
        {
            context.Refuse(player, "An angel wants clear snow or sand.");
            return false;
        }

        context.Effect(snow ? "angel_snow" : "angel_sand", map.Id, player.X, player.Y);
        context.Sound("rustle", map.Id, player.X, player.Y);
        int day = context.State.World.Day;

        // Only the first of a farmer's day counts, or a moment's rolling about would settle the whole tally.
        if (player.Angeled == day)
        {
            return true;
        }

        player.Angeled = day;
        context.State.World.Count("angels");
        VillagerState? watching = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= enjoyed)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault();

        if (watching is not null)
        {
            social.Befriend(player, watching.Id, delight);
            watching.Say("An angel! I haven't done that in years.");
            context.Effect("heart", player.Map, watching.X, watching.Y - 1.4f);
        }

        return true;
    }

    /// <inheritdoc />
    public void Drift(ISimContext context, PlayerState player, float seconds)
    {
        player.Sailing = MathF.Max(0, player.Sailing - seconds);

        if (player.Sailing > 0 || player.Rival is not { } id || !context.State.Players.TryGetValue(id, out PlayerState? rival))
        {
            return;
        }

        player.Rival = null;
        (int own, int theirs) = (player.Voyage, player.RivalVoyage);
        string result = own == theirs ? $"{player.Name}'s and {rival.Name}'s bark boats finish level, {Tiles(own)} each."
            : own > theirs ? $"{player.Name}'s bark boat outsails {rival.Name}'s, {Tiles(own)} to {theirs}!"
            : $"{rival.Name}'s bark boat outsails {player.Name}'s, {Tiles(theirs)} to {own}!";
        context.Toast(player.Id, result);
        context.Toast(rival.Id, result);
        context.Sound("chime", player.Map, player.X, player.Y);

        // The glint over one of them is how both see whose boat went farther.
        if (own != theirs)
        {
            PlayerState winner = own > theirs ? player : rival;
            context.Effect("fairy", winner.Map, winner.X, winner.Y - 1.6f);
        }
    }

    private string Tiles(int count)
        => count == 1 ? "1 tile" : $"{count} tiles";

    /// <inheritdoc />
    public void Stack(ISimContext context, PlayerState player, MapState map, Cell target, MapObject cairn)
    {
        // One stone at a time, each watched to see whether it stays.
        if (player.Act == PlayerAct.Using)
        {
            return;
        }

        if (cairn.Look >= context.Catalog.CairnHeight)
        {
            context.Refuse(player, "It will not take another stone.");
            return;
        }

        if (!player.Inventory.Remove("stone"))
        {
            return;
        }

        player.Do(PlayerAct.Using, 0.8f);
        int risk = Math.Max(0, cairn.Look - steady + 1) * wobble;

        if (!map.IsIndoors && context.State.World.Wind == Wind.Gale)
        {
            risk *= 2;
        }

        if (context.Random.Next(100) < risk)
        {
            // Every stone is there to be picked up again, the last among them.
            context.Drop("stone", cairn.Look + 1, map.Id, target.X + 0.5f, target.Y + 0.9f);
            context.Effect("tumble", map.Id, target.X + 0.5f, target.Y - 0.5f);
            context.Sound("mine", map.Id, target.X, target.Y);
            context.Toast(player.Id, $"The cairn comes down, {cairn.Look + 1} stones high!");
            cairn.Look = 0;
        }
        else
        {
            cairn.Look++;
            context.Effect("chip", map.Id, target.X + 0.5f, target.Y - (cairn.Look * 0.18f));
            context.Sound("pickup", map.Id, target.X, target.Y);

            if (cairn.Look == context.Catalog.CairnHeight)
            {
                context.State.World.Count("cairns");
                context.Announce($"{player.Name} has balanced a cairn as high as it will go!");
            }
        }

        context.Touch(map, target);
    }

    /// <inheritdoc />
    public void Sail(ISimContext context, PlayerState player, MapState map, Cell water)
    {
        // One launch at a time.
        if (player.Act == PlayerAct.Using)
        {
            return;
        }

        int reach = context.State.World.Wind switch { Wind.Gale => voyage, Wind.Breezy => 6, _ => 3 };
        (int across, int down) = player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };
        int tiles = Enumerable.Range(0, reach)
            .TakeWhile(step => new Cell(water.X + (across * step), water.Y + (down * step)) is Cell at && map.GroundAt(at) == Ground.Water && map.ObjectAt(at) is null)
            .Count();

        if (tiles == 0)
        {
            context.Refuse(player, "A toy boat wants open water.");
            return;
        }

        player.Do(PlayerAct.Using, 0.9f);
        context.Effect("bark_boat", map.Id, water.X + 0.5f, water.Y + 0.5f, (tiles * 4) + (int)player.Facing);
        context.Sound("splash", map.Id, water.X, water.Y);

        if (tiles >= voyage)
        {
            context.State.World.Count("voyages");
        }

        // Set down while a friend's is still sailing close by, the two boats race.
        PlayerState? rival = context.Active.FirstOrDefault(other => other != player && other.Map == map.Id && other.Sailing > 0 && other.Rival is null && Away(player, other.X, other.Y) <= enjoyed);
        (player.Sailing, player.Voyage, player.Rival, player.RivalVoyage) = (afloat, tiles, rival?.Id, rival?.Voyage ?? 0);

        if (rival is not null)
        {
            context.Toast(player.Id, $"Your boat races {rival.Name}'s!");
            context.Toast(rival.Id, $"{player.Name}'s boat is racing yours!");
        }

        int day = context.State.World.Day;

        if (player.Sailed == day)
        {
            return;
        }

        VillagerState? watching = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= enjoyed)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault();

        if (watching is null)
        {
            return;
        }

        player.Sailed = day;
        social.Befriend(player, watching.Id, delight);
        watching.Say("Bon voyage, little boat!");
        context.Effect("heart", player.Map, watching.X, watching.Y - 1.4f);
        context.Toast(player.Id, $"{context.Catalog.Villager(watching.Id)!.Name} waves your boat off.");
    }

    /// <inheritdoc />
    public void Bubbles(ISimContext context, PlayerState player)
    {
        // One breath at a time.
        if (player.Act == PlayerAct.Using)
        {
            return;
        }

        player.Do(PlayerAct.Using, 0.9f);
        context.Effect("bubbles", player.Map, player.X, player.Y - 1.1f, (int)player.Facing);
        context.Sound("bubbles", player.Map, player.X, player.Y);
        int day = context.State.World.Day;

        if (player.Bubbled == day)
        {
            return;
        }

        VillagerState? watching = context.State.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == player.Map && Away(player, villager.X, villager.Y) <= enjoyed)
            .OrderBy(villager => Away(player, villager.X, villager.Y))
            .FirstOrDefault();
        List<PetState> chasing = [.. context.State.Pets.Where(pet => pet.Map == player.Map && Away(player, pet.X, pet.Y) <= enjoyed)];

        if (watching is null && chasing.Count == 0)
        {
            return;
        }

        player.Bubbled = day;

        if (watching is not null)
        {
            social.Befriend(player, watching.Id, delight);
            watching.Say("Bubbles! Oh, do that again!");
            context.Effect("heart", player.Map, watching.X, watching.Y - 1.4f);
            context.Toast(player.Id, $"{context.Catalog.Villager(watching.Id)!.Name} stops to watch the bubbles go by.");
        }

        foreach (PetState pet in chasing)
        {
            pet.Affection = Math.Min(200, pet.Affection + 3);
            context.Effect("heart", player.Map, pet.X, pet.Y - 1);
        }
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, string material, bool near)
    {
        bool snow = material == "snowball";
        string kind = snow ? "snow_figure" : "sand_castle";
        Season season = context.State.World.Season;

        // Someone standing there is thrown at, rather than built on.
        if (near && !Peopled(context, map, target))
        {
            if (map.ObjectAt(target) is { Kind: ObjectKind.Figure } figure && figure.Item == kind)
            {
                Heap(context, player, map, target, figure, material);
                return;
            }

            if ((snow ? map.SnowLies(target, season) : map.SandLies(target, season)) && Clear(map, target)
                && !context.State.IsDoorway(map, target)
                && !map.Warps.Any(warp => Math.Abs(warp.From.X - target.X) + Math.Abs(warp.From.Y - target.Y) < 2))
            {
                MapObject started = new() { Kind = ObjectKind.Figure, Item = kind };
                map.Objects[map.Index(target)] = started;
                Heap(context, player, map, target, started, material);
                return;
            }
        }

        if (snow)
        {
            Throw(context, player, map, target);
        }
    }

    /// <inheritdoc />
    public bool Dress(ISimContext context, PlayerState player, MapState map, Cell target, MapObject figure)
    {
        if (figure is not { Kind: ObjectKind.Placed, Item: "scarecrow" } && (figure.Item != "snow_figure" || figure.Health < finished))
        {
            return false;
        }

        if (figure.Text is { } worn)
        {
            figure.Text = null;
            context.Give(player, worn);
        }
        else if (player.Held is { } held && context.Catalog.Items[held].Kind == ItemKind.Hat)
        {
            player.Inventory.Remove(held);
            figure.Text = held;
        }
        else
        {
            context.Refuse(player, "A hat would suit it.");
            return false;
        }

        context.Touch(map, target);
        context.Sound("pick", map.Id, target.X, target.Y);
        return true;
    }

    /// <inheritdoc />
    public void Topple(ISimContext context, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.Figure } figure)
        {
            return;
        }

        if (figure.Text is { } worn)
        {
            context.Drop(worn, 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        context.Sound("chop", map.Id, target.X, target.Y);
        context.Effect(figure.Item == "snow_figure" ? "flurry" : "grit", map.Id, target.X + 0.5f, target.Y + 0.4f);
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        Season season = context.State.World.Season;

        foreach (MapState map in context.State.Maps.Values)
        {
            // The tide takes every castle, and a snowman stands for as long as snow lies where it was built.
            foreach (Cell cell in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Figure
                && (pair.Value.Item == "sand_castle" || !map.SnowLies(map.CellAt(pair.Key), season))).Select(pair => map.CellAt(pair.Key)).ToList())
            {
                Topple(context, map, cell);
            }

            foreach (MapObject store in map.Objects.Values.Where(found => found.Contents is not null))
            {
                for (int slot = 0; slot < store.Contents!.Count; slot++)
                {
                    if (store.Contents[slot]?.Item is "snowball" or "wet_sand")
                    {
                        store.Contents[slot] = null;
                        context.Touch(map);
                    }
                }
            }
        }

        context.State.Drops.RemoveAll(drop => drop.Item is "snowball" or "wet_sand");

        foreach (PlayerState player in context.State.Players.Values)
        {
            player.Pelted.Clear();

            for (int slot = 0; slot < player.Inventory.Count; slot++)
            {
                if (player.Inventory[slot]?.Item is "snowball" or "wet_sand")
                {
                    player.Inventory[slot] = null;
                }
            }
        }
    }

    private bool Clear(MapState map, Cell target)
        => map.ObjectAt(target) is null && map.SoilAt(target) is null && map.BuildingAt(target) is null;

    private bool Peopled(ISimContext context, MapState map, Cell target)
        => context.Active.Any(other => other.Map == map.Id && other.Stands(target))
            || context.State.Villagers.Values.Any(villager => villager.Arrived && villager.Map == map.Id && new Cell((int)villager.X, (int)villager.Y) == target)
            || context.State.Seek.Hiders.Any(hider => hider.Map == map.Id && hider.Spot == target);

    private void Heap(ISimContext context, PlayerState player, MapState map, Cell target, MapObject figure, string material)
    {
        if (figure.Health >= finished)
        {
            context.Refuse(player, "That one is finished.");
            return;
        }

        player.Inventory.Remove(material);
        figure.Health++;
        context.Touch(map, target);
        context.Sound("build", map.Id, target.X, target.Y);
        context.Effect(material == "snowball" ? "flurry" : "grit", map.Id, target.X + 0.5f, target.Y + 0.5f);

        if (figure.Health < finished)
        {
            return;
        }

        context.State.World.Count(figure.Item == "snow_figure" ? "snowmen" : "castles");
        context.Toast(null, $"{player.Name} finished a {(figure.Item == "snow_figure" ? "snowman" : "sandcastle")}.");
        context.Effect("heart", map.Id, target.X + 0.5f, target.Y - 0.5f);
    }

    private void Throw(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        Cell own = map.Underfoot(player.X, player.Y);
        float fromX = player.X;
        // Thrown from the tile stood on, even by one whose feet have stepped up behind what stands below it.
        float fromY = MathF.Min(player.Y - 0.2f, own.Y + 0.99f);
        float acrossX = target.X + 0.5f - fromX;
        float acrossY = target.Y + 0.5f - fromY;
        float length = MathF.Sqrt((acrossX * acrossX) + (acrossY * acrossY));

        // Whatever is right beside them says only which way, so a throw there goes dead straight the way they face.
        if (length < 1.7f)
        {
            (acrossX, acrossY) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };
            length = 1;
        }

        player.Inventory.Remove("snowball");
        player.Activity = PlayerActivity.Swinging;
        player.ActivitySeconds = 0.3f;
        player.Swings++;
        player.Moving = false;
        context.Sound("swing", map.Id, player.X, player.Y);
        float x = fromX;
        float y = fromY;

        for (int step = 2; step <= 24; step++)
        {
            x = fromX + (acrossX / length * step * 0.25f);
            y = fromY + (acrossY / length * step * 0.25f);
            Cell passed = new((int)MathF.Floor(x), (int)MathF.Floor(y));

            if (Struck(context, player, map, x, y) || (passed != own && map.IsBlocked(passed) && map.GroundAt(passed) != Ground.Water))
            {
                break;
            }
        }

        context.Effect("flurry", map.Id, x, y);
    }

    private bool Struck(ISimContext context, PlayerState thrower, MapState map, float x, float y)
    {
        PlayerState? friend = context.Active.FirstOrDefault(other => other != thrower && other.Map == map.Id
            && other.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping) && Touches(x, y, other.X, other.Y));

        if (friend is not null)
        {
            context.Toast(thrower.Id, $"You got {friend.Name}!");
            context.Toast(friend.Id, $"{thrower.Name} got you with a snowball!");
            return true;
        }

        VillagerState? villager = context.State.Villagers.Values.FirstOrDefault(other => other.Arrived && other.Map == map.Id && Touches(x, y, other.X, other.Y));

        if (villager is null)
        {
            return false;
        }

        villager.Say("Ha! I'll get you for that!");

        // A game of it warms a friendship a little, once a day.
        if (thrower.Pelted.Add(villager.Id))
        {
            social.Befriend(thrower, villager.Id, 5);
        }

        return true;
    }

    private bool Touches(float x, float y, float atX, float atY)
        => MathF.Abs(x - atX) < 0.55f && MathF.Abs(y - atY + 0.3f) < 0.7f;

    private float Away(PlayerState player, float x, float y)
        => MathF.Abs(x - player.X) + MathF.Abs(y - player.Y);
}
