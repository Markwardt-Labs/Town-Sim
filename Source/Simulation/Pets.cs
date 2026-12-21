namespace Markwardt.TownSim;

/// <summary>The pets: taking them in, petting them, and what they do about the place.</summary>
internal interface IPets
{
    /// <summary>Gets what each kind of pet costs to take in.</summary>
    IReadOnlyDictionary<string, int> Prices { get; }

    /// <summary>Takes in a pet from the kennel keeper.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who takes it in.</param>
    /// <param name="kind">The kind, as the catalog names it.</param>
    void Adopt(ISimContext context, PlayerState player, string kind);

    /// <summary>Pets the animal on a tile, or on a second visit tells it to come along or stay home.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    /// <returns>Whether a pet was there.</returns>
    bool Tend(ISimContext context, PlayerState player, Cell target);

    /// <summary>Gives a pet a new name, or does nothing when the identifier is of none.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who names it.</param>
    /// <param name="id">Which pet.</param>
    /// <param name="name">The name, already made safe to show, or nothing for the next suggestion.</param>
    void Christen(ISimContext context, PlayerState player, int id, string name);

    /// <summary>Throws a ball the way a player faces, for a dog nearby to bring back.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who throws.</param>
    /// <param name="map">Where they stand.</param>
    void Throw(ISimContext context, PlayerState player, MapState map);

    /// <summary>Has the pets close by take notice of a gesture: a very fond one does a trick, and the first of a day makes it a little fonder.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who made the gesture.</param>
    /// <param name="gesture">Which gesture, from 0, in the order of <see cref="PetTrick"/> after none.</param>
    void Answer(ISimContext context, PlayerState player, int gesture);

