namespace Markwardt.TownSim;

/// <summary>The rooms and conditions single dungeon floors have for a day, the lairs of the lesser masters and the fixtures that tell, rest, trade or tempt.</summary>
internal interface IFloorEvents
{
    /// <summary>Gets the event a floor has for the day, drawn from the world seed, the day and the floor alone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The floor.</param>
    /// <returns>The event, or null for a plain floor.</returns>
    FloorEventInfo? Rolled(ISimContext context, MapState floor);

    /// <summary>Lays a floor's event and its lesser master, if it has them, over the floor as it is made.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The floor.</param>
    void Decorate(ISimContext context, MapState floor);

    /// <summary>Lays one event over a floor, whatever the day's draw was.</summary>
    /// <param name="context">The game.</param>
    /// <param name="floor">The floor.</param>
    /// <param name="found">The event.</param>
    /// <returns>True when something of it was put down.</returns>
    bool Apply(ISimContext context, MapState floor, FloorEventInfo found);

    /// <summary>Uses a fixture of a floor: reads a stele, rests in an alcove, trades with a hermit, tries a shrine or hears a keeper.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The floor.</param>
    /// <param name="target">The tile of the fixture.</param>
    /// <param name="fixture">The fixture.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);
}

/// <inheritdoc />
internal sealed class FloorEvents(ICombat combat, ILanding landing, IWards wards, IPuzzles puzzles) : IFloorEvents
{
    private readonly int chance = 45;
    private readonly int lairRest = 3;

    /// <inheritdoc />
    public FloorEventInfo? Rolled(ISimContext context, MapState floor)
    {
        if (!floor.Id.IsUnderground || floor.Id.FloorNumber < 2)
        {
            return null;
        }

        WorldFacts world = context.State.World;
        DayDice dice = new(world.Seed, world.Day);

        if (!dice.Chance(chance, "floor_event", floor.Id))
        {
            return null;
        }

        string kind = Kind(floor);
        string hazard = wards.HazardOf(floor.Id);
        int number = floor.Id.FloorNumber;
        List<(FloorEventInfo, double)> options = [.. context.Catalog.FloorEvents
            .Where(found => found.Floors == kind && number >= found.From && number <= found.To && (found.Hazard is null || found.Hazard == hazard))
            .Select(found => (found, (double)found.Weight))];

        return dice.Pick(options, "floor_pick", floor.Id);
    }

    /// <inheritdoc />
    public void Decorate(ISimContext context, MapState floor)
    {
        if (Rolled(context, floor) is { } found)
        {
            Apply(context, floor, found);
        }

        foreach (BossInfo lair in context.Catalog.MiniBosses.Where(known => known.Place == floor.Id))
        {
            int felled = context.State.World.Total("mini_day_" + lair.Kind);

            if ((felled == 0 || context.State.World.Day - felled >= lairRest) && !context.State.Enemies.Any(enemy => enemy.Map == floor.Id && enemy.Kind == lair.Kind))
            {
                int first = context.State.World.NextId;

                if (combat.Scatter(context, lair.Kind, floor, 1) > 0)
                {
                    Scale(context, floor, first);
                }
            }
        }
    }

    /// <inheritdoc />
    public bool Apply(ISimContext context, MapState floor, FloorEventInfo found)
    {
        Zone zone = new(floor, floor.Id);
        int first = context.State.World.NextId;
        int placed = 0;
        MapObject? guarded = null;

        string trap = floor.Id.IsVault ? "saw_trap" : "spike_trap";

        if (found.Chests > 0)
        {
            List<MapObject> laid =
            [
                .. Enumerable.Range(0, found.Chests).Select(_ => new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 1 }),
                .. Enumerable.Range(0, found.Traps).Select(_ => new MapObject { Kind = ObjectKind.Trap, Item = trap }),
            ];
            guarded = laid[0];
            int next = 0;
            placed += landing.Place(context, zone, laid.Count, () => laid[next++], true);
        }
        else if (found.Traps > 0)
        {
            placed += landing.Place(context, zone, found.Traps, () => new MapObject { Kind = ObjectKind.Trap, Item = trap }, true);
        }

        if (found.Puzzle is { } puzzle && context.Catalog.Puzzles.FirstOrDefault(known => known.Id == puzzle) is { } laying && puzzles.Lay(context, zone, laying))
        {
            placed++;
        }

        foreach (HappeningSpawn spawn in found.Spawns)
        {
            placed += landing.Place(context, zone, spawn.Count, () => new MapObject { Kind = spawn.Kind, Item = spawn.Items[context.Random.Next(spawn.Items.Count)], Health = spawn.Health }, true);
        }

        if (found.Fixture is { } fixture)
        {
            string[] carried = found.Carries?.Split('|') ?? [];
            string text = carried.Length > 0 ? carried[context.Random.Next(carried.Length)] : "";

            if (fixture == "cursed_shrine")
            {
                text = found.Beasts.FirstOrDefault()?.Kind ?? "";
            }

            placed += landing.Place(context, zone, 1, () => new MapObject { Kind = ObjectKind.Fixture, Item = fixture, Health = fixture == "lantern_alcove" ? 2 : 1, Text = text });
        }

