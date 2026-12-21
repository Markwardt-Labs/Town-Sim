namespace Markwardt.TownSim;

/// <summary>Signposts that are written on, pedestals that show things off and tanks that keep what was caught.</summary>
internal interface IDisplays
{
    /// <summary>Puts what is held on an empty pedestal, or takes back what stands on it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who touched the pedestal.</param>
    /// <param name="map">The map the pedestal stands on.</param>
    /// <param name="target">Where it stands.</param>
    /// <param name="pedestal">The pedestal.</param>
    void Show(ISimContext context, PlayerState player, MapState map, Cell target, MapObject pedestal);

    /// <summary>Lets what is held into an aquarium or a terrarium with room for it, or takes out whatever was put in last.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who touched the tank.</param>
    /// <param name="map">The map the tank stands on.</param>
    /// <param name="target">Where it stands.</param>
    /// <param name="tank">The tank.</param>
    void Keep(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tank);

    /// <summary>Tells whether a tank can house an item: fish go in water and insects under glass.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="tank">The kind of tank.</param>
    /// <param name="item">The item.</param>
    /// <returns>Whether it can live there.</returns>
    bool Houses(ICatalog catalog, string tank, string item);

    /// <summary>Tells whether a stand takes an item: a trophy shelf takes trophies, a curio case finds and a fish mount fish, and a pedestal anything.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="stand">The kind of stand.</param>
    /// <param name="item">The item.</param>
    /// <returns>Whether it can be set on show there.</returns>
    bool Fits(ICatalog catalog, string stand, string item);

    /// <summary>Writes on a signpost within reach, or wipes it clean with no words.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who writes.</param>
    /// <param name="target">Where the post stands.</param>
    /// <param name="words">The words, which are cut to fit.</param>
    void Write(ISimContext context, PlayerState player, Cell target, string words);
}

/// <inheritdoc />
internal sealed class Displays : IDisplays
{
    private readonly int length = 60;
    private readonly int room = 3;

    /// <inheritdoc />
    public void Show(ISimContext context, PlayerState player, MapState map, Cell target, MapObject pedestal)
    {
        if (pedestal.Text is { } shown)
        {
            if (!player.Inventory.Add(context.Catalog.Items[shown], 1))
            {
                context.Toast(player.Id, "Your pack is full.");
                return;
            }

            pedestal.Text = null;
        }
        else if (player.Held is "snowball" or "wet_sand")
        {
            context.Toast(player.Id, "That would not last on show.");
            return;
        }
        else if (player.Held is { } held && context.Catalog.Items[held].Kind != ItemKind.Tool && !Fits(context.Catalog, pedestal.Item, held))
        {
            context.Toast(player.Id, pedestal.Item switch { "trophy_shelf" => "The shelf takes trophies.", "curio_case" => "The case takes finds.", _ => "The mount takes fish." });
            return;
        }
        else if (player.Held is { } placed && context.Catalog.Items[placed].Kind != ItemKind.Tool)
        {
            pedestal.Text = placed;
            ItemStack stack = player.Inventory[player.Selected]!;
            stack.Count--;

            if (stack.Count <= 0)
            {
                player.Inventory[player.Selected] = null;
            }
        }
        else
        {
            context.Toast(player.Id, "Hold something to set on show.");
            return;
        }

        context.Touch(map, target);
        context.Sound("pickup", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public void Keep(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tank)
    {
        // A tank set down is given its places the first time it is used, which everyone needs to see even if nothing goes in.
        if (tank.Contents is null)
        {
            tank.Contents = [.. Enumerable.Repeat<ItemStack?>(null, context.Catalog.Tanks.TryGetValue(tank.Item, out int places) ? places + 3 : room)];
            context.Touch(map, target);
        }

        List<ItemStack?> kept = tank.Contents;

        if (player.Held is { } held && Houses(context.Catalog, tank.Item, held))
        {
            int empty = kept.FindIndex(slot => slot is null);
            bool dressing = held.IsTankDecor;

            if (empty < 0 || kept.Count(slot => slot is not null && slot.Item.IsTankDecor == dressing) >= (dressing ? 3 : context.Catalog.Tanks.GetValueOrDefault(tank.Item, room)))
            {
                context.Toast(player.Id, "There is no room for another.");
                return;
            }

            kept[empty] = new ItemStack { Item = held, Count = 1 };
            ItemStack stack = player.Inventory[player.Selected]!;
            stack.Count--;

            if (stack.Count <= 0)
            {
                player.Inventory[player.Selected] = null;
            }
        }
        else
        {
            int last = kept.FindLastIndex(slot => slot is not null);

            if (last < 0)
            {
                context.Toast(player.Id, tank.Item.HoldsWater ? "Hold a fish to let it swim here." : "Hold an insect to let it live here.");
                return;
            }

            if (!player.Inventory.Add(context.Catalog.Items[kept[last]!.Item], 1))
            {
                context.Toast(player.Id, "Your pack is full.");
                return;
            }

            kept[last] = null;
        }

        context.Touch(map, target);
        context.Sound(tank.Item.HoldsWater ? "splash" : "pickup", map.Id, target.X, target.Y);
    }

    /// <inheritdoc />
    public bool Houses(ICatalog catalog, string tank, string item)
        => tank.HoldsWater
            ? item.IsTankDecor || (item != "old_boot" && catalog.Fish.Any(fish => fish.Id == item))
            : tank == "terrarium" && catalog.Critters.Any(critter => critter.Id == item);

    /// <inheritdoc />
    public bool Fits(ICatalog catalog, string stand, string item)
        => stand switch
        {
            "trophy_shelf" => catalog.Trophies.Values.Contains(item) || catalog.Bosses.Any(boss => boss.Trophy == item) || item.Contains("trophy", StringComparison.Ordinal) || item.Contains("rosette", StringComparison.Ordinal),
            "curio_case" => catalog.Items[item].Kind is ItemKind.Gem or ItemKind.Artifact or ItemKind.Painting,
            "fish_mount" => catalog.Items[item].Kind == ItemKind.Fish,
            _ => true,
        };

    /// <inheritdoc />
    public void Write(ISimContext context, PlayerState player, Cell target, string words)
    {
        MapState map = context.State.Maps[player.Map];

        if (MathF.Abs(target.X + 0.5f - player.X) > 2.5f || MathF.Abs(target.Y + 0.5f - player.Y) > 2.5f
            || map.ObjectAt(target) is not { Kind: ObjectKind.Placed, Item: "signpost" } post)
        {
            return;
        }

        // The words come from another machine: one line of plain text, short enough to hang over the post.
        string plain = new string([.. words.Where(letter => !char.IsControl(letter) && letter is not ('\u2028' or '\u2029'))]).Trim();
        int cut = Math.Min(length, plain.Length);

        // Half an emoji is not a letter.
        if (cut > 0 && char.IsHighSurrogate(plain[cut - 1]))
        {
            cut--;
        }

        post.Text = cut == 0 ? null : plain[..cut];
        context.Touch(map, target);
        context.Sound("pickup", map.Id, target.X, target.Y);
    }
}
