namespace Markwardt.TownSim;

/// <summary>The one authority over a game: it takes what players ask, runs the clock and the world, and says what happened.</summary>
internal interface ISimulation
{
    /// <summary>Gets the game being run.</summary>
    ISimContext Context { get; }

    /// <summary>Gets a value indicating whether a day ended in the last step.</summary>
    bool DayEnded { get; }

    /// <summary>Brings a player's character into the world, making it the first time the name is seen.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="key">The secret of the joiner's machine; a character claimed with another is not handed over.</param>
    /// <param name="look">How a character made now looks, or null to give them a pleasant look at random; a character already in the game keeps theirs.</param>
    /// <returns>The character.</returns>
    PlayerState Join(string name, string? key = null, Attires? look = null);

    /// <summary>Tells whether someone joining under a name can be taken in: a game only holds so many characters.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="key">The secret of the joiner's machine.</param>
    /// <returns>True when the name takes up a character already there, or there is room for another.</returns>
    bool Room(string name, string? key);

    /// <summary>Finds the character this machine is already playing under a name, as when it comes back before it was missed.</summary>
    /// <param name="name">The name asked for.</param>
    /// <param name="key">The machine's secret.</param>
    /// <param name="held">Which of several to choose, such as one with a connection behind it.</param>
    /// <returns>The character's identifier, or null when there is none.</returns>
    string? Playing(string name, string? key, Func<string, bool>? held = null);

    /// <summary>Finds the character a machine has in this game, whatever its name: one with a connection behind it first, as when it comes back before it was missed, then the one the host last played.</summary>
    /// <param name="key">The machine's secret.</param>
    /// <param name="held">Which of those being played may be handed back.</param>
    /// <returns>The character's identifier, or null when it has none to be had.</returns>
    string? Own(string? key, Func<string, bool>? held = null);

    /// <summary>Brings a character that is in the game back into play.</summary>
    /// <param name="player">The identifier.</param>
    /// <param name="key">The secret of the machine playing it, which claims it if no other has.</param>
    /// <returns>The character.</returns>
    PlayerState Resume(string player, string? key = null);

    /// <summary>Takes a player's character out of the world, keeping it for next time.</summary>
    /// <param name="player">The identifier.</param>
    void Leave(string player);

    /// <summary>Does what a player asked, if the rules allow it.</summary>
    /// <param name="player">The identifier.</param>
    /// <param name="command">The request.</param>
    void Apply(string player, PlayerCommand command);

    /// <summary>Advances the world.</summary>
    /// <param name="seconds">The time passed.</param>
    void Step(float seconds);

    /// <summary>Makes simulations.</summary>
    internal interface IFactory
    {
        /// <summary>Starts a new world.</summary>
        /// <param name="seed">The seed.</param>
        /// <returns>The state.</returns>
        GameState NewWorld(int seed);

        /// <summary>Runs a world.</summary>
        /// <param name="state">The state, new or loaded.</param>
        /// <returns>The simulation.</returns>
        ISimulation Create(GameState state);
    }

    /// <inheritdoc />
    internal sealed class Factory(ICatalog catalog, IMapGenerator generator, IMovement movement, IActions actions, ICombat combat, IFishing fishing,
        ISettlement settlement, ISocial social, IEconomy economy, IVillagerLife villagers, IDayCycle days,
        IRanch ranch, IMuseum museum, IFestivals festivals, IWorldUpgrade upgrade, IBombs bombs, IAchievements achievements, IPets pets,
        ICritters critters, IArchery archery, IShrine shrine, ISkills skills, IErrands errands, ISewingCircle sewing, IExpeditions expeditions, IWaystones waystones, INeighbors neighbors, ISunpetals sunpetals, ISky sky, ICompanions companions, IFarmStand stand, ISongs songs, IKeepsakes keepsakes, IDiving diving, IDash dash, IVolcano volcano, IDisplays displays, IAlchemy alchemy, IHutch hutch, IArena arena, ISupper supper, IBirds birds, IWeaving weaving, IBathhouse bathhouse, ISeating seating, IShoals shoals, IRecital recital, IRoasting roasting, ITabletop tabletop, IBoating boating, IWonders wonders, IEasels easels, IHideAndSeek hideAndSeek, IPost post, IPastimes pastimes, IInventions inventions, ISkyward skyward, IMotors motors, IBalloons balloons, IIslands islands, IExposure exposure, IFleet fleet, IResidents residents, ITimetable timetable, IBonds bonds, ICoop coop, ITravel travel, IPassages passages) : IFactory
    {
        /// <inheritdoc />
        public GameState NewWorld(int seed)
        {
            GameState state = new() { World = new WorldFacts { Seed = seed, Forecast = Weather.Sunny } };

            // A new world has no overgrowth from before to cut back, nor crowns handed out unnoted.
            state.World.Count("thinned");
            state.World.Count("crowns_noted");

            foreach (MapState map in (MapState[])[generator.Overworld(seed), generator.Isles(seed), generator.SeaCave(seed), generator.Reef(seed), generator.Arena()])
            {
                state.Maps[map.Id] = map;
            }

            state.Maps["tavern_room"] = generator.TavernRoom(state.Maps["overworld"].PlaceOf("settlement", "tavern"));
            Cell door = generator.DoorOf("player");
            state.Maps["home"] = generator.Interior("home", 0, new Cell(door.X, door.Y + 1));

            foreach (VillagerInfo info in catalog.Villagers)
            {
                state.Villagers[info.Id] = new VillagerState { Id = info.Id, Map = "overworld" };
            }

            state.World.Letters.Add(new Letter { Id = state.World.NextId++, From = "the land office", Day = 1, Text = "The valley of Fernhollow is yours to settle. There is a tent, an axe, a pickaxe and a patch of land. The Aurel built in brass here long ago, and it is said their works still tick at night. Gather what you can, read the message board in the square, and others may follow." });
            state.World.Record("The settlement of Fernhollow was founded with a single tent.");
            SimContext context = new(state, catalog, new Random(seed));
            travel.Lay(context);
            foreach (PopulationInfo population in catalog.Populations)
            {
                combat.Scatter(context, population.Kind, context.State.MapOf(population.Area)!, population.Count, population.Area);
            }

            combat.Spawn(context, "golem", state.MapOf("ruins")!, state.MapOf("ruins")!.PlaceOf("ruins", "boss"));
            diving.Populate(context);
            volcano.Populate(context);
            return state;
        }

        /// <inheritdoc />
        public ISimulation Create(GameState state)
        {
            if (Unknown(state) is { } strange)
            {
                throw new InvalidDataException($"The game holds '{strange}', which there is no such thing as.");
            }

            upgrade.Apply(state);
            // Not HashCode, which differs from one process to the next: a save plays on the same way wherever it is loaded.
            SimContext context = new(state, catalog, new Random(unchecked((state.World.Seed * 397) ^ state.World.Day)));
            travel.Lay(context);

            // A host who quits is never taken out of the world first, so whoever was out with a farmer goes home here.
            foreach (VillagerState villager in state.Villagers.Values)
            {
                companions.Recall(context, villager);
            }

            foreach (PlayerState player in state.Players.Values)
            {
                player.Connected = false;
                player.Conversation = null;
                player.Hooked = null;
                player.InMenu = false;
                player.Charge = 0;
                player.Guarding = false;
                player.Boarding = "";
                player.Dash = null;
                player.Act = PlayerAct.None;
                player.ActSeconds = 0;

                if (player.Activity != PlayerActivity.Downed)
                {
                    player.Activity = PlayerActivity.Idle;
                }
            }

            // Nobody is left at a game table by a saved game.
            state.Matches.Clear();
            arena.Restore(context);
            // Nor is anyone left in hiding.
            hideAndSeek.Abandon(context);

            if (state.Villagers.Values.All(villager => villager.Schedule.Count == 0))
            {
                villagers.Plan(context);
            }

            return new Simulation(context, movement, actions, combat, fishing, settlement, social, economy, villagers, days, ranch, museum, festivals, bombs, achievements, pets, critters, archery, shrine, skills, errands, sewing, expeditions, waystones, neighbors, sunpetals, sky, companions, stand, songs, keepsakes, dash, displays, alchemy, hutch, arena, supper, birds, weaving, bathhouse, seating, shoals, recital, roasting, tabletop, boating, wonders, easels, hideAndSeek, post, pastimes, inventions, skyward, motors, balloons, islands, exposure, fleet, residents, timetable, bonds, coop, travel, passages);
        }

        // A name edited into a save that nothing answers to would break the game each time it was looked up.
        private string? Unknown(GameState state)
            => state.Villagers.Keys.FirstOrDefault(villager => catalog.Villagers.All(known => known.Id != villager))
                ?? state.Players.Values.SelectMany(player => player.Inventory.OfType<ItemStack>().Select(stack => stack.Item)
                        .Concat(new[] { player.Ring, player.Hat, player.Boots, player.Armor, player.Tackle }.OfType<string>()))
                    .Concat(state.Maps.Values.SelectMany(map => map.Objects.Values).SelectMany(found => found.Contents?.OfType<ItemStack>() ?? []).Select(stack => stack.Item))
                    .Concat(state.Drops.Select(drop => drop.Item))
                    .FirstOrDefault(item => !catalog.Items.ContainsKey(item));
    }
}

