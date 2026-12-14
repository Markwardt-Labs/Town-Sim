namespace Markwardt.TownSim;

/// <summary>The authored storyteller, which carries the game when there is no AI or it does not answer.</summary>
internal interface IScriptedStoryteller
{
    /// <summary>Adds a little life to a new day.</summary>
    /// <param name="context">The game.</param>
    void PlanDay(ISimContext context);

    /// <summary>Answers for a villager.</summary>
    /// <param name="context">The game.</param>
    /// <param name="request">The talk.</param>
    /// <returns>The answer.</returns>
    DialogueReply Talk(ISimContext context, TalkRequest request);
}

/// <inheritdoc />
internal sealed class ScriptedStoryteller(IDirectorActions actions, IErrands errands, IProvisions provisions) : IScriptedStoryteller
{
    /// <inheritdoc />
    public void PlanDay(ISimContext context)
    {
        List<VillagerState> residents = [.. context.State.Villagers.Values.Where(villager => villager.Arrived)];

        if (residents.Count == 0)
        {
            return;
        }

        VillagerState someone = residents[context.Random.Next(residents.Count)];
        VillagerInfo info = context.Catalog.Villager(someone.Id)!;

        if (context.State.Villagers["sable"].Arrived && context.State.World.Requests.All(request => request.Enemy is null) && context.Random.Next(3) == 0)
        {
            IReadOnlyList<string> prey = actions.Prey(context);
            string kind = prey[context.Random.Next(prey.Count)];
            actions.PostBounty(context, "sable", kind, context.Random.Next(3, 7), $"Too many {context.Catalog.Enemies[kind].Plural.ToLowerInvariant()} about. Thin them out and I will pay.");
        }

        if (context.State.World.Requests.Count(request => request.Enemy is null) < 3 && context.Random.Next(3) == 0)
        {
            List<string> wanted = [.. info.Liked.Where(liked => context.Catalog.Items[liked].Price > 0 && provisions.Requestable(context, liked))];

            if (wanted.Count > 0)
            {
                string item = wanted[context.Random.Next(wanted.Count)];
                actions.PostRequest(context, someone.Id, item, context.Random.Next(2, 8), $"Could someone bring me a few of these: {context.Catalog.Items[item].Name.ToLowerInvariant()}? I would be grateful.");
            }
        }

        switch (context.Random.Next(12))
        {
            case 0:
                actions.Encounter(context, "meteor", "settlement", 3, "A falling star landed somewhere near the settlement!");
                break;
            case 1:
                actions.Encounter(context, "forage", context.State.World.Cleared.Contains("causeway") && context.Random.Next(2) == 0 ? "coast" : context.State.World.Cleared.Contains("log") ? "forest" : "settlement", 3, "The morning dew brought up a crop of wild things.");
                break;
            case 2:
                actions.SendLetter(context, info.Name, "I found a spare one of these. Thought of you.", info.Stock.FirstOrDefault(offer => context.Catalog.Items[offer.Item] is { Kind: not ItemKind.Tool, Price: > 0 and <= 100 })?.Item ?? "bread");
                break;
        }

        actions.Say(context, someone.Id, Line(context, info));
    }

    /// <inheritdoc />
    public DialogueReply Talk(ISimContext context, TalkRequest request)
    {
        VillagerInfo info = context.Catalog.Villager(request.Villager)!;
        PlayerState player = context.State.Players[request.Player];
        Relationship bond = player.Relationship(request.Villager);
        string line;

        if (request.Gift is { } gift)
        {
            line = gift is "bouquet" ? "For me? Yes. Oh, yes."
                : gift is "lantern_pendant" ? "A lantern pendant... then my light is yours. I will!"
                : context.Catalog.Paintings.TryGetValue(gift, out PaintingInfo? painting)
                    ? painting.View.Admirers.Contains(info.Id) ? "Oh! That is a place close to my heart. I will hang it where I can see it." : "You painted this yourself? I like it very much. Thank you."
                : info.Loved.Contains(gift) ? "This is my absolute favorite. How did you know?"
                : info.Welcomes(gift) ? "Oh, I like this very much. Thank you."
                : info.Disliked.Contains(gift) ? "Ah. Well. It is the thought, I suppose."
                : "That is kind of you. Thank you.";
        }
        else if (request.Said.Contains("need", StringComparison.OrdinalIgnoreCase))
        {
            RequestState? open = context.State.World.Requests.FirstOrDefault(wanted => wanted.Villager == request.Villager);
            line = open?.Text
                ?? errands.Open(context.Catalog, player, request.Villager)?.Ask
                ?? (context.State.World.LostBy == request.Villager && context.State.World.LostFound
                    ? "Is that my lost thing you have been carrying about? I would dearly like it back."
                    : context.State.World.LostBy == request.Villager
                    ? $"I have lost my {context.Catalog.Keepsakes.First(keepsake => keepsake.Villager == request.Villager).Name.ToLowerInvariant()}. If you come across it, I would be so glad."
                    : $"Nothing pressing. I am glad to offer what I can: {char.ToLowerInvariant(info.Offers[0])}{info.Offers[1..]}");
        }
        else if (request.Said.Contains("settling", StringComparison.OrdinalIgnoreCase))
        {
            line = bond.Hearts >= 4 ? $"Honestly? It is starting to feel like home. {info.Story}" : "One day at a time. Ask me again when we know each other better.";
        }
        else if (request.Said.Length > 0)
        {
            line = "Take care out there.";
        }
        else if (bond.Status == RelationshipStatus.Married)
        {
            line = $"Good to see you, love. {Line(context, info, player)}";
        }
        else
        {
            line = Line(context, info, player);
        }

        bool first = request.Gift is null && request.Said.Length == 0;
        return new DialogueReply { Line = line, Choices = first ? ["How are you settling in?", "Do you need anything?", "See you around."] : [] };
    }

    // What they say when nobody asks them anything: their own words, what suits this part of the day and the season, the weather when it is
    // worth a remark, and something about what the farmer they are talking to has with them.
    private string Line(ISimContext context, VillagerInfo info, PlayerState? player = null)
    {
        List<string> words = [.. info.Lines];

        foreach (SeasonLine remark in info.SeasonLines.Where(known => known.Season == context.State.World.Season))
        {
            words.AddRange(Enumerable.Repeat(remark.Text, 2));
        }

        if (player is not null)
        {
            HashSet<string?> sorts = [Sort(context.Catalog, player.Held), player.Hat is null ? null : "hat"];
            words.AddRange(context.Catalog.HeldLines.Where(known => sorts.Contains(known.Sort)).Select(known => known.Text));
        }

        foreach (PhaseLine greeting in info.Greetings.Where(known => known.Phase == context.State.Phase))
        {
            words.AddRange(Enumerable.Repeat(greeting.Text, 3));
        }

        foreach (WeatherLine remark in context.Catalog.WeatherLines.Where(known => known.Weather == context.State.World.Weather))
        {
            words.AddRange(Enumerable.Repeat(remark.Text, 2));
        }

        return words[context.Random.Next(words.Count)];
    }

    private string? Sort(ICatalog catalog, string? item)
    {
        if (item is null)
        {
            return null;
        }

        if (catalog.Blooms.ContainsKey(item))
        {
            return "bloom";
        }

        return catalog.Items[item].Kind switch
        {
            ItemKind.Fish => "fish",
            ItemKind.Bug => "bug",
            ItemKind.Gem => "gem",
            ItemKind.Food => "food",
            ItemKind.Painting => "painting",
            _ => item == "rod" ? "rod" : null,
        };
    }
}
