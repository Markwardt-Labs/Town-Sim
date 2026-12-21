namespace Markwardt.TownSim;

/// <summary>The travelling merchant, who sets up a cart on the plaza two days a week.</summary>
internal interface IMerchant
{
    /// <summary>Packs up yesterday's cart and, on a market day, sets out a new one.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Has the visitor of the day arrive or leave as the part of the day they keep changes.</summary>
    /// <param name="context">The game.</param>
    void NextPhase(ISimContext context);

    /// <summary>Tells whether the merchant calls on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>Whether the cart is due.</returns>
    bool Calls(int day);

    /// <summary>Gets what the cart asks for a thing, on whichever day it carries it.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The price, or null when it never stocks it.</returns>
    int? PriceOf(string item);
}

/// <inheritdoc />
internal sealed class Merchant(IPastimes pastimes) : IMerchant
{
    private readonly (string Item, int Price)[] goods =
    [
        ("geode", 130), ("topaz_ring", 600), ("amethyst_ring", 600), ("emerald_ring", 900), ("diamond_ring", 2400),
        ("sunflower_seeds", 140), ("strawberry_seeds", 130), ("pumpkin_seeds", 130), ("melon_seeds", 120), ("grape_seeds", 120),
        ("cherry_sapling", 700), ("orange_sapling", 800), ("gnome", 220), ("lamp_post", 320), ("bird_bath", 150), ("flower_bed", 70),
        ("maple_syrup", 260), ("honey", 190), ("lobster_dinner", 450), ("pumpkin_pie", 700), ("vigor_tonic", 130),
        ("iron_bar", 230), ("gold_bar", 480), ("ancient_coin", 200), ("fossil", 450), ("rune_tablet", 750), ("top_hat", 3000), ("bandana", 400), ("beret", 600),
    ];

    private readonly Cell[] pitches = [new(27, 18), new(23, 19), new(34, 18)];

    /// <inheritdoc />
    public bool Calls(int day)
        => day % 7 is 5 or 6;

    /// <inheritdoc />
    public int? PriceOf(string item)
        => goods.Where(good => good.Item == item).Select(good => (int?)good.Price).FirstOrDefault();

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;
        MapState farm = context.State.MapOf("settlement")!;

        if (farm.Buildings.RemoveAll(building => building.Id is "merchant" or "visitor") > 0)
        {
            context.Touch(farm);
        }

        world.Wares.Clear();
        VisitorInfo? visitor = Calls(world.Day) ? null : context.Catalog.Visitor(world.Day);

        if ((!Calls(world.Day) && visitor is null) || !context.State.Villagers.Values.Any(villager => villager.Arrived) || (visitor is not null && !visitor.Phases.Contains(context.State.Phase)))
        {
            return;
        }

        Set(context, visitor);
    }

    /// <inheritdoc />
    public void NextPhase(ISimContext context)
    {
        WorldFacts world = context.State.World;
        MapState farm = context.State.MapOf("settlement")!;

        if (Calls(world.Day) || context.Catalog.Visitor(world.Day) is not { } visitor)
        {
            return;
        }

        bool here = farm.Buildings.Any(building => building.Id == "visitor");

        if (here && !visitor.Phases.Contains(context.State.Phase))
        {
            farm.Buildings.RemoveAll(building => building.Id == "visitor");
            world.Wares.Clear();
            context.Touch(farm);
            context.Toast(null, $"{visitor.Name} has packed up the cart.");
        }
        else if (!here && visitor.Phases.Contains(context.State.Phase) && context.State.Villagers.Values.Any(villager => villager.Arrived))
        {
            Set(context, visitor);
        }
    }

    private void Set(ISimContext context, VisitorInfo? visitor)
    {
        WorldFacts world = context.State.World;
        MapState farm = context.State.MapOf("settlement")!;

        // The cart goes where there is room, and nothing of anyone's is moved to make it.
        Cell? pitch = pitches.Select(corner => (Cell?)farm.At("settlement", corner.X, corner.Y)).FirstOrDefault(corner => Clear(farm, corner!.Value));

        if (pitch is not { } at)
        {
            return;
        }

        // Snowmen make way for the cart, their hats left in front of it where they can be reached.
        foreach (Cell cell in Footprint(at))
        {
            if (farm.ObjectAt(cell) is { Kind: ObjectKind.Figure } figure)
            {
                if (figure.Text is { } worn)
                {
                    context.Drop(worn, 1, farm.Id, cell.X + 0.5f, at.Y + 2.5f);
                    figure.Text = null;
                }

                pastimes.Topple(context, farm, cell);
            }
        }

        farm.Buildings.Add(new BuildingState { Id = visitor is null ? "merchant" : "visitor", Sprite = visitor is null ? "merchant_cart" : "visitor_" + visitor.Id, X = at.X, Y = at.Y, Width = 3, Height = 2 });
        context.Touch(farm);

        if (visitor is not null)
        {
            world.Wares.AddRange(visitor.Stock.Select(stock => new ShopItem { Item = stock.Item, Price = stock.Price }));
            context.Toast(null, $"{visitor.Name} has set up a cart on the plaza.");
            return;
        }

        List<(string Item, int Price)> left = [.. goods];

        foreach (KeyValuePair<string, int> ware in world.Totals.Where(pair => pair.Key.StartsWith("tev_ware_", StringComparison.Ordinal) && context.Catalog.Items.ContainsKey(pair.Key["tev_ware_".Length..])).ToList())
        {
            world.Wares.Add(new ShopItem { Item = ware.Key["tev_ware_".Length..], Price = ware.Value });
        }

        for (int count = 0; count < 6 + context.Catalog.ExtraWares(world) && left.Count > 0; count++)
        {
            int index = context.Random.Next(left.Count);
            world.Wares.Add(new ShopItem { Item = left[index].Item, Price = left[index].Price });
            left.RemoveAt(index);
        }

        context.Toast(null, "The traveling merchant has set up on the plaza.");
    }

    // The cart and the step in front of it must be free.
    private bool Clear(MapState farm, Cell corner)
        => Footprint(corner)
            .All(cell => farm.ObjectAt(cell) is null or { Kind: ObjectKind.Figure } && farm.SoilAt(cell) is null && farm.BuildingAt(cell) is null && farm.GroundAt(cell) != Ground.Water);

    private IEnumerable<Cell> Footprint(Cell corner)
        => from y in Enumerable.Range(corner.Y, 3) from x in Enumerable.Range(corner.X, 3) select new Cell(x, y);
}
