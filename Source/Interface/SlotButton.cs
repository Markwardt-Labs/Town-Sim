namespace Markwardt.TownSim;

/// <summary>One inventory slot.</summary>
internal sealed partial class SlotButton : Button
{
    private readonly TextureRect icon = new() { MouseFilter = MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize };
    private readonly TextureRect gem = new() { MouseFilter = MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, Size = new Vector2(8, 8) };
    private readonly Label count = new() { MouseFilter = MouseFilterEnum.Ignore, HorizontalAlignment = HorizontalAlignment.Right };
    private string shown = "?";

    /// <summary>Makes an empty slot.</summary>
    /// <param name="compact">Whether it is the small kind of the hotbar, 16 wide and filled by its picture, rather than the 20 of the pack, chests and shops with a border around it.</param>
    public SlotButton(bool compact = false)
    {
        Side = compact ? 16 : 20;
        // Always the picture's own size: pixel art shrunk even a little drops whole rows of it.
        IconSide = 16;
        CustomMinimumSize = new Vector2(Side, Side);
        FocusMode = FocusModeEnum.None;
        ThemeTypeVariation = "Slot";
        icon.Position = new Vector2((Side - IconSide) / 2, (Side - IconSide) / 2);
        icon.Size = new Vector2(IconSide, IconSide);
        gem.Position = new Vector2(1, Side - 9);
        // Set as low as the slot allows, so that three digits leave most of the picture showing.
        count.Position = new Vector2(0, Side - 7);
        count.Size = new Vector2(Side - 1, 9);
        count.LabelSettings = new LabelSettings { OutlineSize = 2, OutlineColor = Colors.Black };
        AddChild(icon);
        AddChild(gem);
        AddChild(count);
    }

    /// <summary>Gets the width and height of the slot.</summary>
    public int Side { get; }

    /// <summary>Gets the width and height of the picture of what is held.</summary>
    public int IconSide { get; }

    /// <summary>Shows what is in the slot.</summary>
    /// <param name="stack">The items, or null.</param>
    /// <param name="catalog">The content.</param>
    /// <param name="art">The sprites.</param>
    /// <param name="selected">Whether to mark the slot.</param>
    /// <param name="setting">The gem setting in the tool, if the slot holds one that has it.</param>
    public void Show(ItemStack? stack, ICatalog catalog, IArt art, bool selected, EnchantInfo? setting = null)
    {
        string now = $"{stack?.Item}:{stack?.Count}:{selected}:{setting?.Id}";

        if (now == shown)
        {
            return;
        }

        shown = now;
        icon.Texture = stack is null ? null : art.Get("item_" + stack.Item);
        gem.Texture = setting is null ? null : art.Get("item_" + setting.Gem);
        count.LabelSettings.Font = art.Lettering(6);
        count.LabelSettings.FontSize = art.LetteringSize;
        count.Text = stack is { Count: > 1 } ? stack.Count.ToString() : "";
        TooltipText = stack is null ? "" : catalog.Describe(stack.Item) + (setting is null ? "" : $"\nSet with {setting.Name}");
        ThemeTypeVariation = selected ? "SlotSelected" : "Slot";
        ZIndex = selected ? 1 : 0;
    }
}
