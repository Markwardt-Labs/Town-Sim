namespace Markwardt.TownSim;

/// <summary>The pools the tide leaves along the shores each morning, each with something living in it to look at.</summary>
internal interface ITidePools
{
    /// <summary>Washes yesterday's pools away and leaves new ones.</summary>
    /// <param name="context">The game, already on the new day.</param>
    void NewDay(ISimContext context);

    /// <summary>Has a farmer look into a pool, or offer a hermit crab a new shell where they hold one.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who looks.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile of the pool.</param>
    void Peer(ISimContext context, PlayerState player, MapState map, Cell target);
}

/// <inheritdoc />
internal sealed class TidePools(IPathfinder pathfinder, ISkills skills) : ITidePools
{
    private readonly (string Map, int Pools)[] shores = [("coast", 3), ("isle", 2), ("headland", 2), ("reef", 2), ("seacave", 2), ("corsair", 2), ("mangrove", 2), ("cinder", 2), ("glacier", 2)];
    private readonly string hermit = "hermit";
    private readonly string housed = "hermit_moved";
    private readonly string shell = "shell";
    private readonly int practice = 4;
    private readonly int pearlChance = 10;
    private readonly int reach = 2;

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach (int index in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.TidePool).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
                context.Touch(map, map.CellAt(index));
            }
        }

        foreach ((string id, int pools) in shores)
        {
            if (context.State.ZoneOf(id) is { } zone)
            {
                Leave(context, zone, pools);
            }
        }
    }

    /// <inheritdoc />
    public void Peer(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.ObjectAt(target) is not { Kind: ObjectKind.TidePool } pool)
        {
            return;
        }

        if (pool.Item == hermit && player.Held == shell)
        {
            House(context, player, map, target, pool);
            return;
        }

        string kind = pool.Item == housed ? hermit : pool.Item;

        if (context.Catalog.Tidelings.FirstOrDefault(known => known.Id == kind) is not { } creature)
        {
            return;
        }

        context.Read(player, creature.Name, pool.Item == housed ? "The hermit crab potters about, very pleased with its new shell." : creature.Sight);
        context.Sound("skip", map.Id, target.X, target.Y);

        // The first look at each pool teaches something, however often it is looked into after.
        if (pool.Age == 0)
        {
            pool.Age = 1;
            context.Touch(map, target);
            skills.Practice(context, player, SkillKind.Foraging, practice);
        }

        if (context.State.World.TideFinds.Add(kind))
        {
            context.State.World.Count("tide_kinds");
            context.Announce($"{player.Name} found {creature.Name.InSentence.WithArticle} in a tide pool!");
        }
    }

    private void House(ISimContext context, PlayerState player, MapState map, Cell target, MapObject pool)
    {
        if (!player.Inventory.Remove(shell))
        {
            return;
        }

        pool.Item = housed;
        context.Touch(map, target);
        context.State.World.Count("hermits");
        skills.Practice(context, player, SkillKind.Foraging, practice);
        string left = context.Random.Next(pearlChance) == 0 ? "pearl" : context.Random.Next(2) == 0 ? "sea_glass" : "coral";
        context.Give(player, left);

        if (left == "pearl")
        {
            context.State.World.Count("pearls");
        }

        context.Effect("heart", map.Id, target.X + 0.5f, target.Y);
        context.Sound("pick", map.Id, target.X, target.Y);
        context.Toast(player.Id, $"The hermit crab looks the shell over, backs out of the old one and in it goes. Under the old one lay {context.Catalog.Items[left].Name.InSentence.WithArticle}.");
    }

    // Pools lie on open sand or shingle close to the water and off the ways across it, where they can be walked to, each with a different creature.
    private void Leave(ISimContext context, Zone zone, int pools)
    {
        MapState map = zone.Map;

        if (!map.TryPlace(zone.Id, "spawn", out Cell start))
        {
            return;
        }

        (Ground[] floors, Ground wet) = Shore(context, zone.Id);
        List<Cell> shore = [.. zone.Cells.Where(cell => Strand(context, map, cell, floors, wet))];
        List<TideInfo> living = [.. context.Catalog.Tidelings.Where(creature => creature.Seasons.Contains(context.State.World.Season) && creature.Maps.Contains(zone.Id))];

        while (pools > 0 && shore.Count > 0 && living.Count > 0)
        {
            int pick = context.Random.Next(shore.Count);
            Cell cell = shore[pick];
            shore.RemoveAt(pick);

            if (pathfinder.Find(map, start, cell).Count == 0)
            {
                continue;
            }

            int roll = context.Random.Next(living.Sum(creature => creature.Weight));
            int at = 0;

            while (roll >= living[at].Weight)
            {
                roll -= living[at++].Weight;
            }

            map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.TidePool, Item = living[at].Id, Health = 1 };
            context.Touch(map, cell);
            living.RemoveAt(at);
            shore.RemoveAll(other => Math.Abs(other.X - cell.X) < 3 && Math.Abs(other.Y - cell.Y) < 3);
            pools--;
        }
    }

    // The reef's pools lie on its seabed by the chasms, the sea cave's on its wet floor by the rock, and an island's on its own land and beach by the sea.
    private (Ground[] Floors, Ground Wet) Shore(ISimContext context, string area)
        => area switch
        {
            "reef" => ([Ground.Seabed], Ground.Chasm),
            "seacave" => ([Ground.Brine], Ground.Cliff),
            _ when context.Catalog.Islands.FirstOrDefault(island => island.Id == area) is { } island => ([island.Land.Land, .. island.Shore is { } beach ? (Ground[])[beach] : []], Ground.Water),
            _ => ([Ground.Sand, Ground.Shingle], Ground.Water),
        };

    // The cheap questions come first: the ways through are only asked of what would otherwise do.
    private bool Strand(ISimContext context, MapState map, Cell cell, Ground[] floors, Ground wet)
        => floors.Contains(map.GroundAt(cell)) && map.ObjectAt(cell) is null && map.SoilAt(cell) is null
            && Beside(map, cell, reach, wet) && !Beside(map, cell, 1, Ground.Path) && !Beside(map, cell, 1, Ground.Bridge)
            && !map.IsBlocked(cell) && !context.State.IsWayThrough(map, cell);

    private bool Beside(MapState map, Cell middle, int far, Ground ground)
    {
        for (int y = middle.Y - far; y <= middle.Y + far; y++)
        {
            for (int x = middle.X - far; x <= middle.X + far; x++)
            {
                Cell near = new(x, y);

                if (map.Contains(near) && map.GroundAt(near) == ground)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
