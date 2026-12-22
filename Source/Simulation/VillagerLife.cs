namespace Markwardt.TownSim;

/// <summary>Villagers walking through their day, which is a timed plan of places that the clock of the game picks the current stretch of.</summary>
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
internal sealed class VillagerLife(IPathfinder pathfinder, IActions actions, IDayPlanner planner, ISpots spots, IOutstanding outstanding) : IVillagerLife
{
    private readonly float blockedSeconds = 8;

    private readonly float journeySeconds = 75;

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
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

            if (villager.Retort.Length > 0 && context.Active.Any(player => player.Map == villager.Map))
            {
                villager.RetortSeconds -= seconds;

                if (villager.RetortSeconds <= 0)
                {
                    villager.Say(villager.Retort);
                    villager.Retort = "";
                }
            }

            // Only business outstanding with a player who comes near makes a villager speak up unasked.
            outstanding.Call(context, villager, seconds);

            // Someone out with a farmer keeps to the farmer instead of their own plans, as one at the supper keeps their seat.
            if (villager.Following is not null || context.State.Supper.Holds(villager.Id) || context.State.Seek.Holds(villager.Id))
            {
                continue;
            }

            if (context.Active.Any(player => player.Conversation?.Villager == villager.Id) || context.State.Matches.Any(match => match.Neighbor == villager.Id))
            {
                continue;
            }

