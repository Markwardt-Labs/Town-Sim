namespace Markwardt.TownSim;

/// <summary>Builds the game's widgets in one style.</summary>
internal interface IUiKit
{
    /// <summary>Gets the theme every screen uses.</summary>
    Theme Theme { get; }

    /// <summary>Gets the color of headings on a panel's dark blue.</summary>
    Color Heading { get; }

    /// <summary>Gets the color of good news on a panel's dark blue.</summary>
    Color Good { get; }

    /// <summary>Gets the color of bad news on a panel's dark blue.</summary>
    Color Bad { get; }

    /// <summary>Gets the color of text on a panel or a plank, or over the world.</summary>
    Color Light { get; }

    /// <summary>Gets the color of gold coins in a purse.</summary>
    Color Gold { get; }

    /// <summary>Sets a control's words in the pixel font of a size.</summary>
    /// <param name="control">The control.</param>
    /// <param name="size">How large the text is meant to be.</param>
    void Letter(Control control, int size);

    /// <summary>Makes a line of text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="size">How large the text is meant to be.</param>
    /// <param name="color">The color, or the usual one.</param>
    /// <returns>The label.</returns>
    Label Text(string text, int size = 8, Color? color = null);

    /// <summary>Makes a short message on a small steel-rimmed board, for what is shown over the world for a moment.</summary>
    /// <param name="text">The message.</param>
    /// <returns>The label.</returns>
    Label Toast(string text);

    /// <summary>Makes a small keycap showing the name of a key, for the corner of something that key works.</summary>
    /// <param name="key">The key's name.</param>
    /// <returns>The keycap, which takes the mouse.</returns>
    Control KeyCap(string key);

    /// <summary>Makes a button.</summary>
    /// <param name="text">Its words.</param>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button Button(string text, Action pressed);

    /// <summary>Makes a dark blue box in a riveted frame of blue steel and iron, for menus and talk.</summary>
    /// <returns>The box.</returns>
    PanelContainer Panel();

    /// <summary>Makes a board of dark iron with a steel rim, for what stays on screen; its words want to be light.</summary>
    /// <returns>The box.</returns>
    PanelContainer Plank();

    /// <summary>Makes a small sunken box on a board, for a figure such as the purse.</summary>
    /// <returns>The box.</returns>
    PanelContainer Well();

    /// <summary>Makes a lighter strip of a panel, for a row of a list or a grid of slots.</summary>
    /// <returns>The box.</returns>
    PanelContainer Strip();

    /// <summary>Makes a small cell for a day of a month; today's is ringed in orange.</summary>
    /// <param name="today">Whether it is today.</param>
    /// <returns>The box.</returns>
    PanelContainer Day(bool today);

    /// <summary>Makes a note of paper for a cork board, with a pin through its top.</summary>
    /// <param name="body">The column under the pin, for what is written on the note.</param>
    /// <returns>The note.</returns>
    PanelContainer Pinned(out VBoxContainer body);

    /// <summary>Makes a bright flyer for a cork board, with a pin through its top, that stands out from the notes around it.</summary>
    /// <param name="body">The column under the pin, for what is written on the flyer.</param>
    /// <returns>The flyer.</returns>
    PanelContainer Flyer(out VBoxContainer body);

    /// <summary>Makes a large, ornate flyer for a cork board, with a pin through its top and roomier margins, for what matters most on the board.</summary>
    /// <param name="body">The column under the pin, for what is written on the flyer.</param>
    /// <returns>The flyer.</returns>
    PanelContainer Fancy(out VBoxContainer body);

    /// <summary>Makes a button with nothing of its own to see, to lay over a flyer so that the whole of it can be pressed or reached with a pad.</summary>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button Cover(Action pressed);

    /// <summary>Makes a boxed field of a panel, for the description of what is chosen.</summary>
    /// <returns>The box.</returns>
    PanelContainer Inset();

    /// <summary>Makes a steel tab with only the name of its page, for a row of pages; its words are shown small.</summary>
    /// <param name="text">The name of the page.</param>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button Tab(string text, Action pressed);

