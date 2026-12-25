namespace Markwardt.TownSim;

/// <summary>A late game played at random by up to three farmers, which checks after everything done that the game is still sound.</summary>
internal sealed class SoakWorld : IDisposable
{
    private readonly TestServices services = new();
    private readonly Random random;
    private readonly string[] names = ["Ada", "Bo", "Cy"];
    private readonly Dictionary<string, string> texts = [];
    private readonly List<string> words = [];
    private readonly Dictionary<string, (int Day, string What)> faults = [];
    private readonly Dictionary<string, Dictionary<int, long>> shadow = [];
    private readonly SoakMirror? mirror;
    private ISimulation simulation;
    private IStoryDirector director;
    private int steps;
    private string last = "";

    /// <summary>Builds a settlement with everything in it.</summary>
    /// <param name="seed">The seed of the world and of every choice made in it.</param>
    /// <param name="shared">Whether a friend joins it, whose copy is held against the game after everything done.</param>
    public SoakWorld(int seed, bool shared = false)
    {
        random = new(seed);
        GameState state = services.Simulations.NewWorld(seed);
        simulation = services.Simulations.Create(state);
        director = new StoryDirector(services.Scripted, services.Social, new StoryWorld(), null);

        foreach (string name in names)
        {
            simulation.Join(name, "key " + name);
        }

        state.World.Host = state.Players.Values.First().Id;
        Gather();
        Settle();
        Remember();

        if (shared)
        {
            mirror = new(services);
            simulation.Leave("ada");
            mirror.Join(simulation, director, "Ada", "Di");
        }
    }

    /// <summary>Gets what was found wrong, the first time each fault showed.</summary>
    public IReadOnlyList<string> Faults => [.. faults.Values.Select(fault => fault.What)];

    /// <summary>Gets how often each request changed something, to show that the play is real.</summary>
    public Dictionary<CommandKind, int> Done { get; } = [];

    /// <summary>Gets the game as the play has left it.</summary>
    public GameState Game => State;

    /// <summary>Gets what has happened since whoever watches last cleared it.</summary>
    public List<SimEvent> Happened { get; } = [];

