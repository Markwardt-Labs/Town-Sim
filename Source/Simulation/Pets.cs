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

    /// <summary>Walks the pets about.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Settles the pets for a new day, which may bring a present from one.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Pets(IMovement movement, ICombat combat, IMapGenerator generator, ISocial social, ICatalog catalog) : IPets
{
    private readonly float pace = 5.5f;

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Prices { get; } = catalog.Pets.ToDictionary(pet => pet.Kind, pet => pet.Price);

    /// <inheritdoc />
    public void Adopt(ISimContext context, PlayerState player, string kind)
    {
        if (!context.State.Villagers["wren"].Arrived || !Prices.TryGetValue(kind, out int price))
        {
            return;
        }

        if (context.State.Pets.Any(pet => pet.Kind == kind))
        {
            context.Toast(player.Id, $"You already have a {kind}.");
            return;
        }

        if (context.State.World.Money < price)
        {
            context.Toast(player.Id, "Not enough money.");
            return;
        }

        context.State.World.Money -= price;
        PetState adopted = new() { Id = context.State.World.NextId++, Kind = kind, Name = Info(kind).Name };
        Home(context, adopted);
        context.State.Pets.Add(adopted);
        context.Announce($"{adopted.Name} the {kind} has come to live on the farm.");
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

        if (!pet.Petted)
        {
            pet.Petted = true;
            pet.Affection = Math.Min(200, pet.Affection + 10);
            context.State.World.Count("pet_days");
            context.Effect("heart", pet.Map, pet.X, pet.Y - 1);
            context.Sound("pick", pet.Map, pet.X, pet.Y);
        }
        else if (pet.Follows == player.Id)
        {
            pet.Follows = null;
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
    public void Update(ISimContext context, float seconds)
    {
        foreach (PetState pet in context.State.Pets)
        {
            pet.Bite = MathF.Max(0, pet.Bite - seconds);
            pet.Moving = false;

            if (pet.Follows is { } id && (!context.State.Players.TryGetValue(id, out PlayerState? owner) || !owner.Connected))
            {
                pet.Follows = null;
                Home(context, pet);
            }

            if (pet.Follows is null)
            {
                // A pet left behind somewhere finds its own way home.
                if (pet.Map != "settlement")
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

            // No pet goes diving: it waits on the pier.
            if (leader.Map == "reef")
            {
                Cell pier = context.State.Maps["isle"].Places["pier"];
                (pet.Map, pet.X, pet.Y) = ("isle", pier.X + 1.5f, pier.Y + 1.6f);
                continue;
            }

            if (pet.Map != leader.Map || Distance(pet.X, pet.Y, leader.X, leader.Y) > 8)
            {
                Join(pet, leader);
            }

            if (!context.State.Maps.TryGetValue(pet.Map, out MapState? map))
            {
                continue;
            }

            // A fond dog goes for whatever comes near.
            EnemyState? quarry = pet.Kind == "dog" && pet.Affection >= 60
                ? context.State.Enemies
                    .Where(enemy => enemy.Map == pet.Map && Distance(enemy.X, enemy.Y, leader.X, leader.Y) < 4)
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

                if (Distance(pet.X, pet.Y, leader.X + info.HeelX, leader.Y + info.HeelY) > 0.15f)
                {
                    Walk(map, pet, leader.X + info.HeelX, leader.Y + info.HeelY, seconds);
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
        foreach (PetState pet in context.State.Pets)
        {
            pet.Petted = false;
            pet.Found = 0;
            pet.Sniffed = 0;
            pet.Greeted.Clear();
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
                Cell door = context.State.Maps["settlement"].Places["home"];
                context.Drop(find, 1, "settlement", door.X + info.PorchX, door.Y + 0.7f);
                context.Toast(null, $"{pet.Name} left {context.Catalog.Items[find].Name.ToLowerInvariant()} on the doorstep.");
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
        MapState map = context.State.Maps["settlement"];
        Cell door = generator.DoorOf("player");
        string haunt = info.Haunts[(int)phase];
        (float x, float y) = haunt != "home" && map.Places.TryGetValue(haunt, out Cell spot) ? Open(map, spot.X + 0.5f + info.PorchX, spot.Y + 0.6f) : (door.X + info.PorchX, door.Y + info.PorchY);

        // One that cannot get through stops trying, and nobody is shown a pet walking when no one is there to see.
        if (Distance(pet.X, pet.Y, x, y) < 0.3f || pet.Stalled > 20)
        {
            return;
        }

        if (!context.Active.Any(player => player.Map == "settlement"))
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

    private PetInfo Info(string kind)
        => catalog.Pets.First(pet => pet.Kind == kind);

    // Out walking under the sky, a fond rabbit turns up something wild a few times a day.
    private void Sniff(ISimContext context, MapState map, PetState pet, PlayerState leader, float seconds)
    {
        if (!leader.Moving || map.IsIndoors || map.Id.IsUnderground || pet.Found >= 3)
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
                villager.Bubble = $"Hello to you too, {pet.Name}!";
                villager.BubbleSeconds = 4;
                context.Effect("heart", villager.Map, villager.X, villager.Y - 1.4f);
                context.Sound("pick", pet.Map, pet.X, pet.Y);
            }
        }
    }

    private float Distance(float x, float y, float otherX, float otherY)
        => MathF.Sqrt(((x - otherX) * (x - otherX)) + ((y - otherY) * (y - otherY)));

    private void Walk(MapState map, PetState pet, float x, float y, float seconds)
    {
        float dx = x - pet.X;
        float dy = y - pet.Y;
        float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));
        float step = MathF.Min(length, pace * seconds);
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
        pet.Map = "settlement";
        pet.X = door.X + info.PorchX;
        pet.Y = door.Y + info.PorchY;
        pet.Moving = false;
    }
}
