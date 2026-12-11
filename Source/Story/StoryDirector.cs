namespace Markwardt.TownSim;

/// <summary>Keeps the story going on the host: decides when the AI is asked, and covers for it when it cannot answer.</summary>
internal interface IStoryDirector : IAsyncDisposable
{
    /// <summary>Gets what the storyteller is doing, for the pause screen.</summary>
    string Status { get; }

    /// <summary>Starts new work and applies finished work; called every step on the game's thread.</summary>
    /// <param name="simulation">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimulation simulation, float seconds);

    /// <summary>Makes directors.</summary>
    internal interface IFactory
    {
        /// <summary>Makes the director of one game.</summary>
        /// <param name="settings">The host's choice of AI.</param>
        /// <param name="folder">Where the AI keeps this game's files.</param>
        /// <returns>The director.</returns>
        IStoryDirector Create(AiSettings settings, string folder);
    }

    /// <inheritdoc />
    internal sealed class Factory(IScriptedStoryteller scripted, ISocial social, IDirectorActions actions, IAiStoryteller.IFactory storytellers) : IFactory
    {
        /// <inheritdoc />
        public IStoryDirector Create(AiSettings settings, string folder)
        {
            StoryWorld world = new();

            // The day's limits belong to the game being played, not to one left earlier in the same sitting.
            actions.NewDay();
            return new StoryDirector(scripted, social, actions, world, storytellers.Create(world, settings, folder));
        }
    }
}

/// <inheritdoc />
internal sealed class StoryDirector(IScriptedStoryteller scripted, ISocial social, IDirectorActions actions, IStoryWorld world, IAiStoryteller? ai) : IStoryDirector
{
    private readonly CancellationTokenSource closing = new();
    private readonly Queue<string> happenings = new();
    private int failures;
    private float restSeconds;
    private float quietSeconds = 150;
    private float pulseSeconds = 240;
    private bool directing;
    private int seenJournal = -1;
    private string lastEntry = "";
    private string trouble = "";

    /// <summary>Gets or sets the longest a player waits for a villager before the authored line is used.</summary>
    public TimeSpan TalkPatience { get; set; } = TimeSpan.FromSeconds(45);

    /// <inheritdoc />
    public string Status => ai is null ? "AI off: authored story" : trouble.Length > 0 ? "AI unavailable: " + trouble : directing ? "AI is planning" : "AI ready";

    private bool Available => ai is not null && restSeconds <= 0;

    /// <inheritdoc />
    public void Update(ISimulation simulation, float seconds)
    {
        ISimContext context = simulation.Context;
        restSeconds -= seconds;
        quietSeconds -= seconds;
        pulseSeconds -= seconds;

        // Kept in the save, so loading a game does not plan its day a second time.
        if (context.State.World.Day != context.State.World.PlannedDay)
        {
            context.State.World.PlannedDay = context.State.World.Day;
            actions.NewDay();
            scripted.PlanDay(context);

            if (Available)
            {
                Direct(token => ai!.PlanDay(token));
            }
        }

        Notice(context);
        world.Pump(context);

        // What the AI just did is not news to it, or it would go on answering itself.
        Acknowledge(context);

        foreach (TalkRequest request in context.Talks)
        {
            Answer(context, request);
        }

        context.Talks.Clear();
        React();
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await closing.CancelAsync();

        if (ai is not null)
        {
            await ai.DisposeAsync();
        }
    }

    private void Notice(ISimContext context)
    {
        // News written in the journal is what the director gets to react to.
        List<string> journal = context.State.World.Journal;
        string newest = journal.Count > 0 ? journal[^1] : "";

        if (seenJournal >= 0 && newest != lastEntry && newest.Length > 0)
        {
            happenings.Enqueue(newest);

            while (happenings.Count > 4)
            {
                happenings.Dequeue();
            }
        }

        Acknowledge(context);
    }

    private void Acknowledge(ISimContext context)
    {
        List<string> journal = context.State.World.Journal;
        seenJournal = journal.Count;
        lastEntry = journal.Count > 0 ? journal[^1] : "";
    }

    private void React()
    {
        if (!Available || directing || quietSeconds > 0)
        {
            return;
        }

        if (happenings.Count > 0)
        {
            string news = string.Join(" ", happenings);
            happenings.Clear();
            quietSeconds = 120;
            Direct(token => ai!.React(news, token));
        }
        else if (pulseSeconds <= 0)
        {
            pulseSeconds = 300;
            quietSeconds = 120;
            Direct(token => ai!.React("Some hours have passed and the day goes on.", token));
        }
    }

    private void Direct(Func<CancellationToken, Task> work)
    {
        directing = true;
        CancellationToken cancellation = closing.Token;
        _ = Task.Run(async () =>
        {
            using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(TimeSpan.FromMinutes(4));

            try
            {
                await work(limit.Token);
                await world.Run(_ => Succeeded(), cancellation);
            }
            catch (Exception failure) when (!cancellation.IsCancellationRequested)
            {
                await world.Run(_ => Failed(failure), cancellation);
            }
            finally
            {
                directing = false;
            }
        });
    }

    private void Answer(ISimContext context, TalkRequest request)
    {
        if (!Available)
        {
            social.Deliver(context, request, scripted.Talk(context, request));
            return;
        }

        CancellationToken cancellation = closing.Token;
        _ = Task.Run(async () =>
        {
            using CancellationTokenSource limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(TalkPatience);

            try
            {
                DialogueReply reply = await ai!.Talk(request, limit.Token);
                await world.Run(
                    game =>
                    {
                        social.Deliver(game, request, reply);
                        return Succeeded();
                    },
                    cancellation);
            }
            catch (Exception failure) when (!cancellation.IsCancellationRequested)
            {
                await world.Run(
                    game =>
                    {
                        social.Deliver(game, request, scripted.Talk(game, request));
                        return Failed(failure);
                    },
                    cancellation);
            }
        });
    }

    private bool Succeeded()
    {
        failures = 0;
        trouble = "";
        return true;
    }

    private bool Failed(Exception failure)
    {
        trouble = failure is OperationCanceledException ? "it took too long" : failure.Message.Split('\n')[0];
        trouble = trouble.Length > 90 ? trouble[..90] : trouble;
        GD.PushWarning($"AI storyteller failed: {failure.Message}");

        // After repeated failures the AI is left alone for a while instead of making everyone wait.
        if (++failures >= 3)
        {
            failures = 0;
            restSeconds = 600;
        }

        return false;
    }
}
