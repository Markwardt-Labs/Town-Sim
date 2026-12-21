namespace Markwardt.TownSim;

/// <summary>What the villagers are to one another: how their ties grow and sour with the days they spend together, the moments that follow from it, the quarrels players may settle and the errands between friends.</summary>
internal interface IBonds
{
    /// <summary>Puts the ties of the catalog into a new game, and any pair that lacks one.</summary>
    /// <param name="context">The game.</param>
    void Seed(ISimContext context);

    /// <summary>Settles yesterday's company into the ties and lets gossip travel with it, at the day turn before new plans are made.</summary>
    /// <param name="context">The game.</param>
    void Close(ISimContext context);

    /// <summary>Arranges today: the moments between villagers, who spends time with whom and who avoids whom, new quarrels and new gossip, at the day turn once plans are made.</summary>
    /// <param name="context">The game.</param>
    void Open(ISimContext context);

    /// <summary>Plays the day's moments between villagers when the two are together.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Does what a player chose in a talk about the ties between villagers.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="what">The verb and what it is for, as an offer words it.</param>
    void Act(ISimContext context, PlayerState player, string what);

    /// <summary>Lists what a player can do about the ties and the gossip of the villager they are talking to.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The offers, a few at most.</returns>
    IReadOnlyList<BondOffer> Offers(ISimContext context, PlayerState player, string villager);

    /// <summary>Gets what a villager may say to a player of those they are close to or at odds with, and of what is being said.</summary>
    /// <param name="context">The game.</param>
    /// <param name="info">The villager.</param>
    /// <param name="player">The player they are talking to.</param>
    /// <returns>Lines to draw from.</returns>
    IReadOnlyList<string> Lines(ISimContext context, VillagerInfo info, PlayerState player);

    /// <summary>Tells as short facts how a villager stands with the others.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The facts.</returns>
    IReadOnlyList<string> Facts(ISimContext context, string villager);

    /// <summary>Lists the rumors a player has heard, as short facts.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <returns>The facts.</returns>
    IReadOnlyList<string> Heard(ISimContext context, PlayerState player);

    /// <summary>Lists the rumors the storyteller could start now.</summary>
    /// <param name="context">The game.</param>
    /// <returns>The topics.</returns>
    IReadOnlyList<string> Pool(ISimContext context);

    /// <summary>Changes how warm a tie is, within the director's allowance.</summary>
    /// <param name="context">The game.</param>
    /// <param name="one">One villager.</param>
    /// <param name="other">Another.</param>
    /// <param name="how">"warm", "cool", "reconcile" or "spark".</param>
    /// <returns>What happened.</returns>
    string Nudge(ISimContext context, string one, string other, string how);

    /// <summary>Starts a rumor from the authored pool, within the director's allowance.</summary>
    /// <param name="context">The game.</param>
    /// <param name="topic">The topic, or "list" for those that could be started now.</param>
    /// <returns>What happened.</returns>
    string Rumor(ISimContext context, string topic);

    /// <summary>Opens the authored quarrel of two villagers, within the director's allowance.</summary>
    /// <param name="context">The game.</param>
    /// <param name="one">One villager.</param>
    /// <param name="other">Another.</param>
    /// <returns>What happened.</returns>
    string Quarrel(ISimContext context, string one, string other);
}

/// <inheritdoc />
internal sealed class Bonds(IGossip gossip) : IBonds
{
    private readonly int most = 3;
    private readonly int fadeAfter = 10;
    private float waited;

    /// <inheritdoc />
    public void Seed(ISimContext context)
    {
        FolkState folk = context.State.Folk;

        foreach (TieInfo info in context.Catalog.Folk.Ties.Where(known => folk.Tie(known.A, known.B) is null && context.State.Villagers.ContainsKey(known.A) && context.State.Villagers.ContainsKey(known.B)))
        {
            folk.Ties.Add(new TieState { A = info.A, B = info.B, Kind = info.Kind, Strength = info.Strength });
        }
    }

    /// <inheritdoc />
    public void Close(ISimContext context)
    {
        Seed(context);
        GameState state = context.State;
        int today = state.World.Day;
        state.Folk.Pending.Clear();

        foreach (TieState tie in state.Folk.Ties.Where(known => context.Lives(known.A) && context.Lives(known.B)))
        {
            int shared = state.Villagers[tie.A].Schedule.Count(entry => entry.Companions.Contains(tie.B));
            int change = tie.Kind switch
            {
                TieKind.Feuding => -Math.Min(shared, 2),
                TieKind.Rivals => shared > 0 && tie.Strength > -30 ? -1 : 0,
                _ => Math.Min(shared, 3) * 2,
            };

            if (shared == 0 && today - tie.Touched > 6 && today % 3 == 0)
            {
                change = tie.Strength > 40 ? -1 : tie.Strength < -20 ? 1 : 0;
            }

            if (change != 0)
            {
                tie.Strength = Math.Clamp(tie.Strength + change, -100, 100);
            }

            Evolve(context, tie);
        }

        gossip.Spread(context);
    }

