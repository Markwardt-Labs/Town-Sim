namespace Markwardt.TownSim;

/// <summary>Turns the words of a villager's plan into work they are seen at, which is only for show: the host knows nothing of it.</summary>
internal interface IVillagerChores
{
    /// <summary>Finds the work that goes with what a villager is doing.</summary>
    /// <param name="activity">What the plan says they are doing, in a few words.</param>
    /// <returns>The work, or null when they only stand about.</returns>
    Chore? Find(string activity);

    /// <summary>Shows a villager at their work: a spell of three to five seconds, then a rest of two to four, which is different for each villager and kept to the clock.</summary>
    /// <param name="basis">How they would be shown standing.</param>
    /// <param name="chore">Their work.</param>
    /// <param name="villager">The villager's identifier.</param>
    /// <param name="time">The seconds the view has been running.</param>
    /// <returns>How they are shown at that moment.</returns>
    ActorStatus Pose(ActorStatus basis, Chore chore, string villager, float time);

    /// <summary>Gives a child a short spell of play now and then, for as long as someone is by to see: a cheer, and a wave every third time, a little over a second every seven to thirteen seconds, which is different for each child and kept to the clock.</summary>
    /// <param name="person">The child's identifier.</param>
    /// <param name="time">The seconds the view has been running.</param>
    /// <returns>The gesture to show, or null between spells.</returns>
    string? Play(string person, float time);
}

/// <inheritdoc />
internal sealed class VillagerChores : IVillagerChores
{
    private readonly Dictionary<string, Chore?> found = [];

    // What the weather puts in front of a plan, which says nothing of what is done.
    private readonly string[] weathered = ["watching the snow fall, ", "sheltering from the storm, ", "waiting out the rain, "];

    private readonly string[] idle = ["watching", "lying", "tracing", "dreaming", "greeting", "listening", "waiting", "reading"];

    // Phrases whose words would mislead one by one, looked for before anything else.
    private readonly (string Phrase, string Like)[] phrases =
    [
        ("talking over", ""),
        ("gathering round", ""),
        ("sweeping the horizon", ""),
        ("comparing lines", "fishing"),
        ("picking out", "humming"),
        ("picking at", "eating"),
        ("splitting a loaf", "eating"),
        ("playing for", "humming"),
        ("playing requests", "humming"),
        ("playing together", "humming"),
        ("tending a", "tidy"),
        ("tending the animals", "feed"),
        ("working the cider", "tidy"),
        ("new recipe", "tidy"),
        ("running the supper", "tidy"),
        ("pulling the blanket", ""),
        ("tapping the stone", "mining"),
        ("tapping stone", "mining"),
    ];

    private readonly List<(string[] Words, Chore Chore)> rules =
    [
        (["fish", "angling", "angler", "cast", "rod", "luck"], new Chore { Activity = PlayerActivity.Casting, Held = "rod", Steady = true, Reels = true }),
        (["busk", "lute", "music", "song", "sing", "tune", "humming", "scale", "composing", "strum", "harp", "fiddle"], new Chore { Act = PlayerAct.Playing }),
        (["weed", "hoe", "hoeing", "till", "dig", "digging", "furrow", "plough", "plow"], new Chore { Activity = PlayerActivity.Swinging, Held = "hoe", Stroke = 1f }),
        (["crop", "plant", "seedling", "garden", "sprout", "tend", "watering"], new Chore { Activity = PlayerActivity.Swinging, Held = "watering_can", Stroke = 1.2f }),
        (["chop", "felling", "lumber", "woodcutting", "firewood", "axe", "split"], new Chore { Activity = PlayerActivity.Swinging, Held = "axe", Stroke = 1f }),
        (["mining", "quarry", "pickaxe", "ore", "prospect"], new Chore { Activity = PlayerActivity.Swinging, Held = "pickaxe", Stroke = 1f }),
        (["hammer", "forge", "smith", "anvil", "iron", "chisel", "mason", "nail", "dressing"], new Chore { Activity = PlayerActivity.Swinging, Held = "war_hammer", Stroke = 1f }),
        (["gather", "forage", "herb", "collect", "feed", "pick", "harvest", "mushroom", "berries"], new Chore { Act = PlayerAct.Gathering, Stroke = 0.9f }),
        (["sweep", "tidy", "dust", "fold", "brush", "scrub", "wash", "clean", "polish", "mend", "sew", "stir", "boil", "brew", "cook", "grind", "whittling", "sawing", "sanding", "trim", "oil", "oiling", "tinker", "cut", "cutting", "sort", "hanging", "label", "copy", "copying", "scribble", "sketch", "write", "writing", "account", "milk", "milking", "muck", "mucking", "pump", "airing", "apart", "scrape", "scraping", "stacking", "carrying", "chalking", "setting", "finishing", "checking", "laying", "baking", "frying", "pulling", "weighing", "clearing", "dividing", "simmering"], new Chore { Activity = PlayerActivity.Swinging, Stroke = 0.9f }),
        (["drink", "ale", "cider", "sip", "sipping"], new Chore { Act = PlayerAct.Eating, Held = "ale", Drinking = true, Stroke = 1.8f }),
        (["eat", "eating", "meal", "bread", "lunch", "breakfast", "dinner", "supper", "snack", "feast"], new Chore { Act = PlayerAct.Eating, Held = "bread", Stroke = 1.8f }),
    ];

