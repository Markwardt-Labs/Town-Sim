namespace Markwardt.TownSim;

/// <summary>Crafting, buying, selling and upgrading tools.</summary>
internal interface IEconomy
{
    /// <summary>Makes an item from its recipe.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="item">What to make.</param>
    /// <param name="times">How many batches to make, as far as the ingredients go.</param>
    void Craft(ISimContext context, PlayerState player, string item, int times = 1);

    /// <summary>Buys from a villager.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The seller.</param>
    /// <param name="item">What to buy.</param>
    void Buy(ISimContext context, PlayerState player, string villager, string item);

    /// <summary>Sells from an inventory slot.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="slot">The slot.</param>
    /// <param name="count">How many.</param>
    void Sell(ISimContext context, PlayerState player, int slot, int count);

    /// <summary>Upgrades a tool, which needs the blacksmith.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="slot">The tool's slot.</param>
    void Upgrade(ISimContext context, PlayerState player, int slot);

    /// <summary>Has the blacksmith set gems into one of the farmer's kinds of tool, in place of any there.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="enchant">The setting.</param>
    void Enchant(ISimContext context, PlayerState player, string enchant);

    /// <summary>Has the blacksmith take the setting out of one of the farmer's kinds of tool and set a different one in its place, for materials.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="tool">The kind of tool.</param>
    void Reforge(ISimContext context, PlayerState player, string tool);

    /// <summary>Cooks the best meal the pack and the station nearby allow, for the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The cook.</param>
    void Prep(ISimContext context, PlayerState player);

    /// <summary>Gets what the next upgrade of a tool costs.</summary>
    /// <param name="item">The tool.</param>
    /// <returns>The result, bars and money, or null when it cannot be improved.</returns>
    (string Result, string Bar, int Gold)? UpgradeOf(string item);

    /// <summary>Gets what the settlement pays for an item.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who would be selling, whose perks count.</param>
    /// <param name="item">The item.</param>
    /// <returns>The price of one.</returns>
    int ValueOf(ISimContext context, PlayerState player, string item);
}