        if (found.Fixture != "cursed_shrine")
        {
            Cell? keep = guarded is not null && found.Sleeping ? floor.Objects.Where(pair => pair.Value == guarded).Select(pair => (Cell?)floor.CellAt(pair.Key)).FirstOrDefault() : null;

            foreach (HappeningBeast beast in found.Beasts)
            {
                if (keep is { } at)
                {
                    for (int one = 0; one < beast.Count; one++)
                    {
                        combat.Spawn(context, beast.Kind, floor, floor.OpenNear(new Cell(at.X + context.Random.Next(-2, 3), at.Y + context.Random.Next(-2, 3))));
                        context.State.Enemies[^1].Dozing = EnemyState.Guarding;

                        if (beast.Champion && one == 0)
                        {
                            combat.Promote(context.State.Enemies[^1]);
                        }

                        placed++;
                    }
                }
                else if (combat.Scatter(context, beast.Kind, floor, beast.Count, floor.Id) > 0)
                {
                    placed++;

                    if (beast.Champion)
                    {
                        combat.Promote(context.State.Enemies[^1]);
                    }
                }
            }
        }

        Scale(context, floor, first);
        context.Touch(floor);
        return placed > 0;
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        WorldFacts world = context.State.World;

        if (fixture.Item.StartsWith("puzzle_", StringComparison.Ordinal))
        {
            puzzles.Use(context, player, map, target, fixture);
            return;
        }

        switch (fixture.Item)
        {
            case "stele":
                if (context.Catalog.Inscriptions.FirstOrDefault(inscription => inscription.Id == fixture.Text) is { } carved)
                {
                    context.Read(player, "Stele", carved.Text);

                    if (world.Lore.Add("stele:" + carved.Id))
                    {
                        world.Count("steles");
                    }
                }

                break;
            case "lantern_alcove":
                if (fixture.Health <= 0)
                {
                    context.Refuse(player, "The lantern has burned low.");
                    break;
                }

                fixture.Health--;
                player.Health = player.MaxHealth;
                player.Fill(120);
                world.Count("alcoves");
                context.Effect("mend", map.Id, target.X + 0.5f, target.Y - 0.5f, 1);
                context.Toast(player.Id, fixture.Health > 0 ? "You rest by the lantern." : "You rest by the lantern, which gutters out.");
                break;
            case "hermit_pack":
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "hermit" });
                break;
            case "cursed_shrine":
                Tempt(context, player, map, target, fixture);
                break;
            default:
                Tell(context, player, map, fixture);
                break;
        }
    }

    // A keeper of the deep floors, ghost or scribe, tells their page of the lore once and leaves a small thanks.
    private void Tell(ISimContext context, PlayerState player, MapState map, MapObject fixture)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Chronicle.FirstOrDefault(entry => entry.Id == fixture.Text) is not { } page)
        {
            return;
        }

        if (world.Lore.Add(page.Id))
        {
            world.Count("lore");
            context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Lore Found" });
            world.Money += 40 + (10 * Math.Min(30, map.Id.FloorNumber));
        }

        context.Toast(player.Id, page.Title);
    }

    // The shrine is tried once: it blesses with a day's luck and strength and a purse, or it curses with a harm and the brood it names.
    private void Tempt(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        if (fixture.Health <= 0)
        {
            context.Refuse(player, "The shrine is cold.");
            return;
        }

        fixture.Health = 0;
        context.State.World.Count("shrines");
        context.Effect("glitter", map.Id, target.X + 0.5f, target.Y - 0.5f);

        if (context.Random.Next(100) < 50)
        {
            player.Feed(BuffKind.Fortune, 2);
            player.Feed(BuffKind.Might, 2);
            context.State.World.Money += 150 + (20 * map.Id.FloorNumber);
            context.State.World.Count("shrine_boons");
            context.Toast(player.Id, "The shrine blesses you.");
            return;
        }

        player.Health = Math.Max(Math.Min(10, player.Health), player.Health - (player.MaxHealth * 3 / 10));
        int first = context.State.World.NextId;

        if (fixture.Text is { Length: > 0 } brood && context.Catalog.Enemies.ContainsKey(brood))
        {
            for (int one = 0; one < 3; one++)
            {
                combat.Spawn(context, brood, map, map.OpenNear(new Cell(target.X + context.Random.Next(-2, 3), target.Y + context.Random.Next(-2, 3))));
            }

            Scale(context, map, first);
        }

        context.Toast(player.Id, "The shrine curses you.");
    }

    // Below floor 10 everything that lives on a floor grows tougher and hits harder with each floor, as the floor's own beasts do.
    private void Scale(ISimContext context, MapState floor, int first)
    {
        int depth = Math.Max(0, floor.Id.FloorNumber - 10);

        foreach (EnemyState native in context.State.Enemies.Where(enemy => enemy.Map == floor.Id && enemy.Id >= first))
        {
            native.Health = native.Health * (100 + (3 * depth)) / 100;
            native.Vigor = native.Health;
            native.Fierce += 2 * depth;
        }
    }

    private string Kind(MapState floor)
        => floor.Id.IsMine ? "mine" : floor.Id.IsBarrow ? "barrow" : "vault";
}
