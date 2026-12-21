namespace Markwardt.TownSim;

/// <summary>The controls for choosing how a character looks, beside a preview of the character standing: the choices are split over tabs (body, hair, outfit and, for the combat attire, helmet), each with a lock that keeps it when the rest is randomized. The body tab holds what is shared by the warm, cold and combat attires, which are chosen above the tabs; the others change the attire chosen, and offer only what suits it. It is used by the creator and by the wardrobe page.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="start">How the character looks now, in all three attires.</param>
/// <param name="confirm">The words on the button that accepts the look.</param>
/// <param name="back">What the Back button does, or null for a screen with no way back.</param>
/// <param name="called">The character's name to begin with, or null for a screen that does not ask for one.</param>
/// <param name="locked">The parts that randomizing leaves as they are to begin with.</param>
internal sealed partial class AppearanceEditor(ScreenServices services, Attires start, string confirm, Action? back = null, string? called = null, AppearancePart locked = AppearancePart.None) : HBoxContainer
{
    private readonly float optionsWidth = 230;
    private readonly float scrollBar = 8;
    private readonly List<Action> refreshers = [];
    private readonly List<(Button Tab, Control Page)> pages = [];
    private readonly List<(Control Page, IReadOnlyList<IVariantSet> Sets)> axisPages = [];
    private CharacterPreview preview = null!;
    private LineEdit? name;
    private Button helmetTab = null!;

    /// <summary>Gets the attires that are shown and changed, and randomized; the warm one alone until the others have been worn.</summary>
    public IReadOnlyList<AttireKind> Known { get; init; } = [AttireKind.Warm];

    /// <summary>Gets or sets what is done with the look when it is accepted.</summary>
    public Action<Attires>? Accepted { get; set; }

    /// <summary>Gets or sets what is told every time the look changes.</summary>
    public Action<Attires>? Changed { get; set; }

    /// <summary>Gets all three attires as they are now.</summary>
    public Attires Attires { get; private set; } = Appearances.Grown(start);

    /// <summary>Gets which attire is being changed.</summary>
    public AttireKind Kind { get; private set; }

    /// <summary>Gets the look in the attire being changed, with the helmet of the combat attire.</summary>
    public Appearance Look => Attires.Of(Kind);

    /// <summary>Gets or sets what is told every time the locks change, so that they can be kept for the character.</summary>
    public Action<AppearancePart>? Locking { get; set; }

    /// <summary>Gets the parts that randomizing leaves as they are. A locked body also keeps randomizing to the hairstyles, outfits and colors that suit it.</summary>
    public AppearancePart Locked { get; private set; } = locked;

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
        HBoxContainer attires = ui.Row(2);
        attires.Visible = Known.Count > 1;
        choices.AddChild(attires);

        foreach (AttireKind kind in Known)
        {
            AttireKind chosen = kind;
            Button attire = ui.Button(kind.Title, () => Wear(chosen));
            attire.Name = "Attire_" + kind;
            attire.ToggleMode = true;
            attire.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            ui.Letter(attire, 7);
            attires.AddChild(attire);
            refreshers.Add(() => attire.SetPressedNoSignal(Kind == chosen));
        }

        HBoxContainer tabs = ui.Row(2);
        choices.AddChild(tabs);

        VBoxContainer body = Page(choices, tabs, "Body");
        Choice(body, "Body type", AppearancePart.Body, _ => Wardrobe.Bodies, look => (int)look.Body, (look, value) => look with { Body = (BodyType)value });
        Swatches(body, "Skin", AppearancePart.Skin, Wardrobe.SkinTones, 10, look => look.Skin, (look, value) => look with { Skin = value });
        Swatches(body, "Eyes", AppearancePart.Eyes, Wardrobe.EyeColors, 8, look => look.Eyes, (look, value) => look with { Eyes = value });
        Swatches(body, "Hair color", AppearancePart.HairColor, Wardrobe.HairColors, 8, look => look.HairColor, (look, value) => look with { HairColor = value });
        Choice(body, "Facial hair", AppearancePart.Beard, _ => Wardrobe.Beards, look => look.Beard, (look, value) => look with { Beard = value });