/// <inheritdoc />
internal sealed class Economy(ISkills skills) : IEconomy
{
    /// <inheritdoc />
    public void Craft(ISimContext context, PlayerState player, string item, int times = 1)
    {
        RecipeInfo? recipe = context.Catalog.Recipes.FirstOrDefault(known => known.Output == item);

        if (recipe is null || !recipe.Taught(context.State) || !recipe.KnownBy(context.State) || recipe.Renown > context.State.World.Total("supper_renown"))
        {
            return;
        }

        if (player.Level(SkillKind.Cooking) < recipe.Cooking)
        {
            context.Refuse(player, $"That asks for cooking level {recipe.Cooking}.");
            return;
        }

        MapState map = context.State.Maps[player.Map];

        string station = context.Catalog.StationOf(recipe);

        if (!Near(map, player, found => found.Item == station || (station == "campfire" && found.Item == "fireplace") || (station == "workbench" && found.Item == "joiner_bench")))
        {
            context.Refuse(player, station switch { "furnace" => "Stand by a furnace to smelt.", "campfire" => "Stand by a campfire or fireplace to cook.", "stove" => "Stand by a stove to cook.", "oven" => "Stand by an oven to cook.", _ => "Stand by a workbench to make that." });
            return;
        }

        ItemInfo wanted = context.Catalog.Items[item];

        // What takes a slot of its own cannot be thrown away or sold, so it is made one at a time and a tool only once.
        if (wanted.Kind == ItemKind.Tool && player.Inventory.CarriesTool(item))
        {
            context.Refuse(player, "You already carry one.");
            return;
        }

        times = wanted.Stacks ? times : 1;

        if (!player.Inventory.Covers(recipe.Ingredients))
        {
            context.Refuse(player, "You cannot make that yet.");
            return;
        }

        if (!player.Inventory.HasRoomAfter(recipe.Ingredients, context.Catalog.Items[item]))
        {
            context.Refuse(player, "Your pack is full.");
            return;
        }

        int made = 0;
        int served = 0;
        bool cooked = context.Catalog.Items[item].Kind == ItemKind.Food;

        while (made < times && player.Inventory.Covers(recipe.Ingredients) && player.Inventory.HasRoomAfter(recipe.Ingredients, context.Catalog.Items[item]))
        {
            // A thrifty cook now and then manages without using anything up, but not when it is the using up that makes room.
            if (!(cooked && ((player.Perks.Contains("thrifty") && context.Random.Next(5) == 0) || context.Chance(player, GearEffect.FreeCook)) && player.Inventory.HasRoom(context.Catalog.Items[item])))
            {
                player.Inventory.Pay(recipe.Ingredients);
            }

            // The steam foundry gets one bar more from the same ore.
            int servings = recipe.Count + (cooked && skills.Lucky(context, player, SkillKind.Cooking, 3) ? 1 : 0)
                + (item.EndsWith("_bar", StringComparison.Ordinal) && context.State.World.Works.Contains("foundry") ? 1 : 0)
                + (item.EndsWith("_bar", StringComparison.Ordinal) && player.Perks.Contains("smelter") && context.Random.Next(5) == 0 ? 1 : 0)
                + (cooked && player.Perks.Contains("bigpot") && context.Random.Next(5) == 0 ? 1 : 0)
                + (cooked && context.Chance(player, GearEffect.ExtraServing) ? 1 : 0);
            player.Inventory.Add(context.Catalog.Items[item], servings);
            served += servings;
            made++;
        }

        context.State.World.Count("crafted_" + item, made);

        if (cooked)
        {
            // A finer dish teaches more than a loaf does.
            skills.Practice(context, player, SkillKind.Cooking, made * (8 + (context.Catalog.Items[item].Price / 40)));
            context.Deed(player, "meal");
            context.State.World.Count("meals", served);

            if (station is "stove" or "oven")
            {
                context.State.World.Count(station + "_meals", served);
            }
            context.Cooked(player, item);
        }

        context.Sound("craft", player.Map, player.X, player.Y);

        if (item.EndsWith("_bar", StringComparison.Ordinal))
        {
            context.State.World.Count("bars", served);
        }
    }

    /// <inheritdoc />
    public void Buy(ISimContext context, PlayerState player, string villager, string item)
    {
        if (villager == "merchant")
        {
            Bargain(context, player, item);
            return;
        }

        if (Shelves(context, villager) is not { } shelves)
        {
            return;
        }

        ShopItem? stock = shelves.FirstOrDefault(offer => offer.Item == item && offer.Tier <= (context.State.Villagers.TryGetValue(villager, out VillagerState? keeper) ? keeper.HomeTier + 1 : 4));

        if (stock is null)
        {
            return;
        }

        // Tools cannot be thrown away or sold, so a second one would only ever be in the way.
        if (context.Catalog.Items[item].Kind == ItemKind.Tool && player.Inventory.CarriesTool(item))
        {
            context.Refuse(player, "You already carry one.");
            return;
        }

        if (context.State.World.Money < stock.Price || !player.Inventory.HasRoom(context.Catalog.Items[item]))
        {
            context.Refuse(player, context.State.World.Money < stock.Price ? "Not enough gold." : "Your pack is full.");
            return;
        }

        context.State.World.Money -= stock.Price;
        player.Inventory.Add(context.Catalog.Items[item], stock.Count);
        context.Sound("coin", player.Map, player.X, player.Y);
    }

