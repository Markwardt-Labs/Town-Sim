namespace Markwardt.TownSim;

/// <summary>Villagers walking through their day, which is a place or two for each phase of it.</summary>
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
    private readonly float blockedSeconds = 8;

    private readonly float journeySeconds = 75;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        DayPhase phase = context.State.Phase;
        bool watched = context.Live.Contains("settlement");

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
        {
            // Whoever a scene is being played with is moved by it alone.
            if (context.State.Scene is { } scene && (scene.Villager == villager.Id || scene.Cast.Contains(villager.Id)))
            {
                continue;
            }

            villager.Moving = false;

            // What is said keeps until someone is there to see it.
            if (villager.BubbleSeconds > 0 && context.Active.Any(player => player.Map == villager.Map))
            {
                villager.BubbleSeconds -= seconds;

                if (villager.BubbleSeconds <= 0)
                {
                    villager.Bubble = "";
                }
            }

            // Someone out with a farmer keeps to the farmer instead of their own plans, as one at the supper keeps their seat.
            if (villager.Following is not null || context.State.Supper.Holds(villager.Id) || context.State.Seek.Holds(villager.Id))
            {
                continue;
            }

            if (context.Active.Any(player => player.Conversation?.Villager == villager.Id) || context.State.Matches.Any(match => match.Neighbor == villager.Id))
            {
                continue;
            }

            // A new phase sends them to the first place planned for it.
            if (villager.Settled != phase)
            {
                (villager.Settled, villager.Turn, villager.Stay) = (phase, 0, 0);
            }

            IReadOnlyList<ScheduleEntry> stops = villager.Stops(phase);

            // Coming home to the players in the evening is the end of the day, with no drifting off again.
            if (stops.Count > 0 && Follow(context, villager, stops[villager.Turn % stops.Count].Place, seconds, watched) && stops.Count > 1
                && !(phase == DayPhase.Evening && stops[villager.Turn % stops.Count].Place == "player_home"))
            {
                villager.Stay += seconds;

                if (villager.Stay >= villager.Dwell(phase))
                {
                    villager.Turn++;
                    villager.Stay = 0;
                }
            }
        }
    }

    /// <inheritdoc />
    public void Plan(ISimContext context)
    {
        Weather weather = context.State.World.Weather;
        bool tavern = context.State.World.Projects.Contains("tavern");

        foreach (VillagerState villager in context.State.Villagers.Values)
        {
            VillagerInfo info = context.Catalog.Villager(villager.Id)!;
            List<ScheduleEntry> plan = weather is Weather.Sunny ? Fair(info, tavern) : Sheltered(info, weather, tavern);

            // A spouse's day starts and ends in the players' home.
            if (villager.Partner is { } partner && context.State.Players.TryGetValue(partner, out PlayerState? player) && player.Relationship(villager.Id).Status == RelationshipStatus.Married)
            {
                Home(plan, player.Name);
            }

            villager.Schedule = plan;
            (villager.Settled, villager.Turn, villager.Stay) = (null, 0, 0);
        }
    }

    private List<ScheduleEntry> Fair(VillagerInfo info, bool tavern)
    {
        List<ScheduleEntry> plan = [];

        foreach (RoutineStop stop in info.Routine)
        {
            bool closed = stop.Place == "tavern" && !tavern;
            ScheduleEntry entry = new() { Phase = stop.Phase, Place = closed ? "plaza" : stop.Place, Activity = closed ? "relaxing on the plaza" : stop.Activity };

            if (!plan.Any(planned => planned.Phase == entry.Phase && planned.Place == entry.Place))
            {
                plan.Add(entry);
            }
        }

        return plan;
    }

    // Rain, storms and snow keep everyone in, with the evening spent at the tavern once there is one.
    private List<ScheduleEntry> Sheltered(VillagerInfo info, Weather weather, bool tavern)
    {
        string cover = weather switch { Weather.Snow => "watching the snow fall", Weather.Storm => "sheltering from the storm", _ => "waiting out the rain" };
        string indoors = info.Routine.LastOrDefault(stop => stop.Phase == DayPhase.Evening && stop.Place == "home")?.Activity ?? "keeping warm";
        List<ScheduleEntry> plan =
        [
            new() { Phase = DayPhase.Morning, Place = "home", Activity = $"{cover}, {indoors}" },
            new() { Phase = DayPhase.Afternoon, Place = "home", Activity = $"{cover}, {indoors}" },
        ];

        if (tavern)
        {
            plan.Add(new() { Phase = DayPhase.Evening, Place = "tavern", Activity = $"{cover} at the tavern" });
        }

        plan.Add(new() { Phase = DayPhase.Evening, Place = "home", Activity = $"{cover}, {indoors}" });
        return plan;
    }

    // The morning begins at the players' door and the evening ends at it.
    private void Home(List<ScheduleEntry> plan, string player)
    {
        List<ScheduleEntry> morning = [.. plan.Where(entry => entry.Phase == DayPhase.Morning)];
        List<ScheduleEntry> evening = [.. plan.Where(entry => entry.Phase == DayPhase.Evening)];

        if (morning[0].Place == "home")
        {
            morning[0].Place = "player_home";
            morning[0].Activity = $"having breakfast with {player}";
        }
        else
        {
            morning.Insert(0, new ScheduleEntry { Phase = DayPhase.Morning, Place = "player_home", Activity = $"having breakfast with {player}" });

            if (morning.Count > 2)
            {
                morning.RemoveAt(morning.Count - 1);
            }
        }

        if (evening[^1].Place == "home")
        {
            evening[^1].Place = "player_home";
            evening[^1].Activity = $"settling in at home with {player}";
        }
        else
        {
            evening.Add(new ScheduleEntry { Phase = DayPhase.Evening, Place = "player_home", Activity = $"settling in at home with {player}" });

            if (evening.Count > 2)
            {
                evening.RemoveAt(0);
            }
        }

        plan.RemoveAll(entry => entry.Phase != DayPhase.Afternoon);
        plan.InsertRange(0, morning);
        plan.AddRange(evening);
    }

    // Returns whether they are where they are meant to be.
    private bool Follow(ISimContext context, VillagerState villager, string place, float seconds, bool watched)
    {
        MapState outside = context.State.MapOf("settlement")!;
        bool married = villager.Partner is not null && context.State.Players.TryGetValue(villager.Partner, out PlayerState? partner) && partner.Relationship(villager.Id).Status == RelationshipStatus.Married;
        string indoors = place == "home" ? "house_" + villager.Id : place == "player_home" && married ? "home" : "";

        if (indoors.Length > 0 && villager.Map == indoors)
        {
            return true;
        }

        if (villager.Map != outside.Id || context.State.AreaOf(villager) != "settlement")
        {
            Cell door = Anchor(outside, "door_" + (villager.Map == "home" ? "player" : villager.Id));
            villager.Map = outside.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 0.6f;
            villager.Path = [];
            villager.Goal = default;
        }

        Cell goal = indoors.Length > 0
            ? Anchor(outside, "door_" + (indoors == "home" ? "player" : villager.Id))
            : Spot(context, outside, villager.Id, place);
        Cell here = new((int)villager.X, (int)villager.Y);

        // Nobody is there to see them walk, so they are simply where they should be.
        if (!watched && here != goal)
        {
            Put(villager, goal);
            here = goal;
        }

        if (goal != villager.Goal)
        {
            villager.Goal = goal;
            villager.Journey = 0;
            villager.Retry = 1;
            villager.Path = here == goal ? [] : pathfinder.Find(outside, here, goal);
        }
        else if (villager.Path.Count == 0 && here != goal)
        {
            villager.Retry -= seconds;

            if (villager.Retry <= 0)
            {
                villager.Retry = 1;
                villager.Path = pathfinder.Find(outside, here, goal);
            }
        }

        // Walls and fences must never strand a villager, so after a while with no way through, or a journey that will not end, they are set down at the spot.
        if (here != goal)
        {
            villager.Journey += seconds;

            if (villager.Journey >= (villager.Path.Count == 0 ? blockedSeconds : journeySeconds))
            {
                Put(villager, goal);
                here = goal;
            }
        }

        if (villager.Path.Count == 0)
        {
            if (here != goal)
            {
                return false;
            }

            if (indoors.Length > 0)
            {
                MapState room = actions.Map(context, indoors);
                villager.Map = indoors;
                Cell stand = context.State.StandingRoom(room, villager.Id);
                villager.X = stand.X + 0.5f;
                villager.Y = stand.Y + 0.6f;
                villager.Facing = Direction.Down;
            }

            return true;
        }

        Cell next = villager.Path[0];

        // Something has been set down across the way since it was worked out, so they look for another way round.
        if (next != goal && next != here && outside.IsBlocked(next))
        {
            villager.Path = pathfinder.Find(outside, here, goal);
            return false;
        }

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

        return false;
    }

    private void Put(VillagerState villager, Cell cell)
    {
        villager.X = cell.X + 0.5f;
        villager.Y = cell.Y + 0.6f;
        villager.Path = [];
        villager.Journey = 0;
    }

    // A map without the named place sends them to the plaza, or the middle of the settlement when it has no plaza either.
    private Cell Anchor(MapState outside, string place)
        => outside.TryPlace("settlement", place, out Cell known) ? known : outside.TryPlace("settlement", "plaza", out Cell plaza) ? plaza : Middle(outside);

    private Cell Middle(MapState outside)
    {
        List<Cell> cells = [.. outside.CellsOf("settlement")];
        return cells.Count == 0 ? new Cell(outside.Width / 2, outside.Height / 2) : new Cell((int)cells.Average(cell => cell.X), (int)cells.Average(cell => cell.Y));
    }

    private Cell Spot(ISimContext context, MapState outside, string villager, string place)
    {
        if (place == "work")
        {
            // Something may have grown, or been set down, where they usually stand.
            Cell work = Anchor(outside, "work_" + villager);
            return outside.IsBlocked(work) ? outside.OpenNear(work) : work;
        }

        string named = place == "tavern" && !context.State.World.Projects.Contains("tavern") ? "plaza" : place;
        Cell spot = Anchor(outside, named);
        int index = Math.Max(0, context.Catalog.Villagers.Select((info, order) => (info, order)).FirstOrDefault(pair => pair.info.Id == villager).order);

        // Everyone keeps a place of their own around a shared spot, with elbow room on the open plaza.
        Cell Offset(int order)
            => named == "plaza"
                ? new Cell(spot.X + ((order % 5) * 2) - 4, spot.Y + ((order / 5) * 2) - 1)
                : new Cell(spot.X + (order % 4) - 1, spot.Y + (order / 4));

        Cell offset = Offset(index);
        return Unfit(outside, offset) ? Spare(outside, spot, [.. Enumerable.Range(0, context.Catalog.Villagers.Count).Select(Offset)], Enumerable.Range(0, index).Count(order => Unfit(outside, Offset(order)))) : offset;
    }

    // Nobody waits on the way out to another map, which may lie beyond something not yet cleared.
    private bool Unfit(MapState outside, Cell cell)
        => outside.IsBlocked(cell) || outside.Warps.Any(warp => warp.From == cell);

    // Whoever's own tile is built on, under water or a way out takes an open one near the shared spot that is nobody else's.
    private Cell Spare(MapState outside, Cell spot, IReadOnlyList<Cell> taken, int turn)
    {
        int reach = 5;

        return (from y in Enumerable.Range(spot.Y - reach, (reach * 2) + 1)
                from x in Enumerable.Range(spot.X - reach, (reach * 2) + 1)
                let cell = new Cell(x, y)
                where !Unfit(outside, cell) && !taken.Contains(cell)
                orderby Math.Abs(x - spot.X) + Math.Abs(y - spot.Y), y, x
                select cell).Skip(turn).DefaultIfEmpty(spot).First();
    }
}
