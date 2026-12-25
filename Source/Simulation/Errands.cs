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

    /// <summary>Finds the dish a villager is waiting on a farmer for.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The request, or null when they have none the farmer knows them well enough for, or every one is filled.</returns>
    DishRequestInfo? Request(ICatalog catalog, PlayerState player, string villager);

    /// <summary>Takes a dish held out to a villager in answer to what they asked for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer, holding the dish.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>True when the dish answered a request and was handed over.</returns>
    bool Grant(ISimContext context, PlayerState player, string villager);

    /// <summary>Gets the personal task a villager has asked of a player, or, with none asked, the one they are ready to ask now.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <returns>The task, or null when they are not yet ready to ask the next, or know the player as well as can be.</returns>
    PersonalTask? Personal(ICatalog catalog, PlayerState player, string villager);

    /// <summary>Finds how a villager words the ask for the next level of knowing them on a day: one of its three wordings, the same all day and another on the next.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="level">The level being asked for, 1 to 5.</param>
    /// <param name="day">The day.</param>
    /// <returns>The words, with {count} and {item} still to be filled in.</returns>
    string Wording(ICatalog catalog, string villager, int level, int day);

    /// <summary>Has the villager being talked to ask for their personal task, or take what it asks for, which raises how well they know the player and begins an event for the player alone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    void Personal(ISimContext context, PlayerState player, string villager);

    /// <summary>Finds the next scene of a villager's personal story, or of a story among several villagers that they tell, that a player can have told now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="minutes">The minute of the day.</param>
    /// <returns>The scene, or null when the stories are told, they are not yet close enough, or the hour, the place or what has happened does not suit them.</returns>
    ArcScene? Chapter(ISimContext context, PlayerState player, string villager, float minutes);

    /// <summary>Begins the next scene of a villager's personal story, for the player alone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player, talking with the villager.</param>
    /// <param name="villager">The villager.</param>
    void Story(ISimContext context, PlayerState player, string villager);

    /// <summary>Hands over what an errand asked for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="villager">The villager.</param>
    void Deliver(ISimContext context, PlayerState player, string villager);
}

