namespace Markwardt.TownSim;

/// <summary>The AI agent that directs the world and speaks for its people.</summary>
internal interface IAiStoryteller : IAsyncDisposable
{
    /// <summary>Lets the director plan a day, acting through its tools.</summary>
    /// <param name="cancellation">Gives up.</param>
    /// <returns>A task for the end of the planning.</returns>
    Task PlanDay(CancellationToken cancellation = default);

    /// <summary>Lets the director answer something that happened.</summary>
    /// <param name="happening">What happened.</param>
    /// <param name="cancellation">Gives up.</param>
    /// <returns>A task for the end of the reaction.</returns>
    Task React(string happening, CancellationToken cancellation = default);

    /// <summary>Speaks for a villager.</summary>
    /// <param name="request">The talk.</param>
    /// <param name="cancellation">Gives up.</param>
    /// <returns>The answer.</returns>
    Task<DialogueReply> Talk(TalkRequest request, CancellationToken cancellation = default);

    /// <summary>Makes storytellers.</summary>
    internal interface IFactory
    {
        /// <summary>Makes the storyteller of one game.</summary>
        /// <param name="world">The way into the game.</param>
        /// <param name="settings">The host's choice of AI.</param>
        /// <param name="folder">Where the AI keeps this game's files.</param>
        /// <returns>The storyteller, or null when the AI is off.</returns>
        IAiStoryteller? Create(IStoryWorld world, AiSettings settings, string folder);
    }

    /// <inheritdoc />
    internal sealed class Factory(IPrompter prompter, IDirectorActions actions, IWorldDigest digest) : IFactory
    {
        /// <inheritdoc />
        public IAiStoryteller? Create(IStoryWorld world, AiSettings settings, string folder)
            => settings.Provider == AiProvider.Off ? null : new AiStoryteller(prompter, actions, digest, world, settings, folder);
    }
}

