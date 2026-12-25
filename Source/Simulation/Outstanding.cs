namespace Markwardt.TownSim;

/// <summary>What a villager has outstanding with a player, which is the only reason they speak up unasked when a player comes near.</summary>
internal interface IOutstanding
{
    /// <summary>Finds what a villager has waiting for a player.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="player">The player.</param>
    /// <returns>The kind of business, which is a key of the catalog's call outs, or null when there is none.</returns>
    string? Business(ISimContext context, VillagerState villager, PlayerState player);

    /// <summary>Has a villager call out to a player who has come near with business outstanding, and stop once it is dealt with or they are talking.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="seconds">The time passed.</param>
    void Call(ISimContext context, VillagerState villager, float seconds);
}

/// <inheritdoc />
internal sealed class Outstanding(IErrands errands, ISettlement settlement) : IOutstanding
{
    private readonly Dictionary<string, float> rests = [];
    private readonly Dictionary<string, string> calling = [];
    private int day = -1;
    private readonly float reach = 5;
    private readonly float rest = 40;

    /// <inheritdoc />
    public string? Business(ISimContext context, VillagerState villager, PlayerState player)
    {
        WorldFacts world = context.State.World;
        ICatalog catalog = context.Catalog;
        VillagerInfo info = catalog.Villager(villager.Id)!;
        Relationship? bond = player.Relationships.GetValueOrDefault(villager.Id);

        if (context.State.Seek.Inviter == villager.Id && context.State.SeekRefusal is null && context.State.FreeToHide(villager))
        {
            return "invite";
        }

        if (settlement.Asked(context, villager.Id).Any(task => world.Ready.Contains(task.Id)))
        {
            return "task";
        }

        if (errands.Open(catalog, player, villager.Id) is { } errand && errand.Needs.All(need => player.Inventory.CountOf(need.Key) >= need.Value))
        {
            return "errand";
        }

        if (bond?.Task is { } asked && player.Inventory.CountOf(asked.Item) >= asked.Count)
        {
            return "personal";
        }

        if (errands.Request(catalog, player, villager.Id) is { } request && player.Inventory.Any(slot => slot is not null && request.Answers(catalog.Items[slot.Item])))
        {
            return "request";
        }

        if (world.LostBy == villager.Id && world.LostFound)
        {
            return "keepsake";
        }

        if (errands.Chapter(context, player, villager.Id, context.State.Minutes) is not null)
        {
            return "story";
        }

        if (bond is not null && bond.Rewarded < info.Presents.Count && bond.Hearts >= (bond.Rewarded + 1) * 3 && player.Inventory.HasRoom(catalog.Items[info.Presents[bond.Rewarded].Item]))
        {
            return "present";
        }

        if (info.BornOn(world) && bond is not { GiftedToday: true })
        {
            return "birthday";
        }

        return villager.Id == "pell" && world.Letters.Any(letter => !letter.Read && (letter.To is null || letter.To == player.Id)) ? "post" : null;
    }

    /// <inheritdoc />
    public void Call(ISimContext context, VillagerState villager, float seconds)
    {

        // A new day starts every call afresh.
        if (context.State.World.Day != day)
        {
            day = context.State.World.Day;
            rests.Clear();
        }

        rests[villager.Id] = MathF.Max(0, rests.GetValueOrDefault(villager.Id) - seconds);
        string? business = Near(context, villager);

        if (calling.TryGetValue(villager.Id, out string? said) && (business is null || villager.Bubble != said))
        {
            calling.Remove(villager.Id);

            if (villager.Bubble == said)
            {
                (villager.Bubble, villager.BubbleSeconds) = ("", 0);
            }
        }

        if (business is null || villager.Bubble.Length > 0 || villager.Moving || rests[villager.Id] > 0 || villager.Following is not null || context.State.Supper.Holds(villager.Id))
        {
            return;
        }

        string line = business == "invite"
            ? context.Catalog.Hiders.First(known => known.Villager == villager.Id).Invite
            : context.Catalog.Callouts[business][new DayDice(context.State.World.Seed, context.State.World.Day).Below(context.Catalog.Callouts[business].Count, "callout", villager.Id, business)];
        villager.Say(line);
        calling[villager.Id] = line;
        rests[villager.Id] = rest;
    }

    // What they would call about to whoever is near, or null. Nothing is made unless someone is near, as this is asked of everyone at every step.
    private string? Near(ISimContext context, VillagerState villager)
    {
        string? business = null;

        foreach (PlayerState player in context.State.Players.Values)
        {
            if (!player.Connected || player.Map != villager.Map || player.Activity == PlayerActivity.Downed || !(MathF.Abs(player.X - villager.X) < reach && MathF.Abs(player.Y - villager.Y) < reach))
            {
                continue;
            }

            // Nobody is called to while someone beside them is already talking with them.
            if (player.Conversation?.Villager == villager.Id)
            {
                return null;
            }

            if (business is null && !player.InMenu && player.Conversation is null)
            {
                business = Business(context, villager, player);
            }
        }

        return business;
    }
}
