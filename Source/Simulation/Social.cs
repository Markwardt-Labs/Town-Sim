namespace Markwardt.TownSim;

/// <summary>Talk, gifts, friendship and courtship between players and villagers.</summary>
internal interface ISocial
{
    /// <summary>Starts a talk.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    void Talk(ISimContext context, PlayerState player, string villager);

    /// <summary>Answers the villager with one of the answers on offer; anything else is ignored, so that players only ever say what the game or the storyteller has put to them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="said">The words of the answer chosen.</param>
    void Reply(ISimContext context, PlayerState player, string said);

    /// <summary>Hands the held item over.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>False when the item is not something to give, so the player talks instead.</returns>
    bool Give(ISimContext context, PlayerState player, string villager);

    /// <summary>Sets the flower wreath held on a neighbor, who wears it for the rest of the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The neighbor.</param>
    /// <returns>Whether one was set on them; not when nothing of the kind is held or they wear one already.</returns>
    bool Crown(ISimContext context, PlayerState player, string villager);

    /// <summary>Puts a villager's answer into the talk waiting for it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="request">What was asked.</param>
    /// <param name="reply">The answer.</param>
    void Deliver(ISimContext context, TalkRequest request, DialogueReply reply);

    /// <summary>Changes a friendship, kept between nothing and ten hearts.</summary>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="points">The change.</param>
    void Befriend(PlayerState player, string villager, int points);

    /// <summary>Gets what an item would be worth to a villager as a present.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="item">The item.</param>
    /// <returns>The friendship points, none for something disliked, which no one holds against the giver.</returns>
    int Appeal(ISimContext context, string villager, string item);
}

/// <inheritdoc />
internal sealed class Social : ISocial
{
    /// <inheritdoc />
    public void Talk(ISimContext context, PlayerState player, string villager)
    {
        VillagerState state = context.State.Villagers[villager];
        Relationship bond = player.Relationship(villager);
        state.Facing = player.Facing switch { Direction.Left => Direction.Right, Direction.Right => Direction.Left, Direction.Up => Direction.Down, _ => Direction.Up };

        if (!bond.TalkedToday)
        {
            bond.TalkedToday = true;
            Befriend(player, villager, (context.State.World.Festival.Length > 0 ? 50 : 20) + (state.Mood == "delighted" ? 10 : 0));
        }

        Cover(context, player, villager);
        Present(context, player, villager);
        Teach(context, player, villager);

        if (Confide(context, player, villager))
        {
            return;
        }

        player.Conversation = new Conversation { Villager = villager };
        Ask(context, player, "", null);
    }

    /// <inheritdoc />
    public void Reply(ISimContext context, PlayerState player, string said)
    {
        if (player.Conversation is { Thinking: false } talk && talk.Choices.Contains(said.Trim()))
        {
            if (Answer(context, player, said.Trim()))
            {
                return;
            }

            Ask(context, player, said.Trim().Clip(200), null);
        }
    }

    /// <inheritdoc />
    public bool Give(ISimContext context, PlayerState player, string villager)
    {
        if (player.Held is not { } item || !context.Catalog.Items[item].IsGift)
        {
            return false;
        }

        VillagerState state = context.State.Villagers[villager];
        VillagerInfo info = context.Catalog.Villager(villager)!;
        Relationship bond = player.Relationship(villager);

        if (item == "bouquet")
        {
            if (state.Partner is not null && state.Partner != player.Id)
            {
                context.Toast(player.Id, $"{info.Name}'s heart is already spoken for.");
            }
            else if (bond.Status != RelationshipStatus.None || bond.Hearts < 8)
            {
                context.Toast(player.Id, bond.Status != RelationshipStatus.None ? "You are already courting." : $"{info.Name} is not ready for that yet (8 hearts).");
            }
            else
            {
                bond.Status = RelationshipStatus.Dating;
                state.Partner = player.Id;
                Hand(context, player, state, item);
                context.Announce($"{player.Name} and {info.Name} are now courting!");
            }

            return true;
        }

        if (item == "lantern_pendant")
        {
            bool married = context.State.Villagers.Values.Any(other => other.Partner == player.Id && player.Relationship(other.Id).Status == RelationshipStatus.Married);

            if (bond.Status != RelationshipStatus.Dating || bond.Hearts < 10 || context.State.World.HomeTier < 1 || married)
            {
                context.Toast(player.Id, married ? "You are already married." : $"A proposal needs courtship, 10 hearts and at least a cabin.");
            }
            else
            {
                bond.Status = RelationshipStatus.Married;
                string wed = $"wed_{player.Id}_{villager}";
                context.State.World.Count(wed, context.State.World.Day - context.State.World.Total(wed));
                Hand(context, player, state, item);
                context.Announce($"{player.Name} and {info.Name} are married! Congratulations!");
            }

            return true;
        }

        // A birthday gift counts three times over and does not use up the week's two.
        bool birthday = info.BornOn(context.State.World);

        if (bond.GiftedToday || (!birthday && bond.GiftsThisWeek >= 2))
        {
            return false;
        }

        bond.GiftedToday = true;
        bond.GiftsThisWeek += birthday ? 0 : 1;
        int worth = Appeal(context, villager, item);
        Befriend(player, villager, birthday ? worth * 3 : worth);
        Hand(context, player, state, item);
        return true;
    }

