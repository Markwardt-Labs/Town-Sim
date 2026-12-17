namespace Markwardt.TownSim;

/// <summary>The personal errands villagers trust a good friend with.</summary>
internal interface IErrands
{
    /// <summary>Finds the errand a villager is waiting on a farmer for.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The errand, or null when they are not yet close enough or it is already done.</returns>
    ErrandInfo? Open(ICatalog catalog, PlayerState player, string villager);

    /// <summary>Gets whether a villager is waiting on a farmer to bring an item, for their errand or the sewing circle.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="world">The settlement.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when it is asked for, so that it is not to be taken as a present.</returns>
    bool Awaits(ICatalog catalog, WorldFacts world, PlayerState player, string villager, string item);

    /// <summary>Gets the personal task a villager has asked of a player, or, with none asked, the one they are ready to ask now.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The task, or null when they are not yet ready to ask the next, or know the player as well as can be.</returns>
    PersonalTask? Personal(ICatalog catalog, PlayerState player, string villager);

    /// <summary>Has the villager being talked to ask for their personal task, or take what it asks for, which raises how well they know the player and begins an event for the player alone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    void Personal(ISimContext context, PlayerState player, string villager);

    /// <summary>Tells the next line of the personal event a player is in, and ends it after the last.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Advance(ISimContext context, PlayerState player);

    /// <summary>Hands over what an errand asked for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="villager">The villager.</param>
    void Deliver(ISimContext context, PlayerState player, string villager);
}

/// <inheritdoc />
internal sealed class Errands(ISocial social) : IErrands
{
    private readonly int hearts = 4;
    private readonly string tailor = "teasel";

    /// <inheritdoc />
    public ErrandInfo? Open(ICatalog catalog, PlayerState player, string villager)
        => !player.Errands.Contains(villager) && player.Relationships.GetValueOrDefault(villager)?.Hearts >= hearts
            ? catalog.Errands.FirstOrDefault(errand => errand.Villager == villager)
            : null;

    /// <inheritdoc />
    public bool Awaits(ICatalog catalog, WorldFacts world, PlayerState player, string villager, string item)
        => Open(catalog, player, villager)?.Needs.ContainsKey(item) == true
            || (villager == tailor && world.Commission is { } order && order.Given < order.Count && catalog.Dyes.Any(dye => dye.Id == order.Dye && dye.Item == item));

    /// <inheritdoc />
    public PersonalTask? Personal(ICatalog catalog, PlayerState player, string villager)
    {
        Relationship? bond = player.Relationships.GetValueOrDefault(villager);

        if (bond?.Task is { } asked)
        {
            return asked;
        }

        int level = bond?.Level ?? 0;

        return level + 1 >= catalog.Bonds.Count || (bond?.Points ?? 0) < catalog.Bonds[level + 1].Regard ? null : Wanted(catalog, villager, level + 1);
    }

