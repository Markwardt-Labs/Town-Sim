namespace Markwardt.TownSim;

/// <summary>The controls for choosing how a character looks, beside a preview of the character standing: the choices are split over three tabs (body, hair, clothes), each with a lock that keeps it when the rest is randomized. It is used by the creator and by the wardrobe page.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="start">How the character looks now.</param>
/// <param name="confirm">The words on the button that accepts the look.</param>
/// <param name="back">What the Back button does, or null for a screen with no way back.</param>
/// <param name="called">The character's name to begin with, or null for a screen that does not ask for one.</param>
internal sealed partial class AppearanceEditor(ScreenServices services, Appearance start, string confirm, Action? back = null, string? called = null) : HBoxContainer
{
    private readonly List<Action> refreshers = [];
    private readonly List<(Button Tab, Control Page)> pages = [];
    private readonly Stack<Appearance> history = new();
    private readonly int remembered = 32;
    private CharacterPreview preview = null!;
    private Button undo = null!;
    private LineEdit? name;

    /// <summary>Gets or sets what is done with the look when it is accepted.</summary>
    public Action<Appearance>? Accepted { get; set; }

    /// <summary>Gets or sets what is told every time the look changes.</summary>
    public Action<Appearance>? Changed { get; set; }

    /// <summary>Gets the look as it is now.</summary>
    public Appearance Look { get; private set; } = Appearances.Grown(start);

    /// <summary>Gets the parts that randomizing leaves as they are.</summary>
    public AppearancePart Locked { get; private set; }

    /// <summary>Gets which tab of choices is showing, from 0.</summary>
    public int Showing { get; private set; }

    /// <summary>Gets the name typed for the character, or empty when the screen does not ask for one.</summary>
    public string Called => name?.Text.Trim() ?? "";

    /// <summary>Gets the preview, which shows the look.</summary>
    public CharacterPreview Preview => preview;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        AddThemeConstantOverride("separation", 8);
        preview = new CharacterPreview(services) { Look = Look };
        AddChild(Sidebar());

        VBoxContainer choices = ui.Column(3);
        AddChild(choices);
        HBoxContainer tabs = ui.Row(2);
        choices.AddChild(tabs);

        VBoxContainer body = Page(choices, tabs, "Body");
        Choice(body, "Body type", AppearancePart.Body, Wardrobe.Bodies, look => (int)look.Body, (look, value) => look with { Body = (BodyType)value });
        Swatches(body, "Skin", AppearancePart.Skin, Wardrobe.SkinTones, 10, look => look.Skin, (look, value) => look with { Skin = value });
        Swatches(body, "Eyes", AppearancePart.Eyes, Wardrobe.EyeColors, 8, look => look.Eyes, (look, value) => look with { Eyes = value });
        Choice(body, "Eyebrows", AppearancePart.Brows, Wardrobe.BrowShapes, look => (int)look.Brows, (look, value) => look with { Brows = (BrowShape)value });
        Swatches(body, "Brow color", AppearancePart.BrowColor, Wardrobe.HairColors, 8, look => look.BrowColor, (look, value) => look with { BrowColor = value });

        VBoxContainer hair = Page(choices, tabs, "Hair");
        Choice(hair, "Hairstyle", AppearancePart.Hair, Wardrobe.HairStyles, look => look.Hair, (look, value) => look with { Hair = value });
        Swatches(hair, "Hair color", AppearancePart.HairColor, Wardrobe.HairColors, 8, look => look.HairColor, (look, value) => look with { HairColor = value });
        Choice(hair, "Facial hair", AppearancePart.Beard, Wardrobe.Beards, look => look.Beard, (look, value) => look with { Beard = value });