        VBoxContainer hair = Page(choices, tabs, "Hair");
        Offered(hair, "Hairstyle", AppearancePart.Hair, [.. Wardrobe.Hairs], look => look.Hair, (look, value) => look with { Hair = value, HairChoices = Wardrobe.Hairs[value].Repaired(Choices.Usual, Kind.Concept) });
        Control hairReserve = Axes(hair, "Hair", [.. Wardrobe.Hairs], look => look.Hairstyle, look => look.HairChoices, (look, picks) => look with { HairChoices = picks }, 60);
        Swatches(hair, "Accent", AppearancePart.HairAccent, Wardrobe.ClothColors, 12, look => look.HairAccent, (look, value) => look with { HairAccent = value }, "Hair_Accent", look => look.Hairdo.Accent is not null || (Kind == AttireKind.Combat && look.Helmeted.Plume != HelmetPlume.None), look => look.Hairdo.Accent ?? "Accent");
        hair.MoveChild(hairReserve, -1);

        VBoxContainer outfit = Page(choices, tabs, "Outfit");
        Offered(outfit, "Outfit", AppearancePart.Outfit, [.. Wardrobe.Outfits], look => look.Outfit, (look, value) => look with { Outfit = value, OutfitChoices = Wardrobe.Outfits[value].Repaired(Choices.Usual, Kind.Concept) });
        Control outfitReserve = Axes(outfit, "Outfit", [.. Wardrobe.Outfits], look => look.Outfitting, look => look.OutfitChoices, (look, picks) => look with { OutfitChoices = picks }, 100);
        AppearancePart[] colors = [AppearancePart.OutfitColor, AppearancePart.OutfitColor2, AppearancePart.OutfitColor3];

        for (int index = 0; index < colors.Length; index++)
        {
            int part = index;
            Swatches(outfit, $"Color {part + 1}", colors[part], Wardrobe.ClothColors, 12, look => look.OutfitColorOf(part), (look, value) => look.WithOutfitColor(part, value), $"Outfit_Color_{part + 1}", look => look.Outfitting.Parts.Count > part, look => look.Outfitting.Parts[Math.Min(part, look.Outfitting.Parts.Count - 1)]);
        }

        outfit.MoveChild(outfitReserve, -1);

        VBoxContainer helmet = Page(choices, tabs, "Helmet");
        helmetTab = pages[^1].Tab;
        Offered(helmet, "Helmet", AppearancePart.Helmet, [.. Wardrobe.Helmets], look => look.Helmet, (look, value) => look with { Helmet = value, HelmetChoices = Wardrobe.Helmets[value].Repaired(Choices.Usual) }, true);
        Control helmetReserve = Axes(helmet, "Helmet", [.. Wardrobe.Helmets], look => look.Helm, look => look.HelmetChoices, (look, picks) => look with { HelmetChoices = picks }, 60);
        Mode(helmet);
        helmet.MoveChild(helmetReserve, -1);

        Refresh();

        // Every tab takes the room of the fullest, so that the window keeps its size as they are turned.
        Vector2 fullest = new(pages.Max(entry => entry.Page.GetCombinedMinimumSize().X), pages.Max(entry => entry.Page.GetCombinedMinimumSize().Y));

        // The axes of every outfit and hairstyle fit beside each other, whichever is worn.
        foreach ((Control page, IReadOnlyList<IVariantSet> sets) in axisPages)
        {
            fullest.X = Math.Max(fullest.X, AxesWidth(page, sets));
        }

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

    /// <summary>Changes the look in the attire being changed: its outfit, hairstyle and helmet stay with that attire, and everything else goes to all three.</summary>
    /// <param name="next">The new look; a child's look is made a grown person's.</param>
    public void Update(Appearance next)
        => Update(Attires.With(Kind, Appearances.Grown(next)));

    /// <summary>Changes all three attires.</summary>
    /// <param name="next">The new attires; a child's look is made a grown person's.</param>
    public void Update(Attires next)
    {
        Attires grown = Appearances.Grown(next);

        if (grown == Attires)
        {
            return;
        }

        Become(grown);
    }

    /// <summary>Changes when the helmet of the combat attire is worn.</summary>
    /// <param name="mode">The mode.</param>
    public void Update(HelmetMode mode)
        => Update(Attires with { Mode = mode });

    /// <summary>Shows and changes another attire.</summary>
    /// <param name="kind">The attire.</param>
    public void Wear(AttireKind kind)
    {
        Kind = kind;

        if (kind != AttireKind.Combat && pages.Count > Showing && pages[Showing].Tab == helmetTab)
        {
            Show(0);
        }

        Refresh();
        Changed?.Invoke(Attires);
    }

    /// <summary>Draws again by chance every part of the look that is not locked, in every attire.</summary>
    public void Randomize()
        => Update(Appearances.Reroll(Random.Shared, Attires, Locked, Known));

    /// <summary>Locks a part so that randomizing keeps it, or unlocks it.</summary>
    /// <param name="part">The part.</param>
    public void Toggle(AppearancePart part)
    {
        Locked ^= part;
        Locking?.Invoke(Locked);
        Refresh();
    }

