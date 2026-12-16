namespace Markwardt.TownSim;

/// <summary>What is always on screen: the time of day, hotbar, bars, messages and chat.</summary>
internal sealed partial class Hud(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private readonly List<SlotButton> slots = [];
    private readonly ProgressBar health = new();
    private readonly ProgressBar energy = new();
    private readonly List<Control> gauges = [];
    private readonly List<(Label Label, float Left, float Width, bool Said)> toasts = [];
    private readonly List<(Control Board, Label Label, string Item, int Count, float Left)> pickups = [];
    private readonly Dictionary<string, int> carried = [];
    private BoxContainer gained = null!;
    private readonly List<string> unsent = [];
    private bool counted;
    private VBoxContainer messages = null!;
    private TextureRect dial = null!;
    private Label hint = null!;
    private Label marking = null!;
    private Label clock = null!;
    private Label banner = null!;
    private Label named = null!;
    private float namedSeconds;
    // How far down the screen the messages may reach while a talk's panel is below them.
    private readonly float talkingFoot = 68;
    private readonly float talkingWidth = 180;
    // Narrower than this, a message runs to a word or two a line; narrower than a sliver, to a letter.
    private readonly float readableWidth = 120;
    private readonly float sliver = 40;
    private string namedItem = "";
    private int selected = -1;
    private bool stowed;
    private PanelContainer toolbar = null!;
    private bool raised;
    private LineEdit chat = null!;
    private float bannerSeconds;
    private PanelContainer recap = null!;
    private VBoxContainer recapLines = null!;
    private float recapSeconds;

    /// <summary>Gets or sets a value indicating whether a menu or a talk is over the screen, which puts away the hotbar.</summary>
    public bool Covered { get; set; }

    /// <summary>Gets or sets the words that say which key shows or hides the tile marker, or empty where there is none to offer.</summary>
    public string MarkerHint { get; set; } = "";

    /// <summary>Gets or sets a value indicating whether a menu page is open.</summary>
    public bool Paged { get; set; }

    /// <summary>Gets or sets a value indicating whether a talk's panel lies over the foot of the screen.</summary>
    public bool Talking { get; set; }

    /// <summary>Gets or sets a value indicating whether a line is being reeled in, whose panel stands beside the middle of the screen.</summary>
    public bool Reeling { get; set; }

    /// <summary>Gets or sets how much of the foot of the screen a talk's panel lies over.</summary>
    public float Under { get; set; }

    /// <summary>Gets or sets where the left edge of a page or board in the middle of the screen lies, which the news keeps clear of, or 0 when there is none.</summary>
    public float Beside { get; set; }

    /// <summary>Gets a value indicating whether a chat line is being typed.</summary>
    public bool IsTyping => chat.Visible;

    /// <summary>Gets or sets a value indicating whether the toolbar rides at the top of the screen, out of the way of a farmer near the bottom of it.</summary>
    public bool Raised
    {
        get => raised;
        set
        {
            if (raised != value)
            {
                raised = value;
                Arrange();
            }
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Theme = ui.Theme;

        dial = ui.Picture(services.Art.Get("ui_morning"), new Vector2(16, 16));
        dial.Name = "TimeOfDay";
        Pin(dial, 1, 0, new Vector2(-20, 4), new Vector2(16, 16));

        banner = ui.Banner();
        Pin(banner, 0.5f, 0, new Vector2(-160, 4), new Vector2(320, 0));
        banner.GrowHorizontal = GrowDirection.Both;

        recap = ui.Plank();
        recapLines = ui.Column(2);
        recap.AddChild(recapLines);
        recap.MouseFilter = MouseFilterEnum.Ignore;
        recap.Visible = false;
        Pin(recap, 1, 0, new Vector2(-4, 46), Vector2.Zero);
        recap.GrowHorizontal = GrowDirection.Begin;

        messages = ui.Column(1);
        messages.Alignment = BoxContainer.AlignmentMode.End;
        messages.MouseFilter = MouseFilterEnum.Ignore;
        Pin(messages, 0, 1, new Vector2(5, -150), new Vector2(260, 100));
        // More than the box holds piles up into the screen, not down under the hotbar.
        messages.GrowVertical = GrowDirection.Begin;

        gained = new BoxContainer { Vertical = true, Alignment = BoxContainer.AlignmentMode.End, MouseFilter = MouseFilterEnum.Ignore };
        gained.AddThemeConstantOverride("separation", 1);
        Pin(gained, 0, 1, new Vector2(5, -42), new Vector2(104, 39));

        toolbar = ui.Plank();
        HBoxContainer row = ui.Row(0);
        toolbar.AddChild(row);

        for (int index = 0; index < 12; index++)
        {
            int slot = index;
            SlotButton button = new(true);
            button.Pressed += () => send(new PlayerCommand { Kind = CommandKind.Select, Number = slot });
            slots.Add(button);
            row.AddChild(button);
        }

        Pin(toolbar, 0.5f, 1, new Vector2(-102, -31), new Vector2(204, 28));

        Bar(health, new Color(0.85f, 0.25f, 0.25f), new Vector2(-32, -76), "HP", "heart");
        Bar(energy, new Color(0.5f, 0.8f, 0.3f), new Vector2(-16, -76), "EN", "ui_energy");

        hint = Outlined(ui.Text("", 7, new Color(1, 0.95f, 0.7f)));
        hint.HorizontalAlignment = HorizontalAlignment.Center;
        Pin(hint, 0.5f, 1, new Vector2(-120, -44), new Vector2(240, 12));

        marking = Outlined(ui.Text("", 7, new Color(0.8f, 0.95f, 1)));
        marking.HorizontalAlignment = HorizontalAlignment.Right;
        Pin(marking, 1, 1, new Vector2(-154, -44), new Vector2(150, 12));

        clock = Outlined(ui.Text("", 8, new Color(1, 0.9f, 0.5f)));
        clock.HorizontalAlignment = HorizontalAlignment.Center;
        Pin(clock, 0.5f, 1, new Vector2(-120, -58), new Vector2(240, 12));

        named = Outlined(ui.Text("", 7, ui.Light));
        named.Name = "HeldName";
        named.HorizontalAlignment = HorizontalAlignment.Center;
        named.Visible = false;
        Pin(named, 0.5f, 1, new Vector2(-120, -44), new Vector2(240, 12));

        chat = new LineEdit { Visible = false, PlaceholderText = "Say something to the others...", MaxLength = 120 }.ShutMenuOnBack();
        chat.TextSubmitted += text =>
        {
            send(new PlayerCommand { Kind = CommandKind.Chat, Text = text });
            CloseChat();
        };
        Pin(chat, 0, 1, new Vector2(5, -50), new Vector2(220, 14));
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // News waits for an open page or board to be shut, rather than peek out from behind it.
        bool hidden = Paged || Beside > 0 || Reeling || (Talking && Crowded());
        bannerSeconds -= hidden ? 0 : (float)delta;
        banner.Visible = bannerSeconds > 0 && !hidden;

        foreach (Control gauge in gauges)
        {
            // A wide page reaches over the bars, and half a bar would only peek out from behind it.
            gauge.Visible = !(Paged && Beside > 0 && Size.X - Beside > gauge.Position.X);
        }

        recapSeconds = MathF.Max(0, recapSeconds - (float)delta);
        // The board of the day gone steps aside for any page that is opened over it.
        recap.Visible = recapSeconds > 0 && !Covered;
        // Long news hangs further down than the board starts.
        recap.OffsetTop = recap.OffsetBottom = banner.Visible ? MathF.Max(46, banner.OffsetTop + banner.Size.Y + 2) : 46;
        recap.Modulate = Colors.White with { A = Math.Clamp(recapSeconds, 0, 1) };
        // A race's clock takes the newest messages' line. A talk's panel lies over the foot of the screen, so news is read at the top until it ends, above the name tab of a tall one.
        messages.OffsetBottom = Talking ? MathF.Min(talkingFoot, Size.Y - Under - 2) - Size.Y : clock.Visible ? -59 : chat.Visible ? -53 : -46;
        // What was just picked up would only peek out from behind a page.
        gained.Visible = !chat.Visible && !Paged && !Talking;
        // With the hotbar put away for a board, what is typed goes where it was, under the board rather than behind it.
        chat.OffsetTop = Beside > 0 ? -18 : -50;
        chat.OffsetBottom = chat.OffsetTop + 14;
        float room = Beside > 0 ? Beside - messages.OffsetLeft - 3 : Talking || Reeling ? talkingWidth : float.MaxValue;
        // Nor does the news run under the board of the day gone.
        room = recap.Visible ? MathF.Min(room, recap.Position.X - messages.OffsetLeft - 3) : room;
        PlaceName((float)delta);

        for (int index = toasts.Count - 1; index >= 0; index--)
        {
            (Label label, float left, float width, bool said) = toasts[index];
            left -= (float)delta;
            toasts[index] = (label, left, width, said);
            // Those talking, a page and the board of a game stand in the middle, so the news keeps to its own side of them, but what someone says is laid over the edge rather than squeezed past reading.
            bool over = width > room && (room < sliver || (said && room < readableWidth));
            label.CustomMinimumSize = new Vector2(MathF.Min(width, over ? talkingWidth : room), 0);
            label.ZIndex = over ? 3 : 0;
            label.Modulate = Colors.White with { A = Math.Clamp(left, 0, 1) };

            if (left <= 0)
            {
                label.QueueFree();
                toasts.RemoveAt(index);
            }
        }

        TrimToasts();

        for (int index = pickups.Count - 1; index >= 0; index--)
        {
            (Control board, Label label, string item, int count, float left) = pickups[index];
            // What is picked up in a talk is still news once it is over.
            left -= Talking ? 0 : (float)delta;
            pickups[index] = (board, label, item, count, left);
            board.Modulate = Colors.White with { A = Math.Clamp(left * 2, 0, 1) };

            if (left <= 0)
            {
                board.QueueFree();
                pickups.RemoveAt(index);
            }
        }
    }

    /// <summary>Starts typing a chat line.</summary>
    public void OpenChat()
    {
        chat.Visible = true;
        chat.GrabFocus();
        // Focus alone does not start the typing while a direction key is held.
        chat.Edit();
        Refill();
    }

    /// <summary>Stops typing.</summary>
    /// <param name="keep">Whether what was typed is wanted the next time, as when the game takes the keys away rather than the player dropping the line.</param>
    public void CloseChat(bool keep = false)
    {
        if (keep && chat.Text.Length > 0)
        {
            unsent.Insert(0, chat.Text);
        }

        chat.Clear();
        chat.ReleaseFocus();
        chat.Visible = false;
    }

    /// <summary>Puts a chat line that was not sent back in the chat box, or keeps it until the box is next empty.</summary>
    /// <param name="line">What was typed.</param>
    public void Restore(string line)
    {
        unsent.Add(line);

        if (chat.Visible)
        {
            Refill();
        }
    }

    /// <summary>Shows a short message.</summary>
    /// <param name="text">The message.</param>
    /// <param name="said">Whether a player typed it, which keeps it wide enough to read beside a page.</param>
    public void Toast(string text, bool said = false)
    {
        Label label = services.Ui.Toast(text);
        messages.AddChild(label);
        toasts.Add((label, 6, label.CustomMinimumSize.X, said));

        while (toasts.Count > 7)
        {
            toasts[0].Label.QueueFree();
            toasts.RemoveAt(0);
        }
    }

    // The held item's name sits in the first free line above the hotbar, or under it while it rides at the top.
    private void PlaceName(float seconds)
    {
        namedSeconds = MathF.Max(0, namedSeconds - seconds);
        named.Visible = namedSeconds > 0 && !Covered && !chat.Visible;

        if (!named.Visible)
        {
            return;
        }

        named.Modulate = Colors.White with { A = Math.Clamp(namedSeconds * 2, 0, 1) };
        float top = raised ? (banner.Visible ? banner.Position.Y + banner.Size.Y + 1 : toolbar.OffsetBottom + 2)
            : clock.Visible ? -71
            : hint.Text.Length > 0 ? -57
            : -44;
        named.AnchorTop = named.AnchorBottom = raised ? 0 : 1;
        named.OffsetTop = top;
        named.OffsetBottom = top + 12;
        if (!raised)
        {
            messages.OffsetBottom = MathF.Min(messages.OffsetBottom, top - 1);
        }
    }

    // A tall talk leaves the news less room than the banner takes, which then waits until it is over.
    private bool Crowded()
        => toasts.Count > 0 && Size.Y + messages.OffsetBottom - messages.GetCombinedMinimumSize().Y < banner.OffsetTop + banner.Size.Y + 2;

    // The oldest messages make way where the pile would reach the banner or a raised hotbar. A new one is only measured once its words have been wrapped.
    private void TrimToasts()
    {
        if (toasts.Count < 2 || toasts[^1].Left > 5.9f)
        {
            return;
        }

        float top = 2;

        foreach (Control above in (Control[])[banner, toolbar])
        {
            if (above.Visible && (above != toolbar || raised))
            {
                top = MathF.Max(top, above.Position.Y + above.Size.Y + 2);
            }
        }

        while (toasts.Count > 1 && messages.GetCombinedMinimumSize().Y > Size.Y + messages.OffsetBottom - top)
        {
            messages.RemoveChild(toasts[0].Label);
            toasts[0].Label.QueueFree();
            toasts.RemoveAt(0);
        }
    }

    // Shown for a moment when another slot is picked or one is taken out again, as the slot's picture alone does not say what it is.
    private void NameHeld(PlayerState self)
    {
        string item = self.Held ?? "";

        if (self.Selected != selected || (stowed && !self.Stowed))
        {
            // The first look only sets the baseline.
            namedSeconds = selected >= 0 && item.Length > 0 ? 2 : 0;
            selected = self.Selected;
            namedItem = item;
            named.Text = item.Length > 0 ? services.Catalog.Items[item].Name : "";
        }
        else if (item != namedItem)
        {
            namedSeconds = 0;
        }

        stowed = self.Stowed;
    }

    // The prompts and timings keep to the bottom, closing the gap the toolbar leaves, and the banner drops below it.
    private void Arrange()
    {
        toolbar.AnchorTop = toolbar.AnchorBottom = raised ? 0 : 1;
        toolbar.OffsetTop = raised ? 4 : -31;
        toolbar.OffsetBottom = toolbar.OffsetTop + 28;
        hint.OffsetTop = raised ? -16 : -44;
        hint.OffsetBottom = hint.OffsetTop + 12;
        marking.OffsetTop = hint.OffsetTop;
        marking.OffsetBottom = hint.OffsetBottom;
        clock.OffsetTop = raised ? -30 : -58;
        clock.OffsetBottom = clock.OffsetTop + 12;
        banner.OffsetTop = banner.OffsetBottom = raised ? 36 : 4;
    }

    /// <summary>Shows a banner.</summary>
    /// <param name="text">The news.</param>
    public void Announce(string text)
    {
        banner.Text = text;
        float width = banner.GetThemeFont("font").GetStringSize(text, HorizontalAlignment.Left, -1, services.Art.LetteringSize).X + 28;
        width = Math.Clamp(width, 90, 320);
        banner.OffsetLeft = -width / 2;
        banner.OffsetRight = width / 2;
        bannerSeconds = 6;
        Toast(text);
    }

    /// <summary>Shows for a while what was done in the day just ended.</summary>
    /// <param name="lines">A picture and a line for each thing, none of which shows nothing.</param>
    public void Recap(IReadOnlyList<(string Icon, string Text)> lines)
    {
        if (lines.Count == 0)
        {
            return;
        }

        foreach (Node line in recapLines.GetChildren())
        {
            recapLines.RemoveChild(line);
            line.QueueFree();
        }

        IUiKit ui = services.Ui;
        recapLines.AddChild(ui.Text("Yesterday", 7, ui.Gold));

        foreach ((string icon, string text) in lines)
        {
            HBoxContainer row = ui.Row(3);
            row.AddChild(ui.Picture(services.Art.Get(icon), new Vector2(10, 10)));
            row.AddChild(ui.Text(text, 6, ui.Light));
            recapLines.AddChild(row);
        }

        recapSeconds = 10;
    }

    /// <summary>Brings everything up to date.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    /// <param name="prompt">What can be done here, or empty.</param>
    public void Refresh(GameState state, PlayerState self, string prompt)
    {
        dial.Texture = services.Art.Get(state.Dial);

        Gain(self);
        NameHeld(self);

        for (int index = 0; index < slots.Count; index++)
        {
            slots[index].Show(self.Inventory[index], services.Catalog, services.Art, self.Selected == index && !self.Stowed, self.Inventory[index] is { } held ? self.SettingOf(services.Catalog, held.Item) : null);
        }

        health.MaxValue = self.MaxHealth;
        health.Value = self.Health;
        energy.MaxValue = self.MaxEnergy;
        energy.Value = self.Energy;
        hint.Text = prompt;
        // The prompt would peek out from behind what is being typed.
        hint.Visible = !chat.Visible;
        marking.Text = MarkerHint;
        marking.Visible = MarkerHint.Length > 0 && !chat.Visible && !Covered;
        string timing = self.Dash is { } run ? $"{(run.Next == run.Flags.Count - 1 ? "Back to the post" : $"Flag {run.Next + 1} of {run.Flags.Count - 1}")}   {self.DashSeconds:0.0}s   Gold {run.Gold:0.0}s"
            : self.Map == "arena" ? Bout(state)
            : state.Supper.Running ? Service(state, self)
            : state.Seek.Running ? Seeking(state, self)
            : services.Catalog.Vehicle(self.Driving) is { Fuel: > 0 } ? $"Boiler {self.Steam}   Coal {self.Inventory.CountOf("coal")}"
            : "";
        clock.Visible = timing.Length > 0;
        // Nor may the timer be hidden under it: it moves along until the chat box closes.
        clock.OffsetLeft = chat.Visible ? -10 : -120;
        clock.OffsetRight = clock.OffsetLeft + 240;
        clock.Text = timing;

        // A menu has its own pack to show, and the hotbar would only peek out from under it.
        toolbar.Visible = !Covered;
        dial.Visible = !Paged;
    }

    // How a game of hide and seek stands, and how near this farmer is to whoever is hidden.
    private string Seeking(GameState state, PlayerState self)
    {
        SeekState seek = state.Seek;

        if (seek.Count > 0)
        {
            return $"Hide and seek! No peeking... {MathF.Ceiling(seek.Count):0}";
        }

        string warmth = seek.Warmth(self.Map, self.X, self.Y) switch { 4 => "Hot!", 3 => "Warm", 2 => "Cool", 1 => "Cold", _ => "Nobody hides here" };
        return $"Found {seek.Found} of {seek.Total}   {warmth}";
    }

    // Never over what is being typed.
    private void Refill()
    {
        if (chat.Text.Length == 0 && unsent.Count > 0)
        {
            chat.Text = unsent[0];
            chat.CaretColumn = chat.Text.Length;
            unsent.RemoveAt(0);
        }
    }

    // What is in the pack is compared from one refresh to the next, so that anything gained, from any source, is shown as a pickup; the first look only sets the baseline.
    private void Gain(PlayerState self)
    {
        Dictionary<string, int> now = [];

        foreach (ItemStack stack in self.Inventory.OfType<ItemStack>())
        {
            now[stack.Item] = now.GetValueOrDefault(stack.Item) + stack.Count;
        }

        if (counted)
        {
            foreach ((string item, int count) in now)
            {
                if (count > carried.GetValueOrDefault(item) && services.Catalog.Items.ContainsKey(item))
                {
                    Pickup(item, count - carried.GetValueOrDefault(item));
                }
            }
        }

        counted = true;
        carried.Clear();

        foreach ((string item, int count) in now)
        {
            carried[item] = count;
        }
    }

    private void Pickup(string item, int count)
    {
        int at = pickups.FindIndex(pickup => pickup.Item == item);
        int total = at >= 0 ? pickups[at].Count + count : count;
        string name = services.Catalog.Items[item].Name;
        string words = $"+{total} {name}";

        if (at >= 0)
        {
            pickups[at].Label.Text = words;
            pickups[at] = (pickups[at].Board, pickups[at].Label, item, total, 4);
            return;
        }

        PanelContainer board = services.Ui.Pickup(services.Art.Get("item_" + item), words, out Label label);
        board.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        gained.AddChild(board);
        pickups.Add((board, label, item, total, 4));

        while (pickups.Count > 2)
        {
            pickups[0].Board.QueueFree();
            pickups.RemoveAt(0);
        }
    }

    // How the supper is going, or that one is waiting for hands.
    private string Service(GameState state, PlayerState self)
    {
        SupperState supper = state.Supper;
        int waiting = supper.Diners.Count(diner => diner.Waiting);

        if (self.Map != "tavern_room")
        {
            return $"Supper is on at the tavern: {waiting} waiting";
        }

        return $"Supper {supper.Served}/{Math.Max(supper.Covers, supper.Arrived)} fed   Tips {supper.Tips}g";
    }

    // Where the bout stands, and what of it is still at risk.
    private string Bout(GameState state)
    {
        ArenaState bout = state.Arena;

        if (!bout.Running)
        {
            return state.World.Total("arena_best") is > 0 and int best ? $"Best wave {best}" : "Strike the gong to begin";
        }

        if (!bout.Fighting)
        {
            return bout.Countdown > 0 ? $"Wave {bout.Wave + 1} is coming   Pot {bout.Pot:N0}g" : $"Strike the gong for wave {bout.Wave + 1}   Pot {bout.Pot:N0}g";
        }

        string great = state.Enemies.FirstOrDefault(enemy => enemy.Id == bout.Champion) is { } champion
            ? $"   {services.Catalog.Enemies[champion.Kind].Name} {Math.Max(1, champion.Health * 100 / Math.Max(1, bout.ChampionHealth))}%"
            : "";
        return $"Wave {bout.Wave}   Foes {state.Enemies.Count(enemy => enemy.Map == "arena")}   Pot {bout.Pot:N0}g at stake{great}";
    }

    private Label Outlined(Label label)
    {
        if (!label.HasThemeColorOverride("font_color"))
        {
            label.AddThemeColorOverride("font_color", services.Ui.Light);
        }

        label.AddThemeColorOverride("font_outline_color", new Color(0.08f, 0.05f, 0.08f));
        label.AddThemeConstantOverride("outline_size", 3);
        label.MouseFilter = MouseFilterEnum.Ignore;
        return label;
    }

    private void Pin(Control control, float anchorX, float anchorY, Vector2 offset, Vector2 size)
    {
        AddChild(control);
        control.AnchorLeft = control.AnchorRight = anchorX;
        control.AnchorTop = control.AnchorBottom = anchorY;
        control.OffsetLeft = offset.X;
        control.OffsetTop = offset.Y;
        control.OffsetRight = offset.X + size.X;
        control.OffsetBottom = offset.Y + size.Y;
    }

    private void Bar(ProgressBar bar, Color color, Vector2 offset, string tooltip, string icon)
    {
        bar.ShowPercentage = false;
        bar.FillMode = (int)ProgressBar.FillModeEnum.BottomToTop;
        bar.TooltipText = tooltip;
        bar.SizeFlagsVertical = SizeFlags.Fill;
        bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = color });
        PanelContainer gauge = new() { Theme = services.Ui.Theme, ThemeTypeVariation = "Gauge" };
        VBoxContainer column = services.Ui.Column(2);
        gauge.AddChild(column);
        bar.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(bar);
        column.AddChild(services.Ui.Picture(services.Art.Get(icon), new Vector2(9, 9)));
        Pin(gauge, 1, 1, offset, new Vector2(15, 70));
        gauges.Add(gauge);
    }
}
