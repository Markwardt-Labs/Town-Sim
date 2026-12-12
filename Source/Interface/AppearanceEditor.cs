namespace Markwardt.TownSim;

/// <summary>The controls for choosing how a character looks, beside a preview that turns and plays their animations; it is used by the creator and by the wardrobe page.</summary>
/// <param name="services">What screens draw on.</param>
/// <param name="start">How the character looks now.</param>
/// <param name="confirm">The words on the button that accepts the look.</param>
/// <param name="back">What the Back button does, or null for a screen with no way back.</param>
internal sealed partial class AppearanceEditor(ScreenServices services, Appearance start, string confirm, Action? back = null) : HBoxContainer
{
    private readonly List<Action> refreshers = [];
    private readonly (string Label, string Animation)[] plays = [("Idle", "idle"), ("Walk", "walk"), ("Hoe", "hoe"), ("Axe", "axe"), ("Pickaxe", "pickaxe"), ("Water", "water"), ("Sword", "slash_a"), ("Bow", "bow"), ("Fishing", "cast"), ("Wave", "wave"), ("Sit", "sit"), ("Swim", "swim")];
    private readonly string[] genders = ["Feminine", "Masculine", "Neutral"];
    private readonly string[] builds = ["Slim", "Average", "Broad"];
    private CharacterPreview preview = null!;

    /// <summary>Gets or sets what is done with the look when it is accepted.</summary>
    public Action<Appearance>? Accepted { get; set; }

    /// <summary>Gets or sets what is told every time the look changes.</summary>
    public Action<Appearance>? Changed { get; set; }

    /// <summary>Gets the look as it is now.</summary>
    public Appearance Look { get; private set; } = Appearances.Grown(start);

    /// <summary>Gets the preview, which shows the look.</summary>
    public CharacterPreview Preview => preview;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        HBoxContainer columns = this;
        AddThemeConstantOverride("separation", 8);
        preview = new CharacterPreview(services) { Look = Look };
        columns.AddChild(Sidebar());

        VBoxContainer body = ui.Column(1);
        columns.AddChild(body);
        body.AddChild(ui.Text("Body", 8, ui.Heading));
        Toggles(body, "Gender", genders, look => (int)look.Gender, (look, value) => look with { Gender = (Gender)value });
        Toggles(body, "Build", builds, look => (int)look.Build, (look, value) => look with { Build = (Build)value });
        Swatches(body, "Skin", Wardrobe.SkinTones, 10, look => look.Skin, (look, value) => look with { Skin = value });
        Choice(body, "Hairstyle", Wardrobe.HairStyles, look => look.Hair, (look, value) => look with { Hair = value });
        Swatches(body, "Hair color", Wardrobe.HairColors, 8, look => look.HairColor, (look, value) => look with { HairColor = value });
        Swatches(body, "Eyes", Wardrobe.EyeColors, 8, look => look.Eyes, (look, value) => look with { Eyes = value });
        Choice(body, "Facial hair", Wardrobe.Beards, look => look.Beard, (look, value) => look with { Beard = value });

        VBoxContainer clothes = ui.Column(1);
        columns.AddChild(clothes);
        clothes.AddChild(ui.Text("Clothes", 8, ui.Heading));
        Choice(clothes, "Top", Wardrobe.Tops, look => look.Top, (look, value) => look with { Top = value });
        Swatches(clothes, "Top color", Wardrobe.ClothColors, 12, look => look.TopColor, (look, value) => look with { TopColor = value });
        Choice(clothes, "Bottom", Wardrobe.Bottoms, look => look.Bottom, (look, value) => look with { Bottom = value });
        Swatches(clothes, "Bottom color", Wardrobe.ClothColors, 12, look => look.BottomColor, (look, value) => look with { BottomColor = value });
        Choice(clothes, "Shoes", Wardrobe.Shoes, look => look.Shoes, (look, value) => look with { Shoes = value });
        Swatches(clothes, "Shoe color", Wardrobe.ClothColors, 12, look => look.ShoeColor, (look, value) => look with { ShoeColor = value });
        Choice(clothes, "Accessory", Wardrobe.Accessories, look => look.Accessory, (look, value) => look with { Accessory = value });