    /// <inheritdoc />
    public void Personal(ISimContext context, PlayerState player, string villager)
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? neighbor) || !neighbor.Arrived || player.Conversation is not { Staged: false } talk || talk.Villager != villager || Personal(context.Catalog, player, villager) is not { } task)
        {
            return;
        }

        Relationship bond = player.Relationship(villager);
        ItemInfo item = context.Catalog.Items[task.Item];
        VillagerInfo info = context.Catalog.Villager(villager)!;

        if (bond.Task is null)
        {
            bond.Task = task;
            talk.Line = $"Could you bring me {task.Count} {item.Name.ToLowerInvariant()}? I would like to know you better.";
            talk.Choices = [];
            talk.Ticket = context.State.World.NextId++;
            return;
        }

        if (!player.Inventory.Remove(task.Item, task.Count))
        {
            context.Toast(player.Id, $"You need {task.Count} {item.Name.ToLowerInvariant()}.");
            return;
        }

        bond.Task = null;
        bond.Level++;
        bond.Points = Math.Max(bond.Points, context.Catalog.Bonds[bond.Level].Regard);
        context.State.World.Count("bonds");
        neighbor.Remember($"Day {context.State.World.Day}: {player.Name} brought me {task.Count} {item.Name.ToLowerInvariant()}, and I know them as a {context.Catalog.Bonds[bond.Level].Name.ToLowerInvariant()} now.");
        List<string> lines = Event(context, info, bond.Level);

        foreach (SongInfo song in context.Catalog.Songs.Where(song => song.Teacher == villager && song.Hearts <= bond.Hearts && !context.State.World.Songs.Contains(song.Id)))
        {
            context.State.World.Songs.Add(song.Id);
            lines.Insert(lines.Count - 1, $"Let me teach you the {song.Name}. Now everyone here can play it.");
        }

        player.Moving = false;
        player.Visiting = villager;
        player.Conversation = new Conversation { Villager = villager, Staged = true, Lines = lines };
        Say(context, player);
        context.Effect("heart", neighbor.Map, neighbor.X, neighbor.Y - 1.4f);
        context.Sound("gift", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Advance(ISimContext context, PlayerState player)
    {
        if (player.Conversation is not { Staged: true, Lines.Count: > 0 } talk)
        {
            return;
        }

        talk.Step++;

        if (talk.Step < talk.Lines.Count)
        {
            Say(context, player);
            return;
        }

        player.Conversation = null;
        player.Visiting = null;
    }

    /// <inheritdoc />
    public void Deliver(ISimContext context, PlayerState player, string villager)
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? neighbor) || !neighbor.Arrived || Open(context.Catalog, player, villager) is not { } errand)
        {
            return;
        }

        if (!player.Inventory.Covers(errand.Needs))
        {
            context.Toast(player.Id, "You do not have all of it yet.");
            return;
        }

        foreach ((string item, int count) in errand.Needs)
        {
            player.Inventory.Remove(item, count);
        }

        string name = context.Catalog.Villager(villager)!.Name;
        player.Errands.Add(villager);
        context.State.World.Money += errand.Reward;
        context.State.World.Count("errands");
        social.Befriend(player, villager, 250);
        neighbor.Remember($"Day {context.State.World.Day}: {player.Name} ran my errand, {errand.Title.ToLowerInvariant()}.");
        context.Give(player, errand.Hat);
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Announce($"{player.Name} finished {name}'s errand and was given the {context.Catalog.Items[errand.Hat].Name.ToLowerInvariant()}.");

        // Everyone has trusted them with something now. One crowned before a newcomer moved in keeps the one they have.
        if (player.Errands.Count == context.Catalog.Errands.Count && !player.Crowned && player.Hat != "crown" && player.Inventory.CountOf("crown") == 0)
        {
            player.Crowned = true;
            context.Give(player, "crown");
            context.Announce($"Every neighbor has had help from {player.Name}, who is given the valley's crown.");
        }
    }

    // What a villager would like brought to know a player better: something they like, cheapest first, more of it for each level, and dearer things as it goes.
    private PersonalTask Wanted(ICatalog catalog, string villager, int level)
    {
        VillagerInfo info = catalog.Villager(villager)!;
        List<ItemInfo> liked = [.. info.Loved.Concat(info.Liked).Distinct().Select(id => catalog.Items[id]).Where(item => item.Price > 0).OrderBy(item => item.Price).ThenBy(item => item.Id, StringComparer.Ordinal)];
        ItemInfo item = liked[Math.Min(level - 1, liked.Count - 1)];

        return new PersonalTask { Item = item.Id, Count = Math.Clamp((int)Math.Ceiling(40.0 * level / item.Price), 1, 10) };
    }

    // How they take it, a few words for each step: thanks, what they love, what they are like, where they have come from, and that they are close.
    private List<string> Event(ISimContext context, VillagerInfo info, int level)
        => level switch
        {
            1 => ["Thank you. I do not say this to everyone, but I am glad you came by.", "We are not strangers now. Come and talk whenever you like."],
            2 => ["You have become a friend to me. I mean that.", $"A friend should know what I love: {string.Join(", ", info.Loved.Select(item => context.Catalog.Items[item].Name.ToLowerInvariant()))}."],
            3 => ["I trust you, and I do not say that lightly.", $"Here is how I am, more or less: {info.Personality}"],
            4 => ["There are few I would tell this to.", $"This is my history, plainly: {info.Backstory}"],
            _ => ["You have been with me through everything.", "I would trust you with anything. Thank you for knowing me."],
        };

    // Each line of a personal event is shown to the one in it, with the way on.
    private void Say(ISimContext context, PlayerState player)
    {
        Conversation talk = player.Conversation!;
        talk.Line = talk.Lines[talk.Step];
        talk.Choices = [talk.Step == talk.Lines.Count - 1 ? "Goodbye" : "Continue"];
        talk.Ticket = context.State.World.NextId++;
    }
}
