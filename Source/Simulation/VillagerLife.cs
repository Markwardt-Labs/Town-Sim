namespace Markwardt.TownSim;

/// <summary>Villagers walking through their day.</summary>
internal interface IVillagerLife
{
    /// <summary>Advances the villagers.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Gives every villager the plan they follow when nobody has made a better one.</summary>
    /// <param name="context">The game.</param>
    void Plan(ISimContext context);
}

/// <inheritdoc />
internal sealed class VillagerLife(IPathfinder pathfinder, IActions actions) : IVillagerLife
{
    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
        {
            villager.Moving = false;

            if (villager.BubbleSeconds > 0)
            {
                villager.BubbleSeconds -= seconds;

                if (villager.BubbleSeconds <= 0)
                {
                    villager.Bubble = "";
                }
            }

            // Someone out with a farmer keeps to the farmer instead of their own plans, as one at the supper keeps their seat.
            if (villager.Following is not null || context.State.Supper.Holds(villager.Id))
            {
                continue;
            }

            if (context.Active.Any(player => player.Conversation?.Villager == villager.Id))
            {
                continue;
            }

            ScheduleEntry? entry = villager.Schedule.LastOrDefault(planned => planned.Minute <= context.State.Minutes);

            if (entry is not null)
            {
                Follow(context, villager, entry.Place, seconds);
            }
        }
    }

    /// <inheritdoc />
    public void Plan(ISimContext context)
    {
        bool wet = context.State.World.Weather is not Weather.Sunny;
        string evening = context.State.World.Projects.Contains("tavern") ? "tavern" : "plaza";

        foreach (VillagerState villager in context.State.Villagers.Values)
        {
            (string morning, string midday, string afternoon) = villager.Id switch
            {
                "rowan" => ("work", "plaza", "forest_edge"),
                "marigold" => ("farm", "market", "work"),
                "bram" => ("work", "work", "mine_entrance"),
                "sable" => ("forest_edge", "plaza", "ruins_gate"),
                "finn" => ("pond", "river_path", "pond"),
                "elowen" => ("forest_edge", "well", "work"),
                "juniper" => ("work", "market", "well"),
                "hazel" => ("ranch", "farm", "ranch"),
                "tamsin" => ("work", "market", "well"),
                "wren" => ("ranch", "farm", "forest_edge"),
                "orrin" => ("mine_entrance", "work", "plaza"),
                "samira" => ("market", "work", "river_path"),
                "ione" => ("work", "well", "mine_entrance"),
                "lark" => ("plaza", "market", "pond"),
                "odile" => ("river_path", "work", "forest_edge"),
                "teasel" => ("work", "market", "plaza"),
                "halvard" => ("pond", "plaza", "river_path"),
                "yarrow" => ("plaza", "pond", "market"),
                _ => ("board", "work", "ruins_gate"),
            };

            villager.Schedule =
            [
                new() { Minute = 360, Place = wet ? "home" : "work", Activity = "starting the day" },
                new() { Minute = 540, Place = wet ? "home" : morning, Activity = "working" },
                new() { Minute = 720, Place = wet ? evening : midday, Activity = "taking a break" },
                new() { Minute = 900, Place = wet ? "home" : afternoon, Activity = "busy" },
                new() { Minute = 1080, Place = wet ? "home" : evening, Activity = "unwinding" },
                new() { Minute = 1260, Place = "home", Activity = "at home" },
            ];

            // A spouse's day starts and ends in the players' home.
            if (villager.Partner is { } partner && context.State.Players.TryGetValue(partner, out PlayerState? player) && player.Relationship(villager.Id).Status == RelationshipStatus.Married)
            {
                villager.Schedule[0].Place = "player_home";
                villager.Schedule[^1].Place = "player_home";
            }
        }
    }

    private void Follow(ISimContext context, VillagerState villager, string place, float seconds)
    {
        MapState outside = context.State.Maps["settlement"];
        bool married = villager.Partner is not null && context.State.Players.TryGetValue(villager.Partner, out PlayerState? partner) && partner.Relationship(villager.Id).Status == RelationshipStatus.Married;
        string indoors = place == "home" ? "house_" + villager.Id : place == "player_home" && married ? "home" : "";

        if (indoors.Length > 0 && villager.Map == indoors)
        {
            return;
        }

        if (villager.Map != "settlement")
        {
            Cell door = outside.Places["door_" + (villager.Map == "home" ? "player" : villager.Id)];
            villager.Map = "settlement";
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 0.6f;
            villager.Path = [];
            villager.Goal = default;
        }

        Cell goal = indoors.Length > 0
            ? outside.Places["door_" + (indoors == "home" ? "player" : villager.Id)]
            : Spot(context, outside, villager.Id, place);
        Cell here = new((int)villager.X, (int)villager.Y);

        if (goal != villager.Goal || (villager.Path.Count == 0 && here != goal))
        {
            villager.Goal = goal;
            villager.Path = here == goal ? [] : pathfinder.Find(outside, here, goal);

            // Walls and fences must never strand a villager, so with no way through they simply turn up.
            if (villager.Path.Count == 0 && here != goal)
            {
                villager.X = goal.X + 0.5f;
                villager.Y = goal.Y + 0.6f;
            }
        }

        if (villager.Path.Count == 0)
        {
            if (indoors.Length > 0)
            {
                MapState room = actions.Map(context, indoors);
                villager.Map = indoors;
                Cell stand = context.State.StandingRoom(room, villager.Id);
                villager.X = stand.X + 0.5f;
                villager.Y = stand.Y + 0.6f;
                villager.Facing = Direction.Down;
            }

            return;
        }

        Cell next = villager.Path[0];
        float dx = next.X + 0.5f - villager.X;
        float dy = next.Y + 0.6f - villager.Y;
        float distance = MathF.Sqrt((dx * dx) + (dy * dy));
        float step = 2.6f * seconds;
        villager.Facing = MathF.Abs(dx) > MathF.Abs(dy) ? (dx < 0 ? Direction.Left : Direction.Right) : (dy < 0 ? Direction.Up : Direction.Down);
        villager.Moving = true;

        if (distance <= step)
        {
            villager.X = next.X + 0.5f;
            villager.Y = next.Y + 0.6f;
            villager.Path.RemoveAt(0);
        }
        else
        {
            villager.X += dx / distance * step;
            villager.Y += dy / distance * step;
        }
    }

    private Cell Spot(ISimContext context, MapState outside, string villager, string place)
    {
        if (place == "work")
        {
            return outside.Places["work_" + villager];
        }

        Cell spot = outside.Places.TryGetValue(place, out Cell known) ? known : outside.Places["plaza"];
        int index = context.Catalog.Villagers.Select((info, order) => (info, order)).First(pair => pair.info.Id == villager).order;

        // Everyone keeps a place of their own around a shared spot, with elbow room on the open plaza.
        Cell Offset(int order)
            => place == "plaza"
                ? new Cell(spot.X + ((order % 5) * 2) - 4, spot.Y + ((order / 5) * 2) - 1)
                : new Cell(spot.X + (order % 4) - 1, spot.Y + (order / 4));

        Cell offset = Offset(index);
        return outside.IsBlocked(offset) ? Spare(outside, spot, [.. Enumerable.Range(0, context.Catalog.Villagers.Count).Select(Offset)], Enumerable.Range(0, index).Count(order => outside.IsBlocked(Offset(order)))) : offset;
    }

    // Whoever's own tile is built on or under water takes an open one near the shared spot that is nobody else's.
    private Cell Spare(MapState outside, Cell spot, IReadOnlyList<Cell> taken, int turn)
    {
        int reach = 5;

        return (from y in Enumerable.Range(spot.Y - reach, (reach * 2) + 1)
                from x in Enumerable.Range(spot.X - reach, (reach * 2) + 1)
                let cell = new Cell(x, y)
                where !outside.IsBlocked(cell) && !taken.Contains(cell)
                orderby Math.Abs(x - spot.X) + Math.Abs(y - spot.Y), y, x
                select cell).Skip(turn).DefaultIfEmpty(spot).First();
    }
}
