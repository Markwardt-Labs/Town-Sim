namespace Markwardt.TownSim;

/// <summary>The fishing contest on each season's seventh day, judged in the evening against the neighbors who fish.</summary>
internal interface IAnglersCup
{
    /// <summary>Announces the cup the day before, and opens it on the day.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Scores a catch.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    /// <param name="fish">What was landed.</param>
    /// <param name="count">How many.</param>
    void Caught(ISimContext context, PlayerState player, string fish, int count);

    /// <summary>Judges the cup once the evening has come.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Judges today's cup, if there is one still open.</summary>
    /// <param name="context">The game.</param>
    void Judge(ISimContext context);
}

/// <inheritdoc />
internal sealed class AnglersCup(ISocial social) : IAnglersCup
{
    private readonly float judging = 1140;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        bool eve = new WorldFacts { Day = world.Day + 1 }.IsCupDay;
        List<AnglerInfo> rivals = [.. context.Catalog.Anglers.Where(angler => context.State.Villagers[angler.Villager].Arrived)];

        if (rivals.Count == 0 || (!eve && !world.IsCupDay))
        {
            return;
        }

        string rules = "Every fish landed before 19:00 scores, the harder the fight the more. The board shows who leads.";

        if (eve)
        {
            world.Letters.Add(new Letter { Id = world.NextId++, From = "The valley anglers", Day = world.Day, Text = $"Tomorrow is the Anglers' Cup. {rules}" });
            context.Toast(null, "Tomorrow is the Anglers' Cup.");
            return;
        }

        world.CupDay = world.Day;
        world.CupJudged = false;
        world.CupScores = [];
        world.CupRivals = rivals.ToDictionary(angler => angler.Villager, angler => angler.Points[(int)world.Season]);
        context.Announce($"Today is the Anglers' Cup! {rules}");
    }

    /// <inheritdoc />
    public void Caught(ISimContext context, PlayerState player, string fish, int count)
    {
        WorldFacts world = context.State.World;

        if (!Open(world) || context.State.Minutes >= judging)
        {
            return;
        }

        world.CupScores[player.Id] = world.CupScores.GetValueOrDefault(player.Id) + (context.Catalog.Fish.First(known => known.Id == fish).Difficulty * count);
        int place = context.State.CupStandings().TakeWhile(entry => entry.Villager || entry.Id != player.Id).Count() + 1;
        context.Toast(player.Id, $"Cup points: {world.CupScores[player.Id]} (place {place}).");
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        if (context.State.Minutes >= judging)
        {
            Judge(context);
        }
    }

    /// <inheritdoc />
    public void Judge(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (!Open(world))
        {
            return;
        }

        world.CupJudged = true;
        IReadOnlyList<(string Id, bool Villager, int Points)> standings = context.State.CupStandings();

        for (int place = 0; place < standings.Count; place++)
        {
            if (!standings[place].Villager && context.State.Players.TryGetValue(standings[place].Id, out PlayerState? player))
            {
                Award(context, player, place);
            }
        }

        (string id, bool villager, int points) = standings[0];
        string winner = villager ? context.Catalog.Villager(id)!.Name : context.State.Players[id].Name;
        context.Announce($"{winner} wins the Anglers' Cup with {points} points!");

        if (villager && world.CupScores.Count > 0)
        {
            context.Toast(null, "The board shows how everyone placed.");
        }
    }

    private bool Open(WorldFacts world)
        => world.CupDay == world.Day && !world.CupJudged;

    // The first three places pay into the shared purse, and everyone else who landed something goes home with bait.
    private void Award(ISimContext context, PlayerState player, int place)
    {
        (int gold, int bait) = place switch { 0 => (800, 15), 1 => (400, 10), 2 => (200, 5), _ => (0, 3) };
        context.State.World.Money += gold;
        context.Give(player, "bait", bait);

        if (place == 0)
        {
            context.State.World.Count("cups");
            context.Give(player, "treasure_hook");
        }

        foreach (string rival in context.State.World.CupRivals.Keys)
        {
            social.Befriend(player, rival, place == 0 ? 30 : 10);
        }

        string prize = gold > 0 ? $"{gold}g, {(place == 0 ? "a treasure hook and " : "")}{bait} bait" : $"{bait} bait";
        context.Toast(player.Id, $"You placed {place + 1} in the Anglers' Cup: {prize}.");
    }
}
