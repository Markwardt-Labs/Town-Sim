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
    private Button bodies = null!;
    private LineEdit? name;

    /// <summary>Gets or sets what is done with the look when it is accepted.</summary>
    public Action<Appearance>? Accepted { get; set; }

    /// <summary>Gets or sets what is told every time the look changes.</summary>
    public Action<Appearance>? Changed { get; set; }

    /// <summary>Gets the look as it is now.</summary>
    public Appearance Look { get; private set; } = Appearances.Grown(start);

    /// <summary>Gets the parts that randomizing leaves as they are.</summary>
    public AppearancePart Locked { get; private set; }

    /// <summary>Gets which body types randomizing may draw.</summary>
    public BodyPool Bodies { get; private set; }

    /// <summary>Gets which tab of choices is showing, from 0.</summary>
    public int Showing { get; private set; }

    /// <summary>Gets the name typed for the character, or empty when the screen does not ask for one.</summary>
    public string Called => name?.Text.Trim() ?? "";

    /// <summary>Gets the colour, as a hex code, the clothes are dyed in the world, or null as they came.</summary>
    public string? Dye { get; init; }

    /// <summary>Gets the preview, which shows the look.</summary>
    public CharacterPreview Preview => preview;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        AddThemeConstantOverride("separation", 8);
        preview = new CharacterPreview(services) { Look = Look, Dye = Dye };
        AddChild(Sidebar());

        VBoxContainer choices = ui.Column(3);
        AddChild(choices);
        HBoxContainer tabs = ui.Row(2);
        choices.AddChild(tabs);

        VBoxContainer body = Page(choices, tabs, "Body");
        Choice(body, "Body type", AppearancePart.Body, _ => Wardrobe.Bodies, look => (int)look.Body, (look, value) => look with { Body = (BodyType)value });
        Swatches(body, "Skin", AppearancePart.Skin, Wardrobe.SkinTones, 10, look => look.Skin, (look, value) => look with { Skin = value });
        Swatches(body, "Eyes", AppearancePart.Eyes, Wardrobe.EyeColors, 8, look => look.Eyes, (look, value) => look with { Eyes = value });

        VBoxContainer hair = Page(choices, tabs, "Hair");
        IReadOnlyList<string> hairstyles = [.. Wardrobe.Hairs.Select(style => style.Name)];
        Choice(hair, "Hairstyle", AppearancePart.Hair, _ => hairstyles, look => look.Hair, (look, value) => look with { Hair = value, HairVariant = 0 });
        Choice(hair, "Variant", AppearancePart.Hair, look => [.. look.Hairstyle.Variants.Select(variant => variant.Name)], look => look.HairVariant, (look, value) => look with { HairVariant = value }, "Hair_Variant", look => look.Hairstyle.Variants.Count > 1);
        Swatches(hair, "Hair color", AppearancePart.HairColor, Wardrobe.HairColors, 8, look => look.HairColor, (look, value) => look with { HairColor = value });
        Swatches(hair, "Accent", AppearancePart.HairAccent, Wardrobe.ClothColors, 12, look => look.HairAccent, (look, value) => look with { HairAccent = value }, "Hair_Accent", look => look.Hairdo.Accent is not null, look => look.Hairdo.Accent ?? "Accent");
        Choice(hair, "Facial hair", AppearancePart.Beard, _ => Wardrobe.Beards, look => look.Beard, (look, value) => look with { Beard = value });

        VBoxContainer outfit = Page(choices, tabs, "Outfit");
        IReadOnlyList<string> outfits = [.. Wardrobe.Outfits.Select(entry => entry.Name)];
        Choice(outfit, "Outfit", AppearancePart.Outfit, _ => outfits, look => look.Outfit, (look, value) => look with { Outfit = value, OutfitVariant = 0 });
        Choice(outfit, "Variant", AppearancePart.Outfit, look => [.. look.Outfitting.Variants.Select(variant => variant.Name)], look => look.OutfitVariant, (look, value) => look with { OutfitVariant = value }, "Outfit_Variant", look => look.Outfitting.Variants.Count > 1);
        AppearancePart[] colors = [AppearancePart.OutfitColor, AppearancePart.OutfitColor2, AppearancePart.OutfitColor3];

        for (int index = 0; index < colors.Length; index++)
        {
            int part = index;
            Swatches(outfit, $"Color {part + 1}", colors[part], Wardrobe.ClothColors, 12, look => look.OutfitColorOf(part), (look, value) => look.WithOutfitColor(part, value), $"Outfit_Color_{part + 1}", look => look.Outfitting.Parts.Count > part, look => look.Outfitting.Parts[Math.Min(part, look.Outfitting.Parts.Count - 1)]);
        }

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
        => Update(Appearances.Reroll(Random.Shared, Look, Locked, Bodies));

    /// <summary>Steps randomizing to the next set of body types it may draw: both, masculine only, feminine only.</summary>
    public void CycleBodies()
    {
        Bodies = (BodyPool)(((int)Bodies + 1) % Enum.GetValues<BodyPool>().Length);
        Refresh();
    }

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

        // The buttons of a tab that was hidden when the walking began could not take the focus until now, and a focus that was on the tab turned away from is lost, so it goes to the tab shown.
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
            // The label stands over the box, which needs the whole width for the longest name.
            VBoxContainer who = ui.Column(1);
            side.AddChild(who);
            who.AddChild(ui.Text("Name", 7));
            name = new LineEdit { Name = "CharacterName", Text = called, MaxLength = 16, SizeFlagsHorizontal = SizeFlags.ExpandFill, SelectAllOnFocus = true }.ShutMenuOnBack();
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
        bodies = ui.Button("", CycleBodies);
        bodies.Name = "RandomBodies";
        bodies.TooltipText = "Which body types Randomize draws";
        side.AddChild(bodies);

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
        bodies.Text = $"Draws: {Bodies}";

        foreach (Action refresher in refreshers)
        {
            refresher();
        }
    }

    // A row named by what is chosen can change its title, or hide, as the hairstyle or outfit does.
    private HBoxContainer Row(VBoxContainer page, string label, AppearancePart part, string id, Func<Appearance, bool>? shown, Func<Appearance, string>? titled)
    {
        IUiKit ui = services.Ui;
        HBoxContainer row = ui.Row(2);
        row.Name = id;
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
        Label title = ui.Text(label, 7);
        title.CustomMinimumSize = new Vector2(58, 0);
        title.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(title);

        refreshers.Add(() =>
        {
            string named = titled?.Invoke(Look) ?? label;
            bool kept = Locked.HasFlag(part);
            title.Text = named;
            row.Visible = shown?.Invoke(Look) ?? true;
            padlock.Icon = services.Art.Get(kept ? "ui_lock" : "ui_unlock");
            padlock.TooltipText = kept ? $"{named} is locked: Randomize keeps it" : $"Lock {named.ToLowerInvariant()} to keep it when randomizing";
        });

        return row;
    }

    private void Choice(VBoxContainer page, string label, AppearancePart part, Func<Appearance, IReadOnlyList<string>> names, Func<Appearance, int> get, Func<Appearance, int, Appearance> set, string? id = null, Func<Appearance, bool>? shown = null)
    {
        IUiKit ui = services.Ui;
        string key = id ?? label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part, key, shown, null);
        Button previous = ui.Button("<", () => Update(set(Look, (get(Look) + names(Look).Count - 1) % names(Look).Count)));
        previous.Name = key + "_Previous";
        row.AddChild(previous);
        Label value = ui.Text("", 7);
        value.CustomMinimumSize = new Vector2(74, 0);
        value.HorizontalAlignment = HorizontalAlignment.Center;
        row.AddChild(value);
        Button next = ui.Button(">", () => Update(set(Look, (get(Look) + 1) % names(Look).Count)));
        next.Name = key + "_Next";
        row.AddChild(next);
        refreshers.Add(() => value.Text = names(Look)[Math.Clamp(get(Look), 0, names(Look).Count - 1)]);
    }

    private void Swatches(VBoxContainer page, string label, AppearancePart part, IReadOnlyList<string> colors, int perRow, Func<Appearance, int> get, Func<Appearance, int, Appearance> set, string? id = null, Func<Appearance, bool>? shown = null, Func<Appearance, string>? titled = null)
    {
        IUiKit ui = services.Ui;
        string key = id ?? label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part, key, shown, titled);
        GridContainer grid = new() { Columns = perRow };
        grid.AddThemeConstantOverride("h_separation", 2);
        grid.AddThemeConstantOverride("v_separation", 2);
        row.AddChild(grid);

        for (int index = 0; index < colors.Count; index++)
        {
            int value = index;
            Color color = Color.FromHtml(colors[index]);
            Button swatch = ui.Button("", () => Update(set(Look, value)));
            swatch.Name = $"{key}_{index}";
            swatch.CustomMinimumSize = new Vector2(11, 11);
            grid.AddChild(swatch);
            refreshers.Add(() =>
            {
                swatch.TooltipText = $"{titled?.Invoke(Look) ?? label} {value + 1}";
                Paint(swatch, color, get(Look) == value);
            });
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
