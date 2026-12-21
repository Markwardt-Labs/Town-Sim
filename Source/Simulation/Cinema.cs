namespace Markwardt.TownSim;

/// <summary>Plays out the scenes of villagers: their introductions, the end of their tasks and each step in knowing them, with walking, gestures and lines.</summary>
internal interface ICinema
{
    /// <summary>Starts a scene, when everyone who is to be in it is near enough.</summary>
    /// <param name="context">The game.</param>
    /// <param name="starter">The player who set it off, who is the only one in it when it is personal.</param>
    /// <param name="run">What is to be played, which is filled in with who is in it and where it is.</param>
    /// <returns>True when it was taken up, which includes telling the player that everyone must be near first; false when another scene is under way.</returns>
    bool Begin(ISimContext context, PlayerState starter, SceneRun run);

    /// <summary>Moves the scene on by some seconds: walks, gestures and pauses take their time, and lines wait for a player.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The seconds that passed.</param>
    void Advance(ISimContext context, float seconds);

    /// <summary>Takes a player's answer to the scene: on to the next line, or a gesture in reply to a question.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="text">What they chose.</param>
    void Continue(ISimContext context, PlayerState player, string text);

    /// <summary>Tells whether a villager is in a scene.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when they are, and so have no time for anything else.</returns>
    bool Busy(ISimContext context, string villager);

    /// <summary>Picks the small talk a villager makes around one task's event, which differs from day to day and from task to task but is the same for the same two.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="task">The task whose event it is.</param>
    /// <param name="day">Today.</param>
    /// <returns>The chat, or null when the villager has none.</returns>
    ChatInfo? Chat(ICatalog catalog, string villager, string task, int day);
}

/// <inheritdoc />
internal sealed class Cinema(IMovement movement, ISkills skills) : ICinema
{
    private readonly Dictionary<string, (float X, float Y)> goals = [];
    private readonly Dictionary<string, float> stuck = [];
    private readonly string[] emotes = ["wave", "heart", "laugh", "lookout", "dance"];
    private readonly string[] labels = ["Wave", "Heart", "Laugh", "Look out", "Dance"];
    private readonly float[] lasts = [2f, 2.2f, 2.4f, 1.8f, 3.6f];
    private readonly float pace = 2.8f;
    private readonly float gather = 7f;

    /// <inheritdoc />
    public bool Begin(ISimContext context, PlayerState starter, SceneRun run)
    {
        if (context.State.Scene is not null || !context.State.Villagers.TryGetValue(run.Villager, out VillagerState? teller))
        {
            return false;
        }

        List<PlayerState> present = run.Personal ? [starter] : [.. context.Active.Where(other => other.Conversation is null && other.Activity != PlayerActivity.Downed && !(other.Activity == PlayerActivity.Sleeping && other.Resting))];

        if (!present.Contains(starter))
        {
            present.Add(starter);
        }

        if (!run.Personal && present.Any(other => other.Map != teller.Map || MathF.Abs(other.X - teller.X) > gather || MathF.Abs(other.Y - teller.Y) > gather))
        {
            context.Toast(starter.Id, $"{context.Catalog.Villager(run.Villager)!.Name} waits for everyone to be here.");
            return true;
        }

        VillagerInfo info = context.Catalog.Villager(run.Villager)!;
        List<BeatInfo> beats = Prepare(context, run, info, starter);
        string[] named = [.. beats.SelectMany(Names).Where(who => who.Length > 0 && who != "you" && who != run.Villager).Distinct()];

        run.Cast = [.. named.Where(id => context.State.Villagers.TryGetValue(id, out VillagerState? other) && other.Arrived && other.Map == teller.Map && other.Following is null
            && !context.State.Supper.Holds(id) && !context.State.Seek.Holds(id) && MathF.Abs(other.X - teller.X) < 40 && MathF.Abs(other.Y - teller.Y) < 40
            && !context.Active.Any(player => player.Conversation?.Villager == id))];
        run.Beats = [.. beats.Where(beat => Keeps(beat, [run.Villager, .. run.Cast])).Select(beat => Present(beat, [run.Villager, .. run.Cast]))];
        run.Players = [.. present.Select(player => player.Id)];
        (run.Map, run.X, run.Y) = (teller.Map, teller.X, teller.Y);
        (run.Step, run.Branch, run.Sub, run.Clock, run.Started) = (-1, -1, 0, 0, false);

        foreach (PlayerState player in present)
        {
            player.Moving = false;
            player.Visiting = run.Villager;
            player.Conversation = new Conversation { Villager = run.Villager, Staged = true };
        }

        teller.Moving = false;
        context.State.Scene = run;
        goals.Clear();
        stuck.Clear();
        return true;
    }

