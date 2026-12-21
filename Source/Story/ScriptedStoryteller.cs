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

    /// <summary>Tells whether the settlement stands as a rumor describes, whatever its rest.</summary>
    /// <param name="context">The game.</param>
    /// <param name="rumor">The rumor.</param>
    /// <returns>True when every condition it gives holds.</returns>
    bool Fits(ISimContext context, RumorInfo rumor);
}

/// <inheritdoc />
internal sealed class ScriptedStoryteller(IDirectorActions actions, IErrands errands, IBonds bonds) : IScriptedStoryteller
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

        switch (context.Random.Next(12))
        {
            case 0:
                actions.Encounter(context, "meteor", "settlement", 3, "A falling star landed somewhere near the settlement!");
                break;
            case 1:
                actions.Encounter(context, "forage", context.State.World.Cleared.Contains("causeway") && context.Random.Next(2) == 0 ? "coast" : context.State.World.Cleared.Contains("log") ? "forest" : "settlement", 3, "The morning dew brought up a crop of wild things.");
                break;
            case 4:
                actions.IslanderLetter(context, "");
                break;
            case 3:
                actions.Sighting(context, "A trading sail was seen off the coast.");
                break;
            case 2:
                actions.SendLetter(context, info.Name, "I found a spare one of these. Thought of you.", info.Stock.FirstOrDefault(offer => context.Catalog.Items[offer.Item].Price <= 100 && actions.Giftable(context, offer.Item))?.Item ?? "bread");
                break;
            case 5:
            case 6:
                Rumor(context);
                break;
            case 7:
                Warm(context, someone.Id);
                break;
            case 8:
                Whisper(context);
                break;
            case 9:
                Fall(context);
                break;
        }

        actions.Say(context, someone.Id, Line(context, info));
    }

    // The same beats the director's tools make, taken without the AI: a pair draws closer, a rumor starts, or two who were at odds fall out over what they have long argued about.
    private void Warm(ISimContext context, string villager)
    {
        List<TieState> ties = [.. context.State.Folk.Ties.Where(tie => tie.Other(villager).Length > 0 && context.Lives(tie.Other(villager)) && tie.Kind is not TieKind.Feuding)];

        if (ties.Count > 0)
        {
            TieState tie = ties[context.Random.Next(ties.Count)];
            actions.NudgeTie(context, tie.A, tie.B, tie.Kind == TieKind.Rivals ? "reconcile" : tie.Strength < 0 ? "cool" : "warm");
        }
    }

    private void Whisper(ISimContext context)
    {
        IReadOnlyList<string> pool = bonds.Pool(context);

        if (pool.Count > 0)
        {
            actions.SeedRumor(context, pool[context.Random.Next(pool.Count)]);
        }
    }

    private void Fall(ISimContext context)
    {
        List<DisputeInfo> fitting = [.. context.Catalog.Folk.Disputes.Where(dispute => context.State.Folk.Dispute(dispute.Id) is null && context.Lives(dispute.A) && context.Lives(dispute.B) && context.Holds(dispute.Needs)
            && context.State.Folk.Tie(dispute.A, dispute.B) is { Kind: TieKind.Rivals or TieKind.Feuding })];

        if (fitting.Count > 0)
        {
            DisputeInfo chosen = fitting[context.Random.Next(fitting.Count)];
            actions.OpenQuarrel(context, chosen.A, chosen.B);
        }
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
                : info.Loved.Contains(gift) ? context.Voice(info.Id, player, VoiceKind.Love, false) ?? "This is my absolute favorite. How did you know?"
                : info.Welcomes(gift) ? context.Voice(info.Id, player, VoiceKind.Like, false) ?? "Oh, I like this very much. Thank you."
                : info.Disliked.Contains(gift) ? context.Voice(info.Id, player, VoiceKind.Dislike, false) ?? "Ah. Well. It is the thought, I suppose."
                : context.Voice(info.Id, player, VoiceKind.Neutral, false) ?? "That is kind of you. Thank you.";
        }
        else if (request.Said.Contains("need", StringComparison.OrdinalIgnoreCase))
        {
            line = errands.Open(context.Catalog, player, request.Villager)?.Ask
                ?? errands.Request(context.Catalog, player, request.Villager)?.Ask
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
            line = context.Voice(info.Id, player, VoiceKind.Farewell, false) ?? "Take care out there.";
        }
        else if (bond.Status == RelationshipStatus.Married)
        {
            line = $"Good to see you, love. {Line(context, info, player)}";
        }
        else if (context.State.Villagers[info.Id].Closed && info.Stock.Count > 0)
        {
            line = $"{context.Catalog.Closing(info.Id)} {Line(context, info, player)}";
        }
        else
        {
            line = Line(context, info, player);
        }

        string[] choices = request.Gift is not null ? []
            : request.Said.Length == 0 ? ["How are you settling in?", "Do you need anything?", "See you around."]
            : request.Said.Contains("need", StringComparison.OrdinalIgnoreCase) ? ["How are you settling in?", "See you around."]
            : request.Said.Contains("settling", StringComparison.OrdinalIgnoreCase) ? ["Do you need anything?", "See you around."]
            : [];

        return new DialogueReply { Line = line, Choices = choices };
    }

    // A letter that fits the way the settlement stands, drawn from those whose conditions hold and that have rested long enough.
    private void Rumor(ISimContext context)
    {
        WorldFacts world = context.State.World;
        List<RumorInfo> fitting = [.. context.Catalog.Rumors.Where(rumor => Fits(context, rumor) && (world.Total("rumor_" + rumor.Id) == 0 || world.Day - world.Total("rumor_" + rumor.Id) >= rumor.Rest))];

        if (fitting.Count == 0)
        {
            return;
        }

        RumorInfo chosen = fitting[context.Random.Next(fitting.Count)];

        if (actions.SendLetter(context, chosen.From, chosen.Text, chosen.Gift).StartsWith("Sent", StringComparison.Ordinal))
        {
            world.Count("rumor_" + chosen.Id, world.Day - world.Total("rumor_" + chosen.Id));
        }
    }

    /// <inheritdoc />
    public bool Fits(ISimContext context, RumorInfo rumor)
    {
        WorldFacts world = context.State.World;
        int residents = context.State.Villagers.Values.Count(villager => villager.Arrived);

        return (rumor.Season is null || rumor.Season == world.Season)
            && (rumor.Weather is null || rumor.Weather == world.Weather)
            && Lives(context, rumor.Resident)
            && Lives(context, rumor.Alongside)
            && (rumor.Island is null || world.Total("outpost_" + rumor.Island) >= rumor.Level)
            && (rumor.Boss is null || world.Total("boss_day_" + rumor.Boss) > 0)
            && (rumor.Unfelled is null || world.Total("boss_day_" + rumor.Unfelled) == 0)
            && (rumor.Song is null || world.Songs.Contains(rumor.Song))
            && (rumor.Boon is null || world.Boons.Contains(rumor.Boon))
            && (rumor.Perk is null || context.Active.Any(player => player.Perks.Contains(rumor.Perk)))
            && world.Total("ship_level") >= rumor.Ships
            && world.Total("bosses") >= rumor.Bosses
            && world.Total("docks") >= rumor.Docks
            && world.Total("outposts") >= rumor.Outposts
            && world.Total("books") >= rumor.Books
            && world.Total("festivals") >= rumor.Festivals
            && residents >= rumor.Residents
            && context.Catalog.Villagers.Count(villager => villager.Island is not null && context.State.Villagers[villager.Id].Arrived) >= rumor.Islanders
            && (!rumor.Armored || context.Active.Any(player => player.Armor is not null));
    }

    private bool Lives(ISimContext context, string? villager)
        => villager is null || context.State.Villagers.GetValueOrDefault(villager) is { Arrived: true };

    // What they say when nobody asks them anything: their own words, what suits this part of the day and the season, the weather when it is worth a remark, and something about what the farmer they are talking to has with them.
    private string Line(ISimContext context, VillagerInfo info, PlayerState? player = null)
    {
        if (player is not null && context.Random.Next(100) < 16 && context.Voice(info.Id, player, VoiceKind.Greeting) is { } welcome)
        {
            return welcome;
        }

        if (context.Random.Next(100) < 55 && context.Voice(info.Id, player, VoiceKind.Talk) is { } spoken)
        {
            return spoken;
        }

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

        if (player is not null)
        {
            foreach (HungerLine remark in context.Catalog.HungerLines.Where(known => known.Villager == info.Id && known.Fits(player)))
            {
                words.AddRange(Enumerable.Repeat(remark.Text, remark.State is "hungry" or "starving" ? 4 : 3));
            }
        }

        foreach (PhaseLine greeting in info.Greetings.Where(known => known.Phase == context.State.Phase))
        {
            words.AddRange(Enumerable.Repeat(greeting.Text, 3));
        }

        words.AddRange(Timely(context, info));

        if (player is not null)
        {
            words.AddRange(bonds.Lines(context, info, player).SelectMany(line => Enumerable.Repeat(line, 2)));
        }

        foreach (WeatherLine remark in context.Catalog.WeatherLines.Where(known => known.Weather == context.State.World.Weather))
        {
            words.AddRange(Enumerable.Repeat(remark.Text, 2));
        }

        return words[context.Random.Next(words.Count)];
    }

    // What suits the hour they are spoken to at, and what they are in the middle of: their own words for the hour, a template or a line for the kind of thing they are doing, and a line about whoever they are with.
    private List<string> Timely(ISimContext context, VillagerInfo info)
    {
        float minutes = context.State.Minutes;
        ICatalog catalog = context.Catalog;
        List<string> words = [];

        foreach (HourLine line in catalog.HourLines.Where(known => known.Villager == info.Id && known.Window.Holds(minutes)))
        {
            words.AddRange(Enumerable.Repeat(line.Text, 5));
        }

        if (context.State.Villagers.GetValueOrDefault(info.Id) is not { Following: null } villager || villager.Doing(minutes) is not { } entry)
        {
            return words;
        }

        IReadOnlyList<string> tags = catalog.Activities.FirstOrDefault(known => known.Id == entry.Id)?.Tags ?? [];
        List<DoingLine> templates = [.. catalog.DoingLines.Where(known => known.Match == "*")];

        if (templates.Count > 0)
        {
            words.AddRange(Enumerable.Repeat(Told(context, templates[context.Random.Next(templates.Count)], entry), 2));
        }

        foreach (DoingLine line in catalog.DoingLines.Where(known => known.Match != "*" && known.Suits(entry.Id, tags)))
        {
            words.AddRange(Enumerable.Repeat(Told(context, line, entry), 4));
        }

        if (entry.Companions.Count == 0)
        {
            return words;
        }

        List<DoingLine> general = [.. catalog.CompanionLines.Where(known => known.Match == "*")];

        if (general.Count > 0)
        {
            words.AddRange(Enumerable.Repeat(Told(context, general[context.Random.Next(general.Count)], entry), 3));
        }

        foreach (DoingLine line in catalog.CompanionLines.Where(known => known.Match != "*" && known.Suits(entry.Id, tags)))
        {
            words.AddRange(Enumerable.Repeat(Told(context, line, entry), 4));
        }

        return words;
    }

    // Puts what they are doing, where and with whom into a line, in the first person.
    private string Told(ISimContext context, DoingLine line, ScheduleEntry entry)
    {
        string[] names = [.. entry.Companions.Select(id => context.Catalog.Villager(id)?.Name.Split(' ')[0] ?? id)];
        string doing = entry.Activity.Replace("their ", "my ", StringComparison.Ordinal).Replace("themselves", "myself", StringComparison.Ordinal).Replace(" them ", " me ", StringComparison.Ordinal);

        return line.Text
            .Replace("{doing}", doing, StringComparison.Ordinal)
            .Replace("{place}", entry.Place.Replace('_', ' '), StringComparison.Ordinal)
            .Replace("{companion}", names.FirstOrDefault() ?? "a neighbor", StringComparison.Ordinal)
            .Replace("{company}", string.Join(" and ", names), StringComparison.Ordinal);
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
