namespace Markwardt.TownSim;

/// <summary>What is made of the Aurel's ruins: their old machines sketched, and built anew by the villagers as great works for the settlement and steam vehicles to drive.</summary>
internal interface IInventions
{
    /// <summary>Sketches the old machine a farmer stands before.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who sketches.</param>
    /// <param name="study">The study.</param>
    void Study(ISimContext context, PlayerState player, string study);

    /// <summary>Has a villager start on a great work or a vehicle, paid for from the purse and the packs of everyone playing.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="work">The work or vehicle.</param>
    void Commission(ISimContext context, PlayerState player, string work);

    /// <summary>Sets the course the airship flies, once there is one.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asked.</param>
    /// <param name="voyage">The course.</param>
    void Steer(ISimContext context, PlayerState player, string voyage);

    /// <summary>Finishes a work or vehicle that is due, brings the airship home and lets the tinker tell of what was found.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);
}

/// <inheritdoc />
internal sealed class Inventions(ISettlement settlement, ISocial social) : IInventions
{
    private readonly List<Cell> lamps = [new(30, 6), new(30, 10), new(34, 13), new(30, 15), new(12, 22), new(17, 22), new(45, 20), new(56, 22), new(34, 44), new(30, 40), new(6, 22), new(47, 27)];

    /// <inheritdoc />
    public void Study(ISimContext context, PlayerState player, string study)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Studies.FirstOrDefault(known => known.Id == study) is not { } info)
        {
            return;
        }

        if (!world.Studies.Add(study))
        {
            context.Toast(player.Id, $"{info.Name}. It is in the sketchbook already.");
            return;
        }

        world.Count("studies");
        player.Do(PlayerAct.Gathering, 1);
        context.Toast(player.Id, info.Note);
        context.Announce($"{player.Name} sketched {info.Name}.");
        context.Sound("paper", player.Map, player.X, player.Y);
        context.Effect("sparkle", player.Map, player.X, player.Y - 1.4f);
    }

    /// <inheritdoc />
    public void Commission(ISimContext context, PlayerState player, string work)
    {
        if (context.Catalog.Works.FirstOrDefault(known => known.Id == work) is { } info)
        {
            Start(context, player, info.Id, info.Villager, info.Mention, info.Materials, info.Gold, info.Days, info.Refusal(context.State, context.Catalog));
        }
        else if (context.Catalog.Vehicle(work) is { } vehicle)
        {
            Start(context, player, vehicle.Id, vehicle.Villager, vehicle.Mention, vehicle.Materials, vehicle.Gold, vehicle.Days, vehicle.Refusal(context.State, context.Catalog));
        }
    }

    /// <inheritdoc />
    public void Steer(ISimContext context, PlayerState player, string voyage)
    {
        WorldFacts world = context.State.World;

        if (!world.Works.Contains("airship") || world.Voyage == voyage || context.Catalog.Voyages.FirstOrDefault(known => known.Id == voyage) is not { } course)
        {
            return;
        }

        world.Voyage = course.Id;
        context.Sound("paper", player.Map, player.X, player.Y);
        context.Announce($"{player.Name} has set the Skylark's course for {course.Name}.");
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Underway.Length > 0 && world.Day >= world.UnderwayDue)
        {
            if (context.Catalog.Vehicle(world.Underway) is { } vehicle)
            {
                Deliver(context, vehicle);
            }
            else
            {
                Finish(context, context.Catalog.Works.First(known => known.Id == world.Underway));
            }
        }

        if (world.Works.Contains("airship") && world.Day - world.Total("airship_day") >= 7)
        {
            Land(context);
        }

        // The tinker hears it before anybody: something under the forest is still running.
        if (world.Total("vault_letter") == 0 && context.State.Villagers["tamsin"].Arrived && world.Cleared.Contains("log") && !world.Cleared.Contains("vaultdoor"))
        {
            world.Count("vault_letter");
            Mail(context, "tamsin", "Have you heard it? Up the north road of the forest, something under the hill is ticking. There is a brass hatch there, seized fast. Bring copper and stone and I will work it loose. I think the old makers left their things behind.", null);
        }
    }

    private void Start(ISimContext context, PlayerState player, string id, string villager, string mention, IReadOnlyDictionary<string, int> materials, int gold, int days, string? refusal)
    {
        if (refusal is not null)
        {
            context.Toast(player.Id, refusal);
            return;
        }

        if (!settlement.Pay(context, player, materials, gold))
        {
            context.Toast(player.Id, $"You need {settlement.Price(context, materials, gold)}.");
            return;
        }

        WorldFacts world = context.State.World;
        world.Underway = id;
        world.UnderwayDue = world.Day + days;
        context.Sound("build", player.Map, player.X, player.Y);
        context.Announce($"{context.Catalog.Villager(villager)!.Name} has set to work on {mention}. It will be ready in {days} {(days == 1 ? "morning" : "mornings")}.");
    }

    // A new machine is for everyone, and is what each of them on foot gets on next.
    private void Deliver(ISimContext context, VehicleInfo vehicle)
    {
        WorldFacts world = context.State.World;
        world.Underway = "";
        world.Vehicles.Add(vehicle.Id);
        world.Count("vehicles");

        foreach (PlayerState player in context.State.Players.Values)
        {
            social.Befriend(player, vehicle.Villager, 100);

            if (!player.Mounted)
            {
                player.Ride = vehicle.Id;
            }
        }

        Mail(context, vehicle.Villager, vehicle.Thanks, null);
        context.State.Villagers[vehicle.Villager].Remember($"Day {world.Day}: I finished building {vehicle.Mention} for {world.Name}.");
        context.Announce($"{char.ToUpperInvariant(vehicle.Mention[0])}{vehicle.Mention[1..]} is ready!");
    }

    private void Finish(ISimContext context, WorkInfo work)
    {
        WorldFacts world = context.State.World;
        world.Underway = "";
        world.Works.Add(work.Id);
        world.Count("great_works");
        MapState map = context.State.MapOf("settlement")!;

        switch (work.Id)
        {
            case "lamps":
                Light(context, map);
                break;
            case "drill":
                settlement.Erect(context, map, Structure(map, work, 34, 3, 3, 2));
                break;
            case "foundry":
                settlement.Erect(context, map, Structure(map, work, 42, 34, 4, 2));
                break;
            case "pump":
                settlement.Erect(context, map, Structure(map, work, 46, 35, 3, 2));
                break;
            case "boiler":
                settlement.Erect(context, map, Structure(map, work, 2, 43, 3, 2));
                break;
            case "tower":
                settlement.Erect(context, map, Structure(map, work, 42, 25, 3, 2));
                break;
            case "lift":
                settlement.Erect(context, map, Structure(map, work, 38, 3, 3, 2));
                break;
            case "harbor":
                settlement.Erect(context, map, Structure(map, work, 46, 3, 3, 2));
                break;
            case "airship":
                settlement.Erect(context, map, Structure(map, work, 59, 29, 2, 2));
                // She is home the morning she is finished, and every seventh after.
                world.Count("airship_day", world.Day - world.Total("airship_day"));
                break;
        }

        foreach (PlayerState player in context.State.Players.Values)
        {
            social.Befriend(player, work.Villager, 150);
        }

        Mail(context, work.Villager, work.Thanks, work.Id == "airship" ? "aviator_cap" : null);
        context.State.Villagers[work.Villager].Remember($"Day {world.Day}: I finished building {work.Mention} for {world.Name}, from the old makers' designs.");
        context.Sound("build", map.Id, map.PlaceOf("settlement", "plaza").X, map.PlaceOf("settlement", "plaza").Y);
        context.Announce($"{char.ToUpperInvariant(work.Mention[0])}{work.Mention[1..]}: {(work.Id == "lamps" ? "they are lit!" : "it is built!")}");

        if (context.Catalog.Works.All(known => world.Works.Contains(known.Id)))
        {
            context.Announce($"{world.Name} is a city of brass now, and heir to the Aurel.");
        }
    }

    // A lamp goes up wherever its place beside a road is still clear; nothing anyone set there is taken away.
    private void Light(ISimContext context, MapState map)
    {
        foreach (Cell lamp in lamps)
        {
            Cell cell = map.At("settlement", lamp.X, lamp.Y);

            if (map.ObjectAt(cell) is null or { Kind: ObjectKind.Weed or ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Stump or ObjectKind.Bush or ObjectKind.Sapling or ObjectKind.Forage }
                && map.BuildingAt(cell) is null && map.SoilAt(cell) is null && !context.State.IsDoorway(map, cell))
            {
                // A seed somebody sowed there is handed back.
                if (map.ObjectAt(cell)?.Sown is { } seed)
                {
                    context.Drop(seed, 1, map.Id, cell.X + 0.5f, cell.Y + 0.5f);
                }

                if (map.ObjectAt(cell) is { Kind: ObjectKind.Bush })
                {
                    context.Touch(map, map.Remove(cell));
                }

                map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Scenery, Item = "aether_lamp", Health = 1 };
                context.Touch(map, cell);
            }
        }
    }

    // The airship comes home with money from what she carried out, and whatever is to be had where she flew.
    private void Land(ISimContext context)
    {
        WorldFacts world = context.State.World;
        world.Count("airship_day", world.Day - world.Total("airship_day"));
        world.Count("flights");
        VoyageInfo course = context.Catalog.Voyages.FirstOrDefault(known => known.Id == world.Voyage) ?? context.Catalog.Voyages[0];
        int money = context.Random.Next(course.LeastGold, course.MostGold);
        world.Money += money;

        // Of seed she brings what can be sown now, where any of it can.
        string[] goods = [.. course.Cargo.Keys];
        string[] ripe = [.. goods.Where(item => context.Catalog.Crops.TryGetValue(item.Replace("_seeds", ""), out CropInfo? crop) && (world.Heated || crop.Seasons.Contains(world.Season)))];
        string[] choices = ripe.Length > 0 ? ripe : goods;
        string? find = choices.Length > 0 ? choices[context.Random.Next(choices.Length)] : null;
        string text = $"The Skylark is home from {course.Name}, and her cargo fetched {money}g.{(find is null ? "" : " I set this aside for you.")}";
        Mail(context, "rowan", text, find, find is null ? 1 : course.Cargo[find]);

        // Now and then a relic of the old makers comes home from the cities they left.
        if (course.Id == "cities" && context.Random.Next(3) == 0)
        {
            string curio = context.Catalog.Curios[context.Random.Next(context.Catalog.Curios.Count)];
            // Cassius only writes once they are living here to do it.
            bool scholar = context.State.Villagers["cassius"].Arrived;
            Mail(context, scholar ? "cassius" : "rowan", $"{(scholar ? "Rowan's crew" : "My crew")} hauled this out of a drowned library: {context.Catalog.Items[curio].Name}. It belongs with a collection, I think.", curio);
        }

        context.Announce($"The Skylark is home with {money}g in her hold!");
    }

    private BuildingState Structure(MapState map, WorkInfo work, int x, int y, int width, int height)
        => new() { Id = "work_" + work.Id, Sprite = work.Sprite, X = map.Origin("settlement").X + x, Y = map.Origin("settlement").Y + y, Width = width, Height = height };

    private void Mail(ISimContext context, string villager, string text, string? gift, int count = 1)
        => context.State.World.Letters.Add(new Letter { Id = context.State.World.NextId++, From = context.Catalog.Villager(villager)!.Name, Text = text, Gift = gift, Count = count, Day = context.State.World.Day });
}