    /// <inheritdoc />
    public void Advance(ISimContext context, float seconds)
    {
        SceneRun? run = context.State.Scene;

        foreach (PlayerState lost in context.State.Players.Values.Where(player => player.Conversation is { Staged: true } && (run is null || !run.Players.Contains(player.Id))))
        {
            lost.Conversation = null;
            lost.Visiting = null;
        }

        if (run is null)
        {
            return;
        }

        List<PlayerState> here = Here(context, run);

        if (here.Count == 0 || !context.State.Villagers.ContainsKey(run.Villager))
        {
            Release(context, run, here);
            return;
        }

        run.Players = [.. here.Select(player => player.Id)];
        run.Clock += seconds;

        if (!run.Started)
        {
            Enter(context, run, here);
            return;
        }

        if (Done(context, run, here, seconds))
        {
            Next(context, run, here);
        }
    }

    /// <inheritdoc />
    public void Continue(ISimContext context, PlayerState player, string text)
    {
        if (context.State.Scene is not { } run || !run.Players.Contains(player.Id) || !run.Started || Current(run) is not { } beat)
        {
            return;
        }

        if (beat.Kind == BeatKind.Say && text == "Continue")
        {
            Next(context, run, Here(context, run));
            return;
        }

        if (beat.Kind != BeatKind.Ask)
        {
            return;
        }

        int index = beat.Options.ToList().FindIndex(option => labels[Array.IndexOf(emotes, option.Emote)] == text);

        if (index < 0)
        {
            return;
        }

        Gesture(context, player.Id, run.Map, player.X, player.Y, beat.Options[index].Emote);

        if (beat.Options[index].Warm)
        {
            run.Warm++;
        }

        if (beat.Options[index].Outcome is { Length: > 0 } outcome)
        {
            run.Outcomes.AddRange(outcome.Split(';'));
        }

        run.Branch = index;
        run.Sub = 0;
        run.Clock = 0;
        run.Started = false;

        if (beat.Options[index].Then.Count == 0)
        {
            Next(context, run, Here(context, run));
        }
    }

    /// <inheritdoc />
    public bool Busy(ISimContext context, string villager)
        => context.State.Scene is { } run && (run.Villager == villager || run.Cast.Contains(villager));

    private List<PlayerState> Here(ISimContext context, SceneRun run)
        => [.. run.Players.Select(id => context.State.Players.GetValueOrDefault(id)).OfType<PlayerState>().Where(player => context.Active.Contains(player) && player.Conversation is { Staged: true } && player.Map == run.Map)];

    private BeatInfo? Current(SceneRun run)
        => run.Step < 0 || run.Step >= run.Beats.Count ? null : run.Branch >= 0 && run.Beats[run.Step].Options.Count > run.Branch ? run.Sub < run.Beats[run.Step].Options[run.Branch].Then.Count ? run.Beats[run.Step].Options[run.Branch].Then[run.Sub] : null : run.Beats[run.Step];

    private IEnumerable<string> Names(BeatInfo beat)
        => new[] { beat.Who }.Concat(beat.Options.SelectMany(option => option.Then.SelectMany(Names)));

    // Beats of a villager who is not there are dropped, so that a scene reads on without them.
    private bool Keeps(BeatInfo beat, List<string> cast)
        => beat.Who.Length == 0 || beat.Who == "you" || cast.Contains(beat.Who);

    private BeatInfo Present(BeatInfo beat, List<string> cast)
        => beat with { Options = [.. beat.Options.Select(option => option with { Then = [.. option.Then.Where(then => Keeps(then, cast)).Select(then => Present(then, cast))] })] };

