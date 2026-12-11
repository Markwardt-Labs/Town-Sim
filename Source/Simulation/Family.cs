namespace Markwardt.TownSim;

/// <summary>The children of married farmers: when they arrive, where they are and playing with them.</summary>
internal interface IFamily
{
    /// <summary>Welcomes any new child and finds each one a place in the home for the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="home">The players' home.</param>
    void NewDay(ISimContext context, MapState home);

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
    private readonly string[] names = ["Alder", "Bryony", "Clover", "Dell", "Fern", "Linden", "Poppy", "Sorrel", "Teasel", "Willow", "Aster", "Birch", "Hollis", "Ivy", "Reed", "Sage"];

    /// <inheritdoc />
    public void NewDay(ISimContext context, MapState home)
    {
        WorldFacts world = context.State.World;

        foreach (ChildState child in world.Children)
        {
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

        List<Cell> floor = [.. from y in Enumerable.Range(0, home.Height)
            from x in Enumerable.Range(0, home.Width)
            let cell = new Cell(x, y)
            where Open(home, cell)
            select cell];

        foreach (ChildState child in world.Children)
        {
            Cell spot = floor.Count > 0 ? floor[context.Random.Next(floor.Count)] : home.Places["middle"];
            // Each keeps a little apart, so that their names can be read.
            floor.RemoveAll(cell => Apart(cell, spot) <= 1);
            child.X = spot.X + 0.5f;
            child.Y = spot.Y + 0.6f;
        }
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

    // The way in and the middle of the room, where a spouse stands, are left clear.
    private bool Open(MapState home, Cell cell)
        => home.GroundAt(cell) is Ground.Floor or Ground.Rug && home.ObjectAt(cell) is null && home.BuildingAt(cell) is null
            && Apart(cell, home.Places["spawn"]) > 2 && Apart(cell, home.Places["middle"]) > 1;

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
        ChildState born = new()
        {
            Id = world.NextId++,
            Name = free.Count > 0 ? free[context.Random.Next(free.Count)] : "Pip",
            Player = player.Id,
            Villager = villager,
            Born = world.Day,
            Look = context.Random.Next(2),
        };
        world.Children.Add(born);
        string other = context.Catalog.Villager(villager)!.Name;
        context.Announce($"{player.Name} and {other} have welcomed a baby, {born.Name}!");
        world.Record($"{born.Name} was born to {player.Name} and {other}.");
    }
}