    /// <inheritdoc />
    public Chore? Find(string activity)
    {
        if (!found.TryGetValue(activity, out Chore? chore))
        {
            found[activity] = chore = Read(activity.ToLowerInvariant());
        }

        return chore;
    }

    // A plan leads with what is done and goes on to say where and what for, so the first word that means anything decides.
    private Chore? Read(string text)
    {
        if (weathered.FirstOrDefault(prefix => text.StartsWith(prefix, StringComparison.Ordinal)) is { } weather)
        {
            text = text[weather.Length..];
        }

        if (phrases.FirstOrDefault(known => text.Contains(known.Phrase, StringComparison.Ordinal)) is { Like: { } like })
        {
            text = like;
        }

        foreach (string token in text.Split([' ', ',', '.', ';', '-', '\'', '"'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (idle.Contains(token))
            {
                return null;
            }

            if (rules.FirstOrDefault(rule => rule.Words.Contains(token) || (!token.StartsWith("forget", StringComparison.Ordinal) && rule.Words.Any(word => word.Length >= 4 && token.StartsWith(word, StringComparison.Ordinal)))).Chore is { } chore)
            {
                return chore;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public ActorStatus Pose(ActorStatus basis, Chore chore, string villager, float time)
    {
        uint hash = Hash(villager);
        float work = 3 + (hash % 1000 / 999f * 2);
        float rest = 2 + (hash / 1000 % 1000 / 999f * 2);
        float offset = hash / 1000000 % 1000 / 10f;
        int strokes = chore.Stroke > 0 ? Math.Max(1, (int)MathF.Round(work / chore.Stroke)) : 1;

        if (chore.Stroke > 0)
        {
            work = strokes * chore.Stroke;
        }

        float into = (time + offset) % (work + rest);

        if (into >= work)
        {
            return chore.Steady ? basis with { Activity = chore.Activity, Held = chore.Held } : basis;
        }

        if (chore.Reels && into >= work - 1.3f)
        {
            return basis with { Activity = PlayerActivity.Reeling, Held = chore.Held };
        }

        return basis with
        {
            Activity = chore.Activity,
            Act = chore.Act,
            Held = chore.Held,
            Drinking = chore.Drinking,
            Swings = chore.Stroke > 0 ? Math.Min(strokes - 1, (int)(into / chore.Stroke)) : 0,
            Seconds = chore.Stroke,
        };
    }

    /// <inheritdoc />
    public string? Play(string person, float time)
    {
        uint hash = Hash(person);
        float period = 7 + (hash % 1000 / 999f * 6);
        float into = time + (hash / 1000 % 1000 / 10f);
        return into % period < 1.3f ? ((int)(into / period) % 3 == 1 ? "wave" : "cheer") : null;
    }

    private uint Hash(string text)
        => text.Aggregate(2166136261u, (hash, letter) => unchecked((hash ^ letter) * 16777619u));
}
