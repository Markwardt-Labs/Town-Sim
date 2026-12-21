namespace Markwardt.TownSim;

/// <summary>The stories that go round the settlement: where they begin, how they spread from villager to villager as they spend the day together and what players can do with them.</summary>
internal interface IGossip
{
    /// <summary>Starts a rumor, known to one villager.</summary>
    /// <param name="context">The game.</param>
    /// <param name="topic">The topic of the catalog.</param>
    /// <param name="teller">The villager who knows it first, or empty for the first of the topic's tellers who lives here.</param>
    /// <returns>True when it began; false when the topic is unknown, already going, or nobody who lives here can tell it.</returns>
    bool Start(ISimContext context, string topic, string teller = "");

    /// <summary>Lets yesterday's company pass rumors on and lets old ones be forgotten, before today's plans are made.</summary>
    /// <param name="context">The game.</param>
    void Spread(ISimContext context);

    /// <summary>Starts the rumors the day's news calls for.</summary>
    /// <param name="context">The game.</param>
    void Open(ISimContext context);

    /// <summary>Finds the rumor a villager would tell a player, if they know one the player has not heard.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The rumor, or null.</returns>
    RumorState? News(ISimContext context, PlayerState player, string villager);

    /// <summary>Gets the words a villager tells a rumor in.</summary>
    /// <param name="context">The game.</param>
    /// <param name="rumor">The rumor.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The words, in their version of it.</returns>
    string Told(ISimContext context, RumorState rumor, string villager);

    /// <summary>Has a villager tell a player a rumor, which the player has then heard.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>What they said, or null when they had nothing new.</returns>
    string? Tell(ISimContext context, PlayerState player, string villager);

    /// <summary>Has a player tell a villager a rumor they have heard.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="topic">The rumor.</param>
    /// <returns>What the villager said, or null when the player had not heard it or the villager knows it already.</returns>
    string? Share(ISimContext context, PlayerState player, string villager, string topic);

    /// <summary>Sets a rumor straight with the villager who must be told.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="topic">The rumor.</param>
    /// <returns>What the villager said, or null when it cannot be set straight by this player here and now.</returns>
    string? Straighten(ISimContext context, PlayerState player, string villager, string topic);

    /// <summary>Finds the rumors a player knows are about them that a villager has heard.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The topics.</returns>
    IReadOnlyList<GossipInfo> Held(ISimContext context, string villager);
}

/// <inheritdoc />
internal sealed class Gossip : IGossip
{
    private readonly int perDay = 2;

    /// <inheritdoc />
    public bool Start(ISimContext context, string topic, string teller = "")
    {
        FolkState folk = context.State.Folk;

        if (context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == topic) is not { } info || folk.Rumor(topic) is not null)
        {
            return false;
        }

        string who = teller.Length > 0 && context.Lives(teller) ? teller : info.Tellers.FirstOrDefault(context.Lives) ?? "";

        if (who.Length == 0)
        {
            return false;
        }