        VBoxContainer clothes = Page(choices, tabs, "Clothes");
        Choice(clothes, "Top", AppearancePart.Top, Wardrobe.Tops, look => look.Top, (look, value) => look with { Top = value });
        Swatches(clothes, "Top color", AppearancePart.TopColor, Wardrobe.ClothColors, 12, look => look.TopColor, (look, value) => look with { TopColor = value });
        Choice(clothes, "Bottom", AppearancePart.Bottom, Wardrobe.Bottoms, look => look.Bottom, (look, value) => look with { Bottom = value });
        Swatches(clothes, "Bottom color", AppearancePart.BottomColor, Wardrobe.ClothColors, 12, look => look.BottomColor, (look, value) => look with { BottomColor = value });
        Choice(clothes, "Shoes", AppearancePart.Shoes, Wardrobe.Shoes, look => look.Shoes, (look, value) => look with { Shoes = value });
        Swatches(clothes, "Shoe color", AppearancePart.ShoeColor, Wardrobe.ClothColors, 12, look => look.ShoeColor, (look, value) => look with { ShoeColor = value });
        Choice(clothes, "Accessory", AppearancePart.Accessory, Wardrobe.Accessories, look => look.Accessory, (look, value) => look with { Accessory = value });

        Refresh();

        // Every tab takes the room of the fullest, so that the window keeps its size as they are turned.
        Vector2 fullest = new(pages.Max(entry => entry.Page.GetCombinedMinimumSize().X), pages.Max(entry => entry.Page.GetCombinedMinimumSize().Y));

        foreach ((_, Control page) in pages)
        {
            page.CustomMinimumSize = fullest;
        }

        Show(0);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        // Within a menu, what stands around the editor may have the focus, which is left to the menu.
        if (GetViewport().GuiGetFocusOwner() is { } owner && !IsAncestorOf(owner))
        {
            return;
        }

