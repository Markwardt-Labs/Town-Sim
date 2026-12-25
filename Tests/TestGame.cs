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
        // Most rules do not care about the first steps, so tests start past them: the purse is full and the tabs are open.
        state.World.Money = 500;
        state.World.Mission = Services.Catalog.Missions.Count;
        Context = new SimContext(state, Services.Catalog, new Random(seed));
        Services.Villagers.Plan(Context);
        Simulation = new Simulation(Context, Services.Movement, Services.Actions, Services.Combat, Services.Fishing, Services.Settlement,
            Services.Social, Services.Economy, Services.Villagers, Services.Days, Services.Ranch, Services.Museum, Services.Festivals, Services.Bombs, Services.Achievements, Services.Pets, Services.Critters, Services.Archery, Services.Shrine, Services.Skills, Services.Errands, Services.Sewing, Services.Expeditions, Services.Waystones, Services.Neighbors, Services.Sunpetals, Services.Sky, Services.Companions, Services.Stand, Services.Songs, Services.Keepsakes, Services.Dash, Services.Displays, Services.Alchemy, Services.Hutch, Services.Arena, Services.Supper, Services.Birds, Services.Weaving, Services.Bathhouse, Services.Seating, Services.Shoals, Services.Recital, Services.Roasting, Services.Tabletop, Services.Boating, Services.Wonders, Services.Easels, Services.HideAndSeek, Services.Post, Services.Pastimes, Services.Inventions, Services.Skyward, Services.Motors, Services.Balloons, Services.Islands, Services.Exposure, Services.Fleet, Services.Residents, Services.Timetable, Services.Bonds, Services.Coop, Services.Travel, Services.Passages);

        foreach (string name in players.Length == 0 ? ["Ada"] : players)
        {
            Equip(Simulation.Join(name));
        }

        state.World.Host = state.Players.Values.First().Id;
        Context.Events.Clear();
    }

    /// <summary>Gives a player the full kit, which a new character has to earn.</summary>
    /// <param name="player">The player.</param>
    public void Equip(PlayerState player)
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = null;
        }

        foreach (string tool in (string[])["hoe", "watering_can", "axe", "pickaxe", "sword", "rod"])
        {
            Context.Give(player, tool);
        }

        Context.Give(player, "parsnip_seeds", 15);
        Context.Give(player, "bread", 3);
        player.Seen.UnionWith(Services.Catalog.Items.Keys);
    }

    /// <summary>Does every favor a neighbor asks, so that what they open up is open.</summary>
    /// <param name="villager">The neighbor.</param>
    public void Fulfil(string villager)
    {
        foreach (TaskInfo task in Services.Catalog.Tasks.Where(task => task.Villager == villager))
        {
            World.Tasks.Add(task.Id);
        }
    }

    /// <summary>Raises a neighbor's home one level, bringing everything it takes.</summary>
    /// <param name="villager">The neighbor.</param>
    public void Upgrade(string villager)
    {
        Fulfil(villager);
        PlotInfo plot = Services.Settlement.Plots(Context).Single(known => known.Id == "upgrade_" + villager);
        World.Money += plot.Gold;

        foreach ((string item, int count) in plot.Materials)
        {
            Player.Inventory.Add(Services.Catalog.Items[item], count);
        }

        Services.Settlement.Begin(Context, plot.Id);
        Bring(Player, plot.Id);
    }

    /// <summary>Starts a plot, and brings to its sign all that the farmers carry and the purse holds toward it.</summary>
    /// <param name="player">Who starts it.</param>
    /// <param name="plot">The plot.</param>
    public void Build(PlayerState player, string plot)
    {
        Send(player, CommandKind.Begin, text: plot);
        Bring(player, plot);
    }

    /// <summary>Gives at a construction sign all that the farmers carry and the purse holds toward its plot, the first of them first.</summary>
    /// <param name="player">Who gives first.</param>
    /// <param name="plot">The plot.</param>
    public void Bring(PlayerState player, string plot)
    {
        foreach (PlayerState giver in Context.Active.Where(other => other != player).Prepend(player).ToList())
        {
            foreach (string item in Services.Settlement.Plots(Context).FirstOrDefault(known => known.Id == plot && known.Started)?.Remaining.Keys.Append("gold").ToList() ?? [])
            {
                Send(giver, CommandKind.Deposit, text: plot, target: item);
            }
        }
    }

    /// <summary>Puts what an obstacle or a project costs in materials in a player's pack, exactly.</summary>
    /// <param name="player">The player.</param>
    /// <param name="id">The obstacle or project.</param>
    public void Stock(PlayerState player, string id)
    {
        IReadOnlyDictionary<string, int> materials = Services.Catalog.Obstacles.FirstOrDefault(obstacle => obstacle.Id == id)?.Materials ?? Services.Catalog.Projects.Single(project => project.Id == id).Materials;

        foreach ((string item, int count) in materials)
        {
            Context.Give(player, item, count);
        }
    }

    /// <summary>Forgets what the director has done today, as a new day would.</summary>
    public void NewsDay()
        => World.LettersToday = World.EncountersToday = World.AnnouncementsToday = World.NotesToday = 0;

    /// <summary>Sets a workbench down beside a player, as one stands by the tent at the start.</summary>
    /// <param name="player">The player.</param>
    public void Bench(PlayerState player)
    {
        MapState map = State.Maps[player.Map];
        map.Objects[map.Index(map.OpenNear(new Cell((int)player.X + 1, (int)player.Y)))] = new MapObject { Kind = ObjectKind.Placed, Item = "workbench", Health = 1 };
    }

    /// <summary>Raises the home to a cabin, whose room has a chest, and gives the new room.</summary>
    /// <returns>The home's room.</returns>
    public MapState Cottage()
    {
        World.HomeTier = 1;
        return State.Maps["home"] = Services.Generator.Interior("home", 1, Farm.PlaceOf("settlement", "home"));
    }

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

    /// <summary>Gets the words of every message so far: gains, news and refusals.</summary>
    public IEnumerable<string> Messages => Context.Events.Where(happened => happened.Kind is SimEventKind.Toast or SimEventKind.Announce or SimEventKind.Refused).Select(happened => happened.Text);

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
        // A finished task is told of in a talk with whoever asked for it.
        if (kind == CommandKind.Tell && Services.Catalog.Task(text) is { } favor)
        {
            player.Conversation = new Conversation { Villager = favor.Villager };
        }

        // Whoever sleeps, feeds or rides the lift must still have walked there by themselves; any other screen is opened where they stand.
        player.Visiting = kind switch
        {
            CommandKind.Sleep => "bed",
            CommandKind.Feed => "supplies",
            CommandKind.Lower => "lift",
            _ => player.Visiting,
        };
        string? screen = kind switch
        {
            CommandKind.Deposit => "site",
            CommandKind.Provide => "board",
            CommandKind.Plan => text.StartsWith("tent_", StringComparison.Ordinal) ? "board" : "rowan",
            CommandKind.Begin => text.StartsWith("tent_", StringComparison.Ordinal) || text.StartsWith("upgrade_", StringComparison.Ordinal) ? "board" : "rowan",
            CommandKind.Buy => target,
            CommandKind.Sell => "marigold",
            CommandKind.Upgrade or CommandKind.Enchant => "bram",
            CommandKind.BuyAnimal => "hazel",
            CommandKind.AdoptPet => text == "cogowl" ? "tamsin" : "wren",
            CommandKind.Donate => "cassius",
            CommandKind.Supper => "juniper",
            CommandKind.Expedition => "samira",
            CommandKind.Crew => "board",
            CommandKind.Errand => text,
            CommandKind.ReadMail => "pell",
            CommandKind.Steer or CommandKind.Ascend => "airship",
            CommandKind.Sail or CommandKind.Refit or CommandKind.Dispatch or CommandKind.Claim => "chart",
            CommandKind.Commission => "workshop",
            _ => null,
        };

        if (screen is not null)
        {
            Context.Visit(player, screen);
        }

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

    /// <summary>Plays the scene a player is in to its end, moving on at every line and choosing the first gesture or the one named at every question.</summary>
    /// <param name="player">The player who moves it on.</param>
    /// <param name="choose">The answer to give at a question, or nothing for the first.</param>
    public void Watch(PlayerState player, string choose = "")
    {
        for (int step = 0; step < 3000 && State.Scene is not null; step++)
        {
            if (player.Conversation is { Staged: true, Choices.Count: > 0 } talk)
            {
                Send(player, CommandKind.Reply, text: talk.Choices.Contains(choose) ? choose : talk.Choices[0]);
            }

            Run(0.2f);
        }
    }

    /// <summary>Lets a scene run until the first line is on show to a player.</summary>
    /// <param name="player">The player.</param>
    public void Await(PlayerState player)
    {
        for (int step = 0; step < 300 && player.Conversation is { Line.Length: 0 }; step++)
        {
            Run(0.2f);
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

    /// <summary>Has a player ask for the day to move on and everyone else agree, then lets the world run a moment.</summary>
    /// <param name="asker">The player who asks.</param>
    /// <param name="steps">How many parts of the day.</param>
    public void MoveOn(PlayerState asker, int steps = 1)
    {
        Send(asker, CommandKind.MoveOn, number: steps);

        foreach (PlayerState other in Context.Active.Where(other => other != asker).ToList())
        {
            Send(other, CommandKind.Vote, number: 1);
        }

        Run(0.2f);
    }

    /// <summary>Has everyone who is not knocked down fall asleep where they stand, which ends the day.</summary>
    public void Retire()
    {
        foreach (PlayerState player in Context.Active.Where(player => player.Activity != PlayerActivity.Downed).ToList())
        {
            player.Activity = PlayerActivity.Sleeping;
            player.Resting = false;
            player.Moving = false;
        }

        Run(0.2f);
    }

    /// <summary>Puts every player to bed, which ends the day.</summary>
    public void Sleep()
    {
        foreach (PlayerState player in Context.Active.ToList())
        {
            Stand(player, new Cell(2, 3), "home");
            Send(player, CommandKind.Interact, new Cell(2, 2));
            Send(player, CommandKind.Sleep);
        }

        Simulation.Step(0.05f);
        Simulation.DayEnded.ShouldBeTrue();
    }

    /// <summary>Has a player do the personal tasks for a villager, one level at a time, until they know the player as well as the level.</summary>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="level">The level to reach.</param>
    public void Befriend(PlayerState player, string villager, int level)
    {
        Relationship bond = player.Relationship(villager);

        while (bond.Level < level)
        {
            bond.Points = Math.Max(bond.Points, Services.Catalog.Bonds[bond.Level + 1].Regard);
            player.Visiting = villager;
            player.Conversation = new Conversation { Villager = villager, Line = "Hello." };
            Send(player, CommandKind.Personal, text: villager);
            PersonalTask task = bond.Task!;
            player.Inventory.Add(Services.Catalog.Items[task.Item], task.Count);
            Send(player, CommandKind.Personal, text: villager);
            Watch(player);
        }

        player.Conversation = null;
        player.Visiting = null;
    }

    /// <summary>Moves villagers in without their conditions, and has them teach the player everything they will ever know.</summary>
    /// <param name="villagers">The villagers.</param>
    public void Arrive(params string[] villagers)
    {
        foreach (string id in villagers)
        {
            VillagerState villager = State.Villagers[id];
            Cell door = Services.Generator.DoorOf(id);
            villager.Arrived = true;
            villager.ArrivalDay = World.Day;
            villager.FedDay = int.MaxValue;
            villager.Map = Farm.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 1.6f;
            World.Lessons[id] = int.MaxValue;
            Fulfil(id);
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