    private void Enter(ISimContext context, SceneRun run, List<PlayerState> here)
    {
        run.Started = true;
        run.Clock = 0;
        goals.Clear();
        stuck.Clear();

        if (run.Step < 0)
        {
            Quiet(here);

            foreach ((string id, int index) in run.Players.Select((id, index) => (id, index)))
            {
                Aim($"p:{id}", run, context, Spread(run, index, 0, 1.5f));
            }

            foreach ((string id, int index) in run.Cast.Select((id, index) => (id, index)))
            {
                Aim($"v:{id}", run, context, (run.X + (index % 2 == 0 ? 2f : -2f), run.Y + 0.5f + (0.7f * (index / 2))));
            }

            return;
        }

        if (Current(run) is not { } beat)
        {
            Next(context, run, here);
            return;
        }

        switch (beat.Kind)
        {
            case BeatKind.Say:
                run.Said = beat.Text;
                run.Speaker = beat.Who == run.Villager ? "" : beat.Who;
                VillagerState speaker = context.State.Villagers[beat.Who];
                PlayerState first = here[0];
                speaker.Facing = Direction.Heading(first.X - speaker.X, first.Y - speaker.Y);

                foreach (PlayerState player in here)
                {
                    player.Facing = Direction.Heading(speaker.X - player.X, speaker.Y - player.Y);
                    Show(context, player, beat.Text, run.Speaker, ["Continue"]);
                }

                break;
            case BeatKind.Ask:
                foreach (PlayerState player in here)
                {
                    Show(context, player, run.Said, run.Speaker, [.. beat.Options.Select(option => labels[Array.IndexOf(emotes, option.Emote)])]);
                }

                break;
            case BeatKind.Emote:
                Quiet(here);
                Perform(context, run, here, beat.Who, beat.Text);
                break;
            case BeatKind.Notice:
                Quiet(here);

                foreach (PlayerState player in here)
                {
                    context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = beat.Text });
                }

                break;
            case BeatKind.Spark:
                Quiet(here);

                foreach ((string map, float x, float y) in Actors(context, run, here, beat.Who).Select(actor => (run.Map, actor.X, actor.Y)))
                {
                    context.Effect(beat.Text, map, x, y - 1.4f);
                }

                break;
            case BeatKind.Face:
                Quiet(here);

                foreach ((string Key, float X, float Y) actor in Actors(context, run, here, beat.Who))
                {
                    Direction toward = beat.Text switch
                    {
                        "away" => Direction.Up,
                        "you" => Direction.Heading(here.Average(player => player.X) - actor.X, here.Average(player => player.Y) - actor.Y),
                        _ => context.State.Villagers.TryGetValue(beat.Text, out VillagerState? other) ? Direction.Heading(other.X - actor.X, other.Y - actor.Y) : Direction.Down,
                    };

                    Turn(context, actor.Key, toward);
                }

                break;
            case BeatKind.Walk:
                Quiet(here);

                foreach ((string Key, float X, float Y) actor in Actors(context, run, here, beat.Who))
                {
                    int index = actor.Key.StartsWith("p:", StringComparison.Ordinal) ? run.Players.IndexOf(actor.Key[2..]) : 0;
                    Aim(actor.Key, run, context, Spread(run, index, beat.X, beat.Y, actor.Key.StartsWith("p:", StringComparison.Ordinal)));
                }