        // The shoulder buttons turn the tabs, as they turn a menu's pages.
        if (@event is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.LeftShoulder or JoyButton.RightShoulder } shoulder)
        {
            Turn(shoulder.ButtonIndex == JoyButton.LeftShoulder ? -1 : 1);
            GetViewport().SetInputAsHandled();
            return;
        }

        // A text box holds on to the arrows, so the way out of the name's is walked here.
        if (GetViewport().GuiGetFocusOwner() is LineEdit typed && (@event.IsActionPressed("ui_up", true) || @event.IsActionPressed("ui_down", true)))
        {
            services.Ui.Navigate(this, true);
            typed.FindValidFocusNeighbor(@event.IsActionPressed("ui_up", true) ? Side.Top : Side.Bottom)?.GrabFocus();
            GetViewport().SetInputAsHandled();
            return;
        }

        // As in the game's menus, buttons take focus only once a gamepad or the keys are used to walk them.
        if (@event is InputEventJoypadButton or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f } || (@event is InputEventKey { Pressed: true } && (@event.IsActionPressed("ui_up") || @event.IsActionPressed("ui_down") || @event.IsActionPressed("ui_left") || @event.IsActionPressed("ui_right") || @event.IsActionPressed("ui_accept"))))
        {
            bool first = services.Ui.Focused(this) < 0;
            services.Ui.Navigate(this, true);

            if (!first && @event is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } && GetViewport().GuiGetFocusOwner() is BaseButton focused)
            {
                focused.EmitSignal(BaseButton.SignalName.Pressed);
                GetViewport().SetInputAsHandled();
            }
        }
        else if (@event is InputEventMouseButton)
        {
            services.Ui.Navigate(this, false);
        }
    }

    /// <summary>Changes the look, remembering the one before so that it can be undone.</summary>
    /// <param name="next">The new look; a child's look is made a grown person's.</param>
    public void Update(Appearance next)
    {
        Appearance grown = Appearances.Grown(next);

        if (grown == Look)
        {
            return;
        }

        history.Push(Look);

        // Only the last few looks are worth going back to.
        if (history.Count > remembered)
        {
            Appearance[] kept = [.. history.Take(remembered)];
            history.Clear();

            foreach (Appearance look in kept.Reverse())
            {
                history.Push(look);
            }
        }

        Become(grown);
    }

    /// <summary>Goes back to the look before the last change.</summary>
    public void Undo()
    {
        if (history.TryPop(out Appearance? before))
        {
            Become(before);
        }
    }

    /// <summary>Draws again by chance every part of the look that is not locked.</summary>
    public void Randomize()
        => Update(Appearances.Reroll(Random.Shared, Look, Locked));

    /// <summary>Locks a part so that randomizing keeps it, or unlocks it.</summary>
    /// <param name="part">The part.</param>
    public void Toggle(AppearancePart part)
    {
        Locked ^= part;
        Refresh();
    }

    /// <summary>Shows the tab beside the one showing.</summary>
    /// <param name="step">-1 for the one before, 1 for the one after.</param>
    public void Turn(int step)
        => Show((Showing + step + pages.Count) % pages.Count);

    private void Become(Appearance look)
    {
        Look = look;
        Refresh();
        Changed?.Invoke(Look);
    }

    private void Show(int index)
    {
        // The tabs are always shown, so theirs tells whether a gamepad or the keys are walking the buttons.
        bool pad = pages[index].Tab.FocusMode == FocusModeEnum.All;
        Showing = index;

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Page.Visible = i == index;
            pages[i].Tab.ThemeTypeVariation = i == index ? "TabSelected" : "Tab";
        }

        // The buttons of a tab that was hidden when the walking began could not take the focus until now, and a focus
        // that was on the tab turned away from is lost, so it goes to the tab shown.
        if (pad && IsInsideTree())
        {
            bool lost = GetViewport().GuiGetFocusOwner() is not { } owner || !IsAncestorOf(owner) || !owner.IsVisibleInTree();
            services.Ui.Navigate(this, true);

            if (lost)
            {
                pages[index].Tab.GrabFocus();
            }
        }
    }

    private VBoxContainer Page(VBoxContainer choices, HBoxContainer tabs, string title)
    {
        IUiKit ui = services.Ui;
        int index = pages.Count;
        Button tab = ui.Button(title, () => Show(index));
        tab.Name = "Tab_" + title;
        tab.ThemeTypeVariation = "Tab";
        tab.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        ui.Letter(tab, 7);
        tabs.AddChild(tab);

        VBoxContainer page = ui.Column(2);
        choices.AddChild(page);
        pages.Add((tab, page));
        return page;
    }

    private VBoxContainer Sidebar()
    {
        IUiKit ui = services.Ui;
        VBoxContainer side = ui.Column(3);
        PanelContainer window = ui.Well();
        window.AddChild(preview);
        side.AddChild(window);

        if (called is not null)
        {
            HBoxContainer who = ui.Row(2);
            side.AddChild(who);
            who.AddChild(ui.Text("Name", 7));
            name = new LineEdit { Name = "CharacterName", Text = called, MaxLength = 16, SizeFlagsHorizontal = SizeFlags.ExpandFill, SelectAllOnFocus = true };
            name.TextSubmitted += _ => name.ReleaseFocus();
            who.AddChild(name);
        }

        HBoxContainer chance = ui.Row(2);
        side.AddChild(chance);
        Button random = ui.Button("Randomize", Randomize);
        random.Name = "Randomize";
        random.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        random.TooltipText = "Draw everything that is not locked again";
        chance.AddChild(random);
        undo = ui.Button("Undo", Undo);
        undo.Name = "Undo";
        undo.TooltipText = "Go back to the look before the last change";
        chance.AddChild(undo);

        Label hint = ui.Text("Lock a choice to keep it when randomizing.", 6);
        hint.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        hint.CustomMinimumSize = new Vector2(90, 0);
        side.AddChild(hint);

        side.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill });
        HBoxContainer actions = ui.Row(2);
        side.AddChild(actions);

        if (back is not null)
        {
            Button leave = ui.Button("Back", back);
            leave.Name = "Back";
            leave.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            actions.AddChild(leave);
        }

        Button done = ui.Button(confirm, () => Accepted?.Invoke(Look));
        done.Name = "Accept";
        done.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        actions.AddChild(done);
        return side;
    }

    private void Refresh()
    {
        preview.Look = Look;
        undo.Disabled = history.Count == 0;

        foreach (Action refresher in refreshers)
        {
            refresher();
        }
    }

    private HBoxContainer Row(VBoxContainer page, string label, AppearancePart part)
    {
        IUiKit ui = services.Ui;
        string id = label.Replace(' ', '_');
        HBoxContainer row = ui.Row(2);
        page.AddChild(row);

        Button padlock = ui.Button("", () => Toggle(part));
        padlock.Name = id + "_Lock";
        padlock.CustomMinimumSize = new Vector2(10, 11);
        padlock.IconAlignment = HorizontalAlignment.Center;
        padlock.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        StyleBoxFlat hover = new() { BgColor = new Color(1, 1, 1, 0.3f) };

        foreach ((string state, StyleBox box) in (ReadOnlySpan<(string, StyleBox)>)[("normal", new StyleBoxEmpty()), ("hover", hover), ("pressed", hover), ("disabled", new StyleBoxEmpty())])
        {
            padlock.AddThemeStyleboxOverride(state, box);
        }

        row.AddChild(padlock);
        refreshers.Add(() =>
        {
            bool kept = Locked.HasFlag(part);
            padlock.Icon = services.Art.Get(kept ? "ui_lock" : "ui_unlock");
            padlock.TooltipText = kept ? $"{label} is locked: Randomize keeps it" : $"Lock {label.ToLowerInvariant()} to keep it when randomizing";
        });

        Label title = ui.Text(label, 7);
        title.CustomMinimumSize = new Vector2(58, 0);
        title.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(title);
        return row;
    }

    private void Choice(VBoxContainer page, string label, AppearancePart part, IReadOnlyList<string> names, Func<Appearance, int> get, Func<Appearance, int, Appearance> set)
    {
        IUiKit ui = services.Ui;
        string id = label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part);
        Button previous = ui.Button("<", () => Update(set(Look, (get(Look) + names.Count - 1) % names.Count)));
        previous.Name = id + "_Previous";
        row.AddChild(previous);
        Label value = ui.Text("", 7);
        value.CustomMinimumSize = new Vector2(74, 0);
        value.HorizontalAlignment = HorizontalAlignment.Center;
        row.AddChild(value);
        Button next = ui.Button(">", () => Update(set(Look, (get(Look) + 1) % names.Count)));
        next.Name = id + "_Next";
        row.AddChild(next);
        refreshers.Add(() => value.Text = names[Math.Clamp(get(Look), 0, names.Count - 1)]);
    }

    private void Swatches(VBoxContainer page, string label, AppearancePart part, IReadOnlyList<string> colors, int perRow, Func<Appearance, int> get, Func<Appearance, int, Appearance> set)
    {
        IUiKit ui = services.Ui;
        string id = label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part);
        GridContainer grid = new() { Columns = perRow };
        grid.AddThemeConstantOverride("h_separation", 2);
        grid.AddThemeConstantOverride("v_separation", 2);
        row.AddChild(grid);

        for (int index = 0; index < colors.Count; index++)
        {
            int value = index;
            Color color = Color.FromHtml(colors[index]);
            Button swatch = ui.Button("", () => Update(set(Look, value)));
            swatch.Name = $"{id}_{index}";
            swatch.CustomMinimumSize = new Vector2(11, 11);
            swatch.TooltipText = $"{label} {index + 1}";
            grid.AddChild(swatch);
            refreshers.Add(() => Paint(swatch, color, get(Look) == value));
        }
    }

    private void Paint(Button swatch, Color color, bool chosen)
    {
        StyleBoxFlat box = new() { BgColor = color, BorderColor = chosen ? Colors.White : new Color(0.1f, 0.07f, 0.06f) };
        box.SetBorderWidthAll(chosen ? 2 : 1);

        foreach (string state in (ReadOnlySpan<string>)["normal", "hover", "pressed", "disabled"])
        {
            swatch.AddThemeStyleboxOverride(state, box);
        }
    }
}