        Refresh();
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        // Within a menu, what stands around the editor may have the focus, which is left to the menu.
        if (GetViewport().GuiGetFocusOwner() is { } owner && !IsAncestorOf(owner))
        {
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

    /// <summary>Changes the look.</summary>
    /// <param name="next">The new look; a child's look is made a grown person's.</param>
    public void Update(Appearance next)
    {
        Look = Appearances.Grown(next);
        Refresh();
        Changed?.Invoke(Look);
    }

    private VBoxContainer Sidebar()
    {
        IUiKit ui = services.Ui;
        VBoxContainer side = ui.Column(3);
        PanelContainer window = ui.Well();
        window.AddChild(preview);
        side.AddChild(window);
        HBoxContainer turn = ui.Row(2);
        side.AddChild(turn);
        Button previous = ui.Button("<", () => Turn(-1));
        previous.Name = "Turn_Previous";
        turn.AddChild(previous);
        Button auto = ui.Button("Turn", () => preview.Turning = true);
        auto.Name = "Turn_Auto";
        auto.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        turn.AddChild(auto);
        Button next = ui.Button(">", () => Turn(1));
        next.Name = "Turn_Next";
        turn.AddChild(next);

        GridContainer animations = new() { Columns = 3 };
        animations.AddThemeConstantOverride("h_separation", 2);
        animations.AddThemeConstantOverride("v_separation", 2);
        side.AddChild(animations);

        foreach ((string label, string animation) in plays)
        {
            Button play = ui.Button(label, () =>
            {
                preview.Animation = animation;
                Refresh();
            });
            play.Name = "Play_" + animation;
            play.ToggleMode = true;
            play.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            animations.AddChild(play);
            refreshers.Add(() => play.SetPressedNoSignal(preview.Animation == animation));
        }

        HBoxContainer actions = ui.Row(2);
        side.AddChild(actions);
        Button random = ui.Button("Randomize", () => Update(Appearances.Pleasant(Random.Shared, [])));
        random.Name = "Randomize";
        random.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        actions.AddChild(random);
        Button done = ui.Button(confirm, () => Accepted?.Invoke(Look));
        done.Name = "Accept";
        done.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        actions.AddChild(done);

        if (back is not null)
        {
            Button leave = ui.Button("Back", back);
            leave.Name = "Back";
            side.AddChild(leave);
        }

        return side;
    }

    private void Turn(int step)
    {
        int[] ways = [(int)Direction.Down, (int)Direction.Right, (int)Direction.Up, (int)Direction.Left];
        int at = Math.Max(0, Array.IndexOf(ways, (int)preview.Facing));
        preview.Turning = false;
        preview.Facing = (Direction)ways[(at + step + ways.Length) % ways.Length];
    }

    private void Refresh()
    {
        preview.Look = Look;

        foreach (Action refresher in refreshers)
        {
            refresher();
        }
    }

    private void Toggles(VBoxContainer column, string label, string[] names, Func<Appearance, int> get, Func<Appearance, int, Appearance> set)
    {
        IUiKit ui = services.Ui;
        column.AddChild(ui.Text(label, 7));
        HBoxContainer row = ui.Row(2);
        column.AddChild(row);

        for (int index = 0; index < names.Length; index++)
        {
            int value = index;
            Button button = ui.Button(names[index], () => Update(set(Look, value)));
            button.Name = $"{label}_{names[index]}";
            button.ToggleMode = true;
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            row.AddChild(button);
            refreshers.Add(() => button.SetPressedNoSignal(get(Look) == value));
        }
    }

    private void Choice(VBoxContainer column, string label, IReadOnlyList<string> names, Func<Appearance, int> get, Func<Appearance, int, Appearance> set)
    {
        IUiKit ui = services.Ui;
        string id = label.Replace(' ', '_');
        HBoxContainer row = ui.Row(2);
        column.AddChild(row);
        Label title = ui.Text(label, 7);
        title.CustomMinimumSize = new Vector2(48, 0);
        row.AddChild(title);
        Button previous = ui.Button("<", () => Update(set(Look, (get(Look) + names.Count - 1) % names.Count)));
        previous.Name = id + "_Previous";
        row.AddChild(previous);
        Label value = ui.Text("", 7);
        value.CustomMinimumSize = new Vector2(66, 0);
        value.HorizontalAlignment = HorizontalAlignment.Center;
        row.AddChild(value);
        Button next = ui.Button(">", () => Update(set(Look, (get(Look) + 1) % names.Count)));
        next.Name = id + "_Next";
        row.AddChild(next);
        refreshers.Add(() => value.Text = names[Math.Clamp(get(Look), 0, names.Count - 1)]);
    }

    private void Swatches(VBoxContainer column, string label, IReadOnlyList<string> colors, int perRow, Func<Appearance, int> get, Func<Appearance, int, Appearance> set)
    {
        IUiKit ui = services.Ui;
        string id = label.Replace(' ', '_');
        column.AddChild(ui.Text(label, 7));
        GridContainer grid = new() { Columns = perRow };
        grid.AddThemeConstantOverride("h_separation", 2);
        grid.AddThemeConstantOverride("v_separation", 2);
        column.AddChild(grid);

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
