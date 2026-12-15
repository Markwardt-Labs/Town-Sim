namespace Markwardt.TownSim;

/// <summary>The treasures buried where the old maps say.</summary>
internal interface IHoards
{
    /// <summary>Reads the treasure map a player holds, which marks a spot to dig.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Read(ISimContext context, PlayerState player);

    /// <summary>Digs a tile, raising any treasure marked there, whoever it was marked for.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who digs.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <returns>True when there was treasure.</returns>
    bool Dig(ISimContext context, PlayerState player, MapState map, Cell target);

    /// <summary>Gets whether treasure lies marked under a tile, for a player who is here.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <returns>True when a dig there would raise it.</returns>
    bool Marked(ISimContext context, MapState map, Cell target);
}

/// <inheritdoc />
internal sealed class Hoards : IHoards
{
    private readonly string[] places = ["forest", "river", "coast", "highlands", "marsh", "dunes", "isle", "ruins", "frostpeak", "volcano", "headland", "hollow"];
    private readonly (string Item, int Count)[] spoils = [("diamond", 1), ("ruby", 2), ("emerald", 2), ("gold_bar", 3), ("battery", 2), ("ancient_coin", 4), ("geode", 5), ("silver_ring", 1)];

    /// <inheritdoc />
    public void Read(ISimContext context, PlayerState player)
    {
        if (player.Treasure is not null)
        {
            context.Toast(player.Id, "Dig up what you are already hunting first. It is marked on your map (M, or the right stick).");
            return;
        }

        // Only places that can be walked to hold anything worth the reading. The reef counts only once a farmer can dive to it.
        List<MapState> open = [.. places
            .Concat(context.State.CanDive ? ["reef"] : [])
            .Where(id => context.State.Maps.ContainsKey(id)
                && !context.Catalog.Obstacles.Any(obstacle => obstacle.Area == id && !context.State.World.Cleared.Contains(obstacle.Id)))
            .Select(id => context.State.Maps[id])];

        if (open.Count == 0)
        {
            context.Toast(player.Id, "The map shows country nobody can reach yet. Keep it for later.");
            return;
        }

        MapState map = open[context.Random.Next(open.Count)];
        List<Cell> spots = Spots(context, map);

        if (spots.Count == 0 || !player.Inventory.Remove("treasure_map"))
        {
            return;
        }

        Cell spot = spots[context.Random.Next(spots.Count)];
        player.Treasure = new TreasureState { Map = map.Id, X = spot.X, Y = spot.Y };
        string where = map.Id switch { "isle" => "on Gull Isle", "coast" => "on the coast", "river" => "by the river", "frostpeak" => "on Frostpeak", "reef" => "on the sunken reef", "volcano" => "on the volcano", "headland" => "on Gannet Head", "hollow" => "in the Steaming Hollow", _ => $"in the {map.Id}" };
        context.Toast(player.Id, $"An X {where}. Open the map (M, or the right stick) there and bring a hoe.");
        context.Sound("pick", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public bool Marked(ISimContext context, MapState map, Cell target)
        => Owner(context, map, target) is not null;

    /// <inheritdoc />
    public bool Dig(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (Owner(context, map, target) is not { } owner)
        {
            return false;
        }

        owner.Treasure = null;
        (string item, int count) = spoils[context.Random.Next(spoils.Length)];
        int money = 100 * (4 + context.Random.Next(9));
        context.State.World.Money += money;
        context.State.World.Count("hoards");
        context.Give(player, item, count);
        context.Announce($"{player.Name} unearthed a buried treasure: {money}g and {context.Catalog.Items[item].Name}{(count > 1 ? $" x{count}" : "")}!");
        context.Sound("dig", map.Id, target.X, target.Y);
        context.Effect("leaf", map.Id, target.X + 0.5f, target.Y + 0.4f);
        return true;
    }

    // Players who have left keep their hunt for when they return.
    private PlayerState? Owner(ISimContext context, MapState map, Cell target)
        => context.Active.FirstOrDefault(other => other.Treasure is { } hunt && hunt.Map == map.Id && hunt.X == target.X && hunt.Y == target.Y);

    // Open ground that can be walked to from a way in, trees and rocks being no more than a delay.
    private List<Cell> Spots(ISimContext context, MapState map)
    {
        // No way on any map leads down to the reef, so it is walked from where one lands.
        Queue<Cell> frontier = new(context.State.Maps.Values.SelectMany(from => from.Warps).Where(warp => warp.Map == map.Id).Select(warp => warp.To)
            .Concat(map.Id == "reef" ? [map.Places["spawn"]] : []));
        HashSet<Cell> seen = [.. frontier];
        List<Cell> spots = [];

        while (frontier.TryDequeue(out Cell cell))
        {
            if (map.GroundAt(cell) is Ground.Grass or Ground.Dirt or Ground.Sand or Ground.Dune or Ground.Mud or Ground.Alpine or Ground.Snow or Ground.Seabed or Ground.Ash or Ground.Heath or Ground.Shingle or Ground.Tuff
                && map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && map.SoilAt(cell) is null
                && !map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 3))
            {
                spots.Add(cell);
            }

            foreach (Cell next in (ReadOnlySpan<Cell>)[new(cell.X + 1, cell.Y), new(cell.X - 1, cell.Y), new(cell.X, cell.Y + 1), new(cell.X, cell.Y - 1)])
            {
                if (next.X >= 0 && next.Y >= 0 && next.X < map.Width && next.Y < map.Height && seen.Add(next)
                    && map.GroundAt(next) is not (Ground.Water or Ground.Wall or Ground.Void or Ground.CaveWall or Ground.Chasm or Ground.Crag or Ground.Lava)
                    && map.BuildingAt(next) is null
                    && map.ObjectAt(next) is not { Kind: ObjectKind.Scenery or ObjectKind.Obstacle })
                {
                    frontier.Enqueue(next);
                }
            }
        }

        return spots;
    }
}
