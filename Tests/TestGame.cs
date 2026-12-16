namespace Markwardt.TownSim;

/// <summary>One game with a seeded source of chance, driven the way players drive it.</summary>
internal sealed class TestGame
{
    /// <summary>Starts a world.</summary>
    /// <param name="seed">The seed of the world and of chance.</param>
    /// <param name="players">The players who join.</param>
    public TestGame(int seed = 7, params string[] players)
    {
        Services = new TestServices();
        GameState state = Services.Simulations.NewWorld(seed);
        // The courier is here from the first morning, which most rules do not care about, so tests start without them and call Arrive("pell") when they do.
        state.Villagers["pell"].Arrived = false;
        state.World.Letters.RemoveAll(letter => letter.From == "Pell");
        state.MapOf("settlement")!.Buildings.RemoveAll(building => building.Id == "house_pell");
        Context = new SimContext(state, Services.Catalog, new Random(seed));
        Services.Villagers.Plan(Context);
        Simulation = new Simulation(Context, Services.Movement, Services.Actions, Services.Combat, Services.Fishing, Services.Settlement,
            Services.Social, Services.Economy, Services.Villagers, Services.Days, Services.Ranch, Services.Museum, Services.Festivals, Services.Bombs, Services.Achievements, Services.Pets, Services.Critters, Services.Archery, Services.Shrine, Services.Skills, Services.Errands, Services.Orders, Services.Expeditions, Services.Waystones, Services.Neighbors, Services.Sunpetals, Services.Sky, Services.Companions, Services.Stand, Services.Songs, Services.Keepsakes, Services.Dash, Services.Displays, Services.Alchemy, Services.Hutch, Services.Arena, Services.Supper, Services.Birds, Services.Weaving, Services.Bathhouse, Services.Seating, Services.Shoals, Services.Recital, Services.Roasting, Services.Tabletop, Services.Boating, Services.Wonders, Services.Easels, Services.HideAndSeek, Services.Post, Services.Pastimes, Services.Inventions, Services.Skyward, Services.Motors, Services.Balloons);

        foreach (string name in players.Length == 0 ? ["Ada"] : players)
        {
            Simulation.Join(name);
        }

        Context.Events.Clear();
    }

    /// <summary>Forgets what the director has done today, as a new day would.</summary>
    public void NewsDay()
        => World.LettersToday = World.EncountersToday = World.AnnouncementsToday = World.NotesToday = 0;

    /// <summary>Gets the rules.</summary>
    public TestServices Services { get; }

    /// <summary>Gets the game.</summary>
    public SimContext Context { get; }

    /// <summary>Gets the authority over it.</summary>
    public Simulation Simulation { get; }

    /// <summary>Gets the state.</summary>
    public GameState State => Context.State;

    /// <summary>Gets the shared facts.</summary>
    public WorldFacts World => Context.State.World;

    /// <summary>Gets the first player.</summary>
    public PlayerState Player => Context.State.Players.Values.First();

    /// <summary>Gets the settlement map.</summary>
    public MapState Farm => Context.State.MapOf("settlement")!;

    /// <summary>Gets the words of every message so far.</summary>
    public IEnumerable<string> Messages => Context.Events.Where(happened => happened.Kind is SimEventKind.Toast or SimEventKind.Announce).Select(happened => happened.Text);

    /// <summary>Puts a character in the middle of a tile.</summary>
    /// <param name="player">The player.</param>
    /// <param name="cell">The tile on the map.</param>
    /// <param name="map">The map, or an area of a map with several, whose map it is then.</param>
    public void Stand(PlayerState player, Cell cell, string map = "settlement")
    {
        if (State.MapOf(map) is { } found)
        {
            map = found.Id;
        }

        Services.Actions.Map(Context, map);
        player.Map = map;
        player.X = cell.X + 0.5f;
        player.Y = cell.Y + 0.6f;
    }

    /// <summary>Gets a tile in the coordinates an area was authored in.</summary>
    /// <param name="area">The area.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The tile on its map.</returns>
    public Cell At(string area, int x, int y)
        => State.MapOf(area)!.At(area, x, y);

    /// <summary>Empties tiles of objects, soil and enemies.</summary>
    /// <param name="map">The map.</param>
    /// <param name="center">The middle tile.</param>
    /// <param name="radius">How far around.</param>
    public void Clear(MapState map, Cell center, int radius = 3)
    {
        for (int y = center.Y - radius; y <= center.Y + radius; y++)
        {
            for (int x = center.X - radius; x <= center.X + radius; x++)
            {
                map.Objects.Remove(map.Index(new Cell(x, y)));
                map.Soil.Remove(map.Index(new Cell(x, y)));
            }
        }

        State.Enemies.RemoveAll(enemy => enemy.Map == map.Id);
    }