    /// <summary>Walks the pets about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Settles the pets for a new day, which may bring a present from one.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Pets(IMovement movement, ICombat combat, IMapGenerator generator, ISocial social, ICatalog catalog, ISettlement settlement) : IPets
{
    private readonly float pace = 5.5f;

    // How fond a pet must be to do a trick, how close its farmer must stand, and the seconds a trick lasts.
    private readonly int fond = 60;
    private readonly float earshot = 3;
    private readonly float show = 2.4f;

    // How many tiles a ball carries, and the seconds it is in the air before a dog can have it.
    private readonly int cast = 5;
    private readonly float aloft = 0.7f;

    private readonly string[] names = ["Bracken", "Soot", "Thistle", "Mango", "Pebble", "Conker", "Scout", "Moss", "Pickle", "Ziggy", "Noodle", "Tansy", "Rusty", "Bean", "Domino", "Sprout"];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Prices { get; } = catalog.Pets.Where(pet => pet.Builder is null).ToDictionary(pet => pet.Kind, pet => pet.Price);

    /// <inheritdoc />
    public void Adopt(ISimContext context, PlayerState player, string kind)
    {
        if (catalog.Pets.FirstOrDefault(pet => pet.Kind == kind) is not { } wanted || !context.State.Villagers[wanted.Builder ?? "wren"].Arrived
            || (wanted.Builder is not null && !context.State.World.Projects.Contains("workshop")))
        {
            return;
        }

        if (context.State.Pets.Any(pet => pet.Kind == kind))
        {
            context.Toast(player.Id, $"You already have a {wanted.Species}.");
            return;
        }

        if (!settlement.Pay(context, player, wanted.Materials ?? new Dictionary<string, int>(), wanted.Price))
        {
            context.Toast(player.Id, wanted.Materials is null ? "Not enough money." : "Not enough money or materials.");
            return;
        }

        PetState adopted = new() { Id = context.State.World.NextId++, Kind = kind, Name = Info(kind).Name };
        Home(context, adopted);
        context.State.Pets.Add(adopted);
        context.Announce($"{adopted.Name} the {wanted.Species} has come to live on the farm.");
    }

    /// <inheritdoc />
    public bool Tend(ISimContext context, PlayerState player, Cell target)
    {
        PetState? pet = context.State.Pets.FirstOrDefault(pet => pet.Map == player.Map
            && MathF.Abs(pet.X - target.X - 0.5f) < 0.9f && MathF.Abs(pet.Y - target.Y - 0.6f) < 1f
            && MathF.Abs(pet.X - player.X) < 2.2f && MathF.Abs(pet.Y - player.Y) < 2.2f);

        if (pet is null)
        {
            return false;
        }

        if (!pet.Treated && player.Held is { } food && Info(pet.Kind).Treats.Contains(food))
        {
            pet.Treated = true;
            pet.Munching = 2.5f;
            pet.Affection = Math.Min(200, pet.Affection + 15);
            context.Feed(player, pet.Map, pet.X, pet.Y);
            context.Sound("pick", pet.Map, pet.X, pet.Y);
        }
        else if (!pet.Petted)
        {
            pet.Petted = true;
            pet.Affection = Math.Min(200, pet.Affection + 10);
            context.State.World.Count("pet_days");
            context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
            bool clockwork = Info(pet.Kind).Builder is not null;
            context.Sound(clockwork ? "ratchet" : "pick", pet.Map, pet.X, pet.Y);

            string? bark = context.Bark(player, pet);

            if (clockwork)
            {
                context.Toast(player.Id, $"You wind {pet.Name} up for the day.");
            }

            if (bark is not null)
            {
                context.Toast(player.Id, bark);
            }
        }
        else if (pet.Follows == player.Id)
        {
            pet.Follows = null;
            (pet.Fetching, pet.Carrying) = (null, false);
            context.Toast(player.Id, $"{pet.Name} runs off home.");
            Home(context, pet);
        }
        else
        {
            pet.Follows = player.Id;
            context.Toast(player.Id, $"{pet.Name} is following you.");
        }

        return true;
    }

    /// <inheritdoc />
    public void Christen(ISimContext context, PlayerState player, int id, string name)
    {
        if (context.State.Pets.FirstOrDefault(other => other.Id == id) is not { } pet)
        {
            return;
        }

        int at = Array.IndexOf(names, pet.Name);
        string[] following = [.. Enumerable.Range(1, names.Length).Select(step => names[(at + step) % names.Length])];
        string chosen = name.Length > 0 ? name : following.FirstOrDefault(free => context.State.Pets.All(other => other.Name != free)) ?? following[0];

        if (chosen == pet.Name)
        {
            return;
        }

        pet.Name = chosen;
        context.Toast(player.Id, $"The {Info(pet.Kind).Species} answers to {chosen} now.");
        context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
        context.Sound("pick", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Throw(ISimContext context, PlayerState player, MapState map)
    {
        // There is only the one ball, so it has to come back before it can be thrown again.
        if (context.State.Pets.Any(pet => pet.Fetching == player.Id))
        {
            return;
        }

        PetState? dog = context.State.Pets.FirstOrDefault(pet => pet.Kind == "dog" && pet.Map == map.Id && pet.Fetching is null && Distance(pet.X, pet.Y, player.X, player.Y) < 9);

        if (dog is null)
        {
            context.Toast(player.Id, "There is no dog about to fetch it.");
            return;
        }

        (int x, int y) = player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };
        Cell from = map.Underfoot(player.X, player.Y);
        int reach = 0;

        while (reach < cast && Clear(map, new Cell(from.X + (x * (reach + 1)), from.Y + (y * (reach + 1)))))
        {
            reach++;
        }

        if (reach == 0)
        {
            context.Toast(player.Id, "There is no room to throw it that way.");
            return;
        }

        player.Do(PlayerAct.Using, 0.4f);
        context.Sound("swing", map.Id, player.X, player.Y);
        (dog.Fetching, dog.Carrying, dog.Chased) = (player.Id, false, 0);
        (dog.BallX, dog.BallY) = (from.X + (x * reach) + 0.5f, from.Y + (y * reach) + 0.6f);
        context.Effect("toss", map.Id, from.X + 0.5f, from.Y + 0.6f, (reach * 4) + (int)player.Facing);
    }

    /// <inheritdoc />
    public void Answer(ISimContext context, PlayerState player, int gesture)
    {
        foreach (PetState pet in context.State.Pets.Where(pet => pet.Map == player.Map && pet.Fetching is null && pet.Munching <= 0 && Distance(pet.X, pet.Y, player.X, player.Y) <= earshot))
        {
            pet.FacingLeft = player.X < pet.X;

            if (pet.Affection < fond)
            {
                continue;
            }

            (pet.Trick, pet.Performing) = ((PetTrick)(gesture + 1), show);

            if (!pet.Showed)
            {
                pet.Showed = true;
                pet.Affection = Math.Min(200, pet.Affection + 3);
                context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
            }
            else if (pet.Trick == PetTrick.Love)
            {
                context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
            }
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (PetState pet in context.State.Pets)
        {
            pet.Bite = MathF.Max(0, pet.Bite - seconds);
            pet.Moving = false;

            // Nothing calls it away from a mouthful.
            if (pet.Munching > 0)
            {
                pet.Munching = MathF.Max(0, pet.Munching - seconds);
                continue;
            }

            if (pet.Performing > 0)
            {
                pet.Performing = MathF.Max(0, pet.Performing - seconds);
                pet.Trick = pet.Performing > 0 ? pet.Trick : PetTrick.None;
                continue;
            }

            if (pet.Follows is { } id && (!context.State.Players.TryGetValue(id, out PlayerState? owner) || !owner.Connected))
            {
                pet.Follows = null;
                Home(context, pet);
            }

            if (pet.Fetching is not null)
            {
                Fetch(context, pet, seconds);
                continue;
            }

            if (pet.Follows is null)
            {
                // A pet left behind somewhere finds its own way home.
                if (context.State.AreaOf(pet) != "settlement")
                {
                    Home(context, pet);
                }
                else
                {
                    Roam(context, pet, seconds);
                }

                continue;
            }

            PlayerState leader = context.State.Players[pet.Follows];

            // No pet goes diving or into the ring: it waits on the pier or at the gate.
            if (leader.Map == "reef")
            {
                MapState isles = context.State.MapOf("isle")!;
                Cell pier = isles.PlaceOf("isle", "pier");
                (pet.Map, pet.X, pet.Y) = (isles.Id, pier.X + 1.5f, pier.Y + 1.6f);
                continue;
            }

            if (leader.Map == "arena")
            {
                MapState outdoors = context.State.MapOf("forest")!;
                Cell gate = outdoors.ArenaGate;
                (pet.Map, pet.X, pet.Y, pet.Moving) = (outdoors.Id, gate.X + 0.5f, gate.Y + 0.6f, false);
                continue;
            }

            if (!context.State.Maps.TryGetValue(leader.Map, out MapState? map))
            {
                continue;
            }

            // No pet swims after a boat or takes to the air: while their farmer is out on the water or aloft they make for the nearest open ground.
            (float atX, float atY) = leader.Afloat || leader.Flying ? movement.Move(map, leader.X, leader.Y, 0, 0) : (leader.X, leader.Y);

            if (pet.Map != leader.Map || Distance(pet.X, pet.Y, atX, atY) > 8)
            {
                (pet.Map, pet.X, pet.Y) = (leader.Map, atX, atY);
            }

            // A fond dog goes for whatever comes near.
            EnemyState? quarry = pet.Kind == "dog" && pet.Affection >= 60
                ? context.State.Enemies
                    .Where(enemy => enemy.Map == pet.Map && !enemy.Disguised && Distance(enemy.X, enemy.Y, leader.X, leader.Y) < 4)
                    .MinBy(enemy => Distance(enemy.X, enemy.Y, pet.X, pet.Y))
                : null;

            if (quarry is not null)
            {
                if (Distance(quarry.X, quarry.Y, pet.X, pet.Y) >= 0.9f)
                {
                    Walk(map, pet, quarry.X, quarry.Y, seconds);
                }
                else if (pet.Bite <= 0)
                {
                    pet.Bite = 1.2f;
                    combat.Wound(context, leader, quarry, 8 + (pet.Affection / 20));
                }
            }
            else
            {
                PetInfo info = Info(pet.Kind);
                (float heelX, float heelY) = leader.Afloat ? (atX, atY) : (atX + info.HeelX, atY + info.HeelY);

                if (Distance(pet.X, pet.Y, heelX, heelY) > 0.15f)
                {
                    Walk(map, pet, heelX, heelY, seconds, leader.Hurry);
                }
            }

            if (pet.Affection >= 60 && pet.Kind == "rabbit")
            {
                Sniff(context, map, pet, leader, seconds);
            }
            else if (pet.Affection >= 60 && pet.Kind == "parrot")
            {
                Greet(context, pet, leader);
            }
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        string[] furniture = ["pet_bed", "pet_bowl", "scratching_post", "cat_tree", "dog_house", "bird_perch", "hedgehog_burrow", "turtle_pond", "pet_gate"];
        int restful = furniture.Count(piece => context.State.Maps.Values.Any(map => map.Objects.Values.Any(placed => placed.Item == piece))) + (context.State.World.Rooms.GetValueOrDefault("nursery") * 2);

        foreach (PetState pet in context.State.Pets)
        {
            (pet.Petted, pet.Treated, pet.Munching) = (false, false, 0);
            (pet.Trick, pet.Performing, pet.Showed) = (PetTrick.None, 0, false);
            pet.Fetched = false;
            (pet.Fetching, pet.Carrying) = (null, false);
            pet.Found = 0;
            pet.Sniffed = 0;
            pet.Greeted.Clear();
            pet.Affection = Math.Min(200, pet.Affection + restful);
            PlayerState? leader = pet.Follows is { } id ? context.State.Players.GetValueOrDefault(id) : null;

            if (leader is { Connected: true })
            {
                Join(pet, leader);
            }
            else
            {
                pet.Follows = null;
                Home(context, pet);
            }

            // Now and then a fond one leaves something on the doorstep.
            if (pet.Affection >= 60 && context.Random.Next(4) == 0)
            {
                PetInfo info = Info(pet.Kind);
                string find = info.Presents[context.Random.Next(info.Presents.Count)];
                MapState outdoors = context.State.MapOf("settlement")!;
                Cell door = outdoors.PlaceOf("settlement", "home");
                context.Drop(find, 1, outdoors.Id, door.X + info.PorchX, door.Y + 0.7f);
                context.Toast(null, $"{pet.Name} left something on the doorstep: {context.Catalog.Items[find].Name.ToLowerInvariant()}.");
            }
        }
    }

    // A pet at home spends the morning on the porch and the afternoon out and about where it likes best, then comes back for the evening.
    private void Roam(ISimContext context, PetState pet, float seconds)
    {
        DayPhase phase = context.State.Phase;

        if (pet.Settled != phase)
        {
            (pet.Settled, pet.Stalled) = (phase, 0);
        }

        PetInfo info = Info(pet.Kind);
        MapState map = context.State.MapOf("settlement")!;
        Cell door = generator.DoorOf("player");
        string haunt = info.Haunts[(int)phase];
        (float x, float y) = haunt != "home" && map.TryPlace("settlement", haunt, out Cell spot) ? Open(map, spot.X + 0.5f + info.PorchX, spot.Y + 0.6f) : (door.X + info.PorchX, door.Y + info.PorchY);

        // One that cannot get through stops trying, and nobody is shown a pet walking when no one is there to see.
        if (Distance(pet.X, pet.Y, x, y) < 0.3f || pet.Stalled > 20)
        {
            return;
        }

        if (!context.Live.Contains("settlement"))
        {
            (pet.X, pet.Y) = (x, y);
            return;
        }

        pet.Stalled += seconds;
        Walk(map, pet, x, y, seconds);
    }

    private (float X, float Y) Open(MapState map, float x, float y)
    {
        Cell cell = map.OpenNear(new Cell((int)x, (int)y));
        return cell == new Cell((int)x, (int)y) ? (x, y) : (cell.X + 0.5f, cell.Y + 0.6f);
    }

    private bool Clear(MapState map, Cell cell)
        => map.Contains(cell) && !map.IsBlocked(cell);

    // The dog runs out to where the ball lands and brings it back to whoever threw it.
    private void Fetch(ISimContext context, PetState pet, float seconds)
    {
        // One that cannot get through, or whose friend has gone elsewhere, gives the game up.
        if (pet.Fetching is not { } id || !context.State.Players.TryGetValue(id, out PlayerState? thrower) || !thrower.Connected
            || thrower.Map != pet.Map || !context.State.Maps.TryGetValue(pet.Map, out MapState? map) || pet.Chased > 8)
        {
            (pet.Fetching, pet.Carrying) = (null, false);
            return;
        }

        pet.Chased += seconds;

        if (!pet.Carrying)
        {
            if (Distance(pet.X, pet.Y, pet.BallX, pet.BallY) > 0.4f)
            {
                // It watches the throw before it is off.
                if (pet.Chased > 0.25f)
                {
                    Walk(map, pet, pet.BallX, pet.BallY, seconds);
                }
            }
            else if (pet.Chased >= aloft)
            {
                pet.Carrying = true;
            }

            return;
        }

        if (Distance(pet.X, pet.Y, thrower.X, thrower.Y) > 1)
        {
            Walk(map, pet, thrower.X, thrower.Y, seconds);
            return;
        }

        (pet.Fetching, pet.Carrying, pet.Stalled) = (null, false, 0);
        context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
        context.Sound("pick", pet.Map, pet.X, pet.Y);

        if (!pet.Fetched)
        {
            pet.Fetched = true;
            pet.Affection = Math.Min(200, pet.Affection + 5);
        }
    }

    private PetInfo Info(string kind)
        => catalog.Pets.First(pet => pet.Kind == kind);

    // Out walking under the sky, a fond rabbit turns up something wild a few times a day.
    private void Sniff(ISimContext context, MapState map, PetState pet, PlayerState leader, float seconds)
    {
        if (!leader.Moving || leader.Afloat || map.IsIndoors || map.Id.IsUnderground || pet.Found >= 3)
        {
            return;
        }

        pet.Sniffed += seconds;

        if (pet.Sniffed < 20)
        {
            return;
        }

        pet.Sniffed = 0;
        pet.Found++;
        string[] finds = context.State.World.Season switch
        {
            Season.Spring => ["daffodil", "mint_herb", "wild_mushroom"],
            Season.Summer => ["blackberry", "mint_herb", "shell"],
            Season.Fall => ["wild_mushroom", "blackberry", "hazelnut"],
            _ => ["snow_flower", "glowcap", "holly"],
        };
        string find = finds[context.Random.Next(finds.Length)];
        context.Drop(find, 1, pet.Map, pet.X, pet.Y);
        context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
        context.Toast(leader.Id, $"{pet.Name} nosed out {context.Catalog.Items[find].Name.ToLowerInvariant()}.");
    }

    // A fond parrot says hello to each neighbor once a day, for whoever it rides with.
    private void Greet(ISimContext context, PetState pet, PlayerState leader)
    {
        foreach (VillagerState villager in context.State.Villagers.Values)
        {
            if (villager.Arrived && villager.Map == pet.Map && Distance(villager.X, villager.Y, leader.X, leader.Y) < 2.5f && pet.Greeted.Add(villager.Id))
            {
                social.Befriend(leader, villager.Id, 20);
                villager.Say($"Hello to you too, {pet.Name}!");
                context.Effect("heart", villager.Map, villager.X, villager.Y - 1.4f);
                context.Sound("pick", pet.Map, pet.X, pet.Y);
            }
        }
    }

    private float Distance(float x, float y, float otherX, float otherY)
        => MathF.Sqrt(((x - otherX) * (x - otherX)) + ((y - otherY) * (y - otherY)));

    private void Walk(MapState map, PetState pet, float x, float y, float seconds, float hurry = 0)
    {
        float dx = x - pet.X;
        float dy = y - pet.Y;
        float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));
        float step = MathF.Min(length, (pace + hurry) * seconds);
        (float nextX, float nextY) = movement.Move(map, pet.X, pet.Y, dx / length * step, dy / length * step);
        pet.Moving = nextX != pet.X || nextY != pet.Y;
        pet.FacingLeft = MathF.Abs(dx) > 0.1f ? dx < 0 : pet.FacingLeft;
        pet.X = nextX;
        pet.Y = nextY;
    }

    // Set down on the leader's own spot, which is sure to be open ground, to walk out to its side from there.
    private void Join(PetState pet, PlayerState leader)
    {
        pet.Map = leader.Map;
        pet.X = leader.X;
        pet.Y = leader.Y;
    }

    // Each waits at its own spot by the front door, so none hides another.
    private void Home(ISimContext context, PetState pet)
    {
        Cell door = generator.DoorOf("player");
        PetInfo info = Info(pet.Kind);
        pet.Map = "overworld";
        pet.X = door.X + info.PorchX;
        pet.Y = door.Y + info.PorchY;
        pet.Moving = false;
    }
}
