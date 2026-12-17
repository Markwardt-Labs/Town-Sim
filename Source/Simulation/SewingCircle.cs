namespace Markwardt.TownSim;

/// <summary>The tailor's commission, which everyone fills together.</summary>
internal interface ISewingCircle
{
    /// <summary>Posts the tailor's commission on its day when none is open.</summary>
    /// <param name="context">The game, on the morning of the new day.</param>
    void NewDay(ISimContext context);

    /// <summary>Hands over the dye a player carries toward the tailor's commission, while talking to the tailor.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Sew(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class SewingCircle(ISocial social, IProvisions provisions) : ISewingCircle
{
    private readonly string[] pieces = ["flag_garland", "pennant", "woven_rug", "dress_form"];

    private readonly string tailor = "teasel";

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        // A commission goes up on the fourth day of each week, sized to the company, and stays up until it is filled.
        WorldFacts world = context.State.World;

        if (world.Commission is not null || world.Day % 7 != 4 || context.State.Villagers.GetValueOrDefault(tailor) is not { Arrived: true })
        {
            return;
        }

        // The rarest colours are only asked for once the flowers behind them have been raised.
        List<DyeInfo> open = [.. context.Catalog.Dyes.Where(dye => (!dye.Rare || dye.Sources.Keys.Any(world.Hybrids.Contains))
            && (provisions.Obtainable(context, dye.Item, false) || dye.Sources.Keys.Any(source => InSeason(context, source))))];

        if (open.Count == 0)
        {
            return;
        }

        DyeInfo next = open[context.Random.Next(open.Count)];
        int company = Math.Max(1, context.Active.Count());
        int wanted = next.Rare ? 2 + company : 4 + (2 * company);
        world.Commission = new CommissionState { Dye = next.Id, Count = wanted };
        context.Announce($"The sewing circle has a commission: {wanted} {next.Name.ToLowerInvariant()} dye, which Teasel will take in a talk.");
    }

    /// <inheritdoc />
    public void Sew(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (player.Conversation?.Villager != tailor || world.Commission is not { } order || context.Catalog.Dyes.FirstOrDefault(known => known.Id == order.Dye) is not { } dye)
        {
            return;
        }

        int count = Math.Min(player.Inventory.CountOf(dye.Item), order.Count - order.Given);

        if (count <= 0 || !player.Inventory.Remove(dye.Item, count))
        {
            context.Toast(player.Id, $"The circle wants {order.Count - order.Given} more {dye.Name.ToLowerInvariant()} dye. You carry none.");
            return;
        }

        order.Given += count;
        context.Sound("gift", player.Map, player.X, player.Y);

        if (order.Given < order.Count)
        {
            context.Toast(null, $"{player.Name} brought {count} {dye.Name.ToLowerInvariant()} dye to the sewing circle ({order.Given}/{order.Count}).");
            return;
        }

        // Twice what the dye would have fetched, which is still no more than the plants themselves were worth.
        int reward = order.Count * dye.Price * 2;
        string piece = pieces[world.Total("commissions") % pieces.Length];
        world.Commission = null;
        world.Money += reward;
        world.Count("commissions");

        foreach (PlayerState other in context.Active)
        {
            social.Befriend(other, tailor, 100);
        }

        world.Letters.Add(new Letter
        {
            Id = world.NextId++,
            From = context.Catalog.Villager(tailor)!.Name,
            Text = $"The circle has finished the {dye.Name.ToLowerInvariant()} work, and not a stitch is out of place. Here is a little something to hang or lay where it will be admired.",
            Gift = piece,
            Day = world.Day,
        });
        context.State.Villagers[tailor].Remember($"Day {world.Day}: the sewing circle finished my {dye.Name.ToLowerInvariant()} commission.");
        context.Announce($"The sewing circle finished its {dye.Name.ToLowerInvariant()} commission ({reward}g). Check the mail.");
    }

    // A colour is worth asking for while something that makes it can still be grown or gathered.
    private bool InSeason(ISimContext context, string source)
        => context.Catalog.Crops.TryGetValue(source, out CropInfo? crop) && crop.IsHybrid
            ? context.State.World.Projects.Contains("greenhouse") || context.State.World.Heated || (crop.Seasons.Contains(context.State.World.Season) && crop.CanStillRipen(context.State.World)) || provisions.Obtainable(context, source, false)
            : provisions.Requestable(context, source);
}