    /// <summary>Shows the tab beside the one showing.</summary>
    /// <param name="step">-1 for the one before, 1 for the one after.</param>
    public void Turn(int step)
    {
        int next = (Showing + step + pages.Count) % pages.Count;

        if (!pages[next].Tab.Visible)
        {
            next = (next + step + pages.Count) % pages.Count;
        }

        Show(next);
    }

    /// <summary>Shows the tab at a position in the row.</summary>
    /// <param name="index">The position, from 0.</param>
    /// <returns>False when there is no such tab.</returns>
    public bool Go(int index)
    {
        if (index < 0 || index >= pages.Count || !pages[index].Tab.Visible)
        {
            return false;
        }

        Show(index);
        return true;
    }

    private void Become(Attires attires)
    {
        Attires = attires;
        Refresh();
        Changed?.Invoke(Attires);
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

        Button random = ui.IconButton("ui_random", "Randomize", Randomize);
        random.Name = "Randomize";

        if (called is not null)
        {
            // The label stands over the box, which needs the whole width for the longest name.
            VBoxContainer who = ui.Column(1);
            side.AddChild(who);
            who.AddChild(ui.Text("Name", 7));
            HBoxContainer line = ui.Row(2);
            who.AddChild(line);
            name = new LineEdit { Name = "CharacterName", Text = called, MaxLength = 16, SizeFlagsHorizontal = SizeFlags.ExpandFill, SelectAllOnFocus = true }.ShutMenuOnBack();
            name.TextSubmitted += _ => name.ReleaseFocus();
            line.AddChild(name);
            line.AddChild(random);
        }
        else
        {
            random.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
            side.AddChild(random);
        }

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

        Button done = ui.Button(confirm, () => Accepted?.Invoke(Attires));
        done.Name = "Accept";
        done.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        actions.AddChild(done);
        return side;
    }

    private void Refresh()
    {
        preview.Look = Look;
        helmetTab.Visible = Kind == AttireKind.Combat;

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

    // A row that goes through the outfits, hairstyles or helmets the attire being changed offers, and no others.
    private void Offered(VBoxContainer page, string label, AppearancePart part, IReadOnlyList<IVariantSet> sets, Func<Appearance, int> get, Func<Appearance, int, Appearance> set, bool combatOnly = false)
    {
        IUiKit ui = services.Ui;
        string key = label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part, key, null, null);

        int[] Allowed()
            => [.. Enumerable.Range(0, sets.Count).Where(index => sets[index].Suits(Presentation.Both, Kind.Concept) || (combatOnly && index == 0))];

        void Step(int by)
        {
            int[] allowed = Allowed();
            int at = Math.Max(0, Array.IndexOf(allowed, get(Look)));
            Update(set(Look, allowed[(at + by + allowed.Length) % allowed.Length]));
        }

        Button previous = ui.Button("<", () => Step(-1));
        previous.Name = key + "_Previous";
        row.AddChild(previous);
        Label value = ui.Text("", 7);
        value.CustomMinimumSize = new Vector2(74, 0);
        value.HorizontalAlignment = HorizontalAlignment.Center;
        row.AddChild(value);
        Button next = ui.Button(">", () => Step(1));
        next.Name = key + "_Next";
        row.AddChild(next);
        refreshers.Add(() => value.Text = sets[Math.Clamp(get(Look), 0, sets.Count - 1)].Name);
    }

