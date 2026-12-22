namespace Markwardt.TownSim;

/// <summary>The controls for choosing how a character looks, beside a preview of the character standing: across the top is what is being changed, the body, which all the attires share, or one of the warm, cold and combat attires, and under an attire are its tabs (hair, outfit and, for the combat attire, helmet), one picker to a row. The colours of what a picker shows are small blocks beside its entry, which open to all the colours. Each choice and colour has a lock that keeps it when the rest is randomized. A toggle beside the body keeps everything offered to what suits it. An attire's tabs change that attire alone, and offer only what suits it. An only attire is not named. It is used by the creator and by the wardrobe page.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="start">How the character looks now, in all three attires.</param>
/// <param name="confirm">The words on the button that accepts the look.</param>
/// <param name="back">What the Back button does, or null for a screen with no way back.</param>
/// <param name="called">The character's name to begin with, or null for a screen that does not ask for one.</param>
/// <param name="locked">The parts that randomizing leaves as they are to begin with.</param>
internal sealed partial class AppearanceEditor(ScreenServices services, Attires start, string confirm, Action? back = null, string? called = null, AppearancePart locked = AppearancePart.None) : HBoxContainer
{
    private readonly float labelWidth = 56;
    private readonly List<Action> refreshers = [];
    private readonly List<HBoxContainer> rows = [];
    private readonly List<List<Control>> lines = [];
    private readonly List<(Button Tab, Control Page)> pages = [];
    private readonly List<Shades> shades = [];
    private readonly List<(Button Tab, AttireKind Kind)> attireTabs = [];
    private ColorBlock? opened;
    private Attires? before;
    private float entryWidth;
    private CharacterPreview preview = null!;
    private LineEdit? name;
    private Button helmetTab = null!;
    private HBoxContainer attirePages = null!;
    private Label everyAttire = null!;
    private int attirePage = 1;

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

    /// <summary>Gets the parts that randomizing leaves as they are.</summary>
    public AppearancePart Locked { get; private set; } = locked;

    /// <summary>Gets or sets a value indicating whether only the hairstyles, outfits, helmets, options and colors that suit the body are offered and randomized.</summary>
    public bool MatchesBody { get; set; } = true;

    /// <summary>Gets or sets what is told every time <see cref="MatchesBody" /> is turned on or off, so that it can be kept for the character.</summary>
    public Action<bool>? Matching { get; set; }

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
        preview = new CharacterPreview(services) { Look = Look, Dye = Dye, Turning = true };
        AddChild(Sidebar());

        VBoxContainer choices = ui.Column(3);
        choices.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        AddChild(choices);
        HBoxContainer scopes = ui.Row(2);
        choices.AddChild(scopes);
        MarginContainer under = new();
        choices.AddChild(under);
        everyAttire = ui.Text(Known.Count > 1 ? "All Attires" : "", 7);
        everyAttire.Name = "AllAttires";
        everyAttire.HorizontalAlignment = HorizontalAlignment.Center;
        everyAttire.VerticalAlignment = VerticalAlignment.Center;
        under.AddChild(everyAttire);
        attirePages = ui.Row(2);
        attirePages.Name = "AttirePages";
        under.AddChild(attirePages);