    // The stall in the dunes is the caravan master's, and stands only once she lives here.
    private IReadOnlyList<ShopItem>? Shelves(ISimContext context, string seller)
    {
        if (seller == "caravan")
        {
            return context.State.Villagers.GetValueOrDefault("samira")?.Arrived == true ? context.Catalog.Caravan : null;
        }

        if (seller == "hermit")
        {
            return context.Catalog.HermitWares;
        }

        if (context.Catalog.CivicOf(seller) is { Service: "shop" } && context.State.World.Projects.Contains(seller))
        {
            return context.Catalog.CivicShelves(context.State.World, seller);
        }

        if (context.Catalog.Stalls.TryGetValue(seller, out IReadOnlyList<ShopItem>? stall))
        {
            return stall;
        }

        if (seller == "sea_merchant")
        {
            return context.State.Maps.ContainsKey("sea") ? context.Catalog.SeaWares : null;
        }

        return context.Catalog.Villager(seller) is { } info && context.State.Villagers[seller].Arrived ? context.Catalog.Wares(context.State, info) : null;
    }

    // The merchant carries one of each thing, so what one farmer buys is gone for the others.
    private void Bargain(ISimContext context, PlayerState player, string item)
    {
        if (context.State.World.Wares.FirstOrDefault(offer => offer.Item == item) is not { } ware)
        {
            return;
        }

        if (context.State.World.Money < ware.Price || !player.Inventory.HasRoom(context.Catalog.Items[item]))
        {
            context.Refuse(player, context.State.World.Money < ware.Price ? "Not enough gold." : "Your pack is full.");
            return;
        }

        context.State.World.Money -= ware.Price;
        context.State.World.Wares.Remove(ware);
        player.Inventory.Add(context.Catalog.Items[item]);
        context.Sound("coin", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Sell(ISimContext context, PlayerState player, int slot, int count)
    {
        if (slot < 0 || slot >= player.Inventory.Count || player.Inventory[slot] is not { } stack || ValueOf(context, player, stack.Item) <= 0)
        {
            return;
        }

        int sold = Math.Clamp(count, 1, stack.Count);
        int earned = ValueOf(context, player, stack.Item) * sold;
        context.State.World.Money += earned;
        context.State.World.Count("sold", sold);
        context.State.World.Count("takings", earned);
        stack.Count -= sold;

        if (stack.Count == 0)
        {
            player.Inventory[slot] = null;
        }

        context.Sound("coin", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Enchant(ISimContext context, PlayerState player, string enchant)
    {
        if (!context.State.Villagers["bram"].Arrived || context.Catalog.Enchants.FirstOrDefault(known => known.Id == enchant) is not { } setting)
        {
            return;
        }

        if (player.Enchanted(setting.Id))
        {
            context.Refuse(player, $"{setting.Name} is already in place.");
            return;
        }

        if (context.State.World.Money < setting.Gold || player.Inventory.CountOf(setting.Gem) < setting.Count)
        {
            context.Refuse(player, $"Bram needs {context.Catalog.Items[setting.Gem].Name.InSentence} x{setting.Count} and {setting.Gold}g.");
            return;
        }

        context.State.World.Money -= setting.Gold;
        player.Inventory.Remove(setting.Gem, setting.Count);
        player.Enchants[setting.Tool] = setting.Id;
        context.State.World.Count("enchants");
        context.Sound("craft", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"{setting.Name}: {setting.Description}");
    }

    /// <inheritdoc />
    public void Reforge(ISimContext context, PlayerState player, string tool)
    {
        if (!context.State.Villagers["bram"].Arrived || !player.Enchants.TryGetValue(tool, out string? current))
        {
            return;
        }

        List<EnchantInfo> others = [.. context.Catalog.Enchants.Where(known => known.Tool == tool && known.Id != current)];

        if (others.Count == 0)
        {
            context.Refuse(player, "Nothing else suits it.");
            return;
        }

        if (context.State.World.Money < context.Catalog.Reforging.Gold || !player.Inventory.Covers(context.Catalog.Reforging.Materials))
        {
            context.Refuse(player, $"Bram needs {string.Join(", ", context.Catalog.Reforging.Materials.Select(part => $"{context.Catalog.Items[part.Key].Name.InSentence} x{part.Value}"))} and {context.Catalog.Reforging.Gold}g.");
            return;
        }

        context.State.World.Money -= context.Catalog.Reforging.Gold;
        player.Inventory.Pay(context.Catalog.Reforging.Materials);
        EnchantInfo made = others[context.Random.Next(others.Count)];
        player.Enchants[tool] = made.Id;
        context.State.World.Count("reforged");
        context.Sound("craft", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"{made.Name}: {made.Description}");
    }

    /// <inheritdoc />
    public void Prep(ISimContext context, PlayerState player)
    {
        if (context.Catalog.PrepOf(context.State, player) is not { } meal)
        {
            context.Refuse(player, "Nothing to cook here.");
            return;
        }

        int before = context.State.World.Total("crafted_" + meal.Output);
        Craft(context, player, meal.Output);

        if (context.State.World.Total("crafted_" + meal.Output) > before)
        {
            context.State.World.Count("prepped");
        }
    }

    /// <inheritdoc />
    public void Upgrade(ISimContext context, PlayerState player, int slot)
    {
        if (!context.State.Villagers["bram"].Arrived || slot < 0 || slot >= player.Inventory.Count || player.Inventory[slot] is not { } stack || UpgradeOf(stack.Item) is not { } upgrade)
        {
            return;
        }

        string? trophy = upgrade.Result.EndsWith("_4", StringComparison.Ordinal) ? context.Catalog.Trophies[upgrade.Result[..^2]] : null;

        if (context.State.World.Money < upgrade.Gold || player.Inventory.CountOf(upgrade.Bar) < 5 || (trophy is not null && player.Inventory.CountOf(trophy) < 1))
        {
            context.Refuse(player, $"Bram needs {context.Catalog.Items[upgrade.Bar].Name.InSentence} x5{(trophy is null ? "" : $", {context.Catalog.Items[trophy].Name.InSentence}")} and {upgrade.Gold}g.");
            return;
        }

        context.State.World.Money -= upgrade.Gold;
        player.Inventory.Remove(upgrade.Bar, 5);

        if (trophy is not null)
        {
            player.Inventory.Remove(trophy, 1);
            context.State.World.Count("mythril_tools");
        }

        stack.Item = upgrade.Result;
        context.Sound("craft", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"You received the {context.Catalog.Items[upgrade.Result].Name}.");
    }

    /// <inheritdoc />
    public (string Result, string Bar, int Gold)? UpgradeOf(string item)
    {
        string[] tools = ["hoe", "watering_can", "axe", "pickaxe", "rod", "sword"];

        if (tools.Contains(item))
        {
            return (item + "_1", "copper_bar", 500);
        }

        if (item.EndsWith("_1", StringComparison.Ordinal) && tools.Contains(item[..^2]))
        {
            return (item[..^2] + "_2", "iron_bar", 2000);
        }

        if (item.EndsWith("_2", StringComparison.Ordinal) && tools.Contains(item[..^2]))
        {
            return (item[..^2] + "_3", "gold_bar", 5000);
        }

        return item.EndsWith("_3", StringComparison.Ordinal) && tools.Contains(item[..^2]) ? (item[..^2] + "_4", "mythril_bar", 15000) : null;
    }

    /// <inheritdoc />
    public int ValueOf(ISimContext context, PlayerState player, string item)
    {
        ItemInfo info = context.Catalog.Items[item];
        return info.IsAward ? 0 : context.State.World.SaleOf(info.Price) * (100 + player.Premium(info.Kind) + context.Premium(player, info) + context.State.World.CallPremium(context.Catalog, item)) / 100;
    }

    private bool Near(MapState map, PlayerState player, Func<MapObject, bool> wanted)
        => map.Objects.Any(pair => wanted(pair.Value) && Math.Abs(map.CellAt(pair.Key).X + 0.5f - player.X) <= 3.5f && Math.Abs(map.CellAt(pair.Key).Y + 0.5f - player.Y) <= 3.5f);
}