/// <inheritdoc />
internal sealed partial class Simulation(ISimContext context, IMovement movement, IActions actions, ICombat combat, IFishing fishing,
    ISettlement settlement, ISocial social, IEconomy economy, IVillagerLife villagers, IDayCycle days,
    IRanch ranch, IMuseum museum, IFestivals festivals, IBombs bombs, IAchievements achievements, IPets pets,
    ICritters critters, IArchery archery, IShrine shrine, ISkills skills, IErrands errands, ISewingCircle sewing, IExpeditions expeditions, IWaystones waystones, INeighbors neighbors, ISunpetals sunpetals, ISky sky, ICompanions companions, IFarmStand stand, ISongs songs, IKeepsakes keepsakes, IDash dash, IDisplays displays, IAlchemy alchemy, IHutch hutch, IArena arena, ISupper supper, IBirds birds, IWeaving weaving, IBathhouse bathhouse, ISeating seating, IShoals shoals, IRecital recital, IRoasting roasting, ITabletop tabletop, IBoating boating, IWonders wonders, IEasels easels, IHideAndSeek hideAndSeek, IPost post, IPastimes pastimes, IInventions inventions, ISkyward skyward, IMotors motors, IBalloons balloons, IIslands islands, IExposure exposure, IFleet fleet, IResidents residents, ITimetable timetable, IBonds bonds, ICoop coop, ITravel travel, IPassages passages) : ISimulation
{
    private readonly Dictionary<string, (float X, float Y, bool Sprint)> headings = [];
    private readonly HashSet<string> knocked = [];
    private readonly Dictionary<string, float> soaking = [];
    private readonly Dictionary<string, float> mending = [];
    private readonly Dictionary<string, float> restyled = [];
    private float noted;
    // How many seconds each owes for what everyone else was made to see or hear of them lately, and who has been told to slow down.
    private readonly Dictionary<(string Player, CommandKind Kind), float> chattered = [];
    private readonly Dictionary<string, bool> answers = [];
    private string? asker;
    private int asked;
    private DayPhase goal;
    private float askedFor;
    private readonly float patience = 30;
    private readonly HashSet<string> hushed = [];
    // Who stands on something their full pack cannot take, and has been told so.
    private readonly HashSet<string> laden = [];
    private readonly int burst = 5;
    private readonly float reach = 0.8f;
    // Far more than ever play together, but a machine that joined under name after name must not swell the game without end.
    private readonly int characters = 64;

    /// <inheritdoc />
    public ISimContext Context => context;

    /// <inheritdoc />
    public bool DayEnded { get; private set; }

    /// <inheritdoc />
    public PlayerState Join(string name, string? key = null, Attires? look = null)
    {
        string clean = Clean(name);
        string? claim = Claim(key);
        string id = Place(clean, claim);

        if (!context.State.Players.TryGetValue(id, out PlayerState? player))
        {
            player = new PlayerState { Id = id, Name = id == clean.ToLowerInvariant() ? clean : $"{clean} {id.Split(' ')[^1]}", Attires = look is { } chosen && Appearances.Valid(chosen) ? Appearances.Grown(chosen).WithDefaults(AttireKind.Cold).WithDefaults(AttireKind.Combat) with { Mode = default } : Attires.Dressed(Appearances.Pleasant(context.Random, context.State.Players.Values.Select(other => other.Attires.Warm))) };
            string[] kit = ["axe", "pickaxe"];

            foreach (string tool in kit)
            {
                context.Give(player, tool);
            }

            context.State.Players[id] = player;
            MapState farm = context.State.MapOf("settlement")!;
            player.Map = farm.Id;
            player.X = farm.PlaceOf("settlement", "home").X + 0.5f + (context.State.Players.Count % 3);
            player.Y = farm.PlaceOf("settlement", "home").Y + 1.5f;
        }

        return Resume(id, key);
    }

    /// <inheritdoc />
    public bool Room(string name, string? key)
        => context.State.Players.Count < characters || context.State.Players.ContainsKey(Place(Clean(name), Claim(key)));

    /// <inheritdoc />
    public string? Own(string? key, Func<string, bool>? held = null)
        => Claim(key) is { } claim
            ? context.State.Players.Values
                .Where(player => player.Key == claim && (!player.Connected || (held?.Invoke(player.Id) ?? false)))
                .OrderByDescending(player => player.Connected)
                .ThenByDescending(player => player.Id == context.State.World.Host)
                .Select(player => player.Id)
                .FirstOrDefault()
            : null;

    /// <inheritdoc />
    public PlayerState Resume(string player, string? key = null)
    {
        PlayerState back = context.State.Players[player];

        // A dungeon floor of an earlier day no longer exists.
        if (!context.State.Maps.ContainsKey(back.Map) && back.Map != "home")
        {
            actions.Travel(context, back, "home", null);
        }

        // A boon won while they were away is theirs too.
        skills.Refit(context, back);
        back.Key ??= Claim(key);
        Dismount(back);
        // A farmer starting out or coming back into a game has nothing out in their hands until they choose something.
        back.Stowed = true;
        back.Connected = true;
        context.Toast(null, $"{back.Name} is here.");
        wonders.Greet(context, back);
        coop.Welcome(context, back);

        // A day waiting to be moved on waits for them too, so they are asked like the others.
        if (asker is not null && context.State.Players.TryGetValue(asker, out PlayerState? asking))
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.AskMoveOn, Player = back.Id, Text = asking.Name, Value = asked });
        }

        return back;
    }

    /// <inheritdoc />
    public string? Playing(string name, string? key, Func<string, bool>? held = null)
    {
        string id = Clean(name).ToLowerInvariant();

        if (Claim(key) is not { } claim)
        {
            return null;
        }

        // A second farmer of the same name was given a number, as "farmer 2".
        return context.State.Players.Values
            .Where(player => player.Connected && player.Key == claim && player.Id != context.State.World.Host && (player.Id == id || (player.Id.StartsWith(id + " ", StringComparison.Ordinal) && int.TryParse(player.Id[(id.Length + 1)..], out int _))))
            .Select(player => player.Id)
            .OrderByDescending(found => held?.Invoke(found) ?? false)
            .ThenBy(found => found.Length)
            .FirstOrDefault();
    }

    /// <inheritdoc />
    public void Leave(string player)
    {
        if (context.State.Players.TryGetValue(player, out PlayerState? leaving) && leaving.Connected)
        {
            leaving.Connected = false;
            leaving.Conversation = null;
            leaving.Visiting = null;
            leaving.Placing = null;
            // The button and the place in the queue are let go of with the connection, or they would come back to them still held.
            leaving.Charge = 0;
            leaving.Guarding = false;
            leaving.Boarding = "";
            leaving.InMenu = false;
            leaving.Moving = false;
            Dismount(leaving);
            leaving.Dash = null;
            leaving.Act = PlayerAct.None;
            leaving.ActSeconds = 0;
            headings.Remove(player);

            if (leaving.Activity != PlayerActivity.Downed)
            {
                leaving.Activity = PlayerActivity.Idle;
            }

            arena.Withdraw(context, leaving);
            tabletop.Leave(context, leaving);

            if (!context.Active.Any())
            {
                hideAndSeek.Abandon(context);
            }

            context.Toast(null, $"{leaving.Name} left.");
        }
    }

    /// <inheritdoc />
    public void Apply(string player, PlayerCommand command)
    {
        if (!context.State.Players.TryGetValue(player, out PlayerState? actor) || !actor.Connected)
        {
            return;
        }

        // A talk is a visit too: the screens it offers are opened after it has ended.
        if (actor.Conversation is { Encounter.Length: 0 } talk)
        {
            context.Visit(actor, talk.Villager);
        }

        if (command.Kind == CommandKind.Menu)
        {
            actor.InMenu = command.Number == 1;

            if (!actor.InMenu)
            {
                actor.Visiting = null;
            }

            return;
        }

        if (command.Kind == CommandKind.Chat)
        {
            if (Plain(command.Text) is { Length: > 0 } said)
            {
                int cut = Math.Min(120, said.Length);

                // Half an emoji is not a letter.
                if (char.IsHighSurrogate(said[cut - 1]))
                {
                    cut--;
                }

                Say(actor, said[..cut]);
            }

            return;
        }

        // A gesture is as good as a word, so even someone knocked down can make one.
        if (command.Kind == CommandKind.Emote)
        {
            if (command.Number is >= 0 and < 6 && actor.Hushed <= (command.Number == actor.Gestured ? 0 : 0.75f))
            {
                // An angel needs somewhere to be made, so it is turned down before anyone is shown making one.
                if (command.Number == 5 && !pastimes.Angel(context, actor))
                {
                    return;
                }

                (actor.Hushed, actor.Gestured, actor.Waving, actor.Jigging) = (1, command.Number, 0, 0);

                context.Events.Add(new SimEvent { Kind = SimEventKind.Emote, Text = actor.Id, Value = command.Number, Map = actor.Map, X = actor.X, Y = actor.Y });

                if (actor.Activity != PlayerActivity.Downed)
                {
                    pets.Answer(context, actor, command.Number);
                }

                if (command.Number == 0 && actor.Activity != PlayerActivity.Downed)
                {
                    Wave(actor);
                }
                else if (command.Number == 4)
                {
                    wonders.Dance(context, actor);
                    context.Deed(actor, "dance");
                    sky.Hail(context, actor);
                }
            }

            return;
        }

        if (actor.Activity == PlayerActivity.Downed)
        {
            // What they hold is still heard, or a key let go while down would leave them walking once helped up.
            if (command.Kind == CommandKind.Move)
            {
                Head(player, command);
            }

            return;
        }

        if (!Admitted(actor, command))
        {
            return;
        }

        switch (command.Kind)
        {
            case CommandKind.Move:
                (float x, float y, _) = Head(player, command);

                if ((x != 0 || y != 0) && actor.Activity is PlayerActivity.Sleeping or PlayerActivity.Casting or PlayerActivity.Soaking)
                {
                    bathhouse.Rise(actor);
                    actor.Activity = PlayerActivity.Idle;
                    actor.Resting = false;
                }

                if (x != 0 || y != 0)
                {
                    seating.Rise(actor);
                }

                break;
            case CommandKind.Use or CommandKind.Interact when actor.Activity == PlayerActivity.Sitting:
                seating.Rise(actor);
                break;
            case CommandKind.Use:
                if (actor.Activity == PlayerActivity.Casting)
                {
                    actor.Activity = PlayerActivity.Idle;
                    break;
                }

                actions.Use(context, actor, command.Cell);
                break;
            case CommandKind.Order:
                companions.Order(context, actor, command.Number);
                break;
            case CommandKind.Charge when actor.Conversation is null && actor.Visiting is null && (command.Number != 1 || actor.Activity == PlayerActivity.Idle):
                combat.Hold(context, actor, command.Number == 1);
                break;
            case CommandKind.Roll when actor.Conversation is null && actor.Visiting is null && (actor.Activity == PlayerActivity.Idle || actor.Activity == PlayerActivity.Swinging):
                combat.Roll(context, actor, Math.Clamp(float.IsFinite(command.X) ? command.X : 0, -1, 1), Math.Clamp(float.IsFinite(command.Y) ? command.Y : 0, -1, 1));
                break;
            case CommandKind.Interact:
                if (!travel.Interact(context, actor, command.Cell))
                {
                    actions.Interact(context, actor, command.Cell);
                }

                break;
            case CommandKind.Select when command.Number is >= 0 and < 12 && actor.Activity != PlayerActivity.Reeling:
                actor.Stowed = command.Number == actor.Selected && !actor.Stowed && actor.Inventory[command.Number] is not null;
                actor.Selected = command.Number;

                if (actor.Activity == PlayerActivity.Casting)
                {
                    actor.Activity = PlayerActivity.Idle;
                }

                break;
            // What is in hand stays there through a fight with a fish, as it does when another slot is picked.
            case CommandKind.Swap when Slot(command.Number) && Slot(command.Other) && !(actor.Activity == PlayerActivity.Reeling && Handles(actor, command)):
                (actor.Inventory[command.Number], actor.Inventory[command.Other]) = (actor.Inventory[command.Other], actor.Inventory[command.Number]);

                if (actor.Activity == PlayerActivity.Casting && Handles(actor, command))
                {
                    actor.Activity = PlayerActivity.Idle;
                }

                break;
            case CommandKind.Trash when Slot(command.Number) && actor.Inventory[command.Number] is { } waste && context.Catalog.Items[waste.Item].Stacks:
                actor.Inventory[command.Number] = null;
                break;
            case CommandKind.MoveOn:
                Ask(actor, command.Number);
                break;
            case CommandKind.Vote when asker is not null && Voters().Contains(actor):
                answers[actor.Id] = command.Number != 0;
                break;
            case CommandKind.Sleep when actor.Activity == PlayerActivity.Idle:
                actor.Mounted = false;
                actor.Activity = PlayerActivity.Sleeping;
                actor.Moving = false;
                actor.Resting = command.Number == 1;
                actor.Visiting = null;

                if (!actor.Resting)
                {
                    context.Toast(null, $"{actor.Name} is ready to sleep.");
                }

                break;
            case CommandKind.Sort when command.Number == 0:
                actor.Inventory.Tidy(context.Catalog.Items, 12);
                break;
            case CommandKind.Sort when command.Number == 1 && ChestWithinReach(actor, command.Cell) is { } untidy:
                untidy.Tidy(context.Catalog.Items, 0);
                context.Touch(context.State.Maps[actor.Map], command.Cell);
                break;
            case CommandKind.ChestStack when ChestWithinReach(actor, command.Cell) is { } store:
                Stow(actor, store, context.State.Maps[actor.Map].ObjectAt(command.Cell));
                context.Touch(context.State.Maps[actor.Map], command.Cell);
                break;
            case CommandKind.Supper when actor.Activity != PlayerActivity.Sleeping:
                if (supper.Open(context, actor))
                {
                    actions.Travel(context, actor, "tavern_room", null);
                }

                break;
            case CommandKind.Kindness:
                neighbors.Ask(context, actor, command.Text);
                break;
            case CommandKind.Folk:
                bonds.Act(context, actor, command.Text);
                break;
            case CommandKind.Occasion:
                timetable.Attend(context, actor, command.Text);
                break;
            case CommandKind.Notice:
                context.Notice(actor, command.Text);
                break;
            case CommandKind.Enchant:
                economy.Enchant(context, actor, command.Text);
                break;
            case CommandKind.Reforge:
                economy.Reforge(context, actor, command.Text);
                break;
            case CommandKind.Prep:
                economy.Prep(context, actor);
                break;
            case CommandKind.Room:
                context.Build(actor, command.Text);
                break;
            case CommandKind.Label:
                context.Label(actor, command.Cell);
                break;
            case CommandKind.Gather:
                context.Gather(actor, command.Cell);
                break;
            case CommandKind.ReturnKeepsake:
                keepsakes.Return(context, actor, command.Text);
                break;
            case CommandKind.PlaySong:
                songs.Play(context, actor, command.Text);
                break;
            case CommandKind.Companion:
                companions.Ask(context, actor, command.Text);
                break;
            case CommandKind.HideAndSeek:
                hideAndSeek.Ask(context, actor, command.Text);
                break;
            case CommandKind.Stargaze:
                sky.Foretell(context, actor);
                break;
            case CommandKind.Outfit:
                weaving.Dress(context, actor, command.Text);
                break;
            case CommandKind.Sew:
                sewing.Sew(context, actor);
                break;
            case CommandKind.Waystone:
                waystones.Travel(context, actor, command.Text, command.Cell);
                break;
            case CommandKind.Expedition:
                expeditions.Send(context, actor, command.Text);
                break;
            case CommandKind.Crew:
                coop.Apply(context, actor, command);
                break;
            case CommandKind.Ride:
                travel.Ride(context, actor, command.Text);
                break;
            case CommandKind.Wait:
                travel.Wait(context, actor, command.Number == 1);
                break;
            case CommandKind.Deliver:
                travel.Deliver(context, actor);
                break;
            case CommandKind.Mount:
                Mount(actor);
                break;
            case CommandKind.Equip:
                Equip(actor, command.Number);
                break;
            case CommandKind.Dress:
                break;
            case CommandKind.Customize:
                Customize(actor, command.Text);
                break;
            case CommandKind.Arm:
                Arm(actor);
                break;
            case CommandKind.Lock:
                actor.Locks = (AppearancePart)command.Number & Appearances.Parts;
                break;
            case CommandKind.Match:
                actor.AnyBody = command.Number == 0;
                break;
            case CommandKind.Decorate when actor.Map == "home":
                Decorate(command.Text, command.Number);
                break;
            case CommandKind.KeepMeal:
                actor.KeepMeal = command.Number == 1;
                break;
            case CommandKind.Eat when actor.Activity != PlayerActivity.Sleeping:
                if (!coop.Spread(context, actor, command.Number))
                {
                    actions.Eat(context, actor, command.Number);
                }

                break;
            case CommandKind.Craft:
                economy.Craft(context, actor, command.Text, Math.Clamp(command.Number, 1, 5));
                break;
            case CommandKind.Buy:
                economy.Buy(context, actor, command.Target, command.Text);
                break;
            case CommandKind.Sell:
                economy.Sell(context, actor, command.Number, command.Other);
                break;
            case CommandKind.Upgrade:
                economy.Upgrade(context, actor, command.Number);
                break;
            case CommandKind.Plan:
                actor.Placing = command.Text.Length == 0 ? null : command.Text;

                if (actor.Placing is not null)
                {
                    context.Events.Add(new SimEvent { Kind = SimEventKind.Place, Player = actor.Id, Map = actor.Map, Text = actor.Placing });
                }

                break;
            case CommandKind.Begin:
                if (!Near(actor, command) || !settlement.Begin(context, command.Text, command.Other == 1 ? command.Cell : null))
                {
                    context.Refuse(actor, "That ground is not free.");
                    break;
                }

                actor.Placing = null;
                break;
            case CommandKind.Relocate:
                if (!Near(actor, command) || !settlement.Relocate(context, command.Text, command.Cell))
                {
                    context.Refuse(actor, "That ground is not free.");
                    break;
                }

                actor.Placing = null;
                break;
            case CommandKind.Deposit:
                settlement.Deposit(context, actor, command.Text, command.Target, command.Number);
                break;
            case CommandKind.Feed:
                settlement.Feed(context, actor, command.Text, command.Target);
                break;
            case CommandKind.Tell:
                settlement.Tell(context, actor, command.Text);
                break;
            case CommandKind.Provide:
                settlement.Provide(context, actor, command.Text, command.Target, command.Number);
                break;
            case CommandKind.Ascend:
                if (skyward.Lift(context, actor))
                {
                    actions.Travel(context, actor, "skyholm", null);
                }

                break;
            case CommandKind.Sail:
                if (islands.Sail(context, actor, command.Text))
                {
                    actions.Travel(context, actor, command.Text, null);
                }

                break;
            case CommandKind.Recruit:
                residents.Invite(context, actor, command.Text);
                break;
            case CommandKind.Refit:
                fleet.Refit(context, actor);
                break;
            case CommandKind.Dispatch:
                fleet.Dispatch(context, actor, command.Text);
                break;
            case CommandKind.Claim:
                fleet.Claim(context, actor, command.Text);
                break;
            case CommandKind.Lower:
                if (islands.Lower(context, actor, command.Number))
                {
                    actions.Travel(context, actor, "mine" + command.Number, null);
                }

                break;
            case CommandKind.Paint:
                if (motors.Paint(context, actor, command.Text, command.Target) && Spend(actor, CommandKind.Paint))
                {
                    context.Sound("craft", actor.Map, actor.X, actor.Y);
                }

                break;
            case CommandKind.PickRide:
                if (motors.Pick(context, actor, command.Text) is { } boarded && Spend(actor, CommandKind.Mount))
                {
                    context.Sound(boarded, actor.Map, actor.X, actor.Y);
                }

                break;
            case CommandKind.Steer:
                // Every change of course is news to everyone.
                if (Spend(actor, CommandKind.Steer))
                {
                    inventions.Steer(context, actor, command.Text);
                }

                break;
            case CommandKind.Commission:
                inventions.Commission(context, actor, command.Text);
                break;
            case CommandKind.Reply when actor.Conversation is { Encounter.Length: > 0 }:
                actions.Answer(context, actor, command.Text);
                break;
            case CommandKind.Reply when actor.Conversation is { Staged: true }:
                settlement.Carry(context, actor, command.Text);
                break;
            case CommandKind.Reply:
                social.Reply(context, actor, command.Text);
                break;
            case CommandKind.EndTalk:
                actor.Conversation = null;
                break;
            case CommandKind.FishDone:
                Reel(actor, command);
                break;
            case CommandKind.Challenge:
                tabletop.Challenge(context, actor, command.Text);
                break;
            case CommandKind.Drop:
                tabletop.Drop(context, actor, command.Number);
                break;
            case CommandKind.Rematch:
                tabletop.Again(context, actor);
                break;
            case CommandKind.LeaveTable:
                tabletop.Leave(context, actor);
                break;
            case CommandKind.ChangeGame:
                tabletop.Change(context, actor);
                break;
            case CommandKind.BuyAnimal:
                ranch.Buy(context, actor, command.Text);
                break;
            case CommandKind.Offer:
                shrine.Offer(context, actor, command.Text);
                break;
            case CommandKind.Errand:
                errands.Deliver(context, actor, command.Text);
                break;
            case CommandKind.Personal:
                errands.Personal(context, actor, command.Text);
                break;
            case CommandKind.Arc:
                errands.Story(context, actor, command.Text);
                break;
            case CommandKind.ChoosePerk:
                skills.Choose(context, actor, command.Text);
                break;
            case CommandKind.AdoptPet:
                pets.Adopt(context, actor, command.Text);
                break;
            case CommandKind.Donate:
                museum.Donate(context, actor, command.Number);
                break;
            case CommandKind.ReadMail:
                ReadMail(actor);
                break;
            case CommandKind.SendParcel:
                post.Send(context, actor, command.Text);
                break;
            case CommandKind.SendCargo:
                post.SendCargo(context, actor, command.Target, Clip(command.Text, 200));
                break;
            case CommandKind.Christen:
                string given = Clip(command.Text, 16);
                ranch.Christen(context, actor, command.Number, given);
                pets.Christen(context, actor, command.Number, given);
                break;
            case CommandKind.Write:
                displays.Write(context, actor, command.Cell, command.Text);
                break;
            case CommandKind.Brew:
                alchemy.Brew(context, actor, command.Cell, command.Text);
                break;
            case CommandKind.ChestTake:
            case CommandKind.ChestPut:
                Chest(actor, command);
                break;
        }
    }

    /// <inheritdoc />
    public void Step(float seconds)
    {
        DayEnded = false;

        foreach (string id in restyled.Keys.ToList())
        {
            if ((restyled[id] -= seconds) <= 0)
            {
                restyled.Remove(id);
            }
        }

        foreach ((string Player, CommandKind Kind) id in chattered.Keys.ToList())
        {
            if ((chattered[id] -= seconds) <= 0)
            {
                chattered.Remove(id);
            }
        }

        List<PlayerState> players = [.. context.Active];

        if (players.Count == 0)
        {
            return;
        }

        context.Rouse();
        settlement.Stage(context, seconds);
        noted += seconds;

        if (noted >= 0.5f)
        {
            noted = 0;
            settlement.Advance(context);
            // A route opened by what was just cleared or learned gets its posts.
            travel.Lay(context);
            context.Furnish();
        }

        // The world only holds still when nobody is out in it: everyone is in a menu or a conversation.
        bool paused = players.All(player => player.InMenu || player.Conversation is not null);

        // Decided before anyone wakes, so that with everyone down they all get up together.
        bool allDowned = players.All(player => player.Activity == PlayerActivity.Downed) && !companions.Waiting(context);

        foreach (PlayerState player in players)
        {
            Update(player, seconds, allDowned, paused);

            // Coal burns only while the world runs.
            if (!paused)
            {
                (float x, float y, bool _) = headings.GetValueOrDefault(player.Id);
                motors.Update(context, player, seconds, (x, y));
            }

            // A clock holds with the world, unless its runner somehow still moves.
            if (!paused || player.Moving)
            {
                dash.Update(context, player, seconds);
            }
        }

        // A neighbor comes by the stand once in each part of the day, however soon the farmers move on from it.
        stand.Update(context);
        // A cauldron and a sipped cordial follow the parts of the day too, which menus do not stop from passing.
        alchemy.Update(context);
        companions.Forsake(context);

        Dress(players, paused ? 0 : seconds);

        if (!paused)
        {
            hideAndSeek.Update(context, seconds);
            villagers.Update(context, seconds);
            timetable.Update(context, seconds);
            bonds.Update(context, seconds);
            companions.Update(context, seconds);
            combat.Update(context, seconds);
            ranch.Update(context, seconds);
            hutch.Update(context, seconds);
            festivals.Update(context);
            bombs.Update(context, seconds);
            pets.Update(context, seconds);
            critters.Update(context, seconds);
            birds.Update(context, seconds);
            balloons.Update(context, seconds);
            exposure.Update(context, players, seconds);
            archery.Update(context, seconds);
            sky.Update(context);
            shoals.Update(context);
            Soak(players, seconds);
            Mend(players, seconds);
            arena.Update(context, seconds);
            coop.Update(context, seconds);
            supper.Update(context, seconds);
            recital.Update(context, seconds);
            tabletop.Update(context, seconds);
        }

        achievements.Check(context);
        sunpetals.Check(context);

        Collect(players, seconds);

        List<PlayerState> turning = [.. Voters()];
        bool allAsleep = turning.Count > 0 && turning.All(player => player.Activity == PlayerActivity.Sleeping);
        int moves = Tally(seconds);

        if (allAsleep)
        {
            moves = 0;
            End();
            days.Advance(context);
            coop.NewDay(context);
            passages.NewDay(context);
            travel.NewDay(context);
            headings.Clear();
            DayEnded = true;
        }
        else if (!paused)
        {
            // Sleepers do not hold the day back: it runs on for whoever is up, and stops at the night's end until they all turn in.
            days.Tick(context, seconds);
        }

        for (; moves > 0; moves--)
        {
            days.NextPhase(context);
        }
    }

    // A catch the angler's friends have a share in.
    private void Reel(PlayerState actor, PlayerCommand command)
    {
        string hooked = actor.Hooked ?? "";
        int held = actor.Inventory.CountOf(hooked);
        fishing.Report(context, actor, command.Number >= 1, command.Number == 2);

        if (hooked is { Length: > 0 } and not "old_boot" && actor.Inventory.CountOf(hooked) > held)
        {
            coop.Caught(context, actor);
        }
    }

    // Someone lying in bed to rest, or knocked down, takes no part in deciding anything.
    private IEnumerable<PlayerState> Voters()
        => context.Active.Where(player => player.Activity != PlayerActivity.Downed && !(player.Activity == PlayerActivity.Sleeping && player.Resting));

    private void Ask(PlayerState actor, int steps)
    {
        int left = 0;

        for (DayPhase? next = context.State.Phase.Following; next is { } phase; next = phase.Following)
        {
            left++;
        }

        if (asker is not null || left == 0 || !Voters().Contains(actor))
        {
            return;
        }

        asker = actor.Id;
        asked = Math.Clamp(steps, 1, left);
        goal = (DayPhase)((int)context.State.Phase + asked);
        askedFor = 0;
        answers.Clear();

        foreach (PlayerState voter in Voters())
        {
            if (voter == actor || voter.Activity == PlayerActivity.Sleeping)
            {
                answers[voter.Id] = true;
            }
            else
            {
                context.Events.Add(new SimEvent { Kind = SimEventKind.AskMoveOn, Player = voter.Id, Text = actor.Name, Value = asked });
            }
        }
    }

    private int Tally(float seconds)
    {
        if (asker is null)
        {
            return 0;
        }

        askedFor += seconds;
        List<PlayerState> voters = [.. Voters()];
        bool refused = voters.Any(voter => voter.Activity != PlayerActivity.Sleeping && answers.TryGetValue(voter.Id, out bool agreed) && !agreed);

        if (refused || askedFor > patience || voters.All(voter => voter.Id != asker))
        {
            End();
            return 0;
        }

        if (voters.All(voter => voter.Activity == PlayerActivity.Sleeping || (answers.TryGetValue(voter.Id, out bool agreed) && agreed)))
        {
            // The clock may have moved on of itself while they were deciding.
            int steps = Math.Max(0, (int)goal - (int)context.State.Phase);
            End();
            return steps;
        }

        return 0;
    }

    private void End()
    {
        if (asker is not null)
        {
            asker = null;
            answers.Clear();
            context.Events.Add(new SimEvent { Kind = SimEventKind.MoveOnEnded });
        }
    }

    // A command comes off the network, so what belongs to a screen is heeded only from whoever the host showed it to, and only from where they were shown it. It is the farmer's own place that is asked after, as keepers walk off while the screen is up.
    private bool Admitted(PlayerState actor, PlayerCommand command)
        => !(actor.Visiting is { } shop && context.State.Villagers.TryGetValue(shop, out VillagerState? away) && away.Closed && command.Kind is CommandKind.Buy or CommandKind.Sell or CommandKind.Upgrade or CommandKind.Enchant or CommandKind.Reforge or CommandKind.BuyAnimal or CommandKind.AdoptPet or CommandKind.Christen or CommandKind.Donate or CommandKind.Supper or CommandKind.Expedition or CommandKind.ReadMail or CommandKind.SendParcel or CommandKind.SendCargo or CommandKind.Commission)
        && !(actor.Visiting is { } host && context.State.Villagers.TryGetValue(host, out VillagerState? keeper) && keeper.Unhappy && command.Kind is CommandKind.Buy or CommandKind.Sell or CommandKind.Upgrade or CommandKind.Enchant or CommandKind.Reforge or CommandKind.BuyAnimal or CommandKind.AdoptPet or CommandKind.Christen or CommandKind.Donate or CommandKind.Supper or CommandKind.Expedition or CommandKind.Errand or CommandKind.Personal or CommandKind.Arc or CommandKind.ReadMail or CommandKind.SendParcel or CommandKind.SendCargo or CommandKind.Commission)
        && command.Kind switch
        {
            CommandKind.Buy => actor.Visiting == command.Target,
            CommandKind.Sell => actor.Visiting == "marigold",
            CommandKind.Upgrade or CommandKind.Enchant or CommandKind.Reforge => actor.Visiting == "bram",
            CommandKind.BuyAnimal => actor.Visiting == "hazel",
            CommandKind.AdoptPet => actor.Visiting == (context.Catalog.Pets.FirstOrDefault(pet => pet.Kind == command.Text)?.Builder ?? "wren"),
            // A built pet can also be renamed by whoever built it, who may well be there before the pet keeper.
            CommandKind.Christen => context.State.Pets.FirstOrDefault(pet => pet.Id == command.Number) is { } named
                ? actor.Visiting is { } at && (at == "wren" || at == context.Catalog.Pets.First(info => info.Kind == named.Kind).Builder)
                : actor.Visiting == "hazel",
            CommandKind.Donate => actor.Visiting == "cassius",
            CommandKind.Supper => actor.Visiting == "juniper",
            CommandKind.Expedition => actor.Visiting == "samira",
            CommandKind.Crew or CommandKind.Notice => actor.Visiting == "board",
            CommandKind.Ride or CommandKind.Wait or CommandKind.Deliver => context.Catalog.Stops.Any(stop => stop.Id == actor.Visiting),
            CommandKind.Errand or CommandKind.Personal or CommandKind.Arc => actor.Visiting == command.Text,
            CommandKind.Deposit => actor.Visiting == "site",
            CommandKind.Plan => command.Text.Length == 0 || (actor.Visiting == "site" && command.Text.StartsWith("move:", StringComparison.Ordinal)) || (command.Text.StartsWith("tent_", StringComparison.Ordinal) ? actor.Visiting == "board" : actor.Visiting == "rowan"),
            CommandKind.Relocate => actor.Placing == "move:" + command.Text,
            CommandKind.Begin => command.Other == 1 ? actor.Placing == command.Text
                : command.Text.StartsWith("tent_", StringComparison.Ordinal) || command.Text.StartsWith("upgrade_", StringComparison.Ordinal) ? actor.Visiting == "board" : actor.Visiting == "rowan",
            CommandKind.Feed => actor.Visiting == "supplies" && context.Stands(actor),
            CommandKind.Tell => context.Catalog.Task(command.Text) is { } told && actor.Conversation?.Villager == told.Villager,
            CommandKind.Sleep => actor.Visiting == "bed" && context.Stands(actor),
            CommandKind.Provide => actor.Visiting == "board",
            CommandKind.ReadMail or CommandKind.SendParcel or CommandKind.SendCargo => actor.Visiting == post.Courier,
            CommandKind.Steer or CommandKind.Ascend => actor.Visiting == "airship",
            CommandKind.Sail or CommandKind.Refit or CommandKind.Dispatch or CommandKind.Claim => actor.Visiting == "chart",
            CommandKind.Lower => actor.Visiting == "lift" && context.Stands(actor),
            CommandKind.Recruit => actor.Visiting == command.Text,
            CommandKind.Commission => actor.Visiting == "workshop",
            _ => true,
        }
        && (!OfScreen(command) || context.Stands(actor));

    // Whether a command is one a screen sends. Choosing ground is not among them, as it is done on the move and has a reach of its own, and a stop checks its own.
    private bool OfScreen(PlayerCommand command)
        => command.Kind is CommandKind.Buy or CommandKind.Sell or CommandKind.Upgrade or CommandKind.Enchant or CommandKind.Reforge or CommandKind.BuyAnimal or CommandKind.AdoptPet or CommandKind.Christen or CommandKind.Donate or CommandKind.Supper or CommandKind.Expedition or CommandKind.Crew or CommandKind.Notice or CommandKind.Errand or CommandKind.Personal or CommandKind.Arc or CommandKind.Deposit or CommandKind.Provide or CommandKind.ReadMail or CommandKind.SendParcel or CommandKind.SendCargo or CommandKind.Steer or CommandKind.Ascend or CommandKind.Sail or CommandKind.Refit or CommandKind.Dispatch or CommandKind.Claim or CommandKind.Recruit or CommandKind.Commission
            || (command.Kind == CommandKind.Plan && command.Text.Length > 0)
            || (command.Kind == CommandKind.Begin && command.Other != 1);

    // A construction is only put down near the one choosing where, who stands on the map it goes on.
    private bool Near(PlayerState actor, PlayerCommand command)
        => (command.Other != 1 && command.Kind == CommandKind.Begin)
            || (actor.Map == context.State.MapOf("settlement")?.Id && MathF.Abs(command.X - actor.X) < 16 && MathF.Abs(command.Y - actor.Y) < 16);

    private string Clean(string name)
        => Clip(name, 16) is { Length: > 0 } clipped ? clipped : "Farmer";

    private string Clip(string words, int most)
    {
        string trimmed = Plain(words);
        int length = Math.Min(most, trimmed.Length);

        // Half an emoji is saved as another character, under which a player would not be found again.
        if (length > 0 && char.IsHighSurrogate(trimmed[length - 1]))
        {
            length--;
        }

        return trimmed[..length];
    }

    // A few messages may follow close on one another, and one a second after that, which no typist outruns.
    private void Say(PlayerState actor, string words)
    {
        if (!Spend(actor, CommandKind.Chat))
        {
            // Told once for each flurry, or a flood would be answered with a flood.
            if (hushed.Add(actor.Id))
            {
                context.Refuse(actor, "You are talking too fast.");
            }

            // Every refused line goes back, not only the one the sender is told about.
            context.Events.Add(new SimEvent { Kind = SimEventKind.ChatHeld, Player = actor.Id, Text = words });
            return;
        }

        hushed.Remove(actor.Id);
        context.Events.Add(new SimEvent { Kind = SimEventKind.Chat, Text = $"{actor.Name}: {words}" });
    }

    // What one farmer can make everyone else see or hear is rationed, or a held-down button would bury their screens.
    private bool Spend(PlayerState actor, CommandKind kind)
    {
        float owed = chattered.GetValueOrDefault((actor.Id, kind));

        if (owed > burst - 1)
        {
            return false;
        }

        chattered[(actor.Id, kind)] = owed + 1;
        return true;
    }

    // Words from another machine are kept to one line, so that none can stretch a name or a message down the screen.
    private string Plain(string words)
    {
        string kept = string.Concat(words.EnumerateRunes().Where(rune => rune != Rune.ReplacementChar && !Rune.IsControl(rune) && rune.Value is not (0x2028 or 0x2029))).Trim();

        // Characters that only shape their neighbors, with nothing to shape, would be a name nobody can see.
        return kept.All(letter => char.IsWhiteSpace(letter) || char.GetUnicodeCategory(letter) == System.Globalization.UnicodeCategory.Format) ? "" : kept;
    }

    // A name gives the character made under it only to the machine that made it, so nobody can take another's by typing it.
    private string Place(string clean, string? claim)
    {
        string id = clean.ToLowerInvariant();

        for (int number = 2; context.State.Players.TryGetValue(id, out PlayerState? taken) && (taken.Connected || (taken.Key is not null && taken.Key != claim)); number++)
        {
            id = $"{clean.ToLowerInvariant()} {number}";
        }

        return id;
    }

    private string? Claim(string? key)
        => key is { Length: > 0 } ? Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key))) : null;

    // Whatever the boat noses into is lifted aboard, while there is room for it.
    private void Gather(PlayerState player, MapState map, Cell here)
    {
        foreach (int across in (ReadOnlySpan<int>)[0, -1, 1])
        {
            Cell cell = new(here.X + across, here.Y);

            if (map.ObjectAt(cell) is { Kind: ObjectKind.Forage } found && map.GroundAt(cell) == Ground.Water && MathF.Abs(cell.X + 0.5f - player.X) < 1.1f
                && player.Activity == PlayerActivity.Idle && player.Inventory.HasRoom(context.Catalog.Items[found.Item]))
            {
                Direction facing = player.Facing;
                actions.Interact(context, player, cell);
                player.Facing = facing;
                return;
            }
        }
    }

    private void Mount(PlayerState actor)
    {
        if (actor.Afloat)
        {
            if (actor.Activity == PlayerActivity.Idle && actor.Conversation is null)
            {
                boating.Land(context, actor, new Cell((int)MathF.Floor(actor.X), (int)MathF.Floor(actor.Y)));
            }
        }
        else if (actor.Map == "sea" && actor.Activity == PlayerActivity.Idle)
        {
            boating.Board(context, actor);
        }
        else if (motors.Mount(context, actor) is { } sound && Spend(actor, CommandKind.Mount))
        {
            context.Sound(sound, actor.Map, actor.X, actor.Y);
        }
    }

    // Anyone taken out of the air comes down on the nearest ground, or they would be left standing in a tree.
    private void Dismount(PlayerState player)
    {
        if (player.Flying && context.State.Maps.TryGetValue(player.Map, out MapState? under))
        {
            (player.X, player.Y) = movement.Move(under, player.X, player.Y, 0, 0, close: true);
        }

        player.Mounted = false;
    }

    // Clothes and hair can be changed anywhere, but not faster than a person could, and only into a grown-up look the wardrobe has, in the attires the player has worn.
    private void Customize(PlayerState actor, string code)
    {
        if (restyled.ContainsKey(actor.Id))
        {
            context.Refuse(actor, "Give it a moment before changing again.");
            return;
        }

        if (code.Length > 600 || Attires.Parse(code) is not { } asked)
        {
            return;
        }

        Attires grown = Appearances.Grown(asked);
        Attires chosen = actor.Attires with { Warm = grown.Warm };

        if (actor.ColdKnown)
        {
            chosen = chosen with { Cold = grown.Cold };
        }

        if (actor.CombatKnown)
        {
            chosen = chosen with { Combat = grown.Combat, Mode = grown.Mode };
        }

        chosen = chosen.Refit(AttireKind.Warm);

        if (chosen != actor.Attires)
        {
            actor.Attires = chosen;
            restyled[actor.Id] = 1;
        }
    }

    private string? Worn(PlayerState actor, ItemKind kind)
        => kind switch { ItemKind.Ring => actor.Ring, ItemKind.Hat => actor.Hat, ItemKind.Boots => actor.Boots, ItemKind.Armor => actor.Armor, _ => actor.Tackle };

    // Wears the ring, hat, tackle, boots or armor in a slot, handing back the one worn; -1 takes off the ring, -2 the hat, -3 the tackle, -4 the boots and -5 the armor.
    private void Equip(PlayerState actor, int slot)
    {
        if (slot is -1 or -2 or -3 or -4 or -5)
        {
            ItemKind off = slot switch { -1 => ItemKind.Ring, -2 => ItemKind.Hat, -3 => ItemKind.Tackle, -4 => ItemKind.Boots, _ => ItemKind.Armor };
            string? taken = Worn(actor, off);

            if (taken is null)
            {
                return;
            }

            if (!actor.Inventory.Add(context.Catalog.Items[taken]))
            {
                context.Refuse(actor, "Your pack is full.");
                return;
            }

            Wear(actor, off, null);
            return;
        }

        if (!Slot(slot) || actor.Inventory[slot] is not { } stack || context.Catalog.Items[stack.Item].Kind is not (ItemKind.Ring or ItemKind.Hat or ItemKind.Tackle or ItemKind.Boots or ItemKind.Armor))
        {
            return;
        }

        ItemKind kind = context.Catalog.Items[stack.Item].Kind;
        string? worn = Worn(actor, kind);

        // The last of a stack leaves its slot free for what was worn; otherwise that needs room of its own.
        if (stack.Count == 1)
        {
            actor.Inventory[slot] = worn is null ? null : new ItemStack { Item = worn, Count = 1 };
        }
        else if (worn is null || actor.Inventory.Add(context.Catalog.Items[worn]))
        {
            stack.Count--;
        }
        else
        {
            context.Refuse(actor, "Your pack is full.");
            return;
        }

        Wear(actor, kind, stack.Item);

        if (kind == ItemKind.Armor)
        {
            context.State.World.Count("armor_" + stack.Item);

            if (context.State.World.Total("armor_" + stack.Item) == 1)
            {
                context.State.World.Count("armors");
            }
        }

        if (Spend(actor, CommandKind.Equip))
        {
            context.Sound("craft", actor.Map, actor.X, actor.Y);
        }
    }

    private void Wear(PlayerState actor, ItemKind kind, string? item)
    {
        if (kind == ItemKind.Ring)
        {
            actor.Ring = item;
        }
        else if (kind == ItemKind.Hat)
        {
            actor.Hat = item;
        }
        else if (kind == ItemKind.Boots)
        {
            actor.Boots = item;
        }
        else if (kind == ItemKind.Armor)
        {
            actor.Armor = item;
        }
        else
        {
            actor.Tackle = item;
        }

        skills.Refit(context, actor);
    }

    // Takes in which way a player is holding, whatever they are doing.
    private (float X, float Y, bool Sprint) Head(string player, PlayerCommand command)
    {
        (float X, float Y, bool Sprint) heading = (Math.Clamp(float.IsFinite(command.X) ? command.X : 0, -1, 1), Math.Clamp(float.IsFinite(command.Y) ? command.Y : 0, -1, 1), command.Number != 0);
        headings[player] = heading;
        knocked.Remove(player);
        return heading;
    }

    // Only where the barrier itself stands, so the way back is never shut.
    private bool Barred(MapState map, string area)
        // The slide in front of the mine names its first floor, where the way in is to the mine as a whole.
        => context.Catalog.Obstacles.Any(obstacle => (obstacle.Area == area || (area == "mine" && obstacle.Area == "mine1"))
            && !context.State.World.Cleared.Contains(obstacle.Id)
            && map.Objects.Values.Any(barrier => barrier.Kind == ObjectKind.Obstacle && barrier.Item == obstacle.Id));

    private bool Slot(int slot)
        => slot is >= 0 and < 36;

    private bool Handles(PlayerState actor, PlayerCommand command)
        => command.Number != command.Other && (command.Number == actor.Selected || command.Other == actor.Selected);

    // A meal's vigor knits wounds a point at a time while the farmer is on their feet.
    private void Mend(IReadOnlyList<PlayerState> players, float seconds)
    {
        foreach (PlayerState player in players)
        {
            int vigor = player.Activity == PlayerActivity.Downed ? 0 : player.Potency(BuffKind.Vigor);

            if (vigor == 0 || player.Health >= player.MaxHealth)
            {
                mending.Remove(player.Id);
                continue;
            }

            float mended = mending.GetValueOrDefault(player.Id) + seconds;
            float every = vigor switch { 1 => 3f, 2 => 2f, _ => 1.2f };

            if (mended >= every)
            {
                mended -= every;
                player.Health = Math.Min(player.MaxHealth, player.Health + 1);
            }

            mending[player.Id] = mended;
        }
    }

    // Warm water in or beside which a farmer lingers puts them right little by little, for as long as they stay.
    private void Soak(IReadOnlyList<PlayerState> players, float seconds)
    {
        foreach (PlayerState player in players)
        {
            if (player.Activity == PlayerActivity.Downed || !context.State.Maps.TryGetValue(player.Map, out MapState? map)
                || !map.Warms(map.Underfoot(player.X, player.Y)))
            {
                soaking.Remove(player.Id);
                continue;
            }

            float soaked = soaking.GetValueOrDefault(player.Id) + seconds;

            if (soaked >= 3)
            {
                soaked -= 3;

                if (player.Health < player.MaxHealth)
                {
                    player.Health = Math.Min(player.MaxHealth, player.Health + 3);
                    context.Effect("heart", player.Map, player.X, player.Y - 1.4f);
                }
            }

            soaking[player.Id] = soaked;
        }
    }

    // Two farmers who wave at each other from within reach slap hands, and once a day it picks each of them up.
    private void Wave(PlayerState waver)
    {
        PlayerState? other = context.State.Players.Values.FirstOrDefault(other => other != waver && other.Connected && other.Waving > 0 && other.Activity != PlayerActivity.Downed
            && other.Map == waver.Map && MathF.Abs(other.X - waver.X) <= 1.6f && MathF.Abs(other.Y - waver.Y) <= 1.6f);

        if (other is null)
        {
            waver.Waving = 2.5f;
            return;
        }

        waver.Waving = 0;
        other.Waving = 0;
        context.Effect("high_five", waver.Map, (waver.X + other.X) / 2, ((waver.Y + other.Y) / 2) - 1.2f);
        context.Sound("gift", waver.Map, waver.X, waver.Y);
        int day = context.State.World.Day;

        foreach ((PlayerState player, PlayerState partner) in (ReadOnlySpan<(PlayerState, PlayerState)>)[(waver, other), (other, waver)])
        {
            if (player.HighFived != day)
            {
                player.HighFived = day;
                player.Feed(BuffKind.Vigor, 1);
                context.Toast(player.Id, $"High five with {partner.Name}! That puts a spring in your step.");
            }
        }
    }

    private void Update(PlayerState player, float seconds, bool allDowned, bool paused)
    {
        player.Waving = MathF.Max(0, player.Waving - seconds);
        player.Jigging = MathF.Max(0, player.Jigging - seconds);
        pastimes.Drift(context, player, seconds);
        player.Invulnerable = MathF.Max(0, player.Invulnerable - seconds);
        player.Hushed = MathF.Max(0, player.Hushed - seconds);
        player.Moving &= context.State.Scene is { } scene && scene.Players.Contains(player.Id);
        player.Sprinting = false;
        player.ActSeconds = MathF.Max(0, player.ActSeconds - seconds);

        if (player.ActSeconds <= 0)
        {
            if (player.Act == PlayerAct.Roasting)
            {
                roasting.Finish(context, player);
            }
            else if (player.Act == PlayerAct.Painting)
            {
                easels.Finish(context, player);
            }

            player.Act = PlayerAct.None;
        }

        switch (player.Activity)
        {
            case PlayerActivity.Downed:
                player.Visiting = null;
                player.ActivitySeconds -= seconds;

                if (player.ActivitySeconds <= 0 || allDowned)
                {
                    // One coming round, like one waking or arriving, has nothing out in their hands, and nothing still ails them.
                    player.Stowed = true;
                    player.Ailments.Clear();
                    player.Stunned = 0;

                    // The arena's own lads carry a fallen farmer out to the gate rather than home.
                    if (player.Map == "arena")
                    {
                        arena.CarryOut(context, player);
                        return;
                    }

                    context.Toast(player.Id, "You woke up at home, a little sore and none the poorer. Nothing was lost.");
                    player.Activity = PlayerActivity.Idle;
                    player.Health = player.MaxHealth / 2;
                    player.Invulnerable = 3;
                    actions.Travel(context, player, "home", null);
                }

                return;
            case PlayerActivity.Swinging:
                player.ActivitySeconds -= seconds;

                if (player.ActivitySeconds <= 0)
                {
                    player.Activity = PlayerActivity.Idle;
                }

                return;
            case PlayerActivity.Casting:
            case PlayerActivity.Reeling:
                // A line waits with the world, so that the time of a fight counts only while it could be fought.
                if (!paused)
                {
                    fishing.Update(context, player, seconds);
                }

                return;
            case PlayerActivity.Sleeping:
                return;
            case PlayerActivity.Soaking:
                bathhouse.Update(context, player, seconds);
                return;
            case PlayerActivity.Sitting:
                seating.Update(context, player, seconds);
                return;
        }

        if (player.Conversation is not null || player.InMenu || !headings.TryGetValue(player.Id, out (float X, float Y, bool Sprint) heading) || (heading.X == 0 && heading.Y == 0))
        {
            return;
        }

        float length = MathF.Max(1, MathF.Sqrt((heading.X * heading.X) + (heading.Y * heading.Y)));
        player.Sprinting = heading.Sprint && player.CanSprint;
        float speed = player.Speed(context.State);

        MapState map = context.State.Maps[player.Map];
        player.Facing = Direction.Heading(heading.X, heading.Y);
        float dy = heading.Y / length * speed * seconds;
        (float x, float y) = movement.Move(map, player.X, player.Y, heading.X / length * speed * seconds, dy, player.Afloat, close: true, aloft: player.Flying);
        player.Moving = x != player.X || y != player.Y;
        player.Sprinting &= player.Moving;

        // Nobody carries on at the keys, over a fire or at an easel after walking away.
        if (player.Moving && player.Act is PlayerAct.Performing or PlayerAct.Roasting or PlayerAct.Painting)
        {
            recital.Quiet(context, player);

            player.Act = PlayerAct.None;
            player.ActSeconds = 0;
        }

        // Walking up into a door goes in. The well is no door: a coin is only tossed in on purpose.
        if (!player.Moving && !player.Flying && heading.Y < 0 && map.BuildingAt(new Cell((int)player.X, (int)MathF.Floor(player.Y - 0.3f + dy))) is { Id: not "well" } building && MathF.Abs(player.X - building.Door.X - 0.5f) < 0.6f)
        {
            // Once for each push, so a shut door is not tried every step.
            if (knocked.Add(player.Id))
            {
                actions.Enter(context, player, building.Door);
            }

            return;
        }

        Cell before = new((int)MathF.Floor(player.X), (int)MathF.Floor(player.Y));
        player.X = x;
        player.Y = y;
        Cell here = new((int)MathF.Floor(x), (int)MathF.Floor(y));

        if (player.Afloat)
        {
            Gather(player, map, here);
        }

        // A way that lets out on the map it is on is an updraft, which whoever is flying has no need of.
        if (map.Warps.FirstOrDefault(warp => warp.From == here && !(player.Flying && warp.Map == map.Id)) is { } exit)
        {
            if (exit.Map == map.Id)
            {
                skyward.Ride(context, player, exit);
            }
            // A boat can get round a barrier, so the road onward asks after the way itself.
            else if (!Barred(map, context.State.Maps.TryGetValue(exit.Map, out MapState? beyond) ? beyond.AreaAt(exit.To) : exit.Map))
            {
                actions.Travel(context, player, exit.Map, exit.To);
            }
            else if (knocked.Add(player.Id))
            {
                context.Refuse(player, "The way there is still closed.");
            }
        }
        else if (!player.Flying && map.ObjectAt(here)?.Kind == ObjectKind.LadderDown)
        {
            // A shaft takes materials, so it is only opened on purpose; a vault's choked stair costs nothing and says so as it is stepped onto.
            bool barred = map.Id.IsVault
                ? (map.Id.FloorNumber == 3 && !context.State.World.Works.Contains("drill")) || (map.Id.FloorNumber == 6 && !context.State.World.Works.Contains("pump"))
                : context.Catalog.Obstacles.Any(shaft => shaft.Area == $"{(map.Id.IsBarrow ? "barrow" : "mine")}{map.Id.FloorNumber + 1}" && !context.State.World.Cleared.Contains(shaft.Id));

            if (!barred || (map.Id.IsVault && before != here))
            {
                actions.Descend(context, player, map.Id);
            }
        }
    }

    private void Collect(List<PlayerState> players, float seconds)
    {
        HashSet<string> stuck = [];

        foreach (DropState drop in context.State.Drops.ToList())
        {
            if (!players.Any(player => player.Map == drop.Map))
            {
                continue;
            }

            ItemInfo info = context.Catalog.Items[drop.Item];

            // Told once for each time they come to it, not at every step they stand there.
            foreach (PlayerState full in players.Where(player => player.Map == drop.Map && player.Activity != PlayerActivity.Downed && Apart(player, drop) < reach && !player.Inventory.HasRoom(info)))
            {
                stuck.Add(full.Id);

                if (laden.Add(full.Id))
                {
                    context.Refuse(full, "Your pack is full.");
                }
            }

            drop.Reserve = MathF.Max(0, drop.Reserve - seconds);
            PlayerState? taker = players
                .Where(player => player.Map == drop.Map && player.Activity != PlayerActivity.Downed && player.Inventory.HasRoom(info) && (drop.Reserve <= 0 || drop.Owner.Length == 0 || player.Id == drop.Owner || !players.Any(other => other.Id == drop.Owner && other.Map == drop.Map)))
                .OrderBy(player => ((player.X - drop.X) * (player.X - drop.X)) + ((player.Y - drop.Y) * (player.Y - drop.Y)))
                .FirstOrDefault();

            if (taker is null)
            {
                continue;
            }

            float dx = taker.X - drop.X;
            float dy = taker.Y - drop.Y;
            float distance = Apart(taker, drop);

            if (distance < reach)
            {
                taker.Inventory.Add(info, drop.Count);

                if (drop.Item == "blackberry")
                {
                    context.State.World.Count("berries", drop.Count);
                }

                context.State.Drops.Remove(drop);
                context.Events.Add(new SimEvent { Kind = SimEventKind.Sound, Player = taker.Id, Text = "pickup", Map = taker.Map, X = taker.X, Y = taker.Y });
            }
            else if (distance < (taker.Ring == "amethyst_ring" ? 5f : 2.5f) + (context.State.HasOwl(taker) ? 3.5f : 0))
            {
                float step = MathF.Min(distance, seconds * 8);
                drop.X += dx / distance * step;
                drop.Y += dy / distance * step;
            }
        }

        laden.IntersectWith(stuck);
    }

    private float Apart(PlayerState player, DropState drop)
        => MathF.Sqrt(((player.X - drop.X) * (player.X - drop.X)) + ((player.Y - drop.Y) * (player.Y - drop.Y)));

    private void Decorate(string part, int style)
    {
        if (part == "floor" && style >= 0 && style < context.Catalog.Floors.Count)
        {
            context.State.World.FloorStyle = style;
        }
        else if (part == "wall" && style >= 0 && style < context.Catalog.Walls.Count)
        {
            context.State.World.WallStyle = style;
        }
        else if (part == "paint" && style >= 0 && style < context.Catalog.Paints.Count)
        {
            context.State.World.PaintStyle = style;
        }
    }

    private void ReadMail(PlayerState actor)
    {
        foreach (Letter letter in context.State.World.Letters.Where(letter => !letter.Read && (letter.To is null || letter.To == actor.Id)))
        {
            letter.Read = true;

            if (letter.Gift is not null)
            {
                context.Give(actor, letter.Gift, letter.Count);
            }
        }
    }

    // A tank's creatures, a vase's flowers and a picnic's dishes go in and out only by hand, where what may go there is checked.
    private List<ItemStack?>? ChestWithinReach(PlayerState actor, Cell cell)
        => MathF.Abs(cell.X - actor.X) <= 3 && MathF.Abs(cell.Y - actor.Y) <= 3
            && context.State.Maps[actor.Map].ObjectAt(cell) is { Item: not "picnic_blanket" } store && !store.Item.IsTank && !context.Catalog.Vases.ContainsKey(store.Item) ? store.Contents : null;

    // Only what the chest already holds some of goes in, so a stack always has somewhere to join.
    private void Stow(PlayerState actor, List<ItemStack?> contents, MapObject? chest)
    {
        for (int slot = 0; slot < actor.Inventory.Count; slot++)
        {
            if (actor.Inventory[slot] is { } stack && context.Catalog.Items[stack.Item] is { Stacks: true } info && (chest is null || chest.Admits(context.Catalog, stack.Item)) && (contents.CountOf(stack.Item) > 0 || chest is { Text: not null }) && contents.Add(info, stack.Count))
            {
                actor.Inventory[slot] = null;
            }
        }
    }

    private void Chest(PlayerState actor, PlayerCommand command)
    {
        if (ChestWithinReach(actor, command.Cell) is not { } contents)
        {
            return;
        }

        List<ItemStack?> source = command.Kind == CommandKind.ChestTake ? contents : actor.Inventory;
        List<ItemStack?> destination = command.Kind == CommandKind.ChestTake ? actor.Inventory : contents;

        // A golem's basket has fewer slots than a pack, and a sorting chest, a vault or the cellar more.
        if (command.Number < 0 || command.Number >= source.Count || source[command.Number] is not { } stack)
        {
            return;
        }

        if (command.Kind != CommandKind.ChestTake && context.State.Maps[actor.Map].ObjectAt(command.Cell) is { } marked && !marked.Admits(context.Catalog, stack.Item))
        {
            context.Refuse(actor, "It does not take that.");
            return;
        }

        if (!destination.Add(context.Catalog.Items[stack.Item], stack.Count))
        {
            context.Refuse(actor, command.Kind == CommandKind.ChestTake ? "Your pack is full." : "There is no room in there.");
            return;
        }

        source[command.Number] = null;
        context.Touch(context.State.Maps[actor.Map], command.Cell);
    }
}