/// <inheritdoc />
internal sealed class AiStoryteller(IPrompter prompter, IDirectorActions actions, IWorldDigest digest, IStoryWorld world, AiSettings settings, string folder) : IAiStoryteller
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private readonly SemaphoreSlim turn = new(1, 1);
    private readonly Dictionary<string, IPromptSession> voices = [];
    private readonly List<string> recent = [];
    private readonly ConcurrentDictionary<string, SemaphoreSlim> speaking = new();
    private readonly Lock sessions = new();
    private IPromptSession? director;
    // The day the turn now running was planned from.
    private int? thinking;
    private bool closed;

    /// <inheritdoc />
    public Task PlanDay(CancellationToken cancellation = default)
        => Ask(state => "A new day begins. Here is the world: " + state + "\nPlan it with your tools: decide where each resident spends the morning, the afternoon and the evening, in places that fit their character, the weather, their mood and recent events (each phase lasts a few hours of the running clock, so each place is where they will be for a good while); "
            + "add one or two bits of life (a speech bubble, a letter, an encounter or happening, tomorrow's weather, rarely a festival); and welcome a newcomer if one can arrive and the moment feels right. "
            + "Finish with one sentence on what you did.", cancellation);

    /// <inheritdoc />
    public Task React(string happening, CancellationToken cancellation = default)
        => Ask(state => "This just happened: " + happening + "\nThe world now: " + state + "\nIf it deserves a response, make a small one with your tools (a bubble, a changed schedule, a letter). If not, do nothing. Be brief.", cancellation);

    /// <inheritdoc />
    public async Task<DialogueReply> Talk(TalkRequest request, CancellationToken cancellation = default)
    {
        (object input, string persona, string? stored) = await world.Run(context =>
        {
            Claim(context);
            VillagerInfo info = context.Catalog.Villager(request.Villager)!;
            string text = $"You are {info.Name}, the {info.Role.ToLowerInvariant()} in a cozy farming village game where fantasy meets steam, in a valley over the ruins of the Aurel, an ancient people who built in brass. Personality: {info.Personality} History: {info.Backstory} What you offer: {info.Offers} "
                + $"You love: {string.Join(", ", info.Loved)}. You dislike: {string.Join(", ", info.Disliked)}. "
                + "Stay in character always and never mention being an AI or a game. Speak in one to three short sentences, under 220 characters, in plain words without emoji or long dashes. "
                + "Offer two or three short, different things the player might say back (none if the talk has run its course). "
                + "Affinity is how the exchange warmed your regard, from 0 (cool) to 15 (touching); ordinary chat is 0 to 5, and no talk ever lowers it. Be reserved with strangers and warmer as hearts grow; romance only grows slowly and only if the player is kind. "
                + "Put anything worth recalling later in memory, otherwise leave it empty. Do not use tools.";
            return (digest.Talk(context, request), text, context.State.Villagers[request.Villager].SessionId);
        }, cancellation);

        // One answer at a time for each villager, since two players may talk to the same one.
        SemaphoreSlim speech = speaking.GetOrAdd(request.Villager, _ => new SemaphoreSlim(1, 1));
        bool queued = speech.CurrentCount == 0;

        try
        {
            await speech.WaitAsync(cancellation);
        }
        catch (OperationCanceledException)
        {
            throw new StillSpeakingException();
        }

        try
        {
            // A talk walked away from while it waited its turn is not worth the asking.
            if (!await world.Run(context => context.State.Players.GetValueOrDefault(request.Player)?.Conversation?.Ticket == request.Ticket, cancellation))
            {
                return new DialogueReply { Line = "" };
            }

            IPromptSession session = await Voice(request.Villager, persona, stored, cancellation);

#pragma warning disable IL2026, IL3050
            return await session.Request<DialogueReply>(input, cancellation: cancellation);
#pragma warning restore IL2026, IL3050
        }
        catch (OperationCanceledException) when (queued && cancellation.IsCancellationRequested)
        {
            // Most of its patience went on waiting its turn, which is no fault of the AI's.
            throw new StillSpeakingException();
        }
        finally
        {
            speech.Release();
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        // Disposed at once: a game that is closing must not wait for the AI to finish a thought.
        lock (sessions)
        {
            closed = true;
            director?.Dispose();

            foreach (IPromptSession voice in voices.Values)
            {
                voice.Dispose();
            }

            voices.Clear();
            director = null;
        }

        await Task.CompletedTask;
    }

    // Closing does not wait for the AI, so a conversation may finish opening afterwards; it is closed here.
    private void Keep(IPromptSession session, Action keep)
    {
        lock (sessions)
        {
            if (closed)
            {
                session.Dispose();
                throw new OperationCanceledException("The game has closed.");
            }

            keep();
        }
    }

    // A conversation stays with the tool and model it began with, so after a change of AI the stored ones are dropped.
    private void Claim(ISimContext context)
    {
        string signature = settings.Provider == AiProvider.Local ? $"{settings.Provider}|{settings.LocalServer}|{settings.LocalModel}" : settings.Provider.ToString();

        if (context.State.World.AiSignature == signature)
        {
            return;
        }

        context.State.World.AiSignature = signature;
        context.State.World.DirectorSessionId = null;

        foreach (VillagerState villager in context.State.Villagers.Values)
        {
            villager.SessionId = null;
        }
    }

    // The director is one conversation, so a new day waits for a reaction still being made.
    private async Task Ask(Func<string, string> prompt, CancellationToken cancellation = default)
    {
        await turn.WaitAsync(cancellation);

        try
        {
            // The limit is on the turn itself, so that waiting for the one before it is not counted against it.
            using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(TimeSpan.FromMinutes(4));
            IPromptSession session = await Director(limit.Token);
            string state = await world.Run(context =>
            {
                thinking = context.State.World.Day;
                return digest.World(context);
            }, limit.Token);
            await session.Request(prompt(state), cancellation: limit.Token);
        }
        finally
        {
            turn.Release();
        }
    }

    private async Task<IPromptSession> Director(CancellationToken cancellation = default)
    {
        await gate.WaitAsync(cancellation);

        try
        {
            if (director is not null)
            {
                return director;
            }

            string? stored = await world.Run(context =>
            {
                Claim(context);
                return context.State.World.DirectorSessionId;
            }, cancellation);
            IPromptSession session = await Open(stored, "director", cancellation);
            session.Configuration.Capability = PromptCapability.Balanced;
            session.Configuration.Effort = PromptEffort.Low;
            session.Configuration.Instructions =
                "You are the unseen director of a cozy, cooperative farming village game where fantasy meets steam: spirits, monsters and old shrines stand beside brass, boilers, clockwork and airships. Players farm, keep animals, craft, mine, fish, fight and befriend villagers as their settlement grows. "
                + "Long ago an advanced people called the Aurel built here. Their ruins, the Undervault, lie under the forest behind a brass hatch; players explore them, sketch the old machines and have villagers build them anew as great works for the settlement. Only the players do that; the world describes how far they have come, and you may speak of the Aurel with wonder, but do not invent what their machines can do. "
                + "You shape its life: villager schedules, small events, letters, encounters and weather. You act only through your tools, which enforce the rules; read their answers. "
                + "The day runs on a clock from 6 am to bed time, in three parts, morning, afternoon and evening, and villagers follow timed schedules of stretches of an hour or two; you cannot move time on or hurry it, but you may speak of the time of day, such as dawn, midday, dusk or night. "
                + "Some things only the players set going and run themselves: the tavern supper, the warden's arena, the sewing circle's dyes, the Valley Show, the birds at feeders, the lost books, and Lantern Night with its fireworks and kites. The world describes how they stand; you may mention them in a letter or a bubble, but you cannot start or change them. "
                + "The world lists its whole cast: keep their names and trades straight, and do not invent other named villagers. Keep it warm, surprising and coherent: build on past events and relationships, vary your ideas, never overwhelm the players. Write in plain words without emoji or long dashes.";

            foreach (PromptTool tool in Tools())
            {
                session.Transient.Tools.Add(tool);
            }

            Keep(session, () => director = session);
            string id = session.Id;
            await world.Run(context => context.State.World.DirectorSessionId = id, cancellation);
            return session;
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<IPromptSession> Voice(string villager, string persona, string? stored, CancellationToken cancellation = default)
    {
        await gate.WaitAsync(cancellation);

        try
        {
            IPromptSession? session;

            lock (sessions)
            {
                voices.TryGetValue(villager, out session);
            }

            if (session is null)
            {
                // Each session keeps a process running, so only the few talked to lately stay open; none is closed mid-answer.
                lock (sessions)
                {
                    while (voices.Count >= 3 && recent.FirstOrDefault(id => speaking[id].CurrentCount > 0) is { } oldest)
                    {
                        recent.Remove(oldest);

                        if (voices.Remove(oldest, out IPromptSession? closing))
                        {
                            closing.Dispose();
                        }
                    }
                }

                session = await Open(stored, villager, cancellation);
                session.Configuration.Capability = PromptCapability.Fast;
                session.Configuration.Effort = PromptEffort.Low;
                Keep(session, () => voices[villager] = session);
                string id = session.Id;
                await world.Run(context => context.State.Villagers[villager].SessionId = id, cancellation);
            }

            session.Configuration.Instructions = persona;
            recent.Remove(villager);
            recent.Add(villager);
            return session;
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<IPromptSession> Open(string? stored, string role, CancellationToken cancellation = default)
    {
        if (stored is not null)
        {
            try
            {
                return await prompter.Load(stored, cancellation);
            }
            catch (Exception failure) when (failure is PromptSessionException or PromptSessionNotFoundException or DirectoryNotFoundException)
            {
                // The stored conversation is gone, so a new one starts; the villager's memories live in the save.
            }
        }

        string workspace = Path.Combine(folder, role);
        Directory.CreateDirectory(workspace);
        PromptSetup setup = settings.Provider switch
        {
            AiProvider.Codex => new CodexSetup { WorkspacePath = workspace },
            AiProvider.Local => new LocalSetup
            {
                WorkspacePath = workspace,
                Overrides = new PromptServerSettings
                {
                    Server = new Uri(settings.LocalServer),
                    Models = PromptCapabilityModels.All(settings.LocalModel),
                },
            },
            _ => new ClaudeSetup { WorkspacePath = workspace },
        };

        return await prompter.Create(setup, cancellation);
    }

    // A turn still running when the players go to bed was planned from the day before, and must not spend the new one's.
    private Task<string> Act(Func<ISimContext, string> action, CancellationToken cancellation = default)
        => world.Run(context => thinking is { } day && day != context.State.World.Day ? "That day is over, so nothing was done." : action(context), cancellation);

    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The game is not trimmed.")]
    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "The game is not compiled ahead of time.")]
    private IEnumerable<PromptTool> Tools()
    {
        yield return PromptTool.Create<NoInput, string>("get_world", "Reads the current state of the world.",
            (_, cancellation) => world.Run(digest.World, cancellation));
        yield return PromptTool.Create<ScheduleInput, string>("set_schedule",
            "Sets where a resident spends the phases of today: each entry names a phase (morning, afternoon or evening), a place and what they do there. Give up to two entries for a phase and the resident spends half of it at each; a phase you leave out keeps its plan, which is a day of timed stretches that get_world shows, some of them spent with other residents. Places: home, work, plaza, pond, farm, tavern, well, market, board, forest_edge, mine_entrance, river_path, ruins_gate, ranch, player_home (spouses only).",
            (input, cancellation) => Act(context => actions.SetSchedule(context, input.Villager,
                [.. input.Entries.Where(entry => entry is not null && Enum.TryParse(entry.Phase, true, out DayPhase _)).Select(entry => new ScheduleEntry { Phase = Enum.Parse<DayPhase>(entry.Phase, true), Place = entry.Place, Activity = entry.Activity })]), cancellation));
        yield return PromptTool.Create<SayInput, string>("say", "Shows a short speech bubble over a resident (under 70 characters).",
            (input, cancellation) => Act(context => actions.Say(context, input.Villager, input.Text), cancellation));
        yield return PromptTool.Create<LetterInput, string>("send_letter", "Mails the players a letter, optionally with a small gift item id such as bread, blackberry or parsnip_seeds.",
            (input, cancellation) => Act(context => actions.SendLetter(context, input.From, input.Text, input.Gift), cancellation));
        yield return PromptTool.Create<EncounterInput, string>("start_encounter",
            "Makes something happen on a map: the settlement, or an area already opened (forest, river, ruins, coast, highlands, marsh, dunes, isle (Gull Isle), frostpeak (the snowbound peak above the highlands), headland (Gannet Head, with the lighthouse, north of the coast), hollow (the steaming hollow of hot pools and a bathhouse, east of the highlands), reef (the sunken reef dived to off Gull Isle), volcano (the lava slopes reached by a causeway from Gull Isle), skyholm (the floating islets the airship's lift balloon goes up to), as listed in areasOpen) or a mine, barrow or Undervault floor listed in floorsToday. Kinds: monsters, treasure, forage, meteor. Count 1 to 5. The text is announced to the players.",
            (input, cancellation) => Act(context => actions.Encounter(context, input.Kind, input.Map, input.Count, input.Text), cancellation));
        yield return PromptTool.Create<HappeningInput, string>("start_happening",
            "Has one of the things that turn up on random days happen in an area: a flush of mushrooms after rain, a wolf pack coming down off Frostpeak, shifting dunes baring buried things. Give the id \"list\" to see which could happen today; each id is then given with its area, and the list also names wayfarers of the open country (a peddler, a stray, a shrine) and multi-day events that could be brought in. They count with encounters toward the 3 a day, and the same one cannot come again for 12 days, or 40 for the rare ones. The players are told by the happening's own text.",
            (input, cancellation) => Act(context => actions.Happening(context, input.Id), cancellation));
        yield return PromptTool.Create<TextInput, string>("report_sail",
            "Has a passing ship leave a letter and a share of island goods at the post, once the settlement has reached the dock of a far island by sea. At most once every 10 days; it counts toward the 3 a day. The text is the news the players see.",
            (input, cancellation) => Act(context => actions.Sighting(context, input.Text), cancellation));
        yield return PromptTool.Create<TextInput, string>("islander_letter",
            "Has someone who has settled at an island outpost write home with a share of their island's goods, once anyone has. At most once every 5 days; it counts toward the 3 a day. The text is the letter, or empty for the writer's own words.",
            (input, cancellation) => Act(context => actions.IslanderLetter(context, input.Text), cancellation));
        yield return PromptTool.Create<FestivalInput, string>("start_festival", "Declares an evening festival today. Rare and special; the 14th and 24th of each season already have one, Lantern Night falls on the 19th of summer, and a small gathering falls on the 9th of spring, the 3rd of summer, the 10th of fall and the 8th of winter. Allowed once every 14 days, before the evening and with at least two villagers here; it mends every player a little.",
            (input, cancellation) => Act(context => actions.Festival(context, input.Name, input.Invitation), cancellation));
        yield return PromptTool.Create<ForecastInput, string>("set_forecast", "Chooses tomorrow's weather: Sunny, Rain, Storm or Snow.",
            (input, cancellation) => Act(context => Enum.TryParse(input.Weather, true, out Weather weather) && Enum.IsDefined(weather) ? actions.SetForecast(context, weather) : "Unknown weather.", cancellation));
        yield return PromptTool.Create<VillagerInput, string>("welcome_villager", "Moves in a newcomer listed in canArriveToday.",
            (input, cancellation) => Act(context => actions.Welcome(context, input.Villager), cancellation));
        yield return PromptTool.Create<TextInput, string>("announce", "Shows a short piece of news to the players.",
            (input, cancellation) => Act(context => actions.Announce(context, input.Text), cancellation));
        yield return PromptTool.Create<BondInput, string>("nudge_bond",
            "Changes what two residents are to one another a little: how is warm, cool, reconcile (for rivals or those at odds) or spark (close friends turning sweet). Needs both to live here; at most twice a day. Read the ties in the world description first.",
            (input, cancellation) => Act(context => actions.NudgeTie(context, input.Villager, input.Other, input.How), cancellation));
        yield return PromptTool.Create<TextInput, string>("seed_rumor",
            "Starts a rumor from a fixed pool among the residents, who then pass it on as they spend the day together. Give the id \"list\" to see which could start now. At most twice a day.",
            (input, cancellation) => Act(context => actions.SeedRumor(context, input.Text), cancellation));
        yield return PromptTool.Create<BondInput, string>("open_quarrel",
            "Has two residents who are rivals or at odds fall out over their written quarrel, for the players to hear out and settle. Only a few can be open at once; the 'how' is ignored.",
            (input, cancellation) => Act(context => actions.OpenQuarrel(context, input.Villager, input.Other), cancellation));
        yield return PromptTool.Create<TextInput, string>("remember", "Writes a story note in the journal so later days can build on it. The day is added for you.",
            (input, cancellation) => Act(context => actions.Remember(context, input.Text), cancellation));
    }
}
