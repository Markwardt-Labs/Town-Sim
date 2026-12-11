namespace Markwardt.TownSim;

/// <summary>Signposts that are written on and pedestals that show things off.</summary>
internal interface IDisplays
{
    /// <summary>Puts what is held on an empty pedestal, or takes back what stands on it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who touched the pedestal.</param>
    /// <param name="map">The map the pedestal stands on.</param>
    /// <param name="target">Where it stands.</param>
    /// <param name="pedestal">The pedestal.</param>
    void Show(ISimContext context, PlayerState player, MapState map, Cell target, MapObject pedestal);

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
        else if (player.Held is { } held && context.Catalog.Items[held].Kind != ItemKind.Tool)
        {
            pedestal.Text = held;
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