            if (villager.Doing(context.State.Minutes) is { } entry && Follow(context, villager, entry, seconds, watched))
            {
                Settle(context, villager, entry, seconds);
            }
        }
    }

    /// <inheritdoc />
    public void Plan(ISimContext context)
    {
        foreach ((string id, List<ScheduleEntry> entries) in planner.Compose(context))
        {
            if (context.State.Villagers.TryGetValue(id, out VillagerState? villager))
            {
                villager.Schedule = entries;
                villager.Aimed = null;
            }
        }

        context.Tend();
    }

    // Someone on their own now and then says what is on their mind, in their own words, to whoever is near.
    private void Mutter(ISimContext context, VillagerState villager, float seconds)
    {
        villager.Chat -= seconds;

        if (villager.Chat > 0)
        {
            return;
        }

        villager.Chat = 90 + context.Random.Next(90);
        PlayerState? near = context.Active.Where(player => player.Map == villager.Map).OrderBy(player => MathF.Abs(player.X - villager.X) + MathF.Abs(player.Y - villager.Y)).FirstOrDefault();

        if (near is null || villager.Bubble.Length > 0 || context.Voice(villager.Id, near, VoiceKind.Idle) is not { } words)
        {
            return;
        }

        villager.Say(words);
    }

    // Those who are together turn to one another, and now and then one of them says something to the rest.
    private void Settle(ISimContext context, VillagerState villager, ScheduleEntry entry, float seconds)
    {
        if (entry.Companions.Count == 0)
        {
            Mutter(context, villager, seconds);
            return;
        }

        List<VillagerState> company = [.. entry.Companions.Select(id => context.State.Villagers.GetValueOrDefault(id)).OfType<VillagerState>().Where(other => other.Map == villager.Map)];

        if (company.Count == 0)
        {
            return;
        }

        VillagerState nearest = company.OrderBy(other => MathF.Abs(other.X - villager.X) + MathF.Abs(other.Y - villager.Y)).First();
        float dx = nearest.X - villager.X;
        float dy = nearest.Y - villager.Y;
        villager.Facing = MathF.Abs(dx) > MathF.Abs(dy) ? (dx < 0 ? Direction.Left : Direction.Right) : (dy < 0 ? Direction.Up : Direction.Down);
        villager.Chat -= seconds;

        if (villager.Chat > 0)
        {
            return;
        }

        DayDice dice = new(context.State.World.Seed, context.State.World.Day);
        villager.Chat = 40 + dice.Below(40, "chat", villager.Id, entry.Start, (int)context.State.Minutes);

        if (villager.Bubble.Length > 0 || company.Any(other => other.Bubble.Length > 0 || other.Retort.Length > 0) || !context.Active.Any(player => player.Map == villager.Map))
        {
            return;
        }

        if (Banter(context, villager, company, dice, entry))
        {
            return;
        }

        if (context.Catalog.Activities.FirstOrDefault(known => known.Id == entry.Id) is not { Lines.Count: > 0 } activity)
        {
            return;
        }

        villager.Say(activity.Lines[dice.Below(activity.Lines.Count, "line", villager.Id, entry.Start, (int)context.State.Minutes)]);

        foreach (VillagerState other in company)
        {
            other.Chat = Math.Max(other.Chat, 12);
        }
    }

    // Two who know one another now and then trade their own lines instead of the activity's, one answering the other a moment later.
    private bool Banter(ISimContext context, VillagerState villager, List<VillagerState> company, DayDice dice, ScheduleEntry entry)
    {
        if (!dice.Chance(45, "banter", villager.Id, entry.Start, (int)context.State.Minutes))
        {
            return false;
        }

        foreach (VillagerState other in company.OrderBy(known => dice.Roll("partner", villager.Id, known.Id, entry.Start)))
        {
            List<PairExchange> trades = [.. context.Catalog.Banter.Where(pair => pair.Between(villager.Id, other.Id)).SelectMany(pair => pair.Exchanges).Where(trade => trade.Starter == villager.Id)];

            if (trades.Count == 0)
            {
                continue;
            }

            PairExchange chosen = trades[dice.Below(trades.Count, "trade", villager.Id, other.Id, entry.Start, (int)context.State.Minutes)];
            villager.Say(chosen.Opening);
            other.Retort = chosen.Reply;
            other.RetortSeconds = 3.5f;

            foreach (VillagerState member in company)
            {
                member.Chat = Math.Max(member.Chat, 14);
            }

            context.State.World.Count("banter_heard");
            return true;
        }

        return false;
    }

    // Returns whether they are where they are meant to be.
    private bool Follow(ISimContext context, VillagerState villager, ScheduleEntry entry, float seconds, bool watched)
    {
        MapState outside = context.State.MapOf("settlement")!;
        bool married = villager.Partner is not null && context.State.Players.TryGetValue(villager.Partner, out PlayerState? partner) && partner.Relationship(villager.Id).Status == RelationshipStatus.Married;
        string place = entry.Place;
        string indoors = place == "home" ? "house_" + villager.Id : place == "player_home" && married ? "home" : "";

        if (indoors.Length > 0 && villager.Map == indoors)
        {
            return true;
        }

        if (villager.Map != outside.Id || context.State.AreaOf(villager) != "settlement")
        {
            Cell door = spots.Anchor(outside, "door_" + (villager.Map == "home" ? "player" : villager.Id));
            villager.Map = outside.Id;
            villager.X = door.X + 0.5f;
            villager.Y = door.Y + 0.6f;
            villager.Path = [];
            villager.Goal = default;
        }

        Cell goal = indoors.Length > 0
            ? spots.Anchor(outside, "door_" + (indoors == "home" ? "player" : villager.Id))
            : Aim(context, outside, villager, entry);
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

            // A long tick carries on over the next tiles rather than losing what is left of the step, so the pace holds however coarse the clock is.
            for (float left = step - distance; left > 0.05f && villager.Path.Count > 0 && !outside.IsBlocked(villager.Path[0]);)
            {
                float nx = villager.Path[0].X + 0.5f - villager.X;
                float ny = villager.Path[0].Y + 0.6f - villager.Y;
                float length = MathF.Sqrt((nx * nx) + (ny * ny));

                if (length > left)
                {
                    villager.X += nx / length * left;
                    villager.Y += ny / length * left;
                    break;
                }

                villager.X = villager.Path[0].X + 0.5f;
                villager.Y = villager.Path[0].Y + 0.6f;
                villager.Path.RemoveAt(0);
                left -= length;
            }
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

    private Cell Aim(ISimContext context, MapState outside, VillagerState villager, ScheduleEntry entry)
    {
        if (villager.Aimed != entry || outside.IsBlocked(villager.Spot))
        {
            villager.Aimed = entry;
            villager.Spot = Unshared(context, outside, villager, spots.Find(context, outside, villager, entry));
            DayDice dice = new(context.State.World.Seed, context.State.World.Day);
            villager.Chat = 15 + dice.Below(25, "arrive", villager.Id, entry.Start);
        }

        return villager.Spot;
    }

    // Two places close by can come to the same tile, where one of them steps aside.
    private Cell Unshared(ISimContext context, MapState outside, VillagerState villager, Cell wanted)
    {
        HashSet<Cell> taken = [.. context.State.Villagers.Values.Where(other => other != villager && other.Arrived && other.Aimed is not null).Select(other => other.Spot)];

        if (!taken.Contains(wanted))
        {
            return wanted;
        }

        return (from y in Enumerable.Range(wanted.Y - 2, 5)
                from x in Enumerable.Range(wanted.X - 3, 7)
                let cell = new Cell(x, y)
                where !taken.Contains(cell) && !outside.IsBlocked(cell) && !outside.Warps.Any(warp => warp.From == cell)
                orderby Math.Abs(x - wanted.X) + Math.Abs(y - wanted.Y), Math.Abs(y - wanted.Y), x
                select cell).DefaultIfEmpty(wanted).First();
    }
}
