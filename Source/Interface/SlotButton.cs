namespace Markwardt.TownSim;

/// <summary>One inventory slot.</summary>
internal sealed partial class SlotButton : Button
{
    private readonly TextureRect icon = new() { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(2, 2), Size = new Vector2(16, 16) };
    private readonly TextureRect gem = new() { MouseFilter = MouseFilterEnum.Ignore, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, Position = new Vector2(1, 11), Size = new Vector2(8, 8) };
    private readonly Label count = new() { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(0, 11), Size = new Vector2(19, 9), HorizontalAlignment = HorizontalAlignment.Right };
    private string shown = "?";

    /// <summary>Makes an empty slot.</summary>
    public SlotButton()
    {
        CustomMinimumSize = new Vector2(20, 20);
        FocusMode = FocusModeEnum.None;
        ThemeTypeVariation = "Slot";
        count.LabelSettings = new LabelSettings { FontSize = 6, OutlineSize = 3, OutlineColor = Colors.Black };
        AddChild(icon);
        AddChild(gem);
        AddChild(count);
    }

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
        count.Text = stack is { Count: > 1 } ? stack.Count.ToString() : "";
        TooltipText = stack is null ? "" : catalog.Items[stack.Item].Name + (setting is null ? "" : $" ({setting.Name})");
        ThemeTypeVariation = selected ? "SlotSelected" : "Slot";
        ZIndex = selected ? 1 : 0;
    }
}