    /// <summary>Puts something in the first slot and holds it.</summary>
    /// <param name="player">The player.</param>
    /// <param name="item">The item, or null for an empty hand.</param>
    /// <param name="count">How many.</param>
    public void Hold(PlayerState player, string? item, int count = 1)
    {
        player.Inventory[11] = item is null ? null : new ItemStack { Item = item, Count = count };
        Take(player);
    }

    /// <summary>Takes out what is in a slot, even where it was already in hand, which picking it again would put away.</summary>
    /// <param name="player">The player.</param>
    /// <param name="slot">The slot.</param>
    public void Take(PlayerState player, int slot = 11)
    {
        Send(player, CommandKind.Select, number: slot);
        player.Stowed = false;
    }

    /// <summary>Asks the game for something, as from the screen that asks it, which the player is taken to have open.</summary>
    /// <param name="player">Who asks.</param>
    /// <param name="kind">What.</param>
    /// <param name="cell">The tile, if any.</param>
    /// <param name="number">The number.</param>
    /// <param name="other">The second number.</param>
    /// <param name="text">The words.</param>
    /// <param name="target">Whom it concerns.</param>
    public void Send(PlayerState player, CommandKind kind, Cell cell = default, int number = 0, int other = 0, string text = "", string target = "")
    {
        player.Visiting = kind switch
        {
            CommandKind.Buy => target,
            CommandKind.Sell => "marigold",
            CommandKind.Upgrade or CommandKind.Enchant => "bram",
            CommandKind.BuyAnimal => "hazel",
            CommandKind.AdoptPet => text == "cogowl" ? "tamsin" : "wren",
            CommandKind.Donate => "cassius",
            CommandKind.Supper => "juniper",
            CommandKind.Expedition => "samira",
            CommandKind.Errand => text,
            CommandKind.Fulfill or CommandKind.TakeDown or CommandKind.GiveOrder => "board",
            CommandKind.ReadMail => "pell",
            CommandKind.Steer or CommandKind.Ascend => "airship",
            _ => player.Visiting,
        };
        Simulation.Apply(player.Id, new PlayerCommand { Kind = kind, X = cell.X, Y = cell.Y, Number = number, Other = other, Text = text, Target = target });
    }

    /// <summary>Walks in a direction.</summary>
    /// <param name="player">The player.</param>
    /// <param name="x">Across.</param>
    /// <param name="y">Down.</param>
    public void Walk(PlayerState player, float x, float y)
        => Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Move, X = x, Y = y });

    /// <summary>Lets time pass in small steps.</summary>
    /// <param name="seconds">How long.</param>
    public void Run(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            Simulation.Step(MathF.Min(0.1f, left));
        }
    }

    /// <summary>Uses what is held on a tile and waits for the swing to end.</summary>
    /// <param name="player">The player.</param>
    /// <param name="cell">The tile.</param>
    public void Use(PlayerState player, Cell cell)
    {
        Send(player, CommandKind.Use, cell);
        Run(0.4f);
    }

    /// <summary>Puts every player to bed, which ends the day.</summary>
    public void Sleep()
    {
        foreach (PlayerState player in Context.Active.ToList())
        {
            Stand(player, new Cell(2, 3), "home");
            Send(player, CommandKind.Interact, new Cell(2, 2));
        }

        Simulation.Step(0.05f);
        Simulation.DayEnded.ShouldBeTrue();
    }

    /// <summary>Moves villagers in without their conditions.</summary>
    /// <param name="villagers">The villagers.</param>
    public void Arrive(params string[] villagers)
    {
        foreach (string id in villagers)
        {
            VillagerState villager = State.Villagers[id];
            Cell door = Services.Generator.DoorOf(id);
            villager.Arrived = true;
            villager.ArrivalDay = World.Day;
            villager.Map = Farm.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 1.6f;
        }
    }

    /// <summary>Puts a villager on a tile and the player beside them, ready to interact.</summary>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager, who moves in if needed.</param>
    /// <returns>The tile to interact with.</returns>
    public Cell Meet(PlayerState player, string villager)
    {
        Cell cell = At("settlement", 30, 26);

        if (!State.Villagers[villager].Arrived)
        {
            Arrive(villager);
        }

        VillagerState state = State.Villagers[villager];
        state.Map = Farm.Id;
        state.X = cell.X + 0.5f;
        state.Y = cell.Y + 0.6f;
        Stand(player, new Cell(cell.X - 1, cell.Y));
        return cell;
    }
}