        folk.Rumors.Add(new RumorState { Id = topic, Born = context.State.World.Day, Knowers = new() { [who] = 0 } });
        return true;
    }

    /// <inheritdoc />
    public void Spread(ISimContext context)
    {
        GameState state = context.State;
        FolkState folk = state.Folk;
        int today = state.World.Day;
        folk.Rumors.RemoveAll(rumor => context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == rumor.Id) is not { } info || rumor.Cleared || today - rumor.Born > info.Lasts);
        DayDice dice = new(state.World.Seed, today);

        foreach (RumorState rumor in folk.Rumors)
        {
            GossipInfo info = context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id);

            foreach (VillagerState teller in state.Villagers.Values.Where(known => known.Arrived && rumor.Knowers.ContainsKey(known.Id)).OrderBy(known => known.Id, StringComparer.Ordinal).ToList())
            {
                foreach (ScheduleEntry entry in teller.Schedule.Where(known => known.Companions.Count > 0))
                {
                    foreach (string hearer in entry.Companions.Where(id => context.Lives(id) && !rumor.Knowers.ContainsKey(id)).ToList())
                    {
                        // Nobody tells a story to the one it is about unless they are close.
                        if (info.Concerns(hearer) && (folk.Tie(teller.Id, hearer)?.Strength ?? 0) < 30)
                        {
                            continue;
                        }

                        if (dice.Chance(55, "gossip", rumor.Id, teller.Id, hearer, entry.Start))
                        {
                            int version = rumor.Knowers[teller.Id];
                            rumor.Knowers[hearer] = dice.Chance(30, "stretch", rumor.Id, teller.Id, hearer) ? Math.Min(info.Variants.Count - 1, version + 1) : version;
                            rumor.Spread++;
                            Stir(context, info, hearer);
                        }
                    }
                }
            }
        }
    }

    /// <inheritdoc />
    public void Open(ISimContext context)
    {
        int begun = 0;

        foreach (GossipInfo info in context.Catalog.Folk.Gossip.Where(known => known.Needs.Count > 0))
        {
            if (begun >= perDay)
            {
                break;
            }

            if (context.State.Folk.Rumor(info.Id) is null && !context.State.Folk.Played.ContainsKey("told:" + info.Id) && context.Holds(info.Needs) && Start(context, info.Id))
            {
                context.State.Folk.Played["told:" + info.Id] = context.State.World.Day;
                begun++;
            }
        }
    }

    /// <inheritdoc />
    public RumorState? News(ISimContext context, PlayerState player, string villager)
    {
        HashSet<string> heard = context.State.Folk.Heard.GetValueOrDefault(player.Id) ?? [];

        return context.State.Folk.Rumors.Where(rumor => !rumor.Cleared && rumor.Knowers.ContainsKey(villager) && !heard.Contains(rumor.Id)
            && !(context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == rumor.Id) is { } info && info.Concerns(villager) && info.Kind is GossipKind.Secret))
            .OrderByDescending(rumor => rumor.Born).FirstOrDefault();
    }

    /// <inheritdoc />
    public string Told(ISimContext context, RumorState rumor, string villager)
    {
        GossipInfo info = context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id);
        int version = Math.Clamp(rumor.Knowers.GetValueOrDefault(villager), 0, info.Variants.Count - 1);
        return info.Variants[version];
    }

    /// <inheritdoc />
    public string? Tell(ISimContext context, PlayerState player, string villager)
    {
        if (News(context, player, villager) is not { } rumor)
        {
            return null;
        }

        FolkState folk = context.State.Folk;

        if (!folk.Heard.TryGetValue(player.Id, out HashSet<string>? heard))
        {
            folk.Heard[player.Id] = heard = [];
        }

        heard.Add(rumor.Id);
        context.State.World.Count("rumors_heard");
        return Told(context, rumor, villager);
    }

    /// <inheritdoc />
    public string? Share(ISimContext context, PlayerState player, string villager, string topic)
    {
        FolkState folk = context.State.Folk;

        if (folk.Rumor(topic) is not { Cleared: false } rumor || context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == topic) is not { } info
            || !(folk.Heard.GetValueOrDefault(player.Id)?.Contains(topic) ?? false) || rumor.Knowers.ContainsKey(villager) || !context.Lives(villager))
        {
            return null;
        }

        int version = rumor.Knowers.Values.Order().FirstOrDefault();
        rumor.Knowers[villager] = version;
        rumor.Spread++;
        Relationship bond = player.Relationship(villager);
        bond.Points = Math.Clamp(bond.Points + 15 + (info.Concerns(villager) ? info.Warmth * 5 : info.Warmth), 0, 2500);
        Stir(context, info, villager);
        context.State.World.Count("rumors_shared");
        return info.Concerns(villager) ? (info.Warmth < 0 ? "Is that what they are saying? Hm. Thank you for telling me straight." : "Is that so? Well. I will not say I do not like hearing it.") : "I had not heard that. I will keep it close. Mostly.";
    }

    /// <inheritdoc />
    public string? Straighten(ISimContext context, PlayerState player, string villager, string topic)
    {
        FolkState folk = context.State.Folk;

        if (folk.Rumor(topic) is not { Cleared: false } rumor || context.Catalog.Folk.Gossip.FirstOrDefault(known => known.Id == topic) is not { Clear: { } clear } info
            || clear.Speaker != villager || !rumor.Knowers.Any())
        {
            return null;
        }

        if (clear.Item.Length > 0 && (clear.Count <= 0 || player.Inventory.CountOf(clear.Item) < clear.Count))
        {
            return null;
        }

        for (int taken = 0; taken < clear.Count && clear.Item.Length > 0; taken++)
        {
            player.Inventory.Remove(clear.Item);
        }

        rumor.Cleared = true;
        player.Relationship(villager).Points = Math.Clamp(player.Relationship(villager).Points + 60, 0, 2500);
        context.State.World.Count("rumors_cleared");

        if (info.Players)
        {
            context.State.World.Count("reputation_mended");
        }

        return clear.Words;
    }

    /// <inheritdoc />
    public IReadOnlyList<GossipInfo> Held(ISimContext context, string villager)
        => [.. context.State.Folk.Rumors.Where(rumor => !rumor.Cleared && rumor.Knowers.ContainsKey(villager)).Select(rumor => context.Catalog.Folk.Gossip.First(known => known.Id == rumor.Id)).Where(info => info.Players && info.Greeting is { Length: > 0 })];

    // A rumor that reaches someone it is about, with the other one it is about already knowing, stirs what is between the two.
    private void Stir(ISimContext context, GossipInfo info, string hearer)
    {
        if (info.Stir == 0 || !info.Concerns(hearer) || info.About.Count < 2)
        {
            return;
        }

        string other = info.About.First(known => known != hearer);

        if (context.State.Folk.Tie(hearer, other) is { } tie && context.State.Folk.Rumor(info.Id)?.Knowers.ContainsKey(other) == true)
        {
            tie.Strength = Math.Clamp(tie.Strength + info.Stir, -100, 100);
            tie.Touched = context.State.World.Day;
        }
    }
}
