namespace Markwardt.TownSim;

/// <summary>Builds the game's widgets in one style.</summary>
internal interface IUiKit
{
    /// <summary>Gets the theme every screen uses.</summary>
    Theme Theme { get; }

    /// <summary>Makes a line of text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="size">The font size.</param>
    /// <param name="color">The color, or the usual one.</param>
    /// <returns>The label.</returns>
    Label Text(string text, int size = 8, Color? color = null);

    /// <summary>Makes a button.</summary>
    /// <param name="text">Its words.</param>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button Button(string text, Action pressed);

    /// <summary>Makes a framed box.</summary>
    /// <returns>The box.</returns>
    PanelContainer Panel();

    /// <summary>Makes a column.</summary>
    /// <param name="gap">The space between its rows.</param>
    /// <returns>The column.</returns>
    VBoxContainer Column(int gap = 2);

    /// <summary>Makes a row.</summary>
    /// <param name="gap">The space between its items.</param>
    /// <returns>The row.</returns>
    HBoxContainer Row(int gap = 3);

    /// <summary>Makes a picture at its own size.</summary>
    /// <param name="texture">The picture.</param>
    /// <param name="size">The size to show it at.</param>
    /// <returns>The control.</returns>
    TextureRect Picture(Texture2D texture, Vector2 size);

    /// <summary>Gets which button under a control has the focus.</summary>
    /// <param name="root">The control.</param>
    /// <returns>Its place among the buttons, or -1.</returns>
    int Focused(Control root);

    /// <summary>Lets the buttons under a control be walked with a gamepad, or keeps them out of the way of the keys.</summary>
    /// <param name="root">The control.</param>
    /// <param name="pad">Whether a gamepad is in use.</param>
    /// <param name="index">The button to focus when none under the control has the focus.</param>
    void Navigate(Control root, bool pad, int index = 0);
}

/// <inheritdoc />
internal sealed class UiKit : IUiKit
{
    private Theme? theme;

    /// <inheritdoc />
    public Theme Theme => theme ??= Build();

    /// <inheritdoc />
    public Label Text(string text, int size = 8, Color? color = null)
    {
        Label label = new() { Text = text };
        label.AddThemeFontSizeOverride("font_size", size);

        if (color is { } tint)
        {
            label.AddThemeColorOverride("font_color", tint);
        }

        return label;
    }

    /// <inheritdoc />
    public Button Button(string text, Action pressed)
    {
        // Menus are used with the mouse; keeping buttons out of focus leaves the keys to the game.
        Button button = new() { Text = text, FocusMode = Control.FocusModeEnum.None };
        button.Pressed += pressed;
        return button;
    }

    /// <inheritdoc />
    public PanelContainer Panel()
        => new() { Theme = Theme };

    /// <inheritdoc />
    public VBoxContainer Column(int gap = 2)
    {
        VBoxContainer column = new();
        column.AddThemeConstantOverride("separation", gap);
        return column;
    }

    /// <inheritdoc />
    public HBoxContainer Row(int gap = 3)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", gap);
        return row;
    }

    /// <inheritdoc />
    public TextureRect Picture(Texture2D texture, Vector2 size)
        => new() { Texture = texture, CustomMinimumSize = size, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, MouseFilter = Control.MouseFilterEnum.Ignore };

    /// <inheritdoc />
    public int Focused(Control root)
        => Buttons(root).FindIndex(button => button.HasFocus());

    /// <inheritdoc />
    public void Navigate(Control root, bool pad, int index = 0)
    {
        List<BaseButton> buttons = Buttons(root);

        foreach (BaseButton button in buttons)
        {
            button.FocusMode = pad ? Control.FocusModeEnum.All : Control.FocusModeEnum.None;
        }

        if (pad && buttons.Count > 0 && !buttons.Any(button => button.HasFocus()))
        {
            buttons[Math.Clamp(index, 0, buttons.Count - 1)].GrabFocus();
        }
    }

    private List<BaseButton> Buttons(Control root)
        => [.. root.FindChildren("*", nameof(BaseButton), true, false).OfType<BaseButton>().Where(button => !button.IsQueuedForDeletion())];

    private Theme Build()
    {
        Theme built = new() { DefaultFontSize = 8 };
        built.SetStylebox("panel", "PanelContainer", Box(new Color(0.24f, 0.16f, 0.12f, 0.95f), new Color(0.72f, 0.52f, 0.28f), 2, 6));
        built.SetStylebox("normal", "Button", Box(new Color(0.45f, 0.3f, 0.2f), new Color(0.72f, 0.52f, 0.28f), 1, 3));
        built.SetStylebox("hover", "Button", Box(new Color(0.58f, 0.39f, 0.24f), new Color(1, 0.85f, 0.5f), 1, 3));
        built.SetStylebox("pressed", "Button", Box(new Color(0.32f, 0.21f, 0.15f), new Color(1, 0.85f, 0.5f), 1, 3));
        built.SetStylebox("focus", "Button", Box(Colors.Transparent, new Color(1, 1, 1), 2, 3));
        built.SetStylebox("disabled", "Button", Box(new Color(0.3f, 0.25f, 0.22f), new Color(0.45f, 0.4f, 0.35f), 1, 3));
        built.SetStylebox("normal", "LineEdit", Box(new Color(0.12f, 0.08f, 0.07f), new Color(0.72f, 0.52f, 0.28f), 1, 3));
        built.SetColor("font_color", "Label", new Color(1, 0.95f, 0.84f));
        built.SetColor("font_color", "Button", new Color(1, 0.95f, 0.84f));
        return built;
    }

    private StyleBoxFlat Box(Color fill, Color edge, int border, int margin)
    {
        StyleBoxFlat box = new() { BgColor = fill, BorderColor = edge };
        box.SetBorderWidthAll(border);
        box.SetCornerRadiusAll(2);
        box.SetContentMarginAll(margin);
        return box;
    }
}
