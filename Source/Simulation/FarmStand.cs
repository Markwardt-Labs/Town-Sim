namespace Markwardt.TownSim;

/// <summary>The stand on the farm where neighbors drop by to buy what has been set out.</summary>
internal interface IFarmStand
{
    /// <summary>Sends a neighbor to the stand when the hour for one has come.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);

    /// <summary>Says what a neighbor pays at the stand for one of something.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <param name="fond">Whether they are fond of it.</param>
    /// <returns>The money, never more than getting the same from a shop, the caravan or the merchant would cost.</returns>
    int Offer(ISimContext context, string item, bool fond);

    /// <summary>Gets the least money that gets one of something: bought ready, or made only from what is bought.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The item.</param>
    /// <returns>The money, or null when money alone cannot get it.</returns>
    int? Cost(ISimContext context, string item);
}

/// <inheritdoc />
internal sealed class FarmStand(IMerchant merchant) : IFarmStand
{
    private readonly int opens = 10;

    private readonly int closes = 17;

    private readonly int most = 3;

    private readonly int markup = 130;

    private readonly int favorite = 150;

    private readonly ItemKind[] goods = [ItemKind.Produce, ItemKind.Artisan, ItemKind.AnimalGood, ItemKind.Food, ItemKind.Forage, ItemKind.Fish];

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int hour = (int)context.State.Minutes / 60;

        // One neighbor an hour at most, and nobody ventures out to shop in a storm.
        if (hour < opens || hour > closes || hour <= world.StandHour)
        {
            return;
        }

        world.StandHour = hour;

        if (world.Weather == Weather.Storm)
        {
            return;
        }

        MapState farm = context.State.Maps["settlement"];
        List<(int Index, MapObject Stand, int Slot)> set = [.. farm.Objects
            .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "farm_stand", Contents: not null })
            .OrderBy(pair => pair.Key)
            .SelectMany(pair => Enumerable.Range(0, pair.Value.Contents!.Count)
                .Where(slot => pair.Value.Contents[slot] is { } stack && context.Catalog.Items[stack.Item] is { Price: > 0 } info && goods.Contains(info.Kind))
                .Select(slot => (pair.Key, pair.Value, slot)))];
        List<VillagerState> idle = [.. context.State.Villagers.Values.Where(villager => villager.Arrived && !world.StandBuyers.Contains(villager.Id) && !context.State.Supper.Holds(villager.Id))];

        // Each neighbor shops once a day, however many stands there are.
        if (set.Count == 0 || idle.Count == 0)
        {
            return;
        }

        VillagerState buyer = idle[context.Random.Next(idle.Count)];
        VillagerInfo taste = context.Catalog.Villager(buyer.Id)!;
        world.StandBuyers.Add(buyer.Id);
        List<(int Index, MapObject Stand, int Slot)> wanted = [.. set.Where(place => Likes(taste, place.Stand.Contents![place.Slot]!.Item))];

        if (wanted.Count == 0)
        {
            wanted = [.. set.Where(place => !taste.Disliked.Contains(place.Stand.Contents![place.Slot]!.Item))];
        }

        if (wanted.Count == 0)
        {
            return;
        }

        (int index, MapObject stand, int chosen) = wanted[context.Random.Next(wanted.Count)];
        ItemStack bought = stand.Contents![chosen]!;
        ItemInfo item = context.Catalog.Items[bought.Item];
        bool fond = Likes(taste, bought.Item);
        int count = Math.Min(most, bought.Count);
        int total = Offer(context, bought.Item, fond) * count;
        Cell at = farm.CellAt(index);
        world.Money += total;
        world.Count("sold", count);
        world.Count("stand_sales", count);
        bought.Count -= count;

        if (bought.Count == 0)
        {
            stand.Contents[chosen] = null;
        }

        context.Touch(farm, at);
        context.Sound("coin", farm.Id, at.X, at.Y);
        context.Effect("heart", farm.Id, at.X + 0.5f, at.Y - 0.5f);
        context.Toast(null, $"{taste.Name} bought {count} {item.Name} from the farm stand for {total}g.");

        if (!fond)
        {
            return;
        }

        // Finding something they are fond of on the stand is remembered kindly by them.
        foreach (PlayerState player in context.Active)
        {
            Relationship bond = player.Relationship(buyer.Id);
            bond.Points = Math.Min(2500, bond.Points + 5);
        }

        if (buyer.Following is null)
        {
            buyer.Bubble = $"{item.Name} at the stand today. Lovely!";
            buyer.BubbleSeconds = 5;
        }
    }

    /// <inheritdoc />
    public int Offer(ISimContext context, string item, bool fond)
    {
        int asking = context.State.World.SaleOf(context.Catalog.Items[item].Price) * (fond ? favorite : markup) / 100;

        // Without this, what is bought across the square, or made only from what is, could be sold back for more.
        return Math.Min(asking, Cost(context, item) ?? asking);
    }

    /// <inheritdoc />
    public int? Cost(ISimContext context, string item)
    {
        // What comes up in a crab pot is caught, not made out of the bait.
        IEnumerable<int?> processed = context.Catalog.Machines
            .Where(recipe => recipe.Output == item && recipe.Input is not null && recipe.Machine != "crab_pot")
            .Select(recipe => Asked(context, recipe.Input!) * recipe.InputCount);
        IEnumerable<int?> cooked = context.Catalog.Recipes
            .Where(recipe => recipe.Output == item && recipe.Ingredients.Keys.All(part => Asked(context, part) is not null))
            .Select(recipe => (int?)(recipe.Ingredients.Sum(part => Asked(context, part.Key)!.Value * part.Value) / recipe.Count));
        return processed.Concat(cooked).Append(Asked(context, item)).Min();
    }

    private int? Asked(ISimContext context, string item)
        => context.Catalog.Villagers.SelectMany(villager => villager.Stock)
            .Concat(context.Catalog.Caravan)
            .Where(ware => ware.Item == item)
            .Select(ware => (int?)(ware.Price / ware.Count))
            .Append(merchant.PriceOf(item))
            .Min();

    private bool Likes(VillagerInfo taste, string item)
        => taste.Loved.Contains(item) || taste.Liked.Contains(item);
}