    // When the helmet is worn: put on when a fight starts, or whenever the combat attire is.
    private void Mode(VBoxContainer page)
    {
        IUiKit ui = services.Ui;
        HBoxContainer row = ui.Row(2);
        row.Name = "Helmet_Mode";
        page.AddChild(row);
        row.AddChild(new Control { CustomMinimumSize = new Vector2(10, 0) });
        Label title = ui.Text("Worn", 7);
        title.CustomMinimumSize = new Vector2(58, 0);
        row.AddChild(title);
        string[] names = ["In fights", "Always"];

        for (int index = 0; index < names.Length; index++)
        {
            HelmetMode mode = (HelmetMode)index;
            Button button = ui.Button(names[index], () => Update(mode));
            button.Name = $"Helmet_Mode_{index}";
            button.ToggleMode = true;
            ui.Letter(button, 7);
            row.AddChild(button);
            refreshers.Add(() => button.SetPressedNoSignal(Attires.Mode == mode));
        }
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

    // One row for each axis the outfit or hairstyle has, and a gap at the foot of the page for the rows it does not, so that the page keeps its height whatever is worn. Choosing an option that does not go with what is worn does nothing: such an option is greyed and says what it goes against.
    private Control Axes(VBoxContainer page, string prefix, IReadOnlyList<IVariantSet> sets, Func<Appearance, IVariantSet> worn, Func<Appearance, Choices> get, Func<Appearance, Choices, Appearance> put, float height)
    {
        IUiKit ui = services.Ui;
        int slots = sets.Max(set => set.Axes.Count);
        Control reserve = new();
        page.AddChild(reserve);
        axisPages.Add((page, sets));
        VBoxContainer rows = ui.Column(2);
        rows.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        ScrollContainer scroll = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true, CustomMinimumSize = new Vector2(AxesWidth(page, sets) + scrollBar, height) };
        scroll.AddChild(rows);
        page.AddChild(scroll);
        page.MoveChild(scroll, reserve.GetIndex());

        for (int index = 0; index < slots; index++)
        {
            int slot = index;
            HBoxContainer row = ui.Row(2);
            rows.AddChild(row);
            row.AddChild(new Control { CustomMinimumSize = new Vector2(10, 0) });
            Label title = ui.Text("", 7);
            title.CustomMinimumSize = new Vector2(58, 0);
            title.SizeFlagsVertical = SizeFlags.ShrinkBegin;
            row.AddChild(title);
            HFlowContainer options = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(optionsWidth, 0) };
            options.AddThemeConstantOverride("h_separation", 2);
            options.AddThemeConstantOverride("v_separation", 2);
            row.AddChild(options);
            List<Button> buttons = [];
            IVariantSet? built = null;

            refreshers.Add(() =>
            {
                IVariantSet set = worn(Look);

                if (slot >= set.Axes.Count)
                {
                    row.Visible = false;
                    row.Name = $"{prefix}_Axis_{slot}";
                    built = null;
                    Clear(options, buttons);
                    return;
                }

                VariantAxis axis = set.Axes[slot];
                string key = $"{prefix}_{axis.Name.Replace(' ', '_')}";

                if (!ReferenceEquals(built, set))
                {
                    Clear(options, buttons);
                    row.Name = key;

                    for (int option = 0; option < axis.Options.Count; option++)
                    {
                        int picked = option;
                        Button button = ui.Button(axis.Options[option].Name, () => Pick(worn, get, put, slot, picked));
                        button.Name = $"{key}_{option}";
                        button.ToggleMode = true;
                        ui.Letter(button, 7);
                        options.AddChild(button);
                        buttons.Add(button);
                    }

                    built = set;
                }

                row.Visible = true;
                title.Text = axis.Name;
                Choices choices = get(Look);

                for (int option = 0; option < buttons.Count; option++)
                {
                    string? refusal = choices[slot] == option ? null : set.Refusal(choices, slot, option);
                    buttons[option].Visible = set.Offers(slot, option, Kind.Concept);
                    buttons[option].SetPressedNoSignal(choices[slot] == option);
                    buttons[option].Disabled = refusal is not null;
                    buttons[option].Modulate = refusal is null ? Colors.White : new Color(1, 1, 1, 0.6f);
                    buttons[option].TooltipText = refusal ?? "";
                }
            });
        }

        return reserve;
    }

    private void Pick(Func<Appearance, IVariantSet> worn, Func<Appearance, Choices> get, Func<Appearance, Choices, Appearance> put, int slot, int option)
    {
        IVariantSet set = worn(Look);
        Choices choices = get(Look);

        if (slot < set.Axes.Count && option < set.Axes[slot].Options.Count && set.Offers(slot, option, Kind.Concept) && set.Refusal(choices, slot, option) is null)
        {
            Update(put(Look, choices.With(slot, option)));
        }
        else
        {
            Refresh();
        }
    }

    private void Clear(Container options, List<Button> buttons)
    {
        foreach (Button button in buttons)
        {
            options.RemoveChild(button);
            button.QueueFree();
        }

        buttons.Clear();
    }

    // The room a row of options takes, found with a stand-in button that is made like the real ones.
    private Vector2 Measure(Control page, string text)
    {
        Button probe = services.Ui.Button(text, () => { });
        services.Ui.Letter(probe, 7);
        probe.ToggleMode = true;
        page.AddChild(probe);
        Vector2 size = probe.GetCombinedMinimumSize();
        page.RemoveChild(probe);
        probe.Free();
        return size;
    }

    private float AxesWidth(Control page, IReadOnlyList<IVariantSet> sets)
        => 10 + 58 + 4 + Math.Min(optionsWidth, sets.Max(set => set.Axes.Select(axis => axis.Options.Sum(option => Measure(page, option.Name).X + 2)).DefaultIfEmpty(0).Max()));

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
