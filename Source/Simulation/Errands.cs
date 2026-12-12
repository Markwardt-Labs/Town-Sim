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
}
