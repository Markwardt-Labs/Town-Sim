namespace Markwardt.TownSim;

/// <summary>The old shrine in the forest, and what the valley gets for filling its bowl.</summary>
internal interface IShrine
{
    /// <summary>Gives everything carried that an offering still wants.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The giver.</param>
    /// <param name="offering">The offering's identifier.</param>
    void Offer(ISimContext context, PlayerState player, string offering);

    /// <summary>Gets how much of an item an offering has been given.</summary>
    /// <param name="world">The world.</param>
    /// <param name="offering">The offering.</param>
    /// <param name="item">The item.</param>
    /// <returns>The count.</returns>
    int Given(WorldFacts world, string offering, string item);
}

/// <inheritdoc />
internal sealed class Shrine(ISkills skills) : IShrine
{
    /// <inheritdoc />
    public void Offer(ISimContext context, PlayerState player, string offering)
    {
        WorldFacts world = context.State.World;

        // Offerings are laid down at the shrine itself, whatever a message from the network may say.
        if (context.Catalog.Offerings.FirstOrDefault(known => known.Id == offering) is not { } info || world.Boons.Contains(offering) || At(context, player) is not { } shrine)
        {
            return;
        }

        int given = 0;

        foreach ((string item, int needed) in info.Needs)
        {
            int share = Math.Min(needed - Given(world, offering, item), player.Inventory.CountOf(item));

            if (share > 0)
            {
                player.Inventory.Remove(item, share);
                world.Count(Total(offering, item), share);
                given += share;
            }
        }

        if (given == 0)
        {
            context.Toast(player.Id, "You carry nothing this offering still wants.");
            return;
        }

        context.Sound("gift", player.Map, player.X, player.Y);

        if (info.Needs.Any(need => Given(world, offering, need.Key) < need.Value))
        {
            context.Toast(player.Id, $"The shrine accepts your {(given == 1 ? "gift" : "gifts")}.");
            return;
        }

        world.Boons.Add(offering);
        world.Count("offerings");
        context.Announce($"The {info.Name} is complete! {info.Boon}");

        foreach (PlayerState other in context.State.Players.Values)
        {
            skills.Refit(context, other);
        }

        if (world.Boons.Count == context.Catalog.Offerings.Count)
        {
            world.Money += 10000;
            context.Announce("Every offering is made. The shrine shines, and leaves 10000g in its bowl.");

            shrine.Sprite = "shrine_lit";
            context.Touch(context.State.MapOf("forest")!);
        }
    }

    /// <inheritdoc />
    public int Given(WorldFacts world, string offering, string item)
        => world.Total(Total(offering, item));

    // Anywhere within reach of the stonework counts.
    private BuildingState? At(ISimContext context, PlayerState player)
        => context.State.AreaOf(player) == "forest" ? context.State.Maps[player.Map].Buildings.FirstOrDefault(building => building.Id == "shrine"
            && player.X > building.X - 2.5f && player.X < building.X + building.Width + 2.5f
            && player.Y > building.Y - 2.5f && player.Y < building.Y + building.Height + 2.5f) : null;

    private string Total(string offering, string item)
        => $"offer_{offering}_{item}";
}
