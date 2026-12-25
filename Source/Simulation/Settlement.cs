namespace Markwardt.TownSim;

/// <summary>How the settlement grows: newcomers, obstacles, shared projects and homes.</summary>
internal interface ISettlement
{
    /// <summary>Gets whether a villager is on the message board, which is so once the neighbors who come before them live here.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when the board lists them.</returns>
    bool IsListed(ISimContext context, string villager);

    /// <summary>Gets everything a villager waits for besides a tent and supplies: the task that brings them and what they ask, such as an open road, each with whether it has happened.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The requirements, empty when there are none.</returns>
    IReadOnlyList<PlotRequirement> Requirements(ISimContext context, string villager);

    /// <summary>Gets whether what a villager asks beyond a tent and supplies, such as their task done and an open road, has happened, so that they may move in.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when nothing else holds them back.</returns>
    bool CanMoveIn(ISimContext context, string villager);

    /// <summary>Gets whether a villager is listed and may move in.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when nothing holds them back but a tent and supplies.</returns>
    bool IsEligible(ISimContext context, string villager);

    /// <summary>Moves a villager in, into the tent raised for them, or one raised now when there is none.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>False when they live here already.</returns>
    bool Welcome(ISimContext context, string villager);

    /// <summary>Invites every villager whose tent stands and who can now move in, and moves in every villager who was invited the day before.</summary>
    /// <param name="context">The game.</param>
    void CheckArrivals(ISimContext context);

    /// <summary>Gets what a villager must be given each day, as the least a meal may sell for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The gold, with one for any food at all.</returns>
    int Meal(ISimContext context, string villager);

    /// <summary>Gets the dish a villager is craving today, a different one of the dishes they like or love each day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The dish, or null when none of their favourites is a dish good enough for what they expect.</returns>
    string? Craving(ISimContext context, string villager);

    /// <summary>Gives a villager a meal from the pack.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who feeds them.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="item">The dish to give, or an empty string for the best one they carry that is good enough.</param>
    void Feed(ISimContext context, PlayerState player, string villager, string item = "");

    /// <summary>Gets the favors a villager asks for now: those whose earlier favors are done, that suit how grand their home is and are not done yet.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The favors, none when they have not come or have nothing more to ask.</returns>
    IReadOnlyList<TaskInfo> Asked(ISimContext context, string villager);

    /// <summary>Puts into general words, a sentence or two, what doing a favor opens up, without naming it all.</summary>
    /// <param name="context">The game.</param>
    /// <param name="task">The favor.</param>
    /// <returns>The words, or null when it opens up nothing but a better home, which is told apart.</returns>
    string? Gives(ISimContext context, TaskInfo task);

    /// <summary>Gets the small notices that go up as the scene ending a task says what it opens, one for each kind of thing.</summary>
    /// <param name="context">The game.</param>
    /// <param name="task">The favor.</param>
    /// <returns>The notices, none when it opens nothing.</returns>
    IReadOnlyList<string> Opened(ISimContext context, TaskInfo task);

    /// <summary>Gets the names of what doing a task opens up: villagers who may be asked to move in, obstacles, buildings, a better home or, failing those, the tasks that follow.</summary>
    /// <param name="context">The game.</param>
    /// <param name="task">The task.</param>
    /// <returns>The names, never empty.</returns>
    IReadOnlyList<string> Unlocks(ISimContext context, TaskInfo task);

    /// <summary>Starts the scene that ends a finished task, with the villager the player is talking to, if everyone who is not resting is there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player who asked.</param>
    /// <param name="task">The task.</param>
    void Tell(ISimContext context, PlayerState player, string task);

    /// <summary>Takes a player's answer to the scene they are in: on to the next line, or a gesture to a question.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="text">What they chose.</param>
    void Carry(ISimContext context, PlayerState player, string text);

    /// <summary>Moves the scene being played on by some seconds, and calls off one nobody is left in.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The seconds that passed.</param>
    void Stage(ISimContext context, float seconds);

    /// <summary>Gives a villager some of what a favor of theirs needs, from the pack, and marks the favor ready to be told of when it is all there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who gives it.</param>
    /// <param name="task">The favor.</param>
    /// <param name="item">The item to give, or an empty string for all that are wanted.</param>
    /// <param name="count">How many to give, or 0 for as many as are wanted.</param>
    void Provide(ISimContext context, PlayerState player, string task, string item, int count);

    /// <summary>Gets the recipes a villager could show the settlement now that it has not yet been shown them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The recipes, none when there is nothing new.</returns>
    IReadOnlyList<RecipeInfo> Lessons(ISimContext context, string villager);

    /// <summary>Tells whether a villager who lives here has an event of lessons waiting for the next time someone talks to them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True before they have introduced themselves, and when their home has a new thing to show.</returns>
    bool Waits(ISimContext context, string villager);

    /// <summary>Begins a villager's event of lessons if talking to them has one waiting: their introduction when they first speak after moving in, and the new things they can show once their home is better. Everyone present is told it together, and what it teaches is known to every player afterward.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player who spoke to them.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when the event began or its teller waits for everyone to be there, so there is no talk this time.</returns>
    bool Teach(ISimContext context, PlayerState player, string villager);

    /// <summary>Counts a day of meals given or missed, which makes a villager hungry and then unhappy.</summary>
    /// <param name="context">The game.</param>
    void Nightfall(ISimContext context);

    /// <summary>Notes what the players carry, so that recipes of what they have seen are known, and completes the mission steps they have reached.</summary>
    /// <param name="context">The game.</param>
    void Advance(ISimContext context);

    /// <summary>Gets how far along a mission step is.</summary>
    /// <param name="context">The game.</param>
    /// <param name="mission">The step.</param>
    /// <returns>The count, which completes the step at its target.</returns>
    int Progress(ISimContext context, MissionInfo mission);

    /// <summary>Lists the plots that can be built now, started or not.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The plots, in the order they are shown.</returns>
    IReadOnlyList<PlotInfo> Plots(ISimContext context);

    /// <summary>Starts construction of a plot, which fences its ground off and puts its sign up. Nothing is paid for it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="plot">The plot.</param>
    /// <param name="at">The tile of the top left corner of the construction area, or null to take the first free place near where the building is usually put. Tents and homes ignore it.</param>
    /// <returns>False when it could not be started: it is not on offer, it is started already or the area is not free.</returns>
    bool Begin(ISimContext context, string plot, Cell? at = null);

    /// <summary>Gets how wide and how tall the construction area of a plot is.</summary>
    /// <param name="context">The game.</param>
    /// <param name="plot">The plot.</param>
    /// <returns>The width and height, or null when the plot is not one that a player places.</returns>
    (int Width, int Height)? AreaSize(ISimContext context, string plot);

    /// <summary>Works out what a construction area needs to be free and which of its tiles are not.</summary>
    /// <param name="context">The game.</param>
    /// <param name="plot">The project, started or built or neither.</param>
    /// <param name="at">The tile of the top left corner of the area.</param>
    /// <returns>The area, or null when the project is not a building of its own.</returns>
    PlacementInfo? Layout(ISimContext context, string plot, Cell at);

    /// <summary>Finds the first place a construction area could go, nearest where the building is usually put.</summary>
    /// <param name="context">The game.</param>
    /// <param name="plot">The project.</param>
    /// <returns>The top left corner of the area, or null when there is no room.</returns>
    Cell? Suggest(ISimContext context, string plot);

    /// <summary>Moves a construction area that has been started (a tent's with its door), or a building that stands, to another free place.</summary>
    /// <param name="context">The game.</param>
    /// <param name="plot">The project.</param>
    /// <param name="at">The tile of the top left corner of the new area.</param>
    /// <returns>False when it is not there to move or the new area is not free.</returns>
    bool Relocate(ISimContext context, string plot, Cell at);

    /// <summary>Puts some of what a player carries, or of the purse, into a started construction.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who gives.</param>
    /// <param name="plot">The plot.</param>
    /// <param name="item">The item, or "gold" for money from the purse.</param>
    /// <param name="count">How many, or 0 for as many as it still needs and they have.</param>
    void Deposit(ISimContext context, PlayerState player, string plot, string item, int count);

