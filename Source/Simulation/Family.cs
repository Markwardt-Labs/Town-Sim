namespace Markwardt.TownSim;

/// <summary>The children of married farmers: when they arrive, where they are and playing with them.</summary>
internal interface IFamily
{
    /// <summary>Welcomes any new child and finds each one a place in the home for the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="home">The players' home.</param>
    void NewDay(ISimContext context, MapState home);

    /// <summary>Sends the children who have left the cradle off to play somewhere else in the home, as the day moves on to its next phase.</summary>
    /// <param name="context">The game.</param>
    /// <param name="home">The players' home.</param>
    void NextPhase(ISimContext context, MapState home);

    /// <summary>Plays with a child at the tile, if one is there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    /// <returns>False when there is no child there.</returns>
    bool Play(ISimContext context, PlayerState player, Cell target);
}

/// <inheritdoc />
internal sealed class Family : IFamily
{
    private readonly string[] names = ["Alder", "Bryony", "Clover", "Dell", "Fern", "Linden", "Poppy", "Sorrel", "Tansy", "Willow", "Aster", "Birch", "Hollis", "Ivy", "Reed", "Sage"];

    /// <inheritdoc />
    public void NewDay(ISimContext context, MapState home)
    {
        WorldFacts world = context.State.World;

        // A child who had some of a parent's time yesterday is eager to help this morning.
        foreach (ChildState child in world.Children)
        {
            if (child.IsHelper(world.Day))
            {
                if (world.Day - child.Born == child.HelpingAge)
                {
                    context.Toast(null, $"{child.Name} is old enough to help out now.");
                }

                if (child.Played.Count > 0)
                {
                    Help(context, child);
                }
            }

            child.Played.Clear();
        }

        foreach (PlayerState player in context.State.Players.Values)
        {
            foreach ((string villager, Relationship bond) in player.Relationships)
            {
                if (bond.Status == RelationshipStatus.Married)
                {
                    Welcome(context, player, villager);
                }
            }
        }

        Scatter(context, home, world.Children);
    }

    /// <inheritdoc />
    public void NextPhase(ISimContext context, MapState home)
    {
        List<ChildState> playing = [.. context.State.World.Children.Where(child => !child.IsBaby(context.State.World.Day))];
        Scatter(context, home, playing, context.State.World.Children.Where(child => !playing.Contains(child)));
    }

    /// <inheritdoc />
    public bool Play(ISimContext context, PlayerState player, Cell target)
    {
        // Only the child's own tile counts, so that the bed or chest behind them is still reached, and only from beside it.
        if (player.Map != "home" || context.State.World.Children.FirstOrDefault(other => (int)other.X == target.X && (int)other.Y == target.Y
            && MathF.Abs(other.X - player.X) < 2.2f && MathF.Abs(other.Y - player.Y) < 2.2f) is not { } child)
        {
            return false;
        }

        if (!child.Played.Add(player.Id))
        {
            context.Toast(player.Id, $"{child.Name} is tired out from playing.");
            return true;
        }

        // Time with the child is time well spent in the eyes of the other parent.
        if (child.Player == player.Id)
        {
            Relationship bond = player.Relationship(child.Villager);
            bond.Points = Math.Min(2500, bond.Points + 30);
        }

        context.Toast(player.Id, child.IsBaby(context.State.World.Day) ? $"You rock {child.Name}'s cradle." : $"You play with {child.Name}.");
        context.Effect("heart", "home", child.X, child.Y - 1.2f);
        return true;
    }

    private void Help(ISimContext context, ChildState child)
    {
        List<ChoreInfo> chores = [.. context.Catalog.Chores.Where(known => known.Villager == child.Villager)];

        if (!context.State.Players.TryGetValue(child.Player, out PlayerState? parent) || chores.Count == 0)
        {
            return;
        }

        ChoreInfo chore = chores[child.Helped % chores.Count];
        child.Helped++;

        if (context.Random.Next(100) >= chore.Chance)
        {
            return;
        }

        context.State.World.Count("chores");

        switch (chore.Kind)
        {
            case ChoreKind.Water:
                Water(context, child, chore);
                break;
            case ChoreKind.Tend:
                List<AnimalState> waiting = [.. context.State.Animals.Where(animal => !animal.Petted)];

                foreach (AnimalState animal in waiting)
                {
                    animal.Petted = true;
                    animal.Affection = Math.Min(200, animal.Affection + 10);
                }

                if (waiting.Count > 0)
                {
                    context.Toast(parent.Id, $"{child.Name} {chore.Deed}.");
                }

                break;
            default:
                if (chore.Money > 0)
                {
                    context.State.World.Money += chore.Money;
                    context.Toast(parent.Id, $"{child.Name} {chore.Deed}: {chore.Money}g.");
                    break;
                }

                string item = chore.Finds[context.Random.Next(chore.Finds.Count)];
                context.Give(parent, item, chore.Count);
                context.Toast(parent.Id, $"{child.Name} {chore.Deed}: {context.Catalog.Items[item].Name} x{chore.Count}.");
                break;
        }
    }