    /// <summary>Makes the amber bolt, set into the corner of a panel's frame, that closes the panel.</summary>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button, eleven pixels across.</returns>
    Button CloseKnob(Action pressed);

    /// <summary>Makes a button that is only a picture.</summary>
    /// <param name="icon">The name of the picture in the atlas.</param>
    /// <param name="name">What the button does, in a word, which a hover shows.</param>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button IconButton(string icon, string name, Action pressed);

    /// <summary>Makes a row of small hearts, the first ones full.</summary>
    /// <param name="filled">How many are full.</param>
    /// <param name="total">How many there are.</param>
    /// <returns>The row.</returns>
    HBoxContainer Hearts(int filled, int total = 10);

    /// <summary>Makes a price: its figure beside a gold coin.</summary>
    /// <param name="gold">The figure.</param>
    /// <param name="color">The color of the figure, or the usual one.</param>
    /// <returns>The row.</returns>
    HBoxContainer Price(int gold, Color? color = null);

    /// <summary>Makes a button for an answer in a talk: a strip like a list's row that lights up under the pointer.</summary>
    /// <param name="text">Its words.</param>
    /// <param name="pressed">What it does.</param>
    /// <returns>The button.</returns>
    Button Choice(string text, Action pressed);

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

    /// <summary>Gives the words under a node the size of text now chosen, for a choice made while they are on screen.</summary>
    /// <param name="root">The node.</param>
    void Resize(Node root);

    /// <summary>Gets which button under a control has the focus.</summary>
    /// <param name="root">The control.</param>
    /// <returns>Its place among the buttons, or -1.</returns>
    int Focused(Control root);

    /// <summary>Lets the buttons under a control be walked with a gamepad, or keeps them out of the way of the keys.</summary>
    /// <param name="root">The control.</param>
    /// <param name="pad">Whether a gamepad is in use.</param>
    /// <param name="index">The button to focus when none under the control has the focus.</param>
    void Navigate(Control root, bool pad, int index = 0);

    /// <summary>Walks an arrow key out of a text box under a control, which holds on to the arrows and would otherwise keep the focus for good.</summary>
    /// <param name="root">The control.</param>
    /// <param name="input">The arrow pressed.</param>
    /// <returns>Whether a text box had the focus and gave it up, or had nowhere to give it.</returns>
    bool StepOut(Control root, InputEvent input);
}

/// <inheritdoc />
internal sealed class UiKit(IArt art) : IUiKit
{
    private readonly Color ink = new(0.94f, 0.92f, 0.82f);
    private readonly StringName fixedSize = "fixed_size";
    private bool watching;
    private readonly Color cream = new(1, 0.95f, 0.84f);
    private Theme? theme;

    /// <inheritdoc />
    public Theme Theme => theme ??= Watched(Build());

    /// <inheritdoc />
    public Color Heading { get; } = new(0.96f, 0.76f, 0.34f);

    /// <inheritdoc />
    public Color Good => art.Access.Good;

    /// <inheritdoc />
    public Color Bad => art.Access.Bad;

    /// <inheritdoc />
    public Color Light => cream;

    /// <inheritdoc />
    public Color Gold { get; } = new(0.98f, 0.8f, 0.32f);

    /// <inheritdoc />
    public Label Text(string text, int size = 8, Color? color = null)
    {
        Label label = new() { Text = text };
        Letter(label, size);

        if (color is { } tint)
        {
            label.AddThemeColorOverride("font_color", tint);

            // A heading stands out by its weight as well as its color.
            if (tint == Heading && size >= 8)
            {
                label.AddThemeFontOverride("font", art.Emphasis);
            }
        }

        return label;
    }

    /// <inheritdoc />
    public Label Toast(string text)
    {
        Label label = Text(text, 7, Light);
        StyleBoxTexture board = Frame("ui_toast", 3, 3);
        board.ContentMarginLeft = 5;
        board.ContentMarginRight = 5;
        label.AddThemeStyleboxOverride("normal", board);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        float width = label.GetThemeFont("font").GetStringSize(text, HorizontalAlignment.Left, -1, art.TextSize).X + 14;
        label.CustomMinimumSize = new Vector2(MathF.Min(width, 260), 0);
        label.MouseFilter = Control.MouseFilterEnum.Ignore;
        return label;
    }