                break;
            default:
                Quiet(here);
                break;
        }
    }

    private bool Done(ISimContext context, SceneRun run, List<PlayerState> here, float seconds)
    {
        if (run.Step < 0)
        {
            return Walked(context, run, here, seconds, 8f);
        }

        if (Current(run) is not { } beat)
        {
            return true;
        }

        return beat.Kind switch
        {
            BeatKind.Emote => run.Clock >= lasts[Math.Max(0, Array.IndexOf(emotes, beat.Text))],
            BeatKind.Spark => run.Clock >= 0.9f,
            BeatKind.Face => run.Clock >= 0.35f,
            BeatKind.Pause => run.Clock >= beat.Seconds,
            BeatKind.Walk => Walked(context, run, here, seconds, 7f),
            BeatKind.Say or BeatKind.Ask => false,
            _ => true,
        };
    }

    // Everyone with somewhere to be steps toward it, and when all are there, or the way is blocked or takes too long, they are put there.
    private bool Walked(ISimContext context, SceneRun run, List<PlayerState> here, float seconds, float limit)
    {
        MapState map = context.State.Maps[run.Map];
        bool arrived = true;

        foreach ((string key, (float gx, float gy)) in goals.ToList())
        {
            (float x, float y, Action<float, float, Direction, bool> set) = Handle(context, key);
            float dx = gx - x;
            float dy = gy - y;
            float distance = MathF.Sqrt((dx * dx) + (dy * dy));

            if (distance < 0.1f)
            {
                set(gx, gy, Direction.Down, false);
                (x, y) = (gx, gy);
                goals.Remove(key);
                continue;
            }

            float step = MathF.Min(distance, pace * seconds);
            (float nx, float ny) = movement.Move(map, x, y, dx / distance * step, dy / distance * step, close: true);
            bool moved = MathF.Abs(nx - x) + MathF.Abs(ny - y) > step * 0.2f;
            stuck[key] = moved ? 0 : stuck.GetValueOrDefault(key) + seconds;

            if (stuck[key] > 0.8f || run.Clock > limit)
            {
                set(gx, gy, Direction.Heading(dx, dy), false);
                goals.Remove(key);
                continue;
            }

            set(nx, ny, Direction.Heading(dx, dy), true);
            arrived = false;
        }

        return arrived;
    }

    private void Next(ISimContext context, SceneRun run, List<PlayerState> here)
    {
        if (run.Step < 0)
        {
            run.Step = 0;
        }
        else if (run.Branch >= 0)
        {
            run.Sub++;

            if (run.Sub >= run.Beats[run.Step].Options[run.Branch].Then.Count)
            {
                (run.Branch, run.Sub) = (-1, 0);
                run.Step++;
            }
        }
        else
        {
            run.Step++;
        }

        run.Clock = 0;
        run.Started = false;
        Settle(context, run, here);

        if (run.Step >= run.Beats.Count)
        {
            Finish(context, run, here);
        }
    }

    // Whoever was walking stands still when the walk is over.
    private void Settle(ISimContext context, SceneRun run, List<PlayerState> here)
    {
        foreach (PlayerState player in here)
        {
            player.Moving = false;
        }

        foreach (VillagerState villager in new[] { run.Villager }.Concat(run.Cast).Select(id => context.State.Villagers.GetValueOrDefault(id)).OfType<VillagerState>())
        {
            villager.Moving = false;
        }
    }

    private void Finish(ISimContext context, SceneRun run, List<PlayerState> here)
    {
        WorldFacts world = context.State.World;
        VillagerState teller = context.State.Villagers[run.Villager];

        switch (run.Kind)
        {
            case SceneKind.Lesson:
                world.Lessons[run.Villager] = teller.HomeTier + 1;
                world.Count("lessons");
                break;
            case SceneKind.Task:
                world.Ready.Remove(run.Task);
                world.Tasks.Add(run.Task);
                world.Count("favors");
                break;
            case SceneKind.Bond:
                world.Count("scenes");

                if (here.Count > 0 && run.Warm > 0)
                {
                    Relationship bond = here[0].Relationship(run.Villager);
                    bond.Points = Math.Clamp(bond.Points + (40 * run.Warm), 0, 2500);
                }

                break;
            case SceneKind.Arc:
                if (here.Count > 0)
                {
                    Conclude(context, run, here[0]);
                }

                break;
            case SceneKind.Occasion:
                if (here.Count > 0)
                {
                    Attend(context, run, here[0]);
                }

                break;
        }

        Release(context, run, here);
        context.Effect("heart", teller.Map, teller.X, teller.Y - 1.4f);
        context.Sound("gift", teller.Map, teller.X, teller.Y);
    }

    // What an occasion promises is paid to the one player it was told to, with a little of the host's regard for what was shared.
    private void Attend(ISimContext context, SceneRun run, PlayerState player)
    {
        if (context.Catalog.Folk.Occasions.FirstOrDefault(known => known.Id == run.Task) is not { } occasion)
        {
            return;
        }

        Relationship bond = player.Relationship(run.Villager);
        bond.Points = Math.Clamp(bond.Points + (40 * run.Warm) + 30, 0, 2500);
        ArcInfo host = new() { Villager = run.Villager, Title = occasion.Title, Scenes = [] };

        foreach (string reward in occasion.Rewards.Concat(run.Outcomes))
        {
            Reward(context, player, host, reward);
        }
    }

    // The scene of a story is marked seen, and what the answers given earned is handed over, all to the one player it was told to.
    private void Conclude(ISimContext context, SceneRun run, PlayerState player)
    {
        WorldFacts world = context.State.World;
        SagaInfo? saga = context.Catalog.Tales.Sagas.FirstOrDefault(known => known.Scenes.Any(scene => scene.Id == run.Task));
        ArcInfo? arc = saga is null ? context.Catalog.Arcs.FirstOrDefault(known => known.Villager == run.Villager) : new ArcInfo { Villager = run.Villager, Title = saga.Title, Scenes = saga.Scenes };
        string key = saga?.Key ?? run.Villager;
        int index = arc?.Scenes.ToList().FindIndex(scene => scene.Id == run.Task) ?? -1;

        if (arc is null || index < 0)
        {
            return;
        }

        Relationship bond = player.Relationship(run.Villager);
        bond.Points = Math.Clamp(bond.Points + (40 * run.Warm), 0, 2500);
        int done = arc.Scenes.After(index);
        player.Arcs[key] = Math.Max(player.Arcs.GetValueOrDefault(key), done);
        world.Count(saga is null ? "arc_scenes" : "saga_scenes");

        foreach (string outcome in run.Outcomes)
        {
            Reward(context, player, arc, outcome);
        }

        if (done == arc.Scenes.Count && saga is null && world.Told.Add(run.Villager))
        {
            world.Count("arcs_told");
        }
        else if (done == arc.Scenes.Count && saga is not null && world.Total($"fact_{key}_told") == 0)
        {
            world.Totals[$"fact_{key}_told"] = 1;
            world.Count("sagas_told");
        }
    }

    private void Reward(ISimContext context, PlayerState player, ArcInfo arc, string outcome)
    {
        string[] parts = outcome.Split(':');
        WorldFacts world = context.State.World;

        switch (parts[0])
        {
            case "item":
                context.Give(player, parts[1], parts.Length > 2 ? int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture) : 1);
                break;
            case "points":
                Relationship bond = player.Relationship(arc.Villager);
                bond.Points = Math.Clamp(bond.Points + int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture), 0, 2500);
                break;
            case "skill":
                skills.Practice(context, player, Enum.Parse<SkillKind>(parts[1], true), int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture));
                break;
            case "lore" when world.Lore.Add(parts[1]):
                world.Count("lore");
                context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Lore Found" });
                break;
            case "recipe" when world.Taught.Add(parts[1]):
                context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Recipe Learned" });
                break;
            case "fact":
                world.Totals["fact_" + parts[1]] = 1;
                break;
            case "rep":
                world.Count("rep_" + parts[1], int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture));
                break;
            case "gold":
                world.Money += int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                break;
            case "stock" when world.Stocked.Add($"{arc.Villager}:{parts[1]}"):
                context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Ware Stocked" });
                break;
        }
    }

    private void Release(ISimContext context, SceneRun run, List<PlayerState> here)
    {
        foreach (PlayerState player in run.Players.Select(id => context.State.Players.GetValueOrDefault(id)).OfType<PlayerState>())
        {
            player.Conversation = null;
            player.Visiting = null;
            player.Moving = false;
        }

        Settle(context, run, here);
        context.State.Scene = null;
        goals.Clear();
        stuck.Clear();
    }

    private void Quiet(List<PlayerState> here)
    {
        foreach (PlayerState player in here)
        {
            player.Conversation!.Line = "";
            player.Conversation.Speaker = "";
            player.Conversation.Choices = [];
        }
    }

    private void Show(ISimContext context, PlayerState player, string line, string speaker, List<string> choices)
    {
        player.Conversation!.Line = line;
        player.Conversation.Speaker = speaker;
        player.Conversation.Choices = choices;
        player.Conversation.Ticket = context.State.World.NextId++;
    }

    private (float X, float Y) Spread(SceneRun run, int index, float x, float y, bool player = true)
        => (run.X + x + (player ? (index - ((run.Players.Count - 1) / 2f)) * 0.9f : 0), run.Y + y);

    private void Aim(string key, SceneRun run, ISimContext context, (float X, float Y) wanted)
    {
        MapState map = context.State.Maps[run.Map];
        Cell cell = new((int)MathF.Floor(wanted.X), (int)MathF.Floor(wanted.Y));
        Cell open = map.Contains(cell) ? map.OpenNear(cell) : map.OpenNear(new Cell(Math.Clamp(cell.X, 0, map.Width - 1), Math.Clamp(cell.Y, 0, map.Height - 1)));
        goals[key] = open == cell ? wanted : (open.X + 0.5f, open.Y + 0.6f);
    }

    private List<(string Key, float X, float Y)> Actors(ISimContext context, SceneRun run, List<PlayerState> here, string who)
        => who == "you" ? [.. here.Select(player => ($"p:{player.Id}", player.X, player.Y))] : context.State.Villagers.TryGetValue(who, out VillagerState? villager) ? [($"v:{who}", villager.X, villager.Y)] : [];

    private (float X, float Y, Action<float, float, Direction, bool> Set) Handle(ISimContext context, string key)
    {
        if (key.StartsWith("p:", StringComparison.Ordinal))
        {
            PlayerState player = context.State.Players[key[2..]];
            return (player.X, player.Y, (x, y, facing, moving) => (player.X, player.Y, player.Facing, player.Moving) = (x, y, moving ? facing : player.Facing, moving));
        }

        VillagerState villager = context.State.Villagers[key[2..]];
        return (villager.X, villager.Y, (x, y, facing, moving) => (villager.X, villager.Y, villager.Facing, villager.Moving) = (x, y, moving ? facing : villager.Facing, moving));
    }

    private void Turn(ISimContext context, string key, Direction facing)
    {
        if (key.StartsWith("p:", StringComparison.Ordinal))
        {
            context.State.Players[key[2..]].Facing = facing;
            return;
        }

        context.State.Villagers[key[2..]].Facing = facing;
    }

    private void Perform(ISimContext context, SceneRun run, List<PlayerState> here, string who, string emote)
    {
        if (who == "you")
        {
            foreach (PlayerState player in here)
            {
                Gesture(context, player.Id, run.Map, player.X, player.Y, emote);
            }

            return;
        }

        if (context.State.Villagers.TryGetValue(who, out VillagerState? villager))
        {
            Gesture(context, $"v:{villager.Id}", run.Map, villager.X, villager.Y, emote);
        }
    }

    /// <inheritdoc />
    public ChatInfo? Chat(ICatalog catalog, string villager, string task, int day)
    {
        List<ChatInfo> chats = [.. catalog.Chats.Where(known => known.Villager == villager)];
        int seed = 17;

        foreach (char letter in task)
        {
            seed = unchecked((seed * 31) + letter);
        }

        return chats.Count == 0 ? null : chats[(int)((uint)(seed + day) % (uint)chats.Count)];
    }

    private void Gesture(ISimContext context, string who, string map, float x, float y, string emote)
        => context.Events.Add(new SimEvent { Kind = SimEventKind.Emote, Text = who, Value = Math.Max(0, Array.IndexOf(emotes, emote)), Map = map, X = x, Y = y });

    // What is told, with what the game fills in at the places the writer left for it, and a scene made up when none was written.
    private List<BeatInfo> Prepare(ISimContext context, SceneRun run, VillagerInfo info, PlayerState starter)
    {
        string who = run.Villager;
        List<BeatInfo> beats = [.. (context.Catalog.Play(run.Play)?.Beats ?? Generic(context, run, info)).Select(beat => Told(context, beat, starter)).OfType<BeatInfo>()];
        List<BeatInfo> shown = [];

        foreach (BeatInfo beat in beats)
        {
            switch (beat.Kind)
            {
                case BeatKind.Teach:
                    if (run.Lessons)
                    {
                        string first = run.Play.EndsWith("_intro", StringComparison.Ordinal) ? $"I'll teach you how to make {info.Lesson}." : $"There is more I can show you about making {info.Lesson}.";
                        shown.Add(new BeatInfo { Kind = BeatKind.Say, Who = who, Text = first });
                        shown.AddRange(run.Notices.Select(notice => new BeatInfo { Kind = BeatKind.Notice, Text = notice }));
                    }

                    break;
                case BeatKind.Result:
                    shown.Add(new BeatInfo { Kind = BeatKind.Say, Who = who, Text = run.Result });
                    shown.AddRange(run.Notices.Select(notice => new BeatInfo { Kind = BeatKind.Notice, Text = notice }));
                    break;
                default:
                    shown.Add(beat);
                    break;
            }
        }

        if (run.Kind == SceneKind.Task && !beats.Any(beat => beat.Kind == BeatKind.Result) && shown.Count > 0)
        {
            shown.Insert(shown.Count - 1, new BeatInfo { Kind = BeatKind.Say, Who = who, Text = run.Result });
            shown.InsertRange(shown.Count - 1, run.Notices.Select(notice => new BeatInfo { Kind = BeatKind.Notice, Text = notice }));
        }

        if (run.Songs.Count > 0)
        {
            int near = Math.Max(0, shown.Count - 1);
            shown.Insert(near, new BeatInfo { Kind = BeatKind.Say, Who = who, Text = run.Songs.Count == 1 ? "There is a song I would like to teach you." : "There are some songs I would like to teach you." });
            shown.Insert(near + 1, new BeatInfo { Kind = BeatKind.Notice, Text = run.Songs.Count == 1 ? "Song Learned" : "Songs Learned" });
        }

        return shown;
    }

    // A beat the farmer's deeds rule out is left out, and what the rest say is filled in with what the farmer is doing.
    private BeatInfo? Told(ISimContext context, BeatInfo beat, PlayerState starter)
    {
        VillagerState? speaker = context.State.Villagers.GetValueOrDefault(beat.Who);

        if (beat.Needs.Count > 0 && !context.Holds(starter, speaker, beat.Needs))
        {
            return null;
        }

        return beat with
        {
            Text = beat.Kind == BeatKind.Say ? context.Fill(beat.Text, starter, speaker) : beat.Text,
            Options = [.. beat.Options.Select(option => option with { Then = [.. option.Then.Select(then => Told(context, then, starter)).OfType<BeatInfo>()] })],
        };
    }

    private List<BeatInfo> Generic(ISimContext context, SceneRun run, VillagerInfo info)
    {
        string who = run.Villager;
        ChatInfo? chat = Chat(context.Catalog, who, run.Task, context.State.World.Day);
        BeatInfo Say(string text)
            => new() { Kind = BeatKind.Say, Who = who, Text = text };
        BeatInfo Emote(string by, string gesture)
            => new() { Kind = BeatKind.Emote, Who = by, Text = gesture };

        switch (run.Kind)
        {
            case SceneKind.Lesson when run.Play.EndsWith("_intro", StringComparison.Ordinal):
                return
                [
                    Say($"Hello, I am {info.Name}, the {info.Role.ToLowerInvariant()}. {info.Story}"),
                    Emote(who, "wave"),
                    Say("I will do what I can for this place, and for you."),
                    new BeatInfo { Kind = BeatKind.Teach },
                    Emote("you", "heart"),
                    Say("Come and find me whenever you need something."),
                ];
            case SceneKind.Lesson:
                return
                [
                    Say("Now that my home is finished, I can show you more."),
                    new BeatInfo { Kind = BeatKind.Teach },
                    Say("That is all for now."),
                ];
            case SceneKind.Task:
                return
                [
                    Say(chat?.Opening ?? $"Thank you all for coming, {info.Name} here."),
                    Emote(who, "wave"),
                    new BeatInfo { Kind = BeatKind.Result },
                    Emote("you", "heart"),
                    Say(chat?.Closing ?? "Now, back to it."),
                ];
            default:
                int level = int.TryParse(run.Play[^1..], out int parsed) ? parsed : 1;
                return
                [
                    .. Words(context, info, level).Select(Say),
                    Emote(who, "heart"),
                    Say("Thank you for knowing me."),
                ];
        }
    }

    private List<string> Words(ISimContext context, VillagerInfo info, int level)
        => level switch
        {
            1 => ["Thank you. I do not say this to everyone, but I am glad you came by.", "We are not strangers now. Come and talk whenever you like."],
            2 => ["You have become a friend to me. I mean that.", $"A friend should know what I love: {string.Join(", ", info.Loved.Select(item => context.Catalog.Items[item].Name.ToLowerInvariant()))}."],
            3 => ["I trust you, and I do not say that lightly.", $"Here is how I am, more or less: {info.Personality}"],
            4 => ["There are few I would tell this to.", $"This is my history, plainly: {info.Backstory}"],
            _ => ["You have been with me through everything.", "I would trust you with anything."],
        };
}
