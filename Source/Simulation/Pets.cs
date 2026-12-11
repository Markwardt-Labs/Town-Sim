namespace Markwardt.TownSim;

/// <summary>The dog and the cat: taking them in, petting them, and what they do about the place.</summary>
internal interface IPets
{
    /// <summary>Gets what each kind of pet costs to take in.</summary>
    IReadOnlyDictionary<string, int> Prices { get; }

    /// <summary>Takes in a dog or a cat from the kennel keeper.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who takes it in.</param>
    /// <param name="kind">"dog" or "cat".</param>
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
internal sealed class Pets(IMovement movement, ICombat combat, IMapGenerator generator) : IPets
{
    private readonly float pace = 5.5f;

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Prices { get; } = new Dictionary<string, int> { ["dog"] = 1500, ["cat"] = 1000 };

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
        PetState adopted = new() { Id = context.State.World.NextId++, Kind = kind, Name = kind == "dog" ? "Bracken" : "Soot" };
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

                continue;
            }

            PlayerState leader = context.State.Players[pet.Follows];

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
            else if (Distance(pet.X, pet.Y, leader.X + Heel(pet), leader.Y) > 0.15f)
            {
                Walk(map, pet, leader.X + Heel(pet), leader.Y, seconds);
            }
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (PetState pet in context.State.Pets)
        {
            pet.Petted = false;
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
                string[] finds = pet.Kind == "dog" ? ["geode", "ancient_coin", "bone", "clay_idol", "wild_mushroom"] : ["sardine", "carp", "perch", "shell", "mint_herb"];
                string find = finds[context.Random.Next(finds.Length)];
                Cell door = context.State.Maps["settlement"].Places["home"];
                context.Drop(find, 1, "settlement", door.X + (pet.Kind == "dog" ? -0.5f : 1.5f), door.Y + 0.7f);
                context.Toast(null, $"{pet.Name} left {context.Catalog.Items[find].Name.ToLowerInvariant()} on the doorstep.");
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

    // The dog keeps to the left of whoever it follows and the cat to the right, so neither hides the other.
    private float Heel(PetState pet)
        => pet.Kind == "dog" ? -1.2f : 1.2f;

    // Set down on the leader's own spot, which is sure to be open ground, to walk out to its side from there.
    private void Join(PetState pet, PlayerState leader)
    {
        pet.Map = leader.Map;
        pet.X = leader.X;
        pet.Y = leader.Y;
    }

    // Each waits at its own side of the front door.
    private void Home(ISimContext context, PetState pet)
    {
        Cell door = generator.DoorOf("player");
        pet.Map = "settlement";
        pet.X = door.X + (pet.Kind == "dog" ? -0.5f : 1.5f);
        pet.Y = door.Y + 1.6f;
        pet.Moving = false;
    }
}