    /// <inheritdoc />
    public Control KeyCap(string key)
    {
        TextureRect cap = Picture(art.Get("ui_key"), new Vector2(13, 13));
        cap.MouseFilter = Control.MouseFilterEnum.Stop;
        cap.MouseDefaultCursorShape = Control.CursorShape.PointingHand;
        Label label = Text(key, 7, new Color(0.25f, 0.12f, 0.03f));
        label.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.MouseFilter = Control.MouseFilterEnum.Ignore;
        // The cap is a picture of a fixed size, so its letter keeps the plain size whatever the text is set to, or it would spill out.
        label.AddThemeFontSizeOverride("font_size", 8);
        label.SetMeta(fixedSize, true);
        cap.AddChild(label);
        return cap;
    }

    /// <inheritdoc />
    public Button Choice(string text, Action pressed)
    {
        Button button = Button(text, pressed);
        button.ThemeTypeVariation = "Choice";
        button.Alignment = HorizontalAlignment.Left;
        button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        return button;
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
    public PanelContainer Plank()
        => new() { Theme = Theme, ThemeTypeVariation = "Plank" };

    /// <inheritdoc />
    public PanelContainer Well()
        => new() { Theme = Theme, ThemeTypeVariation = "Well" };

    /// <inheritdoc />
    public PanelContainer Strip()
        => new() { Theme = Theme, ThemeTypeVariation = "Strip" };

    /// <inheritdoc />
    public PanelContainer Day(bool today)
        => new() { Theme = Theme, ThemeTypeVariation = today ? "Today" : "Strip" };

    /// <inheritdoc />
    public PanelContainer Pinned(out VBoxContainer body)
        => Paper("Note", new Vector4(4, 3, 4, 4), 2, out body);

    /// <inheritdoc />
    public PanelContainer Flyer(out VBoxContainer body)
        => Paper("Flyer", new Vector4(5, 4, 5, 5), 2, out body);

    /// <inheritdoc />
    public PanelContainer Fancy(out VBoxContainer body)
        => Paper("FlyerFancy", new Vector4(10, 6, 10, 9), 3, out body);

    /// <inheritdoc />
    public Button Cover(Action pressed)
    {
        Button cover = new() { Theme = Theme, ThemeTypeVariation = "Cover", FocusMode = Control.FocusModeEnum.All, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        cover.Pressed += pressed;
        return cover;
    }

    // The paper's own frame has no margin, so that a cover laid over it takes in the whole of the paper, edge included; the margin is the inner container's. Margins are left, top, right and bottom.
    private PanelContainer Paper(string variation, Vector4 margins, int gap, out VBoxContainer body)
    {
        PanelContainer paper = new() { Theme = Theme, ThemeTypeVariation = variation, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ShrinkBegin };
        MarginContainer inner = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        inner.AddThemeConstantOverride("margin_left", (int)margins.X);
        inner.AddThemeConstantOverride("margin_top", (int)margins.Y);
        inner.AddThemeConstantOverride("margin_right", (int)margins.Z);
        inner.AddThemeConstantOverride("margin_bottom", (int)margins.W);
        paper.AddChild(inner);
        body = Column(gap);
        inner.AddChild(body);
        body.AddChild(Pin());
        return paper;
    }

    // The pin sits high, its head standing clear of the paper's top edge.
    private Control Pin()
    {
        Control holder = new() { CustomMinimumSize = new Vector2(9, 3), SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter, MouseFilter = Control.MouseFilterEnum.Ignore };
        TextureRect head = Picture(art.Get("ui_pin_gold"), new Vector2(9, 10));
        head.Position = new Vector2(0, -7);
        holder.AddChild(head);
        return holder;
    }

    /// <inheritdoc />
    public PanelContainer Inset()
        => new() { Theme = Theme, ThemeTypeVariation = "Inset" };

    /// <inheritdoc />
    public Button Tab(string text, Action pressed)
    {
        Button tab = Button(text, pressed);
        tab.ThemeTypeVariation = "Tab";
        tab.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        Letter(tab, 6);
        return tab;
    }

    /// <inheritdoc />
    public Button CloseKnob(Action pressed)
    {
        Button knob = Button("", pressed);
        knob.ThemeTypeVariation = "Close";
        knob.TooltipText = "Close";
        knob.CustomMinimumSize = new Vector2(11, 11);
        return knob;
    }

    /// <inheritdoc />
    public Button IconButton(string icon, string name, Action pressed)
    {
        Button button = Button("", pressed);
        button.Icon = art.Get(icon);
        button.TooltipText = name;
        return button;
    }

    /// <inheritdoc />
    public HBoxContainer Hearts(int filled, int total = 10)
    {
        HBoxContainer hearts = Row(0);
        hearts.TooltipText = $"{filled}/{total} hearts";

        for (int index = 0; index < total; index++)
        {
            hearts.AddChild(Picture(art.Get(index < filled ? "heart" : "heart_empty"), new Vector2(8, 8)));
        }

        return hearts;
    }

    /// <inheritdoc />
    public HBoxContainer Price(int gold, Color? color = null)
    {
        HBoxContainer price = Row(2);
        price.AddChild(Text(gold.ToString("N0"), 7, color));
        price.AddChild(Picture(art.Get("ui_coin"), new Vector2(8, 8)));
        return price;
    }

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

        // Hidden ones as well, so that a tab or page shown later is walked, or left alone, as the rest are.
        foreach (BaseButton button in root.FindChildren("*", "", true, false).OfType<BaseButton>().Where(button => !button.IsQueuedForDeletion()))
        {
            button.FocusMode = pad ? Control.FocusModeEnum.All : Control.FocusModeEnum.None;
        }

        // A text box under the root keeps the focus too, or it could never be walked past.
        if (pad && buttons.Count > 0 && !(root.GetViewport().GuiGetFocusOwner() is { } owner && root.IsAncestorOf(owner) && !owner.IsQueuedForDeletion()))
        {
            buttons[Math.Clamp(index, 0, buttons.Count - 1)].GrabFocus();
        }
    }

    /// <inheritdoc />
    public bool StepOut(Control root, InputEvent input)
    {
        if (root.GetViewport().GuiGetFocusOwner() is not LineEdit typed || !root.IsAncestorOf(typed))
        {
            return false;
        }

        Side side = input.IsActionPressed("ui_up", true) ? Side.Top
            : input.IsActionPressed("ui_down", true) ? Side.Bottom
            : input.IsActionPressed("ui_left", true) ? Side.Left
            : Side.Right;

        // Left and right are the caret's while typing, until it reaches the end of the line that way.
        if (typed.IsEditing() && ((side == Side.Left && typed.CaretColumn > 0) || (side == Side.Right && typed.CaretColumn < typed.Text.Length)))
        {
            return false;
        }

        Navigate(root, true);
        typed.FindValidFocusNeighbor(side)?.GrabFocus();
        return true;
    }

    /// <inheritdoc />
    public void Letter(Control control, int size)
    {
        control.AddThemeFontOverride("font", art.Lettering(size));
        control.AddThemeFontSizeOverride("font_size", art.TextSize);
    }

    /// <inheritdoc />
    public void Resize(Node root)
    {
        foreach (Control control in root.FindChildren("*", nameof(Control), true, false).OfType<Control>().Append(root as Control).OfType<Control>())
        {
            if (control.HasThemeFontSizeOverride("font_size") && !control.HasMeta(fixedSize))
            {
                control.AddThemeFontSizeOverride("font_size", art.TextSize);
            }
        }
    }

    private Theme Watched(Theme built)
    {
        if (!watching)
        {
            watching = true;
            art.Access.Changed += () =>
            {
                built.DefaultFontSize = art.TextSize;
                built.SetFontSize("font_size", "TooltipLabel", art.TextSize);
            };
        }

        return built;
    }

    private List<BaseButton> Buttons(Control root)
        => [.. root.FindChildren("*", nameof(BaseButton), true, false).OfType<BaseButton>().Where(button => !button.IsQueuedForDeletion() && button.IsVisibleInTree())];

    private Theme Build()
    {
        Theme built = new() { DefaultFont = art.Lettering(8), DefaultFontSize = art.TextSize };
        built.SetConstant("line_spacing", "Label", 0);
        built.SetStylebox("panel", "PanelContainer", Frame("ui_panel", 6, 8));
        built.SetTypeVariation("Plank", "PanelContainer");
        built.SetStylebox("panel", "Plank", Frame("ui_plank", 4, 6));
        built.SetTypeVariation("Well", "PanelContainer");
        built.SetStylebox("panel", "Well", Frame("ui_well", 2, 3));
        built.SetTypeVariation("Entry", "PanelContainer");
        built.SetStylebox("panel", "Entry", Frame("ui_well", 2, 2));
        built.SetStylebox("panel", "TooltipPanel", Frame("ui_tooltip", 2, 4));
        built.SetColor("font_color", "TooltipLabel", ink);
        built.SetFontSize("font_size", "TooltipLabel", art.TextSize);

        built.SetTypeVariation("Toast", "PanelContainer");
        built.SetStylebox("panel", "Toast", Frame("ui_toast", 3, 3));
        built.SetTypeVariation("Choice", "Button");
        built.SetStylebox("normal", "Choice", Padded(Frame("ui_row", 3, 2), 6));
        built.SetStylebox("hover", "Choice", Padded(Frame("ui_row_hover", 3, 2), 6));
        built.SetStylebox("pressed", "Choice", Padded(Frame("ui_row_hover", 3, 2), 6));
        built.SetStylebox("disabled", "Choice", Padded(Frame("ui_row", 3, 2), 6));
        built.SetStylebox("focus", "Choice", Padded(Frame("ui_row_hover", 3, 2), 6));
        foreach (string name in (string[])["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color", "font_disabled_color"])
        {
            built.SetColor(name, "Choice", ink);
        }

        built.SetTypeVariation("Strip", "PanelContainer");
        built.SetStylebox("panel", "Strip", Frame("ui_row", 3, 3));
        built.SetTypeVariation("Today", "PanelContainer");
        built.SetStylebox("panel", "Today", Frame("ui_day_today", 3, 3));
        built.SetTypeVariation("Cork", "PanelContainer");
        StyleBoxTexture cork = Frame("ui_cork", 6, 5);
        cork.AxisStretchHorizontal = StyleBoxTexture.AxisStretchMode.TileFit;
        cork.AxisStretchVertical = StyleBoxTexture.AxisStretchMode.TileFit;
        built.SetStylebox("panel", "Cork", cork);
        built.SetTypeVariation("Note", "PanelContainer");
        StyleBoxTexture note = Frame("ui_note", 4, 3);
        note.SetContentMarginAll(0);
        built.SetStylebox("panel", "Note", note);
        built.SetTypeVariation("Flyer", "PanelContainer");
        StyleBoxTexture flyer = Frame("ui_flyer", 4, 4);
        flyer.SetContentMarginAll(0);
        built.SetStylebox("panel", "Flyer", flyer);
        built.SetTypeVariation("FlyerFancy", "Flyer");
        StyleBoxTexture fancy = Frame("ui_flyer", 4, 4);
        fancy.SetContentMarginAll(0);
        built.SetStylebox("panel", "FlyerFancy", fancy);
        built.SetTypeVariation("Cover", "Button");
        built.SetStylebox("normal", "Cover", new StyleBoxEmpty());
        built.SetStylebox("hover", "Cover", new StyleBoxFlat { BgColor = new Color(1, 1, 1, 0.12f) });
        built.SetStylebox("pressed", "Cover", new StyleBoxFlat { BgColor = new Color(1, 1, 1, 0.25f) });
        built.SetStylebox("disabled", "Cover", new StyleBoxEmpty());
        built.SetStylebox("focus", "Cover", Ring(new Color(1, 0.95f, 0.6f), 2, 0));
        built.SetTypeVariation("Inset", "PanelContainer");
        built.SetStylebox("panel", "Inset", Frame("ui_field", 3, 4));

        built.SetTypeVariation("Close", "Button");
        built.SetStylebox("normal", "Close", Frame("ui_close", 0, 0));
        built.SetStylebox("hover", "Close", Frame("ui_close_hover", 0, 0));
        built.SetStylebox("pressed", "Close", Frame("ui_close_pressed", 0, 0));
        built.SetStylebox("disabled", "Close", Frame("ui_close", 0, 0));
        built.SetStylebox("focus", "Close", Ring(new Color(1, 0.95f, 0.6f), 1, 0));
        built.SetTypeVariation("Tab", "Button");
        built.SetStylebox("normal", "Tab", Frame("ui_tab", 3, 2));
        built.SetStylebox("hover", "Tab", Frame("ui_tab_hover", 3, 2));
        built.SetStylebox("pressed", "Tab", Frame("ui_tab_selected", 3, 2));
        built.SetStylebox("disabled", "Tab", Frame("ui_tab", 3, 2));
        built.SetStylebox("focus", "Tab", Ring(new Color(1, 0.95f, 0.6f), 1, 2));
        built.SetConstant("h_separation", "Tab", 2);
        built.SetTypeVariation("TabSelected", "Tab");
        built.SetStylebox("normal", "TabSelected", Frame("ui_tab_selected", 3, 2));
        built.SetStylebox("hover", "TabSelected", Frame("ui_tab_selected", 3, 2));
        built.SetColor("font_color", "TabSelected", ink);
        built.SetColor("font_hover_color", "TabSelected", ink);
        built.SetColor("font_pressed_color", "TabSelected", ink);

        built.SetStylebox("normal", "Button", Padded(Frame("ui_button", 3, 3), 5));
        built.SetStylebox("hover", "Button", Padded(Frame("ui_button_hover", 3, 3), 5));
        built.SetStylebox("pressed", "Button", Padded(Frame("ui_button_pressed", 3, 3), 5));
        built.SetStylebox("disabled", "Button", Padded(Frame("ui_button_disabled", 3, 3), 5));
        built.SetStylebox("focus", "Button", Ring(new Color(1, 0.95f, 0.6f), 2, 3));
        built.SetColor("font_color", "Button", cream);
        built.SetColor("font_hover_color", "Button", Colors.White);
        built.SetColor("font_hover_pressed_color", "Button", Colors.White);
        built.SetColor("font_focus_color", "Button", cream);
        built.SetColor("font_pressed_color", "Button", new Color(0.78f, 0.9f, 0.86f));
        built.SetColor("font_disabled_color", "Button", new Color(0.82f, 0.85f, 0.8f));

        built.SetTypeVariation("Slot", "Button");
        built.SetStylebox("normal", "Slot", Frame("ui_slot", 2, 0));
        built.SetStylebox("hover", "Slot", Frame("ui_slot_hover", 2, 0));
        built.SetStylebox("pressed", "Slot", Frame("ui_slot_pressed", 2, 0));
        built.SetStylebox("disabled", "Slot", Frame("ui_slot", 2, 0));
        // A slot is small, so the mark of the focus on one takes the heading's amber and reaches past its edge.
        StyleBoxFlat cursor = Ring(Heading, 2, 0);
        cursor.SetExpandMarginAll(1);
        built.SetStylebox("focus", "Slot", cursor);
        built.SetTypeVariation("SlotSelected", "Button");

        foreach (string state in (string[])["normal", "hover", "pressed", "disabled"])
        {
            StyleBoxTexture chosen = Frame("ui_slot_selected", 3, 0);
            chosen.SetExpandMarginAll(1);
            built.SetStylebox(state, "SlotSelected", chosen);
        }

        built.SetStylebox("focus", "SlotSelected", cursor);

        // Laid over a day of the calendar and seen only when it has the focus, ringed outside the cell's own edge.
        built.SetTypeVariation("DayCell", "Button");

        foreach (string state in (string[])["normal", "hover", "pressed", "disabled"])
        {
            built.SetStylebox(state, "DayCell", new StyleBoxEmpty());
        }

        StyleBoxFlat marked = Ring(Heading, 2, 0);
        marked.SetExpandMarginAll(4);
        built.SetStylebox("focus", "DayCell", marked);

        built.SetStylebox("normal", "LineEdit", Padded(Frame("ui_field", 2, 3), 4));
        built.SetStylebox("focus", "LineEdit", Padded(Frame("ui_field", 2, 3), 4));
        built.SetStylebox("read_only", "LineEdit", Padded(Frame("ui_field", 2, 3), 4));
        built.SetColor("font_color", "LineEdit", ink);
        built.SetColor("font_selected_color", "LineEdit", ink);
        built.SetColor("font_uneditable_color", "LineEdit", new Color(0.62f, 0.68f, 0.66f));
        built.SetColor("font_placeholder_color", "LineEdit", new Color(0.62f, 0.68f, 0.66f, 0.75f));
        built.SetColor("caret_color", "LineEdit", ink);
        built.SetColor("selection_color", "LineEdit", new Color(0.24f, 0.6f, 0.55f, 0.6f));

        built.SetIcon("checked", "CheckBox", art.Get("ui_checked"));
        built.SetIcon("unchecked", "CheckBox", art.Get("ui_check"));
        built.SetIcon("checked_disabled", "CheckBox", art.Get("ui_checked"));
        built.SetIcon("unchecked_disabled", "CheckBox", art.Get("ui_check"));
        built.SetConstant("h_separation", "CheckBox", 4);
        built.SetConstant("check_v_offset", "CheckBox", 3);

        foreach (string state in (string[])["normal", "hover", "pressed", "hover_pressed", "disabled"])
        {
            StyleBoxEmpty plain = new();
            plain.SetContentMarginAll(2);
            built.SetStylebox(state, "CheckBox", plain);
        }

        built.SetStylebox("focus", "CheckBox", Ring(Heading, 1, 2));

        foreach (string name in (string[])["font_color", "font_hover_color", "font_pressed_color", "font_hover_pressed_color", "font_focus_color"])
        {
            built.SetColor(name, "CheckBox", ink);
        }

        built.SetColor("font_color", "Label", ink);

        built.SetStylebox("background", "ProgressBar", new StyleBoxEmpty());
        built.SetStylebox("fill", "ProgressBar", new StyleBoxFlat { BgColor = Colors.White });

        foreach (string bar in (string[])["VScrollBar", "HScrollBar"])
        {
            built.SetStylebox("scroll", bar, Groove(new Color(0.1f, 0.16f, 0.18f, 0.5f), new Color(0.09f, 0.14f, 0.16f)));
            built.SetStylebox("grabber", bar, Groove(new Color(0.72f, 0.54f, 0.22f), new Color(0.15f, 0.12f, 0.06f)));
            built.SetStylebox("grabber_highlight", bar, Groove(new Color(0.9f, 0.72f, 0.34f), new Color(0.15f, 0.12f, 0.06f)));
            built.SetStylebox("grabber_pressed", bar, Groove(new Color(0.5f, 0.37f, 0.15f), new Color(0.15f, 0.12f, 0.06f)));
        }

        return built;
    }

    private StyleBoxTexture Frame(string name, int margin, int content)
    {
        StyleBoxTexture box = new() { Texture = art.Sheet, RegionRect = art.Region(name) };
        box.SetTextureMarginAll(margin);
        box.SetContentMarginAll(content);
        return box;
    }

    private StyleBoxTexture Padded(StyleBoxTexture box, int sides)
    {
        box.ContentMarginLeft = sides;
        box.ContentMarginRight = sides;
        return box;
    }

    private StyleBoxFlat Ring(Color edge, int border, int margin)
    {
        StyleBoxFlat box = new() { BgColor = Colors.Transparent, BorderColor = edge };
        box.SetBorderWidthAll(border);
        box.SetContentMarginAll(margin);
        return box;
    }

    private StyleBoxFlat Groove(Color fill, Color edge)
    {
        StyleBoxFlat box = new() { BgColor = fill, BorderColor = edge };
        box.SetBorderWidthAll(1);
        box.SetContentMarginAll(3);
        return box;
    }
}
