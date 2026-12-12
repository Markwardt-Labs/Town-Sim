namespace Markwardt.TownSim;

/// <summary>The farm animals: buying them, caring for them and what they give.</summary>
internal interface IRanch
{
    /// <summary>Gets how many animals one building holds.</summary>
    int Room { get; }

    /// <summary>Buys an animal from the rancher.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The buyer.</param>
    /// <param name="kind">The kind of animal.</param>
    void Buy(ISimContext context, PlayerState player, string kind);

    /// <summary>Collects from or pets the animal at a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    /// <returns>False when no animal stands there.</returns>
    bool Tend(ISimContext context, PlayerState player, Cell target);

    /// <summary>Puts the held hay in the store of a coop or barn, or says how much is in it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="building">The coop or barn.</param>
    void Store(ISimContext context, PlayerState player, string building);

    /// <summary>Feeds the animals at the start of a day and readies what they give.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Lets the animals wander their yard.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Ranch(IMovement movement, ISkills skills, ILibrary library) : IRanch
{
    /// <inheritdoc />
    public int Room => 6;

    /// <inheritdoc />
    public void Buy(ISimContext context, PlayerState player, string kind)
    {
        if (!context.State.Villagers["hazel"].Arrived || !context.Catalog.Animals.TryGetValue(kind, out AnimalInfo? info))
        {
            return;
        }

        if (!context.State.World.Projects.Contains(info.Home))
        {
            context.Toast(player.Id, $"{info.Name.ToLowerInvariant().OpeningWithArticle} needs a {info.Home} to live in.");
            return;
        }

        if (context.State.Animals.Count(animal => context.Catalog.Animals[animal.Kind].Home == info.Home) >= Room)
        {
            context.Toast(player.Id, $"The {info.Home} is full.");
            return;
        }

        if (context.State.World.Money < info.Price)
        {
            context.Toast(player.Id, "Not enough money.");
            return;
        }

        context.State.World.Money -= info.Price;
        string[] names = ["Clover", "Biscuit", "Maple", "Daisy", "Nutmeg", "Button", "Pudding", "Marble", "Poppy", "Toffee", "Mabel", "Bramble", "Olive", "Crumpet"];
        string name = names.FirstOrDefault(free => context.State.Animals.All(animal => animal.Name != free)) ?? "Pip";
        AnimalState bought = new() { Id = context.State.World.NextId++, Kind = kind, Name = name };
        Settle(context, bought);
        context.State.Animals.Add(bought);
        context.Announce($"{name} the {info.Name.ToLowerInvariant()} has joined the farm.");
        context.Sound(info.Call, "settlement", bought.X, bought.Y);
    }

    /// <inheritdoc />
    public bool Tend(ISimContext context, PlayerState player, Cell target)
    {
        // The door is the door, however close an animal is standing to it.
        if (player.Map != "settlement" || context.State.Maps["settlement"].Buildings.Any(building => building.Id is "coop" or "barn" && building.Door == target))
        {
            return false;
        }

        AnimalState? animal = context.State.Animals
            .Where(animal => MathF.Abs(animal.X - target.X - 0.5f) < 0.9f && MathF.Abs(animal.Y - target.Y - 0.6f) < 1f
                && MathF.Abs(animal.X - player.X) < 2.2f && MathF.Abs(animal.Y - player.Y) < 2.2f)
            .OrderBy(animal => MathF.Abs(animal.X - target.X - 0.5f) + MathF.Abs(animal.Y - target.Y - 0.6f))
            .FirstOrDefault();

        if (animal is null)
        {
            return false;
        }

        AnimalInfo info = context.Catalog.Animals[animal.Kind];

        if (animal.Ready)
        {
            // A fond animal gives its finer goods half the time.
            string product = info.FineProduct is { } fine && animal.Affection >= 100 && context.Random.Next(2) == 0 ? fine : info.Product;

            if (!player.Inventory.HasRoom(context.Catalog.Items[product]))
            {
                context.Toast(player.Id, "Your pack is full.");
                return true;
            }

            animal.Ready = false;
            int count = (player.Perks.Contains("rancher") && context.Random.Next(4) == 0) || (context.State.World.Books.Contains("keeper") && context.Random.Next(10) == 0) ? 2 : 1;
            library.Seek(context, player, "keeper");
            context.Give(player, product, count);
            player.Do(PlayerAct.Gathering, 0.5f);
            context.State.World.Count("animal_goods", count);
            skills.Practice(context, player, SkillKind.Farming, 5);
            context.Toast(player.Id, $"{animal.Name} gave you: {context.Catalog.Items[product].Name.ToLowerInvariant()}.");
            context.Sound("pick", player.Map, animal.X, animal.Y);
        }
        else if (!animal.Petted)
        {
            animal.Petted = true;
            animal.Affection = Math.Min(200, animal.Affection + 10);
            context.Effect("heart", player.Map, animal.X, animal.Y - 1);
            context.Sound(info.Call, player.Map, animal.X, animal.Y);
        }
        else
        {
            context.Toast(player.Id, $"{animal.Name} is content.");
        }

        return true;
    }

    /// <inheritdoc />
    public void Store(ISimContext context, PlayerState player, string building)
    {
        if (player.Held == "hay" && player.Inventory[player.Selected] is { } stack)
        {
            context.State.World.Count("hay", stack.Count);
            player.Inventory[player.Selected] = null;
            context.Sound("pick", player.Map, player.X, player.Y);
        }

        context.Toast(player.Id, $"The {building} holds {context.State.World.Total("hay")} hay for rainy days.");
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        bool graze = world.Weather == Weather.Sunny && world.Season != Season.Winter;
        int hungry = 0;
        bool petted = context.State.Maps.Values.Any(map => map.Objects.Values.Any(placed => placed.Item == "auto_petter"));

        foreach (AnimalState animal in context.State.Animals)
        {
            animal.Fed = graze || world.Total("hay") > 0;

            if (!graze && animal.Fed)
            {
                world.Count("hay", -1);
            }

            if (!animal.Fed)
            {
                hungry++;
            }
            else if (!animal.Ready && (graze || !context.Catalog.Animals[animal.Kind].Roots) && ++animal.Days >= context.Catalog.Animals[animal.Kind].Days)
            {
                animal.Ready = true;
                animal.Days = 0;
            }

            // The contraption keeps them content, though it is no match for a farmer's hand.
            if (petted && animal.Fed)
            {
                animal.Affection = Math.Min(200, animal.Affection + 4);
            }

            animal.Petted = false;
            Settle(context, animal);
        }

        if (hungry > 0)
        {
            context.Toast(null, $"{hungry} of your animals {(hungry == 1 ? "is waiting for hay. It carries" : "are waiting for hay. They carry")} on once there is some in the coop or barn.");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        if (context.State.Animals.Count == 0)
        {
            return;
        }

        MapState map = context.State.Maps["settlement"];
        bool resting = context.State.Phase == DayPhase.Evening || context.State.World.Weather != Weather.Sunny;

        foreach (AnimalState animal in context.State.Animals)
        {
            animal.Moving = false;

            if (resting)
            {
                continue;
            }

            animal.StrollSeconds -= seconds;

            if (animal.StrollSeconds <= 0)
            {
                animal.StrollSeconds = 1 + (context.Random.NextSingle() * 3);
                bool pause = context.Random.Next(2) == 0;
                animal.DriftX = pause ? 0 : context.Random.Next(-1, 2) * 0.6f;
                animal.DriftY = pause ? 0 : context.Random.Next(-1, 2) * 0.6f;
            }

            if (animal.DriftX == 0 && animal.DriftY == 0)
            {
                continue;
            }

            (float x, float y) = movement.Move(map, animal.X, animal.Y, animal.DriftX * seconds, animal.DriftY * seconds);
            x = Math.Clamp(x, 50.4f, 62.6f);
            y = Math.Clamp(y, 42.4f, 45.2f);
            animal.Moving = x != animal.X || y != animal.Y;
            animal.FacingLeft = animal.DriftX == 0 ? animal.FacingLeft : animal.DriftX < 0;
            (animal.X, animal.Y) = (x, y);
        }
    }

    // Somewhere free in the yard below the coop and barn.
    private void Settle(ISimContext context, AnimalState animal)
    {
        MapState map = context.State.Maps["settlement"];
        List<Cell> free = [.. from y in Enumerable.Range(42, 3) from x in Enumerable.Range(50, 13) let cell = new Cell(x, y) where !map.IsBlocked(cell) select cell];
        Cell spot = free.Count > 0 ? free[context.Random.Next(free.Count)] : map.Places["ranch"];
        animal.X = spot.X + 0.5f;
        animal.Y = spot.Y + 0.6f;
        animal.Moving = false;
        animal.StrollSeconds = 0;
    }
}