        // An attire's tabs stand under the attires alone, clear of the body's, to show that they change one attire.
        attirePages.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill });
        attirePages.AddChild(new Control { CustomMinimumSize = new Vector2(4, 0) });
        HBoxContainer subTabs = ui.Row(2);
        subTabs.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        subTabs.SizeFlagsStretchRatio = Known.Count;
        attirePages.AddChild(subTabs);
        entryWidth = Widest();

        VBoxContainer body = Page(choices, scopes, "Body");
        AttireTabs(scopes);
        Picker build = Choice(body, "Body", "Body", AppearancePart.Body, Wardrobe.Bodies, look => (int)look.Body, Rebody);
        MatchToggle(build.Row);
        Block(build, "Skin", Colored(build, "Skin", AppearancePart.Skin, Wardrobe.SkinTones, look => look.Skin, (look, value) => look with { Skin = value }), _ => "Skin");
        Block(build, "Eyes", Colored(build, "Eyes", AppearancePart.Eyes, Wardrobe.EyeColors, look => look.Eyes, (look, value) => look with { Eyes = value }), _ => "Eyes");
        Shades hairColor = Colored(build, "Hair_color", AppearancePart.HairColor, Wardrobe.HairColors, look => look.HairColor, (look, value) => look with { HairColor = value }, Wardrobe.FeminineHairColors);
        Block(build, "Hair_color", hairColor, _ => "Hair Color");
        Choice(body, "Beard", "Hair", AppearancePart.Beard, Wardrobe.Beards, look => look.Beard, (value) => Update(Look with { Beard = value }), option => option == 0 || Shown(Look) != Presentation.Feminine);

        VBoxContainer hair = Page(choices, subTabs, "Hair");
        Picker style = Offered(hair, "Hairstyle", AppearancePart.Hair, [.. Wardrobe.Hairs], look => look.Hair, (look, value) => look with { Hair = value, HairChoices = Usual(Wardrobe.Hairs[value]) });
        Shades accent = Colored(style, "Hair_Accent", AppearancePart.HairAccent, Wardrobe.ClothColors, look => look.HairAccent, (look, value) => look with { HairAccent = value }, Wardrobe.FeminineClothColors);
        Block(style, "Hairstyle_Accent", accent, look => look.Hairstyle.Base.Accent ?? "Accent", look => look.Hairstyle.Base.Accent is not null);
        Axes(hair, "Hair", [.. Wardrobe.Hairs], look => look.Hairstyle, look => look.HairChoices, (look, picks) => look with { HairChoices = picks }, accent, effects => (effects as HairEffects)?.Accent);

        VBoxContainer outfit = Page(choices, subTabs, "Outfit");
        Picker clothes = Offered(outfit, "Outfit", AppearancePart.Outfit, [.. Wardrobe.Outfits], look => look.Outfit, (look, value) => look with { Outfit = value, OutfitChoices = Usual(Wardrobe.Outfits[value]) });
        AppearancePart[] colors = [AppearancePart.OutfitColor, AppearancePart.OutfitColor2, AppearancePart.OutfitColor3];

        for (int index = 0; index < colors.Length; index++)
        {
            int part = index;
            string key = $"Outfit_Color_{part + 1}";
            Shades cloth = Colored(clothes, key, colors[part], Wardrobe.ClothColors, look => look.OutfitColorOf(part), (look, value) => look.WithOutfitColor(part, value), Wardrobe.FeminineClothColors);
            Block(clothes, key, cloth, look => look.Outfitting.Parts[Math.Min(part, look.Outfitting.Parts.Count - 1)], look => look.Outfitting.Parts.Count > part);
        }

        Axes(outfit, "Outfit", [.. Wardrobe.Outfits], look => look.Outfitting, look => look.OutfitChoices, (look, picks) => look with { OutfitChoices = picks });

        VBoxContainer helmet = Page(choices, subTabs, "Helmet");
        helmetTab = pages[^1].Tab;
        Offered(helmet, "Helmet", AppearancePart.Helmet, [.. Wardrobe.Helmets], look => look.Helmet, (look, value) => look with { Helmet = value, HelmetChoices = Usual(Wardrobe.Helmets[value]) }, true);
        Axes(helmet, "Helmet", [.. Wardrobe.Helmets], look => look.Helm, look => look.HelmetChoices, (look, picks) => look with { HelmetChoices = picks }, accent, effects => effects is HelmetEffects { Plume: HelmetPlume.Plume or HelmetPlume.Ridge or HelmetPlume.Tuft } ? "Plume" : null);
        Mode(helmet);

        // The line under the top one is as tall with a heading as with tabs, so that nothing below it moves.
        under.CustomMinimumSize = new Vector2(0, attirePages.GetCombinedMinimumSize().Y);
        Refresh();

        // Every tab takes the room of the fullest it can be, with any colors open, so that the window keeps its size as they are turned and as rows come and go.
        foreach (HBoxContainer row in rows)
        {
            row.Visible = true;
        }

        foreach (Shades choice in shades)
        {
            choice.Holder.Visible = false;

            foreach (Button swatch in choice.Swatches)
            {
                swatch.Visible = true;
            }
        }

        float spread = shades.Max(choice => choice.Holder.GetCombinedMinimumSize().Y) + 3;
        Vector2 fullest = new(Math.Max(pages.Max(entry => entry.Page.GetCombinedMinimumSize().X), shades.Max(choice => choice.Holder.GetCombinedMinimumSize().X)), pages.Max(entry => entry.Page.GetCombinedMinimumSize().Y) + spread);

        foreach ((_, Control page) in pages)
        {
            page.CustomMinimumSize = fullest;
        }

        Refresh();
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
        before = null;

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

    /// <summary>Shows and changes an attire, on the tab of it that was last showing.</summary>
    /// <param name="kind">The attire.</param>
    public void Wear(AttireKind kind)
    {
        Kind = kind;
        int page = Showing == 0 ? attirePage : Showing;
        Refresh();
        Show(kind != AttireKind.Combat && pages[page].Tab == helmetTab ? page - 1 : page);
        Changed?.Invoke(Attires);
    }

    /// <summary>Draws again by chance every part of the look that is not locked, in every attire.</summary>
    public void Randomize()
    {
        Attires drawn = Appearances.Reroll(Random.Shared, Attires, Locked, Known, !MatchesBody);

        // The attires that are not drawn again still have to suit a body that was.
        if (MatchesBody && drawn.Warm.Body != Attires.Warm.Body)
        {
            Attires matched = drawn.Matched();
            drawn = drawn with { Cold = Known.Contains(AttireKind.Cold) ? drawn.Cold : matched.Cold, Combat = Known.Contains(AttireKind.Combat) ? drawn.Combat : matched.Combat };
        }

        Update(drawn);
    }

    /// <summary>Turns keeping to what suits the body on or off. Turning it on changes what does not suit, which turning it straight off again puts back.</summary>
    public void ToggleMatch()
    {
        MatchesBody = !MatchesBody;
        Matching?.Invoke(MatchesBody);
        Attires current = Attires;

        if (MatchesBody)
        {
            Update(current.Matched());
            before = current;
        }
        else
        {
            if (before is { } was && was.Warm.Body == current.Warm.Body)
            {
                Update(was);
            }

            before = null;
        }

        Refresh();
    }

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

    // Changing the body changes what no longer suits it, and changing straight back puts that back as it was.
    private void Rebody(int value)
    {
        Attires current = Attires;
        BodyType body = (BodyType)value;
        Attires next;

        if (before is { } was && was.Warm.Body == body)
        {
            next = was;
        }
        else
        {
            next = current.With(Kind, Look with { Body = body });
            next = MatchesBody ? next.Matched() : next;
        }

        Update(next);
        before = current;
    }

    // The body types what is offered has to suit.
    private Presentation Shown(Appearance look)
        => MatchesBody ? look.Body.Shown : Presentation.Both;

    // The way something just put on is first worn.
    private Choices Usual(IVariantSet set)
        => set.Fitted(Choices.Usual, Shown(Look), Kind.Concept);

    private void Become(Attires attires)
    {
        Attires = attires;
        Refresh();
        Changed?.Invoke(Attires);
    }

    private void Show(int index)
    {
        // The body's tab is always shown, so it tells whether a gamepad or the keys are walking the buttons.
        bool pad = pages[0].Tab.FocusMode == FocusModeEnum.All;
        Showing = index;
        attirePage = index > 0 ? index : attirePage;
        everyAttire.Visible = index == 0;
        attirePages.Visible = index > 0;

        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Page.Visible = i == index;
            pages[i].Tab.ThemeTypeVariation = i == index ? "TabSelected" : "Tab";
        }

        Mark();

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
        Button tab = Heading(tabs, "Tab_" + title, title, () => Show(index));

        VBoxContainer page = ui.Column(2);
        choices.AddChild(page);
        pages.Add((tab, page));
        return page;
    }

    // The buttons under the preview: turn it one way, leave it turning by itself or not, turn it the other way.
    private HBoxContainer Turntable()
    {
        IUiKit ui = services.Ui;
        HBoxContainer row = ui.Row(2);
        row.Alignment = BoxContainer.AlignmentMode.Center;
        Button left = ui.IconButton("ui_turn_left", "Rotate Left", () => preview.Rotate(1));
        left.Name = "Rotate_Left";
        Button spin = ui.IconButton("ui_spin", "Auto Rotate", () => preview.Turning = !preview.Turning);
        spin.Name = "Rotate_Auto";
        spin.ToggleMode = true;
        Button right = ui.IconButton("ui_turn_right", "Rotate Right", () => preview.Rotate(-1));
        right.Name = "Rotate_Right";

        foreach (Button button in (ReadOnlySpan<Button>)[left, spin, right])
        {
            button.CustomMinimumSize = new Vector2(16, 13);
            button.IconAlignment = HorizontalAlignment.Center;
            row.AddChild(button);
        }

        lines.Add([row]);
        refreshers.Add(() => spin.SetPressedNoSignal(preview.Turning));
        return row;
    }

    private Button Heading(HBoxContainer row, string name, string title, Action pressed)
    {
        IUiKit ui = services.Ui;
        Button tab = ui.Button(title, pressed);
        tab.Name = name;
        tab.ThemeTypeVariation = "Tab";
        tab.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        ui.Letter(tab, 7);
        row.AddChild(tab);
        return tab;
    }

    // The attires stand apart from the body on the top line, as each has choices of its own.
    private void AttireTabs(HBoxContainer row)
    {
        row.AddChild(new Control { CustomMinimumSize = new Vector2(4, 0) });

        foreach (AttireKind kind in Known)
        {
            AttireKind chosen = kind;
            attireTabs.Add((Heading(row, "Attire_" + kind, Known.Count > 1 ? kind.Title : "Attire", () => Wear(chosen)), kind));
        }
    }

    // Marks the attire whose tabs are showing.
    private void Mark()
    {
        foreach ((Button tab, AttireKind kind) in attireTabs)
        {
            tab.ThemeTypeVariation = Showing > 0 && Kind == kind ? "TabSelected" : "Tab";
        }
    }

    private VBoxContainer Sidebar()
    {
        IUiKit ui = services.Ui;
        VBoxContainer side = ui.Column(3);
        PanelContainer window = ui.Well();
        window.AddChild(preview);
        side.AddChild(window);
        side.AddChild(Turntable());

        Button random = ui.IconButton("ui_random", "Randomize", Randomize);
        random.Name = "Randomize";

        if (called is not null)
        {
            // The label stands over the box, which needs the whole width for the longest name.
            VBoxContainer who = ui.Column(1);
            side.AddChild(who);
            HBoxContainer line = ui.Row(2);
            who.AddChild(line);
            Label label = ui.Text("Name", 7);
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            label.SizeFlagsVertical = SizeFlags.ShrinkEnd;
            line.AddChild(label);
            line.AddChild(random);
            name = new LineEdit { Name = "CharacterName", Text = called, MaxLength = 16, SizeFlagsHorizontal = SizeFlags.ExpandFill, SelectAllOnFocus = true }.ShutMenuOnBack();
            name.TextSubmitted += _ => name.ReleaseFocus();
            who.AddChild(name);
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

        // Colors open under a block that is gone, as with the colour of a ribbon taken off, are put away.
        if (opened is { } gone && !(gone.Button.Visible && gone.Row.Visible))
        {
            opened = null;
            Refresh();
            return;
        }

        foreach (Shades choice in shades)
        {
            choice.Holder.Visible = opened?.Shades == choice;
        }

        if (IsInsideTree())
        {
            Link();
        }
    }

    // The engine walks to the nearest button in a direction, which with two pickers in a line and tabs across the top it does not do in line, so the buttons of each line are linked to each other.
    private void Link()
    {
        // Swatches that are not offered close up the grid, so its lines are only known now.
        IEnumerable<List<Control>> palettes = shades.SelectMany(choice => new List<Control>([choice.Padlock, .. choice.Swatches.Where(swatch => swatch.Visible)])
            .Select((button, index) => (button, line: Math.Max(0, index - 1) / choice.Columns))
            .GroupBy(entry => entry.line, entry => entry.button)
            .Select(group => group.ToList()));

        foreach (List<Control> line in lines.Concat(palettes))
        {
            List<BaseButton> buttons = [.. line.SelectMany(item => item is BaseButton button ? [button] : item.FindChildren("*", nameof(BaseButton), true, false).OfType<BaseButton>()).Where(InView)];

            foreach (BaseButton button in line.SelectMany(item => item is BaseButton single ? [single] : item.FindChildren("*", nameof(BaseButton), true, false).OfType<BaseButton>()))
            {
                button.FocusNeighborLeft = new NodePath();
                button.FocusNeighborRight = new NodePath();
            }

            for (int index = 0; index < buttons.Count; index++)
            {
                if (index > 0)
                {
                    buttons[index].FocusNeighborLeft = buttons[index].GetPathTo(buttons[index - 1]);
                }

                if (index < buttons.Count - 1)
                {
                    buttons[index].FocusNeighborRight = buttons[index].GetPathTo(buttons[index + 1]);
                }
            }
        }
    }

    // Whether it is shown but for the page it is on, which may be turned away from.
    private bool InView(Control control)
    {
        for (Node? node = control; node is Control found && !pages.Any(entry => entry.Page == found); node = node.GetParent())
        {
            if (!found.Visible)
            {
                return false;
            }
        }

        return true;
    }

    // One row holds one choice: the padlock that keeps it when randomizing, if it has one, and its name.
    private HBoxContainer Row(Container page, string label, AppearancePart? part, string id)
    {
        IUiKit ui = services.Ui;
        HBoxContainer row = ui.Row(2);
        row.Name = id;
        page.AddChild(row);
        rows.Add(row);
        lines.Add([row]);

        if (part is { } locking)
        {
            Button padlock = Padlock(id + "_Lock", locking);
            row.AddChild(padlock);
            refreshers.Add(() => Lock(padlock, locking, label));
        }
        else
        {
            row.AddChild(new Control { CustomMinimumSize = new Vector2(10, 0) });
        }

        Label title = ui.Text(Titled(label), 7);
        title.CustomMinimumSize = new Vector2(labelWidth, 0);
        title.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(title);
        return row;
    }

    private Button Padlock(string name, AppearancePart part)
    {
        Button padlock = services.Ui.Button("", () => Toggle(part));
        padlock.Name = name;
        padlock.CustomMinimumSize = new Vector2(10, 11);
        padlock.IconAlignment = HorizontalAlignment.Center;
        padlock.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        StyleBoxFlat hover = new() { BgColor = new Color(1, 1, 1, 0.3f) };

        foreach ((string state, StyleBox box) in (ReadOnlySpan<(string, StyleBox)>)[("normal", new StyleBoxEmpty()), ("hover", hover), ("pressed", hover), ("disabled", new StyleBoxEmpty())])
        {
            padlock.AddThemeStyleboxOverride(state, box);
        }

        return padlock;
    }

    private void Lock(Button padlock, AppearancePart part, string named)
    {
        bool kept = Locked.HasFlag(part);
        padlock.Icon = services.Art.Get(kept ? "ui_lock" : "ui_unlock");
        padlock.TooltipText = Titled(kept ? $"{named} locked" : $"Lock {named}");
    }

    // The picker: arrows that step to the one before and the one after, either side of a box that holds the entry chosen and the blocks of its colors.
    private Picker Stepper(HBoxContainer row, string key, Action<int> step)
    {
        IUiKit ui = services.Ui;
        Button previous = ui.Button("<", () => step(-1));
        previous.Name = key + "_Previous";
        ui.Letter(previous, 7);
        row.AddChild(previous);
        PanelContainer box = ui.Well();
        box.ThemeTypeVariation = "Entry";
        box.CustomMinimumSize = new Vector2(entryWidth, 0);
        row.AddChild(box);
        HBoxContainer entry = ui.Row(2);
        entry.Name = "Entry";
        entry.Alignment = BoxContainer.AlignmentMode.Center;
        box.AddChild(entry);
        Label value = ui.Text("", 7);
        value.Name = "Value";
        value.VerticalAlignment = VerticalAlignment.Center;
        entry.AddChild(value);
        Button next = ui.Button(">", () => step(1));
        next.Name = key + "_Next";
        ui.Letter(next, 7);
        row.AddChild(next);
        return new Picker(row, entry, previous, value, next);
    }

    // A row that goes through the outfits, hairstyles or helmets the attire being changed offers, and no others.
    private Picker Offered(Container page, string label, AppearancePart part, IReadOnlyList<IVariantSet> sets, Func<Appearance, int> get, Func<Appearance, int, Appearance> set, bool combatOnly = false)
    {
        string key = label.Replace(' ', '_');
        HBoxContainer row = Row(page, label, part, key);

        // What is worn is always among them, so that stepping goes on from where it is.
        int[] Allowed()
            => [.. Enumerable.Range(0, sets.Count).Where(index => index == get(Look) || sets[index].Matches(Shown(Look), Kind.Concept) || (combatOnly && index == 0))];

        void Step(int by)
        {
            int[] allowed = Allowed();
            int at = Math.Max(0, Array.IndexOf(allowed, get(Look)));
            Update(set(Look, allowed[(at + by + allowed.Length) % allowed.Length]));
        }

        Picker picker = Stepper(row, key, Step);
        refreshers.Add(() => picker.Value.Text = Titled(sets[Math.Clamp(get(Look), 0, sets.Count - 1)].Name));
        return picker;
    }

    // When the helmet is worn: put on when a fight starts, or whenever the combat attire is.
    private void Mode(VBoxContainer page)
    {
        string[] names = ["In Fights", "Always"];
        Picker picker = Stepper(Row(page, "Worn", null, "Helmet_Mode"), "Helmet_Mode", by => Update((HelmetMode)(((int)Attires.Mode + by + names.Length) % names.Length)));
        refreshers.Add(() => picker.Value.Text = Titled(names[(int)Attires.Mode]));
    }

    private Picker Choice(Container page, string key, string label, AppearancePart part, IReadOnlyList<string> names, Func<Appearance, int> get, Action<int> put, Func<int, bool>? offered = null)
    {
        int[] Allowed()
            => [.. Enumerable.Range(0, names.Count).Where(option => option == get(Look) || (offered?.Invoke(option) ?? true))];

        Picker picker = Stepper(Row(page, label, part, key), key, by =>
        {
            int[] allowed = Allowed();
            put(allowed[(Array.IndexOf(allowed, get(Look)) + by + allowed.Length) % allowed.Length]);
        });
        refreshers.Add(() =>
        {
            picker.Value.Text = Titled(names[Math.Clamp(get(Look), 0, names.Count - 1)]);
            bool several = Allowed().Length > 1;
            picker.Previous.Disabled = !several;
            picker.Next.Disabled = !several;
        });
        return picker;
    }

    private void MatchToggle(HBoxContainer row)
    {
        Button toggle = services.Ui.Button("", ToggleMatch);
        toggle.Name = "MatchBody";
        toggle.ToggleMode = true;
        toggle.IconAlignment = HorizontalAlignment.Center;
        toggle.CustomMinimumSize = new Vector2(13, 11);
        row.AddChild(toggle);
        refreshers.Add(() =>
        {
            toggle.SetPressedNoSignal(MatchesBody);
            toggle.Icon = services.Art.Get(MatchesBody ? "ui_match" : "ui_unmatch");
            toggle.TooltipText = MatchesBody ? "Options Match Body" : "All Options";
        });
    }

    // One picker for each axis the outfit or hairstyle has, and room for as many as any has, so that the page keeps its height whatever is worn. Stepping skips the options that do not go with what is worn. An option with a part in the accent color shows its block.
    private void Axes(VBoxContainer page, string prefix, IReadOnlyList<IVariantSet> sets, Func<Appearance, IVariantSet> worn, Func<Appearance, Choices> get, Func<Appearance, Choices, Appearance> put, Shades? accent = null, Func<VariantEffects?, string?>? accented = null)
    {
        int slots = sets.Max(set => set.Axes.Count);

        for (int index = 0; index < slots; index++)
        {
            int slot = index;
            string spare = $"{prefix}_Axis_{slot}";
            HBoxContainer row = Row(page, "", null, spare);
            Label title = row.GetChild<Label>(1);
            Picker picker = Stepper(row, spare, by => Step(worn, get, put, slot, by));

            string? Accent()
            {
                IVariantSet set = worn(Look);
                return slot < set.Axes.Count ? accented?.Invoke(set.Axes[slot].Options[Math.Clamp(get(Look)[slot], 0, set.Axes[slot].Options.Count - 1)].Effects) : null;
            }

            Button? block = accent is null ? null : Block(picker, spare + "_Accent", accent, _ => Accent() ?? "Accent", _ => Accent() is not null);

            refreshers.Add(() =>
            {
                IVariantSet set = worn(Look);
                VariantAxis? axis = slot < set.Axes.Count ? set.Axes[slot] : null;
                string key = axis is null ? spare : $"{prefix}_{axis.Name.Replace(' ', '_')}";
                row.Visible = axis is not null;
                row.Name = key;
                picker.Previous.Name = key + "_Previous";
                picker.Next.Name = key + "_Next";
                block?.Name = key + "_Accent_Open";

                if (axis is null)
                {
                    return;
                }

                Choices choices = get(Look);
                title.Text = Titled(axis.Name);
                picker.Value.Text = Titled(axis.Options[Math.Clamp(choices[slot], 0, axis.Options.Count - 1)].Name);
                bool several = Allowed(set, choices, slot).Length > 1;
                picker.Previous.Disabled = !several;
                picker.Next.Disabled = !several;
            });
        }
    }

    // What an axis can be turned to now: what the attire offers, what suits the body and what goes with the rest of what is worn, and always what it is at.
    private int[] Allowed(IVariantSet set, Choices choices, int slot)
        => [.. Enumerable.Range(0, set.Axes[slot].Options.Count).Where(option => choices[slot] == option || ((set.Axes[slot].Options[option].Fit & Shown(Look)) != Presentation.None && set.Offers(slot, option, Kind.Concept) && set.Refusal(choices, slot, option) is null))];

    private void Step(Func<Appearance, IVariantSet> worn, Func<Appearance, Choices> get, Func<Appearance, Choices, Appearance> put, int slot, int by)
    {
        IVariantSet set = worn(Look);

        if (slot >= set.Axes.Count)
        {
            return;
        }

        Choices choices = get(Look);
        int[] allowed = Allowed(set, choices, slot);
        int at = Math.Max(0, Array.IndexOf(allowed, choices[slot]));
        Update(put(Look, choices.With(slot, allowed[(at + by + allowed.Length) % allowed.Length])));
    }

    // The room the box of a picker needs for the longest entry any can show, beside as many color blocks as any has.
    private float Widest()
    {
        Label probe = services.Ui.Text("", 7);
        AddChild(probe);
        Font font = probe.GetThemeFont("font");
        int size = probe.GetThemeFontSize("font_size");
        RemoveChild(probe);
        probe.Free();
        IEnumerable<IVariantSet> sets = [.. Wardrobe.Outfits, .. Wardrobe.Hairs, .. Wardrobe.Helmets];
        IEnumerable<string> entries = [.. Wardrobe.Bodies, .. Wardrobe.Beards, .. sets.Select(set => set.Name), .. sets.SelectMany(set => set.Axes).SelectMany(axis => axis.Options).Select(option => option.Name)];
        return Mathf.Ceil(entries.Max(entry => font.GetStringSize(Titled(entry), HorizontalAlignment.Left, -1, size).X)) + 40;
    }

    // Every word begins with a capital, hyphened ones too.
    private string Titled(string words)
        => new([.. words.Select((letter, index) => index == 0 || words[index - 1] is ' ' or '-' ? char.ToUpperInvariant(letter) : letter)]);

    // The colors of one part of the look, shut until one of its blocks is pressed, and then shown under that block's row with the padlock that keeps the color. Those a masculine body is not offered are left out while matching.
    private Shades Colored(Picker home, string key, AppearancePart part, IReadOnlyList<string> colors, Func<Appearance, int> get, Func<Appearance, int, Appearance> set, IReadOnlyList<int>? feminine = null)
    {
        IUiKit ui = services.Ui;
        HBoxContainer holder = ui.Row(2);
        holder.Name = key + "_Choices";
        home.Row.GetParent().AddChild(holder);
        Button padlock = Padlock(key + "_Lock", part);
        holder.AddChild(padlock);

        // Keeps the colors in line with the pickers above them.
        holder.AddChild(new Control { CustomMinimumSize = new Vector2(labelWidth, 0) });
        GridContainer grid = new() { Columns = Math.Min(12, colors.Count) };
        grid.AddThemeConstantOverride("h_separation", 2);
        grid.AddThemeConstantOverride("v_separation", 2);
        holder.AddChild(grid);
        List<Button> swatches = [];
        Shades made = new(holder, part, colors, get, padlock, swatches, grid.Columns);
        shades.Add(made);

        for (int index = 0; index < colors.Count; index++)
        {
            int value = index;
            Color color = Color.FromHtml(colors[index]);
            Button swatch = ui.Button("", () => Update(set(Look, value)));
            swatch.Name = $"{key}_{index}";
            swatch.CustomMinimumSize = new Vector2(11, 11);
            grid.AddChild(swatch);
            swatches.Add(swatch);
            refreshers.Add(() =>
            {
                swatch.Visible = get(Look) == value || Shown(Look) != Presentation.Masculine || feminine?.Contains(value) != true;
                swatch.TooltipText = Named(made);
                Paint(swatch, color, get(Look) == value);
            });
        }

        refreshers.Add(() => Lock(padlock, part, Named(made)));

        return made;
    }

    // What the colors are of, which goes by the block that opened them.
    private string Named(Shades choice)
        => opened is { } block && block.Shades == choice ? Titled(block.Title(Look)) : "Color";

    // A small square of the color chosen, beside a picker's entry.
    private Button Block(Picker picker, string key, Shades choice, Func<Appearance, string> title, Func<Appearance, bool>? shown = null)
    {
        ColorBlock? made = null;
        Button button = services.Ui.Button("", () => Open(made!));
        button.Name = key + "_Open";
        button.CustomMinimumSize = new Vector2(9, 9);
        button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        picker.Entry.AddChild(button);
        made = new ColorBlock(button, picker.Row, choice, title);

        refreshers.Add(() =>
        {
            int chosen = Math.Clamp(choice.Get(Look), 0, choice.Colors.Count - 1);
            button.Visible = shown?.Invoke(Look) ?? true;
            button.TooltipText = Titled($"{title(Look)}{(Locked.HasFlag(choice.Part) ? ", locked" : "")}");
            Paint(button, Color.FromHtml(choice.Colors[chosen]), opened == made);
        });

        return button;
    }

    // Opens a block's colors under its row, or shuts them; whatever else was open is shut.
    private void Open(ColorBlock block)
    {
        opened = opened == block ? null : block;

        if (opened is not null)
        {
            Node page = block.Row.GetParent();
            block.Shades.Holder.GetParent().RemoveChild(block.Shades.Holder);
            page.AddChild(block.Shades.Holder);
            page.MoveChild(block.Shades.Holder, block.Row.GetIndex() + 1);
        }

        Refresh();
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

    /// <summary>The parts of a picker's row.</summary>
    private sealed record Picker(HBoxContainer Row, HBoxContainer Entry, Button Previous, Label Value, Button Next);

    /// <summary>The colors of one part of the look and the row that shows them when open.</summary>
    private sealed record Shades(HBoxContainer Holder, AppearancePart Part, IReadOnlyList<string> Colors, Func<Appearance, int> Get, Button Padlock, IReadOnlyList<Button> Swatches, int Columns);

    /// <summary>A color block beside a picker's entry: its row, the colors it opens and what they color.</summary>
    private sealed record ColorBlock(Button Button, HBoxContainer Row, Shades Shades, Func<Appearance, string> Title);
}