    /// <inheritdoc />
    public void Open(ISimContext context)
    {
        GameState state = context.State;
        FolkState folk = state.Folk;
        Seed(context);
        HashSet<(string Villager, DayPhase Phase)> busy = [];
        int played = 0;

        foreach (TieSceneInfo scene in context.Catalog.Folk.Scenes.OrderBy(known => new DayDice(state.World.Seed, state.World.Day).Roll("scene", known.Id)))
        {
            if (played >= most)
            {
                break;
            }

            if (Fits(context, scene) && !busy.Contains((scene.A, scene.Phase)) && !busy.Contains((scene.B, scene.Phase)) && Stage(context, scene))
            {
                busy.Add((scene.A, scene.Phase));
                busy.Add((scene.B, scene.Phase));
                played++;
            }
        }

        Avoid(context);
        Together(context, busy);
        Quarrels(context);
        gossip.Open(context);

        if (folk.AllowanceDay != state.World.Day)
        {
            (folk.AllowanceDay, folk.Nudges, folk.Seeds) = (state.World.Day, 0, 0);
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        waited += seconds;

        if (context.State.Folk.Ties.Count == 0)
        {
            Seed(context);
        }

        if (waited < 2 || context.State.Folk.Pending.Count == 0)
        {
            return;
        }

        waited = 0;
        GameState state = context.State;

        foreach (string pending in state.Folk.Pending.ToList())
        {
            string[] parts = pending.Split('|');
            TieSceneInfo? scene = context.Catalog.Folk.Scenes.FirstOrDefault(known => known.Id == parts[0]);
            int end = int.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);

            if (scene is null)
            {
                state.Folk.Pending.Remove(pending);
                continue;
            }

            VillagerState first = state.Villagers[scene.A];
            VillagerState second = state.Villagers[scene.B];
            bool met = first.Map == second.Map && first.Following is null && second.Following is null && MathF.Abs(first.X - second.X) < 4 && MathF.Abs(first.Y - second.Y) < 4;
            bool watched = context.Active.Any(player => player.Map == first.Map && MathF.Abs(player.X - first.X) < 18 && MathF.Abs(player.Y - first.Y) < 18);
            bool begun = state.Minutes >= int.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);

            bool ready = met && watched && first.Bubble.Length == 0 && second.Bubble.Length == 0 && second.Retort.Length == 0;

            if (!begun || (!ready && state.Minutes < end - 5))
            {
                continue;
            }

            state.Folk.Pending.Remove(pending);

            if (ready)
            {
                first.Say(scene.Opening);
                second.Retort = scene.Reply;
                second.RetortSeconds = 3.5f;
            }

            Happen(context, scene);
        }
    }

    /// <inheritdoc />
    public void Act(ISimContext context, PlayerState player, string what)
    {
        if (player.Conversation is not { Staged: false, Thinking: false } talk)
        {
            return;
        }

        string[] parts = what.Split(':');
        string villager = talk.Villager;
        string? said = null;

        switch (parts[0])
        {
            case "ask":
                said = gossip.Tell(context, player, villager);
                break;
            case "share" when parts.Length > 1:
                said = gossip.Share(context, player, villager, parts[1]);
                break;
            case "clear" when parts.Length > 1:
                said = gossip.Straighten(context, player, villager, parts[1]);
                break;
            case "hear" when parts.Length > 1:
                said = Hear(context, player, villager, parts[1]);
                break;
            case "settle" when parts.Length > 2:
                said = Settle(context, player, villager, parts[1], parts[2]);
                break;
            case "carry" when parts.Length > 1:
                said = Carry(context, player, villager, parts[1]);
                break;
            case "deliver" when parts.Length > 1:
                said = Deliver(context, player, villager, parts[1]);
                break;
            case "host" when parts.Length > 1:
                said = Host(context, player, villager, parts[1]);
                break;
        }

        if (said is null)
        {
            return;
        }

        talk.Line = said.Clip(400);
        talk.Choices = ["Do you need anything?", "See you around."];
        context.Sound("gift", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public IReadOnlyList<BondOffer> Offers(ISimContext context, PlayerState player, string villager)
    {
        List<BondOffer> offers = [];
        GameState state = context.State;
        FolkState folk = state.Folk;

        if (!context.Lives(villager))
        {
            return offers;
        }

        if (gossip.News(context, player, villager) is not null)
        {
            offers.Add(new BondOffer("What is the news?", "ask"));
        }

        HashSet<string> heard = folk.Heard.GetValueOrDefault(player.Id) ?? [];

        foreach (RumorState rumor in folk.Rumors.Where(known => heard.Contains(known.Id) && !known.Cleared && !known.Knowers.ContainsKey(villager)).Take(2))
        {
            GossipInfo info = context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id);
            offers.Add(new BondOffer($"Pass on: {info.Title}", "share:" + rumor.Id));
        }

        foreach (RumorState rumor in folk.Rumors.Where(known => !known.Cleared && known.Knowers.Count > 0))
        {
            GossipInfo info = context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id);

            if (info.Clear is { } clear && clear.Speaker == villager && (clear.Item.Length == 0 || player.Inventory.CountOf(clear.Item) >= clear.Count))
            {
                offers.Add(new BondOffer($"Set straight: {info.Title}", "clear:" + rumor.Id));
            }
        }

        foreach (DisputeState dispute in folk.Disputes.Where(known => !known.Settled))
        {
            DisputeInfo info = context.Catalog.Folk.Disputes.First(known => known.Id == dispute.Id);

            if (info.A != villager && info.B != villager)
            {
                continue;
            }

            string other = info.A == villager ? info.B : info.A;

            if (!dispute.Heard.Contains($"{player.Id}:{villager}"))
            {
                offers.Add(new BondOffer($"{info.Title}: hear {Name(context, villager)}", $"hear:{dispute.Id}"));
            }
            else if (dispute.Heard.Contains($"{player.Id}:{other}"))
            {
                foreach (ResolutionInfo resolution in info.Resolutions.Where(known => known.Item is not { Length: > 0 } needed || player.Inventory.CountOf(needed) > 0))
                {
                    offers.Add(new BondOffer($"{info.Title}: {resolution.Label}", $"settle:{dispute.Id}:{resolution.Id}"));
                }
            }
        }

        if (folk.Carries.FirstOrDefault(known => known.Player == player.Id && known.To == villager) is { } carry)
        {
            offers.Add(new BondOffer($"Hand over {Name(context, carry.From)}'s {context.Catalog.Items[carry.Item].Name.ToLowerInvariant()}", "deliver:" + carry.From));
        }
        else if (!folk.Carries.Any(known => known.Player == player.Id))
        {
            foreach (TieState tie in folk.Ties.Where(known => known.Other(villager).Length > 0 && context.Lives(known.Other(villager)) && known.Kind is TieKind.Friends or TieKind.Sweethearts or TieKind.Family or TieKind.Mentor or TieKind.Rivals && known.Strength >= -30 && known.Strength < 85)
                .Where(known => Present(context, known.Other(villager)) is not null && !folk.Played.ContainsKey($"carry:{player.Id}:{villager}:{known.Other(villager)}")).Take(1))
            {
                offers.Add(new BondOffer($"Take a gift to {Name(context, tie.Other(villager))}", "carry:" + tie.Other(villager)));
            }
        }

        if (state.Villagers[villager].Doing(state.Minutes) is { Companions.Count: > 0 } doing && player.Held is { } held && context.Catalog.Items[held].Kind == ItemKind.Food && context.Catalog.Items[held].Price >= 40)
        {
            foreach (string companion in doing.Companions.Where(id => folk.Tie(villager, id) is { Kind: not TieKind.Feuding } && context.Lives(id) && state.Villagers[id].Map == state.Villagers[villager].Map).Take(1))
            {
                offers.Add(new BondOffer($"Share a meal with {Name(context, villager)} and {Name(context, companion)}", "host:" + companion));
            }
        }

        return [.. offers.Take(6)];
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Lines(ISimContext context, VillagerInfo info, PlayerState player)
    {
        GameState state = context.State;
        FolkState folk = state.Folk;
        List<string> lines = [];
        DayDice dice = new(state.World.Seed, state.World.Day);

        foreach (TieState tie in folk.Ties.Where(known => known.Other(info.Id).Length > 0 && context.Lives(known.Other(info.Id))))
        {
            string other = tie.Other(info.Id);
            string name = Name(context, other);
            IReadOnlyList<string> mentions = context.Catalog.Folk.Mentions[tie.Kind];
            lines.Add(mentions[dice.Below(mentions.Count, "mention", info.Id, other)].Replace("{name}", name, StringComparison.Ordinal));

            if (tie.Kind is TieKind.Friends or TieKind.Family or TieKind.Sweethearts or TieKind.Engaged && state.Villagers[other].Doing(state.Minutes) is { } doing && state.Villagers[other].Following is null)
            {
                lines.Add($"{name} is {Where(context, doing)} just now.");
            }

            if (tie.Mended > 0 && state.World.Day - tie.Mended < 12)
            {
                lines.Add($"{name} and I are speaking again. I am a little embarrassed by how long it took.");
            }
        }

        lines.AddRange(gossip.Held(context, info.Id).Select(known => known.Greeting ?? ""));

        foreach (DisputeState dispute in folk.Disputes.Where(known => known.Settled && known.Mediator == player.Id && state.World.Day - known.Day < 40))
        {
            DisputeInfo quarrel = context.Catalog.Folk.Disputes.First(known => known.Id == dispute.Id);

            if (quarrel.A == info.Id || quarrel.B == info.Id)
            {
                lines.Add(quarrel.Resolutions.FirstOrDefault(known => known.Id == dispute.Outcome) is { } how && how.Favors == info.Id
                    ? $"Thank you for standing with me over {quarrel.Title.ToLowerInvariant()}. I will not forget it."
                    : $"I have been thinking over what you did about {quarrel.Title.ToLowerInvariant()}. It was fair, I suppose.");
            }
        }

        foreach (DisputeState dispute in folk.Disputes.Where(known => !known.Settled))
        {
            DisputeInfo quarrel = context.Catalog.Folk.Disputes.First(known => known.Id == dispute.Id);

            if (quarrel.A == info.Id || quarrel.B == info.Id)
            {
                lines.Add($"Do not get me started on {Name(context, quarrel.A == info.Id ? quarrel.B : quarrel.A)}. Well. Ask, if you want the whole of it.");
            }
        }

        return lines;
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Facts(ISimContext context, string villager)
    {
        List<string> facts = [];

        foreach (TieState tie in context.State.Folk.Ties.Where(known => known.Other(villager).Length > 0 && context.Lives(known.Other(villager))).OrderByDescending(known => Math.Abs(known.Strength)))
        {
            string other = Name(context, tie.Other(villager));
            string kind = tie.Kind == TieKind.Mentor && tie.A != villager ? "Learns from" : context.Catalog.Folk.Kinds[tie.Kind];
            facts.Add($"{kind} {other}{(tie.Kind == TieKind.Feuding ? "" : tie.Strength >= 70 ? ", close" : tie.Strength <= -40 ? ", coldly" : "")}.");
        }

        return facts;
    }

    /// <inheritdoc />
    public IReadOnlyList<string> Heard(ISimContext context, PlayerState player)
        => [.. (context.State.Folk.Heard.GetValueOrDefault(player.Id) ?? []).Select(id => context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == id)).OfType<GossipInfo>()
            .Select(info => context.State.Folk.Rumor(info.Id) is { Cleared: false } ? info.Title : info.Title + " (put right)")];

    /// <inheritdoc />
    public IReadOnlyList<string> Pool(ISimContext context)
        => [.. Candidates(context).Select(info => info.Id)];

    /// <inheritdoc />
    public string Nudge(ISimContext context, string one, string other, string how)
    {
        FolkState folk = context.State.Folk;
        Refresh(context);

        if (!context.Lives(one) || !context.Lives(other) || one == other)
        {
            return "Both must live here, and be two people.";
        }

        if (folk.Nudges >= FolkState.NudgesPerDay)
        {
            return "Enough has shifted between neighbors today.";
        }

        TieState? tie = folk.Tie(one, other);
        int change = how.Trim().ToLowerInvariant() switch { "warm" => 8, "cool" => -8, "reconcile" => 25, "spark" => 12, _ => 0 };

        if (change == 0)
        {
            return "Unknown way: warm, cool, reconcile or spark.";
        }

        if (tie is null)
        {
            if (change < 0)
            {
                return "They have no tie to cool.";
            }

            tie = new TieState { A = string.CompareOrdinal(one, other) <= 0 ? one : other, B = string.CompareOrdinal(one, other) <= 0 ? other : one, Kind = TieKind.Friends, Strength = 0 };
            folk.Ties.Add(tie);
        }

        if (how.Trim().Equals("reconcile", StringComparison.OrdinalIgnoreCase) && tie.Kind is not (TieKind.Feuding or TieKind.Rivals))
        {
            return "They are not at odds.";
        }

        if (how.Trim().Equals("spark", StringComparison.OrdinalIgnoreCase) && (tie.Kind is not TieKind.Friends and not TieKind.Sweethearts || tie.Strength < 30))
        {
            return "Only close friends can be sparked into more.";
        }

        folk.Nudges++;
        tie.Strength = Math.Clamp(tie.Strength + change, -100, 100);
        tie.Touched = context.State.World.Day;
        Evolve(context, tie);

        if (how.Trim().Equals("spark", StringComparison.OrdinalIgnoreCase) && tie.Kind == TieKind.Friends && tie.Strength >= 50)
        {
            tie.Kind = TieKind.Sweethearts;
        }

        return $"{Name(context, one)} and {Name(context, other)} are now {Describe(tie)}.";
    }

    /// <inheritdoc />
    public string Rumor(ISimContext context, string topic)
    {
        FolkState folk = context.State.Folk;

        if (topic.Trim().Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            return "Rumors that could be started: " + string.Join(", ", Pool(context));
        }

        if (folk.AllowanceDay != context.State.World.Day)
        {
            (folk.AllowanceDay, folk.Nudges, folk.Seeds) = (context.State.World.Day, 0, 0);
        }

        if (folk.Seeds >= FolkState.SeedsPerDay)
        {
            return "Enough rumors have been started today.";
        }

        if (Candidates(context).FirstOrDefault(info => info.Id == topic.Trim()) is not { } chosen)
        {
            return "No such rumor can be started now. Use \"list\".";
        }

        if (!gossip.Start(context, chosen.Id))
        {
            return "Nobody who lives here can tell that one.";
        }

        folk.Seeds++;
        return $"A rumor is going round: {chosen.Title}.";
    }

    /// <inheritdoc />
    public string Quarrel(ISimContext context, string one, string other)
    {
        FolkState folk = context.State.Folk;
        Refresh(context);

        if (!context.Lives(one) || !context.Lives(other))
        {
            return "Both must live here.";
        }

        if (folk.Disputes.Count(known => !known.Settled) >= FolkState.OpenDisputes)
        {
            return "Enough quarrels are open.";
        }

        if (context.Catalog.Folk.Disputes.FirstOrDefault(known => (known.A == one && known.B == other) || (known.A == other && known.B == one)) is not { } info)
        {
            return "Those two have no quarrel written for them.";
        }

        if (folk.Dispute(info.Id) is not null)
        {
            return "That quarrel has already been had.";
        }

        if (!context.Holds(info.Needs))
        {
            return "That quarrel is not for now.";
        }

        Open(context, info);
        return $"{Name(context, info.A)} and {Name(context, info.B)} have fallen out over {info.Title.ToLowerInvariant()}.";
    }

    private string Name(ISimContext context, string villager)
        => context.Catalog.Villager(villager)?.Name.Split(' ')[0] ?? villager;

    private string Where(ISimContext context, ScheduleEntry entry)
        => entry.Place.StartsWith("door_", StringComparison.Ordinal) ? $"at {Name(context, entry.Place["door_".Length..])}'s door" : entry.Place == "home" ? "at home" : "at " + context.Catalog.Folk.Place(entry.Place);

    private string Describe(TieState tie)
        => tie.Kind switch
        {
            TieKind.Feuding => "at odds",
            TieKind.Rivals => "rivals",
            TieKind.Sweethearts => "sweethearts",
            TieKind.Engaged => "engaged",
            TieKind.Family => "family",
            TieKind.Mentor => "teacher and student",
            TieKind.Coworkers => "coworkers",
            _ => "friends",
        } + (tie.Strength >= 70 ? ", and close" : tie.Strength <= -40 ? ", and cold" : "");

    private void Refresh(ISimContext context)
    {
        Seed(context);
        FolkState folk = context.State.Folk;

        if (folk.AllowanceDay != context.State.World.Day)
        {
            (folk.AllowanceDay, folk.Nudges, folk.Seeds) = (context.State.World.Day, 0, 0);
        }
    }

    private IEnumerable<GossipInfo> Candidates(ISimContext context)
        => context.Catalog.Folk.Gossip.Where(info => !info.Event && info.Kind is not GossipKind.Secret && context.State.Folk.Rumor(info.Id) is null && info.Tellers.Any(context.Lives) && info.About.All(context.Lives) && context.Holds(info.Needs));

    // A tie that has grown, or soured, past what it was becomes something else, and the settlement says so.
    private void Evolve(ISimContext context, TieState tie)
    {
        int today = context.State.World.Day;
        TieKind before = tie.Kind;

        if (tie.Kind == TieKind.Rivals && tie.Strength >= 35)
        {
            tie.Kind = TieKind.Friends;
        }
        else if (tie.Kind == TieKind.Rivals && tie.Strength <= -60)
        {
            tie.Kind = TieKind.Feuding;
        }
        else if (tie.Kind == TieKind.Feuding && tie.Strength >= -20)
        {
            (tie.Kind, tie.Mended) = (TieKind.Rivals, today);
        }
        else if (tie.Kind == TieKind.Friends && tie.Strength <= -40)
        {
            tie.Kind = TieKind.Rivals;
        }
        else if (tie.Kind == TieKind.Sweethearts && tie.Strength >= 95 && context.State.Villagers[tie.A].Partner is null && context.State.Villagers[tie.B].Partner is null)
        {
            tie.Kind = TieKind.Engaged;
        }
        else if (tie.Kind == TieKind.Sweethearts && tie.Strength <= 10)
        {
            tie.Kind = TieKind.Friends;
        }

        if (tie.Kind != before)
        {
            tie.Touched = today;
            context.State.World.Count("tie_changes");
            string note = $"{Name(context, tie.A)} and {Name(context, tie.B)} are now {Describe(tie)}.";
            context.State.World.Record(note);

            string topic = tie.Kind switch { TieKind.Engaged => "engaged_", TieKind.Feuding => "feud_", TieKind.Friends when before == TieKind.Rivals => "peace_", TieKind.Rivals when before == TieKind.Feuding => "mended_", _ => "" } + tie.A + "_" + tie.B;

            if (context.Catalog.Folk.Gossip.Any(known => known.Id == topic))
            {
                gossip.Start(context, topic, tie.A);
            }
        }
    }

    private bool Fits(ISimContext context, TieSceneInfo scene)
    {
        WorldFacts world = context.State.World;
        FolkState folk = context.State.Folk;

        return context.Lives(scene.A) && context.Lives(scene.B) && folk.Tie(scene.A, scene.B) is { } tie && scene.Kinds.Contains(tie.Kind)
            && tie.Strength >= scene.Min && tie.Strength <= scene.Max
            && (scene.Seasons.Count == 0 || scene.Seasons.Contains(world.Season))
            && (scene.Place != "tavern" || world.Projects.Contains("tavern"))
            && !(world.Festival.Length > 0 && scene.Phase == DayPhase.Evening)
            && (!folk.Played.TryGetValue(scene.Id, out int last) || world.Day - last >= scene.Rest)
            && context.State.Villagers[scene.A].Following is null && context.State.Villagers[scene.B].Following is null
            && context.Holds(scene.Needs);
    }

    private (int From, int To) Window(DayPhase phase)
        => phase switch { DayPhase.Morning => (570, 660), DayPhase.Afternoon => (840, 930), _ => (1110, 1200) };

    // The two are given the stretch to themselves, at the place the moment calls for.
    private bool Stage(ISimContext context, TieSceneInfo scene)
    {
        GameState state = context.State;
        (int from, int to) = Window(scene.Phase);

        foreach (string who in (string[])[scene.A, scene.B])
        {
            VillagerState villager = state.Villagers[who];
            string other = who == scene.A ? scene.B : scene.A;
            state.Reschedule(villager, from, to, [new ScheduleEntry { Start = from, End = to, Place = scene.Place, Activity = scene.Doing, Companions = [other] }]);
            villager.Aimed = null;
        }

        state.Folk.Pending.Add($"{scene.Id}|{from}|{to}");
        return true;
    }

    private void Happen(ISimContext context, TieSceneInfo scene)
    {
        FolkState folk = context.State.Folk;
        TieState tie = folk.Tie(scene.A, scene.B)!;
        tie.Strength = Math.Clamp(tie.Strength + scene.Delta, -100, 100);
        tie.Touched = context.State.World.Day;

        if (scene.Becomes is { } becomes)
        {
            tie.Kind = becomes;
            context.State.World.Count("tie_changes");
            context.State.World.Record($"{Name(context, tie.A)} and {Name(context, tie.B)} are now {Describe(tie)}.");
        }
        else
        {
            Evolve(context, tie);
        }

        folk.Played[scene.Id] = context.State.World.Day;
        context.State.World.Count("folk_scenes");
        context.State.Villagers[scene.A].Mood = scene.Delta < 0 ? "sore" : "warmed";
        context.State.Villagers[scene.B].Mood = scene.Delta < 0 ? "sore" : "warmed";

        if (scene.Gossip is { Length: > 0 } topic)
        {
            gossip.Start(context, topic, scene.A);
        }
    }

    // Those at odds do not share a stretch: the one who sorts later keeps to themselves.
    private void Avoid(ISimContext context)
    {
        GameState state = context.State;

        foreach (TieState tie in state.Folk.Ties.Where(known => known.Kind == TieKind.Feuding && context.Lives(known.A) && context.Lives(known.B)))
        {
            VillagerState keeping = state.Villagers[string.CompareOrdinal(tie.A, tie.B) > 0 ? tie.A : tie.B];
            string away = keeping.Id == tie.A ? tie.B : tie.A;

            foreach (ScheduleEntry entry in keeping.Schedule.Where(known => known.Companions.Contains(away)).ToList())
            {
                foreach (string companion in entry.Companions)
                {
                    state.Villagers.GetValueOrDefault(companion)?.Schedule.FirstOrDefault(other => other.Start == entry.Start)?.Companions.Remove(keeping.Id);
                }

                entry.Companions = [];
                entry.Place = "door";
                entry.Id = "";
                entry.Activity = $"keeping out of {Name(context, away)}'s way";
                keeping.Aimed = null;
            }
        }
    }

    // Close pairs pass an evening together, at the place their kind of tie suits.
    private void Together(ISimContext context, HashSet<(string Villager, DayPhase Phase)> busy)
    {
        GameState state = context.State;

        if (state.World.Festival.Length > 0)
        {
            return;
        }

        DayDice dice = new(state.World.Seed, state.World.Day);
        int staged = 0;

        foreach (TieState tie in state.Folk.Ties.Where(known => context.Lives(known.A) && context.Lives(known.B) && known.Kind != TieKind.Feuding).OrderByDescending(known => known.Strength).ThenBy(known => dice.Roll("evening", known.A, known.B)))
        {
            MeetingInfo? meeting = context.Catalog.Folk.Meetings.Where(known => known.Kind == tie.Kind && tie.Strength >= known.Min && (known.Place != "tavern" || state.World.Projects.Contains("tavern"))).OrderBy(known => dice.Roll("meet", tie.A, tie.B, known.Place)).FirstOrDefault();

            if (meeting is null || staged >= 2 || busy.Contains((tie.A, meeting.Phase)) || busy.Contains((tie.B, meeting.Phase)) || !dice.Chance(60, "together", tie.A, tie.B)
                || state.Villagers[tie.A].Following is not null || state.Villagers[tie.B].Following is not null || state.Villagers[tie.A].Partner is not null && meeting.Kind is TieKind.Sweethearts)
            {
                continue;
            }

            (int from, int to) = Window(meeting.Phase);

            foreach (string who in (string[])[tie.A, tie.B])
            {
                VillagerState villager = state.Villagers[who];
                state.Reschedule(villager, from + 15, to + 15, [new ScheduleEntry { Start = from + 15, End = to + 15, Place = meeting.Place, Activity = meeting.Doing, Companions = [who == tie.A ? tie.B : tie.A] }]);
                villager.Aimed = null;
                busy.Add((who, meeting.Phase));
            }

            staged++;
        }
    }

    private void Quarrels(ISimContext context)
    {
        FolkState folk = context.State.Folk;
        int today = context.State.World.Day;

        foreach (DisputeState dispute in folk.Disputes.Where(known => !known.Settled && today - known.Day >= fadeAfter).ToList())
        {
            DisputeInfo info = context.Catalog.Folk.Disputes.First(known => known.Id == dispute.Id);
            dispute.Settled = true;
            dispute.Outcome = "faded";

            if (folk.Tie(info.A, info.B) is { } tie)
            {
                tie.Strength = Math.Clamp(tie.Strength + 10, -100, 100);
                Evolve(context, tie);
            }
        }

        if (folk.Disputes.Count(known => !known.Settled) >= FolkState.OpenDisputes)
        {
            return;
        }

        foreach (DisputeInfo info in context.Catalog.Folk.Disputes.Where(known => folk.Dispute(known.Id) is null && context.Lives(known.A) && context.Lives(known.B)))
        {
            if (folk.Tie(info.A, info.B) is { Kind: TieKind.Feuding or TieKind.Rivals, Strength: <= -25 } && context.Holds(info.Needs))
            {
                Open(context, info);
                return;
            }
        }
    }

    private void Open(ISimContext context, DisputeInfo info)
    {
        context.State.Folk.Disputes.Add(new DisputeState { Id = info.Id, Day = context.State.World.Day });
        context.State.World.Count("quarrels");

        if (info.Gossip.Length > 0)
        {
            gossip.Start(context, info.Gossip, info.A);
        }
    }

    private string? Hear(ISimContext context, PlayerState player, string villager, string id)
    {
        if (context.State.Folk.Dispute(id) is not { Settled: false } dispute || context.Catalog.Folk.Disputes.FirstOrDefault(known => known.Id == id) is not { } info || (info.A != villager && info.B != villager))
        {
            return null;
        }

        dispute.Heard.Add($"{player.Id}:{villager}");
        return villager == info.A ? info.SideA : info.SideB;
    }

    private string? Settle(ISimContext context, PlayerState player, string villager, string id, string how)
    {
        FolkState folk = context.State.Folk;

        if (folk.Dispute(id) is not { Settled: false } dispute || context.Catalog.Folk.Disputes.FirstOrDefault(known => known.Id == id) is not { } info || (info.A != villager && info.B != villager)
            || !dispute.Heard.Contains($"{player.Id}:{info.A}") || !dispute.Heard.Contains($"{player.Id}:{info.B}") || info.Resolutions.FirstOrDefault(known => known.Id == how) is not { } resolution)
        {
            return null;
        }

        if (resolution.Item is { Length: > 0 } item && !player.Inventory.Remove(item))
        {
            return null;
        }

        dispute.Settled = true;
        (dispute.Outcome, dispute.Mediator) = (how, player.Id);
        TieState tie = folk.Tie(info.A, info.B) ?? Create(folk, info.A, info.B);
        tie.Strength = Math.Clamp(tie.Strength + resolution.Delta, -100, 100);
        tie.Touched = context.State.World.Day;

        if (resolution.Becomes is { } becomes)
        {
            tie.Kind = becomes;
            tie.Mended = context.State.World.Day;
        }
        else
        {
            Evolve(context, tie);
        }

        folk.Sided[$"{id}:{player.Id}"] = how;
        context.State.World.Count("mediations");

        if (resolution.Favors is { Length: > 0 } favored)
        {
            gossip.Start(context, $"sided_{id}_{(favored == info.A ? "a" : "b")}", favored);
            player.Relationship(favored).Points = Math.Clamp(player.Relationship(favored).Points + 80, 0, 2500);
            player.Relationship(favored == info.A ? info.B : info.A).Points = Math.Clamp(player.Relationship(favored == info.A ? info.B : info.A).Points - 20, 0, 2500);
            context.State.World.Count("sides_taken");
        }
        else
        {
            player.Relationship(info.A).Points = Math.Clamp(player.Relationship(info.A).Points + 40, 0, 2500);
            player.Relationship(info.B).Points = Math.Clamp(player.Relationship(info.B).Points + 40, 0, 2500);
        }

        context.State.Villagers[info.A].Remember($"Day {context.State.World.Day}: {player.Name} helped settle things with {Name(context, info.B)}.");
        context.State.Villagers[info.B].Remember($"Day {context.State.World.Day}: {player.Name} helped settle things with {Name(context, info.A)}.");
        return resolution.Words;
    }

    private TieState Create(FolkState folk, string one, string other)
    {
        TieState made = new() { A = string.CompareOrdinal(one, other) <= 0 ? one : other, B = string.CompareOrdinal(one, other) <= 0 ? other : one, Kind = TieKind.Rivals, Strength = -30 };
        folk.Ties.Add(made);
        return made;
    }

    // What A could hand to B: something B likes, cheap and in hand.
    private string? Present(ISimContext context, string to)
        => context.Catalog.Villager(to) is { } info ? info.Liked.Concat(info.Loved).FirstOrDefault(item => context.Catalog.Items.TryGetValue(item, out ItemInfo? found) && found.IsGift && found.Price <= 150 && found.Price > 0) : null;

    private string? Carry(ISimContext context, PlayerState player, string villager, string to)
    {
        FolkState folk = context.State.Folk;

        if (!context.Lives(to) || folk.Tie(villager, to) is null || folk.Carries.Any(known => known.Player == player.Id) || Present(context, to) is not { } item
            || folk.Played.ContainsKey($"carry:{player.Id}:{villager}:{to}") || !player.Inventory.HasRoom(context.Catalog.Items[item]))
        {
            return null;
        }

        folk.Carries.Add(new CarryState { Player = player.Id, From = villager, To = to, Item = item, Day = context.State.World.Day });
        folk.Played[$"carry:{player.Id}:{villager}:{to}"] = context.State.World.Day;
        context.Give(player, item);
        return $"Would you take this to {Name(context, to)} for me? Tell them it is from me, and say nothing else. That says it all.";
    }

    private string? Deliver(ISimContext context, PlayerState player, string villager, string from)
    {
        FolkState folk = context.State.Folk;

        if (folk.Carries.FirstOrDefault(known => known.Player == player.Id && known.To == villager && known.From == from) is not { } carry || !player.Inventory.Remove(carry.Item))
        {
            return null;
        }

        folk.Carries.Remove(carry);
        TieState? tie = folk.Tie(from, villager);
        int warm = tie is { Kind: TieKind.Sweethearts } ? 10 : 7;

        if (tie is not null)
        {
            tie.Strength = Math.Clamp(tie.Strength + warm, -100, 100);
            tie.Touched = context.State.World.Day;
            Evolve(context, tie);
        }

        Relationship bond = player.Relationship(villager);
        bond.Points = Math.Clamp(bond.Points + 25, 0, 2500);
        context.State.World.Count("gifts_carried");
        context.State.Villagers[villager].Remember($"Day {context.State.World.Day}: {player.Name} brought a gift from {Name(context, from)}.");
        return $"From {Name(context, from)}? ... Well. Tell them thank you. No, do not. I will tell them myself.";
    }

    private string? Host(ISimContext context, PlayerState player, string villager, string companion)
    {
        FolkState folk = context.State.Folk;

        if (player.Held is not { } meal || context.Catalog.Items[meal].Kind != ItemKind.Food || context.Catalog.Items[meal].Price < 40 || folk.Tie(villager, companion) is not { } tie || !context.Lives(companion)
            || context.State.Villagers[villager].Doing(context.State.Minutes) is not { } doing || !doing.Companions.Contains(companion) || !player.Inventory.Remove(meal))
        {
            return null;
        }

        tie.Strength = Math.Clamp(tie.Strength + 6, -100, 100);
        tie.Touched = context.State.World.Day;
        Evolve(context, tie);

        foreach (string who in (string[])[villager, companion])
        {
            context.State.Villagers[who].Mood = "delighted";
            Relationship bond = player.Relationship(who);
            bond.Points = Math.Clamp(bond.Points + 20, 0, 2500);
        }

        context.State.World.Count("meals_hosted");
        return $"What a spread! {Name(context, companion)} and I could not have asked for better. We will be talking about this for days.";
    }
}
