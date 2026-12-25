namespace Markwardt.TownSim;

/// <summary>What is always on screen: the time of day, current mission, hotbar, bars and chat.</summary>
internal sealed partial class Hud(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private readonly List<SlotButton> slots = [];
    private readonly TextureRect healthIcon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore };
    private readonly TextureRect roleIcon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Pass };
    private readonly TextureRect hungerIcon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore };
    private readonly List<(Label Label, float Left, float Width, float Word, bool Said)> toasts = [];
    private readonly float lineSeconds = 6;
    // A line that has been up this long has had its words wrapped, so the pile can be measured.
    private readonly float measuredSeconds = 5.9f;
    private readonly List<string> unsent = [];
    private readonly List<(Label Label, float Left)> notices = [];
    private VBoxContainer noticed = null!;
    private VBoxContainer messages = null!;
    private TextureRect dial = null!;
    private HBoxContainer vitals = null!;
    private HBoxContainer mealBuffs = null!;
    private HBoxContainer ailments = null!;
    private string shownAilments = "";
    private ColorRect fullBar = null!;
    private Control fullMeter = null!;
    private string shownBuffs = "";
    private Control markerKey = null!;
    private Control attireKey = null!;
    private readonly TextureRect attireIcon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore };
    private Label clock = null!;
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
    private PanelContainer mission = null!;
    private Control missionKey = null!;
    private Control missionSpacer = null!;
    private Label missionTitle = null!;
    private int missionAt = -1;
    private float missionSeconds;
    private bool missionShut;
    private readonly float missionWidth = 118;
    private readonly float missionMost = 190;
    private (string Title, int Digits) missionWords = ("", 1);
    private (string Title, int Digits, int Size) missionFitted = ("", 0, 0);
    private PanelContainer recap = null!;
    private VBoxContainer recapLines = null!;
    private float recapSeconds;

    /// <summary>Gets or sets a value indicating whether a menu or a talk is over the screen, which puts away the hotbar.</summary>
    public bool Covered { get; set; }

    /// <summary>Gets the part of the screen the mission panel and its key cap stand in; empty while neither shows.</summary>
    public Rect2 Mission => missionKey is not { Visible: true } ? default : mission.Visible ? mission.GetGlobalRect().Merge(missionKey.GetGlobalRect()) : missionKey.GetGlobalRect();

    /// <summary>Gets or sets a value indicating whether a held tool aims at a tile, which shows the key of the tile marker beside the hotbar.</summary>
    public bool Aiming { get; set; }

    /// <summary>Gets or sets a value indicating whether a gamepad is in use, whose buttons the key caps then name.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets what the tile marker's key does when it is clicked.</summary>
    public Action? MarkerToggled { get; set; }

    /// <summary>Gets or sets what is done when the part of the day is clicked, which is to ask which part of the day to move on to.</summary>
    public Action? MoveOnAsked { get; set; }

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

    /// <summary>Gets a value indicating whether the mission panel is folded away, leaving only its key.</summary>
    public bool MissionShut => missionShut;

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

        dial.MouseFilter = MouseFilterEnum.Stop;
        dial.MouseDefaultCursorShape = CursorShape.PointingHand;
        dial.GuiInput += pressed =>
        {
            if (pressed is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                MoveOnAsked?.Invoke();
                dial.AcceptEvent();
            }
        };

        mission = ui.Plank();
        mission.MouseFilter = MouseFilterEnum.Ignore;
        VBoxContainer missionBody = ui.Column(1);
        mission.AddChild(missionBody);
        HBoxContainer missionHead = ui.Row(3);
        missionSpacer = new Control { CustomMinimumSize = new Vector2(13, 13), MouseFilter = MouseFilterEnum.Ignore };
        missionHead.AddChild(missionSpacer);
        missionTitle = ui.Text("", 7, ui.Gold);
        missionTitle.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        missionTitle.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        missionTitle.CustomMinimumSize = new Vector2(missionWidth - 16, 0);
        missionHead.AddChild(missionTitle);
        missionBody.AddChild(missionHead);
        Pin(mission, 0, 0, new Vector2(4, 4), Vector2.Zero);

        missionKey = ui.KeyCap("");
        missionKey.Name = "MissionKey";
        missionKey.GuiInput += press =>
        {
            if (press is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                ToggleMission();
                missionKey.AcceptEvent();
            }
        };
        Pin(missionKey, 0, 0, new Vector2(10, 10), new Vector2(13, 13));

        recap = ui.Plank();
        recapLines = ui.Column(2);
        recap.AddChild(recapLines);
        recap.MouseFilter = MouseFilterEnum.Ignore;
        recap.Visible = false;
        Pin(recap, 1, 0, new Vector2(-4, 46), Vector2.Zero);
        recap.GrowHorizontal = GrowDirection.Begin;

        messages = ui.Column(1);
        messages.Name = "Messages";
        messages.Alignment = BoxContainer.AlignmentMode.End;
        messages.MouseFilter = MouseFilterEnum.Ignore;
        Pin(messages, 0, 1, new Vector2(5, -150), new Vector2(260, 100));
        // More than the box holds piles up into the screen, not down under the hotbar.
        messages.GrowVertical = GrowDirection.Begin;

        noticed = ui.Column(1);
        noticed.MouseFilter = MouseFilterEnum.Ignore;
        Pin(noticed, 0.5f, 0, new Vector2(-120, 4), new Vector2(240, 0));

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

        vitals = ui.Row(4);
        vitals.Name = "Vitals";
        vitals.MouseFilter = MouseFilterEnum.Ignore;
        vitals.GrowHorizontal = GrowDirection.Both;
        healthIcon.CustomMinimumSize = new Vector2(16, 20);
        hungerIcon.CustomMinimumSize = new Vector2(20, 20);
        roleIcon.CustomMinimumSize = new Vector2(16, 20);
        vitals.AddChild(roleIcon);
        vitals.AddChild(healthIcon);
        vitals.AddChild(hungerIcon);
        fullMeter = new Control { Name = "FullnessMeter", CustomMinimumSize = new Vector2(24, 20), MouseFilter = MouseFilterEnum.Ignore };
        fullMeter.AddChild(new ColorRect { Color = new Color("1c2a2e"), Position = new Vector2(0, 8), Size = new Vector2(24, 6), MouseFilter = MouseFilterEnum.Ignore });
        fullBar = new ColorRect { Color = new Color("d8803c"), Position = new Vector2(1, 9), Size = new Vector2(22, 4), MouseFilter = MouseFilterEnum.Ignore };
        fullMeter.AddChild(fullBar);
        vitals.AddChild(fullMeter);
        mealBuffs = ui.Row(3);
        mealBuffs.Name = "MealBuffs";
        mealBuffs.MouseFilter = MouseFilterEnum.Ignore;
        vitals.AddChild(mealBuffs);
        ailments = ui.Row(3);
        ailments.Name = "Ailments";
        ailments.MouseFilter = MouseFilterEnum.Ignore;
        vitals.AddChild(ailments);
        Pin(vitals, 0.5f, 1, new Vector2(0, -52), new Vector2(0, 20));

        markerKey = ui.KeyCap("");
        markerKey.Name = "MarkerKey";
        markerKey.Visible = false;
        markerKey.GuiInput += press =>
        {
            if (press is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                MarkerToggled?.Invoke();
                markerKey.AcceptEvent();
            }
        };
        Pin(markerKey, 0.5f, 1, new Vector2(108, -24), new Vector2(13, 13));

        attireKey = ui.KeyCap("");
        attireKey.Name = "AttireKey";
        Pin(attireKey, 0.5f, 1, new Vector2(-138, -24), new Vector2(13, 13));
        attireIcon.Name = "AttireIcon";
        Pin(attireIcon, 0.5f, 1, new Vector2(-122, -24), new Vector2(13, 13));

        clock = Outlined(ui.Text("", 8, new Color(1, 0.9f, 0.5f)));
        clock.HorizontalAlignment = HorizontalAlignment.Center;
        clock.GrowVertical = GrowDirection.Begin;
        Pin(clock, 0.5f, 1, new Vector2(-120, -44), new Vector2(240, 12));

        named = Outlined(ui.Text("", 7, ui.Light));
        named.Name = "HeldName";
        named.HorizontalAlignment = HorizontalAlignment.Center;
        named.Visible = false;
        Pin(named, 0.5f, 1, new Vector2(-120, -44), new Vector2(240, 12));

        chat = new LineEdit { Visible = false, PlaceholderText = "Say something...", MaxLength = 120 }.ShutMenuOnBack();
        chat.TextSubmitted += text =>
        {
            send(new PlayerCommand { Kind = CommandKind.Chat, Text = text });
            CloseChat();
        };
        Pin(chat, 0, 1, new Vector2(5, -50), new Vector2(180, 14));
        // Larger text makes the box taller, which it takes from above, clear of what stands under it.
        chat.GrowVertical = GrowDirection.Begin;
        NameKeys();
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        missionSeconds -= (float)delta;
        PlaceMission();

        recapSeconds = MathF.Max(0, recapSeconds - (float)delta);
        // The board of the day gone steps aside for any page that is opened over it.
        recap.Visible = recapSeconds > 0 && !Covered;
        // It stands under the notices where large text makes them reach down to it.
        recap.OffsetTop = recap.OffsetBottom = notices.Count > 0 ? MathF.Max(46, noticed.OffsetTop + noticed.GetCombinedMinimumSize().Y + 2) : 46;
        recap.Modulate = Colors.White with { A = Math.Clamp(recapSeconds, 0, 1) };
        // A race's clock takes the newest messages' line. A talk's panel lies over the foot of the screen, so news is read at the top until it ends, above the name tab of a tall one.
        // The vitals stand in the middle above the hotbar and may reach across to the left, so what is said and typed goes over them.
        bool lifted = vitals.Visible && !raised;
        // With the hotbar put away for a board, what is typed goes where it was, under the board rather than behind it.
        chat.OffsetTop = Beside > 0 ? -18 : lifted ? -68 : -50;
        chat.OffsetBottom = chat.OffsetTop + 14;
        float typed = chat.OffsetBottom - MathF.Max(14, chat.GetCombinedMinimumSize().Y) - 3;
        messages.OffsetBottom = Talking ? MathF.Min(talkingFoot, Size.Y - Under - 2) - Size.Y : clock.Visible && !raised ? clock.OffsetBottom - Tall(clock) - 1 : chat.Visible ? typed : lifted ? -53 : -46;
        float room = Beside > 0 ? Beside - messages.OffsetLeft - 3 : Talking || Reeling ? talkingWidth : float.MaxValue;
        // Nor does the news run under the board of the day gone.
        room = recap.Visible ? MathF.Min(room, recap.Position.X - messages.OffsetLeft - 3) : room;
        PlaceName((float)delta);
        PlaceNotices((float)delta);

        for (int index = toasts.Count - 1; index >= 0; index--)
        {
            (Label label, float left, float width, float word, bool said) = toasts[index];
            left -= (float)delta;
            toasts[index] = (label, left, width, word, said);
            // Those talking, a page and the board of a game stand in the middle, so the news keeps to its own side of them, but what someone says, or what would be broken inside a word, is laid over the edge rather than squeezed past reading.
            bool over = width > room && (room < MathF.Max(sliver, word) || (said && room < readableWidth));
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
    }

    /// <summary>Puts up a small notice at the top of the screen for a few seconds, naming something just learned.</summary>
    /// <param name="text">The words.</param>
    public void Notice(string text)
    {
        Label label = services.Ui.Toast(text);
        label.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        noticed.AddChild(label);
        notices.Add((label, 4));

        while (notices.Count > 4)
        {
            notices[0].Label.QueueFree();
            notices.RemoveAt(0);
        }
    }

    /// <summary>Folds the mission panel away, or opens it again.</summary>
    public void ToggleMission()
    {
        missionShut = !missionShut;
        mission.Visible = missionKey.Visible && !missionShut;
    }

    // Each cap shows what is pressed on whatever the player last used, which the settings may have changed.
    private void NameKeys()
    {
        foreach ((Control cap, string action) in (ReadOnlySpan<(Control, string)>)[(missionKey, "mission"), (markerKey, "tile_marker"), (attireKey, "combat_attire")])
        {
            Label label = Named(cap);
            string name = services.Controls.Cap(action, Pad);

            if (label.Text != name)
            {
                label.Text = name;
            }
        }

        // The mission panel is folded by its cap's place too, so one with nothing to name is only unseen.
        missionKey.SelfModulate = Colors.White with { A = Named(missionKey).Text.Length > 0 ? 1 : 0 };
    }

    private Label Named(Control cap)
        => cap.GetChild<Label>(0);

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

    /// <summary>Shows a chat line, a refusal or a warning about this machine for a moment. Words that are still showing are kept up longer rather than shown twice, unless a player typed them.</summary>
    /// <param name="text">The words.</param>
    /// <param name="said">Whether a player typed it, which keeps it wide enough to read beside a page.</param>
    /// <returns>Whether a new line went up.</returns>
    public bool Toast(string text, bool said = false)
    {
        int showing = said ? -1 : toasts.FindIndex(shown => !shown.Said && shown.Label.Text == text);

        if (showing >= 0)
        {
            toasts[showing] = toasts[showing] with { Left = MathF.Max(toasts[showing].Left, measuredSeconds) };
            return false;
        }

        Label label = services.Ui.Toast(text);
        messages.AddChild(label);
        Font font = label.GetThemeFont("font");
        float word = text.Split(' ').Max(part => font.GetStringSize(part, HorizontalAlignment.Left, -1, services.Art.TextSize).X) + label.GetThemeStylebox("normal").GetMinimumSize().X;
        toasts.Add((label, lineSeconds, label.CustomMinimumSize.X, word, said));

        while (toasts.Count > 7)
        {
            toasts[0].Label.QueueFree();
            toasts.RemoveAt(0);
        }

        return true;
    }

    // The keycap stays where it is whether the panel is open or not, so the panel is set down to put its own corner under it.
    private void PlaceMission()
    {
        if (!mission.Visible)
        {
            return;
        }

        Vector2 inside = missionSpacer.GlobalPosition - mission.GlobalPosition;
        mission.OffsetLeft = mission.OffsetRight = missionKey.OffsetLeft - inside.X;
        mission.OffsetTop = mission.OffsetBottom = missionKey.OffsetTop - inside.Y;
    }

    // The mission is read twice a second, since its count may come from a total that nothing else shows.
    private void ShowMission(GameState state)
    {
        int at = state.World.Mission < services.Catalog.Missions.Count ? state.World.Mission : -1;

        if (at >= 0 && (at != missionAt || missionSeconds <= 0))
        {
            MissionInfo info = services.Catalog.Missions[at];
            int done = Math.Min(services.Settlement.Progress(new SimContext(state, services.Catalog, Random.Shared), info), info.Target);
            missionTitle.Text = $"{info.Title} ({done}/{info.Target})";
            missionWords = (info.Title, $"{info.Target}".Length);
            missionSeconds = 0.5f;
        }

        FitMission();

        missionAt = at;
        missionKey.Visible = at >= 0 && !Covered;
        mission.Visible = missionKey.Visible && !missionShut;
    }

    // The panel is as wide as its words need, and wider for larger text. A title of more than one line takes the least width that keeps its lines and leaves the count beside the last word. The count is measured at its widest, so that the panel keeps its size as the count goes up.
    private void FitMission()
    {
        (string Title, int Digits, int Size) wanted = (missionWords.Title, missionWords.Digits, services.Art.TextSize);

        if (wanted == missionFitted)
        {
            return;
        }

        missionFitted = wanted;
        Font font = missionTitle.GetThemeFont("font");
        string count = new("0123456789".MaxBy(digit => Wide(font, digit.ToString())), wanted.Digits);
        string[] words = [.. wanted.Title.Split(' ', StringSplitOptions.RemoveEmptyEntries), $"({count}/{count})"];
        float most = MathF.Min(missionWidth * services.Art.Access.TextScale / 100f, missionMost) - 16;
        int lines = Wrapped(font, words, most).Lines;
        List<float> widths = [];

        for (int first = 0; first < words.Length; first++)
        {
            for (int last = first; last < words.Length; last++)
            {
                widths.Add(Wide(font, string.Join(' ', words[first..(last + 1)])));
            }
        }

        List<float> fitting = [.. widths.Where(width => width <= most && Wrapped(font, words, width).Lines == lines).Order()];
        float chosen = fitting.Where(width => !Wrapped(font, words, width).Alone).DefaultIfEmpty(fitting.DefaultIfEmpty(most).First()).First();
        // The engine breaks a line before its last word when the space after that word has no room, so a title of several lines is given a space more.
        float spare = lines > 1 ? Wide(font, " ") : 0;
        missionTitle.CustomMinimumSize = new Vector2(MathF.Ceiling(chosen + spare) + 1, 0);
    }

    // How many lines some words take in a width, and whether the last word is left alone on the last of them.
    private (int Lines, bool Alone) Wrapped(Font font, string[] words, float width)
    {
        int lines = 1;
        int held = 0;
        string line = "";

        foreach (string word in words)
        {
            string longer = held == 0 ? word : $"{line} {word}";

            if (held > 0 && Wide(font, longer) > width)
            {
                lines++;
                line = word;
                held = 1;
            }
            else
            {
                line = longer;
                held++;
            }
        }

        return (lines, held == 1 && words.Length > 1);
    }

    private float Wide(Font font, string words)
        => font.GetStringSize(words, HorizontalAlignment.Left, -1, services.Art.TextSize).X;

    // Notices ride below the hotbar while that is at the top, and fade out in their last second.
    private void PlaceNotices(float seconds)
    {
        noticed.OffsetTop = raised && toolbar.Visible ? toolbar.OffsetBottom + 2 : 4;
        // In a talk the middle belongs to the balloon over the speaker, and the corner the mission panel leaves is free.
        noticed.AnchorLeft = noticed.AnchorRight = Talking ? 0 : 0.5f;
        noticed.OffsetLeft = Talking ? 4 : -120;
        noticed.OffsetRight = noticed.OffsetLeft + 240;
        // Larger text widens both the notices and the mission's panel in the corner, and then the notices move over to its right.
        Control corner = mission.Visible ? mission : missionKey;
        float shift = !Talking && corner.Visible ? MathF.Max(0, corner.Position.X + corner.Size.X + 3 - ((Size.X - noticed.GetCombinedMinimumSize().X) / 2)) : 0;
        noticed.OffsetLeft += shift;
        noticed.OffsetRight += shift;

        foreach ((Label label, float _) in notices)
        {
            label.SizeFlagsHorizontal = Talking ? SizeFlags.ShrinkBegin : SizeFlags.ShrinkCenter;
        }

        for (int index = notices.Count - 1; index >= 0; index--)
        {
            (Label label, float left) = notices[index];
            left -= seconds;
            notices[index] = (label, left);
            label.Modulate = Colors.White with { A = Math.Clamp(left, 0, 1) };

            if (left <= 0)
            {
                label.QueueFree();
                notices.RemoveAt(index);
            }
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
        float top = raised ? toolbar.OffsetBottom + 2 + (vitals.Visible ? 22 : 0)
            : clock.Visible ? clock.OffsetBottom - Tall(clock) - 13
            : Ground();
        named.AnchorTop = named.AnchorBottom = raised ? 0 : 1;
        // Larger text takes its room away from the hotbar: up from a line above it, down from one under it.
        named.GrowVertical = raised ? GrowDirection.End : GrowDirection.Begin;
        named.OffsetTop = top;
        named.OffsetBottom = top + 12;
        if (!raised)
        {
            messages.OffsetBottom = MathF.Min(messages.OffsetBottom, named.OffsetBottom - Tall(named) - 1);
        }
    }

    // How tall a line of words stands, which is more than the room it was given once the text is larger.
    private float Tall(Label line)
        => MathF.Max(12, line.GetMinimumSize().Y);

    // The oldest messages make way where the pile would reach a raised hotbar or the mission in the corner above it. A new one is only measured once its words have been wrapped.
    private void TrimToasts()
    {
        if (toasts.Count < 2 || toasts[^1].Left > measuredSeconds)
        {
            return;
        }

        float top = raised ? toolbar.Position.Y + toolbar.Size.Y + 2 : 2;
        Control corner = mission.Visible ? mission : missionKey;
        top = corner.Visible ? MathF.Max(top, corner.Position.Y + corner.Size.Y + 2) : top;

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

    // The timings keep to the bottom, closing the gap the toolbar leaves, and the vitals and the marker key stay with the toolbar.
    private void Arrange()
    {
        toolbar.AnchorTop = toolbar.AnchorBottom = raised ? 0 : 1;
        toolbar.OffsetTop = raised ? 4 : -31;
        toolbar.OffsetBottom = toolbar.OffsetTop + 28;
        vitals.AnchorTop = vitals.AnchorBottom = raised ? 0 : 1;
        vitals.OffsetTop = raised ? toolbar.OffsetBottom + 3 : -52;
        vitals.OffsetBottom = vitals.OffsetTop + 20;
        markerKey.AnchorTop = markerKey.AnchorBottom = raised ? 0 : 1;
        markerKey.OffsetTop = toolbar.OffsetTop + 7.5f;
        markerKey.OffsetBottom = markerKey.OffsetTop + 13;
        attireKey.AnchorTop = attireKey.AnchorBottom = attireIcon.AnchorTop = attireIcon.AnchorBottom = raised ? 0 : 1;
        attireKey.OffsetTop = attireIcon.OffsetTop = toolbar.OffsetTop + 7.5f;
        attireKey.OffsetBottom = attireIcon.OffsetBottom = attireKey.OffsetTop + 13;
        clock.OffsetTop = raised ? -16 : Ground();
        clock.OffsetBottom = clock.OffsetTop + 12;
    }

    // Where the lowest line of words above the hotbar stands, over the vitals when there are any.
    private float Ground()
        => vitals.Visible ? -66 : -44;

    // One picture and numeral for each effect of the day's meal.
    private void ShowMealBuffs(PlayerState self)
    {
        string signature = string.Join(',', self.ActiveBuffs().Select(active => $"{active.Kind}{active.Buff.Potency}"));
        mealBuffs.Visible = signature.Length > 0;

        if (signature == shownBuffs)
        {
            return;
        }

        shownBuffs = signature;

        foreach (Node child in mealBuffs.GetChildren())
        {
            mealBuffs.RemoveChild(child);
            child.QueueFree();
        }

        foreach ((BuffKind kind, ActiveBuff active) in self.ActiveBuffs())
        {
            TextureRect icon = new() { Texture = services.Art.Get(kind.Icon), CustomMinimumSize = new Vector2(12, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore, TooltipText = new MealBuff(kind, active.Potency).Telling };
            mealBuffs.AddChild(icon);
            Label numeral = services.Ui.Text(new MealBuff(kind, active.Potency).Numeral, 6);
            numeral.MouseFilter = MouseFilterEnum.Ignore;
            mealBuffs.AddChild(numeral);
        }
    }

    // One picture and the seconds left for each status at work, and what a coating on the blade has left in it.
    private void ShowAilments(PlayerState self)
    {
        string signature = string.Join(',', self.Ailments.Where(pair => pair.Value.Seconds > 0).Select(pair => $"{pair.Key}{(int)MathF.Ceiling(pair.Value.Seconds)}")) + (self.CoatHits > 0 ? $"|{self.Coat}{self.CoatHits}" : "");
        ailments.Visible = signature.Length > 0;

        if (signature == shownAilments)
        {
            return;
        }

        shownAilments = signature;

        foreach (Node child in ailments.GetChildren())
        {
            ailments.RemoveChild(child);
            child.QueueFree();
        }

        foreach ((string id, AilmentState state) in self.Ailments.Where(pair => pair.Value.Seconds > 0 && services.Catalog.Statuses.ContainsKey(pair.Key)))
        {
            string text = $"{services.Catalog.Statuses[id].Name} {(int)MathF.Ceiling(state.Seconds)}s";
            ailments.AddChild(new TextureRect { Texture = services.Art.Get("ui_status_" + id), CustomMinimumSize = new Vector2(10, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore, TooltipText = text });
            Label seconds = services.Ui.Text($"{(int)MathF.Ceiling(state.Seconds)}", 6);
            seconds.MouseFilter = MouseFilterEnum.Ignore;
            ailments.AddChild(seconds);
        }

        if (self.CoatHits > 0 && services.Catalog.Statuses.TryGetValue(self.Coat, out StatusInfo? coat))
        {
            ailments.AddChild(new TextureRect { Texture = services.Art.Get("ui_status_" + self.Coat), CustomMinimumSize = new Vector2(10, 20), ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspect, MouseFilter = MouseFilterEnum.Ignore, TooltipText = $"{coat.Name} coating, {self.CoatHits} blows" });
            Label hits = services.Ui.Text($"x{self.CoatHits}", 6);
            hits.MouseFilter = MouseFilterEnum.Ignore;
            ailments.AddChild(hits);
        }
    }

    // A resource shows only once it has fallen below two thirds, in yellow, and in red below a third.
    private Texture2D? Vital(int now, int most, string icon)
        => now * 3 > most * 2 ? null : services.Art.Get(now * 3 > most ? icon + "_warn" : icon + "_low");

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
    public void Refresh(GameState state, PlayerState self)
    {
        dial.Texture = services.Art.Get(state.Dial);
        ShowMission(state);

        NameHeld(self);

        for (int index = 0; index < slots.Count; index++)
        {
            slots[index].Show(self.Inventory[index], services.Catalog, services.Art, self.Selected == index && !self.Stowed, self.Inventory[index] is { } held ? self.SettingOf(services.Catalog, held.Item) : null);
        }

        healthIcon.Texture = Vital(self.Health, self.MaxHealth, "ui_health");
        hungerIcon.Texture = self.Hunger switch { Hunger.Starving => services.Art.Get("ui_hunger_low"), Hunger.Hungry => services.Art.Get("ui_hunger_warn"), _ => null };
        roleIcon.Texture = self.Role.Length > 0 ? services.Art.Get("role_" + self.Role) : null;
        roleIcon.TooltipText = self.Role.Length > 0 ? services.Catalog.Roles.FirstOrDefault(known => known.Id == self.Role)?.Name ?? "" : "";
        roleIcon.Visible = roleIcon.Texture is not null;
        healthIcon.Visible = healthIcon.Texture is not null;
        hungerIcon.Visible = hungerIcon.Texture is not null;
        fullMeter.Visible = self.Fullness < self.MaxFullness;
        fullBar.Size = new Vector2(22f * Math.Clamp(self.Fullness / (float)Math.Max(1, self.MaxFullness), 0, 1), 4);
        ShowMealBuffs(self);
        ShowAilments(self);
        vitals.Visible = (roleIcon.Visible || healthIcon.Visible || hungerIcon.Visible || fullMeter.Visible || mealBuffs.Visible || ailments.Visible) && !Covered;
        NameKeys();
        markerKey.Visible = Aiming && !Covered && Named(markerKey).Text.Length > 0;
        attireIcon.Texture = services.Art.Get("ui_attire_" + self.Worn.ToString().ToLowerInvariant());
        attireIcon.Visible = self.CombatKnown && !Covered;
        attireKey.Visible = attireIcon.Visible && Named(attireKey).Text.Length > 0;
        string timing = self.Dash is { } run ? $"{(run.Next == run.Flags.Count - 1 ? "Back to the post" : $"Flag {run.Next + 1} of {run.Flags.Count - 1}")}   {self.DashSeconds:0.0}s   Gold {run.Gold:0.0}s"
            : self.Map == "arena" ? Bout(state)
            : state.Supper.Running ? Service(state, self)
            : state.Seek.Running ? Seeking(state, self)
            : Contest(state.World, self) is { Length: > 0 } standing ? standing
            : services.Catalog.Vehicle(self.Driving) is { Fuel: > 0 } ? $"Boiler {self.Steam}   Coal {self.Inventory.CountOf("coal")}"
            : "";
        clock.Visible = timing.Length > 0;
        clock.OffsetTop = raised ? -16 : Ground();
        clock.OffsetBottom = clock.OffsetTop + 12;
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

    // The score of the day's contest, once there is one to keep.
    private string Contest(WorldFacts world, PlayerState self)
    {
        if (world.FestivalClosed)
        {
            return "";
        }

        int score = world.Derby.GetValueOrDefault(self.Id);

        return world.Holiday switch
        {
            "Fishing Derby" when score > 0 => $"Derby catch {score}",
            "Egg Hunt" when world.FestivalOpened => $"Eggs found {score}",
            "Spirit Night" when world.FestivalOpened => $"Spirits seen off {score}",
            "Lantern Night" when !world.FestivalOpened && world.Launches.Count > 0 => $"Fireworks {world.Launches.Count} of {services.Catalog.ShowRockets}",
            _ => "",
        };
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
            return state.World.Total("arena_best") is > 0 and int best ? $"Best wave {best}" : "No wave won yet";
        }

        if (!bout.Fighting)
        {
            return bout.Countdown > 0 ? $"Wave {bout.Wave + 1} is coming   Pot {bout.Pot:N0}g" : $"Wave {bout.Wave + 1} waits   Pot {bout.Pot:N0}g";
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
}