    /// <inheritdoc />
    public bool Crown(ISimContext context, PlayerState player, string villager)
    {
        VillagerState state = context.State.Villagers[villager];
        int day = context.State.World.Day;

        if (player.Held is not { } wreath || !context.Catalog.Wreaths.Contains(wreath) || state.Crowned == day || !player.Inventory.Remove(wreath))
        {
            return false;
        }

        (state.Wreath, state.Crowned) = (wreath, day);
        Befriend(player, villager, 25);
        context.State.World.Count("wreaths");
        state.Bubble = wreath switch
        {
            "sunflower_wreath" => "I feel like the whole of summer!",
            "rosehip_wreath" => "All the colors of the fall. Thank you.",
            "holly_wreath" => "How festive! Mind the prickles.",
            _ => "Spring on my head! Does it suit me?",
        };
        state.BubbleSeconds = 6;
        context.Effect("heart", state.Map, state.X, state.Y - 1.4f);
        context.Sound("pick", state.Map, state.X, state.Y);
        return true;
    }

    /// <inheritdoc />
    public void Deliver(ISimContext context, TalkRequest request, DialogueReply reply)
    {
        if (!context.State.Players.TryGetValue(request.Player, out PlayerState? player) || player.Conversation is not { } talk || talk.Ticket != request.Ticket)
        {
            return;
        }

        VillagerState state = context.State.Villagers[request.Villager];
        // A reply with no words in it would leave the panel blank.
        talk.Line = Tidy(reply.Line, 400) is { Length: > 0 } words ? words : "...";
        talk.Choices = [.. reply.Choices.Select(choice => Tidy(choice, 80)).Where(choice => choice.Length > 0).Take(3)];
        talk.Thinking = false;

        // Only the first few answers of a day move the friendship, so chatting cannot be farmed.
        Relationship bond = player.Relationship(request.Villager);

        if (talk.Turns > 1 && bond.Chats < 3 && reply.Affinity > 0)
        {
            bond.Chats++;
            Befriend(player, request.Villager, Math.Clamp(reply.Affinity, 0, 15));
        }

        string mood = Tidy(reply.Mood, 24);

        if (mood.Length > 0)
        {
            state.Mood = mood;
        }

        if (reply.Memory.Length > 0)
        {
            state.Remember($"Day {context.State.World.Day}: {reply.Memory.Clip(160)}");
        }
    }

    /// <inheritdoc />
    public int Appeal(ISimContext context, string villager, string item)
    {
        VillagerInfo info = context.Catalog.Villager(villager)!;

        // Any picture is a fine present, and one of a view they are fond of is a treasure.
        if (context.Catalog.Paintings.TryGetValue(item, out PaintingInfo? painting))
        {
            return painting.View.Admirers.Contains(villager) ? 80 : 45;
        }

        return info.Loved.Contains(item) ? 80 : info.Welcomes(item) ? 45 : info.Disliked.Contains(item) ? 0 : 20;
    }

    /// <inheritdoc />
    public void Befriend(PlayerState player, string villager, int points)
    {
        Relationship bond = player.Relationship(villager);
        bond.Points = Math.Clamp(bond.Points + points, 0, 2500);
    }

    // Holding an umbrella over somebody caught without one warms them to the holder, once a day.
    private void Cover(ISimContext context, PlayerState player, string villager)
    {
        VillagerInfo info = context.Catalog.Villager(villager)!;
        VillagerState state = context.State.Villagers[villager];
        WorldFacts world = context.State.World;

        if (info.Umbrella is not null || player.Held != "umbrella" || !context.State.Maps.TryGetValue(state.Map, out MapState? map) || map.Falling(world.Weather, context.State.AreaOf(state)) is not (Weather.Rain or Weather.Storm))
        {
            return;
        }

        string covered = $"covered_{player.Id}_{villager}";

        if (world.Total(covered) == world.Day)
        {
            return;
        }

        world.Count(covered, world.Day - world.Total(covered));
        world.Count("shared_umbrellas");
        Befriend(player, villager, 30);
        context.Toast(player.Id, $"You hold your umbrella over {info.Name}, who is glad of it.");
    }