    private void Water(ISimContext context, ChildState child, ChoreInfo chore)
    {
        List<(MapState Map, int Index)> dry = [.. context.State.FarmSoil()
            .Where(entry => entry.Map.Soil[entry.Index].Thirsts(context.Catalog, context.State.World.Season, entry.Map.Id == "greenhouse" || context.State.World.Heated))
            .Take(chore.Count)];

        foreach ((MapState map, int index) in dry)
        {
            map.Soil[index].Watered = true;
            context.Touch(map, map.CellAt(index));
        }

        if (dry.Count > 0)
        {
            context.Toast(child.Player, $"{child.Name} {chore.Deed}.");
        }
    }

    // Each keeps a little apart, so that their names can be read, and clear of those who stay where they are.
    private void Scatter(ISimContext context, MapState home, IEnumerable<ChildState> children, IEnumerable<ChildState>? staying = null)
    {
        List<Cell> floor = [.. from y in Enumerable.Range(0, home.Height)
            from x in Enumerable.Range(0, home.Width)
            let cell = new Cell(x, y)
            where Open(home, cell) && !Crowding(context, home, cell) && (staying ?? []).All(child => Apart(cell, new Cell((int)child.X, (int)child.Y)) > 1)
            select cell];

        foreach (ChildState child in children)
        {
            Cell spot = floor.Count > 0 ? floor[context.Random.Next(floor.Count)] : home.Places["middle"];
            floor.RemoveAll(cell => Apart(cell, spot) <= 1);
            child.X = spot.X + 0.5f;
            child.Y = spot.Y + 0.6f;
        }
    }

    // The way in and the middle of the room, where a spouse stands, are left clear.
    private bool Open(MapState home, Cell cell)
        => home.GroundAt(cell) is Ground.Floor or Ground.Rug && !home.IsBlocked(cell) && home.ObjectAt(cell) is null
            && Apart(cell, home.Places["spawn"]) > 2 && Apart(cell, home.Places["middle"]) > 1;

    // A grown-up is reached from the tile above and below as well, so a child there could not be picked out.
    private bool Crowding(ISimContext context, MapState home, Cell cell)
        => context.State.Villagers.Values.Any(villager => villager.Arrived && villager.Map == home.Id && (int)villager.X == cell.X && Math.Abs((int)villager.Y - cell.Y) <= 1);

    private int Apart(Cell first, Cell second)
        => Math.Max(Math.Abs(first.X - second.X), Math.Abs(first.Y - second.Y));

    // A couple with a roomy house and a settled marriage may find their family growing overnight.
    private void Welcome(ISimContext context, PlayerState player, string villager)
    {
        WorldFacts world = context.State.World;
        string wed = $"wed_{player.Id}_{villager}";

        // Marriages made before the day was noted count from now.
        if (world.Total(wed) == 0)
        {
            world.Count(wed, world.Day);
        }

        List<ChildState> theirs = [.. world.Children.Where(child => child.Player == player.Id && child.Villager == villager)];

        if (world.HomeTier < 2 || world.Day - world.Total(wed) < 7 || theirs.Count >= 2 || theirs.Any(child => world.Day - child.Born < 28) || context.Random.Next(5) != 0)
        {
            return;
        }

        List<string> free = [.. names.Where(name => world.Children.All(child => child.Name != name))];
        int id = world.NextId++;
        int look = context.Random.Next(2);
        ChildState born = new()
        {
            Id = id,
            Name = free.Count > 0 ? free[context.Random.Next(free.Count)] : "Pip",
            Player = player.Id,
            Villager = villager,
            Born = world.Day,
            Look = look,
            Appearance = Appearances.Child(look == 1, player.Attires.Warm, context.Catalog.Villager(villager)?.Look, id),
        };
        world.Children.Add(born);
        string other = context.Catalog.Villager(villager)!.Name;
        context.Announce($"{player.Name} and {other} have welcomed a baby, {born.Name}!");
        world.Record($"{born.Name} was born to {player.Name} and {other}.");
    }
}
