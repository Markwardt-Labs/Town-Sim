namespace Markwardt.TownSim;

/// <summary>Runs against the clock from a starting post: out to a handful of flags and back.</summary>
internal interface IDash
{
    /// <summary>Starts the day's course from a post, or gives up the run under way.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who touched the post.</param>
    /// <param name="map">The map the post stands on.</param>
    /// <param name="post">Where the post stands.</param>
    void Start(ISimContext context, PlayerState player, MapState map, Cell post);

    /// <summary>Moves a run on: its clock, its flags, its finish and whatever ends it early.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The runner.</param>
    /// <param name="seconds">The time that has passed.</param>
    void Update(ISimContext context, PlayerState player, float seconds);
}

/// <inheritdoc />
internal sealed class Dash : IDash
{
    private readonly int[] prizes = [0, 40, 80, 150];
    private readonly string[] medals = ["a calm finish, no medal", "a bronze medal", "a silver medal", "a gold medal"];
    private readonly (int X, int Y)[] steps = [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)];

    /// <inheritdoc />
    public void Start(ISimContext context, PlayerState player, MapState map, Cell post)
    {
        if (player.Dash is not null)
        {
            End(context, player, "You step off the course.");
            return;
        }

        if (map.IsIndoors)
        {
            context.Toast(player.Id, "A run needs open sky.");
            return;
        }

        if (player.Driving is not null)
        {
            context.Toast(player.Id, "Courses are run on foot or on horseback.");
            return;
        }

        string key = $"{map.Id}:{map.Index(post)}";

        if (!context.State.World.Courses.TryGetValue(key, out CourseState? course))
        {
            if (Lay(context, map, post) is not { } laid)
            {
                context.Toast(player.Id, "There is no room to lay a course from here.");
                return;
            }

            context.State.World.Courses[key] = course = laid;
        }

        float gold = Par(course, player.Mounted) * 1.3f;
        player.Dash = new DashState { Course = key, Map = map.Id, Flags = [.. course.Flags], Mounted = player.Mounted, Gold = gold };
        player.DashSeconds = 0;
        context.Sound("chime", map.Id, player.X, player.Y);
        (float time, string holder) = player.Mounted ? (course.Ridden, course.Rider) : (course.Best, course.Leader);
        string best = time > 0 ? $" Today's best {(player.Mounted ? "ride" : "run")} is {time:0.0}s by {holder}." : "";
        context.Toast(player.Id, $"Touch the {course.Flags.Count - 1} flags in turn and come back: {gold:0.0}s for gold.{best} The clock starts with your first step. There is no hurry: it is only a game, and a run can be left any time.");
    }

    /// <inheritdoc />
    public void Update(ISimContext context, PlayerState player, float seconds)
    {
        if (player.Dash is not { } run)
        {
            return;
        }

        if (player.Map != run.Map || !context.State.World.Courses.TryGetValue(run.Course, out CourseState? course)
            || context.State.Maps[run.Map].ObjectAt(course.Post) is not { Kind: ObjectKind.Placed, Item: "race_post" }
            || player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping)
        {
            End(context, player, "The run is off.");
            return;
        }

        if (player.Mounted != run.Mounted || player.Driving is not null)
        {
            End(context, player, "Changing between horse and foot ends the run.");
            return;
        }

        run.Running |= player.Moving;

        if (!run.Running)
        {
            return;
        }

        player.DashSeconds += seconds;

        Cell flag = run.Flags[run.Next];
        float x = flag.X + 0.5f - player.X;
        float y = flag.Y + 0.6f - player.Y;
        // The post stands in the way of its own tile, so it is touched from a little further off.
        float reach = run.Next == run.Flags.Count - 1 ? 1.5f : 1f;

        if ((x * x) + (y * y) > reach * reach)
        {
            return;
        }

        run.Next++;
        context.Sound("pickup", run.Map, player.X, player.Y);

        if (run.Next == run.Flags.Count)
        {
            Finish(context, player, course, run);
        }
    }

    private float Par(CourseState course, bool mounted)
        => course.Length / (mounted ? 8f : 7f);

    private void End(ISimContext context, PlayerState player, string reason)
    {
        player.Dash = null;
        player.DashSeconds = 0;
        context.Toast(player.Id, reason);
    }

    private void Finish(ISimContext context, PlayerState player, CourseState course, DashState run)
    {
        float time = player.DashSeconds;
        float par = Par(course, run.Mounted);
        int medal = time <= run.Gold ? 3 : time <= par * 1.7f ? 2 : time <= par * 2.3f ? 1 : 0;
        int today = context.State.World.Day;
        // Names are free to make up, so all of one computer's farmers share a day's pay and a single trophy.
        List<PlayerState> same = [.. context.State.Players.Values.Where(other => other == player || (player.Key is not null && other.Key == player.Key))];
        int paid = same.Where(other => other.DashDay == today).Select(other => other.DashMedal).DefaultIfEmpty().Max();
        End(context, player, $"{time:0.0}s: {medals[medal]}.");
        context.Sound("fanfare", run.Map, player.X, player.Y);

        // Each day pays for the best medal won, so running again only earns what is better than before.
        if (medal > paid)
        {
            player.DashDay = today;
            player.DashMedal = medal;
            int prize = prizes[medal] - prizes[paid];
            context.State.World.Money += prize;
            context.Toast(player.Id, $"The purse gains {prize}g.");

            if (medal == 3)
            {
                if (!same.Any(other => other.Trophied))
                {
                    player.Trophied = true;
                    context.Give(player, "racing_trophy");
                    context.Toast(player.Id, "A first gold: the trophy is yours to set wherever you like.");
                }
            }
        }

        // Every post's first gold of the day counts towards the achievement, though the purse only pays once.
        if (medal == 3 && !same.Any(other => other.GoldDay == today && other.GoldCourses.Contains(run.Course)))
        {
            if (player.GoldDay != today)
            {
                player.GoldDay = today;
                player.GoldCourses.Clear();
            }

            player.GoldCourses.Add(run.Course);
            context.State.World.Count("golds");
        }

        // Riders and runners are ranked apart, as no one on foot could ever catch a horse.
        float best = run.Mounted ? course.Ridden : course.Best;

        if (best == 0 || time < best)
        {
            if (run.Mounted)
            {
                (course.Ridden, course.Rider) = (time, player.Name);
            }
            else
            {
                (course.Best, course.Leader) = (time, player.Name);
            }

            context.Toast(null, $"{player.Name} holds the day's best {(run.Mounted ? "ride" : "run")}: {time:0.0}s.");
        }
    }

    private CourseState? Lay(ISimContext context, MapState map, Cell post)
    {
        // The same post gives the same course all day, and another one the next.
        Random random = new(unchecked((context.State.World.Seed * 7919) + (context.State.World.Day * 104729) + (map.Index(post) * 31) + map.Id.Sum(letter => letter)));
        List<Cell> flags = [];
        Cell from = post;
        float length = 0;

        for (int leg = 0; leg < 5; leg++)
        {
            Dictionary<Cell, float> reached = Reach(map, from);
            List<Cell> open = [.. reached.Keys.Where(cell => Fit(map, cell) && flags.Append(post).All(other => Apart(cell, other) >= 7)).OrderBy(map.Index)];
            List<Cell> near = [.. open.Where(cell => reached[cell] is >= 12 and <= 22)];

            if (near.Count == 0)
            {
                near = [.. open.Where(cell => reached[cell] is >= 8 and <= 40)];
            }

            if (near.Count == 0)
            {
                return null;
            }

            Cell next = near[random.Next(near.Count)];
            length += reached[next];
            flags.Add(next);
            from = next;
        }

        Dictionary<Cell, float> home = Reach(map, from);
        List<float> back = [.. steps.Select(step => new Cell(post.X + step.X, post.Y + step.Y)).Where(home.ContainsKey).Select(cell => home[cell])];

        if (back.Count == 0)
        {
            return null;
        }

        flags.Add(post);
        return new CourseState { Map = map.Id, Post = post, Flags = flags, Length = length + back.Min() };
    }

    private bool Fit(MapState map, Cell cell)
        => cell.X > 1 && cell.Y > 1 && cell.X < map.Width - 2 && cell.Y < map.Height - 2
            && map.ObjectAt(cell)?.Kind != ObjectKind.LadderDown
            && !map.Warps.Any(warp => Apart(warp.From, cell) < 3);

    private int Apart(Cell first, Cell second)
        => Math.Max(Math.Abs(first.X - second.X), Math.Abs(first.Y - second.Y));

    // How far every open tile is on foot, going straight or slantwise but never cutting a corner.
    private Dictionary<Cell, float> Reach(MapState map, Cell from)
    {
        Dictionary<Cell, float> distances = new() { [from] = 0 };
        PriorityQueue<Cell, float> open = new();
        HashSet<Cell> ways = [.. map.Warps.Select(warp => warp.From)];
        open.Enqueue(from, 0);

        while (open.TryDequeue(out Cell current, out float distance))
        {
            if (distance > distances[current])
            {
                continue;
            }

            foreach ((int x, int y) in steps)
            {
                Cell next = new(current.X + x, current.Y + y);

                if (!Walkable(map, ways, next) || (x != 0 && y != 0 && (!Walkable(map, ways, new Cell(current.X + x, current.Y)) || !Walkable(map, ways, new Cell(current.X, current.Y + y)))))
                {
                    continue;
                }

                float total = distance + (x != 0 && y != 0 ? 1.41f : 1);

                if (!distances.TryGetValue(next, out float known) || total < known)
                {
                    distances[next] = total;
                    open.Enqueue(next, total);
                }
            }
        }

        distances.Remove(from);
        return distances;
    }

    // A course never leads through a way off the map.
    private bool Walkable(MapState map, HashSet<Cell> ways, Cell cell)
        => map.Contains(cell) && !map.IsBlocked(cell) && !ways.Contains(cell) && map.ObjectAt(cell)?.Kind != ObjectKind.LadderDown;
}