    /// <summary>Opens the screen of the construction sign on a tile, if one stands there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who looked.</param>
    /// <param name="map">The map the player is on.</param>
    /// <param name="target">The tile.</param>
    /// <returns>True when a sign stands there.</returns>
    bool Sign(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Clears an obstacle, paid for from what the players on hand carry.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="obstacle">The obstacle.</param>
    void Clear(ISimContext context, PlayerState player, string obstacle);

    /// <summary>Stands a building in open country. What was set down or sown where it goes is moved out of its way, and so is whoever stands there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="building">The building.</param>
    void Stand(ISimContext context, MapState map, BuildingState building);

    /// <summary>Clears one tile for something to be set on it, giving back or moving aside what was there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    void Vacate(ISimContext context, MapState map, Cell cell);

    /// <summary>Takes money from the purse and materials from whoever is playing, if between them they have enough.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked, whose pack is drawn on first.</param>
    /// <param name="materials">The items wanted.</param>
    /// <param name="gold">The money wanted.</param>
    /// <returns>False, with nothing taken, when something is short.</returns>
    bool Pay(ISimContext context, PlayerState player, IReadOnlyDictionary<string, int> materials, int gold);

    /// <summary>Puts a cost into words.</summary>
    /// <param name="context">The game.</param>
    /// <param name="materials">The items.</param>
    /// <param name="gold">The money.</param>
    /// <returns>The words.</returns>
    string Price(ISimContext context, IReadOnlyDictionary<string, int> materials, int gold);

    /// <summary>Stands a building on a map, clearing wild growth from its ground and setting what farmers put there down beside it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="building">The building.</param>
    void Erect(ISimContext context, MapState map, BuildingState building);

    /// <summary>Raises the settlement and the homes to match what has been achieved.</summary>
    /// <param name="context">The game.</param>
    void Grow(ISimContext context);
}

/// <inheritdoc />
internal sealed class Settlement(IMapGenerator generator, ICinema cinema) : ISettlement
{
    private readonly int tentWidth = 8;
    private readonly int tentHeight = 5;

    /// <inheritdoc />
    public bool IsListed(ISimContext context, string villager)
        => context.Catalog.Recruits.FirstOrDefault(known => known.Villager == villager) is { } recruit
            && recruit.After.All(before => context.State.Villagers[before].Arrived)
            && (context.Catalog.Villager(villager)?.Island is null || context.State.World.Total("resident_" + villager) > 0);

    /// <inheritdoc />
    public IReadOnlyList<PlotRequirement> Requirements(ISimContext context, string villager)
    {
        List<PlotRequirement> found = [];

        if (context.Catalog.Recruits.FirstOrDefault(known => known.Villager == villager)?.Task is { } id && context.Catalog.Task(id) is { } task)
        {
            found.Add(new PlotRequirement { Text = $"{context.Catalog.Villager(task.Villager)!.Name}'s task, {task.Title}", Met = context.State.World.Tasks.Contains(id) });
        }

        if (context.Catalog.Villager(villager)?.ArrivalCondition is { } condition)
        {
            found.Add(new PlotRequirement { Text = condition.TrimEnd('.'), Met = Arrival(context, villager) });
        }

        return found;
    }

    /// <inheritdoc />
    public bool CanMoveIn(ISimContext context, string villager)
        => (context.Catalog.Recruits.FirstOrDefault(known => known.Villager == villager)?.Task is not { } id || context.State.World.Tasks.Contains(id)) && Arrival(context, villager);

    private bool Arrival(ISimContext context, string villager)
    {
        WorldFacts world = context.State.World;

        return villager switch
        {
            "pell" or "rowan" or "marigold" or "bram" or "hazel" or "tamsin" => true,
            "sable" or "elowen" => world.Cleared.Contains("log"),
            "finn" => world.Cleared.Contains("bridge"),
            "juniper" => context.State.Villagers.Values.Count(other => other.Arrived) >= 4 && world.Projects.Contains("well"),
            "cassius" => world.Total("depth") >= 5,
            "wren" => world.Total("animal_goods") >= 5,
            "orrin" => world.Total("depth") >= 8,
            "samira" => world.Cleared.Contains("dunegate"),
            "ione" => world.Tier >= 3,
            "lark" => world.Projects.Contains("tavern"),
            "odile" => world.Total("depth") >= 6,
            "teasel" => world.Total("woven") >= 3,
            "halvard" => world.Cleared.Contains("seastair"),
            "yarrow" => world.Cleared.Contains("hollowfall"),
            "ansel" => world.Total("islands") >= 1,
            "linden" => world.Total("honeyed") >= 3,
            "dace" => world.Cleared.Contains("sloop"),
            "rue" => world.Projects.Contains("market"),
            _ when context.Catalog.ArrivalNeeds(villager) is { } needs => context.Holds(null, null, needs),
            _ => context.Catalog.Villager(villager)?.Island is not null && world.Total("resident_" + villager) > 0,
        };
    }

    /// <inheritdoc />
    public bool IsEligible(ISimContext context, string villager)
        => IsListed(context, villager) && CanMoveIn(context, villager);

    // A villager whose tent stands, with the supplies in it, is asked to move in as soon as nothing else holds them back.
    private void Invite(ISimContext context, string villager)
    {
        if (context.State.World.Recruits.Contains(villager) || context.State.Villagers[villager].Arrived)
        {
            return;
        }

        context.State.World.Recruits.Add(villager);
        context.State.World.Count("recruited");
        context.Announce($"{context.Catalog.Villager(villager)!.Name} will move into their tent tomorrow.");
    }

