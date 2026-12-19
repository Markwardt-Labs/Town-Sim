namespace Markwardt.TownSim;

/// <summary>The people who wait at an island's outpost: who stands there at each level, and asking them to come and live in the valley.</summary>
internal interface IResidents
{
    /// <summary>Lists who stands at an island's outpost: whoever has not moved in yet and whose level the outpost has nearly reached.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The island's identifier.</param>
    /// <returns>The people, lowest level first.</returns>
    IReadOnlyList<VillagerInfo> Present(ISimContext context, string map);

    /// <summary>Opens the talk with whoever stands on or beside a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who talks.</param>
    /// <param name="target">The tile pointed at.</param>
    /// <returns>True when there was someone there.</returns>
    bool Meet(ISimContext context, PlayerState player, Cell target);

    /// <summary>Asks someone at an outpost to come and live in the valley, which puts them on the message board once the outpost has reached their level.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who asks.</param>
    /// <param name="villager">The villager's identifier.</param>
    void Invite(ISimContext context, PlayerState player, string villager);
}

/// <inheritdoc />
internal sealed class Residents : IResidents
{
    /// <inheritdoc />
    public IReadOnlyList<VillagerInfo> Present(ISimContext context, string map)
        => [.. context.Catalog.Villagers.Where(villager => villager.Island == map && !context.State.Villagers[villager.Id].Arrived && context.State.World.Total("outpost_" + map) >= villager.IslandLevel - 1).OrderBy(villager => villager.IslandLevel)];

    /// <inheritdoc />
    public bool Meet(ISimContext context, PlayerState player, Cell target)
    {
        if (context.State.Maps[player.Map] is not { } map)
        {
            return false;
        }

        foreach (VillagerInfo villager in Present(context, player.Map))
        {
            if (map.Places.TryGetValue("res" + (villager.IslandLevel - 1), out Cell spot)
                && Math.Abs(spot.X - target.X) <= 1 && Math.Abs(spot.Y - target.Y) <= 1
                && MathF.Abs(spot.X + 0.5f - player.X) < 2.6f && MathF.Abs(spot.Y + 0.5f - player.Y) < 2.6f)
            {
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenResident, Player = player.Id, Text = villager.Id });
                return true;
            }
        }

        return false;
    }

    /// <inheritdoc />
    public void Invite(ISimContext context, PlayerState player, string villager)
    {
        if (context.Catalog.Villager(villager) is not { Island: { } island } info
            || context.State.Villagers[villager].Arrived || context.State.World.Total("outpost_" + island) < info.IslandLevel || context.State.World.Total("resident_" + villager) > 0)
        {
            return;
        }

        context.State.World.Count("resident_" + villager);
        context.Sound("build", player.Map, player.X, player.Y);
        context.Announce($"{info.Name} would come to the valley.");
    }
}