    /// <summary>Gets a short mark of the whole game as it stands, the same for the same seed and length of play.</summary>
    public string Mark => Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(services.Json.Write(State))))[..16];

    private ISimContext Context => simulation.Context;

    private GameState State => simulation.Context.State;

    private ICatalog Catalog => services.Catalog;

    /// <summary>Plays a number of days.</summary>
    /// <param name="days">How many.</param>
    /// <param name="turns">How many things are done in each.</param>
    public void Play(int days, int turns)
    {
        for (int day = 0; day < days; day++)
        {
            for (int turn = 0; turn < turns; turn++)
            {
                try
                {
                    Turn(turn);
                }
                catch (Exception failure)
                {
                    Fault(failure.GetType().Name + failure.StackTrace?.Split('\n').FirstOrDefault(), $"threw during {last}: {failure}");
                    Remember();
                }
            }

            try
            {
                End(day);
            }
            catch (Exception failure)
            {
                Fault(failure.GetType().Name + failure.StackTrace?.Split('\n').FirstOrDefault(), $"threw at the end of the day after {last}: {failure}");
                return;
            }
        }
    }

    /// <summary>Does one thing at random, as <see cref="Play"/> does many.</summary>
    public void Step()
        => Turn(steps++);

    /// <summary>Does what a player asks, as their machine would send it.</summary>
    /// <param name="player">Who asks.</param>
    /// <param name="command">What.</param>
    public void Apply(string player, PlayerCommand command)
    {
        last = $"{player}'s screen sends {command.Kind}";
        simulation.Apply(player, command);
        director.Update(simulation, 0);
        Check(false);
    }

    /// <summary>Lets time pass.</summary>
    /// <param name="seconds">How much.</param>
    public void Pass(float seconds)
        => Run(seconds);

    /// <summary>Has a player come back who has left.</summary>
    /// <param name="name">Their name.</param>
    public void Return(string name)
    {
        simulation.Join(name, "key " + name);
        Check(false);
    }

    /// <summary>Ends the day, saving and loading as <see cref="Play"/> does.</summary>
    /// <param name="day">How many have ended before.</param>
    public void Sleep(int day)
        => End(day);

    /// <inheritdoc />
    public void Dispose()
        => mirror?.Dispose();

    private void Gather()
    {
        foreach (PropertyInfo property in typeof(ICatalog).GetProperties())
        {
            if (property.GetValue(Catalog) is not System.Collections.IEnumerable entries)
            {
                continue;
            }

            foreach (object? entry in entries)
            {
                string? found = entry as string
                    ?? entry?.GetType().GetProperty("Key")?.GetValue(entry) as string
                    ?? entry?.GetType().GetProperty("Id")?.GetValue(entry) as string;

                if (found is not null)
                {
                    words.Add(found);
                    texts[found] = property.Name;
                }
            }
        }

        words.AddRange(["", "floor", "wall", "dog", "cat", "everything"]);
    }

    private void Settle()
    {
        Remember();
        WorldFacts world = State.World;
        world.Money = 2_000_000;

        foreach (VillagerInfo info in Catalog.Villagers)
        {
            VillagerState villager = State.Villagers[info.Id];
            Cell door = services.Generator.DoorOf(info.Id);
            villager.Arrived = true;
            villager.ArrivalDay = 1;
            villager.Map = "overworld";
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 1.6f;
        }

        world.Tasks.UnionWith(Catalog.Tasks.Select(task => task.Id));
        world.Day = 20;
        PlayerState builder = State.Players.Values.First();

        foreach (ObstacleInfo obstacle in Catalog.Obstacles)
        {
            Supply(builder, obstacle.Materials);
            services.Settlement.Clear(Context, builder, obstacle.Id);
        }

        foreach (ProjectInfo project in Catalog.Projects)
        {
            Supply(builder, project.Materials);
            Context.Visit(builder, "rowan");
            simulation.Apply(builder.Id, new PlayerCommand { Kind = CommandKind.Begin, Text = project.Id });
            Context.Visit(builder, "site");

            foreach (string item in project.Materials.Keys.Append("gold"))
            {
                simulation.Apply(builder.Id, new PlayerCommand { Kind = CommandKind.Deposit, Text = project.Id, Target = item });
            }
        }

        foreach (string kind in Catalog.Animals.Keys)
        {
            simulation.Apply(builder.Id, Asked(builder, new PlayerCommand { Kind = CommandKind.BuyAnimal, Text = kind }));
        }

        foreach (PetInfo pet in Catalog.Pets)
        {
            simulation.Apply(builder.Id, Asked(builder, new PlayerCommand { Kind = CommandKind.AdoptPet, Text = pet.Kind }));
        }

        MapState farm = State.MapOf("settlement")!;
        int column = 10;
        int row = 15;

        // A second chest at the end, since the ground under one of them may not take it.
        foreach (ItemInfo item in Catalog.Items.Values.Where(item => item.Kind is ItemKind.Placeable or ItemKind.Sapling).Append(Catalog.Items["chest"]))
        {
            Cell cell = farm.At("settlement", column, row);
            farm.Objects.Remove(farm.Index(cell));
            farm.Soil.Remove(farm.Index(cell));
            Context.Touch(farm, cell);
            Stand(builder, farm.Id, new Cell(cell.X, cell.Y + 1));
            Hold(builder, item.Id, 1);
            simulation.Apply(builder.Id, new PlayerCommand { Kind = CommandKind.Use, X = cell.X, Y = cell.Y });
            Run(0.5f);
            column += 2;

            if (column > 36)
            {
                column = 10;
                row += 2;
            }
        }

        foreach (PlayerState player in State.Players.Values)
        {
            foreach (int slot in Enumerable.Range(0, 30))
            {
                ItemInfo item = Catalog.Items.Values.ElementAt(random.Next(Catalog.Items.Count));
                player.Inventory[slot] = new ItemStack { Item = item.Id, Count = item.Stacks ? random.Next(1, 30) : 1 };
            }
        }

        int suitor = 0;

        foreach (PlayerState player in State.Players.Values.Take(2))
        {
            player.Relationship(Any(Catalog.Villagers.Skip(suitor++ * 8).Take(8).ToList()).Id).Status = RelationshipStatus.Married;
        }

        Context.Events.Clear();
    }

    private void Supply(PlayerState player, IReadOnlyDictionary<string, int> materials)
    {
        int spare = 35;

        foreach ((string item, int count) in materials)
        {
            int slot = player.Inventory.FindIndex(stack => stack is null);
            player.Inventory[slot < 0 ? spare-- : slot] = new ItemStack { Item = item, Count = count };
        }
    }

    // Makes something where it is made, with what it takes to hand and room for it, which chance alone seldom brings about.
    private void Make(PlayerState player)
    {
        RecipeInfo recipe = Any(Catalog.Recipes);

        foreach (int slot in Enumerable.Range(20, 16))
        {
            player.Inventory[slot] = null;
        }

        foreach (VillagerInfo info in Catalog.Villagers)
        {
            State.World.Lessons[info.Id] = int.MaxValue;
        }

        Supply(player, recipe.Ingredients);
        string station = recipe.Output.EndsWith("_bar", StringComparison.Ordinal) ? "furnace" : Catalog.Items[recipe.Output].Kind == ItemKind.Food ? "campfire" : "workbench";
        MapState farm = State.MapOf("settlement")!;

        if (farm.Objects.Where(pair => pair.Value.Item == station).Select(pair => pair.Key).ToList() is { Count: > 0 } found)
        {
            Stand(player, farm.Id, farm.OpenNear(farm.CellAt(found[0])));
            Check(false);
        }

        Send(player, new PlayerCommand { Kind = CommandKind.Craft, Text = recipe.Output, Number = random.Next(1, 4) });
    }

    // Goes to a chest on purpose, to put something away and take something out.
    private void Store(PlayerState player)
    {
        MapState farm = State.MapOf("settlement")!;
        List<int> chests = [.. farm.Objects.Where(pair => pair.Value.Contents is not null || pair.Value.Item == "chest").Select(pair => pair.Key).Order()];

        if (chests.Count == 0)
        {
            return;
        }

        List<int> placed = [.. chests.Where(key => farm.Objects[key].Kind == ObjectKind.Placed)];
        Cell chest = farm.CellAt(Any(placed.Count > 0 && random.Next(2) == 0 ? placed : chests));

        if (!Beside(player, farm, chest))
        {
            return;
        }

        // A chest holds nothing until it has been opened.
        Send(player, new PlayerCommand { Kind = CommandKind.Interact, X = chest.X, Y = chest.Y });
        Hold(player, Any<ItemInfo>([.. Catalog.Items.Values]).Id, random.Next(1, 20));
        Send(player, new PlayerCommand { Kind = CommandKind.ChestPut, X = chest.X, Y = chest.Y, Number = 11 });
        Send(player, new PlayerCommand { Kind = CommandKind.ChestTake, X = chest.X, Y = chest.Y, Number = random.Next(36) });
    }

    private void Hold(PlayerState player, string item, int count)
    {
        player.Inventory[11] = new ItemStack { Item = item, Count = Catalog.Items[item].Stacks ? count : 1 };
        player.Selected = 11;
        player.Stowed = false;
    }

    private void Stand(PlayerState player, string map, Cell cell)
    {
        if (player.Activity == PlayerActivity.Downed)
        {
            return;
        }

        services.Actions.Travel(Context, player, map, cell);
        player.Conversation = null;
        player.Activity = PlayerActivity.Idle;
        player.ActivitySeconds = 0;
        player.Seat = null;
        player.Hooked = null;
        MapState here = State.Maps[player.Map];

        if (!services.Movement.Fits(here, player.X, player.Y))
        {
            Cell open = here.OpenNear(cell);
            player.X = open.X + 0.5f;
            player.Y = open.Y + 0.6f;
        }
    }

    private PlayerCommand Asked(PlayerState player, PlayerCommand command)
    {
        string? screen = command.Kind switch
        {
            CommandKind.Buy => command.Target,
            CommandKind.Sell => "marigold",
            CommandKind.Upgrade or CommandKind.Enchant => "bram",
            CommandKind.BuyAnimal => "hazel",
            CommandKind.AdoptPet => "wren",
            CommandKind.Donate => "cassius",
            CommandKind.Supper => "juniper",
            CommandKind.Expedition => "samira",
            CommandKind.Crew => "board",
            CommandKind.Ride or CommandKind.Wait or CommandKind.Deliver => "river_dock",
            CommandKind.Errand => command.Text,
            CommandKind.ReadMail => "mail",
            CommandKind.Deposit => "site",
            CommandKind.Begin => command.Text.StartsWith("tent_", StringComparison.Ordinal) || command.Text.StartsWith("upgrade_", StringComparison.Ordinal) ? "board" : "rowan",
            CommandKind.Commission => "workshop",
            _ => null,
        };

        if (screen is not null)
        {
            Context.Visit(player, screen);
        }

        return command;
    }

    private T Any<T>(IReadOnlyList<T> list)
        => list[random.Next(list.Count)];

    private void Turn(int turn)
    {
        PlayerState[] here = [.. Context.Active];

        if (here.Length < 2 || (random.Next(150) == 0 && here.Length < 3))
        {
            string name = Any(names);
            last = "join " + name;
            simulation.Join(name, "key " + name);
            Check(false);
            return;
        }

        PlayerState player = Any(here);

        // The host quits in the middle of whatever is going on, and takes the game up again.
        if (random.Next(400) == 0)
        {
            last = "saving and loading";
            Reload(true);
            Check(false);
            return;
        }

        if (random.Next(250) == 0)
        {
            last = "leave " + player.Id;
            simulation.Leave(player.Id);
            Check(false);
            return;
        }

        if (player.InMenu && random.Next(3) == 0)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Menu });
        }

        if (player.Conversation is { } talk && random.Next(3) > 0)
        {
            Send(player, talk.Choices.Count > 0 && random.Next(2) == 0 ? new PlayerCommand { Kind = CommandKind.Reply, Text = Any(talk.Choices) } : new PlayerCommand { Kind = CommandKind.EndTalk });
            return;
        }

        if (player.Activity is PlayerActivity.Casting or PlayerActivity.Reeling && random.Next(2) == 0)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.FishDone, Number = random.Next(3) });
            Run(random.Next(1, 20) * 0.2f);
            return;
        }

        if (random.Next(60) == 0)
        {
            Direct();
            return;
        }

        if (random.Next(State.Seek.Running ? 8 : 150) == 0)
        {
            Seek(player);
            return;
        }

        if (random.Next(5) == 0)
        {
            Chore(player);
            return;
        }

        switch (random.Next(20))
        {
            case 0 or 1:
                Wander(player);
                break;
            case 2 or 3 or 4:
                Send(player, new PlayerCommand { Kind = CommandKind.Move, X = random.Next(-1, 2), Y = random.Next(-1, 2), Number = random.Next(2) });
                Run(random.Next(1, 8) * 0.15f);
                Send(player, new PlayerCommand { Kind = CommandKind.Move });
                break;
            case 5 or 6 or 7 or 8 or 9:
                Wield(player);
                break;
            case 10 or 11 or 12:
                Reach(player);
                break;
            default:
                Order(player);
                break;
        }

        if (turn % 4 == 0)
        {
            Run(random.Next(1, 6) * 0.1f);
        }

        if (turn % 97 == 96)
        {
            Turn();

            if (State.Phase != DayPhase.Evening)
            {
                Run(0.1f);
            }
        }
    }

    // The storyteller asks for anything at all.
    private void Direct()
    {
        VillagerInfo villager = Any(Catalog.Villagers);
        string item = Any<ItemInfo>([.. Catalog.Items.Values]).Id;
        string enemy = Any<string>([.. Catalog.Enemies.Keys]);
        string map = Any<string>([.. State.Maps.Keys.Order()]);
        int number = random.Next(-2, 40);
        string words = random.Next(4) == 0 ? new string('w', 2000) : "Hear ye.";
        int which = random.Next(8);
        last = $"the storyteller does {which} with {villager.Id} {item} {enemy} {map} {number}";
        List<(object, string, float, float)> open = Open();
        _ = which switch
        {
            0 => services.Director.SetForecast(Context, (Weather)random.Next(4)),
            1 => services.Director.Announce(Context, words),
            2 => services.Director.SendLetter(Context, villager.Name, words, random.Next(2) == 0 ? item : null),
            3 => services.Director.Encounter(Context, random.Next(2) == 0 ? enemy : Any<string>(["forage", "ore", "rock", "treasure", "stars", item]), map, number, words),
            4 => services.Director.Festival(Context, words, words),
            5 => services.Director.Welcome(Context, villager.Id),
            6 => services.Director.Say(Context, villager.Id, words),
            _ => services.Director.SetSchedule(Context, villager.Id, [new ScheduleEntry { Phase = (DayPhase)random.Next(3), Place = Any<string>([.. State.MapOf("settlement")!.Places.Keys.Where(key => key.StartsWith("settlement:", StringComparison.Ordinal)).Select(key => key["settlement:".Length..]).Order()]), Activity = words }]),
        };
        Stepped(open);
        Check(false);
    }

    // A game of hide and seek is got up, or somebody in one is gone looking for.
    private void Seek(PlayerState player)
    {
        if (!State.Seek.Running)
        {
            State.World.Weather = Weather.Sunny;
            State.Seek.Day = 0;
            string asked = Any(Catalog.Hiders).Villager;
            player.Conversation = new Conversation { Villager = asked, Line = "A game?" };
            Send(player, new PlayerCommand { Kind = CommandKind.HideAndSeek, Text = asked });
            return;
        }

        if (random.Next(2) == 0)
        {
            Run(random.Next(1, 10));
        }

        List<HiderState> unfound = [.. State.Seek.Hiders.Where(hider => !hider.Found)];

        if (unfound.Count == 0)
        {
            return;
        }

        HiderState sought = Any(unfound);
        Stand(player, sought.Map, sought.Spot);
        Act(player, CommandKind.Interact, random.Next(2) == 0 ? sought.Spot : sought.Cover);
    }

    private void Chore(PlayerState player)
    {
        switch (random.Next(11))
        {
            case 0 or 1:
                Farm(player);
                break;
            case 2:
                Harvest(player, "axe", ObjectKind.Tree, ObjectKind.Stump, ObjectKind.Bush, ObjectKind.FruitTree, ObjectKind.GiantCrop, ObjectKind.Sapling);
                break;
            case 3:
                Harvest(player, "pickaxe", ObjectKind.Rock, ObjectKind.Ore, ObjectKind.Urn, ObjectKind.Obstacle);
                break;
            case 4:
                Fish(player);
                break;
            case 5:
                Fight(player);
                break;
            case 6:
                Tend(player);
                break;
            case 7:
                Store(player);
                break;
            case 8:
                Make(player);
                break;
            case 9:
                Paint(player);
                break;
            default:
                Visit(player);
                break;
        }
    }

    // Paints at an easel on the map, setting one down first where there is none, and now and then walks off from it.
    private void Paint(PlayerState player)
    {
        MapState map = State.Maps[player.Map];
        List<int> easels = [.. map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "easel" }).Select(pair => pair.Key).Order()];

        if (easels.Count == 0)
        {
            Cell clear = new(random.Next(map.Width), random.Next(map.Height));

            if (map.IsBlocked(clear) || !Beside(player, map, clear))
            {
                return;
            }

            Hold(player, "easel", 1);
            player.Stowed = false;
            Act(player, CommandKind.Use, clear);
            return;
        }

        Cell easel = map.CellAt(Any(easels));

        if (!Beside(player, map, easel))
        {
            return;
        }

        Hold(player, "canvas", random.Next(1, 4));
        player.Stowed = false;
        Act(player, CommandKind.Interact, easel);

        if (random.Next(4) == 0)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Move, X = random.Next(-1, 2), Y = random.Next(-1, 2) });
            Run(0.3f);
            Send(player, new PlayerCommand { Kind = CommandKind.Move });
        }
        else
        {
            Run(random.Next(1, 40) * 0.2f);
        }
    }

    // Stands beside a tile, on whichever side is open.
    private bool Beside(PlayerState player, MapState map, Cell thing)
    {
        foreach (Cell side in (Cell[])[new(thing.X - 1, thing.Y), new(thing.X + 1, thing.Y), new(thing.X, thing.Y + 1), new(thing.X, thing.Y - 1)])
        {
            if (map.Contains(side) && !map.IsBlocked(side))
            {
                Stand(player, map.Id, side);
                Check(false);
                return true;
            }
        }

        return false;
    }

    private void Act(PlayerState player, CommandKind kind, Cell cell)
    {
        Send(player, new PlayerCommand { Kind = kind, X = cell.X, Y = cell.Y });
        Run(0.4f);
    }

    private void Farm(PlayerState player)
    {
        MapState map = random.Next(6) == 0 ? services.Actions.Map(Context, "greenhouse") : State.MapOf("settlement")!;
        Cell plot = map.Id == "greenhouse" ? new(random.Next(2, 9), random.Next(3, 7)) : map.At("settlement", random.Next(14, 20), random.Next(34, 37));

        if (!Beside(player, map, plot))
        {
            return;
        }

        player.Fullness = player.MaxFullness;
        SoilState? soil = map.SoilAt(plot);

        if (soil is null)
        {
            if (map.ObjectAt(plot) is null)
            {
                Hold(player, random.Next(4) == 0 ? "hoe_3" : "hoe", 1);
                Act(player, CommandKind.Use, plot);
            }

            return;
        }

        if (soil.Crop is not { } crop)
        {
            string[] seeds = [.. Catalog.Crops.Values.Where(info => map.Id == "greenhouse" || info.Seasons.Contains(State.World.Season)).Select(info => info.Id + "_seeds").Where(Catalog.Items.ContainsKey)];
            Hold(player, random.Next(8) == 0 ? "fertilizer" : Any(seeds), random.Next(1, 4));
            Act(player, CommandKind.Use, plot);
            return;
        }

        if (soil.Ripe(Catalog.Crops[crop]))
        {
            Act(player, CommandKind.Interact, plot);
            return;
        }

        Hold(player, random.Next(5) switch { 0 => "bone_meal", 1 => "mulch", 2 => "watering_can_3", _ => "watering_can" }, random.Next(1, 4));
        Act(player, CommandKind.Use, plot);

        // Crops are brought on faster than a season allows.
        if (random.Next(3) == 0)
        {
            soil.Days += 9;
            Context.Touch(map, plot);
        }
    }

    private void Harvest(PlayerState player, string tool, params ObjectKind[] kinds)
    {
        string[] maps = [.. State.Maps.Keys.Order()];
        MapState map = State.Maps[random.Next(3) == 0 ? Any(maps) : player.Map];
        List<int> found = [.. map.Objects.Where(pair => kinds.Contains(pair.Value.Kind)).Select(pair => pair.Key).Order()];

        if (found.Count == 0 || !Beside(player, map, map.CellAt(Any(found))))
        {
            return;
        }

        Cell thing = found.Select(map.CellAt).Where(cell => Math.Abs(cell.X + 0.5f - player.X) <= 1.1f && Math.Abs(cell.Y + 0.6f - player.Y) <= 1.1f).Cast<Cell?>().FirstOrDefault() ?? Aim(player);
        Hold(player, random.Next(3) == 0 ? tool + "_3" : tool, 1);

        for (int swing = random.Next(1, 9); swing > 0 && player.Activity == PlayerActivity.Idle; swing--)
        {
            player.Fullness = player.MaxFullness;
            Act(player, random.Next(6) == 0 ? CommandKind.Interact : CommandKind.Use, thing);
        }
    }

    private void Fish(PlayerState player)
    {
        string area = Any<string>(["settlement", "river", "coast", "forest", "marsh", "isle"]);
        MapState water = State.MapOf(area)!;
        List<Cell> banks = [.. water.CellsOf(area).Where(cell => water.GroundAt(cell) == Ground.Water)];

        if (banks.Count == 0 || !Beside(player, water, Any(banks)))
        {
            return;
        }

        Cell target = banks.OrderBy(cell => Math.Abs(cell.X + 0.5f - player.X) + Math.Abs(cell.Y + 0.6f - player.Y)).First();
        Hold(player, Any<string>(["rod", "rod_2", "rod_3", "rowboat"]), 1);
        player.Fullness = player.MaxFullness;
        Act(player, CommandKind.Use, target);

        for (int wait = 0; wait < 60 && player.Activity == PlayerActivity.Casting; wait++)
        {
            Run(0.5f);
        }

        if (player.Activity == PlayerActivity.Reeling)
        {
            Run(random.Next(1, 30) * 0.3f);
            Send(player, new PlayerCommand { Kind = CommandKind.FishDone, Number = random.Next(3) });
        }
    }

    private void Fight(PlayerState player)
    {
        if (State.Enemies.Count == 0)
        {
            return;
        }

        EnemyState foe = random.Next(2) == 0 && State.Enemies.Where(enemy => enemy.Map == player.Map).ToList() is { Count: > 0 } near ? Any(near) : Any(State.Enemies);
        MapState map = State.Maps[foe.Map];

        if (!Beside(player, map, new Cell((int)foe.X, (int)foe.Y)))
        {
            return;
        }

        Hold(player, Any<string>(["sword", "sword_3", "spear", "war_hammer", "bow", "bomb", "axe"]), 3);
        player.Inventory[10] = new ItemStack { Item = "arrow", Count = 20 };

        for (int swing = random.Next(1, 8); swing > 0 && State.Enemies.Contains(foe) && player.Activity == PlayerActivity.Idle; swing--)
        {
            player.Fullness = player.MaxFullness;
            player.Health = random.Next(8) == 0 ? 1 : player.MaxHealth;
            Act(player, CommandKind.Use, new Cell((int)foe.X, (int)foe.Y));
            Run(random.Next(1, 5) * 0.3f);
        }
    }

    // Puts things into the machines, stands, chests and feeders about, and takes what they made.
    private void Tend(PlayerState player)
    {
        MapState map = random.Next(4) == 0 ? State.Maps[player.Map] : State.MapOf("settlement")!;
        List<int> placed = [.. map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Placed or ObjectKind.Scenery or ObjectKind.Figure or ObjectKind.Board or ObjectKind.Bed or ObjectKind.Treasure or ObjectKind.DigSpot or ObjectKind.LadderDown or ObjectKind.Keepsake or ObjectKind.Trap or ObjectKind.FruitTree).Select(pair => pair.Key).Order()];

        if (placed.Count == 0)
        {
            return;
        }

        Cell thing = map.CellAt(Any(placed));

        if (!Beside(player, map, thing))
        {
            return;
        }

        MapObject found = map.ObjectAt(thing)!;
        string[] inputs = [.. Catalog.Machines.Where(recipe => recipe.Machine == found.Item).Select(recipe => recipe.Input).OfType<string>()];
        Hold(player, inputs.Length > 0 && random.Next(3) > 0 ? Any(inputs) : Any<ItemInfo>([.. Catalog.Items.Values]).Id, random.Next(1, 20));
        player.Stowed = random.Next(4) == 0;
        Act(player, CommandKind.Interact, thing);

        if (map.ObjectAt(thing)?.Contents is not null)
        {
            foreach (int _ in Enumerable.Range(0, random.Next(1, 6)))
            {
                CommandKind kind = Any<CommandKind>([CommandKind.ChestPut, CommandKind.ChestTake, CommandKind.ChestStack, CommandKind.Sort]);
                Send(player, new PlayerCommand { Kind = kind, X = thing.X, Y = thing.Y, Number = kind == CommandKind.Sort ? random.Next(2) : random.Next(36) });
            }
        }

        if (random.Next(6) == 0)
        {
            Hold(player, "axe_3", 1);
            player.Fullness = player.MaxFullness;
            Act(player, CommandKind.Use, thing);
        }
    }

    private void Visit(PlayerState player)
    {
        VillagerState friend = Any<VillagerState>([.. State.Villagers.Values]);

        if (!friend.Arrived || !State.Maps.TryGetValue(friend.Map, out MapState? map) || !Beside(player, map, new Cell((int)friend.X, (int)friend.Y)))
        {
            return;
        }

        VillagerInfo info = Catalog.Villager(friend.Id)!;
        Hold(player, random.Next(2) == 0 && info.Loved.Count > 0 ? Any<string>([.. info.Loved]) : Any<ItemInfo>([.. Catalog.Items.Values]).Id, random.Next(1, 5));
        player.Stowed = random.Next(2) == 0;
        player.Relationship(friend.Id).Points = Math.Max(player.Relationship(friend.Id).Points, random.Next(0, 2600));
        player.Relationship(friend.Id).Level = Math.Max(player.Relationship(friend.Id).Level, random.Next(0, 6));
        Act(player, CommandKind.Interact, new Cell((int)friend.X, (int)friend.Y));

        for (int reply = 0; reply < 3 && player.Conversation is { Choices.Count: > 0 } talk; reply++)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Reply, Text = Any(talk.Choices) });
        }

        if (random.Next(3) == 0)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Companion, Text = friend.Id });
        }
    }

    private void Wander(PlayerState player)
    {
        string[] maps = [.. State.Maps.Keys, "mine", "barrow", $"mine{random.Next(1, 25)}", $"barrow{random.Next(1, 11)}", "coop", "barn", "greenhouse", "overworld", "overworld", "overworld", "overworld", "overworld", "home"];
        string map = Any(maps);
        last = $"{player.Id} goes to {map}";
        MapState target = services.Actions.Map(Context, map is "mine" ? "mine1" : map is "barrow" ? "barrow1" : map);
        Cell cell = new(random.Next(1, target.Width - 1), random.Next(1, target.Height - 1));
        List<int> things = [.. target.Objects.Keys.Order()];

        if (things.Count > 0 && random.Next(4) > 0)
        {
            Cell thing = target.CellAt(Any(things));
            cell = new(thing.X + random.Next(-1, 2), thing.Y + random.Next(-1, 2));
        }
        else if (State.Enemies.Where(enemy => enemy.Map == target.Id).ToList() is { Count: > 0 } foes && random.Next(2) == 0)
        {
            EnemyState foe = Any(foes);
            cell = new((int)foe.X + 1, (int)foe.Y);
        }

        cell = new(Math.Clamp(cell.X, 0, target.Width - 1), Math.Clamp(cell.Y, 0, target.Height - 1));

        if (target.IsBlocked(cell))
        {
            cell = target.OpenNear(cell);
        }

        Stand(player, target.Id, cell);
        Check(false);
    }

    private Cell Aim(PlayerState player)
    {
        MapState map = State.Maps[player.Map];
        Cell at = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
        List<Cell> things = [];

        for (int y = -2; y <= 2; y++)
        {
            for (int x = -2; x <= 2; x++)
            {
                Cell cell = new(at.X + x, at.Y + y);

                if (map.ObjectAt(cell) is not null || map.SoilAt(cell) is not null || map.BuildingAt(cell) is not null)
                {
                    things.Add(cell);
                }
            }
        }

        things.AddRange(State.Villagers.Values.Where(villager => villager.Arrived && villager.Map == player.Map && MathF.Abs(villager.X - player.X) < 3 && MathF.Abs(villager.Y - player.Y) < 3).Select(villager => new Cell((int)villager.X, (int)villager.Y)));
        things.AddRange(State.Animals.Where(animal => animal.Map == player.Map && MathF.Abs(animal.X - player.X) < 3).Select(animal => new Cell((int)animal.X, (int)animal.Y)));
        things.AddRange(State.Pets.Where(pet => pet.Map == player.Map && MathF.Abs(pet.X - player.X) < 3).Select(pet => new Cell((int)pet.X, (int)pet.Y)));
        things.AddRange(Context.Active.Where(other => other != player && other.Map == player.Map).Select(other => new Cell((int)other.X, (int)other.Y)));
        return things.Count > 0 && random.Next(3) > 0 ? Any(things) : new Cell(at.X + random.Next(-2, 3), at.Y + random.Next(-2, 3));
    }

    private void Wield(PlayerState player)
    {
        ItemInfo[] handy = [.. Catalog.Items.Values.Where(item => item.Kind is ItemKind.Tool or ItemKind.Seed or ItemKind.Placeable or ItemKind.Sapling or ItemKind.Special)];
        string[] basics = ["hoe", "watering_can", "axe", "pickaxe", "sword", "rod", "parsnip_seeds"];
        string item = random.Next(6) switch
        {
            0 => Any<ItemInfo>([.. Catalog.Items.Values]).Id,
            1 or 2 => Any(basics),
            _ => Any(handy).Id,
        };
        Hold(player, item, random.Next(1, 6));
        player.Fullness = random.Next(10) == 0 ? random.Next(0, 5) : player.MaxFullness;

        for (int again = random.Next(1, 4); again > 0; again--)
        {
            Cell cell = Aim(player);
            Send(player, new PlayerCommand { Kind = CommandKind.Use, X = cell.X, Y = cell.Y });
            Run(random.Next(1, 5) * 0.2f);
        }
    }

    private void Reach(PlayerState player)
    {
        MapState map = State.Maps[player.Map];

        if (random.Next(2) == 0 && map.Buildings.Count > 0 && random.Next(3) == 0)
        {
            BuildingState building = Any(map.Buildings);
            Stand(player, map.Id, new Cell(building.Door.X, building.Door.Y + 1));
            Check(false);
            Send(player, new PlayerCommand { Kind = CommandKind.Interact, X = building.Door.X, Y = building.Door.Y });
            return;
        }

        List<int> placed = [.. map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Placed or ObjectKind.Scenery).Select(pair => pair.Key).Order()];

        if (placed.Count > 0 && random.Next(3) == 0)
        {
            Cell thing = map.CellAt(Any(placed));
            Cell beside = new(thing.X + (random.Next(2) == 0 ? -1 : 1), thing.Y);
            Stand(player, map.Id, map.OpenNear(beside));
            Check(false);
            Hold(player, Any<ItemInfo>([.. Catalog.Items.Values]).Id, random.Next(1, 30));
            player.Stowed = random.Next(3) == 0;

            for (int again = random.Next(1, 3); again > 0; again--)
            {
                Send(player, new PlayerCommand { Kind = CommandKind.Interact, X = thing.X, Y = thing.Y });
                Run(0.2f);
            }

            return;
        }

        if (random.Next(3) == 0)
        {
            Hold(player, Any<ItemInfo>([.. Catalog.Items.Values]).Id, random.Next(1, 30));
        }

        Cell cell = Aim(player);
        Send(player, new PlayerCommand { Kind = CommandKind.Interact, X = cell.X, Y = cell.Y });
    }

    private string Word(string property)
    {
        List<string> fitting = [.. texts.Where(pair => pair.Value == property).Select(pair => pair.Key)];
        return fitting.Count > 0 && random.Next(8) > 0 ? Any(fitting) : Any(words);
    }

    private void Order(PlayerState player)
    {
        CommandKind[] kinds = [.. Enum.GetValues<CommandKind>().Where(kind => kind is not (CommandKind.Move or CommandKind.Use or CommandKind.Interact or CommandKind.Chat))];
        CommandKind kind = Any(kinds);
        MapState map = State.Maps[player.Map];
        List<int> holding = [.. map.Objects.Where(pair => pair.Value.Contents is not null || pair.Value.Item is "cauldron" or "signpost" or "waystone").Select(pair => pair.Key).Order()];
        Cell cell = Aim(player);

        if (holding.Count > 0 && kind is CommandKind.ChestPut or CommandKind.ChestTake or CommandKind.ChestStack or CommandKind.Sort or CommandKind.Write or CommandKind.Brew or CommandKind.Waystone)
        {
            cell = map.CellAt(Any(holding));

            if (kind != CommandKind.Waystone && random.Next(3) > 0)
            {
                Stand(player, map.Id, map.OpenNear(new Cell(cell.X, cell.Y + 1)));
                Check(false);
            }
        }

        string text = Any(words);
        string target = Any(words);
        int number = random.Next(-4, 40);
        int other = random.Next(-2, 40);

        switch (kind)
        {
            case CommandKind.Craft:
                RecipeInfo recipe = Any(Catalog.Recipes);
                text = recipe.Output;
                number = random.Next(-1, 7);
                Supply(player, recipe.Ingredients.ToDictionary(pair => pair.Key, pair => pair.Value * 2));
                break;
            case CommandKind.Buy:
                VillagerInfo seller = Any<VillagerInfo>([.. Catalog.Villagers.Where(info => info.Stock.Count > 0)]);
                (target, text) = random.Next(4) == 0 ? (random.Next(2) == 0 ? "merchant" : "caravan", State.World.Wares.Count > 0 ? Any(State.World.Wares).Item : text) : (seller.Id, Any(seller.Stock).Item);
                break;
            case CommandKind.Waystone:
                text = State.Waystones().Select(stone => stone.Map).DefaultIfEmpty("overworld").ElementAt(0);
                break;
            case CommandKind.Errand or CommandKind.Kindness or CommandKind.Companion or CommandKind.Challenge or CommandKind.ReturnKeepsake:
                text = Any(Catalog.Villagers).Id;

                if (random.Next(2) == 0 && State.Villagers[text] is { } friend && State.Maps.ContainsKey(friend.Map))
                {
                    Stand(player, friend.Map, new Cell((int)friend.X - 1, (int)friend.Y));
                    Check(false);
                }

                break;
            case CommandKind.HideAndSeek:
                text = Any(Catalog.Hiders).Villager;
                break;
            case CommandKind.Deposit or CommandKind.Begin:
                text = Any(Catalog.Projects).Id;
                break;
            case CommandKind.BuyAnimal:
                text = Word("Animals");
                break;
            case CommandKind.Decorate:
                text = random.Next(2) == 0 ? "floor" : "wall";
                number = random.Next(-1, 8);
                break;
            case CommandKind.PlaySong:
                text = Word("Songs");
                State.World.Songs.Add(text);
                break;
            case CommandKind.ChoosePerk:
                text = Word("Perks");
                break;
            case CommandKind.Offer:
                text = Word("Boons");
                break;
            case CommandKind.Brew:
                text = Word("Brews");
                break;
            case CommandKind.Customize:
                text = Attires.Dressed(Appearances.Pleasant(random, [])).Code;
                break;
            default:
                break;
        }

        Send(player, Asked(player, new PlayerCommand { Kind = kind, X = cell.X, Y = cell.Y, Number = number, Other = other, Text = text, Target = target }));
    }

    private void Send(PlayerState player, PlayerCommand command)
    {
        last = $"{player.Id} on {player.Map} at {player.X:0.0},{player.Y:0.0} holding {player.Held} sends {command.Kind} N{command.Number} O{command.Other} T'{command.Text}' G'{command.Target}' X{command.X} Y{command.Y} on day {State.World.Day}";
        Dictionary<string, int> before = Stock();
        string? held = player.Held;
        List<(object, string, float, float)> open = Open();
        string was = services.Json.Fingerprint(player.Inventory) + State.World.Money;
        simulation.Apply(player.Id, command);
        director.Update(simulation, 0);

        if (was != services.Json.Fingerprint(player.Inventory) + State.World.Money)
        {
            Done[command.Kind] = Done.GetValueOrDefault(command.Kind) + 1;
        }

        if (command.Kind is CommandKind.Swap or CommandKind.Sort or CommandKind.ChestPut or CommandKind.ChestTake or CommandKind.ChestStack or CommandKind.Equip or CommandKind.Select or CommandKind.Menu)
        {
            Dictionary<string, int> after = Stock();

            foreach (string item in before.Keys.Union(after.Keys).Where(item => before.GetValueOrDefault(item) != after.GetValueOrDefault(item)))
            {
                Fault($"move {command.Kind} {item}", $"moving things changed how much {item} there is from {before.GetValueOrDefault(item)} to {after.GetValueOrDefault(item)}: {last}");
            }
        }
        else if (command.Kind is CommandKind.Use)
        {
            Dictionary<string, int> after = Stock();

            foreach (string item in before.Keys.Where(item => item != held && item != "fertilizer" && !(item == "arrow" && held is not null && held.Contains("bow", StringComparison.Ordinal)) && after.GetValueOrDefault(item) < before[item]))
            {
                Fault($"lost {held} {item}", $"using {held} lost {item}, from {before[item]} to {after.GetValueOrDefault(item)}: {last}");
            }
        }

        Stepped(open);
        Check(false);
    }

    private void Run(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            last = $"a step after {(last.StartsWith("a step after ", StringComparison.Ordinal) ? last["a step after ".Length..] : last)}";
            List<(object, string, float, float)> open = Open();
            simulation.Step(MathF.Min(0.1f, left));
            director.Update(simulation, MathF.Min(0.1f, left));
            Stepped(open);
            bool ended = simulation.DayEnded;
            Check(ended);

            if (ended)
            {
                break;
            }
        }
    }

    private Dictionary<string, int> Stock()
    {
        Dictionary<string, int> found = [];

        void Count(string? item, int count)
        {
            if (item is not null)
            {
                found[item] = found.GetValueOrDefault(item) + count;
            }
        }

        foreach (PlayerState player in State.Players.Values)
        {
            foreach (ItemStack stack in player.Inventory.OfType<ItemStack>())
            {
                Count(stack.Item, stack.Count);
            }

            Count(player.Ring, 1);
            Count(player.Hat, 1);
            Count(player.Boots, 1);
            Count(player.Armor, 1);
            Count(player.Tackle, 1);
        }

        foreach (ItemStack stack in State.Maps.Values.SelectMany(map => map.Objects.Values).SelectMany(thing => thing.Contents ?? []).OfType<ItemStack>())
        {
            Count(stack.Item, stack.Count);
        }

        foreach (DropState drop in State.Drops)
        {
            Count(drop.Item, drop.Count);
        }

        return found;
    }

    private IEnumerable<(object Who, string Map, float X, float Y)> Bodies()
        => Context.Active.Where(player => player.Activity is PlayerActivity.Idle or PlayerActivity.Swinging && !player.Afloat).Select(player => ((object)player, player.Map, player.X, player.Y))
            .Concat(State.Villagers.Values.Where(villager => villager.Arrived && villager.Following is null).Select(villager => ((object)villager, villager.Map, villager.X, villager.Y)))
            .Concat(State.Animals.Select(animal => ((object)animal, animal.Map, animal.X, animal.Y)))
            .Concat(State.Slimes.Select(slime => ((object)slime, "hutch", slime.X, slime.Y)))
            .Concat(State.Pets.Where(pet => pet.Follows is null).Select(pet => ((object)pet, pet.Map, pet.X, pet.Y)));

    private List<(object, string, float, float)> Open()
        => [.. Bodies().Where(body => State.Maps.TryGetValue(body.Map, out MapState? map) && services.Movement.Fits(map, body.X, body.Y, false, true)).Select(body => (body.Who, body.Map, body.X, body.Y))];

    // Whoever stood in the open and has not stirred must still be in the open.
    private void Stepped(List<(object, string, float, float)> open)
    {
        Dictionary<object, (string Map, float X, float Y)> now = Bodies().ToDictionary(body => body.Who, body => (body.Map, body.X, body.Y));

        foreach ((object who, string name, float x, float y) in open)
        {
            if (now.TryGetValue(who, out (string Map, float X, float Y) body) && body == (name, x, y) && State.Maps.TryGetValue(name, out MapState? map) && !services.Movement.Fits(map, x, y, false, true))
            {
                Cell cell = new((int)x, (int)y);
                Fault($"buried {who.GetType().Name} {map.ObjectAt(cell)?.Item}", $"something was put on a {who.GetType().Name} on {name} at {x},{y} ({map.GroundAt(cell)}, {map.ObjectAt(cell)?.Item}): {last}");
            }
        }
    }

    private long Trace(MapState map, int index)
    {
        HashCode hash = new();
        hash.Add(map.Tiles[index]);

        if (map.Objects.TryGetValue(index, out MapObject? thing))
        {
            hash.Add((thing.Kind, thing.Item, thing.Health, thing.Age, thing.Making, thing.Yield, thing.Fruit, thing.Text));
            hash.Add(thing.Dye);

            foreach (ItemStack? stack in thing.Contents ?? [])
            {
                hash.Add((stack?.Item, stack?.Count));
            }
        }

        if (map.Soil.TryGetValue(index, out SoilState? soil))
        {
            hash.Add((soil.Watered, soil.Crop, soil.Days, soil.Harvested, soil.Fertilized, soil.Mulched, soil.Fed));
        }

        return hash.ToHashCode();
    }

    private Dictionary<int, long> Marks(MapState map)
    {
        Dictionary<int, long> marks = [];

        foreach (int index in map.Objects.Keys.Concat(map.Soil.Keys))
        {
            if (index >= 0 && index < map.Tiles.Length)
            {
                marks[index] = Trace(map, index);
            }
        }

        return marks;
    }

    private void Remember()
    {
        shadow.Clear();

        foreach (MapState map in State.Maps.Values)
        {
            shadow[map.Id] = Marks(map);
        }

        Context.ChangedCells.Clear();
        Context.ChangedMaps.Clear();
        Happened.AddRange(Context.Events);
        Context.Events.Clear();
        Context.Talks.Clear();
    }

    // What the host would not send, others would never see.
    private void Touched()
    {
        foreach (MapState map in State.Maps.Values)
        {
            Dictionary<int, long> now = Marks(map);

            if (!Context.ChangedMaps.Contains(map.Id))
            {
                if (!shadow.TryGetValue(map.Id, out Dictionary<int, long>? then))
                {
                    Fault("new map " + map.Id, $"the new map {map.Id} was not marked: {last}");
                }
                else
                {
                    foreach (int index in now.Keys.Union(then.Keys))
                    {
                        if (now.GetValueOrDefault(index) != then.GetValueOrDefault(index) && !Context.ChangedCells.Contains((map.Id, index)))
                        {
                            Cell cell = map.CellAt(index);
                            string what = map.ObjectAt(cell)?.Item ?? (map.SoilAt(cell) is null ? "nothing" : "soil");
                            Fault($"unmarked {what} {last.Split(" sends ").Last().Split(' ')[0]}", $"a change to {what} at {cell.X},{cell.Y} on {map.Id} was not marked: {last}");
                        }
                    }
                }
            }

            shadow[map.Id] = now;
        }

        foreach (string gone in shadow.Keys.Where(id => !State.Maps.ContainsKey(id)).ToList())
        {
            if (!Context.ChangedMaps.Contains(gone))
            {
                Fault("gone map " + gone, $"the map {gone} went unmarked: {last}");
            }

            shadow.Remove(gone);
        }

        Context.ChangedCells.Clear();
        Context.ChangedMaps.Clear();
        Happened.AddRange(Context.Events);
        Context.Events.Clear();
        Context.Talks.Clear();
    }

    private void Fault(string key, string what)
        => faults.TryAdd(key, (State.World.Day, what));

    private void Check(bool dawn)
    {
        if (mirror is not { Joined: true })
        {
            Touched();
        }
        else
        {
            mirror.Update(0.1f);

            foreach ((string where, string what) in mirror.Differences())
            {
                Fault("sync " + where, $"{what}: {last}");
            }
        }

        WorldFacts world = State.World;

        if (world.Money < 0)
        {
            Fault("money", $"money is {world.Money}: {last}");
        }

        foreach (PlayerState player in State.Players.Values)
        {
            foreach (ItemStack stack in player.Inventory.OfType<ItemStack>())
            {
                Stack(stack, player.Id + "'s pack");
            }

            if (player.Inventory.Count != 36 || player.Selected is < 0 or >= 12)
            {
                Fault("pack", $"{player.Id} has a pack of {player.Inventory.Count} and holds slot {player.Selected}: {last}");
            }

            if (player.Health < 0 || player.Health > player.MaxHealth || player.Fullness < 0 || player.Fullness > player.MaxFullness)
            {
                Fault("vigor", $"{player.Id} has health {player.Health}/{player.MaxHealth} and fullness {player.Fullness}/{player.MaxFullness}: {last}");
            }

            if (!State.Maps.TryGetValue(player.Map, out MapState? map))
            {
                if (player.Connected)
                {
                    Fault("nowhere", $"{player.Id} is on the missing map {player.Map}: {last}");
                }
            }
            else if (!(player.X >= 0 && player.Y >= 0 && player.X <= map.Width && player.Y <= map.Height))
            {
                Fault("off", $"{player.Id} is off {player.Map} at {player.X},{player.Y}: {last}");
            }
            else if (dawn && player.Connected && !services.Movement.Fits(map, player.X, player.Y, false, true))
            {
                Fault("dawn " + player.Map, $"{player.Id} wakes inside something on {player.Map} at {player.X},{player.Y}: {last}");
            }

            if (player.Activity == PlayerActivity.Reeling && player.Hooked is null)
            {
                Fault("reeling", $"{player.Id} reels in nothing: {last}");
            }
        }

        foreach (DropState drop in State.Drops)
        {
            if (drop.Count < 1 || !Catalog.Items.ContainsKey(drop.Item) || !float.IsFinite(drop.X) || !float.IsFinite(drop.Y))
            {
                Fault("drop " + drop.Item, $"a drop of {drop.Item} x{drop.Count} at {drop.X},{drop.Y}: {last}");
            }
        }

        foreach ((string name, int count, int limit) in (ReadOnlySpan<(string, int, int)>)[
            ("drops", State.Drops.Count, 600), ("letters", world.Letters.Count, 80), ("journal", world.Journal.Count, 400),
            ("enemies", State.Enemies.Count, 400), ("critters", State.Critters.Count, 100), ("birds", State.Birds.Count, 60), ("arrows", State.Arrows.Count, 40), ("bombs", State.Bombs.Count, 40),
            ("animals", State.Animals.Count, 40), ("slimes", State.Slimes.Count, 40), ("matches", State.Matches.Count, 8), ("children", world.Children.Count, 8), ("hiders", State.Seek.Hiders.Count, 3), ("maps", State.Maps.Count, 90), ("launches", world.Launches.Count, 100)])
        {
            if (count > limit)
            {
                Fault("many " + name, $"there are {count} {name}: {last}");
            }
        }

        foreach (VillagerState lost in State.Villagers.Values.Where(villager => villager.Map == "hiding" && (dawn || !State.Seek.Holds(villager.Id))))
        {
            Fault("hidden " + lost.Id, $"{lost.Id} is still hiding with no game on: {last}");
        }

        // A ferry trip leaves away_<villager> at -1 on purpose once the souvenir is sent.
        foreach (KeyValuePair<string, int> total in world.Totals.Where(total => total.Value < 0 && !total.Key.StartsWith("away_", StringComparison.Ordinal)))
        {
            Fault("total " + total.Key, $"the total {total.Key} is {total.Value}: {last}");
        }
    }

    private void Stack(ItemStack stack, string where)
    {
        if (!Catalog.Items.TryGetValue(stack.Item, out ItemInfo? info))
        {
            Fault("unknown " + stack.Item, $"{where} holds the unknown {stack.Item}: {last}");
        }
        else if (stack.Count < 1 || (!info.Stacks && stack.Count > 1))
        {
            Fault("stack " + stack.Item, $"{where} holds {stack.Item} x{stack.Count}: {last}");
        }
    }

    private void Maps()
    {
        foreach (MapState map in State.Maps.Values)
        {
            foreach ((int index, MapObject thing) in map.Objects)
            {
                if (index < 0 || index >= map.Width * map.Height)
                {
                    Fault("outside " + map.Id, $"{thing.Item} lies outside {map.Id} at {index}: {last}");
                    continue;
                }

                Cell cell = map.CellAt(index);
                Ground ground = map.GroundAt(cell);

                if (ground is Ground.Void or Ground.Chasm or Ground.Lava || (ground == Ground.Water && thing.Kind == ObjectKind.Placed && thing.Item != "crab_pot"))
                {
                    Fault($"ground {thing.Item} {ground}", $"{thing.Item} stands on {ground} on {map.Id} at {cell.X},{cell.Y}: {last}");
                }

                if (thing.Kind is ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Tree or ObjectKind.Sapling or ObjectKind.Treasure && map.BuildingAt(cell) is { } building)
                {
                    Fault($"built over {thing.Item}", $"{thing.Item} is inside the {building.Id} on {map.Id} at {cell.X},{cell.Y}: {last}");
                }

                foreach (ItemStack stack in (thing.Contents ?? []).OfType<ItemStack>())
                {
                    Stack(stack, $"{thing.Item} on {map.Id}");
                }
            }

            foreach ((int index, SoilState soil) in map.Soil)
            {
                Cell cell = map.CellAt(index);

                if (map.BuildingAt(cell) is not null || map.GroundAt(cell) is not (Ground.Grass or Ground.Dirt))
                {
                    Fault("soil " + map.Id, $"soil lies where none can on {map.Id} at {cell.X},{cell.Y} ({map.GroundAt(cell)}): {last}");
                }

                if (map.ObjectAt(cell) is { Kind: not (ObjectKind.Placed or ObjectKind.GiantCrop or ObjectKind.Figure or ObjectKind.Keepsake) } over)
                {
                    Fault($"soil under {over.Item}", $"{over.Item} is on top of soil ({soil.Crop}) on {map.Id} at {cell.X},{cell.Y}: {last}");
                }
            }
        }

        List<int> ids = [.. State.Drops.Select(drop => drop.Id), .. State.Enemies.Select(enemy => enemy.Id), .. State.Animals.Select(animal => animal.Id), .. State.Pets.Select(pet => pet.Id), .. State.World.Letters.Select(letter => letter.Id)];

        foreach (IGrouping<int, int> repeat in ids.GroupBy(id => id).Where(group => group.Count() > 1))
        {
            Fault("ids", $"the number {repeat.Key} is used {repeat.Count()} times: {last}");
        }
    }

    private void Turn()
    {
        List<PlayerState> everyone = [.. Context.Active];

        foreach (PlayerState player in everyone)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Menu });
        }

        if (State.Phase == DayPhase.Evening)
        {
            foreach (PlayerState player in everyone.Where(player => player.Activity != PlayerActivity.Downed))
            {
                player.Activity = PlayerActivity.Sleeping;
                player.Resting = false;
            }

            return;
        }

        List<PlayerState> standing = [.. everyone.Where(player => player.Activity != PlayerActivity.Downed)];

        foreach (PlayerState player in standing)
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Vote, Number = 1 });
        }

        Send(standing[0], new PlayerCommand { Kind = CommandKind.MoveOn, Number = 3 });

        foreach (PlayerState player in standing.Skip(1))
        {
            Send(player, new PlayerCommand { Kind = CommandKind.Vote, Number = 1 });
        }
    }

    private void End(int day)
    {
        int today = State.World.Day;

        for (int attempt = 0; attempt < 8 && State.World.Day == today; attempt++)
        {
            Turn();
            Run(0.1f);
        }

        if (State.World.Day == today)
        {
            Fault("stuck day", $"the day would not end: {string.Join("; ", Context.Active.Select(player => $"{player.Id} {player.Activity}"))}: {last}");
        }

        last = $"the night before day {State.World.Day}";
        Maps();
        Reload(day % 3 == 2);

        // Seasons and years turn sooner than they would by playing them through.
        if (day % 3 == 1)
        {
            State.World.Day += random.Next(5, 30);
        }

        State.World.Money = Math.Max(State.World.Money, 100_000);
    }

    private void Reload(bool play)
    {
        string saved = services.Json.Write(State);
        GameState copy = services.Json.Read<GameState>(saved);
        Differ(saved, services.Json.Write(copy), "a save does not read back as it was written");
        services.Upgrade.Apply(copy);
        Differ(saved, services.Json.Write(copy), "loading a save changes it");
        byte[] packet = services.Wire.Pack(new NetMessage { State = State });

        if (services.Wire.Unpack(packet, 8_000_000) is null)
        {
            Fault("wire", $"the game is too large to send to someone joining: {packet.Length} bytes packed, {saved.Length} written");
        }

        if (!play)
        {
            return;
        }

        string[] players = [.. Context.Active.Select(player => player.Id)];
        simulation = services.Simulations.Create(services.Json.Read<GameState>(saved));
        // A shared game is taken up as the host takes it up, with the friend joining again.
        mirror?.Join(simulation, director, "Ada", "Di");

        foreach (string player in players.Where(player => !State.Players[player].Connected))
        {
            simulation.Resume(player, "key " + player);
        }

        Remember();
    }

    private void Differ(string before, string after, string what)
    {
        if (before == after)
        {
            return;
        }

        int at = 0;

        while (at < before.Length && at < after.Length && before[at] == after[at])
        {
            at++;
        }

        Fault(what, $"{what}: ...{before.Substring(Math.Max(0, at - 150), Math.Min(300, before.Length - Math.Max(0, at - 150)))}... became ...{after.Substring(Math.Max(0, at - 150), Math.Min(300, after.Length - Math.Max(0, at - 150)))}...");
    }
}