/// <inheritdoc />
internal sealed class Errands(ISocial social, ICinema cinema) : IErrands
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
            || Request(catalog, player, villager)?.Answers(catalog.Items[item]) == true
            || (villager == tailor && world.Commission is { } order && order.Given < order.Count && catalog.Dyes.Any(dye => dye.Id == order.Dye && dye.Item == item));

    /// <inheritdoc />
    public DishRequestInfo? Request(ICatalog catalog, PlayerState player, string villager)
        => player.Relationships.GetValueOrDefault(villager) is { } bond
            ? catalog.DishRequests.FirstOrDefault(request => request.Villager == villager && !player.DishRequests.Contains(request.Id) && bond.Hearts >= request.Hearts)
            : null;

    /// <inheritdoc />
    public bool Grant(ISimContext context, PlayerState player, string villager)
    {
        if (player.Held is not { } held || !context.State.Villagers.TryGetValue(villager, out VillagerState? neighbor) || !neighbor.Arrived || Request(context.Catalog, player, villager) is not { } request || !request.Answers(context.Catalog.Items[held]))
        {
            return false;
        }

        ItemInfo dish = context.Catalog.Items[held];

        if (!player.Inventory.Remove(held, 1))
        {
            return false;
        }

        VillagerInfo info = context.Catalog.Villager(villager)!;
        player.DishRequests.Add(request.Id);
        context.State.World.Money += request.Reward;
        context.State.World.Count("dish_requests");
        social.Befriend(player, villager, 60 + (20 * request.Potency));
        neighbor.Remember($"Day {context.State.World.Day}: {player.Name} brought me {dish.Name.InSentence}, as I had asked.");
        neighbor.Say(request.Thanks);
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"{info.Name} took the {dish.Name.InSentence}: {request.Reward}g.");
        return true;
    }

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
    public string Wording(ICatalog catalog, string villager, int level, int day)
    {
        string id = $"{villager}_ask{level}";
        string plain = catalog.Play(id)?.Beats.FirstOrDefault()?.Text ?? "Could you bring me {count} {item}? I would like to know you better.";
        IReadOnlyList<string> other = catalog.AskVariants.GetValueOrDefault(id) ?? [];
        int turn = (day + id.Sum(letter => (int)letter)) % (other.Count + 1);

        return turn == 0 ? plain : other[turn - 1];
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
            string asked = Wording(context.Catalog, villager, bond.Level + 1, context.State.World.Day);
            talk.Line = asked.Replace("{count}", task.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal).Replace("{item}", item.Name.InSentence.Counted(task.Count), StringComparison.Ordinal);
            talk.Choices = [];
            talk.Ticket = context.State.World.NextId++;
            return;
        }

        if (context.State.Scene is not null)
        {
            context.Refuse(player, $"{info.Name} is busy.");
            return;
        }

        if (!player.Inventory.Remove(task.Item, task.Count))
        {
            context.Refuse(player, $"You need {task.Count} {item.Name.InSentence.Counted(task.Count)}.");
            return;
        }

        context.Sound("gift", player.Map, player.X, player.Y);
        bond.Task = null;
        bond.Level++;
        bond.Points = Math.Max(bond.Points, context.Catalog.Bonds[bond.Level].Regard);
        context.State.World.Count("bonds");
        neighbor.Remember($"Day {context.State.World.Day}: {player.Name} brought me {task.Count} {item.Name.InSentence.Counted(task.Count)}, and I know them as a {context.Catalog.Bonds[bond.Level].Name.ToLowerInvariant()} now.");
        List<string> songs = [];

        foreach (SongInfo song in context.Catalog.Songs.Where(song => song.Teacher == villager && song.Hearts <= bond.Hearts && !context.State.World.Songs.Contains(song.Id)))
        {
            context.State.World.Songs.Add(song.Id);
            context.State.World.Count("songs");
            songs.Add(song.Name);
        }

        cinema.Begin(context, player, new SceneRun { Play = $"{villager}_bond{bond.Level}", Kind = SceneKind.Bond, Villager = villager, Personal = true, Songs = songs });
    }

    /// <inheritdoc />
    public ArcScene? Chapter(ISimContext context, PlayerState player, string villager, float minutes)
    {
        VillagerState? speaker = context.State.Villagers.GetValueOrDefault(villager);

        bool Open(ArcScene scene, string with)
            => (player.Relationships.GetValueOrDefault(with)?.Hearts ?? 0) >= scene.Hearts
                && (scene.Window is not { } window || window.Holds(minutes))
                && (scene.Map is null || scene.Map == player.Map)
                && context.Holds(player, speaker, scene.Needs);

        if (context.Catalog.BossReactions.FirstOrDefault(reaction => reaction.Villager == villager && player.Arcs.GetValueOrDefault("react_" + reaction.Kind) == 1) is { } told)
        {
            return new ArcScene { Id = told.Play, Title = told.Title, Hearts = 0 };
        }

        if (context.Catalog.Arcs.FirstOrDefault(arc => arc.Villager == villager) is { } story && story.Scenes.Next(player.Arcs.GetValueOrDefault(villager), scene => Open(scene, villager)) is { } next)
        {
            return next;
        }

        return context.Catalog.Tales.Sagas
            .Where(saga => saga.Cast.All(context.Lives))
            .Select(saga => saga.Scenes.Next(player.Arcs.GetValueOrDefault(saga.Key), scene => scene.Teller == villager && Open(scene, villager)))
            .FirstOrDefault(scene => scene is not null);
    }

    /// <inheritdoc />
    public void Story(ISimContext context, PlayerState player, string villager)
    {
        if (!context.State.Villagers.TryGetValue(villager, out VillagerState? neighbor) || !neighbor.Arrived || player.Conversation is not { Staged: false } talk || talk.Villager != villager
            || Chapter(context, player, villager, context.State.Minutes) is not { } scene)
        {
            return;
        }

        if (context.State.Scene is not null)
        {
            context.Refuse(player, $"{context.Catalog.Villager(villager)!.Name} is busy.");
            return;
        }

        if (context.Catalog.BossReactions.FirstOrDefault(reaction => reaction.Play == scene.Id) is { } reaction)
        {
            player.Arcs["react_" + reaction.Kind] = 2;
        }

        cinema.Begin(context, player, new SceneRun { Play = scene.Id, Kind = SceneKind.Arc, Villager = villager, Task = scene.Id, Personal = true });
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
            context.Refuse(player, "You do not have all of it yet.");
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
        context.Announce($"{player.Name} finished {name}'s errand and was given the {context.Catalog.Items[errand.Hat].Name.InSentence}.");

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
}
