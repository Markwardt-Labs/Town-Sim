namespace Markwardt.TownSim;

/// <summary>One inventory slot.</summary>
internal sealed partial class SlotButton : Button
{
    private readonly TextureRect icon = new() { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(2, 2), Size = new Vector2(16, 16) };
    private readonly Label count = new() { MouseFilter = MouseFilterEnum.Ignore, Position = new Vector2(0, 11), Size = new Vector2(19, 9), HorizontalAlignment = HorizontalAlignment.Right };
    private string shown = "?";

    /// <summary>Makes an empty slot.</summary>
    public SlotButton()
    {
        CustomMinimumSize = new Vector2(20, 20);
        FocusMode = FocusModeEnum.None;
        count.LabelSettings = new LabelSettings { FontSize = 6, OutlineSize = 3, OutlineColor = Colors.Black };
        AddChild(icon);
        AddChild(count);
    }

    /// <summary>Shows what is in the slot.</summary>
    /// <param name="stack">The items, or null.</param>
    /// <param name="catalog">The content.</param>
    /// <param name="art">The sprites.</param>
    /// <param name="selected">Whether to mark the slot.</param>
    public void Show(ItemStack? stack, ICatalog catalog, IArt art, bool selected)
    {
        string now = $"{stack?.Item}:{stack?.Count}:{selected}";

        if (now == shown)
        {
            return;
        }

        shown = now;
        icon.Texture = stack is null ? null : art.Get("item_" + stack.Item);
        count.Text = stack is { Count: > 1 } ? stack.Count.ToString() : "";
        TooltipText = stack is null ? "" : catalog.Items[stack.Item].Name;
        SelfModulate = selected ? new Color(1.7f, 1.5f, 0.8f) : Colors.White;
    }
}