    /// <inheritdoc />
    public bool Welcome(ISimContext context, string villager)
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? state) || state.Arrived)
        {
            return false;
        }

        VillagerInfo info = context.Catalog.Villager(villager)!;
        Cell door = generator.DoorOf(context.State.World, villager);
        state.Arrived = true;

        context.State.World.Count("neighbors");

        if (info.Island is not null)
        {
            context.State.World.Count("islanders");
        }
        else
        {
            context.State.World.Count("valley_folk");
        }

        state.ArrivalDay = context.State.World.Day;
        state.FedDay = context.State.World.Day;
        state.Neglect = 0;
        state.HomeTier = 0;
        state.Map = "settlement";
        state.X = door.X + 0.5f;
        state.Y = door.Y + 1.5f;
        MapState map = context.State.MapOf("settlement")!;

        if (!HasHouse(context, villager))
        {
            Raise(context, map, generator.House("house_" + villager, "house_" + villager, 0, door));
        }

        context.State.World.Recruits.Remove(villager);
        Shelve(context, map, villager, door);

        if (context.Catalog.Recruits.FirstOrDefault(known => known.Villager == villager) is { } recruit)
        {
            foreach ((string item, int count) in recruit.Brings)
            {
                context.Drop(item, count, map.Id, door.X + 0.5f, door.Y + 1.5f);
            }
        }

        context.Announce($"{info.Name} the {info.Role.ToLowerInvariant()} has moved to {context.State.World.Name}!");
        Mail(context, info.Name, $"I have moved into my tent. Come and say hello. {info.Offers}");
        Grow(context);
        return true;
    }

    /// <inheritdoc />
    public void CheckArrivals(ISimContext context)
    {
        List<string> due = [.. context.State.World.Recruits];

        foreach (RecruitInfo recruit in context.Catalog.Recruits.Where(known => IsListed(context, known.Villager) && HasHouse(context, known.Villager) && CanMoveIn(context, known.Villager)))
        {
            Invite(context, recruit.Villager);
        }

        foreach (string villager in due)
        {
            Welcome(context, villager);
        }
    }

    /// <inheritdoc />
    public int Meal(ISimContext context, string villager)
        => context.State.Villagers[villager].HomeTier is > 0 and int level ? context.Catalog.Upgrades[level - 1].Meal : 1;

    /// <inheritdoc />
    public string? Craving(ISimContext context, string villager)
    {
        VillagerInfo taste = context.Catalog.Villager(villager)!;
        int worth = Meal(context, villager);
        List<string> dishes = [.. taste.Loved.Concat(taste.Liked).Where(id => context.Catalog.Items.TryGetValue(id, out ItemInfo? item) && item.Kind == ItemKind.Food && item.Price >= worth).Order()];

        return dishes.Count == 0 ? null : dishes[(context.State.World.Day + villager.Sum(letter => letter)) % dishes.Count];
    }

    /// <inheritdoc />
    public IReadOnlyList<TaskInfo> Asked(ISimContext context, string villager)
        => context.State.Villagers.TryGetValue(villager, out VillagerState? state) && state.Arrived
            ? [.. context.Catalog.Tasks.Where(task => task.Villager == villager && task.Home <= state.HomeTier && !context.State.World.Tasks.Contains(task.Id) && task.After.All(context.State.World.Tasks.Contains) && Reachable(context, task))]
            : [];

    // A task is only asked once what it opens could be used: a villager it brings is on the board, and a way or building it opens can be reached.
    private bool Reachable(ISimContext context, TaskInfo task)
    {
        WorldFacts world = context.State.World;
        List<bool> targets =
        [
            .. context.Catalog.Recruits.Where(recruit => recruit.Task == task.Id).Select(recruit => IsListed(context, recruit.Villager)),
            .. context.Catalog.Obstacles.Where(obstacle => obstacle.Task == task.Id).Select(obstacle => obstacle.After is null || world.Cleared.Contains(obstacle.After)),
            .. context.Catalog.Projects.Where(project => project.Task == task.Id).Select(project => (project.Requires is null || world.Projects.Contains(project.Requires)) && (project.Needs is null || context.State.Villagers[project.Needs].Arrived)),
        ];

        return targets.Count == 0 || targets.Contains(true);
    }

    /// <inheritdoc />
    public string? Gives(ISimContext context, TaskInfo task)
    {
        List<string> opens = [];

        if (context.Catalog.Recruits.FirstOrDefault(recruit => recruit.Task == task.Id) is { } recruit)
        {
            opens.Add($"I think {context.Catalog.Villager(recruit.Villager)!.Name} would like it here, if somebody went and asked.");
        }

        if (context.Catalog.Obstacles.Any(obstacle => obstacle.Task == task.Id))
        {
            opens.Add("That should open up ground we could not touch before.");
        }

        if (context.Catalog.Projects.Any(project => project.Task == task.Id))
        {
            opens.Add("And now there is something worth building.");
        }

        if (task.Raises > 0)
        {
            opens.Add("Now my own home can be made a good deal better.");
        }

        return opens.Count == 0 ? null : string.Join(" ", opens.Take(2));
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Opened(ISimContext context, TaskInfo task)
    {
        List<string> notices = [];

        if (context.Catalog.Recruits.Any(recruit => recruit.Task == task.Id))
        {
            notices.Add("New Neighbor Available");
        }

        if (context.Catalog.Obstacles.Any(obstacle => obstacle.Task == task.Id))
        {
            notices.Add("New Ground Available");
        }

        if (context.Catalog.Projects.Any(project => project.Task == task.Id))
        {
            notices.Add("New Building Available");
        }

        if (task.Raises > 0)
        {
            notices.Add("Home Upgrade Available");
        }

        return notices;
    }

    /// <inheritdoc />
    public void Provide(ISimContext context, PlayerState player, string task, string item, int count)
    {
        if (context.Catalog.Task(task) is not { } favor || !Asked(context, favor.Villager).Contains(favor) || context.State.World.Ready.Contains(task))
        {
            return;
        }

        WorldFacts world = context.State.World;
        Dictionary<string, int> brought = world.Brought.TryGetValue(task, out Dictionary<string, int>? found) ? found : [];
        int left = count > 0 ? count : int.MaxValue;
        bool gave = false;

        foreach ((string needed, int wanted) in favor.Needs.Where(need => item.Length == 0 || need.Key == item))
        {
            int given = Math.Min(Math.Min(wanted - brought.GetValueOrDefault(needed), player.Inventory.CountOf(needed)), left);

            if (given <= 0)
            {
                continue;
            }

            player.Inventory.Remove(needed, given);
            brought[needed] = brought.GetValueOrDefault(needed) + given;
            left -= given;
            gave = true;
        }

        if (!gave)
        {
            return;
        }

        context.Sound("gift", player.Map, player.X, player.Y);

        if (favor.Needs.All(need => brought.GetValueOrDefault(need.Key) >= need.Value))
        {
            world.Brought.Remove(task);
            world.Ready.Add(task);
            return;
        }

        world.Brought[task] = brought;
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Unlocks(ISimContext context, TaskInfo task)
    {
        List<string> names = [];
        names.AddRange(context.Catalog.Recruits.Where(recruit => recruit.Task == task.Id).Select(recruit => $"For {context.Catalog.Villager(recruit.Villager)!.Name}"));
        names.AddRange(context.Catalog.Obstacles.Where(obstacle => obstacle.Task == task.Id).Select(obstacle => obstacle.Name));
        names.AddRange(context.Catalog.Projects.Where(project => project.Task == task.Id).Select(project => project.Name));

        if (task.Raises > 0)
        {
            names.Add($"{context.Catalog.Villager(task.Villager)!.Name}'s {context.Catalog.Upgrades[task.Raises - 1].Name.ToLowerInvariant()}");
        }

        if (names.Count == 0)
        {
            names.AddRange(context.Catalog.Tasks.Where(next => next.After.Contains(task.Id)).Select(next => next.Title));
        }

        return names.Count == 0 ? [task.Title] : names;
    }

    /// <inheritdoc />
    public void Tell(ISimContext context, PlayerState player, string task)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Task(task) is not { } done || !world.Ready.Contains(task) || context.State.Scene is not null || !context.State.Villagers.ContainsKey(done.Villager))
        {
            return;
        }

        string result = Gives(context, done) is { } opens ? opens : "That will be a help to everyone here.";
        cinema.Begin(context, player, new SceneRun { Play = task, Kind = SceneKind.Task, Villager = done.Villager, Task = task, Result = result, Notices = [.. Opened(context, done)] });
    }

    /// <inheritdoc />
    public void Carry(ISimContext context, PlayerState player, string text)
        => cinema.Continue(context, player, text);

    /// <inheritdoc />
    public void Stage(ISimContext context, float seconds)
        => cinema.Advance(context, seconds);

    // A box where the neighbor's daily meal is left, on the open ground in front of their door.
    private void Shelve(ISimContext context, MapState map, string villager, Cell door)
    {
        Cell[] spots = [new(door.X - 1, door.Y + 1), new(door.X + 1, door.Y + 1), new(door.X - 2, door.Y + 1), new(door.X + 2, door.Y + 1), new(door.X - 1, door.Y + 2), new(door.X + 1, door.Y + 2)];

        if (map.Objects.Values.Any(found => found is { Kind: ObjectKind.Supplies } && found.Text == villager))
        {
            return;
        }

        foreach (Cell spot in spots.Where(spot => map.Contains(spot) && !map.IsBlocked(spot) && map.ObjectAt(spot) is null && map.BuildingAt(spot) is null && map.SoilAt(spot) is null).Take(1))
        {
            map.Objects[map.Index(spot)] = new MapObject { Kind = ObjectKind.Supplies, Item = "supply_box", Text = villager, Health = 1 };
            context.Touch(map, spot);
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<RecipeInfo> Lessons(ISimContext context, string villager)
        => [.. context.Catalog.Recipes.Where(recipe => recipe.Teacher == villager && recipe.Taught(context.State) && !recipe.KnownBy(context.State))];

    /// <inheritdoc />
    public bool Waits(ISimContext context, string villager)
        => context.State.Villagers.GetValueOrDefault(villager) is { Arrived: true } && (!context.State.World.Lessons.ContainsKey(villager) || Lessons(context, villager).Count > 0);

    /// <inheritdoc />
    public bool Teach(ISimContext context, PlayerState player, string villager)
    {
        if (cinema.Busy(context, villager) && context.State.Villagers.TryGetValue(villager, out VillagerState? busy) && busy.Arrived)
        {
            context.Refuse(player, $"{context.Catalog.Villager(villager)!.Name} is busy.");
            return true;
        }

        if (!Waits(context, villager) || context.State.Scene is not null)
        {
            return false;
        }

        bool first = !context.State.World.Lessons.ContainsKey(villager);
        bool teaches = Lessons(context, villager).Count > 0;
        List<string> notices = teaches ? [$"{context.Catalog.Villager(villager)!.Craft} Recipes Learned"] : [];
        return cinema.Begin(context, player, new SceneRun { Play = first ? $"{villager}_intro" : $"{villager}_lesson", Kind = SceneKind.Lesson, Villager = villager, Lessons = teaches, Notices = notices });
    }

    /// <inheritdoc />
    public void Feed(ISimContext context, PlayerState player, string villager, string item = "")
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? state) || !state.Arrived)
        {
            return;
        }

        if (state.FedDay >= context.State.World.Day && state.Neglect == 0)
        {
            context.Refuse(player, $"{context.Catalog.Villager(villager)!.Name} has eaten today.");
            return;
        }

        int worth = Meal(context, villager);
        VillagerInfo taste = context.Catalog.Villager(villager)!;
        string? craving = Craving(context, villager);

        // A favourite will do in place of the cheapest meal, unless it would cost a great deal more than the meal is worth.
        string? meal = player.Inventory.OfType<ItemStack>()
            .Select(stack => context.Catalog.Items[stack.Item])
            .Where(dish => dish.IsEdible && dish.Kind != ItemKind.Brew && dish.Price >= worth && (item.Length == 0 || dish.Id == item))
            .OrderByDescending(dish => dish.Id == craving ? 3 : dish.Price <= Math.Max(worth * 3, 60) ? taste.Loved.Contains(dish.Id) ? 2 : taste.Liked.Contains(dish.Id) ? 1 : 0 : 0)
            .ThenBy(dish => dish.Price)
            .Select(dish => dish.Id)
            .FirstOrDefault();

        if (meal is null)
        {
            context.Refuse(player, $"{context.Catalog.Villager(villager)!.Name} wants a meal worth at least {worth}g.");
            return;
        }

        player.Inventory.Remove(meal, 1);
        state.FedDay = context.State.World.Day;
        state.Neglect = 0;
        context.State.World.Count("fed");
        context.Sound("eat", player.Map, player.X, player.Y);

        if (taste.Loved.Contains(meal) || taste.Liked.Contains(meal))
        {
            Relationship bond = player.Relationship(villager);
            bond.Points = Math.Clamp(bond.Points + (taste.Loved.Contains(meal) ? 15 : 6) + (meal == craving ? 10 : 0), 0, 2500);
            state.Mood = "delighted";
            context.Toast(player.Id, meal == craving ? $"{taste.Name} was craving the {context.Catalog.Items[meal].Name.InSentence}!" : $"{taste.Name} {(taste.Loved.Contains(meal) ? "loved" : "liked")} the {context.Catalog.Items[meal].Name.InSentence}!");
            return;
        }

        state.Mood = "content";
        context.Toast(player.Id, $"{taste.Name} enjoyed the {context.Catalog.Items[meal].Name.InSentence}.");
    }

    /// <inheritdoc />
    public void Nightfall(ISimContext context)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived && villager.ArrivalDay < context.State.World.Day))
        {
            if (villager.Mood == "delighted" && Cooked(context, villager.Id) is { } plate)
            {
                context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = context.Catalog.Villager(villager.Id)!.Name, Text = "Thank you for the lovely meal. I cooked too much of this and thought of you.", Gift = plate, Day = context.State.World.Day });
            }
            else if (villager.Mood == "delighted" && Thanks(context, villager.Id) is { } gift)
            {
                context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = context.Catalog.Villager(villager.Id)!.Name, Text = "Thank you for the lovely meal. I came across this and thought of you.", Gift = gift, Day = context.State.World.Day });
            }

            if (villager.FedDay >= context.State.World.Day - 1)
            {
                villager.Neglect = 0;
            }
            else
            {
                villager.Neglect++;

                if (villager.Neglect == VillagerState.UnhappyAfter)
                {
                    context.Toast(null, $"{context.Catalog.Villager(villager.Id)!.Name} has gone without for too long and is not helping out.");
                }
            }
        }
    }

    /// <inheritdoc />
    public void Clear(ISimContext context, PlayerState player, string obstacle)
    {
        ObstacleInfo info = context.Catalog.Obstacles.First(known => known.Id == obstacle);
        VillagerInfo helper = context.Catalog.Villager(info.Helper)!;

        string? crossed = null;

        if (!context.State.Villagers[info.Helper].Arrived)
        {
            crossed = Alternative(context, player, info);

            if (crossed is null)
            {
                Refuse(context, player, obstacle, $"{info.Name}. You will need {helper.Role.ToLowerInvariant().WithArticle} for this.");
                return;
            }
        }
        else if (info.Task is { } favor && !context.State.World.Tasks.Contains(favor))
        {
            crossed = Alternative(context, player, info);

            if (crossed is null)
            {
                Refuse(context, player, obstacle, $"{helper.Name} asks for \"{context.Catalog.Task(favor)!.Title.ToLowerInvariant()}\" first.");
                return;
            }
        }
        else if (!Pay(context, player, info.Materials, info.Gold))
        {
            crossed = Alternative(context, player, info);

            if (crossed is null)
            {
                Refuse(context, player, obstacle, $"{helper.Name} needs {Price(context, info.Materials, info.Gold)}.");
                return;
            }
        }

        context.State.World.Cleared.Add(obstacle);

        if (context.Catalog.Islands.Any(island => island.Hull == obstacle))
        {
            context.State.World.Count("hulls");
        }

        foreach (MapState map in context.State.Maps.Values)
        {
            List<int> barriers = [.. map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Obstacle && pair.Value.Item == obstacle).Select(pair => pair.Key)];

            foreach (int index in barriers)
            {
                map.Objects.Remove(index);
            }

            if (barriers.Count > 0)
            {
                context.Touch(map);
            }
        }

        // The mended boat is left riding beside the landing.
        if (obstacle == "skiff")
        {
            MapState coast = context.State.MapOf("coast")!;
            coast.SetDown(coast.At("coast", 23, 28), new MapObject { Kind = ObjectKind.Scenery, Item = "boat", Health = 1 });
            context.Touch(coast);
        }

        // The finished ship is left riding at its slip, and takes every tile of its berth: the one west of the slip and the two east of it.
        if (context.Catalog.Islands.FirstOrDefault(island => island.Hull == obstacle) is { } island)
        {
            MapState coast = context.State.MapOf("coast")!;
            coast.Objects[coast.Index(coast.At("coast", island.Slip.X, island.Slip.Y))] = new MapObject { Kind = ObjectKind.Scenery, Item = "ship_" + obstacle, Health = 1 };

            foreach (int step in (int[])[-1, 1, 2])
            {
                coast.Objects[coast.Index(coast.At("coast", island.Slip.X + step, island.Slip.Y))] = new MapObject { Kind = ObjectKind.Scenery, Item = "ship_berth", Health = 1 };
            }

            context.Touch(coast);
        }

        context.Sound("build", player.Map, player.X, player.Y);
        context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Text = "New Ground Opened" });
        context.Announce(crossed is null ? $"{helper.Name} helped deal with the {info.Name.ToLowerInvariant()}. A new area is open!" : $"{player.Name} {crossed}. A new area is open!");
    }

    // The page states what is wanted, since a way that stays shut says nothing else.
    private void Refuse(ISimContext context, PlayerState player, string obstacle, string words)
    {
        context.Refuse(player, words);
        context.Show(player, new SimEvent { Kind = SimEventKind.OpenNeeds, Player = player.Id, Map = player.Map, Text = obstacle });
    }

    private string? Alternative(ISimContext context, PlayerState player, ObstacleInfo info)
        => info.Ways.FirstOrDefault(way => way.Open(context, player) && Pay(context, player, way.Materials, way.Gold))?.Text;

    /// <inheritdoc />
    public int Progress(ISimContext context, MissionInfo mission)
        => mission.Counter == "residents" ? context.State.Villagers.Values.Count(villager => villager.Arrived)
            : mission.Counter.StartsWith("here_", StringComparison.Ordinal) ? context.State.Villagers.GetValueOrDefault(mission.Counter["here_".Length..]) is { Arrived: true } ? 1 : 0
            : context.State.World.Total(mission.Counter);

    /// <inheritdoc />
    public void Advance(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (PlayerState player in context.Active)
        {
            foreach (ItemStack? stack in player.Inventory)
            {
                if (stack is not null)
                {
                    player.Seen.Add(stack.Item);
                }
            }
        }

        foreach (RecruitInfo recruit in context.Catalog.Recruits.Where(recruit => recruit.After.Count > 0 && world.Total("word_" + recruit.Villager) == 0 && IsListed(context, recruit.Villager)))
        {
            world.Count("word_" + recruit.Villager);
            VillagerInfo info = context.Catalog.Villager(recruit.Villager)!;
            context.Announce($"{info.Name} the {info.Role.ToLowerInvariant()} has heard of your settlement and is asking to join. See the message board.");
        }

        // A tent may have been waiting on a task told or a road cleared since it was filled: they are asked that day, to arrive the next morning.
        foreach (RecruitInfo recruit in context.Catalog.Recruits.Where(recruit => !context.State.Villagers[recruit.Villager].Arrived && !world.Recruits.Contains(recruit.Villager) && HasHouse(context, recruit.Villager) && IsEligible(context, recruit.Villager)))
        {
            Invite(context, recruit.Villager);
        }

        while (world.Mission < context.Catalog.Missions.Count && Progress(context, context.Catalog.Missions[world.Mission]) >= context.Catalog.Missions[world.Mission].Target)
        {
            context.Announce($"Done: {context.Catalog.Missions[world.Mission].Title}.{(world.Mission + 1 < context.Catalog.Missions.Count ? $" Next: {context.Catalog.Missions[world.Mission + 1].Title}" : "")}");
            world.Mission++;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<PlotInfo> Plots(ISimContext context)
    {
        WorldFacts world = context.State.World;
        List<PlotInfo> plots = [];

        foreach (ProjectInfo project in context.Catalog.Projects)
        {
            if (Plot(context, project.Id) is { } plot)
            {
                plots.Add(plot);
            }
        }

        foreach (RecruitInfo recruit in context.Catalog.Recruits)
        {
            if (Plot(context, "tent_" + recruit.Villager) is { } tent)
            {
                plots.Add(tent);
            }
        }

        foreach (VillagerInfo villager in context.Catalog.Villagers)
        {
            if (Plot(context, "upgrade_" + villager.Id) is { } home)
            {
                plots.Add(home);
            }
        }

        return plots;
    }

    /// <inheritdoc />
    public bool Begin(ISimContext context, string plot, Cell? at = null)
    {
        if (Plot(context, plot) is not { Started: false } open)
        {
            return false;
        }

        MapState map = context.State.MapOf("settlement")!;
        Footprint area;

        if (AreaSize(context, plot) is not null)
        {
            Cell? corner = at ?? Suggest(context, plot);

            if (corner is not { } chosen || Layout(context, plot, chosen) is not { Valid: true } layout)
            {
                return false;
            }

            area = layout.Area;

            if (plot.StartsWith("tent_", StringComparison.Ordinal))
            {
                Place(context, map, plot[5..], new Cell(layout.Building.X + 1, layout.Building.Y + 1));
            }
        }
        else
        {
            area = new Footprint(open.Site.X, open.Site.Y, 1, 1);
        }

        context.State.World.Sites[plot] = new SiteState { X = area.X, Y = area.Y, Width = area.Width, Height = area.Height };
        Stake(context, map, plot, area);
        return true;
    }

    /// <inheritdoc />
    public (int Width, int Height)? AreaSize(ISimContext context, string plot)
        => plot.StartsWith("tent_", StringComparison.Ordinal) ? (tentWidth, tentHeight)
            : context.Catalog.Projects.FirstOrDefault(known => known.Id == plot) is { Site: not null } project ? (project.AreaWidth, project.AreaHeight)
            : null;

    /// <inheritdoc />
    public PlacementInfo? Layout(ISimContext context, string plot, Cell at)
    {
        if (AreaSize(context, plot) is not var (width, height))
        {
            return null;
        }

        MapState map = context.State.MapOf("settlement")!;
        Footprint area = new(at.X, at.Y, width, height);

        if (plot.StartsWith("tent_", StringComparison.Ordinal))
        {
            HashSet<string> mine = ["site_" + plot];

            return new PlacementInfo
            {
                Area = area,
                Building = new Footprint(at.X + 2, at.Y + 2, 3, 2),
                Blocked = new HashSet<Cell>(area.Cells.Where(cell => !Free(context, map, cell, mine))),
                Sprites = ["house_" + plot[5..] + "_0"],
            };
        }

        ProjectInfo project = context.Catalog.Projects.First(known => known.Id == plot);
        HashSet<string> own = [.. Pieces(plot), "site_" + plot];

        return new PlacementInfo
        {
            Area = area,
            Building = new Footprint(at.X + project.Wings, at.Y, project.BuildingWidth, project.BuildingHeight),
            Blocked = new HashSet<Cell>(area.Cells.Where(cell => !Free(context, map, cell, own))),
            Sprites = plot == "market" ? ["market_stall", "market_stall_b"] : [plot],
        };
    }

    /// <inheritdoc />
    public Cell? Suggest(ISimContext context, string plot)
    {
        if (AreaSize(context, plot) is null)
        {
            return null;
        }

        MapState map = context.State.MapOf("settlement")!;
        Cell usual;

        if (plot.StartsWith("tent_", StringComparison.Ordinal))
        {
            Cell door = generator.DoorOf(plot[5..]);
            usual = new Cell(door.X - 3, door.Y - 3);
        }
        else
        {
            ProjectInfo project = context.Catalog.Projects.First(known => known.Id == plot);
            usual = new Cell(map.Origin("settlement").X + project.Site!.Value.X - project.Wings, map.Origin("settlement").Y + project.Site.Value.Y);
        }

        RegionInfo region = context.Catalog.Region("settlement")!;

        return (from y in Enumerable.Range(region.Y, region.Height)
                from x in Enumerable.Range(region.X, region.Width)
                let corner = new Cell(x, y)
                orderby Math.Abs(x - usual.X) + Math.Abs(y - usual.Y), y, x
                where Layout(context, plot, corner) is { Valid: true }
                select (Cell?)corner).FirstOrDefault();
    }

    /// <inheritdoc />
    public bool Relocate(ISimContext context, string plot, Cell at)
    {
        WorldFacts world = context.State.World;
        MapState map = context.State.MapOf("settlement")!;

        if (AreaSize(context, plot) is null || Layout(context, plot, at) is not { Valid: true } layout)
        {
            return false;
        }

        if (world.Sites.TryGetValue(plot, out SiteState? site))
        {
            if (plot.StartsWith("tent_", StringComparison.Ordinal))
            {
                Place(context, map, plot[5..], new Cell(layout.Building.X + 1, layout.Building.Y + 1));
            }

            map.Buildings.RemoveAll(building => building.Id == "site_" + plot);
            site.X = layout.Area.X;
            site.Y = layout.Area.Y;
            Stake(context, map, plot, layout.Area);
            return true;
        }

        if (context.Catalog.Projects.FirstOrDefault(known => known.Id == plot) is not { Site: not null } project || !world.Projects.Contains(plot) || !map.Buildings.Any(building => building.Id == Pieces(plot)[0]))
        {
            return false;
        }

        map.Buildings.RemoveAll(building => Pieces(plot).Contains(building.Id));
        Raise(context, map, project, layout.Area);
        context.Sound("build", map.Id, layout.Building.X, layout.Building.Y);
        return true;
    }

    /// <inheritdoc />
    public bool Sign(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map != context.State.MapOf("settlement") || map.BuildingAt(target) is not { } site || !site.Id.StartsWith("site_", StringComparison.Ordinal) || Plot(context, site.Id["site_".Length..]) is not { Started: true } plot)
        {
            return false;
        }

        context.Show(player, new SimEvent { Kind = SimEventKind.OpenSite, Player = player.Id, Map = player.Map, X = target.X, Y = target.Y, Text = plot.Id });
        return true;
    }

    /// <inheritdoc />
    public void Deposit(ISimContext context, PlayerState player, string plot, string item, int count)
    {
        if (Plot(context, plot) is not { Started: true } open || !context.State.World.Sites.TryGetValue(plot, out SiteState? site))
        {
            return;
        }

        WorldFacts world = context.State.World;
        int given;

        if (item == "gold")
        {
            given = Math.Min(Math.Min(open.RemainingGold, world.Money), count > 0 ? count : int.MaxValue);
            world.Money -= given;
            site.Gold += given;
        }
        else if (open.Remaining.TryGetValue(item, out int needed))
        {
            given = Math.Min(Math.Min(needed, player.Inventory.CountOf(item)), count > 0 ? count : int.MaxValue);
            player.Inventory.Remove(item, given);
            site.Delivered[item] = site.Delivered.GetValueOrDefault(item) + given;
        }
        else
        {
            return;
        }

        if (given > 0)
        {
            Finish(context, player, plot);
        }
    }

    // Tells whoever brought something what is still short, or raises the building when nothing is.
    private void Finish(ISimContext context, PlayerState player, string plot)
    {
        PlotInfo now = Plot(context, plot)!;
        context.Sound("build", player.Map, player.X, player.Y);

        if (now.Remaining.Count > 0 || now.RemainingGold > 0)
        {
            context.Toast(player.Id, $"{now.Name} still needs {Price(context, now.Remaining, now.RemainingGold)}.");
            return;
        }

        MapState map = context.State.MapOf("settlement")!;
        context.State.World.Sites.Remove(plot);
        map.Buildings.RemoveAll(building => building.Id == "site_" + plot);
        Complete(context, player, plot, now);
    }

    // The ids of the buildings a project stands as: the market is two stalls.
    private string[] Pieces(string project)
        => project == "market" ? ["market_a", "market_b"] : [project];

    // Whether a tile may be part of a construction area: ordinary open ground inside the settlement with nothing on it but weeds, off the doorsteps of buildings and away from the ways out, and with nobody standing on it. The pieces of the one being moved do not count.
    private bool Free(ISimContext context, MapState map, Cell cell, HashSet<string> own)
    {
        RegionInfo region = context.Catalog.Region("settlement")!;

        return map.Contains(cell)
            && cell.X >= region.X + 2 && cell.X < region.X + region.Width - 2 && cell.Y >= region.Y + 2 && cell.Y < region.Y + region.Height - 2
            && map.GroundAt(cell) is Ground.Grass or Ground.Dirt or Ground.Path or Ground.Sand
            && (map.BuildingAt(cell) is not { } standing || own.Contains(standing.Id))
            && map.ObjectAt(cell) is null or { Kind: ObjectKind.Weed or ObjectKind.Forage }
            && map.SoilAt(cell) is null
            && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 3)
            && !Doorstep(map, cell, own)
            && !HomeGrowth(map, cell, own)
            && !context.Occupied(map, cell);
    }

    // A home grows where it stands, so the ground its largest form takes is kept for it.
    private bool HomeGrowth(MapState map, Cell cell, HashSet<string> own)
        => map.Buildings.Any(building => (building.Id == "home" || building.Id.StartsWith("house_", StringComparison.Ordinal)) && !own.Contains(building.Id)
            && generator.House(building.Id, building.Id, 3, building.Door).Covers(cell));

    // A great work has a spot of its own. Where something else is built or staked out on it, it goes up on the nearest clear ground instead of through it.
    private BuildingState Stood(ISimContext context, MapState map, BuildingState building)
    {
        HashSet<string> own = [building.Id];
        IEnumerable<Cell> Ground(Cell corner)
            => new Footprint(corner.X, corner.Y, building.Width, building.Height).Cells;
        bool Taken(Cell cell)
            => map.BuildingAt(cell) is { } standing && !own.Contains(standing.Id);
        Cell wanted = new(building.X, building.Y);

        if (!Ground(wanted).Any(Taken))
        {
            return building;
        }

        RegionInfo region = context.Catalog.Region("settlement")!;
        Cell free = (from y in Enumerable.Range(region.Y, region.Height)
                     from x in Enumerable.Range(region.X, region.Width)
                     let corner = new Cell(x, y)
                     orderby Math.Abs(x - wanted.X) + Math.Abs(y - wanted.Y), y, x
                     where Ground(corner).All(cell => Free(context, map, cell, own))
                     select (Cell?)corner).FirstOrDefault() ?? wanted;

        return new BuildingState { Id = building.Id, Sprite = building.Sprite, X = free.X, Y = free.Y, Width = building.Width, Height = building.Height };
    }

    // The two rows in front of a building's door, a column to each side, stay clear so that nobody is shut out of it.
    private bool Doorstep(MapState map, Cell cell, HashSet<string> own)
        => map.Buildings.Any(building => !building.Id.StartsWith("site_", StringComparison.Ordinal) && !own.Contains(building.Id) && Math.Abs(cell.X - building.Door.X) <= 1 && cell.Y - building.Door.Y is 1 or 2);

    // Fences a construction area off: it becomes an obstacle of its own, which keeps everything else out of it, and the weeds in it are cleared.
    private void Stake(ISimContext context, MapState map, string plot, Footprint area)
    {
        foreach (Cell cell in area.Cells.Where(cell => map.ObjectAt(cell) is { Kind: ObjectKind.Weed or ObjectKind.Forage }))
        {
            map.Objects.Remove(map.Index(cell));
        }

        map.Buildings.RemoveAll(building => building.Id == "site_" + plot);
        map.Buildings.Add(new BuildingState { Id = "site_" + plot, Sprite = "site", X = area.X, Y = area.Y, Width = area.Width, Height = area.Height });
        context.Touch(map);
    }

    // What can be built here now, with how much has been brought; null when it is not on offer.
    private PlotInfo? Plot(ISimContext context, string id)
    {
        WorldFacts world = context.State.World;
        SiteState? site = world.Sites.GetValueOrDefault(id);
        IReadOnlyDictionary<string, int> delivered = site?.Delivered ?? new Dictionary<string, int>();
        int paid = site?.Gold ?? 0;
        bool started = site is not null;
        Footprint? area = site is null ? null : new Footprint(site.X, site.Y, site.Width, site.Height);

        if (id.StartsWith("tent_", StringComparison.Ordinal))
        {
            string villager = id[5..];

            return context.Catalog.Recruits.FirstOrDefault(known => known.Villager == villager) is { } recruit && IsListed(context, villager)
                && !context.State.Villagers[villager].Arrived && !HasHouse(context, villager)
                    ? new PlotInfo { Id = id, Name = $"Tent for {context.Catalog.Villager(villager)!.Name}", Description = $"Where the {context.Catalog.Villager(villager)!.Role.ToLowerInvariant()} will live.", Group = "Tents", Materials = recruit.Tent.Concat(recruit.Supplies).GroupBy(cost => cost.Key).ToDictionary(group => group.Key, group => group.Sum(cost => cost.Value)), Gold = recruit.TentGold, Requirements = Requirements(context, villager), Delivered = delivered, Paid = paid, Started = started, Area = area, Site = area?.Sign ?? Beside(generator.DoorOf(context.State.World, villager), -1) }
                    : null;
        }

        if (id.StartsWith("upgrade_", StringComparison.Ordinal))
        {
            string villager = id[8..];

            return context.State.Villagers.TryGetValue(villager, out VillagerState? home) && home is { Arrived: true, Unhappy: false, HomeTier: < 3 } && context.Catalog.Tasks.Any(task => task.Villager == villager && task.Raises == home.HomeTier + 1 && world.Tasks.Contains(task.Id)) && context.Catalog.Upgrades[home.HomeTier] is { } upgrade
                ? new PlotInfo
                {
                    Id = id,
                    Name = $"{context.Catalog.Villager(villager)!.Name}'s {upgrade.Name.ToLowerInvariant()}",
                    Description = $"A better home. They will expect a meal worth {upgrade.Meal}g or more each day, and offer more.",
                    Group = "Homes",
                    Materials = upgrade.Materials,
                    Gold = upgrade.Gold,
                    Delivered = delivered,
                    Paid = paid,
                    Started = started,
                    Area = area,
                    Site = Beside(generator.DoorOf(context.State.World, villager), 2),
                }
                : null;
        }

        ProjectInfo? project = context.Catalog.Projects.FirstOrDefault(known => known.Id == id);

        if (project is null || world.Projects.Contains(id))
        {
            return null;
        }

        if ((project.Requires is not null && !world.Projects.Contains(project.Requires)) || (project.Needs is not null && !context.State.Villagers[project.Needs].Arrived) || (project.Task is not null && !world.Tasks.Contains(project.Task)))
        {
            return null;
        }

        if (!context.Catalog.CivicOpen(world, id))
        {
            return null;
        }

        return new PlotInfo
        {
            Id = id,
            Name = project.Name,
            Description = project.Description,
            Group = "Buildings",
            Materials = project.Materials,
            Gold = project.Gold,
            Delivered = delivered,
            Paid = paid,
            Started = started,
            Area = area,
            // A joined player on an island or down the mine holds no map with the settlement on it.
            Site = area?.Sign ?? (project.Site is { } footprint && context.State.MapOf("settlement") is { } farm ? new Cell(farm.Origin("settlement").X + footprint.X + (footprint.Width / 2), farm.Origin("settlement").Y + footprint.Y + footprint.Height + project.Yard - 1) : Beside(generator.DoorOf("player"), 2)),
        };
    }

    // The tile in front of a door and a few to one side, where a plot's sign stands clear of the doorway.
    private Cell Beside(Cell door, int across)
        => new(door.X + across, door.Y + 1);

    // A home put up where a player chose has its door there, so that everyone who goes to it goes there.
    private void Place(ISimContext context, MapState map, string villager, Cell door)
    {
        context.State.World.Homes[villager] = door;
        map.Places[map.PlaceKey("settlement", "door_" + villager)] = new Cell(door.X, door.Y + 1);
        map.Places[map.PlaceKey("settlement", "work_" + villager)] = new Cell(door.X + 3, door.Y + 1);
    }

    private bool HasHouse(ISimContext context, string villager)
        => context.State.MapOf("settlement") is { } farm && farm.Buildings.Any(building => building.Id == "house_" + villager);

    private void Complete(ISimContext context, PlayerState player, string plot, PlotInfo info)
    {
        WorldFacts world = context.State.World;
        MapState map = context.State.MapOf("settlement")!;

        if (plot.StartsWith("tent_", StringComparison.Ordinal))
        {
            string villager = plot[5..];
            Raise(context, map, generator.House("house_" + villager, "house_" + villager, 0, generator.DoorOf(world, villager)));
            world.Count("tents");
            context.Sound("build", map.Id, player.X, player.Y);
            context.Announce($"{info.Name} is up.");

            if (CanMoveIn(context, villager))
            {
                Invite(context, villager);
            }

            return;
        }

        if (plot.StartsWith("upgrade_", StringComparison.Ordinal))
        {
            string villager = plot[8..];
            VillagerState home = context.State.Villagers[villager];
            home.HomeTier++;
            world.Count("upgrades");
            Raise(context, map, generator.House("house_" + villager, "house_" + villager, home.HomeTier, generator.DoorOf(world, villager)));
            Vacate(context, map, villager);
            context.Sound("build", map.Id, player.X, player.Y);
            context.Announce($"{context.Catalog.Villager(villager)!.Name}'s home has been improved.");
            return;
        }

        world.Projects.Add(plot);
        world.Count("built_" + plot);

        switch (plot)
        {
            case "home_1" or "home_2" or "home_3":
                world.HomeTier = plot[^1] - '0';
                Raise(context, map, generator.House("home", "house_player", world.HomeTier, generator.DoorOf("player")));
                Remodel(context);
                break;
            default:
                if (context.Catalog.Projects.First(known => known.Id == plot) is { Site: not null } project && info.Area is { } area)
                {
                    Raise(context, map, project, area);
                }

                break;
        }

        context.Sound("build", map.Id, player.X, player.Y);
        context.Announce($"The {info.Name.ToLowerInvariant()} is built!");
        Grow(context);
    }

    /// <inheritdoc />
    public void Erect(ISimContext context, MapState map, BuildingState building)
        => Raise(context, map, Stood(context, map, building));

    /// <inheritdoc />
    public void Grow(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int here = context.State.Villagers.Values.Count(villager => villager.Arrived);
        int tier = here >= 6 && world.Projects.Contains("market") ? 4
            : here >= 4 && world.Projects.Contains("well") ? 3
            : here >= 2 && world.HomeTier >= 1 ? 2
            : 1;
        MapState map = context.State.MapOf("settlement")!;

        if (tier > world.Tier)
        {
            for (int reached = world.Tier + 1; reached <= tier; reached++)
            {
                Decorate(context, map, reached);
            }

            world.Tier = tier;
            context.Announce($"{world.Name} has grown into a {(tier == 2 ? "hamlet" : tier == 3 ? "village" : "town")}!");
        }
    }

    // A sapling somebody sowed gives its seed back when the builders pull it up; one that came up by itself does not.
    private void Refund(ISimContext context, MapState map, MapObject found, Cell at)
    {
        if (found.Sown is { } seed)
        {
            context.Drop(seed, 1, map.Id, at.X + 0.5f, at.Y + 0.5f);
        }
    }

    /// <inheritdoc />
    public string Price(ISimContext context, IReadOnlyDictionary<string, int> materials, int gold)
        => string.Join(", ", materials.Select(cost => $"{context.Catalog.Items[cost.Key].Name.InSentence} x{cost.Value}").Concat(gold > 0 ? [$"{gold}g"] : []));

    /// <inheritdoc />
    public bool Pay(ISimContext context, PlayerState player, IReadOnlyDictionary<string, int> materials, int gold)
    {
        List<PlayerState> givers = [player, .. context.Active.Where(other => other != player)];

        if (context.State.World.Money < gold || materials.Any(cost => givers.Sum(giver => giver.Inventory.CountOf(cost.Key)) < cost.Value))
        {
            return false;
        }

        foreach ((string item, int count) in materials)
        {
            int left = count;

            foreach (PlayerState giver in givers)
            {
                int share = Math.Min(left, giver.Inventory.CountOf(item));
                giver.Inventory.Remove(item, share);
                left -= share;
            }
        }

        context.State.World.Money -= gold;
        return true;
    }

    // The old room is thrown away, to be laid out anew on the next visit, so whoever and whatever was put in it moves outside.
    private void Vacate(ISimContext context, MapState outside, string owner)
    {
        string room = "house_" + owner;
        Cell door = outside.PlaceOf("settlement", "door_" + owner);

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == room))
        {
            player.Map = outside.Id;
            player.X = door.X + 0.5f;
            player.Y = door.Y + 0.6f;
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Map == room))
        {
            villager.Map = outside.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 0.6f;
            villager.Path = [];
            villager.Goal = default;
        }

        foreach (DropState drop in context.State.Drops.Where(drop => drop.Map == room))
        {
            (drop.Map, drop.X, drop.Y) = (outside.Id, door.X + 0.5f, door.Y + 0.5f);
        }

        if (context.State.Maps.TryGetValue(room, out MapState? inside))
        {
            foreach (MapObject placed in inside.Objects.Values.Where(found => found.Kind == ObjectKind.Placed))
            {
                // A painting would not last out of doors, so it is left by the door to be picked up.
                if (context.Catalog.Paintings.ContainsKey(placed.Item))
                {
                    context.Drop(placed.Item, 1, outside.Id, door.X + 0.5f, door.Y + 0.5f);
                }
                else
                {
                    Settle(context, outside, door, placed);
                }
            }

            context.State.Maps.Remove(room);

            // Marked though it is gone, so that other players drop their copy of it.
            context.Touch(inside);
            context.Touch(outside);
        }
    }

    // Puts a placed thing, a fruit tree or a treasure chest, with anything in it, on the free tile nearest the one wanted, so growing never destroys it.
    private void Settle(ISimContext context, MapState map, Cell wanted, MapObject placed)
    {
        Cell free = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => (placed.Kind != ObjectKind.FruitTree || map.GroundAt(cell) is Ground.Grass or Ground.Dirt) && !map.IsBlocked(cell) && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && map.SoilAt(cell) is null && (!(placed.IsTree || placed.IsWide) || map.Fits(cell, placed))
                && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 2)
                && !context.State.IsDoorway(map, cell) && !context.Occupied(map, cell))
            .MinBy(cell => ((cell.X - wanted.X) * (cell.X - wanted.X)) + ((cell.Y - wanted.Y) * (cell.Y - wanted.Y)));
        map.Objects[map.Index(free)] = placed;
    }

    // What hung on the old wall goes up on the free stretch of the new one nearest where it was. A new home is never narrower, so there is room.
    private void Hang(MapState map, Cell wanted, MapObject picture)
    {
        Cell free = Enumerable.Range(0, map.Width * map.Height)
            .Select(map.CellAt)
            .Where(cell => map.HangsAt(cell) && map.ObjectAt(cell) is null)
            .MinBy(cell => Math.Abs(cell.X - wanted.X));
        map.Objects[map.Index(free)] = picture;
    }

    // Stands a project's building, or its two stalls, on the ground of its area, and sets what refers to it right: the places villagers go to, the way out of its rooms.
    private void Raise(ISimContext context, MapState map, ProjectInfo project, Footprint area)
    {
        Footprint ground = new(area.X + project.Wings, area.Y, project.BuildingWidth, project.BuildingHeight);

        if (project.Id == "market")
        {
            Raise(context, map, new BuildingState { Id = "market_a", Sprite = "market_stall", X = ground.X, Y = ground.Y, Width = 3, Height = 2 }, area);
            Raise(context, map, new BuildingState { Id = "market_b", Sprite = "market_stall_b", X = ground.X + 3, Y = ground.Y, Width = 3, Height = 2 }, area);
        }
        else
        {
            Raise(context, map, new BuildingState { Id = project.Id, Sprite = project.Id, X = ground.X, Y = ground.Y, Width = ground.Width, Height = ground.Height }, area);
        }

        BuildingState first = map.Buildings.First(building => building.Id == Pieces(project.Id)[0]);
        Cell front = new(first.Door.X, first.Door.Y + 1);

        switch (project.Id)
        {
            case "tavern" or "well":
                map.Places["settlement:" + project.Id] = front;
                break;
            case "market":
                map.Places["settlement:market"] = new Cell(first.X + 1, first.Y - 1);
                break;
        }

        string room = project.Id == "tavern" ? "tavern_room" : project.Id;

        if (project.Id is "tavern" or "greenhouse" or "coop" or "barn" && context.State.Maps.TryGetValue(room, out MapState? inside))
        {
            foreach (Warp way in inside.Warps.Where(way => way.Map == map.Id))
            {
                way.To = front;
            }

            context.Touch(inside);
        }
    }

    /// <inheritdoc />
    public void Stand(ISimContext context, MapState map, BuildingState building)
    {
        Raise(context, map, building);

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == map.Id && building.Covers(new Cell((int)player.X, (int)player.Y))))
        {
            Cell free = map.OpenNear(new Cell(building.Door.X, building.Door.Y + 1));
            (player.X, player.Y) = (free.X + 0.5f, free.Y + 0.6f);
        }
    }

    /// <inheritdoc />
    public void Vacate(ISimContext context, MapState map, Cell cell)
        => Vacate(context, map, new BuildingState { Id = "", Sprite = "", X = cell.X, Y = cell.Y, Width = 1, Height = 1 }, new Footprint(cell.X, cell.Y, 1, 1));

    private void Raise(ISimContext context, MapState map, BuildingState building, Footprint? within = null)
    {
        map.Buildings.RemoveAll(other => other.Id == building.Id);
        map.Buildings.Add(building);
        Vacate(context, map, building, within);
    }

    private void Vacate(ISimContext context, MapState map, BuildingState building, Footprint? within)
    {
        Dictionary<string, int> saved = [];
        Cell front = new(building.Door.X, building.Door.Y + 1);
        RegionInfo? region = context.Catalog.Region(map.AreaAt(new Cell(building.X, building.Y)));
        (int left, int top, int across, int down) = region is null ? (0, 0, map.Width, map.Height) : (region.X, region.Y, region.Width, region.Height);

        // The row behind is looked over only for trees, whose crowns would reach over the roof.
        for (int row = building.Y - 1; row <= building.Y + building.Height; row++)
        {
            for (int column = building.X - 1; column <= building.X + building.Width; column++)
            {
                Cell cell = new(column, row);

                if ((row < building.Y && map.ObjectAt(cell) is not { IsTree: true }) || (within is { } kept && !kept.Contains(cell)))
                {
                    continue;
                }

                if (map.ObjectAt(cell) is { Kind: ObjectKind.GiantCrop } giant)
                {
                    Uproot(context, map, giant, new Cell(column, building.Y + building.Height + 1));
                }

                // The treeline around the map is its wall, and stays whole.
                bool border = column <= left || row <= top || column >= left + across - 1 || row >= top + down - 1;

                if (!border && map.ObjectAt(cell) is { Kind: not (ObjectKind.Board or ObjectKind.Obstacle or ObjectKind.Supplies) } found && found.Item is not "aether_lamp"
                    && (found.Kind is not (ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Treasure) || found.IsTree || building.Covers(cell) || (cell == front && map.IsBlocked(cell))))
                {
                    map.Remove(cell);

                    Refund(context, map, found, front);

                    // A snowman is built over, but its hat is not lost with it.
                    if (found is { Kind: ObjectKind.Figure, Text: { } worn })
                    {
                        context.Drop(worn, 1, map.Id, front.X + 0.5f, front.Y + 0.5f);
                    }

                    // A chest nobody has opened yet keeps what is in it until somebody does.
                    if (found.Kind is ObjectKind.Placed or ObjectKind.FruitTree or ObjectKind.Treasure)
                    {
                        Settle(context, map, new Cell(building.X - 1, building.Y + building.Height), found);
                    }
                }

                if (row >= building.Y)
                {
                    Rescue(context, map, cell, saved);
                    map.Soil.Remove(map.Index(cell));
                }
            }
        }

        foreach ((string item, int count) in saved)
        {
            context.Drop(item, count, map.Id, building.X + 0.5f, building.Y + building.Height + 0.5f);
        }

        if (saved.Count > 0)
        {
            context.Toast(null, "The builders dug up what was planted in their way and left it by the door.");
        }

        context.Touch(map);
    }

    // What the builders find growing is not thrown away: a ripe plant is picked, a young one gives back its seed, if its kind has one.
    private void Rescue(ISimContext context, MapState map, Cell cell, Dictionary<string, int> saved)
    {
        if (map.SoilAt(cell) is { Crop: { } crop } soil && (soil.Ripe(context.Catalog.Crops[crop]) || (!soil.Harvested && !context.Catalog.Crops[crop].IsHybrid)))
        {
            string item = soil.Ripe(context.Catalog.Crops[crop]) ? crop : crop + "_seeds";
            saved[item] = saved.GetValueOrDefault(item) + 1;
        }
    }

    // A giant crop the builders cut into comes up whole, and what it was is left in front of the new walls.
    private void Uproot(ISimContext context, MapState map, MapObject giant, Cell beside)
    {
        foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.GiantCrop && pair.Value.Yield == giant.Yield).Select(pair => pair.Key).ToList())
        {
            map.Objects.Remove(index);
        }

        context.Drop(giant.Item, 15, map.Id, beside.X + 0.5f, beside.Y + 0.5f);
        context.Harvested(giant.Item, 15);
    }

    private void Remodel(ISimContext context)
    {
        if (!context.State.Maps.TryGetValue("home", out MapState? old))
        {
            return;
        }

        Cell door = generator.DoorOf("player");
        MapState fresh = generator.Interior("home", context.State.World.HomeTier, new Cell(door.X, door.Y + 1));

        // The new room's empty chest makes way for what the old room held; the old starting chest takes its place. A tent had no chest, so the new room keeps its own.
        int spot = fresh.Objects.First(pair => pair.Value.Contents is not null).Key;
        int start = old.Tent ? -1 : old.Index(new Cell(old.Width - 2, 2));

        if (!old.Tent)
        {
            fresh.Objects.Remove(spot);
        }

        foreach ((int index, MapObject placed) in old.Objects.Where(pair => pair.Value.Kind == ObjectKind.Placed).OrderByDescending(pair => pair.Key == start))
        {
            if (old.HangsAt(old.CellAt(index)))
            {
                Hang(fresh, old.CellAt(index), placed);
            }
            else
            {
                Settle(context, fresh, index == start ? fresh.CellAt(spot) : old.CellAt(index), placed);
            }
        }

        context.State.Maps["home"] = fresh;
        context.Touch(fresh);

        // What lay on the old floor is not left inside the new walls and furniture.
        foreach (DropState drop in context.State.Drops.Where(drop => drop.Map == "home" && fresh.IsBlocked(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y)))))
        {
            Cell open = fresh.OpenNear(new Cell((int)MathF.Floor(drop.X), (int)MathF.Floor(drop.Y)));
            (drop.X, drop.Y) = (open.X + 0.5f, open.Y + 0.5f);
        }

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == "home"))
        {
            player.X = fresh.Places["spawn"].X + 0.5f;
            player.Y = fresh.Places["spawn"].Y + 0.5f;
        }

        // Whoever else is indoors is not left standing in the new furniture.
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Map == "home"))
        {
            Cell stand = context.State.StandingRoom(fresh, villager.Id);
            villager.X = stand.X + 0.5f;
            villager.Y = stand.Y + 0.6f;
        }

        foreach (ChildState child in context.State.World.Children.Where(child => fresh.IsBlocked(new Cell((int)child.X, (int)child.Y))))
        {
            Cell open = fresh.OpenNear(new Cell((int)child.X, (int)child.Y));
            child.X = open.X + 0.5f;
            child.Y = open.Y + 0.6f;
        }
    }

    private void Decorate(ISimContext context, MapState map, int tier)
    {
        (string Item, Cell[] Cells)[] sets = tier switch
        {
            2 => [("torch", [new(30, 20), new(34, 20), new(30, 28), new(33, 28)])],
            3 => [("flower_pot", [new(27, 21), new(37, 21)]), ("bench", [new(29, 21), new(35, 27)]), ("torch", [new(15, 24), new(48, 20), new(30, 38), new(32, 9)])],
            _ => [("flower_pot", [new(26, 27), new(38, 27)]), ("torch", [new(6, 23), new(57, 22), new(30, 44), new(33, 4)])],
        };

        foreach ((string item, Cell[] local) in sets)
        {
            Cell[] cells = [.. local.Select(cell => map.At("settlement", cell.X, cell.Y))];

            // A snowman is no reason to go without, though its hat is left where it stood.
            foreach (Cell cell in cells)
            {
                MapObject piece = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
                Cell[] foot = [.. Enumerable.Range(0, piece.Width).Select(step => cell with { X = cell.X + step })];

                if (foot.Any(part => map.ObjectAt(part) is not (null or { Kind: ObjectKind.Figure or ObjectKind.RainbowEnd or ObjectKind.FairyRing }) || map.BuildingAt(part) is not null || map.SoilAt(part) is not null))
                {
                    continue;
                }

                foreach (Cell part in foot)
                {
                    if (map.ObjectAt(part) is { Text: { } worn })
                    {
                        context.Drop(worn, 1, map.Id, part.X + 0.5f, part.Y + 0.7f);
                    }
                }

                // Whoever is standing on its spot is not walled in: it goes beside them instead.
                if (foot.Any(part => context.Occupied(map, part)))
                {
                    Settle(context, map, cell, piece);
                }
                else
                {
                    map.SetDown(cell, piece);
                }
            }
        }

        context.Touch(map);
    }

    // Something small they love and could have found along the way, never a thing of great worth.
    // One day in five a neighbor who teaches dishes sends the finest of them they teach, none above the second strength: the third is for a cook's own hands.
    private string? Cooked(ISimContext context, string villager)
        => (context.State.World.Day + villager.Sum(letter => letter)) % 5 == 0
            ? context.Catalog.Recipes.Where(recipe => recipe.Teacher == villager && recipe.Taught(context.State) && context.Catalog.Items[recipe.Output] is { Kind: ItemKind.Food, Tier: > 0 and <= 2 }).OrderByDescending(recipe => context.Catalog.Items[recipe.Output].Tier).ThenBy(recipe => recipe.Output, StringComparer.Ordinal).Select(recipe => recipe.Output).FirstOrDefault()
            : null;

    private string? Thanks(ISimContext context, string villager)
    {
        List<string> finds = [.. context.Catalog.Villager(villager)!.Loved.Where(id => context.Catalog.Items.TryGetValue(id, out ItemInfo? item) && item.Kind is ItemKind.Forage or ItemKind.Produce && item.Price <= 200).Order()];

        return finds.Count == 0 ? null : finds[(context.State.World.Day + villager.Sum(letter => letter)) % finds.Count];
    }

    private void Mail(ISimContext context, string from, string text)
        => context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = from, Text = text, Day = context.State.World.Day });
}