    // At three, six and nine hearts a friend has something put by, handed over the next time they talk.
    private void Present(ISimContext context, PlayerState player, string villager)
    {
        Relationship bond = player.Relationship(villager);
        VillagerInfo info = context.Catalog.Villager(villager)!;

        if (bond.Rewarded >= info.Presents.Count || bond.Hearts < (bond.Rewarded + 1) * 3)
        {
            return;
        }

        Present present = info.Presents[bond.Rewarded];
        ItemInfo item = context.Catalog.Items[present.Item];

        if (!player.Inventory.HasRoom(item))
        {
            context.Toast(player.Id, $"{info.Name} has something for you, once your pack has room.");
            return;
        }

        bond.Rewarded++;
        context.Give(player, present.Item, present.Count);
        context.Toast(player.Id, $"{info.Name} gave you {item.Name} x{present.Count}.");
        context.Sound("gift", player.Map, player.X, player.Y);
    }

    // A song at a time, the next one the friendship has reached, each time they talk.
    private void Teach(ISimContext context, PlayerState player, string villager)
    {
        int hearts = player.Relationship(villager).Hearts;

        if (context.Catalog.Songs.FirstOrDefault(song => song.Teacher == villager && hearts >= song.Hearts && !player.Songs.Contains(song.Id)) is not { } taught)
        {
            return;
        }

        player.Songs.Add(taught.Id);
        context.Toast(player.Id, $"{context.Catalog.Villager(villager)!.Name} teaches you the {taught.Name}. Play it from your songs (N, or the journal).");
        context.Sound("song_" + taught.Id, player.Map, player.X, player.Y);
    }

    private void Hand(ISimContext context, PlayerState player, VillagerState state, string item)
    {
        player.Inventory.Remove(item);
        player.Do(PlayerAct.Gifting, 0.6f, item);
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Effect("heart", player.Map, state.X, state.Y - 1.4f);
        player.Conversation = new Conversation { Villager = state.Id };
        Ask(context, player, "", item);
    }

    // Something a friend has been waiting to say comes before any small talk, one at a time and each only once.
    private bool Confide(ISimContext context, PlayerState player, string villager)
    {
        Relationship bond = player.Relationship(villager);

        if (context.Catalog.Scenes.Where(scene => scene.Villager == villager).ElementAtOrDefault(bond.Heard) is not { } scene || bond.Hearts < scene.Hearts)
        {
            return false;
        }

        bond.Heard++;
        context.State.World.Count("scenes");
        context.State.Villagers[villager].Remember($"Day {context.State.World.Day}: told {player.Name} something private: \"{scene.Line.Clip(100)}\"");
        player.Conversation = new Conversation { Villager = villager, Line = scene.Line, Choices = [scene.Warm, scene.Plain], Scene = scene.Hearts, Turns = 1, Ticket = context.State.World.NextId++ };
        return true;
    }

    // The two answers to a confidence have their own replies; anything else typed is ordinary talk.
    private bool Answer(ISimContext context, PlayerState player, string said)
    {
        Conversation talk = player.Conversation!;

        if (talk.Scene == 0)
        {
            return false;
        }

        SceneInfo scene = context.Catalog.Scenes.First(known => known.Villager == talk.Villager && known.Hearts == talk.Scene);
        talk.Scene = 0;

        if (said != scene.Warm && said != scene.Plain)
        {
            return false;
        }

        bool warm = said == scene.Warm;
        talk.Line = warm ? scene.WarmReply : scene.PlainReply;
        talk.Choices = [];
        talk.Turns++;
        talk.Ticket = context.State.World.NextId++;
        Befriend(player, talk.Villager, warm ? 60 : 20);

        if (warm)
        {
            context.Effect("heart", player.Map, player.X, player.Y - 1.4f);
        }

        return true;
    }

    private void Ask(ISimContext context, PlayerState player, string said, string? gift)
    {
        Conversation talk = player.Conversation!;
        talk.Thinking = true;
        talk.Turns++;
        talk.Ticket = context.State.World.NextId++;
        context.Talks.Add(new TalkRequest { Player = player.Id, Villager = talk.Villager, Said = said, Gift = gift, Ticket = talk.Ticket });
    }

    // Line breaks in what the AI wrote would stretch the panel over the whole screen.
    private string Tidy(string text, int longest)
    {
        return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Clip(longest);
    }
}
