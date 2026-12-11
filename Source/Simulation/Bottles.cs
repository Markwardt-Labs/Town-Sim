namespace Markwardt.TownSim;

/// <summary>Notes that come up on the line in bottles, read one by one and in order by anyone.</summary>
internal interface IBottles
{
    /// <summary>Now and then brings up a bottle with a catch, while there is a note nobody has found.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    void Find(ISimContext context, PlayerState player);

    /// <summary>Sets a bottle down somewhere, while there is a note nobody has found.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map it lands on.</param>
    /// <param name="x">The tile column.</param>
    /// <param name="y">The tile row.</param>
    /// <returns>Whether one was left.</returns>
    bool Leave(ISimContext context, string map, float x, float y);

    /// <summary>Opens the bottle a player holds, reading the next note.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Open(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Bottles : IBottles
{
    /// <inheritdoc />
    public void Find(ISimContext context, PlayerState player)
    {
        if (Spoken(context) < context.Catalog.Bottles.Count && context.Random.Next(100) < 7)
        {
            context.Give(player, "message_bottle");
            context.Toast(player.Id, "A bottle came up too, with a paper inside. Hold it and use it to read.");
        }
    }

    /// <inheritdoc />
    public bool Leave(ISimContext context, string map, float x, float y)
    {
        if (Spoken(context) >= context.Catalog.Bottles.Count)
        {
            return false;
        }

        context.Drop("message_bottle", 1, map, x, y);
        return true;
    }

    /// <inheritdoc />
    public void Open(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;

        if (!player.Inventory.Remove("message_bottle"))
        {
            return;
        }

        if (world.Bottles >= context.Catalog.Bottles.Count)
        {
            context.Toast(player.Id, "The paper inside has gone to pulp.");
            return;
        }

        int index = world.Bottles++;
        BottleInfo note = context.Catalog.Bottles[index];
        world.Count("bottles");

        if (note.Gift is not null)
        {
            context.Give(player, note.Gift, note.Count);
        }

        context.Sound("pick", player.Map, player.X, player.Y);
        context.Events.Add(new SimEvent { Kind = SimEventKind.OpenBottle, Player = player.Id, X = index });
    }

    // Bottles still unopened, wherever they are kept, hold notes already spoken for.
    private int Spoken(ISimContext context)
        => context.State.World.Bottles + context.State.Players.Values.Sum(other => other.Inventory.CountOf("message_bottle"))
            + context.State.Drops.Where(drop => drop.Item == "message_bottle").Sum(drop => drop.Count)
            + context.State.Maps.Values.SelectMany(map => map.Objects.Values).Sum(kept => (kept.Contents?.CountOf("message_bottle") ?? 0) + (kept is { Item: "pedestal", Text: "message_bottle" } ? 1 : 0));
}
