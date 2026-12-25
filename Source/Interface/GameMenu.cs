namespace Markwardt.TownSim;

/// <summary>Every menu of a running game, one page at a time.</summary>
internal sealed partial class GameMenu(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private PanelContainer panel = null!;
    private FocusHint hint = null!;
    private HBoxContainer tabs = null!;
    private Button close = null!;
    private bool answered;
    private readonly Dictionary<MenuPage, Button> tabButtons = [];
    private ScrollContainer scroll = null!;
    private VBoxContainer pinned = null!;
    private readonly List<(Control First, Button Tab)> sections = [];
    private string villager = "";
    private Cell chest;
    private readonly List<string> pot = [];
    private string? draft;
    private readonly Dictionary<int, string> naming = [];
    private int picked = -1;
    private int boardTab;
    private bool boardTabbed;
    private int revealed = int.MaxValue;
    private bool opened = true;
    private string pickedItem = "";
    private string made = "";
    private string shown = "";
    private readonly int readStep = 40;
    private bool fresh;
    private int newest = -1;
    private MenuPage? cameFrom;
    // The page another was opened from, with the button pressed there and how far it was scrolled.
    private (MenuPage Page, string? Mark, int Scroll)? left;
    private (MenuPage Page, string? Mark, int Scroll)? returning;
    private SettingsPanel? settingsPanel;
    private string sharePort = HostSession.Port.ToString(System.Globalization.CultureInfo.InvariantCulture);
    private string sharePassword = "";
    private string shareProblem = "";
    private Tween? fade;

    /// <summary>Gets a value indicating whether the game runs and is saved on this machine.</summary>
    public bool IsHost { get; init; }

    /// <summary>Gets or sets a value indicating whether other players can join the game run on this machine.</summary>
    public bool IsShared { get; set; }

    /// <summary>Gets a value indicating whether a menu is open.</summary>
    public bool IsOpen => Visible;

    /// <summary>Gets where the left edge of the page lies on screen, or 0 while none is open.</summary>
    public float Edge => Visible ? panel.GlobalPosition.X : 0;

    // A page without tabs is as tall as what is on it, once that has been laid out.
    private int settling;
    private bool fitted;

    private bool steered;
    private bool keys;
    private bool pointing;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets what the box beside the focused control says, or nothing when it is put away.</summary>
    public string Hinting => hint.Text;

    // The buttons take the focus while they are walked with a gamepad or the arrow keys.
    private bool Walking => Pad || keys;

    /// <summary>Gets the page being shown.</summary>
    public MenuPage Page { get; private set; }

    /// <summary>Gets or sets what leaves the game for the main menu.</summary>
    public Action? Quit { get; set; }

    /// <summary>Gets or sets what closes the game for the desktop once it is saved.</summary>
    public Action? Exit { get; set; }

    /// <summary>Gets or sets the settings the settings page starts from.</summary>
    public Settings Preferences { get; set; } = new();

    /// <summary>Gets or sets what is told the settings once they are changed.</summary>
    public Action<Settings>? Configured { get; set; }

    /// <summary>Gets or sets what lets other players join on a port with a password, answering with what went wrong or null.</summary>
    public Func<int, string, string?>? Share { get; set; }

    /// <summary>Gets or sets what stops other players joining.</summary>
    public Action? Unshare { get; set; }

    /// <summary>Gets or sets what sends a joined player away.</summary>
    public Action<string>? Kick { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        // The hotbar's selected slot is drawn past its bounds with a ZIndex; the menu goes over it.
        ZIndex = 2;

        // The world is dimmed behind a page, which sets it apart and quiets what peeks out beside it.
        ColorRect dim = new() { Color = new Color(0.03f, 0.06f, 0.08f, 0.4f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        panel = ui.Panel();
        AddChild(panel);
        panel.AnchorLeft = panel.AnchorRight = panel.AnchorTop = panel.AnchorBottom = 0.5f;
        panel.OffsetLeft = -160;
        panel.OffsetRight = 160;
        panel.OffsetTop = -126;
        panel.OffsetBottom = 118;

        // The page's own space is a plain control, so that the close knob can sit in the frame's corner rim instead of taking a row of the page.
        Control inside = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        panel.AddChild(inside);
        VBoxContainer column = ui.Column(4);
        column.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        inside.AddChild(column);
        tabs = ui.Row(2);
        tabs.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        column.AddChild(tabs);
        close = ui.CloseKnob(Close);
        close.AnchorLeft = close.AnchorRight = 1;
        close.AnchorTop = close.AnchorBottom = 0;
        close.OffsetLeft = -4;
        close.OffsetRight = 7;
        close.OffsetTop = -7;
        close.OffsetBottom = 4;
        inside.AddChild(close);

        foreach (MenuPage page in Tabbed())
        {
            Button tab = ui.Tab(page.ToString(), () => Open(page));
            tabButtons[page] = tab;
            tabs.AddChild(tab);
        }

        // What has to stay in view however far the page is scrolled.
        pinned = ui.Column(3);
        column.AddChild(pinned);
        scroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
        column.AddChild(scroll);
        hint = new FocusHint(ui);
        AddChild(hint);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // A page with nothing to press on is scrolled with the right stick.
        float tilt = 0;

        if (Visible && Pad)
        {
            foreach (int device in Input.GetConnectedJoypads())
            {
                float axis = Input.GetJoyAxis(device, JoyAxis.RightY);
                tilt = MathF.Abs(axis) > MathF.Abs(tilt) ? axis : tilt;
            }
        }

        if (MathF.Abs(tilt) > 0.3f)
        {
            scroll.ScrollVertical += (int)MathF.Round(tilt * 260 * (float)delta);
        }

        if (Visible && fitted)
        {
            if (settling > 0)
            {
                settling--;
            }
            else
            {
                FitHeight();
            }
        }

        // The mouse shows its own tooltips, so the box stands aside until a button or key is pressed again.
        hint.Point(Visible && Walking && !pointing ? GetViewport().GuiGetFocusOwner() : null, panel);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton or InputEventMouseMotion { Relative: not { X: 0, Y: 0 } })
        {
            pointing = true;
            keys &= @event is not InputEventMouseButton;
        }
        else if (@event is InputEventKey { Pressed: true } or InputEventJoypadButton { Pressed: true } or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f })
        {
            pointing = false;
        }

        if (Visible && @event.IsArrow && services.Ui.StepOut(panel, @event))
        {
            keys = steered = true;
            GetViewport().SetInputAsHandled();
            return;
        }

        // The first arrow only shows where the focus is; a text box keeps its arrows for the caret.
        if (Visible && @event.IsArrow && GetViewport().GuiGetFocusOwner() is not LineEdit)
        {
            bool first = !Walking;
            keys = true;

            if (first)
            {
                steered = true;
                services.Ui.Navigate(panel, true);
                GetViewport().SetInputAsHandled();
            }
            else if (GetViewport().GuiGetFocusOwner() is { } owner && IsAncestorOf(owner) && ReadOn(@event, owner))
            {
                GetViewport().SetInputAsHandled();
            }
        }
    }

    // The arrows only walk from button to button, so where the next one up or down is well out of sight, or there is none, they scroll the page instead, and everything written between is read on the way.
    private bool ReadOn(InputEvent @event, Control owner)
    {
        int way = @event.IsActionPressed("ui_down", true) ? 1 : @event.IsActionPressed("ui_up", true) ? -1 : 0;
        VScrollBar bar = scroll.GetVScrollBar();

        if (way == 0 || (way > 0 ? bar.Value + bar.Page >= bar.MaxValue - 1 : bar.Value <= 0))
        {
            return false;
        }

        Control? next = owner.FindValidFocusNeighbor(way > 0 ? Side.Bottom : Side.Top);

        if (scroll.IsAncestorOf(owner))
        {
            if (next is not null && scroll.IsAncestorOf(next) && InReach(next))
            {
                return false;
            }
        }
        else if (way > 0)
        {
            // Down from above the page goes to another button up here, or to one of the page's that is near.
            if ((next is not null && !scroll.IsAncestorOf(next)) || Under(scroll).Any(InReach))
            {
                return false;
            }
        }
        else if (tabs.IsAncestorOf(owner))
        {
            return false;
        }

        scroll.ScrollVertical += way * readStep;
        return true;
    }

    private bool InReach(Control control)
    {
        Rect2 near = scroll.GetGlobalRect().Grow(readStep);
        return control.GlobalPosition.Y >= near.Position.Y && control.GlobalPosition.Y + control.Size.Y <= near.End.Y;
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        // From outside a scrolled page only what is in sight is walked to, so a step down that found nothing goes into it.
        if (Visible && Walking && @event.IsActionPressed("ui_down", true) && GetViewport().GuiGetFocusOwner() is { } owner && IsAncestorOf(owner) && !scroll.IsAncestorOf(owner)
            && Under(scroll).FirstOrDefault(button => button.GlobalPosition.Y >= scroll.GlobalPosition.Y) is { } next)
        {
            next.GrabFocus();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>Opens a page.</summary>
    /// <param name="page">The page.</param>
    /// <param name="subject">The villager of a shop, or the station of the crafting.</param>
    /// <param name="cell">The tile of a chest.</param>
    public void Open(MenuPage page, string subject = "", Cell cell = default)
    {
        // What the settlement has not reached yet is not on offer.
        if (Tabbed().Contains(page) && !Unlocked(page))
        {
            return;
        }

        if (page != MenuPage.Settings)
        {
            Settle();
        }

        // The wardrobe and the songs are reached from more than one place, so going back returns to the one they were opened from.
        if (page is MenuPage.Wardrobe or MenuPage.Songs && Page != page)
        {
            cameFrom = Visible ? Page : null;
        }

        if (Visible && page != Page && Above(page) == Page)
        {
            left = (Page, Marked().FirstOrDefault(known => known.Button.HasFocus()).Mark, scroll.ScrollVertical);
        }

        returning = null;
        answered = false;
        boardTab = page is MenuPage.Board or MenuPage.Task && Page is MenuPage.Board or MenuPage.Task ? boardTab : 0;
        Page = page;
        villager = subject;
        chest = cell;
        draft = null;
        naming.Clear();
        pot.Clear();
        picked = -1;
        made = "";
        shown = "";
        // A new page starts from its own first button, not from wherever the last one's focus happened to be.
        fresh = true;
        newest = -1;

        if (!Visible && IsInsideTree())
        {
            FadeIn();
        }

        Visible = true;
        scroll.ScrollVertical = 0;

        if (page == MenuPage.Post)
        {
            send(new PlayerCommand { Kind = CommandKind.ReadMail });
        }
    }

    // Only the opacity moves, so that buttons are where they will stay from the first frame and can be pressed at once.
    private void FadeIn()
    {
        fade?.Kill();

        if (services.Art.Access.ReducedMotion)
        {
            Modulate = Colors.White;
            return;
        }

        Modulate = Colors.White with { A = 0 };
        fade = CreateTween();
        fade.TweenProperty(this, "modulate:a", 1f, 0.1f);
    }

    /// <summary>Goes to the tab beside this one.</summary>
    /// <param name="step">-1 for the one before, 1 for the one after.</param>
    public void Turn(int step)
    {
        // The wardrobe's own tabs are turned in place of the menu's pages.
        if (Page == MenuPage.Wardrobe && FindChildren("*", "", true, false).OfType<AppearanceEditor>().FirstOrDefault(found => !found.IsQueuedForDeletion()) is { } editor)
        {
            editor.Turn(step);
            return;
        }

        MenuPage[] pages = [.. Tabbed().Where(Unlocked)];
        int at = Array.IndexOf(pages, Page);

        if (at >= 0)
        {
            Open(pages[(at + step + pages.Length) % pages.Length]);
        }
    }

    /// <summary>Shows the tab at a position in the open page's row of tabs: the menu's pages as they are listed, the board's Villagers and Tasks, or the wardrobe's own.</summary>
    /// <param name="index">The position, from 0.</param>
    /// <returns>False when the page has no such tab.</returns>
    public bool Go(int index)
    {
        if (Page == MenuPage.Wardrobe)
        {
            return FindChildren("*", "", true, false).OfType<AppearanceEditor>().FirstOrDefault(found => !found.IsQueuedForDeletion()) is { } editor && editor.Go(index);
        }

        if (Page == MenuPage.Board && boardTabbed && index is 0 or 1 or 2 or 3)
        {
            boardTab = index;
            shown = "";
            return true;
        }

        MenuPage[] pages = [.. Tabbed().Where(Unlocked)];

        if (!Tabbed().Contains(Page) || index < 0 || index >= pages.Length)
        {
            return false;
        }

        Open(pages[index]);
        return true;
    }

    /// <summary>Goes back from a page opened from another one to that page, and closes the menu from any other.</summary>
    public void Back()
    {
        if (Visible && Above(Page) is { } parent)
        {
            (MenuPage Page, string? Mark, int Scroll)? kept = left;
            Open(parent);
            returning = kept?.Page == parent ? kept : null;
        }
        else
        {
            Close();
        }
    }

    private MenuPage? Above(MenuPage page)
        => page switch
        {
            MenuPage.Settings or MenuPage.Multiplayer or MenuPage.Leave => MenuPage.Pause,
            MenuPage.Task => MenuPage.Board,
            MenuPage.Wardrobe or MenuPage.Songs => cameFrom,
            _ => null,
        };

    /// <summary>Closes the menu.</summary>
    public void Close()
    {
        Settle();

        // Putting the question away without an answer is a refusal.
        if (Visible && Page == MenuPage.Agree && !answered)
        {
            send(new PlayerCommand { Kind = CommandKind.Vote });
        }

        Visible = false;
        keys = false;
    }

    // What was changed on the settings page is told once it is left, however it is left.
    private void Settle()
    {
        if (settingsPanel is { } open && IsInstanceValid(open))
        {
            Preferences = open.Chosen();
            Configured?.Invoke(Preferences);
        }

        settingsPanel = null;
    }

    /// <summary>Puts away the question about moving the day on, if it is showing, without answering it.</summary>
    public void Withdraw()
    {
        if (Visible && Page == MenuPage.Agree)
        {
            answered = true;
            Close();
        }
    }

    /// <summary>Redraws the page when what it shows has changed.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    /// <param name="status">A line about the connection and the storyteller.</param>
    public void Refresh(GameState state, PlayerState self, string status)
    {
        // Kept up to date while shut too, since a key asks for a page before anything has been drawn.
        revealed = state.World.Mission;
        opened = state.World.Cleared.Count > 0;

        if (!Visible)
        {
            return;
        }

        string now = Signature(state, self, status);

        if (Page == MenuPage.Journal)
        {
            MarkSection();
        }

        if (now == shown)
        {
            // A change of device moves the focus on a page that is not drawn anew for it.
            if (Walking != steered)
            {
                steered = Walking;
                services.Ui.Navigate(panel, Walking);
            }

            return;
        }

        // A page being typed in is left alone, or the box would lose the focus and the letters would turn pages.
        if (!fresh && GetViewport().GuiGetFocusOwner() is LineEdit typed && scroll.IsAncestorOf(typed))
        {
            if (Page == MenuPage.Sign && state.Maps[self.Map].ObjectAt(chest) is not { Item: "signpost" })
            {
                Close();
            }

            return;
        }

        shown = now;
        steered = Walking;
        int position = returning?.Scroll ?? scroll.ScrollVertical;
        int focus = fresh ? 0 : services.Ui.Focused(panel);
        string? held = fresh ? returning?.Mark : Marked().FirstOrDefault(known => known.Button.HasFocus()).Mark;
        returning = null;
        bool anew = fresh;
        fresh = false;

        foreach (Node child in scroll.GetChildren())
        {
            scroll.RemoveChild(child);
            child.QueueFree();
        }

        sections.Clear();

        foreach (Node child in pinned.GetChildren())
        {
            pinned.RemoveChild(child);
            child.QueueFree();
        }

        VBoxContainer page = services.Ui.Column(3);
        page.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(page);
        tabs.Visible = Tabbed().Contains(Page);

        foreach ((MenuPage tabbed, Button tab) in tabButtons)
        {
            tab.Visible = Unlocked(tabbed);
            tab.ThemeTypeVariation = tabbed == Page ? "TabSelected" : "Tab";
        }

        // The board is a cork board all over, with the flyers pinned to it.
        panel.ThemeTypeVariation = Page == MenuPage.Board ? "Cork" : "";
        bool wide = Page == MenuPage.Wardrobe;
        // At the largest text the character's page takes all but the edges of the screen.
        bool broad = wide && services.Art.Access.TextScale > 150;
        // The board's frame is thinner than the other panels', and the knob stays in the same corner of the screen.
        float nudge = broad ? 5 : Page == MenuPage.Board ? 3 : 0;
        (close.OffsetLeft, close.OffsetRight, close.OffsetTop, close.OffsetBottom) = (-4 - nudge, 7 - nudge, -7 + nudge, 4 + nudge);
        bool compact = Page is MenuPage.Pause or MenuPage.Leave or MenuPage.MoveOn or MenuPage.Agree or MenuPage.Bed;
        // The tabbed pages and the boards keep one size, so that their tabs stay put.
        bool fits = !compact && !wide && !Tabbed().Contains(Page) && Page != MenuPage.Board;

        // A page drawn anew keeps its height until the new one is measured, or it would jump.
        if (!fits || !fitted)
        {
            float half = broad ? 238 : wide ? 232 : 160;
            (panel.OffsetLeft, panel.OffsetRight) = (-half, half);
            (panel.OffsetTop, panel.OffsetBottom) = wide ? (-130, 130) : (-132, 132);
        }

        fitted = fits;
        settling = 1;
        close.Visible = Page is not (MenuPage.Pause or MenuPage.Leave or MenuPage.Agree);
        // The pack and its neighbors stay open to whoever is down, but the host hears none of their buttons.
        if (self.Activity == PlayerActivity.Downed && Page is MenuPage.Pack or MenuPage.Self or MenuPage.Craft)
        {
            Note(page, "You are knocked down.", 8, services.Ui.Bad);
        }

        switch (Page)
        {
            case MenuPage.Pack:
                Pack(page, state, self);
                break;
            case MenuPage.Self:
                Character(page, state, self);
                break;
            case MenuPage.Craft:
                Craft(page, state, self);
                break;
            case MenuPage.Journal:
                Journal(page, state, self);
                break;
            case MenuPage.People:
                People(page, state, self);
                break;
            case MenuPage.Calendar:
                Calendar(page, state);
                break;
            case MenuPage.Workshop:
                GreatWorks(page, state, self);
                break;
            case MenuPage.Site:
                Site(page, state, self);
                break;
            case MenuPage.Reading:
                Reading(page);
                break;
            case MenuPage.Needs:
                Needs(page, state, self);
                break;
            case MenuPage.Map:
                Map(page, state, self);
                break;
            case MenuPage.Shop:
                Shop(page, state, self);
                break;
            case MenuPage.Board:
                Recruiting(page, state, self);
                break;
            case MenuPage.Town:
                TownHall(page, state);
                break;
            case MenuPage.Task:
                TaskPage(page, state, self);
                break;
            case MenuPage.Supplies:
                Supplies(page, state, self);
                break;
            case MenuPage.Post:
                Post(page, state, self);
                break;
            case MenuPage.Shrine:
                Offerings(page, state, self);
                break;
            case MenuPage.Errand:
                Errand(page, self);
                break;
            case MenuPage.Chest:
                Chest(page, state, self);
                break;
            case MenuPage.Voyage:
                Voyages(page, state);
                break;
            case MenuPage.Chart:
                Chart(page, state, self);
                break;
            case MenuPage.Lift:
                Lift(page, state);
                break;
            case MenuPage.Resident:
                Resident(page, state, self);
                break;
            case MenuPage.Expedition:
                Expeditions(page, state);
                break;
            case MenuPage.Stop:
                Stop(page, state, self);
                break;
            case MenuPage.Travel:
                Waystones(page, state, self);
                break;
            case MenuPage.Bottle:
                Bottle(page);
                break;
            case MenuPage.Songs:
                Songbook(page, state, self);
                break;
            case MenuPage.Sign:
                Sign(page, state, self);
                break;
            case MenuPage.Painting:
                Picture(page);
                break;
            case MenuPage.Cauldron:
                Cauldron(page, state, self);
                break;
            case MenuPage.Pause:
                Pause(page);
                break;
            case MenuPage.Multiplayer:
                Hosting(page, state, self, status);
                break;
            case MenuPage.Settings:
                Preference(page, self);
                break;
            case MenuPage.Leave:
                Leaving(page);
                break;
            case MenuPage.MoveOn:
                MovingOn(page, state);
                break;
            case MenuPage.Agree:
                Agreeing(page);
                break;
            case MenuPage.Bed:
                Lying(page);
                break;
            case MenuPage.Wardrobe:
                Dressing(page, self);
                break;
        }

        if (compact)
        {
            Fit(page);
        }

        services.Ui.Navigate(panel, Walking, Math.Max(0, focus));

        // A page with tabs opens with its own picked out, so that a press does not turn to another.
        if (Walking && anew && tabButtons.TryGetValue(Page, out Button? own) && own.IsVisibleInTree())
        {
            own.GrabFocus();
        }

        if (Walking && held is not null)
        {
            Marked().FirstOrDefault(known => known.Mark == held).Button?.GrabFocus();
        }

        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, position);
    }

    private void FitHeight()
    {
        if (scroll.GetChildren().OfType<Control>().FirstOrDefault() is not { } page)
        {
            return;
        }

        float above = pinned.GetCombinedMinimumSize().Y;
        float half = MathF.Ceiling(MathF.Min(page.GetCombinedMinimumSize().Y + above + 22, 264) / 2);
        (panel.OffsetTop, panel.OffsetBottom) = (-half, half);
    }

    // A small page makes its panel only as big as what is on it, the frame and the gap above the page included.
    private void Fit(VBoxContainer page)
    {
        Vector2 need = page.GetCombinedMinimumSize();
        float width = Math.Max(need.X, 96) + 24;
        float height = need.Y + 22;
        (panel.OffsetLeft, panel.OffsetRight, panel.OffsetTop, panel.OffsetBottom) = (-MathF.Ceiling(width / 2), MathF.Ceiling(width / 2), -MathF.Ceiling(height / 2), MathF.Ceiling(height / 2));
    }

    private IEnumerable<BaseButton> Under(Node root)
        => root.FindChildren("*", nameof(BaseButton), true, false).OfType<BaseButton>().Where(button => !button.IsQueuedForDeletion() && button.IsVisibleInTree());

    // Rows come and go as others play, so the button in hand is told by what it says and stands beside, not by its place.
    private IEnumerable<(BaseButton Button, string Mark)> Marked()
    {
        Dictionary<string, int> seen = [];

        foreach (BaseButton button in Under(pinned).Concat(Under(scroll)))
        {
            Node row = button;

            while (row is not PanelContainer && row.GetParent() is { } above && above != pinned && above != scroll)
            {
                row = above;
            }

            // A button standing on its own is told by what is just above it.
            if (row is not PanelContainer && button.GetIndex() > 0)
            {
                row = button.GetParent().GetChild(button.GetIndex() - 1);
            }

            // Counts and prices change under an unmoved hand.
            string words = new([.. row.FindChildren("*", nameof(Label), true, false).OfType<Label>().SelectMany(label => label.Text).Where(letter => !char.IsDigit(letter))]);
            string mark = $"{(button as Button)?.Text}|{words}";
            int nth = seen[mark] = seen.GetValueOrDefault(mark) + 1;
            yield return (button, $"{mark}|{nth}");
        }
    }

    private void Dressing(VBoxContainer page, PlayerState self)
    {
        AppearanceEditor editor = new(services, self.Attires, "Apply", Back, null, self.Locks)
        {
            Known = self.Known,
            Locking = parts => send(new PlayerCommand { Kind = CommandKind.Lock, Number = (int)parts }),
            MatchesBody = !self.AnyBody,
            Matching = matches => send(new PlayerCommand { Kind = CommandKind.Match, Number = matches ? 1 : 0 }),
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
            Most = 0,
            Dye = services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == self.Outfit) is { } dyed ? Color.FromHtml(dyed.Color).ToHtml(false) : null,
            Accepted = look =>
            {
                send(new PlayerCommand { Kind = CommandKind.Customize, Text = look.Code });
                Back();
            },
        };

        // The editor scrolls its own rows, so it takes the height of the page and no more.
        page.SizeFlagsVertical = SizeFlags.ExpandFill;
        page.AddChild(editor);
    }

    private string Signature(GameState state, PlayerState self, string status)
    {
        // Redrawing would take the choices away from whoever is making them, so only the page itself is watched.
        if (Page is MenuPage.Wardrobe or MenuPage.Settings)
        {
            return $"{Page}";
        }

        if (Page == MenuPage.Multiplayer)
        {
            return $"{Page}|{status}|{IsShared}|{shareProblem}|{string.Join(',', Guests(state, self).Select(guest => guest.Id + guest.Name))}";
        }

        // Redrawing would take the typing away from whoever is at the keys, so only the post itself is watched.
        if (Page == MenuPage.Sign)
        {
            return $"{Page}|{state.Maps[self.Map].ObjectAt(chest)?.Item}";
        }

        WorldFacts world = state.World;
        StringBuilder now = new($"{Page}|{villager}|{picked}|{made}|{world.Money}|{world.Day}|{world.Tier}|{world.HomeTier}|{world.Projects.Count}|{world.Cleared.Count}|{world.Tasks.Count}{world.Brought.Values.Sum(brought => brought.Values.Sum())}|{world.Mission}|{self.Seen.Count}|{string.Join(',', world.Sites.Select(site => site.Key + site.Value.Gold + site.Value.Delivered.Values.Sum()))}|");
        now.AppendJoin(',', self.Inventory.Select(slot => slot is null ? "" : slot.Item + slot.Count));
        now.Append('|').AppendJoin(',', state.Villagers.Values.Select(other => $"{other.Arrived}{other.Mood}{self.Relationships.GetValueOrDefault(other.Id)?.Points}{self.Relationships.GetValueOrDefault(other.Id)?.Level}{self.Relationships.GetValueOrDefault(other.Id)?.Task?.Item}{other.HomeTier}{other.Neglect}{other.FedDay}{state.World.Lessons.GetValueOrDefault(other.Id)}{(other.Following is null ? other.Doing(state.Minutes)?.Start : null)}"));
        now.Append('|').Append($"{Page is MenuPage.Pause or MenuPage.Journal && Pad}|{world.Collection.Count}|{world.Total("hay")}|{self.Ring}|{world.Achievements.Count}|{world.Lore.Count}|{world.Told.Count}|");
        now.AppendJoin(',', state.Animals.Select(animal => $"{animal.Id}:{animal.Affection}{animal.Fed}{animal.Name}{animal.Expecting}{animal.IsYoung(state.World.Day)}")).Append('|');
        now.AppendJoin(',', state.Pets.Select(pet => $"{pet.Id}:{pet.Affection}{pet.Name}")).Append('|');
        now.AppendJoin(',', world.Wares.Select(ware => ware.Item)).Append('|');
        now.AppendJoin(',', self.Practice.Select(practiced => $"{practiced.Key}{practiced.Value}"));
        now.Append('|').Append(self.Petals.Count).Append('|').AppendJoin(',', self.Perks).Append('|').Append(world.Insects.Count).Append('|').Append(world.TideFinds.Count).Append('|').Append(world.Birds.Count).Append('|').Append(world.Boons.Count);
        now.Append('|').Append(self.Hat).Append('|').Append(self.Errands.Count).Append('|').Append(state.World.Books.Count);
        now.Append('|').Append(self.Outfit).Append(world.Dyes.Count).Append(world.Commission?.Given).Append('|').Append(self.Tackle).Append('|').Append(self.Attires.Code).Append('|').Append(world.FloorStyle).Append(world.WallStyle).Append(world.PaintStyle).Append('|').Append(self.Map == "home").Append('|').Append(world.Children.Count).Append('|').Append(world.Pages);
        now.Append('|').Append(self.Boots).Append(self.Armor).Append('|').Append(world.Fish.Count).Append('|').Append(world.Records.Values.Sum(record => record.Length));
        now.Append('|').Append(self.KeepMeal).Append(self.Meal).Append(state.Phase).Append(self.Fullness < self.MaxFullness || self.Health < self.MaxHealth).AppendJoin(',', self.ActiveBuffs().Select(active => $"{active.Kind}{active.Buff.Potency}"));
        now.Append('|').Append(self.Health).Append('/').Append(self.Fullness).Append('/').Append(self.MaxHealth).Append('/').Append(self.MaxFullness).Append(self.Name);
        now.AppendJoin(',', state.Players.Values.Select(other => $"{other.Connected}{other.Activity is PlayerActivity.Downed}{other.Activity == PlayerActivity.Sleeping}"));
        now.Append('|').Append(world.Expedition?.Route).Append('|').Append(world.Bottles).Append('|').Append(world.LostBy).Append(world.LostFound).Append('|').AppendJoin(',', self.Enchants.Values);
        now.Append('|').AppendJoin(',', world.Rooms.Select(room => $"{room.Key}{room.Value}")).Append(world.Furnished.Count).Append(world.Standing.Count).Append(world.Taught.Count).Append(world.Fought.Count);

        // The supper's page changes with the part of the day, where the farmer stands and what is on the board.
        if (Page == MenuPage.Journal || (Page == MenuPage.Shop && villager == "juniper"))
        {
            SupperState supper = state.Supper;
            now.Append('|').Append(supper.Running).Append(supper.Day).Append(':').Append(supper.Served).Append(':').Append(supper.Missed).Append(':').Append(supper.MenuDay == world.Day)
                .AppendJoin(',', supper.Menu).Append(world.Total("supper_renown")).Append(services.Supper.Refusal(new SimContext(state, services.Catalog, Random.Shared), self));
        }

        // What the others earn at supper teaches the whole settlement new dishes.
        if (Page == MenuPage.Craft)
        {
            now.Append('|').Append(world.Total("supper_renown")).Append('|').Append(world.Dishes.Count);
        }

        if (Page == MenuPage.Songs)
        {
            now.Append('|').AppendJoin(',', state.World.Songs).Append(state.Villagers.Values.Count(other => other.Arrived)).Append('|').AppendJoin(',', self.Sung.Select(song => $"{song.Key}{song.Value}"));
        }

        if (Page == MenuPage.Cauldron)
        {
            now.Append('|').AppendJoin(',', pot).Append('|').Append(state.Maps[self.Map].ObjectAt(chest)?.Item).Append(state.Maps[self.Map].ObjectAt(chest)?.Making).Append(world.Brews.Count).Append(world.Murk.Count);
        }

        if (Page == MenuPage.Board)
        {
            now.Append('|').Append(boardTab).Append(world.Recruits.Count).Append(state.Villagers.Values.Sum(other => other.Neglect + (other.FedDay >= world.Day ? 1 : 0) + (other.Arrived ? 1 : 0))).Append(world.Sites.Count).Append(world.Total("tents")).Append('|').AppendJoin(',', world.Ready).Append('|').Append(world.Tasks.Count).Append(world.Brought.Values.Sum(item => item.Values.Sum()));
        }


        if (Page == MenuPage.Stop)
        {
            now.Append('|').Append(state.Phase).Append(world.Weather).Append(world.Money).Append(world.DriftDay).Append(world.Cleared.Count).Append(world.Total("errand_" + villager)).Append(world.Total("ferry_fare")).Append('|').AppendJoin(',', state.Players.Values.Select(player => player.Boarding)).Append('|').AppendJoin(',', self.Inventory.Select(slot => slot is null ? "" : slot.Item + slot.Count));
        }

        if (Page == MenuPage.Board && boardTab == 3)
        {
            now.Append('|').Append(world.Day).Append(world.Total("notices")).Append('|').AppendJoin(',', self.Arcs.Where(arc => arc.Key.StartsWith("notice_", StringComparison.Ordinal)).Select(arc => arc.Key + arc.Value)).Append('|').AppendJoin(',', self.Inventory.OfType<ItemStack>().Select(stack => stack.Item + stack.Count));
        }

        if (Page == MenuPage.Board && boardTab == 2)
        {
            now.Append('|').Append(world.Money).Append(world.Total("depth")).Append('|').AppendJoin(',', state.Players.Values.Select(player => player.Name + player.Role + player.RoleDay)).Append('|').AppendJoin(',', world.Crew.Values.Select(crew => $"{crew.Id}{crew.Finished}{crew.Percent(services.Catalog.CrewProjects.First(known => known.Id == crew.Id))}{crew.Hired.Count}{string.Join("", crew.Credit.Values)}")).Append('|').AppendJoin(',', self.Inventory.Select(slot => slot is null ? "" : slot.Item + slot.Count));
        }

        if (Page == MenuPage.Travel)
        {
            now.Append('|').Append(self.Map).Append('|').AppendJoin(',', state.Waystones());
        }

        // Who can be sent a present turns on what is held and who has had one, and who a note can be sent to on who is about.
        if (Page == MenuPage.Post)
        {
            now.Append('|').Append(self.Held).Append('|').AppendJoin(',', self.Relationships.Select(bond => $"{bond.Key}{bond.Value.GiftedToday}{bond.Value.GiftsThisWeek}"));
            now.Append('|').Append(self.Held is null ? 0 : self.Inventory[self.Selected]?.Count).Append('|').AppendJoin(',', state.Players.Keys);
        }

        // The wagons are loaded from everyone's packs, and Tamsin's wind-ups built from them, so what the others carry matters here.
        if (Page is MenuPage.Expedition or MenuPage.Site or MenuPage.Needs or MenuPage.Task or MenuPage.Supplies or MenuPage.Workshop || (Page == MenuPage.Shop && villager is "tamsin" or "rowan"))
        {
            now.Append('|').AppendJoin(',', state.Players.Values.Where(player => player.Connected).SelectMany(player => player.Inventory).Select(slot => slot is null ? "" : slot.Item + slot.Count));
        }

        // Sketches, works, rides and the airship's course all change what these pages offer.
        if (Page == MenuPage.Resident)
        {
            now.Append('|').Append(world.Total("outpost_" + (services.Catalog.Villager(villager)?.Island ?? ""))).Append(world.Total("resident_" + villager));
        }

        if (Page is MenuPage.Chart or MenuPage.Lift)
        {
            now.Append('|').Append(world.Money).Append(world.Total("ship_level")).Append(world.Total("depth")).Append(world.Runs.Count).Append(world.Total("bounties")).Append(world.Total("docks"));
            now.Append('|').AppendJoin(',', services.Catalog.Bounties.Select(bounty => world.Progress(bounty)));
        }

        if (Page is MenuPage.Workshop or MenuPage.Voyage or MenuPage.Self)
        {
            now.Append('|').Append(world.Studies.Count).Append('|').Append(world.Works.Count).Append(world.Underway).Append(world.Voyage).Append(world.Total("airship_day")).Append('|').Append(world.Vehicles.Count).Append(self.Ride).Append(world.Liveries.Count).Append('|').AppendJoin(',', self.Paints.Select(paint => paint.Key + paint.Value));
        }

        // The map follows everyone as they walk.
        if (Page == MenuPage.Map)
        {
            now.Append('|').Append(self.Map).Append('|').AppendJoin(',', state.Players.Values.Where(player => player.Connected).Select(player => $"{player.Map}{(int)(player.X * 2)}:{(int)(player.Y * 2)}"));
            now.Append('|').AppendJoin(',', state.Villagers.Values.Where(other => other.Arrived).Select(other => $"{other.Map}{(int)other.X}:{(int)other.Y}"));
            now.Append('|').AppendJoin(',', state.Players.Values.Select(player => player.Treasure is { } hunt ? $"{hunt.Map}{hunt.X}:{hunt.Y}" : ""));
        }
        now.Append('|').AppendJoin(',', world.Letters.Select(letter => letter.Id));

        // Who has asked to join follows the totals that unlock them, which nothing else on these pages shows, and what has been started or brought to a site is on the board, the carpenter's page and the sign.
        if (Page is MenuPage.Site or MenuPage.Board or MenuPage.Task || (Page == MenuPage.Shop && villager == "rowan"))
        {
            now.Append('|').Append(world.Sites.Count).Append(':').Append(world.Sites.Values.Sum(site => site.Gold + site.Delivered.Values.Sum()));
            SimContext asking = new(state, services.Catalog, Random.Shared);
            now.Append('|').AppendJoin(',', services.Catalog.Recruits.Select(recruit => recruit.Villager + (services.Settlement.IsListed(asking, recruit.Villager) ? services.Settlement.CanMoveIn(asking, recruit.Villager) ? "+" : "-" : "")));
        }

        if (Page == MenuPage.Journal)
        {
            // A mission can change with a total that nothing else here shows, such as the wood gathered.
            now.Append('|').Append(world.Total("hiders_found")).Append(world.Total("islands")).Append(world.Total("outposts")).Append(world.Total("residents")).Append(world.Totals.Where(total => total.Key.StartsWith("slain_", StringComparison.Ordinal) || total.Key.StartsWith("boss_day_", StringComparison.Ordinal) || total.Key.StartsWith("outpost_", StringComparison.Ordinal)).Sum(total => total.Value)).Append('|').AppendJoin(',', state.Villagers.Values.Select(other => other.Partner));
            now.Append('|').AppendJoin(',', services.Catalog.Achievements.Select(goal => world.Total(goal.Total)));
            now.Append('|').AppendJoin(',', services.Catalog.Hunts.Select(hunt => world.Total("slain_" + hunt.Enemy)));
            now.Append('|').Append(state.Arena.PaidDay).Append(':').Append(state.Arena.Paid).Append(':').Append(world.Total("arena_best"));
            now.Append('|').Append(world.Brews.Count).Append(world.Dyes.Count).Append(world.Commission?.Count).Append(world.Commission?.Dye);
            now.Append('|').Append(world.SlimeColours.Count).Append(world.Total("slime_feed")).AppendJoin(',', state.Slimes.Select(slime => slime.Colour));
            now.Append('|').Append(world.Daydreams.Count).Append('|').Append(world.BeaconDay).Append('|').Append(world.Arrangements.Count).Append('|').Append(world.Paintings.Count).Append('|').Append(world.Pressed.Count);
        }

        if (Page == MenuPage.Shrine)
        {
            now.Append('|').AppendJoin(',', services.Catalog.Offerings.SelectMany(offering => offering.Needs.Keys.Select(item => services.Shrine.Given(world, offering.Id, item))));
        }

        if (Page == MenuPage.Chest && state.Maps[self.Map].ObjectAt(chest)?.Contents is { } contents)
        {
            now.Append('|').AppendJoin(',', contents.Select(slot => slot is null ? "" : slot.Item + slot.Count));
        }

        return now.ToString();
    }

    // The calendar and map tabs come once a neighbor has come.
    private bool Unlocked(MenuPage page)
        => page switch
        {
            MenuPage.People or MenuPage.Calendar => revealed > services.Catalog.Missions.ToList().FindIndex(mission => mission.Counter == "recruited"),
            MenuPage.Map => opened,
            _ => true,
        };

    private MenuPage[] Tabbed()
        => [MenuPage.Pack, MenuPage.Self, MenuPage.Journal, MenuPage.People, MenuPage.Calendar, MenuPage.Map];

    private void Map(VBoxContainer page, GameState state, PlayerState self)
    {
        PanelContainer frame = services.Ui.Inset();
        frame.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        frame.AddChild(new MapView(state, self, services) { CustomMinimumSize = new Vector2(300, 208) });
        page.AddChild(frame);
    }

    private void Animals(VBoxContainer page, GameState state)
    {
        Note(page, "Farm Animals", 8, services.Ui.Heading);

        foreach (AnimalInfo animal in services.Catalog.Animals.Values)
        {
            int kept = services.Ranch.Taken(state.Animals, services.Catalog, animal.Home);
            bool built = state.World.Projects.Contains(animal.Home);
            string room = built ? $"{kept}/{services.Ranch.Room} in the {animal.Home}" : $"needs a {animal.Home}";
            Rect2 strip = services.Art.Region("animal_" + animal.Id);
            AtlasTexture face = new() { Atlas = services.Art.Sheet, Region = new Rect2(strip.Position, new Vector2(strip.Size.X / 2, strip.Size.Y)) };
            HBoxContainer row = Entry(page, face, $"{animal.Name}, gives {services.Catalog.Items[animal.Product].Name.InSentence} ({room}). Treats: {Listed(animal.Treats)}", Fit(face));
            Cost(row, state, animal.Price);
            Button buy = services.Ui.Button("Buy", () => send(new PlayerCommand { Kind = CommandKind.BuyAnimal, Text = animal.Id }));
            Bar(buy, !built ? $"Needs a {animal.Home}." : kept >= services.Ranch.Room ? $"No room in the {animal.Home}." : state.World.Money < animal.Price ? "Not enough gold." : null);
            row.AddChild(buy);
        }

        Roll(page, "Names", [.. state.Animals.Select(animal => (animal.Id, services.Art.Beast(animal, state.World.Day), animal.Name))]);
    }

    private string Listed(IReadOnlyList<string> items)
        => string.Join(", ", items.Select(item => services.Catalog.Items[item].Name.InSentence));

    // Those already at home, each to be called something else: typed, or the next of the keeper's own suggestions.
    private void Roll(VBoxContainer page, string heading, IReadOnlyList<(int Id, string Sprite, string Name)> beasts)
    {
        if (beasts.Count == 0)
        {
            return;
        }

        Note(page, heading, 8, services.Ui.Heading);

        foreach ((int id, string sprite, string name) in beasts)
        {
            Rect2 strip = services.Art.Region(sprite);
            AtlasTexture face = new() { Atlas = services.Art.Sheet, Region = new Rect2(strip.Position, new Vector2(strip.Size.X / 2, strip.Size.Y)) };
            PanelContainer frame = services.Ui.Strip();
            page.AddChild(frame);
            HBoxContainer row = services.Ui.Row(5);
            frame.AddChild(row);
            row.AddChild(services.Ui.Picture(face, new Vector2(Fit(face), Fit(face))));
            LineEdit word = new LineEdit { Text = naming.GetValueOrDefault(id, name), MaxLength = 16, SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ShrinkCenter }.ShutMenuOnBack();
            word.TextChanged += text => naming[id] = text;
            word.TextSubmitted += Name;
            row.AddChild(word);

            void Name(string text)
            {
                word.ReleaseFocus();
                Christen(id, text);
            }

            foreach (Button button in (Button[])[services.Ui.Button("Call It That", () => Name(word.Text)), services.Ui.Button("Suggest", () => Name(""))])
            {
                button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                row.AddChild(button);
            }
        }
    }

    private void Christen(int id, string name)
    {
        naming.Remove(id);
        send(new PlayerCommand { Kind = CommandKind.Christen, Number = id, Text = name });
    }

    // A price beside what it buys, in red when the purse cannot meet it, as on every other shelf.
    private void Cost(HBoxContainer row, GameState state, int price)
    {
        HBoxContainer cost = services.Ui.Price(price, state.World.Money >= price ? null : services.Ui.Bad);
        cost.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(cost);
    }

    private void WindUps(VBoxContainer page, GameState state)
    {
        Note(page, "Wind-Up Friends", 8, services.Ui.Heading);

        foreach (PetInfo info in services.Catalog.Pets.Where(pet => pet.Builder == "tamsin"))
        {
            bool kept = state.Pets.Any(pet => pet.Kind == info.Kind);
            Rect2 strip = services.Art.Region("pet_" + info.Kind);
            AtlasTexture face = new() { Atlas = services.Art.Sheet, Region = new Rect2(strip.Position, new Vector2(strip.Size.X / 2, strip.Size.Y)) };
            IReadOnlyDictionary<string, int> materials = info.Materials ?? new Dictionary<string, int>();
            HBoxContainer row = Entry(page, face, $"A {info.Species}, which {info.Knack}{(kept ? " (yours already)" : "")}{(materials.Count == 0 ? "" : ": " + Costs(materials))}", Fit(face));
            HBoxContainer end = Aside(row);
            Cost(end, state, info.Price);
            Button build = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.AdoptPet, Text = info.Kind }));
            Bar(build, kept ? "Already kept." : Shortfall(state, materials, info.Price));
            end.AddChild(build);
        }

        Roll(page, "Names", [.. state.Pets.Where(pet => services.Catalog.Pets.Any(info => info.Kind == pet.Kind && info.Builder == "tamsin")).Select(pet => (pet.Id, services.Art.Coat("pet_" + pet.Kind, pet.Id), pet.Name))]);
    }

    private void Kennel(VBoxContainer page, GameState state)
    {
        Note(page, "Pets", 8, services.Ui.Heading);

        foreach ((string kind, int price) in services.Pets.Prices)
        {
            PetInfo info = services.Catalog.Pets.First(pet => pet.Kind == kind);
            bool kept = state.Pets.Any(pet => pet.Kind == kind);
            HBoxContainer row = Entry(page, "item_pet_" + kind, $"A {kind} that {info.Knack} once fond of you{(kept ? " (yours already)" : "")}. Treats: {Listed(info.Treats)}");
            Cost(row, state, price);
            Button take = services.Ui.Button("Adopt", () => send(new PlayerCommand { Kind = CommandKind.AdoptPet, Text = kind }));
            Bar(take, kept ? "Already kept." : state.World.Money < price ? "Not enough gold." : null);
            row.AddChild(take);
        }

        Roll(page, "Names", [.. state.Pets.Select(pet => (pet.Id, services.Art.Coat("pet_" + pet.Kind, pet.Id), pet.Name))]);
    }

    private void Collection(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, $"Collection {state.World.Collection.Count}/{services.Catalog.Collectibles.Count}", 8, services.Ui.Heading);
        HashSet<string> offered = [];

        for (int slot = 0; slot < self.Inventory.Count; slot++)
        {
            if (self.Inventory[slot] is { } stack && services.Catalog.Collectibles.Contains(stack.Item) && !state.World.Collection.Contains(stack.Item) && offered.Add(stack.Item))
            {
                int index = slot;
                HBoxContainer row = Entry(page, "item_" + stack.Item, services.Catalog.Items[stack.Item].Name);
                row.AddChild(services.Ui.Button("Donate", () => send(new PlayerCommand { Kind = CommandKind.Donate, Number = index })));
            }
        }

        foreach (CollectionSet set in services.Catalog.CollectionSets)
        {
            int held = set.Items.Count(state.World.Collection.Contains);
            Note(page, $"{set.Name} {held}/{set.Items.Count}{(state.World.Total("set_" + set.Id) > 0 ? ", complete" : "")}", 7, state.World.Total("set_" + set.Id) > 0 ? services.Ui.Good : null);
        }
    }

    private Label Note(VBoxContainer page, string text, int size = 7, Color? color = null, int width = 290)
    {
        Label label = services.Ui.Text(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(width, 0);
        page.AddChild(label);
        return label;
    }

    // An effect lasts while the day's minute is before its end, which falls where a part of the day begins or at bed.
    private string Until(float ends)
        => Enum.GetValues<DayPhase>().Cast<DayPhase?>().FirstOrDefault(phase => phase!.Value.Begins >= ends) is { } over ? $"the {over.Label.ToLowerInvariant()}" : "bed";

    private HBoxContainer Entry(VBoxContainer page, string icon, string text)
    {
        Texture2D picture = services.Art.Get(icon);
        return Hinted(Entry(page, picture, text, Fit(picture)), icon, text);
    }

    // Pixel art stays even only at a whole number of times its size, or a whole fraction of it.
    private int Fit(Texture2D picture)
    {
        int side = Math.Max(picture.GetWidth(), picture.GetHeight());
        return side <= 10 ? side * 2 : side <= 28 ? side : side / ((side + 23) / 24);
    }

    // A row that shows an item tells of it when pointed at, unless the icon only stands for something else, such as a festival or a hidden entry.
    private HBoxContainer Hinted(HBoxContainer row, string icon, string text)
    {
        if (icon.StartsWith("item_", StringComparison.Ordinal) && services.Catalog.Items.TryGetValue(icon["item_".Length..], out ItemInfo? shown) && text.Contains(shown.Name, StringComparison.OrdinalIgnoreCase))
        {
            ((Control)row.GetParent()).TooltipText = services.Catalog.Describe(icon["item_".Length..]);
        }

        return row;
    }

    private HBoxContainer Entry(VBoxContainer page, Texture2D icon, string text, int size)
    {
        PanelContainer strip = services.Ui.Strip();
        page.AddChild(strip);
        HBoxContainer row = services.Ui.Row(5);
        strip.AddChild(row);
        row.AddChild(services.Ui.Picture(icon, new Vector2(size, size)));
        Label label = services.Ui.Text(text, 7);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(label);
        row.ChildEnteredTree += added => Centered(added, size);
        return row;
    }

    // A button beside words that run to several lines stays as tall as the row's picture, in the middle of them, rather than stretching to their height.
    private void Centered(Node added, int height)
    {
        if (added is BaseButton button)
        {
            button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            button.CustomMinimumSize = new Vector2(button.CustomMinimumSize.X, MathF.Max(button.CustomMinimumSize.Y, height));
        }
    }

    // A greyed button says why in a few words where it is pointed at.
    private void Bar(Button button, string? why)
    {
        button.Disabled = why is not null;
        button.TooltipText = why ?? "";
    }

    private string? Unbuyable(GameState state, PlayerState self, ItemInfo info, int price)
        => state.World.Money < price ? "Not enough gold."
            : info.Kind == ItemKind.Tool && self.Inventory.CarriesTool(info.Id) ? "Already carried."
            : !self.Inventory.HasRoom(info) ? "Your pack is full."
            : null;

    private string? Unmade(PlayerState self, RecipeInfo recipe, ItemInfo item)
        => self.Level(SkillKind.Cooking) < recipe.Cooking ? "Cooking is too low."
            : !self.Inventory.Covers(recipe.Ingredients) ? "Not enough materials."
            : item.Kind == ItemKind.Tool && self.Inventory.CarriesTool(recipe.Output) ? "Already carried."
            : !self.Inventory.HasRoomAfter(recipe.Ingredients, item) ? "Your pack is full."
            : null;

    // What follows the words of a row goes on a row of its own at large text, or it would squeeze them into a sliver.
    private HBoxContainer Aside(HBoxContainer row)
    {
        if (services.Art.Access.TextScale <= 100)
        {
            return row;
        }

        Node strip = row.GetParent();
        VBoxContainer stack = services.Ui.Column(2);
        strip.RemoveChild(row);
        strip.AddChild(stack);
        stack.AddChild(row);
        HBoxContainer below = services.Ui.Row(5);
        below.Alignment = BoxContainer.AlignmentMode.End;
        stack.AddChild(below);
        return below;
    }

    private HBoxContainer Offer(VBoxContainer page, string icon, string text, int price, bool affordable)
    {
        PanelContainer strip = services.Ui.Strip();
        page.AddChild(strip);
        HBoxContainer row = services.Ui.Row(5);
        strip.AddChild(row);
        Texture2D picture = services.Art.Get(icon);
        row.AddChild(services.Ui.Picture(picture, Vector2.One * Fit(picture)));
        Label label = services.Ui.Text(text, 7);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        label.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(label);
        HBoxContainer cost = services.Ui.Price(price, affordable ? null : services.Ui.Bad);
        cost.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(cost);
        row.ChildEnteredTree += added => Centered(added, Fit(picture));
        return Hinted(row, icon, text);
    }

    // Gold that a row pays out, worded so that it does not read as the price of the button beside it.
    private void Pays(HBoxContainer row, string word, int gold)
    {
        HBoxContainer pays = services.Ui.Row(3);
        pays.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        pays.AddChild(services.Ui.Text(word, 7));
        pays.AddChild(services.Ui.Price(gold));
        row.AddChild(pays);
    }

    // The line of a row that names what it takes besides gold, which is shown as a figure of its own.
    private string Needs(IReadOnlyDictionary<string, int> materials)
        => materials.Count == 0 ? "" : $"\nNeeds: {Costs(materials)}";

    private string Costs(IReadOnlyDictionary<string, int> costs, int gold = 0)
        => string.Join(", ", costs.Select(cost => $"{services.Catalog.Items[cost.Key].Name} x{cost.Value}").Concat(gold > 0 ? [$"{gold:N0}g"] : []));

    private GridContainer Grid(VBoxContainer page, IReadOnlyList<ItemStack?> slots, Action<int> pressed)
    {
        GridContainer grid = new() { Columns = 12 };
        grid.AddThemeConstantOverride("h_separation", 1);
        grid.AddThemeConstantOverride("v_separation", 1);

        for (int index = 0; index < slots.Count; index++)
        {
            int slot = index;
            SlotButton button = new();
            button.Show(slots[index], services.Catalog, services.Art, slot == picked);
            button.Pressed += () => pressed(slot);
            grid.AddChild(button);
        }

        PanelContainer shelf = services.Ui.Strip();
        shelf.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        shelf.AddChild(grid);
        page.AddChild(shelf);
        return grid;
    }

    private void Pack(VBoxContainer page, GameState state, PlayerState self)
    {
        // What was picked may since have been eaten or thrown away, and whatever lands in its slot after it was never picked.
        if (picked >= 0 && self.Inventory[picked]?.Item != pickedItem)
        {
            picked = -1;
        }

        // No purse is shown before the settlement has any reason to have one.
        if (state.World.Money > 0 || state.Villagers.Values.Any(villager => villager.Arrived))
        {
            page.AddChild(services.Ui.Price(state.World.Money));
        }

        Grid(page, self.Inventory, slot =>
        {
            if (picked >= 0 && picked != slot)
            {
                send(new PlayerCommand { Kind = CommandKind.Swap, Number = picked, Other = slot });
                picked = -1;
            }
            else
            {
                picked = picked == slot || self.Inventory[slot] is null ? -1 : slot;
                pickedItem = self.Inventory[slot]?.Item ?? "";
            }
        });

        if (picked >= 0 && self.Inventory[picked] is { } stack)
        {
            ItemInfo info = services.Catalog.Items[stack.Item];
            PanelContainer card = services.Ui.Inset();
            page.AddChild(card);
            HBoxContainer body = services.Ui.Row(6);
            card.AddChild(body);
            TextureRect portrait = services.Ui.Picture(services.Art.Get("item_" + info.Id), new Vector2(24, 24));
            portrait.SizeFlagsVertical = SizeFlags.ShrinkBegin;
            body.AddChild(portrait);
            VBoxContainer text = services.Ui.Column(2);
            text.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            body.AddChild(text);
            text.AddChild(services.Ui.Text(info.Name, 8, services.Ui.Heading));

            if (info.Price > 0 && !info.IsAward)
            {
                HBoxContainer worth = services.Ui.Row(3);
                worth.AddChild(services.Ui.Text("sells for", 7));
                // The same sum the merchant and the supper pay, with whatever raises it.
                worth.AddChild(services.Ui.Price(services.Economy.ValueOf(new SimContext(state, services.Catalog, Random.Shared), self, info.Id)));
                text.AddChild(worth);
            }

            if (info.Fill + info.Health > 0)
            {
                int percent = self.Relish(info, services.Catalog.Lore(state.World, BookEffect.Meals));
                Note(text, $"+{info.Fill * percent / 100} fill, +{info.Health * percent / 100} health", 7, services.Ui.Good, 240);
            }

            if (info.Kind == ItemKind.Ring)
            {
                Note(text, $"Worn, {Boon(info.Id)}.", 7, null, 240);
            }

            HBoxContainer row = services.Ui.Row();
            int slot = picked;

            if (info.Kind == ItemKind.Tackle)
            {
                Note(text, $"{(services.Catalog.Gear.ContainsKey(info.Id) ? "Carried" : "On the line")}, {Knack(info.Id)}.", 7, null, 240);
            }

            if (info.Kind == ItemKind.Boots)
            {
                Note(text, $"Worn, {Tread(info.Id)}.", 7, null, 240);
            }

            if (info.Kind == ItemKind.Armor)
            {
                Note(text, $"Worn, {Plate(info.Id)}.", 7, null, 240);
            }

            if (info.Kind is ItemKind.Ring or ItemKind.Hat or ItemKind.Tackle or ItemKind.Boots or ItemKind.Armor)
            {
                row.AddChild(services.Ui.Button(info.Kind == ItemKind.Tackle ? "Fit to Rod" : "Wear", () =>
                {
                    send(new PlayerCommand { Kind = CommandKind.Equip, Number = slot });
                    picked = -1;
                }));
            }

            if (services.Catalog.Brews.FirstOrDefault(brew => brew.Id == info.Id) is { } drink)
            {
                Note(text, $"Drunk: {drink.Description} Lasts the rest of this part of the day and the next, in place of any other brew.", 7, null, 240);
            }

            if (info.IsEdible)
            {
                Button eat = services.Ui.Button(info.Kind == ItemKind.Brew ? "Drink" : "Eat", () => send(new PlayerCommand { Kind = CommandKind.Eat, Number = slot }));
                // Nobody eats in their sleep, or on a full stomach what would do nothing more for them.
                Bar(eat, self.Activity == PlayerActivity.Sleeping ? "Asleep." : !self.Wants(info) ? "Not hungry." : null);
                row.AddChild(eat);
            }

            if (info.Stacks)
            {
                row.AddChild(services.Ui.Button("Throw Away", () => send(new PlayerCommand { Kind = CommandKind.Trash, Number = slot })));
            }

            text.AddChild(row);
        }

        if (self.Map == "home")
        {
            // A tent has no boards until some are laid: its first floor is the earth it stands on.
            IReadOnlyList<StyleInfo> floors = state.World.HomeTier == 0
                ? [new() { Id = "dirt", Name = "Bare earth" }, .. services.Catalog.Floors.Skip(1)]
                : services.Catalog.Floors;
            Decor(page, "floor", "Floor", "Change Floor", floors, state.World.FloorStyle);
            Decor(page, "wall", "Walls", "Change Walls", services.Catalog.Walls, state.World.WallStyle);
            Decor(page, "paint", "Outside Paint", "Change Paint", services.Catalog.Paints, state.World.PaintStyle);
            Rooms(page, state, self);
        }

        // Sorting moves things about, so anything picked up is put down first.
        Button sort = services.Ui.IconButton("ui_sort", "Sort", () =>
        {
            picked = -1;
            send(new PlayerCommand { Kind = CommandKind.Sort });
        });
        sort.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;

        page.AddChild(sort);
    }

    private void Character(VBoxContainer page, GameState state, PlayerState self)
    {
        PanelContainer card = services.Ui.Inset();
        page.AddChild(card);
        HBoxContainer body = services.Ui.Row(8);
        card.AddChild(body);
        body.AddChild(new CharacterPreview(services)
        {
            Look = self.Appearance,
            Dye = services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == self.Outfit) is { } dyed ? Color.FromHtml(dyed.Color).ToHtml(false) : null,
        });
        VBoxContainer facts = services.Ui.Column(2);
        facts.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        facts.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        body.AddChild(facts);
        facts.AddChild(services.Ui.Text(self.Name, 8, services.Ui.Heading));
        facts.AddChild(services.Ui.Text($"Health {self.Health}/{self.MaxHealth}", 7));
        facts.AddChild(services.Ui.Text(self.Hunger == Hunger.Fed ? $"Fullness {self.Fullness}/{self.MaxFullness}" : $"Fullness {self.Fullness}/{self.MaxFullness}, {self.Hunger.Word}", 7));
        Button customize = services.Ui.Button("Customize", () => Open(MenuPage.Wardrobe));
        customize.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        facts.AddChild(customize);

        if (self.Meal.Length > 0 && services.Catalog.Items.TryGetValue(self.Meal, out ItemInfo? meal))
        {
            Entry(page, "item_" + meal.Id, $"Day's meal: {meal.Name}, tier {new string('I', self.MealTier)}.");
        }

        foreach ((BuffKind kind, ActiveBuff active) in self.ActiveBuffs())
        {
            Entry(page, kind.Icon, $"{new MealBuff(kind, active.Potency).Telling}.");
        }

        // The switch matters only once there is a day's meal to keep, and stays while it is on.
        if (self.Meal.Length > 0 || self.KeepMeal)
        {
            CheckBox keep = new() { Text = "Keep Better Meal", ButtonPressed = self.KeepMeal, FocusMode = FocusModeEnum.All };
            keep.Toggled += on => send(new PlayerCommand { Kind = CommandKind.KeepMeal, Number = on ? 1 : 0 });
            page.AddChild(keep);
        }

        if (services.Catalog.Brews.FirstOrDefault(brew => brew.Effect == self.ActiveBrew(state.Minutes)) is { } drunk)
        {
            Entry(page, "item_" + drunk.Id, $"{services.Catalog.Items[drunk.Id].Name} until {Until(self.BrewUntil)}.");
        }

        if (self.Ring is { } worn)
        {
            HBoxContainer wearing = Entry(page, "item_" + worn, $"Wearing the {services.Catalog.Items[worn].Name.InSentence}: {Boon(worn)}.");
            wearing.AddChild(services.Ui.Button("Take Off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -1 })));
        }

        if (self.Hat is { } hat)
        {
            HBoxContainer wearing = Entry(page, "item_" + hat, $"Wearing the {services.Catalog.Items[hat].Name.InSentence}.");
            wearing.AddChild(services.Ui.Button("Take Off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -2 })));
        }

        if (self.Tackle is { } tackle)
        {
            HBoxContainer fitted = Entry(page, "item_" + tackle, $"{(services.Catalog.Gear.ContainsKey(tackle) ? "Carrying" : "On your line")}, the {services.Catalog.Items[tackle].Name.InSentence}: {Knack(tackle)}.");
            fitted.AddChild(services.Ui.Button("Take Off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -3 })));
        }

        if (self.Boots is { } boots)
        {
            HBoxContainer shod = Entry(page, "item_" + boots, $"On your feet, the {services.Catalog.Items[boots].Name.InSentence}: {Tread(boots)}.");
            shod.AddChild(services.Ui.Button("Take Off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -4 })));
        }

        if (self.Armor is { } armor)
        {
            HBoxContainer plated = Entry(page, "item_" + armor, $"On your back, the {services.Catalog.Items[armor].Name.InSentence}: {Plate(armor)}.");
            plated.AddChild(services.Ui.Button("Take Off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -5 })));
        }

        foreach (EnchantInfo setting in services.Catalog.Enchants.Where(setting => self.Enchanted(setting.Id)))
        {
            Entry(page, "item_" + setting.Gem, $"Set in your {(setting.Tool == "weapon" ? "weapons" : setting.Tool.Replace('_', ' '))}, {setting.Name}: {setting.Description}");
        }

        // The settlement's dye book is what is on the rail, so the choice is open once a colour has been made.
        if (state.World.Dyes.Count > 0 || self.Outfit is not null)
        {
            List<string?> rail = [null, .. services.Catalog.Dyes.Where(dye => state.World.Dyes.Contains(dye.Id)).Select(dye => dye.Id)];
            string? next = rail[(Math.Max(0, rail.IndexOf(self.Outfit)) + 1) % rail.Count];
            DyeInfo? tinted = services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == self.Outfit);
            HBoxContainer outfit = Entry(page, tinted is null ? "item_linen_bolt" : "item_" + tinted.Item, tinted is null ? "Your clothes are as they came." : $"Your outfit is dyed {tinted.Name.ToLowerInvariant()}.");
            outfit.AddChild(services.Ui.Button("Change Outfit", () => send(new PlayerCommand { Kind = CommandKind.Outfit, Text = next ?? "" })));
        }

        Rides(page, state, self);

        if (self.Practice.Values.Any(practiced => practiced > 0))
        {
            Skills(page, state, self);
        }
    }

    // The home is everyone's, so what is chosen here shows to all.
    private void Decor(VBoxContainer page, string part, string label, string press, IReadOnlyList<StyleInfo> styles, int chosen)
    {
        int now = Math.Clamp(chosen, 0, styles.Count - 1);
        HBoxContainer row = Entry(page, styles[now].Id, $"{label}: {styles[now].Name.ToLowerInvariant()} ({now + 1} of {styles.Count}).");
        row.AddChild(services.Ui.Button(press, () => send(new PlayerCommand { Kind = CommandKind.Decorate, Text = part, Number = (now + 1) % styles.Count })));
    }

    // The next level of each room that can be added to the home.
    private void Rooms(VBoxContainer page, GameState state, PlayerState self)
    {
        foreach (RoomInfo room in services.Catalog.Rooms.Where(known => known.Level == state.World.Rooms.GetValueOrDefault(known.Room) + 1))
        {
            HBoxContainer row = Entry(page, "item_" + room.Fixture, $"{room.Name}: {room.Telling}{Needs(room.Materials)}");

            HBoxContainer end = Aside(row);

            if (room.Gold > 0)
            {
                Cost(end, state, room.Gold);
            }

            Button build = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Room, Text = room.Id }));
            Bar(build, state.World.HomeTier < room.Tier ? "Needs a bigger home." : state.World.Money < room.Gold ? "Not enough gold." : !self.Inventory.Covers(room.Materials) ? "Not enough materials." : null);
            end.AddChild(build);
        }

        foreach (FurnitureSet set in services.Catalog.FurnitureSets)
        {
            int have = set.Pieces.Count(state.World.Standing.Contains);
            Note(page, $"{set.Name} set: {have}/{set.Pieces.Count}{(state.World.Furnished.Contains(set.Id) ? ", " + set.Telling : "")}", 7);
        }
    }

    private void Craft(VBoxContainer page, GameState state, PlayerState self)
    {
        List<RecipeInfo> known = [.. services.Catalog.Recipes
            .Where(recipe => (villager == "" || services.Catalog.StationOf(recipe) == villager) && recipe.Taught(state) && recipe.KnownBy(state) && recipe.Renown <= state.World.Total("supper_renown") && recipe.Ingredients.Keys.All(self.Seen.Contains))
            .OrderBy(Shelf)];

        if (known.Count == 0)
        {
            Note(page, "Nothing to make yet.", 8);
            return;
        }

        RecipeInfo chosen = known.FirstOrDefault(recipe => recipe.Output == made) ?? known.FirstOrDefault(recipe => self.Inventory.Covers(recipe.Ingredients)) ?? known[0];
        // Once it can be made it is kept, so that what is picked up while the page is open does not put another recipe under a live Make button.
        if (self.Inventory.Covers(chosen.Ingredients))
        {
            made = chosen.Output;
        }

        Workings(state, self, chosen);

        if (services.Catalog.PrepOf(state, self) is { } meal)
        {
            HBoxContainer prep = Entry(page, "item_" + meal.Output, $"Meal for the day: {services.Catalog.Items[meal.Output].Name}.");
            HBoxContainer after = Aside(prep);
            Pays(after, "Worth", services.Catalog.Items[meal.Output].Price);
            after.AddChild(services.Ui.Button("Cook", () => send(new PlayerCommand { Kind = CommandKind.Prep })));
        }

        foreach (IGrouping<int, RecipeInfo> shelf in known.GroupBy(Shelf))
        {
            Note(page, shelf.Key switch { 0 => state.World.Dishes.Count == 0 ? "Kitchen" : $"Kitchen ({state.World.Dishes.Count} dishes cooked)", 1 => "Machines", 2 => "Things to Set Down", _ => "Gear and Supplies" }, 8, services.Ui.Heading);
            GridContainer grid = new() { Columns = 13, SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
            grid.AddThemeConstantOverride("h_separation", 1);
            grid.AddThemeConstantOverride("v_separation", 1);
            page.AddChild(grid);

            foreach (RecipeInfo recipe in shelf)
            {
                SlotButton slot = new() { Name = recipe.Output };
                slot.Show(new ItemStack { Item = recipe.Output, Count = recipe.Count }, services.Catalog, services.Art, recipe == chosen);
                // What cannot be made yet is drawn faint, so that what can stands out.
                slot.SelfModulate = self.Inventory.Covers(recipe.Ingredients) ? Colors.White : new Color(1, 1, 1, 0.6f);

                foreach (CanvasItem part in slot.GetChildren().OfType<TextureRect>())
                {
                    part.Modulate = self.Inventory.Covers(recipe.Ingredients) ? Colors.White : new Color(0.55f, 0.45f, 0.4f, 0.55f);
                }

                slot.Pressed += () => made = recipe.Output;
                grid.AddChild(slot);
            }
        }
    }

    // Which part of the craft page a recipe is found on.
    private int Shelf(RecipeInfo recipe)
    {
        ItemKind kind = services.Catalog.Items[recipe.Output].Kind;
        return kind == ItemKind.Food ? 0 : services.Catalog.Machines.Any(machine => machine.Machine == recipe.Output) ? 1 : kind == ItemKind.Placeable ? 2 : 3;
    }

    // The card over the grid: what is picked, what goes into it against what is carried, and the making of it.
    private void Workings(GameState state, PlayerState self, RecipeInfo recipe)
    {
        ItemInfo item = services.Catalog.Items[recipe.Output];
        PanelContainer strip = services.Ui.Strip();
        pinned.AddChild(strip);
        HBoxContainer row = services.Ui.Row(5);
        strip.AddChild(row);
        TextureRect picture = services.Ui.Picture(services.Art.Get("item_" + recipe.Output), new Vector2(24, 24));
        picture.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(picture);
        VBoxContainer words = services.Ui.Column(1);
        words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        row.AddChild(words);
        Note(words, recipe.Count > 1 ? $"{item.Name} x{recipe.Count}" : item.Name, 8, services.Ui.Heading, 190);
        HFlowContainer needs = new() { CustomMinimumSize = new Vector2(190, 0) };
        needs.AddThemeConstantOverride("h_separation", 8);
        needs.AddThemeConstantOverride("v_separation", 0);
        words.AddChild(needs);

        foreach ((string ingredient, int count) in recipe.Ingredients)
        {
            int carried = self.Inventory.CountOf(ingredient);
            needs.AddChild(services.Ui.Text($"{services.Catalog.Items[ingredient].Name} {carried}/{count}", 7, carried >= count ? services.Ui.Good : services.Ui.Bad));
        }

        if (item.Tier > 0)
        {
            words.AddChild(services.Ui.Text($"Tier {new string('I', item.Tier)}: {string.Join(", ", item.Buffs.Select(buff => $"{buff.Kind} {buff.Numeral}"))}", 7));
        }

        if (recipe.Cooking > 0)
        {
            words.AddChild(services.Ui.Text($"Cooking {self.Level(SkillKind.Cooking)}/{recipe.Cooking}", 7, self.Level(SkillKind.Cooking) >= recipe.Cooking ? services.Ui.Good : services.Ui.Bad));
        }

        if (item.Kind == ItemKind.Food && !state.World.Dishes.Contains(recipe.Output))
        {
            words.AddChild(services.Ui.Text("Not yet in the cookbook.", 6));
        }

        // Both are always there, so that a gamepad's place in the grid below does not shift as the pack changes.
        Button make = services.Ui.Button("Make", () => Make(recipe, 1));
        Bar(make, Unmade(self, recipe, item));
        Button handful = services.Ui.Button("x5", () => Make(recipe, 5));
        Bar(handful, Unmade(self, recipe, item) ?? (!services.Catalog.Items[recipe.Output].Stacks ? "Made one at a time." : !self.Inventory.Covers(recipe.Ingredients.ToDictionary(cost => cost.Key, cost => cost.Value * 2)) ? "Not enough materials." : null));

        HBoxContainer beside = Aside(row);

        foreach (Button button in (Button[])[make, handful])
        {
            button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            beside.AddChild(button);
        }
    }

    // Making a thing keeps it picked, so that running short of it does not leave another under the button.
    private void Make(RecipeInfo recipe, int times)
    {
        made = recipe.Output;
        send(new PlayerCommand { Kind = CommandKind.Craft, Text = recipe.Output, Number = times });
    }

    private void Journal(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        // The book is long, so the headings that matter most are a press away from anywhere in it.
        HBoxContainer leaves = services.Ui.Row(2);
        pinned.AddChild(leaves);
        WorldFacts world = state.World;

        if (world.Songs.Count > 0)
        {
            page.AddChild(services.Ui.Button("Play a Song", () => Open(MenuPage.Songs)));
        }

        if (self.Errands.Count > 0 || services.Catalog.Villagers.Any(info => services.Errands.Open(services.Catalog, self, info.Id) is not null))
        {
            Errands(page, self);
        }

        if (self.Petals.Count > 0)
        {
            Petals(page, self);
        }

        Missing(page, state);
        Household(page, state, self);

        if (world.Pages > 0)
        {
            Founders(page, state);
        }

        if (world.Lore.Any(id => services.Catalog.Chronicle.Any(entry => entry.Id == id)) || world.Told.Count > 0)
        {
            Chronicle(page, state);
        }

        if (world.Bottles > 0)
        {
            Messages(page, state);
        }

        Tavern(page, state, self);

        if (world.Hunted.Count > 0 || world.Total("arena_best") > 0 || world.Totals.Keys.Any(key => key.StartsWith("slain_", StringComparison.Ordinal)))
        {
            Ledger(page, state);
            Bestiary(page, state);
        }

        if (world.Total("islands") > 0)
        {
            FarWaters(page, state);
        }

        bool records = world.Books.Count + world.Insects.Count + world.TideFinds.Count + world.Birds.Count + world.Daydreams.Count + world.Hybrids.Count + world.Arrangements.Count + world.Paintings.Count + world.Fish.Count + world.Collection.Count > 0
            || world.Total("hiders_found") > 0 || world.Cleared.Contains("seastair") || world.SlimeColours.Count > 0 || world.Brews.Count + world.Dyes.Count + world.Pressed.Count > 0;

        if (records)
        {
            Section(leaves, page, "Records");
        }

        if (world.Books.Count > 0)
        {
            LostBooks(page, state);
        }

        if (world.Insects.Count > 0)
        {
            FieldGuide(page, state);
        }

        if (world.TideFinds.Count + world.Birds.Count > 0)
        {
            Birdwatching(page, state);
        }

        if (world.Daydreams.Count > 0)
        {
            Skywatching(page, state);
        }

        if (world.Hybrids.Count > 0)
        {
            Flowers(page, state);
        }

        if (world.Arrangements.Count > 0)
        {
            Arranging(page, state);
        }

        if (world.Paintings.Count > 0)
        {
            Gallery(page, state);
        }

        Slimes(page, state, self);

        if (world.Fish.Count > 0)
        {
            Angling(page, state);
        }

        Beacon(page, state);
        Records(page, state, self);
        BrewBook(page, state, self);
        DyeBook(page, state);
        FlowerBook(page, state);
        HideAndSeek(page, state);

        if (world.Collection.Count > 0)
        {
            Note(page, $"Collection {world.Collection.Count}: {string.Join(", ", world.Collection.Select(item => services.Catalog.Items[item].Name))}");
        }

        if (state.Animals.Count > 0)
        {
            Note(page, "Animals", 8, services.Ui.Heading);

            foreach (AnimalState animal in state.Animals)
            {
                Note(page, $"{animal.Name} the {services.Catalog.Animals[animal.Kind].Name.ToLowerInvariant()}, {(animal.Affection >= 100 ? "very fond of you" : animal.Affection >= 40 ? "friendly" : "still shy")}{(animal.IsYoung(state.World.Day) ? ", still little" : "")}{(animal.Golden ? ", golden" : "")}{(animal.Expecting ? ", expecting" : "")}{(animal.Fed ? "" : ", waiting for hay")}");
            }

            Note(page, $"Hay in store: {state.World.Total("hay")}");
        }

        if (state.Pets.Count > 0)
        {
            Note(page, "Pets", 8, services.Ui.Heading);

            foreach (PetState pet in state.Pets)
            {
                Note(page, $"{pet.Name} the {services.Catalog.Pets.First(known => known.Kind == pet.Kind).Species}, {(pet.Affection >= 100 ? "devoted" : pet.Affection >= 60 ? "very fond of you" : pet.Affection >= 30 ? "friendly" : "still shy")}");
            }
        }

        if (world.Achievements.Count > 0)
        {
            Section(leaves, page, "Awards");
            Note(page, $"Achievements {world.Achievements.Count}", 8, services.Ui.Heading);

            foreach (AchievementInfo goal in services.Catalog.Achievements.Where(goal => world.Achievements.Contains(goal.Id)))
            {
                Note(page, $"* {goal.Name}: {goal.Description}", 7, services.Ui.Good);
            }
        }

        // One heading alone has nowhere to turn to.
        leaves.Visible = sections.Count > 1;

        if (page.GetChildCount() == 0)
        {
            Note(page, "Nothing recorded yet.");
        }
    }

    private void People(VBoxContainer page, GameState state, PlayerState self)
    {
        List<VillagerInfo> here = [.. services.Catalog.Villagers.Where(info => state.Villagers[info.Id].Arrived)];

        if (here.Count == 0)
        {
            Note(page, "Nobody has moved in yet.");
            return;
        }

        foreach (VillagerInfo info in here)
        {
            VillagerState other = state.Villagers[info.Id];
            Relationship? bond = self.Relationships.GetValueOrDefault(info.Id);
            PanelContainer card = services.Ui.Strip();
            page.AddChild(card);
            HBoxContainer row = services.Ui.Row(6);
            card.AddChild(row);
            PanelContainer frame = services.Ui.Well();
            frame.SizeFlagsVertical = SizeFlags.ShrinkBegin;
            frame.AddChild(services.Ui.Picture(services.Characters.Face(state, info), new Vector2(36, 36)));
            row.AddChild(frame);
            VBoxContainer words = services.Ui.Column(2);
            words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(words);

            // The role goes under the name where larger text leaves no room for it beside.
            HFlowContainer title = new();
            title.AddThemeConstantOverride("h_separation", 4);
            title.AddThemeConstantOverride("v_separation", 0);
            words.AddChild(title);
            title.AddChild(services.Ui.Text(info.Name, 8, services.Ui.Heading));
            title.AddChild(services.Ui.Text(info.Role, 6));
            BondInfo level = services.Catalog.Bonds[bond?.Level ?? 0];
            words.AddChild(services.Ui.Text(level.Name, 7, Color.FromHtml(level.Color)));
            string love = bond?.Status switch { RelationshipStatus.Dating => "Courting you", RelationshipStatus.Married => "Married to you", _ => other.Partner is null ? "" : "Spoken for" };
            string today = string.Join(", ", new[] { bond?.TalkedToday == true ? "talked" : "", bond?.GiftedToday == true ? "gift given" : "" }.Where(part => part.Length > 0));
            string facts = string.Join(". ", new[] { love, $"Feeling {other.Mood}", today.Length > 0 ? today[..1].ToUpperInvariant() + today[1..] : "" }.Where(part => part.Length > 0)) + ".";
            Note(words, facts, 6, null, 200);

            if (other.Following is null && other.Doing(state.Minutes) is { } doing)
            {
                string company = doing.Companions.Count == 0 ? "" : ", with " + string.Join(" and ", doing.Companions.Select(id => services.Catalog.Villager(id)?.Name ?? id));
                Note(words, char.ToUpperInvariant(doing.Activity[0]) + doing.Activity[1..] + company + ".", 6, null, 200);
            }

            if (bond is { Task: { } wanted })
            {
                Note(words, $"Wants {wanted.Count} {services.Catalog.Items[wanted.Item].Name.InSentence.Counted(wanted.Count)} from you.", 6, services.Ui.Heading, 200);
            }

            if (bond is { Level: >= 2 })
            {
                Note(words, $"Loves {string.Join(", ", info.Loved.Select(item => services.Catalog.Items[item].Name))}.", 6, null, 200);
            }

            foreach (string place in state.Whereabouts(services.Catalog, self, info.Id))
            {
                Note(words, place, 6, null, 200);
            }

            if (bond is { Level: >= 2 })
            {
                foreach (string tie in services.Bonds.Facts(new SimContext(state, services.Catalog, Random.Shared), info.Id).Take(3))
                {
                    Note(words, tie, 6, null, 200);
                }
            }
        }

        IReadOnlyList<string> heard = services.Bonds.Heard(new SimContext(state, services.Catalog, Random.Shared), self);

        if (heard.Count > 0)
        {
            Note(page, "Rumors You Have Heard", 8, services.Ui.Heading);

            foreach (string rumor in heard)
            {
                Note(page, rumor, 6, null, 200);
            }
        }
    }

    private void HideAndSeek(VBoxContainer page, GameState state)
    {
        int found = state.World.Total("hiders_found");

        if (found == 0)
        {
            return;
        }

        Note(page, "Hide and Seek", 8, services.Ui.Heading);
        Note(page, $"Neighbors found: {found}. Hiding places seen through: {string.Join(", ", state.World.HidingPlaces.Order(StringComparer.Ordinal))}.");
    }

    // A tab turns to whatever is added to the page next, which an empty marker holds the place of.
    private void Section(HBoxContainer leaves, VBoxContainer page, string name)
    {
        Control mark = new();
        page.AddChild(mark);
        Button? tab = null;
        tab = services.Ui.Button(name, () => scroll.ScrollVertical = (int)sections.First(section => section.Tab == tab).First.Position.Y);
        tab.ThemeTypeVariation = "Tab";
        tab.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        services.Ui.Letter(tab, 6);
        leaves.AddChild(tab);
        sections.Add((mark, tab));
    }

    // The tab lit is that of the section filling most of the upper half of the page.
    private void MarkSection()
    {
        float middle = scroll.ScrollVertical + (scroll.Size.Y / 2);
        int reading = Math.Max(0, sections.FindLastIndex(section => section.First.Position.Y <= middle));

        for (int index = 0; index < sections.Count; index++)
        {
            sections[index].Tab.ThemeTypeVariation = index == reading ? "TabSelected" : "Tab";
        }
    }

    // Playing one closes the book, so that what it does can be seen. What is chosen stays here until the fire is lit, so a pack is never emptied by browsing.
    private void Cauldron(VBoxContainer page, GameState state, PlayerState self)
    {
        if (state.Maps[self.Map].ObjectAt(chest) is not { Item: "cauldron", Making: null })
        {
            Close();
            return;
        }

        pot.RemoveAll(item => self.Inventory.CountOf(item) == 0);

        PanelContainer shelf = services.Ui.Strip();
        pinned.AddChild(shelf);
        HBoxContainer over = services.Ui.Row(4);
        shelf.AddChild(over);
        over.AddChild(services.Ui.Picture(services.Art.Get("item_cauldron"), new Vector2(24, 24)));

        for (int place = 0; place < 3; place++)
        {
            Button socket = new() { Theme = services.Ui.Theme, ThemeTypeVariation = "Slot", CustomMinimumSize = new Vector2(24, 24), FocusMode = FocusModeEnum.None, Disabled = place >= pot.Count };

            if (place < pot.Count)
            {
                string item = pot[place];
                socket.Icon = services.Art.Get("item_" + item);
                socket.ExpandIcon = false;
                socket.TooltipText = $"{services.Catalog.Items[item].Name}: take out";
                socket.Pressed += () => pot.Remove(item);
            }

            over.AddChild(socket);
        }

        if (pot.Count >= 2)
        {
            BrewInfo? match = services.Alchemy.Match(services.Catalog, pot);
            string? verdict = match is not null && state.World.Brews.Contains(match.Id) ? $"This makes {services.Catalog.Items[match.Id].Name}."
                : match is null && state.World.Murk.Contains(services.Alchemy.Mix(pot)) ? "Tried before: it only makes murk."
                : null;

            if (verdict is not null)
            {
                Note(page, verdict, 8);
            }
        }

        Button light = services.Ui.Button("Light the Fire", () =>
        {
            send(new PlayerCommand { Kind = CommandKind.Brew, X = chest.X, Y = chest.Y, Text = string.Join(',', pot) });
            Close();
        });
        light.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        // At the far end, in line with the buttons below, where a step up from them finds it.
        light.SizeFlagsHorizontal = SizeFlags.Expand | SizeFlags.ShrinkEnd;
        Bar(light, pot.Count < 2 ? "Needs two ingredients." : pot.All(item => services.Catalog.Items[item].Kind == ItemKind.Gem) ? "Gems alone will not brew." : null);
        over.AddChild(light);

        if (state.World.Brews.Count > 0)
        {
            Note(page, "Brews You Know", 8, services.Ui.Heading);
        }

        foreach (BrewInfo brew in services.Catalog.Brews.Where(brew => state.World.Brews.Contains(brew.Id)))
        {
            HBoxContainer row = Entry(page, "item_" + brew.Id, $"{services.Catalog.Items[brew.Id].Name}: {Parts(brew)}");
            Button fill = services.Ui.Button("Fill", () =>
            {
                pot.Clear();
                pot.AddRange(brew.Ingredients);
            });
            Bar(fill, brew.Ingredients.Any(item => self.Inventory.CountOf(item) == 0) ? "Not in your pack." : null);
            row.AddChild(fill);
        }

        Note(page, "From Your Pack", 8, services.Ui.Heading);
        List<string> usable = [.. self.Inventory.OfType<ItemStack>().Select(stack => stack.Item).Distinct().Where(item => !pot.Contains(item) && services.Alchemy.Refusal(services.Catalog, item) is null)];

        if (usable.Count == 0)
        {
            Note(page, pot.Count == 0 ? "Nothing you carry will go in." : "Nothing else you carry will go in.");
        }

        foreach (string item in usable)
        {
            HBoxContainer row = Entry(page, "item_" + item, $"{services.Catalog.Items[item].Name}, Pack {self.Inventory.CountOf(item):N0}");
            Button add = services.Ui.Button("Add", () => pot.Add(item));
            Bar(add, pot.Count >= 3 ? "The pot is full." : null);
            row.AddChild(add);
        }
    }

    private string Parts(BrewInfo brew)
        => string.Join(" + ", brew.Ingredients.Select(item => services.Catalog.Items[item].Name));

    // What has been found, and where the rest are said to lie.
    private void LostBooks(VBoxContainer page, GameState state)
    {
        Note(page, $"Library {services.Catalog.Books.Count(book => state.World.Books.Contains(book.Id))}/{services.Catalog.Books.Count}", 8, services.Ui.Heading);

        foreach (BookInfo book in services.Catalog.Books)
        {
            bool found = state.World.Books.Contains(book.Id);
            Entry(page, found ? "icon_book" : "icon_book_lost", found ? $"{book.Title}: {book.Effect}" : $"???: {book.Hint}");
        }
    }

    private void BrewBook(VBoxContainer page, GameState state, PlayerState self)
    {
        if (!services.Catalog.Brews.Any(brew => state.Villagers[brew.Teacher].Arrived || state.World.Brews.Contains(brew.Id)))
        {
            return;
        }

        Note(page, $"Brew Book {services.Catalog.Brews.Count(brew => state.World.Brews.Contains(brew.Id))}/{services.Catalog.Brews.Count}", 8, services.Ui.Heading);

        foreach (BrewInfo brew in services.Catalog.Brews)
        {
            if (state.World.Brews.Contains(brew.Id))
            {
                Entry(page, "item_" + brew.Id, $"{services.Catalog.Items[brew.Id].Name}: {brew.Description} {Parts(brew)}.");
                continue;
            }

            // A good friend of the alchemist is let in on one part of the mix.
            bool trusted = (self.Relationships.GetValueOrDefault(brew.Teacher)?.Hearts ?? 0) >= brew.Hearts;
            string clue = trusted
                ? $"{services.Catalog.Villager(brew.Teacher)!.Name} says one part is {services.Catalog.Items[brew.Ingredients[0]].Name}."
                : $"{services.Catalog.Bonds[(brew.Hearts + 1) / 2].Name} with {services.Catalog.Villager(brew.Teacher)!.Name} would tell you more.";
            Entry(page, "item_murky_draught", $"???: {brew.Riddle} {clue}");
        }
    }

    private void DyeBook(VBoxContainer page, GameState state)
    {
        if (!state.Villagers["teasel"].Arrived && state.World.Dyes.Count == 0)
        {
            return;
        }

        Note(page, $"Dye Book {state.World.Dyes.Count}/{services.Catalog.Dyes.Count}", 8, services.Ui.Heading);

        foreach (DyeInfo dye in services.Catalog.Dyes)
        {
            if (state.World.Dyes.Contains(dye.Id))
            {
                Entry(page, "item_" + dye.Item, $"{dye.Name}: from {string.Join(", ", dye.Sources.Select(source => $"{services.Catalog.Items[source.Key].Name.InSentence} x{source.Value}"))}.");
                continue;
            }

            Entry(page, "item_linen_bolt", $"???: {dye.Hint}");
        }

        if (state.World.Commission is { } order && services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == order.Dye) is { } wanted)
        {
            Entry(page, "item_" + wanted.Item, $"The sewing circle wants {order.Count} {wanted.Name.InSentence} dye ({order.Given}/{order.Count}).");
        }
    }

    // The flowers pressed, shown once somebody can teach the press or anything has been pressed.
    private void FlowerBook(VBoxContainer page, GameState state)
    {
        if (!state.Villagers["elowen"].Arrived && state.World.Pressed.Count == 0)
        {
            return;
        }

        Note(page, $"Flower Book {state.World.Pressed.Count}/{services.Catalog.Blooms.Count}", 8, services.Ui.Heading);

        foreach (BloomInfo bloom in services.Catalog.Blooms.Values)
        {
            bool pressed = state.World.Pressed.Contains(bloom.Id);
            string when = bloom.Season is { } season ? season.ToString().ToLowerInvariant() : "no one season";
            Entry(page, pressed ? "item_" + bloom.Id : "item_pressed_flower", $"{(pressed ? services.Catalog.Items[bloom.Id].Name : "???")}: {when}");
        }
    }

    private void Songbook(VBoxContainer page, GameState state, PlayerState self)
    {
        // A song still to learn is listed only once its teacher lives here, so that nobody unmet is named.
        SongInfo[] songs = [.. services.Catalog.Songs.Where(song => state.World.Songs.Contains(song.Id) || state.Villagers.GetValueOrDefault(song.Teacher)?.Arrived is true)];

        if (songs.Length == 0)
        {
            Note(page, "No songs yet.", 8);
        }

        foreach (SongInfo song in songs)
        {
            if (!state.World.Songs.Contains(song.Id))
            {
                Entry(page, "item_song", $"???: {services.Catalog.Bonds[(song.Hearts + 1) / 2].Name} with {services.Catalog.Villager(song.Teacher)!.Name}");
                continue;
            }

            HBoxContainer row = Entry(page, "item_song", $"{song.Name}: {song.Effect}");
            bool played = self.Sung.GetValueOrDefault(song.Id) == state.World.Day;
            Button play = services.Ui.Button(played ? "Played" : "Play", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.PlaySong, Text = song.Id });
                Close();
            });
            Bar(play, played ? "Played already today." : null);
            row.AddChild(play);
        }
    }

    private void Petals(VBoxContainer page, PlayerState self)
    {
        Note(page, $"Sunpetals {self.Petals.Count}/{services.Catalog.Petals.Count}", 8, services.Ui.Heading);

        foreach (PetalInfo petal in services.Catalog.Petals)
        {
            Entry(page, "item_sunpetal", $"{(self.Petals.Contains(petal.Id) ? "* " : "")}{petal.Deed}");
        }
    }

    private void Skills(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, "Skills", 8, services.Ui.Heading);
        GridContainer ladder = new() { Columns = 4 };
        ladder.AddThemeConstantOverride("h_separation", 6);
        ladder.AddThemeConstantOverride("v_separation", 2);
        page.AddChild(ladder);

        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            ladder.AddChild(services.Ui.Picture(services.Art.Get("item_" + Emblem(skill)), new Vector2(16, 16)));
            ladder.AddChild(services.Ui.Text(skill.ToString(), 7));
            ladder.AddChild(Rungs(self.Level(skill), self.Toward(skill)));
            ladder.AddChild(services.Ui.Text($"{self.Level(skill)}", 7, services.Ui.Heading));
        }

        Mastery(page, self);

        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            foreach (IGrouping<int, PerkInfo> pair in services.Catalog.Perks.Where(perk => perk.Skill == skill && perk.Honor is null && self.Level(skill) >= perk.Level).GroupBy(perk => perk.Level))
            {
                if (pair.FirstOrDefault(perk => self.Perks.Contains(perk.Id)) is { } taken)
                {
                    Note(page, $"* {taken.Name}: {taken.Description}", 7, services.Ui.Good);
                    continue;
                }

                foreach (PerkInfo perk in pair)
                {
                    HBoxContainer row = Entry(page, "item_" + Emblem(skill), $"{skill}: {perk.Name}. {perk.Description}");
                    row.AddChild(services.Ui.Button("Take", () => send(new PlayerCommand { Kind = CommandKind.ChoosePerk, Text = perk.Id })));
                }
            }

            foreach (PerkInfo honor in services.Catalog.Perks.Where(perk => perk.Skill == skill && perk.Honor is { } earned && self.Level(skill) >= perk.Level && state.World.Achievements.Contains(earned)))
            {
                if (self.Perks.Contains(honor.Id))
                {
                    Note(page, $"* {honor.Name}: {honor.Description}", 7, services.Ui.Good);
                    continue;
                }

                HBoxContainer row = Entry(page, "item_" + Emblem(skill), $"{skill}: {honor.Name}. {honor.Description}");
                row.AddChild(services.Ui.Button("Take", () => send(new PlayerCommand { Kind = CommandKind.ChoosePerk, Text = honor.Id })));
            }
        }
    }

    // Ten rungs, set apart at five where the first perk is chosen; the next one fills as practice mounts.
    private HBoxContainer Rungs(int level, float toward)
    {
        HBoxContainer rungs = services.Ui.Row(1);
        rungs.SizeFlagsVertical = SizeFlags.ShrinkCenter;

        for (int rung = 0; rung < 10; rung++)
        {
            ColorRect frame = new() { Color = new Color(0.62f, 0.5f, 0.24f), CustomMinimumSize = new Vector2(8, 8) };
            float filled = rung < level ? 1 : rung == level ? toward : 0;
            frame.AddChild(new ColorRect { Color = new Color(0.1f, 0.16f, 0.18f), Position = new Vector2(1, 1), Size = new Vector2(6, 6) });

            if (filled > 0)
            {
                frame.AddChild(new ColorRect { Color = rung < level ? new Color(0.98f, 0.74f, 0.18f) : new Color(0.55f, 0.75f, 0.3f), Position = new Vector2(1, 1), Size = new Vector2(MathF.Max(1, MathF.Floor(6 * filled)), 6) });
            }

            rungs.AddChild(frame);

            if (rung == 4)
            {
                rungs.AddChild(new Control { CustomMinimumSize = new Vector2(3, 0) });
            }
        }

        return rungs;
    }

    private string Emblem(SkillKind skill)
        => skill switch { SkillKind.Farming => "hoe", SkillKind.Foraging => "axe", SkillKind.Mining => "pickaxe", SkillKind.Fishing => "rod", SkillKind.Cooking => "bread", _ => "sword" };

    private void Errands(VBoxContainer page, PlayerState self)
    {
        Note(page, $"Errands {self.Errands.Count}/{services.Catalog.Errands.Count}", 8, services.Ui.Heading);
        List<ErrandInfo> open = [.. services.Catalog.Villagers.Select(info => services.Errands.Open(services.Catalog, self, info.Id)).OfType<ErrandInfo>()];

        foreach (ErrandInfo errand in open)
        {
            Note(page, $"- {services.Catalog.Villager(errand.Villager)!.Name}, {errand.Title}: {Costs(errand.Needs)}");
        }
    }

    private void Errand(VBoxContainer page, PlayerState self)
    {
        if (services.Errands.Open(services.Catalog, self, villager) is not { } errand)
        {
            Note(page, services.Catalog.Errands.FirstOrDefault(known => known.Villager == villager) is { } done && self.Errands.Contains(villager) ? $"\"{done.Thanks}\"" : "Nothing is asked of you.", 8);
            return;
        }

        Note(page, errand.Title, 8, services.Ui.Heading);
        Note(page, $"\"{errand.Ask}\"");

        foreach ((string item, int needed) in errand.Needs)
        {
            Entry(page, "item_" + item, $"{services.Catalog.Items[item].Name} {Math.Min(self.Inventory.CountOf(item), needed)}/{needed}");
        }

        HBoxContainer prize = Entry(page, "item_" + errand.Hat, $"For it: the {services.Catalog.Items[errand.Hat].Name.InSentence} and their friendship.");
        Pays(prize, "Pays", errand.Reward);
        Button hand = services.Ui.Button("Hand It Over", () => send(new PlayerCommand { Kind = CommandKind.Errand, Text = villager }));
        Bar(hand, !self.Inventory.Covers(errand.Needs) ? "Not in your pack." : null);
        page.AddChild(hand);
    }

    private void Missing(VBoxContainer page, GameState state)
    {
        if (state.World.LostBy is not { } owner)
        {
            return;
        }

        string thing = services.Catalog.Keepsakes.First(keepsake => keepsake.Villager == owner).Name;
        string where = state.World.LostFound ? "found, and waiting to be given back"
            : "lost " + state.World.LostWhere;
        Note(page, "Lost Property", 8, services.Ui.Heading);
        Entry(page, "item_keepsake_" + owner, $"{services.Catalog.Villager(owner)!.Name}'s {thing}, {where}");
    }

    private void Household(VBoxContainer page, GameState state, PlayerState self)
    {
        List<ChildState> children = [.. state.World.Children.Where(child => child.Player == self.Id)];

        if (children.Count == 0)
        {
            return;
        }

        Note(page, "Family", 8, services.Ui.Heading);

        foreach (ChildState child in children)
        {
            int days = state.World.Day - child.Born;
            string age = child.IsBaby(state.World.Day) ? "a baby in the cradle" : $"{days} days old";
            string helping = child.IsHelper(state.World.Day) ? ". Helps with a chore the morning after anyone plays with them" : "";
            Entry(page, services.Characters.Portrait(child.Appearance), $"{child.Name}, your child with {services.Catalog.Villager(child.Villager)!.Name}, {age}{helping}", 24);
        }
    }

    private void Chronicle(VBoxContainer page, GameState state)
    {
        List<LoreInfo> found = [.. services.Catalog.Chronicle.Where(entry => state.World.Lore.Contains(entry.Id))];
        Note(page, $"Lore {found.Count}/{services.Catalog.Chronicle.Count}, stories told {state.World.Told.Count}/{services.Catalog.Arcs.Count}, hidden places {state.World.Total("secrets")}/{services.Catalog.Secrets.Count}", 8, services.Ui.Heading);

        foreach (LoreInfo entry in found)
        {
            Entry(page, "item_journal_page", $"{entry.Title}, from {entry.Source}: {entry.Text}");
        }
    }

    private void Founders(VBoxContainer page, GameState state)
    {
        Note(page, $"Founders' Journal {state.World.Pages}/{services.Catalog.Pages.Count}", 8, services.Ui.Heading);

        foreach (string words in services.Catalog.Pages.Take(state.World.Pages))
        {
            Entry(page, "item_journal_page", words);
        }
    }

    // The bill of fare, how well the supper is spoken of and what that will bring.
    private void Tavern(VBoxContainer page, GameState state, PlayerState self)
    {
        if (!state.World.Projects.Contains("tavern") || !state.Villagers["juniper"].Arrived)
        {
            return;
        }

        SupperState supper = state.Supper;
        int renown = state.World.Total("supper_renown");
        SupperRankInfo rank = services.Catalog.SupperRanks.Last(known => renown >= known.Renown);
        SupperRankInfo? next = services.Catalog.SupperRanks.FirstOrDefault(known => renown < known.Renown);
        Note(page, $"Tavern Supper: {rank.Name}", 8, services.Ui.Heading);
        Note(page, $"Renown {renown}{(next is null ? ", the best there is" : $", {next.Name} at {next.Renown}")}. Tips up to {rank.TipJar}g a night.");

        if (supper.MenuDay == state.World.Day && supper.Menu.Count > 0)
        {
            Note(page, "This evening's bill of fare:");

            foreach (string dish in supper.Menu)
            {
                RecipeInfo? recipe = services.Catalog.Recipes.FirstOrDefault(known => known.Output == dish);
                string makings = recipe is null ? "" : $" ({Costs(recipe.Ingredients)})";
                Entry(page, "item_" + dish, $"{services.Catalog.Items[dish].Name}{makings}, Pack {self.Inventory.CountOf(dish):N0}");
            }
        }

        if (supper.Running)
        {
            Note(page, $"Service is on: {supper.Served} fed.");
        }
        else if (supper.Day > 0)
        {
            Note(page, $"Last service, {state.World.Date(supper.Day)}: {supper.Served} fed, {supper.Takings + supper.Tips}g.");
        }

    }

    private void Ledger(VBoxContainer page, GameState state)
    {
        if (state.World.Total("arena_best") is > 0 and int best)
        {
            int paid = state.Arena.PaidDay == state.World.Day ? state.Arena.Paid : 0;
            Note(page, $"Warden's Arena: best wave {best}", 8, services.Ui.Heading);
            Note(page, $"Held by {state.Arena.Champions}. Sable has paid {paid}g of her purse today.");
        }

        Note(page, $"Wardens' Tallies {state.World.Hunted.Count}/{services.Catalog.Hunts.Count}", 8, services.Ui.Heading);

        foreach (HuntInfo hunt in services.Catalog.Hunts)
        {
            bool done = state.World.Hunted.Contains(hunt.Enemy);
            string progress = done ? "done" : $"{Math.Min(state.World.Total("slain_" + hunt.Enemy), hunt.Goal)}/{hunt.Goal}";
            Note(page, $"{(done ? "*" : "-")} {services.Catalog.Enemies[hunt.Enemy].Name}: {progress}, {services.Catalog.Items[hunt.Gift].Name.InSentence}", 7, done ? services.Ui.Good : null);
        }
    }

    private void FarWaters(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;
        Note(page, $"Far Waters {world.Total("islands")}/{services.Catalog.Islands.Count}", 8, services.Ui.Heading);

        foreach (IslandInfo island in services.Catalog.Islands.Where(island => world.Total("visited_" + island.Id) > 0))
        {
            BossInfo? boss = services.Catalog.Bosses.FirstOrDefault(known => known.Place == island.Id);
            int met = services.Catalog.Villagers.Count(resident => resident.Island == island.Id && state.Villagers[resident.Id].Arrived);
            string lair = boss is null ? "" : world.Total("boss_day_" + boss.Kind) > 0 ? $", {services.Catalog.Enemies[boss.Kind].Name} felled" : $", {services.Catalog.Enemies[boss.Kind].Name} at large";
            Note(page, $"- {island.Name}: outpost {world.Total("outpost_" + island.Id)}/{island.Outpost.Count}, islanders {met}/3{lair}", 7);
        }

        List<string> kinds = [.. services.Catalog.Islands.SelectMany(island => island.Beasts.Select(beast => beast.Kind)).Concat(["sea_serpent", "raider", "kraken", "ghost_ship"]).Concat(services.Catalog.Bosses.Select(boss => boss.Kind)).Distinct()];
        Note(page, $"Bestiary {kinds.Count(kind => world.Total("slain_" + kind) > 0)}/{kinds.Count}", 8, services.Ui.Heading);

        foreach (string kind in kinds)
        {
            int felled = world.Total("slain_" + kind);
            Note(page, felled > 0 ? $"- {services.Catalog.Enemies[kind].Name}: {felled} felled" : "- ???", 7);
        }
    }

    private void FieldGuide(VBoxContainer page, GameState state)
    {
        Note(page, $"Insects {state.World.Insects.Count}/{services.Catalog.Critters.Count}", 8, services.Ui.Heading);

        foreach (CritterInfo critter in services.Catalog.Critters)
        {
            bool caught = state.World.Insects.Contains(critter.Id);
            string where = string.Join(", ", critter.Maps.Select(place => place switch { "settlement" => "farm", "isle" => "Gull Isle", "frostpeak" => "Frostpeak", "headland" => "Gannet Head", "seacave" => "the sea cave", "hollow" => "the Steaming Hollow", "skyholm" => "Skyholm", _ => place }));
            string when = $"{string.Join("/", critter.Seasons)}, {Parts(critter.Phases)}";
            Entry(page, caught ? "item_" + critter.Id : "item_net", $"{(caught ? services.Catalog.Items[critter.Id].Name : "???")}: {where}; {when}");
        }
    }

    private void Birdwatching(VBoxContainer page, GameState state)
    {
        Note(page, $"Tide Pools {state.World.TideFinds.Count}/{services.Catalog.Tidelings.Count}", 8, services.Ui.Heading);

        foreach (TideInfo creature in services.Catalog.Tidelings)
        {
            bool seen = state.World.TideFinds.Contains(creature.Id);
            string when = creature.Seasons.Count == 4 ? "All year" : string.Join("/", creature.Seasons);
            string where = creature.Maps.Contains("coast") ? "" : $"{(creature.Maps.Contains("reef") ? "the reef" : "the sea cave")}, ";
            Entry(page, seen ? "tidepool_" + creature.Id : "item_shell", seen ? $"{creature.Name}: {where}{when}" : $"???: {where}{when}{(creature.Weight < 3 ? ", and seldom" : "")}");
        }

        Note(page, $"Birds {state.World.Birds.Count}/{services.Catalog.Birds.Count}", 8, services.Ui.Heading);

        foreach (BirdInfo bird in services.Catalog.Birds)
        {
            bool seen = state.World.Birds.Contains(bird.Id);
            string where = string.Join(", ", bird.Maps.Select(place => place switch { "settlement" => "farm", "isle" => "Gull Isle", "frostpeak" => "Frostpeak", "headland" => "Gannet Head", "seacave" => "the sea cave", "hollow" => "the Steaming Hollow", "skyholm" => "Skyholm", _ => services.Catalog.Islands.FirstOrDefault(island => island.Id == place)?.Name ?? place }));
            string eats = string.Join(", ", bird.Diet.Select(food => services.Catalog.Items[food].Name.InSentence));
            string when = bird.Seasons.Count == 4 ? "all year" : string.Join("/", bird.Seasons);
            Entry(page, seen ? "bird_" + bird.Id : "item_feather", seen
                ? $"{bird.Name}: {where}; {when}, {Parts(bird.Phases)}; eats {eats}{(bird.Bath ? ", with a bird bath near" : "")}"
                : $"???: {bird.Hint}");
        }
    }

    // Every picture painted hangs under the view it was painted of, and a view still unpainted says where to look.
    private void Gallery(VBoxContainer page, GameState state)
    {
        int views = services.Catalog.Views.Count(view => view.Moods.Any(mood => state.World.Paintings.Contains(view.Painting(mood))));
        Note(page, $"Gallery {views}/{services.Catalog.Views.Count} views, {state.World.Paintings.Count}/{services.Catalog.Paintings.Count} pictures", 8, services.Ui.Heading);

        foreach (ViewInfo view in services.Catalog.Views)
        {
            List<PaintingMood> painted = [.. view.Moods.Where(mood => state.World.Paintings.Contains(view.Painting(mood)))];
            Entry(page, painted.Count > 0 ? "item_" + view.Painting(painted[0]) : "item_canvas", painted.Count > 0 ? $"{view.Name}: {painted.Count}/{view.Moods.Count}" : $"???: {view.Hint}");

            if (painted.Count == 0)
            {
                continue;
            }

            HFlowContainer wall = new() { CustomMinimumSize = new Vector2(290, 0) };

            foreach (PaintingMood mood in painted)
            {
                wall.AddChild(services.Ui.Picture(services.Art.Get("view_" + view.Painting(mood)), new Vector2(48, 36)));
            }

            page.AddChild(wall);
        }
    }

    // One hung painting, at twice its size.
    private void Picture(VBoxContainer page)
    {
        if (!services.Catalog.Paintings.TryGetValue(villager, out PaintingInfo? painting))
        {
            return;
        }

        TextureRect canvas = services.Ui.Picture(services.Art.Get("view_" + painting.Id), new Vector2(192, 144));
        canvas.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        page.AddChild(canvas);
        Note(page, painting.Name, 8, services.Ui.Heading);
        Note(page, $"{painting.View.Name}, painted by hand.");
    }

    private void Arranging(VBoxContainer page, GameState state)
    {
        Note(page, $"Arrangements {state.World.Arrangements.Count}/{services.Catalog.Arrangements.Count}", 8, services.Ui.Heading);

        foreach (ArrangementInfo arrangement in services.Catalog.Arrangements)
        {
            bool made = state.World.Arrangements.Contains(arrangement.Id);
            HBoxContainer row = Entry(page, made ? "item_flower_basket" : "item_posy_jar", $"{(made ? arrangement.Name : "???")}: {arrangement.Hint}");

            if (!made)
            {
                Pays(row, "Pays", arrangement.Reward);
            }
        }
    }

    private void Skywatching(VBoxContainer page, GameState state)
    {
        Note(page, $"Daydreams {state.World.Daydreams.Count}/{services.Catalog.Daydreams.Count}", 8, services.Ui.Heading);

        foreach (DaydreamInfo shape in services.Catalog.Daydreams)
        {
            bool seen = state.World.Daydreams.Contains(shape.Id);
            string when = shape.Season is { } season ? $"{season.ToString().ToLowerInvariant()} evenings" : "clouds by day";
            Entry(page, seen ? "daydream_" + shape.Id : "daydream_unseen", $"{(seen ? shape.Name : "???")}: {when}");
        }
    }

    // The hutch and the record of colours, shown once there is anything to do with slimes.
    private void Slimes(VBoxContainer page, GameState state, PlayerState self)
    {
        bool built = state.World.Projects.Contains("hutch");

        if (!built && state.World.SlimeColours.Count == 0 && !self.Inventory.Any(slot => slot is not null && (slot.Item == "slime_jar" || slot.Item.StartsWith("jar_", StringComparison.Ordinal))))
        {
            return;
        }

        Note(page, $"Slime Record {state.World.SlimeColours.Count}/{services.Catalog.Slimes.Count}", 8, services.Ui.Heading);

        if (built)
        {
            Note(page, $"{state.Slimes.Count}/{services.Hutch.Room} in the hutch, {state.World.Total("slime_feed")} fiber in the trough.");
        }

        foreach (SlimeInfo slime in services.Catalog.Slimes)
        {
            bool raised = state.World.SlimeColours.Contains(slime.Id);
            int kept = state.Slimes.Count(other => other.Colour == slime.Id);
            string product = services.Catalog.Items[slime.Product].Name.InSentence;
            string every = slime.Days == 1 ? "daily" : $"every {slime.Days} days";
            string bred = slime.Parents.Count == 2 ? $", young of the {string.Join(" and ", slime.Parents.Select(parent => services.Catalog.Slimes.First(other => other.Id == parent).Name.Split(' ')[0].ToLowerInvariant()))} slimes" : "";
            Entry(page, raised ? "item_jar_" + slime.Id : "item_slime_jar", raised
                ? $"{slime.Name}: {(slime.Count > 1 ? $"{slime.Count} " : "")}{product} {every}{bred}{(kept > 0 ? $" ({kept} in the hutch)" : "")}"
                : $"???: {slime.Hint}");
        }
    }

    private void Flowers(VBoxContainer page, GameState state)
    {
        List<CropInfo> hybrids = [.. services.Catalog.Crops.Values.Where(crop => crop.IsHybrid)];
        Note(page, $"Cross-Bred Crops {state.World.Hybrids.Count}/{hybrids.Count}", 8, services.Ui.Heading);

        foreach (CropInfo flower in hybrids)
        {
            bool raised = state.World.Hybrids.Contains(flower.Id);
            string parents = string.Join(" beside ", flower.Parents.Select(parent => services.Catalog.Crops[parent].Name.ToLowerInvariant()));
            Entry(page, raised ? "item_" + flower.Id : "item_flower_pot", $"{(raised ? $"{flower.Name}: {parents}" : "???")}{(raised ? ";" : ":")} {string.Join("/", flower.Seasons)}");
        }
    }

    private void Angling(VBoxContainer page, GameState state)
    {
        List<FishInfo> kinds = [.. services.Catalog.Fish.Where(fish => fish.Id != "old_boot")];
        Note(page, $"Fish {state.World.Fish.Count}/{kinds.Count}", 8, services.Ui.Heading);

        foreach (FishInfo fish in kinds)
        {
            bool caught = state.World.Fish.Contains(fish.Id);
            string where = string.Join(", ", fish.Waters.Select(place => place switch { "vault" => "the Undervault", "settlement" => "farm", "isle" => "Gull Isle", "frostpeak" => "Frostpeak", "headland" => "Gannet Head", "seacave" => "the sea cave", "hollow" => "the Steaming Hollow", "skyholm" => "Skyholm", _ => place }));
            string when = fish.Seasons.Count == 4 ? "any season" : string.Join("/", fish.Seasons);
            string best = state.World.Records.TryGetValue(fish.Id, out FishRecord? record) ? $"; best {record.Length} cm, {record.Angler}" : "";
            string how = fish.Conditions(services.Catalog) is { Length: > 0 } conditions ? $"; {conditions}" : "";
            Entry(page, caught ? "item_" + fish.Id : "item_rod", $"{(caught ? services.Catalog.Items[fish.Id].Name : "???")}{(fish.Legendary ? " (a great fish)" : "")}: {where}; {when}{how}{best}");
        }
    }

    private void Beacon(VBoxContainer page, GameState state)
    {
        if (!state.World.Cleared.Contains("seastair"))
        {
            return;
        }

        Note(page, "The Beacon", 8, services.Ui.Heading);
        Note(page, state.World.BeaconLit ? "The lamp in the lighthouse burns tonight." : "The lamp in the lighthouse is dark.");

        if (state.World.Guided)
        {
            Note(page, "Guided by last night's light: the fish bite sooner today.");
        }

        Note(page, $"Nights lit {state.World.Total("beacons")}, ships met {state.World.Total("ships")}");
    }

    private string Parts(IReadOnlyList<DayPhase> phases)
        => phases.Count == 3 ? "all day" : string.Join(" and ", phases.Select(phase => phase.Label.ToLowerInvariant()));

    private void Offerings(VBoxContainer page, GameState state, PlayerState self)
    {

        foreach (OfferingInfo offering in services.Catalog.Offerings)
        {
            bool done = state.World.Boons.Contains(offering.Id);
            Note(page, offering.Name, 8, done ? services.Ui.Good : services.Ui.Heading);
            Note(page, offering.Boon);

            if (done)
            {
                continue;
            }

            bool carried = false;

            foreach ((string item, int needed) in offering.Needs)
            {
                int given = services.Shrine.Given(state.World, offering.Id, item);
                carried |= given < needed && self.Inventory.CountOf(item) > 0;
                Entry(page, "item_" + item, $"{services.Catalog.Items[item].Name} {given}/{needed}{(self.Inventory.CountOf(item) > 0 ? $", Pack {self.Inventory.CountOf(item):N0}" : "")}");
            }

            Button offer = services.Ui.Button("Offer What You Carry", () => send(new PlayerCommand { Kind = CommandKind.Offer, Text = offering.Id }));
            Bar(offer, !carried ? "Not in your pack." : null);
            page.AddChild(offer);
        }
    }

    private string Boon(string ring)
        => services.Catalog.Gear.TryGetValue(ring, out GearInfo? gear) ? gear.Telling : ring switch
        {
            "ruby_ring" => "your weapons hit harder",
            "ember_ring" => "the heat of the cinder isles and the Ember Depths cannot touch you",
            "frost_ring" => "the cold of the glacier floes and the Rime Deeps cannot touch you",
            "abyss_ring" => "the dark of the Abyss cannot touch you",
            "leviathan_ring" => "you swim as fast as you walk, and what lurks in the sea hurts you less",
            "topaz_ring" => "monsters hurt you less",
            "amethyst_ring" => "things on the ground come to you from further off",
            "emerald_ring" => "you walk faster",
            "scarab_ring" => "the barrow's traps cannot hurt you",
            "pearl_ring" => "you swim almost as fast as you walk under the sea",
            "fire_opal_ring" => "quenching lava costs no extra fullness",
            "star_ring" => "you are rested a little as the evening begins",
            _ => "you are luckier at harvest, forage, ore and cooking",
        };

    private string Tread(string boots)
        => services.Catalog.Gear.TryGetValue(boots, out GearInfo? gear) ? gear.Telling : boots switch
        {
            "springheel_boots" or "gel_boots" => "you walk faster and are hurt a little less",
            "linen_boots" => "you walk faster and are hurt a fifth less",
            "ember_boots" => "monsters and bombs hurt you a quarter less",
            "wyrmscale_boots" => "monsters and bombs hurt you a third less and you walk faster",
            "flippers" => "you swim faster and are hurt a little less",
            "salamander_boots" => "monsters and bombs hurt you nearly a third less and you walk faster",
            "fur_boots" => "monsters and bombs hurt you nearly a third less and you walk a little faster",
            "piston_boots" => "monsters and bombs hurt you a quarter less and you walk much faster",
            "hoarfang_boots" => "monsters and bombs hurt you nearly a third less and you walk much faster",
            "sea_boots" => "monsters and bombs hurt you a fifth less and you walk faster",
            _ => "monsters and bombs hurt you a little less",
        };

    private string Plate(string armor)
        => services.Catalog.Gear.TryGetValue(armor, out GearInfo? gear) ? gear.Telling : armor switch
        {
            "buccaneer_coat" => "monsters and bombs hurt you a sixth less",
            "crocskin_vest" => "monsters and bombs hurt you a fifth less",
            "cinder_plate" => "monsters and bombs hurt you over a quarter less",
            "frost_mail" => "monsters and bombs hurt you nearly a third less",
            "drakescale_plate" => "monsters and bombs hurt you two fifths less",
            _ => "monsters and bombs hurt you over a third less",
        };

    private string Knack(string tackle)
        => services.Catalog.Gear.TryGetValue(tackle, out GearInfo? gear) ? gear.Telling : tackle switch
        {
            "spinner" => "fish bite sooner",
            "cork_bobber" => "fish fight less",
            _ => "sunken chests come up far more often",
        };

    // Four weeks ahead: the festivals and the birthdays of the neighbors who live here.
    private void Calendar(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;
        Note(page, $"Today is {world.Date(world.Day)}.", 8);

        // The cart calls too often to be listed day by day without burying everything else.
        int market = Enumerable.Range(world.Day, 7).First(services.Merchant.Calls);
        Entry(page, "merchant_cart", $"Traveling merchant: {(market == world.Day ? "here today" : "next on " + world.Date(market))}.");

        if (world.Called(services.Catalog, world.Week) is { } called && world.Called(services.Catalog, world.Week + 1) is { } coming)
        {
            Entry(page, "item_" + called.Id, $"Market this week: {called.Name}, paying half as much again. Next week: {coming.Name}.");
        }

        Month(page, state);

        for (int day = world.Day; day < world.Day + 28; day++)
        {
            string when = day == world.Day ? "Today" : day == world.Day + 1 ? "Tomorrow" : world.Date(day);

            foreach ((string icon, string text) in Happenings(state, day))
            {
                Entry(page, icon, $"{when}: {text}");
            }
        }
    }

    private void Month(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;
        int first = world.Day - world.DayOfSeason + 1;
        PanelContainer shelf = services.Ui.Strip();
        page.AddChild(shelf);
        VBoxContainer month = services.Ui.Column(2);
        shelf.AddChild(month);
        month.AddChild(services.Ui.Text($"{world.Season}, year {world.Year}", 7, services.Ui.Heading));
        GridContainer days = new() { Columns = 7, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        days.AddThemeConstantOverride("h_separation", 2);
        days.AddThemeConstantOverride("v_separation", 2);
        month.AddChild(days);

        for (int number = 1; number <= 28; number++)
        {
            int day = first + number - 1;
            List<(string Icon, string Text)> events = [.. Happenings(state, day)];
            PanelContainer cell = services.Ui.Day(day == world.Day);
            cell.CustomMinimumSize = new Vector2(38, 17);
            cell.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            cell.TooltipText = string.Join('\n', events.Select(happening => char.ToUpperInvariant(happening.Text[0]) + happening.Text[1..]));
            HBoxContainer inside = services.Ui.Row(2);
            cell.AddChild(inside);
            Label label = services.Ui.Text(number.ToString(), 7, day < world.Day ? new Color(0.52f, 0.62f, 0.64f) : null);
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            inside.AddChild(label);

            // Seven days with two pictures each are wider than the page at the largest text.
            foreach ((string icon, _) in events.Take(services.Art.Access.TextScale > 150 ? 1 : 2))
            {
                inside.AddChild(services.Ui.Picture(services.Art.Get(icon), new Vector2(10, 10)));
            }

            // Something to stand on, so that a gamepad or the keys are told what the mouse is by pointing; the mouse passes through it.
            Button stand = services.Ui.Button("", () => { });
            stand.ThemeTypeVariation = "DayCell";
            stand.MouseFilter = MouseFilterEnum.Ignore;
            cell.AddChild(stand);
            days.AddChild(cell);
        }
    }

    private IEnumerable<(string Icon, string Text)> Happenings(GameState state, int day)
    {
        WorldFacts on = new() { Day = day };

        if (on.Season.FestivalOn(on.DayOfSeason) is { } festival && state.Villagers.Values.Any(villager => villager.Arrived))
        {
            yield return ("icon_festival", festival.AsOccasion);
        }

        if (on.IsCupDay && services.Catalog.Anglers.Any(angler => state.Villagers[angler.Villager].Arrived))
        {
            yield return ("item_rod", "the Anglers' Cup");
        }

        if (on.IsShowDay)
        {
            yield return ("item_show_rosette", "the Valley Show judges the farm's pedestals");
        }

        foreach (VillagerInfo info in services.Catalog.Villagers.Where(info => state.Villagers[info.Id].Arrived && info.BornOn(on)))
        {
            yield return ("icon_birthday", $"{info.Name}'s birthday");
        }

        if (on.Moon.Occasion is { } moonlit)
        {
            yield return (on.Moon.Icon, moonlit);
        }
    }

    // The screen of a construction sign: the building going up, and a card for each thing it still wants, into which what is carried is dropped.
    private void Site(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);

        if (services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == villager && known.Started) is not { } plot)
        {
            Close();
            return;
        }

        int total = plot.Materials.Count + (plot.Gold > 0 ? 1 : 0);
        double done = plot.Materials.Sum(need => Math.Min(1.0, plot.Delivered.GetValueOrDefault(need.Key) / (double)need.Value)) + (plot.Gold > 0 ? Math.Min(1.0, plot.Paid / (double)plot.Gold) : 0);

        PanelContainer header = services.Ui.Strip();
        page.AddChild(header);
        HBoxContainer top = services.Ui.Row(8);
        header.AddChild(top);
        Texture2D picture = services.Art.Get(PlotPicture(state, plot));
        PanelContainer frame = services.Ui.Well();
        frame.AddChild(services.Ui.Picture(picture, Shown(picture, 56)));
        frame.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(frame);
        VBoxContainer words = services.Ui.Column(3);
        words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(words);
        HBoxContainer name = services.Ui.Row(4);
        words.AddChild(name);
        Label heading = services.Ui.Text(plot.Name, 9, services.Ui.Heading);
        heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        name.AddChild(heading);

        if (services.Settlement.AreaSize(reading, plot.Id) is not null)
        {
            Button move = services.Ui.IconButton("ui_move", "Move", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Plan, Text = "move:" + plot.Id });
                Close();
            });
            move.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            name.AddChild(move);
        }

        Label description = services.Ui.Text(plot.Description, 7);
        description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        words.AddChild(description);
        words.AddChild(Meter(done, total, services.Ui.Good, 7));
        words.AddChild(services.Ui.Text($"{(int)(done * 100 / Math.Max(1, total))}%", 6));

        foreach (PlotRequirement requirement in plot.Requirements)
        {
            Note(page, requirement.Met ? $"Done: {requirement.Text}" : $"Needs: {requirement.Text}", 7, requirement.Met ? services.Ui.Good : services.Ui.Bad);
        }

        GridContainer cards = new() { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 3);
        cards.AddThemeConstantOverride("v_separation", 3);
        page.AddChild(cards);

        foreach ((string item, int needed) in plot.Materials)
        {
            ItemInfo info = services.Catalog.Items[item];
            Card(cards, step => new PlayerCommand { Kind = CommandKind.Deposit, Text = plot.Id, Target = item, Number = step }, item, info.Name, services.Art.Get("item_" + item), plot.Delivered.GetValueOrDefault(item), needed, self.Inventory.CountOf(item), "Pack", [1, 10], services.Catalog.Describe(item));
        }

        if (plot.Gold > 0)
        {
            Card(cards, step => new PlayerCommand { Kind = CommandKind.Deposit, Text = plot.Id, Target = "gold", Number = step }, "gold", "Gold", services.Art.Get("ui_coin"), plot.Paid, plot.Gold, state.World.Money, "Purse", [10, 100], "");
        }
    }

    private void Reading(VBoxContainer page)
    {
        string[] lines = villager.Split('\n');
        Note(page, lines[0], 9, services.Ui.Heading);

        foreach (string fact in lines.Skip(1))
        {
            Note(page, fact);
        }
    }

    // What a blocked way or an island's camp still wants. It takes nothing: the way or the site is tried again once it is all in hand.
    private void Needs(VBoxContainer page, GameState state, PlayerState self)
    {
        string name;
        string? wanted = null;
        IReadOnlyDictionary<string, int> materials = new Dictionary<string, int>();
        int gold = 0;

        if (services.Catalog.Islands.FirstOrDefault(known => "camp:" + known.Id == villager) is { } island)
        {
            int level = state.World.Total("outpost_" + island.Id);

            if (level >= island.Outpost.Count)
            {
                Close();
                return;
            }

            name = $"{island.Name}: {(level == 0 ? "Camp" : level == 1 ? "Hut" : "Hall")}";
            materials = island.Outpost[level].Materials;
            gold = island.Outpost[level].Gold;
        }
        else
        {
            if (services.Catalog.Obstacles.FirstOrDefault(known => known.Id == villager) is not { } obstacle || state.World.Cleared.Contains(obstacle.Id))
            {
                Close();
                return;
            }

            name = obstacle.Name;
            VillagerInfo helper = services.Catalog.Villager(obstacle.Helper)!;

            if (!state.Villagers[obstacle.Helper].Arrived)
            {
                wanted = helper.Role.ToLowerInvariant().WithArticle;
            }
            else if (obstacle.Task is { } favor && !state.World.Tasks.Contains(favor))
            {
                wanted = $"{helper.Name}'s task, {services.Catalog.Task(favor)!.Title}";
            }
            else
            {
                materials = obstacle.Materials;
                gold = obstacle.Gold;
            }
        }

        Note(page, name, 9, services.Ui.Heading);

        if (wanted is not null)
        {
            Note(page, $"Needs: {wanted}", 7, services.Ui.Bad);
            return;
        }

        GridContainer cards = new() { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 3);
        cards.AddThemeConstantOverride("v_separation", 3);
        page.AddChild(cards);

        // Everyone's pack is drawn on, so what everyone carries is what counts.
        List<PlayerState> givers = [.. state.Players.Values.Where(player => player.Connected || player == self)];

        foreach ((string item, int needed) in materials)
        {
            ItemInfo info = services.Catalog.Items[item];
            int carried = givers.Sum(giver => giver.Inventory.CountOf(item));
            Card(cards, null, item, info.Name, services.Art.Get("item_" + item), carried, needed, carried, givers.Count > 1 ? "Packs" : "Pack", [], services.Catalog.Describe(item));
        }

        if (gold > 0)
        {
            Card(cards, null, "gold", "Gold", services.Art.Get("ui_coin"), state.World.Money, gold, state.World.Money, "Purse", [], "");
        }
    }

    // One thing a construction wants: its picture, how much is in and of how much, and buttons to drop in some or all of what is carried. Where nothing can be dropped in there are no buttons.
    private void Card(GridContainer cards, Func<int, PlayerCommand>? give, string item, string name, Texture2D icon, int have, int needed, int carried, string carrying, int[] steps, string tip)
    {
        bool full = have >= needed;
        PanelContainer card = services.Ui.Strip();
        card.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        card.CustomMinimumSize = new Vector2(92, 0);
        card.TooltipText = tip;
        cards.AddChild(card);
        VBoxContainer column = services.Ui.Column(2);
        column.Alignment = BoxContainer.AlignmentMode.Center;
        card.AddChild(column);

        PanelContainer socket = services.Ui.Well();
        socket.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        // The coin is drawn smaller in a socket of the same size, so that every card's words and buttons stand in line.
        CenterContainer held = new() { CustomMinimumSize = new Vector2(32, 32), MouseFilter = MouseFilterEnum.Ignore };
        held.AddChild(services.Ui.Picture(icon, item == "gold" ? new Vector2(24, 24) : new Vector2(32, 32)));
        socket.AddChild(held);
        column.AddChild(socket);

        Label label = services.Ui.Text(name, 6);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(label);
        Label figure = services.Ui.Text($"{Math.Min(have, needed)}/{needed}", 8, full ? services.Ui.Good : null);
        figure.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(figure);
        column.AddChild(Meter(Math.Min(have, needed), needed, item == "gold" ? services.Ui.Gold : services.Ui.Good, 4));
        Label pack = services.Ui.Text($"{carrying} {carried:N0}", 6);
        pack.HorizontalAlignment = HorizontalAlignment.Center;
        pack.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(pack);

        if (give is null)
        {
            return;
        }

        HBoxContainer drops = services.Ui.Row(2);
        drops.Alignment = BoxContainer.AlignmentMode.Center;
        column.AddChild(drops);

        foreach (int step in steps.Append(0))
        {
            Button drop = services.Ui.Button(step == 0 ? "All" : step.ToString(), () => send(give(step)));
            Bar(drop, full ? "Nothing more is needed." : carried == 0 ? "None to give." : null);
            drops.AddChild(drop);
        }
    }

    private ProgressBar Meter(double value, double most, Color fill, int height)
    {
        ProgressBar bar = new() { ShowPercentage = false, MinValue = 0, MaxValue = Math.Max(1, most), Value = value, CustomMinimumSize = new Vector2(0, height), SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = new Color(0.1f, 0.16f, 0.18f, 0.9f), BorderColor = new Color(0.04f, 0.07f, 0.08f), BorderWidthTop = 1, BorderWidthBottom = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
        bar.AddThemeStyleboxOverride("fill", new StyleBoxFlat { BgColor = fill, BorderColor = fill.Lightened(0.35f), BorderWidthTop = 1 });
        return bar;
    }

    // A picture's size on screen, doubled or divided by a whole number so that pixel art stays even, to fit in a box.
    private Vector2 Shown(Texture2D picture, int most)
    {
        int side = Math.Max(picture.GetWidth(), picture.GetHeight());
        int scale = Math.Max(1, side * 2 <= most ? 2 : 1);
        int divide = Math.Max(1, (side + most - 1) / most);
        return new Vector2(picture.GetWidth() * scale / divide, picture.GetHeight() * scale / divide);
    }

    private string PlotPicture(GameState state, PlotInfo plot)
        => plot.Id.StartsWith("home_", StringComparison.Ordinal) ? "house_player_" + plot.Id["home_".Length..]
            : plot.Id == "market" ? "market_stall"
            : plot.Id.StartsWith("upgrade_", StringComparison.Ordinal) ? $"house_{plot.Id["upgrade_".Length..]}_{state.Villagers[plot.Id["upgrade_".Length..]].HomeTier + 1}"
            : plot.Id.StartsWith("tent_", StringComparison.Ordinal) ? $"house_{plot.Id["tent_".Length..]}_0"
            : plot.Id;

    // The carpenter has the buildings of the settlement put up where the farmer chooses, and moves the ones begun or standing.
    private void Construction(VBoxContainer page, GameState state)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        List<PlotInfo> plots = [.. services.Settlement.Plots(reading).Where(plot => plot.Group == "Buildings")];
        MapState? farm = state.MapOf("settlement");
        List<(string Id, string Name, string Picture)> movable =
        [
            .. plots.Where(plot => plot.Started && services.Catalog.Projects.Any(known => known.Id == plot.Id && known.Site is not null)).Select(plot => (plot.Id, plot.Name + " site", PlotPicture(state, plot))),
            .. services.Catalog.Projects.Where(known => known.Site is not null && state.World.Projects.Contains(known.Id) && farm is not null && farm.Buildings.Any(building => building.Id == (known.Id == "market" ? "market_a" : known.Id))).Select(known => (known.Id, known.Name, known.Id == "market" ? "market_stall" : known.Id)),
        ];

        if (plots.Count == 0 && movable.Count == 0)
        {
            return;
        }

        Note(page, "Construction", 8, services.Ui.Heading);

        foreach (PlotInfo plot in plots.Where(plot => !plot.Started))
        {
            HBoxContainer row = Entry(page, services.Art.Get(PlotPicture(state, plot)), $"{plot.Name}: {plot.Description}{Needs(plot.Remaining)}", 36);

            HBoxContainer end = Aside(row);

            if (plot.RemainingGold > 0)
            {
                Cost(end, state, plot.RemainingGold);
            }

            // A home is improved where it stands, so there is no place to choose for it.
            CommandKind kind = services.Settlement.AreaSize(reading, plot.Id) is null ? CommandKind.Begin : CommandKind.Plan;
            Button start = services.Ui.Button("Build", () =>
            {
                send(new PlayerCommand { Kind = kind, Text = plot.Id });
                Close();
            });
            start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            end.AddChild(start);
        }

        foreach ((string id, string name, string picture) in movable)
        {
            HBoxContainer row = Entry(page, services.Art.Get(picture), name, 36);
            Button move = services.Ui.Button("Move", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Plan, Text = "move:" + id });
                Close();
            });
            move.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(move);
        }
    }

    private string? Shortfall(GameState state, IReadOnlyDictionary<string, int> materials, int gold)
        => state.World.Money < gold ? "Not enough gold."
            : materials.Any(need => state.Players.Values.Where(player => player.Connected).Sum(player => player.Inventory.CountOf(need.Key)) < need.Value) ? "Not enough materials."
            : null;

    // The machines of the old makers that a villager can build anew, each with what stands in the way of it.
    private void GreatWorks(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, "Great Works", 8, services.Ui.Heading);
        Note(page, $"Old machines sketched in the Undervault: {state.World.Studies.Count}/{services.Catalog.Studies.Count}");

        foreach (WorkInfo work in services.Catalog.Works)
        {
            bool built = state.World.Works.Contains(work.Id);
            string? refusal = work.Refusal(state, services.Catalog);
            string terms = built ? "" : $"\n{(work.Materials.Count == 0 ? "" : Costs(work.Materials) + "; ")}{services.Catalog.Villager(work.Villager)!.Name}, {work.Days} {(work.Days == 1 ? "night" : "nights")}";
            HBoxContainer row = Entry(page, services.Art.Get(work.Sprite), $"{work.Name}: {work.Boon}{terms}{(refusal is null ? "" : "\n" + refusal)}", 36);

            HBoxContainer end = refusal is null || !built && work.Gold > 0 ? Aside(row) : row;

            if (!built && work.Gold > 0)
            {
                Cost(end, state, work.Gold);
            }

            if (refusal is null)
            {
                Button start = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Commission, Text = work.Id }));
                start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                Bar(start, Shortfall(state, work.Materials, work.Gold));
                end.AddChild(start);
            }
        }

        Commissions(page, state);
    }

    // The steam vehicles not yet built, each built once its great work stands.
    private void Commissions(VBoxContainer page, GameState state)
    {
        Note(page, "Steam Vehicles", 8, services.Ui.Heading);

        foreach (VehicleInfo vehicle in services.Catalog.Vehicles.Where(known => !state.World.Vehicles.Contains(known.Id)))
        {
            string? refusal = vehicle.Refusal(state, services.Catalog);
            string terms = $"\n{(vehicle.Materials.Count == 0 ? "" : Costs(vehicle.Materials) + "; ")}{services.Catalog.Villager(vehicle.Villager)!.Name}, {vehicle.Days} {(vehicle.Days == 1 ? "night" : "nights")}";
            HBoxContainer row = Entry(page, services.Art.Get(vehicle.Icon), $"{vehicle.Name}: {vehicle.Boon}{terms}{(refusal is null ? "" : "\n" + refusal)}", 36);

            HBoxContainer end = refusal is null || vehicle.Gold > 0 ? Aside(row) : row;

            if (vehicle.Gold > 0)
            {
                Cost(end, state, vehicle.Gold);
            }

            if (refusal is null)
            {
                Button start = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Commission, Text = vehicle.Id }));
                start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                Bar(start, Shortfall(state, vehicle.Materials, vehicle.Gold));
                end.AddChild(start);
            }
        }
    }

    // The horse and the steam vehicles that stand ready, and which of them this farmer gets on.
    private void Rides(VBoxContainer page, GameState state, PlayerState self)
    {
        string[] owned = [.. state.World.Projects.Contains("stable") ? ["horse"] : (string[])[], .. services.Catalog.Vehicles.Select(vehicle => vehicle.Id).Where(state.World.Vehicles.Contains)];

        if (owned.Length == 0)
        {
            return;
        }

        Note(page, "Rides", 8, services.Ui.Heading);
        string chosen = owned.Contains(self.Ride) ? self.Ride : owned[0];

        if (state.World.Vehicles.Count == 0)
        {
            Paints(page, self, state, "horse", "Your horse's coat:");
            return;
        }

        if (state.World.Projects.Contains("stable"))
        {
            // One horse, side on, out of the sheet of all the ways it faces.
            AtlasTexture horse = new() { Atlas = services.Art.Sheet, Region = new Rect2(services.Art.Region("horse".Painted(self.PaintOf("horse"))).Position + new Vector2(0, 32), new Vector2(32, 32)) };
            Ride(Entry(page, horse, "Horse", 36), chosen, "horse");
            Paints(page, self, state, "horse", "Coat:");
        }

        foreach (VehicleInfo vehicle in services.Catalog.Vehicles.Where(known => state.World.Vehicles.Contains(known.Id)))
        {
            HBoxContainer row = Entry(page, services.Art.Get(vehicle.Icon.Painted(self.PaintOf(vehicle.Id))), $"{vehicle.Name}: {vehicle.Boon}", 36);
            Ride(row, chosen, vehicle.Id);
            Paints(page, self, state, vehicle.Id, "Paint:");
        }
    }

    // A coat is free to put on; a vehicle's paint takes a pot of dye the first time, and is the settlement's from then on.
    private void Paints(VBoxContainer page, PlayerState self, GameState state, string ride, string heading)
    {
        HFlowContainer row = new() { CustomMinimumSize = new Vector2(290, 0) };
        row.AddThemeConstantOverride("h_separation", 3);
        row.AddChild(services.Ui.Text(heading, 7));

        foreach (PaintInfo paint in services.Catalog.Paints(ride))
        {
            bool locked = paint.Dye is not null && !state.World.Liveries.Contains($"{ride}:{paint.Key}");
            Button choose = services.Ui.Button(locked ? $"{paint.Name} (1 dye)" : paint.Name, () => send(new PlayerCommand { Kind = CommandKind.Paint, Text = ride, Target = paint.Key }));
            string pot = paint.Dye is null ? "" : services.Catalog.Dyes.First(dye => dye.Id == paint.Dye).Item;
            Bar(choose, self.PaintOf(ride) == paint.Key ? "Already on." : locked && self.Inventory.CountOf(pot) == 0 ? $"Needs a pot of {services.Catalog.Items[pot].Name.InSentence}." : null);
            row.AddChild(choose);
        }

        page.AddChild(row);
    }

    private void Ride(HBoxContainer row, string chosen, string ride)
    {
        Button choose = services.Ui.Button(chosen == ride ? "Chosen" : "Choose", () => send(new PlayerCommand { Kind = CommandKind.PickRide, Text = ride }));
        choose.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        choose.Disabled = chosen == ride;
        row.AddChild(choose);
    }

    private void Shop(VBoxContainer page, GameState state, PlayerState self)
    {
        if (villager == "juniper" && state.World.Projects.Contains("tavern"))
        {
            if (state.Supper.MenuDay == state.World.Day && state.Supper.Menu.Count > 0)
            {
                Note(page, $"Tonight's supper: {string.Join(", ", state.Supper.Menu.Select(dish => services.Catalog.Items[dish].Name))}.");
            }

            SimContext asked = new(state, services.Catalog, Random.Shared);
            string? refusal = services.Supper.Refusal(asked, self);
            Button open = services.Ui.Button("Open the Supper Service", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Supper });
                Close();
            });
            open.Disabled = refusal is not null;
            page.AddChild(open);

            if (refusal is not null)
            {
                Note(page, refusal);
            }

            Note(page, "Counter", 8, services.Ui.Heading);
        }

        IEnumerable<ShopItem> offers = villager switch
        {
            "merchant" => state.World.Wares,
            "caravan" => services.Catalog.Caravan,
            "sea_merchant" => services.Catalog.SeaWares,
            "hermit" => services.Catalog.HermitWares,
            _ when services.Catalog.CivicOf(villager) is not null => services.Catalog.CivicShelves(state.World, villager),
            _ when services.Catalog.Stalls.TryGetValue(villager, out IReadOnlyList<ShopItem>? stall) => stall,
            _ when state.Villagers[villager].Closed => [],
            _ => services.Catalog.Wares(state, services.Catalog.Villager(villager)!).Where(offer => offer.Tier <= state.Villagers[villager].HomeTier + 1),
        };

        if (state.Villagers.GetValueOrDefault(villager) is { Closed: true })
        {
            Note(page, services.Catalog.Closing(villager));
        }
        else if (state.Villagers.GetValueOrDefault(villager) is { Road: true })
        {
            Note(page, "Out and about, selling what is in the pack.");
        }

        if (villager == "merchant" && state.World.Wares.Count == 0)
        {
            Note(page, "Sold out. The cart is back next market day with something new.");
        }

        foreach (ShopItem offer in offers)
        {
            ItemInfo info = services.Catalog.Items[offer.Item];
            string season = info.Kind == ItemKind.Seed ? $" ({string.Join("/", services.Catalog.Crops[offer.Item[..^6]].Seasons)})" : "";
            string bundle = offer.Count > 1 ? $" x{offer.Count}" : "";
            HBoxContainer row = Offer(page, "item_" + offer.Item, $"{info.Name}{bundle}{season}", offer.Price, state.World.Money >= offer.Price);
            Button buy = services.Ui.Button("Buy", () => send(new PlayerCommand { Kind = CommandKind.Buy, Target = villager, Text = offer.Item }));
            Bar(buy, Unbuyable(state, self, info, offer.Price));
            row.AddChild(buy);
        }

        if (villager == "juniper")
        {
            Tavern(page, state, self);
        }

        if (villager == "bram")
        {
            bool headed = false;

            for (int slot = 0; slot < self.Inventory.Count; slot++)
            {
                if (self.Inventory[slot] is { } stack && services.Economy.UpgradeOf(stack.Item) is { } upgrade)
                {
                    if (!headed)
                    {
                        Note(page, "Tool Upgrades", 8, services.Ui.Heading);
                        headed = true;
                    }

                    int index = slot;
                    string? trophy = upgrade.Result.EndsWith("_4", StringComparison.Ordinal) ? services.Catalog.Trophies[upgrade.Result[..^2]] : null;
                    HBoxContainer row = Entry(page, "item_" + upgrade.Result, $"{services.Catalog.Items[upgrade.Result].Name}: {services.Catalog.Items[upgrade.Bar].Name} x5{(trophy is null ? "" : ", " + services.Catalog.Items[trophy].Name)}");
                    HBoxContainer end = Aside(row);
                    Cost(end, state, upgrade.Gold);
                    Button better = services.Ui.Button("Upgrade", () => send(new PlayerCommand { Kind = CommandKind.Upgrade, Number = index }));
                    Bar(better, state.World.Money < upgrade.Gold ? "Not enough gold." : self.Inventory.CountOf(upgrade.Bar) < 5 || (trophy is not null && self.Inventory.CountOf(trophy) < 1) ? "Not enough materials." : null);
                    end.AddChild(better);
                }
            }

            Settings(page, state, self);
        }

        if (villager == "rowan")
        {
            Construction(page, state);
        }

        if (villager == "tamsin" && state.World.Projects.Contains("workshop"))
        {
            WindUps(page, state);
        }

        if (villager == "hazel")
        {
            Animals(page, state);
        }
        else if (villager == "wren")
        {
            Kennel(page, state);
        }
        else if (villager == "cassius")
        {
            Collection(page, state, self);
        }

        if (villager != "marigold")
        {
            return;
        }

        Note(page, "Sell from Your Pack", 8, services.Ui.Heading);
        SimContext reading = new(state, services.Catalog, Random.Shared);

        for (int slot = 0; slot < self.Inventory.Count; slot++)
        {
            if (self.Inventory[slot] is { } stack && services.Catalog.Items[stack.Item] is { Price: > 0, Kind: not ItemKind.Tool, IsAward: false } info)
            {
                int index = slot;
                int count = stack.Count;
                HBoxContainer row = Offer(page, "item_" + stack.Item, $"{info.Name} x{count}, each", services.Economy.ValueOf(reading, self, stack.Item), true);
                row.AddChild(services.Ui.Button("1", () => send(new PlayerCommand { Kind = CommandKind.Sell, Number = index, Other = 1 })));
                row.AddChild(services.Ui.Button("All", () => send(new PlayerCommand { Kind = CommandKind.Sell, Number = index, Other = count })));
            }
        }
    }

    // Gems set into a kind of tool, one setting to each.
    private void Settings(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, "Gem Settings", 8, services.Ui.Heading);

        foreach (EnchantInfo setting in services.Catalog.Enchants)
        {
            string tool = setting.Tool.Replace('_', ' ');
            HBoxContainer row = Entry(page, "item_" + setting.Gem, $"{setting.Name} ({tool}): {setting.Description} {services.Catalog.Items[setting.Gem].Name} x{setting.Count}");
            HBoxContainer end = Aside(row);
            Cost(end, state, setting.Gold);
            Button set = services.Ui.Button(self.Enchanted(setting.Id) ? "In Place" : "Set", () => send(new PlayerCommand { Kind = CommandKind.Enchant, Text = setting.Id }));
            Bar(set, self.Enchanted(setting.Id) ? "Already set." : state.World.Money < setting.Gold ? "Not enough gold." : self.Inventory.CountOf(setting.Gem) < setting.Count ? "Not enough materials." : null);
            end.AddChild(set);
        }

        ReforgeInfo reforging = services.Catalog.Reforging;

        foreach ((string tool, string current) in self.Enchants)
        {
            HBoxContainer again = Entry(page, "item_" + (services.Catalog.Enchants.FirstOrDefault(known => known.Id == current)?.Gem ?? "diamond"), $"Reforge {tool.Replace('_', ' ')}, now {services.Catalog.Enchants.FirstOrDefault(known => known.Id == current)?.Name}{Needs(reforging.Materials)}");
            HBoxContainer end = Aside(again);
            Cost(end, state, reforging.Gold);
            Button reforge = services.Ui.Button("Reforge", () => send(new PlayerCommand { Kind = CommandKind.Reforge, Text = tool }));
            Bar(reforge, state.World.Money < reforging.Gold ? "Not enough gold." : !self.Inventory.Covers(reforging.Materials) ? "Not enough materials." : null);
            end.AddChild(reforge);
        }
    }

    private Label Written(string text, int size = 7, Color? color = null)
    {
        Label label = services.Ui.Text(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(100, 0);
        return label;
    }

    private void Messages(VBoxContainer page, GameState state)
    {
        Note(page, $"Messages in Bottles {state.World.Bottles}/{services.Catalog.Bottles.Count}", 8, services.Ui.Heading);

        foreach (BottleInfo note in services.Catalog.Bottles.Take(state.World.Bottles))
        {
            Entry(page, "item_message_bottle", note.Text);
        }
    }

    private void Bottle(VBoxContainer page)
    {
        BottleInfo note = services.Catalog.Bottles[Math.Clamp(chest.X, 0, services.Catalog.Bottles.Count - 1)];
        Entry(page, "item_message_bottle", $"\"{note.Text}\"");

        if (note.Gift is not null)
        {
            Entry(page, "item_" + note.Gift, $"Rolled up with it: {services.Catalog.Items[note.Gift].Name}{(note.Count > 1 ? $" x{note.Count}" : "")}.");
        }

    }

    private void Recruiting(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        bool tasks = state.Villagers.Values.Any(other => other.Arrived);
        boardTabbed = tasks;

        if (tasks)
        {
            HBoxContainer leaves = services.Ui.Row(2);
            pinned.AddChild(leaves);

            foreach ((string name, int tab) in (ReadOnlySpan<(string, int)>)[("Villagers", 0), ("Tasks", 1), ("Crew", 2), ("Notices", 3)])
            {
                Button leaf = services.Ui.Tab(name, () =>
                {
                    boardTab = tab;
                    shown = "";
                });
                leaf.ThemeTypeVariation = boardTab == tab ? "TabSelected" : "Tab";
                leaves.AddChild(leaf);
            }
        }
        else
        {
            boardTab = 0;
        }

        MarginContainer margin = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };

        foreach (string side in (string[])["margin_left", "margin_top", "margin_right", "margin_bottom"])
        {
            margin.AddThemeConstantOverride(side, 8);
        }

        page.AddChild(margin);
        VBoxContainer inside = services.Ui.Column(3);
        margin.AddChild(inside);

        if (boardTab == 0)
        {
            foreach (string notice in services.Timetable.Notices(reading))
            {
                Note(inside, notice, 6);
            }

            foreach (VillagerInfo ill in services.Catalog.Villagers.Where(known => state.Villagers[known.Id].Arrived && state.World.Total("sick_" + known.Id) > 0))
            {
                Note(inside, $"{ill.Name} is ill in bed.", 6);
            }
        }

        // Two sheets side by side are wider than the board once text is large.
        GridContainer notes = new() { Columns = services.Art.Access.TextScale > 150 ? 1 : 2, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        notes.AddThemeConstantOverride("h_separation", 6);
        notes.AddThemeConstantOverride("v_separation", 9);
        inside.AddChild(notes);

        if (boardTab == 2)
        {
            Crew(inside, state, self);
            return;
        }

        if (boardTab == 3)
        {
            Posted(inside, notes, state, self);
            return;
        }

        if (boardTab == 1)
        {
            foreach (TaskInfo task in state.Villagers.Values.Where(other => other.Arrived).SelectMany(other => services.Settlement.Asked(reading, other.Id)).OrderBy(task => state.World.Ready.Contains(task.Id)))
            {
                Task(notes, state, reading, task);
            }

            if (notes.GetChildCount() == 0)
            {
                Note(inside, "No tasks yet.", 7);
            }

            return;
        }

        foreach (RecruitInfo recruit in services.Catalog.Recruits
            .Where(known => services.Settlement.IsListed(reading, known.Villager) && !state.Villagers[known.Villager].Arrived && !state.World.Sites.ContainsKey("tent_" + known.Villager) && !state.World.Recruits.Contains(known.Villager) && !HasHouse(state, known.Villager))
            .OrderByDescending(known => services.Settlement.CanMoveIn(reading, known.Villager)))
        {
            Flyer(notes, reading, recruit);
        }

        foreach (VillagerInfo info in services.Catalog.Villagers.Where(known => state.Villagers[known.Id].Arrived || state.World.Sites.ContainsKey("tent_" + known.Id) || state.World.Recruits.Contains(known.Id) || HasHouse(state, known.Id)))
        {
            Neighbor(notes, state, self, reading, info);
        }
    }

    private void Posted(VBoxContainer inside, GridContainer notes, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);

        foreach (NoticeInfo notice in reading.Pinned(self))
        {
            (int done, int wanted) = reading.Progress(self, notice);
            bool taken = self.Arcs.ContainsKey("notice_" + notice.Id);
            PanelContainer paper = services.Ui.Pinned(out VBoxContainer body);
            notes.AddChild(paper);
            HBoxContainer head = services.Ui.Row(3);
            body.AddChild(head);
            head.AddChild(services.Ui.Picture(services.Characters.Face(state, services.Catalog.Villager(notice.Villager)!), new Vector2(14, 14)));
            Label title = Written(notice.Title, 7, services.Ui.Heading);
            title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            title.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            head.AddChild(title);
            body.AddChild(Written(notice.Wants, 6));
            string progress = notice.Total is null
                ? string.Join(", ", notice.Needs.Select(need => $"{services.Catalog.Items[need.Key].Name} {Math.Min(need.Value, self.Inventory.CountOf(need.Key))}/{need.Value}"))
                : $"{(taken ? done : 0)}/{wanted}";
            body.AddChild(Written(progress, 6, done >= wanted && (notice.Total is null || taken) ? services.Ui.Good : null));
            HBoxContainer pay = services.Ui.Row(3);
            body.AddChild(pay);
            Pays(pay, "Reward:", notice.Gold);

            if (notice.Reward is { } reward)
            {
                body.AddChild(Written($"{services.Catalog.Items[reward].Name} x{notice.Count}", 6));
            }

            if (notice.Total is not null && !taken)
            {
                body.AddChild(services.Ui.Button("Take", () => send(new PlayerCommand { Kind = CommandKind.Notice, Text = "take:" + notice.Id })));
            }
            else if (done >= wanted)
            {
                body.AddChild(services.Ui.Button("Hand In", () => send(new PlayerCommand { Kind = CommandKind.Notice, Text = "hand:" + notice.Id })));
            }
        }

        if (notes.GetChildCount() == 0)
        {
            Note(inside, "No notices yet.", 7);
        }
    }

    private bool HasHouse(GameState state, string id)
        => state.MapOf("settlement") is { } farm && farm.Buildings.Any(building => building.Id == "house_" + id);

    // Who could be asked to move in: large and bright, and pressing it is how a home is begun for them.
    private void Flyer(GridContainer flyers, SimContext reading, RecruitInfo recruit)
    {
        VillagerInfo info = services.Catalog.Villager(recruit.Villager)!;
        PanelContainer paper = services.Ui.Fancy(out VBoxContainer body);
        flyers.AddChild(paper);
        HBoxContainer head = services.Ui.Row(5);
        body.AddChild(head);
        PanelContainer face = services.Ui.Well();
        face.MouseFilter = MouseFilterEnum.Ignore;
        face.AddChild(services.Ui.Picture(services.Characters.Face(reading.State, services.Catalog.Villager(recruit.Villager)!), new Vector2(34, 34)));
        head.AddChild(face);
        VBoxContainer name = services.Ui.Column(1);
        name.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        head.AddChild(name);
        name.AddChild(services.Ui.Text(info.Name, 10, services.Ui.Heading));
        name.AddChild(services.Ui.Text(info.Role, 7));
        body.AddChild(Written($"\"{recruit.Intro}\"", 7));

        if (services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == "tent_" + recruit.Villager) is { Started: false })
        {
            paper.AddChild(services.Ui.Cover(() =>
            {
                send(new PlayerCommand { Kind = CommandKind.Plan, Text = "tent_" + recruit.Villager });
                Close();
            }));
        }
    }

    // Somebody who has been asked in, with what is still outstanding for them; once the home can be raised higher, pressing it begins that.
    private void Neighbor(GridContainer notes, GameState state, PlayerState self, SimContext reading, VillagerInfo info)
    {
        VillagerState neighbor = state.Villagers[info.Id];
        PanelContainer paper = services.Ui.Flyer(out VBoxContainer body);
        notes.AddChild(paper);
        HBoxContainer head = services.Ui.Row(4);
        body.AddChild(head);
        head.AddChild(services.Ui.Picture(services.Characters.Face(state, info), new Vector2(22, 22)));
        VBoxContainer name = services.Ui.Column(0);
        name.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        head.AddChild(name);
        name.AddChild(services.Ui.Text(info.Name, 8, services.Ui.Heading));
        name.AddChild(services.Ui.Text(info.Role, 6));
        List<(string Text, Color? Color)> outstanding = [];

        if (!neighbor.Arrived)
        {
            if (services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == "tent_" + info.Id) is { Started: true } tent)
            {
                outstanding.Add(($"Tent needs {Costs(tent.Remaining, tent.RemainingGold)}", services.Ui.Bad));
            }

            List<PlotRequirement> unmet = [.. services.Settlement.Requirements(reading, info.Id).Where(requirement => !requirement.Met)];

            foreach (PlotRequirement requirement in unmet)
            {
                outstanding.Add(($"Needs {requirement.Text}", services.Ui.Bad));
            }

            if (outstanding.Count == 0)
            {
                outstanding.Add(("Moves in tomorrow", services.Ui.Good));
            }
        }
        else
        {
            if (neighbor.Unhappy)
            {
                outstanding.Add(("Unhappy, and not helping out", services.Ui.Bad));
            }
            else if (neighbor.Neglect > 0)
            {
                outstanding.Add(($"{neighbor.Neglect} {(neighbor.Neglect == 1 ? "day" : "days")} without a meal", services.Ui.Bad));
            }

            if (neighbor.FedDay < state.World.Day || neighbor.Neglect > 0)
            {
                outstanding.Add(($"Supplies: a meal worth {services.Settlement.Meal(reading, info.Id)}g or more{(services.Settlement.Craving(reading, info.Id) is { } craving ? $", craving {services.Catalog.Items[craving].Name.InSentence}" : "")}", null));
            }

            outstanding.AddRange(services.Settlement.Asked(reading, info.Id).Where(task => state.World.Ready.Contains(task.Id)).Select(task => ($"Talk to them about {task.Title}", (Color?)services.Ui.Good)));

            if (services.Settlement.Waits(reading, info.Id))
            {
                outstanding.Add(("Has something to teach", services.Ui.Good));
            }

            if (services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == "upgrade_" + info.Id) is { } upgrade)
            {
                outstanding.Add(($"{upgrade.Name}: {(upgrade.Started ? "still needs" : "needs")} {Costs(upgrade.Remaining, upgrade.RemainingGold)}", null));

                if (!upgrade.Started)
                {
                    paper.AddChild(services.Ui.Cover(() => send(new PlayerCommand { Kind = CommandKind.Begin, Text = upgrade.Id })));
                }
            }
        }

        foreach ((string text, Color? color) in outstanding)
        {
            body.AddChild(Written(text, 6, color));
        }

        if (outstanding.Count == 0)
        {
            body.AddChild(Written("Nothing outstanding.", 6));
        }
    }

    // A one-time upgrade or feature, small enough that many fit; pressing it opens what it wants.
    private void Task(GridContainer notes, GameState state, SimContext reading, TaskInfo task)
    {
        VillagerInfo info = services.Catalog.Villager(task.Villager)!;
        bool ready = state.World.Ready.Contains(task.Id);
        Dictionary<string, int> brought = state.World.Brought.GetValueOrDefault(task.Id) ?? [];
        PanelContainer paper = services.Ui.Pinned(out VBoxContainer body);
        notes.AddChild(paper);
        HBoxContainer head = services.Ui.Row(3);
        body.AddChild(head);
        head.AddChild(services.Ui.Picture(services.Characters.Face(state, info), new Vector2(14, 14)));
        Label title = Written(string.Join(", ", services.Settlement.Unlocks(reading, task)), 7, services.Ui.Heading);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        title.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        head.AddChild(title);

        if (ready)
        {
            body.AddChild(Written($"Done. Talk to {info.Name}.", 6, services.Ui.Good));
        }
        else
        {
            HFlowContainer wants = new();
            wants.AddThemeConstantOverride("h_separation", 3);
            wants.AddThemeConstantOverride("v_separation", 1);
            body.AddChild(wants);

            foreach ((string item, int wanted) in task.Needs)
            {
                HBoxContainer need = services.Ui.Row(1);
                need.TooltipText = services.Catalog.Items[item].Name;
                need.AddChild(services.Ui.Picture(services.Art.Get("item_" + item), new Vector2(10, 10)));
                need.AddChild(services.Ui.Text($"{brought.GetValueOrDefault(item)}/{wanted}", 6, brought.GetValueOrDefault(item) >= wanted ? services.Ui.Good : null));
                wants.AddChild(need);
            }
        }

        Button cover = services.Ui.Cover(() => Open(MenuPage.Task, task.Id));
        cover.TooltipText = Purpose(task, ready);
        paper.AddChild(cover);
    }

    // The cover hides the item tooltips, so what the task wants is part of its own.
    private string Purpose(TaskInfo task, bool ready)
    {
        List<string> lines = [];
        lines.AddRange(services.Catalog.Recruits.Where(recruit => recruit.Task == task.Id).Select(recruit => services.Catalog.Villager(recruit.Villager)!).Select(info => $"{info.Name}, {info.Role}, may be asked to move in."));
        lines.AddRange(services.Catalog.Obstacles.Where(obstacle => obstacle.Task == task.Id).Select(obstacle => $"{obstacle.Name} can be cleared."));
        lines.AddRange(services.Catalog.Projects.Where(project => project.Task == task.Id).Select(project => $"{project.Name}: {project.Description}"));

        if (task.Raises > 0)
        {
            lines.Add($"{services.Catalog.Villager(task.Villager)!.Name}'s {services.Catalog.Upgrades[task.Raises - 1].Name.ToLowerInvariant()}: a better home, furnished further, with more goods in their shop.");
        }

        if (lines.Count == 0)
        {
            lines.AddRange(services.Catalog.Tasks.Where(next => next.After.Contains(task.Id)).Select(next => $"Leads to {next.Title.ToLowerInvariant()}."));
        }

        if (!ready)
        {
            lines.Add($"Wants {string.Join(", ", task.Needs.Select(need => $"{need.Value} {services.Catalog.Items[need.Key].Name.InSentence.Counted(need.Value)}"))}.");
        }

        return string.Join("\n", lines);
    }

    // What a task wants, as at a construction: each thing, how much is in, and what to put in of what is carried.
    private void TaskPage(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);

        if (services.Catalog.Task(villager) is not { } task || !services.Settlement.Asked(reading, task.Villager).Contains(task))
        {
            Open(MenuPage.Board);
            return;
        }

        VillagerInfo info = services.Catalog.Villager(task.Villager)!;
        bool ready = state.World.Ready.Contains(task.Id);
        Dictionary<string, int> brought = state.World.Brought.GetValueOrDefault(task.Id) ?? [];
        double done = ready ? task.Needs.Count : task.Needs.Sum(need => Math.Min(1.0, brought.GetValueOrDefault(need.Key) / (double)need.Value));

        PanelContainer header = services.Ui.Strip();
        page.AddChild(header);
        HBoxContainer top = services.Ui.Row(8);
        header.AddChild(top);
        PanelContainer frame = services.Ui.Well();
        frame.AddChild(services.Ui.Picture(services.Characters.Face(state, info), new Vector2(40, 40)));
        frame.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(frame);
        VBoxContainer words = services.Ui.Column(3);
        words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(words);
        words.AddChild(services.Ui.Text(string.Join(", ", services.Settlement.Unlocks(reading, task)), 9, services.Ui.Heading));
        words.AddChild(services.Ui.Text($"Asked by {info.Name}", 7));
        words.AddChild(Meter(done, task.Needs.Count, services.Ui.Good, 7));
        words.AddChild(services.Ui.Text($"{(int)(done * 100 / Math.Max(1, task.Needs.Count))}%", 6));

        if (ready)
        {
            Note(page, $"Everything is in. Talk to {info.Name}.", 8, services.Ui.Good);
            return;
        }

        GridContainer cards = new() { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 3);
        cards.AddThemeConstantOverride("v_separation", 3);
        page.AddChild(cards);

        foreach ((string item, int needed) in task.Needs)
        {
            ItemInfo thing = services.Catalog.Items[item];
            Card(cards, step => new PlayerCommand { Kind = CommandKind.Provide, Text = task.Id, Target = item, Number = step }, item, thing.Name, services.Art.Get("item_" + item), brought.GetValueOrDefault(item), needed, self.Inventory.CountOf(item), "Pack", [1, 10], services.Catalog.Describe(item));
        }

        Button back = services.Ui.Button("Back", Back);
        back.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        page.AddChild(back);
    }

    // The box outside a neighbor's home, where what they need for the day is left.
    private void Supplies(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);

        if (services.Catalog.Villager(villager) is not { } info || !state.Villagers[villager].Arrived)
        {
            Close();
            return;
        }

        VillagerState neighbor = state.Villagers[villager];
        int worth = services.Settlement.Meal(reading, villager);
        string? craving = services.Settlement.Craving(reading, villager);
        bool fed = neighbor.FedDay >= state.World.Day && neighbor.Neglect == 0;

        PanelContainer header = services.Ui.Strip();
        page.AddChild(header);
        HBoxContainer top = services.Ui.Row(8);
        header.AddChild(top);
        PanelContainer frame = services.Ui.Well();
        frame.AddChild(services.Ui.Picture(services.Characters.Face(state, info), new Vector2(40, 40)));
        frame.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(frame);
        VBoxContainer words = services.Ui.Column(3);
        words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        top.AddChild(words);
        words.AddChild(services.Ui.Text($"{info.Name}'s supplies", 9, services.Ui.Heading));
        words.AddChild(services.Ui.Text(neighbor.Unhappy ? "Unhappy, and not helping out." : fed ? "Fed today." : $"A meal worth {worth}g or more.{(craving is null ? "" : $" Craving {services.Catalog.Items[craving].Name.InSentence}.")}", 7, fed ? services.Ui.Good : null));
        words.AddChild(Meter(fed ? 1 : 0, 1, services.Ui.Good, 7));

        GridContainer cards = new() { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 3);
        cards.AddThemeConstantOverride("v_separation", 3);
        page.AddChild(cards);

        foreach (ItemStack stack in self.Inventory.OfType<ItemStack>().GroupBy(slot => slot.Item).Select(group => new ItemStack { Item = group.Key, Count = group.Sum(slot => slot.Count) }).Where(slot => services.Catalog.Items[slot.Item] is { IsEdible: true, Kind: not ItemKind.Brew } dish && dish.Price >= worth))
        {
            ItemInfo dish = services.Catalog.Items[stack.Item];
            PanelContainer card = services.Ui.Strip();
            card.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            card.CustomMinimumSize = new Vector2(92, 0);
            card.TooltipText = services.Catalog.Describe(stack.Item);
            cards.AddChild(card);
            VBoxContainer column = services.Ui.Column(2);
            column.Alignment = BoxContainer.AlignmentMode.Center;
            card.AddChild(column);
            PanelContainer socket = services.Ui.Well();
            socket.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
            socket.AddChild(services.Ui.Picture(services.Art.Get("item_" + stack.Item), new Vector2(32, 32)));
            column.AddChild(socket);
            Label label = services.Ui.Text(dish.Name, 6, stack.Item == craving ? services.Ui.Good : null);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            column.AddChild(label);
            Label carried = services.Ui.Text($"Pack {stack.Count:N0}", 6);
            carried.HorizontalAlignment = HorizontalAlignment.Center;
            carried.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            column.AddChild(carried);
            Button give = services.Ui.Button("Give", () => send(new PlayerCommand { Kind = CommandKind.Feed, Text = villager, Target = stack.Item }));
            Bar(give, fed ? "Fed today." : null);
            column.AddChild(give);
        }
    }

    private Button RaiseButton(PlotInfo upgrade)
    {
        Button raise = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Begin, Text = upgrade.Id }));
        raise.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        Bar(raise, upgrade.Started ? "Already begun." : null);
        return raise;
    }

    private void Waystones(VBoxContainer page, GameState state, PlayerState self)
    {
        // A friend may take the stone up while its list is open.
        if (state.Maps[self.Map].ObjectAt(chest) is not { Item: "waystone" })
        {
            Close();
            return;
        }

        List<(string Map, Cell Cell)> stones = [.. state.Waystones()];
        int others = 0;

        foreach (IGrouping<string, (string Map, Cell Cell)> place in stones.GroupBy(stone => state.StoneArea(stone.Map, stone.Cell)))
        {
            string name = place.Key switch
            {
                "settlement" => state.World.Name,
                "home" => "Home",
                "isle" => "Gull Isle",
                "frostpeak" => "Frostpeak",
                "headland" => "Gannet Head",
                "seacave" => "The sea cave",
                "hollow" => "The Steaming Hollow",
                "skyholm" => "Skyholm",
                "tavern_room" => "The tavern",
                _ when place.Key.StartsWith("house_", StringComparison.Ordinal) => services.Catalog.Villager(place.Key["house_".Length..])!.Name + "'s home",
                _ when services.Catalog.Islands.FirstOrDefault(island => island.Id == place.Key) is { } island => island.Name,
                _ when place.Key.IsMine => "The mine",
                _ when place.Key.IsBarrow => "The Sunken Barrow",
                _ when place.Key.IsVault => "The Undervault",
                _ => "The " + place.Key,
            };
            int number = 0;

            foreach ((string map, Cell cell) in place)
            {
                number++;

                // The stone being touched is no place to go.
                if (map == self.Map && cell == chest)
                {
                    continue;
                }

                others++;
                HBoxContainer row = Entry(page, "item_waystone", place.Count() > 1 ? $"{name} ({number})" : name);
                row.AddChild(services.Ui.Button("Go", () =>
                {
                    send(new PlayerCommand { Kind = CommandKind.Waystone, Text = map, X = cell.X, Y = cell.Y });
                    Close();
                }));
            }
        }

        if (others == 0)
        {
            Note(page, "No other waystones yet.");
        }
    }

    private void Expeditions(VBoxContainer page, GameState state)
    {
        if (state.World.Expedition is { } run)
        {
            string away = services.Catalog.Routes.FirstOrDefault(route => route.Id == run.Route)?.Destination ?? "distant parts";
            Note(page, $"The wagons are away to {away}, and are expected back {state.World.Date(run.Back)}.", 8);
            return;
        }


        foreach (RouteInfo route in services.Catalog.Routes)
        {
            HBoxContainer row = Entry(page, "item_" + route.Needs.Keys.First(), $"{char.ToUpperInvariant(route.Name[0])}{route.Name[1..]}: {route.Text}\n{Costs(route.Needs)}, {route.Days} days.");
            Dictionary<string, int> carried = route.Needs.Keys.ToDictionary(item => item, item => state.Players.Values.Where(player => player.Connected).Sum(player => player.Inventory.CountOf(item)));
            bool lacking = route.Needs.Any(need => carried[need.Key] < need.Value);
            Label held = services.Ui.Text("Pack " + string.Join(", ", route.Needs.Select(need => $"{Math.Min(carried[need.Key], need.Value)}/{need.Value}")), 7, lacking ? services.Ui.Bad : services.Ui.Good);
            held.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            VBoxContainer end = services.Ui.Column(2);
            end.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            Aside(row).AddChild(end);
            HBoxContainer pay = services.Ui.Row(5);
            pay.Alignment = BoxContainer.AlignmentMode.End;
            end.AddChild(pay);
            HBoxContainer foot = services.Ui.Row(5);
            foot.Alignment = BoxContainer.AlignmentMode.End;
            end.AddChild(foot);

            Pays(pay, "Pays", route.Pay);
            foot.AddChild(held);
            Button load = services.Ui.Button("Send", () => send(new PlayerCommand { Kind = CommandKind.Expedition, Text = route.Id }));
            Bar(load, lacking ? "Not enough materials." : null);
            load.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            foot.AddChild(load);
        }
    }

    // One course is flown at a time, and may be changed any day before she is due home.
    private void Voyages(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;

        if (!world.Works.Contains("airship"))
        {
            Note(page, "No airship yet.");
            return;
        }

        HBoxContainer lift = Entry(page, "item_skystone", "Skyholm");
        Button rise = services.Ui.Button("Go Up", () =>
        {
            send(new PlayerCommand { Kind = CommandKind.Ascend });
            Close();
        });
        rise.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        lift.AddChild(rise);

        int left = Math.Max(1, world.Total("airship_day") + 7 - world.Day);
        Note(page, $"Due home in {left} {(left == 1 ? "morning" : "mornings")}.", 8);

        foreach (VoyageInfo voyage in services.Catalog.Voyages)
        {
            string picture = voyage.Id switch { "isles" => "item_sky_melon_seeds", "forges" => "item_gold_bar", "markets" => "ui_coin", _ => "item_aether_cell" };
            HBoxContainer row = Entry(page, picture, $"{char.ToUpperInvariant(voyage.Name[0])}{voyage.Name[1..]}: {voyage.Draw}.");
            HBoxContainer end = Aside(row);
            Pays(end, $"Pays {voyage.LeastGold:N0} to", voyage.MostGold);
            Button choose = services.Ui.Button(world.Voyage == voyage.Id ? "Bound There" : "Set Course", () => send(new PlayerCommand { Kind = CommandKind.Steer, Text = voyage.Id }));
            choose.Disabled = world.Voyage == voyage.Id;
            choose.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            end.AddChild(choose);
        }
    }

    private void Chart(VBoxContainer page, GameState state, PlayerState self)
    {
        WorldFacts world = state.World;
        bool harbor = world.Works.Contains("harbor");
        IslandInfo[] moored = [.. services.Catalog.Islands.Where(island => world.Cleared.Contains(island.Hull))];

        if (moored.Length > 0)
        {
            HBoxContainer sea = Entry(page, "item_rope", "The open sea");
            Button set = services.Ui.Button("Set Sail", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Sail, Text = "sea" });
                Close();
            });
            set.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            sea.AddChild(set);
        }

        if (moored.Length > 0 && world.SeaToday.Count > 0)
        {
            Entry(page, "item_ship_in_bottle", string.Join(", ", world.SeaToday.Select(seen => services.Catalog.SeaEvents.First(known => known.Id == seen).Name)));
        }

        foreach (IslandInfo island in moored.Where(island => world.Total("dock_" + island.Id) > 0))
        {
            string picture = island.Id switch { "corsair" => "item_ancient_coin", "mangrove" => "item_croc_hide", "cinder" => "item_cinder_core", _ => "item_rime_shard" };
            HBoxContainer row = Entry(page, picture, island.Name);
            // Two buttons beside a name leave it too little room at large text.
            HBoxContainer beside = harbor ? Aside(row) : row;
            Button go = services.Ui.Button("Sail", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Sail, Text = island.Id });
                Close();
            });
            go.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            beside.AddChild(go);

            if (harbor)
            {
                ShipRun? sailing = world.Runs.FirstOrDefault(run => run.Island == island.Id);
                Button run = services.Ui.Button(sailing is null ? "Send a Ship" : $"Back in {Math.Max(1, sailing.Back - world.Day)}", () => send(new PlayerCommand { Kind = CommandKind.Dispatch, Text = island.Id }));

                SimContext reading = new(state, services.Catalog, Random.Shared);

                if (sailing is null)
                {
                    Cost(beside, state, services.Fleet.Provisions(reading));
                }

                Bar(run, services.Fleet.Refusal(reading, island.Id));
                run.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                beside.AddChild(run);
            }
        }

        if (harbor)
        {
            RefitInfo? next = services.Catalog.Refits.FirstOrDefault(refit => refit.Level == world.Total("ship_level") + 1);
            HBoxContainer fit = Entry(page, "item_plank", next is null ? $"Ships, level {world.Total("ship_level")}" : $"Ships, level {world.Total("ship_level")}\n{Costs(next.Materials)}");

            if (next is not null)
            {
                HBoxContainer end = Aside(fit);
                Cost(end, state, next.Gold);
                Button refit = services.Ui.Button("Refit", () => send(new PlayerCommand { Kind = CommandKind.Refit }));
                Bar(refit, Shortfall(state, next.Materials, next.Gold));
                refit.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                end.AddChild(refit);
            }

            foreach (ShipRun run in world.Runs)
            {
                Entry(page, "item_rope", $"{services.Catalog.Villager(run.Crew)!.Name} is out at {services.Catalog.Islands.First(island => island.Id == run.Island).Name}");
            }

            foreach (BountyInfo bounty in world.Posted(services.Catalog))
            {
                bool paid = world.Paid(bounty);
                int done = world.Progress(bounty);
                HBoxContainer row = Entry(page, bounty.Item is null ? "ui_coin" : "item_" + bounty.Item, $"{bounty.Deed}\n{done}/{bounty.Goal}");
                HBoxContainer end = Aside(row);
                Pays(end, "Pays", bounty.Gold);
                Button claim = services.Ui.Button(paid ? "Paid" : "Claim", () => send(new PlayerCommand { Kind = CommandKind.Claim, Text = bounty.Id }));
                Bar(claim, paid ? "Already claimed." : done < bounty.Goal ? "Not done yet." : null);
                claim.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                end.AddChild(claim);
            }
        }
    }

    private void Lift(VBoxContainer page, GameState state)
    {
        int reached = state.World.Total("depth");

        for (int floor = 5; floor <= reached; floor += 5)
        {
            int going = floor;
            HBoxContainer row = Entry(page, "item_pickaxe_1", $"Floor {floor}");
            Button ride = services.Ui.Button("Ride", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Lower, Number = going });
                Close();
            });
            ride.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(ride);
        }

        if (reached < 5)
        {
            Note(page, "No floors reached yet.", 8);
        }
    }

    private void Resident(VBoxContainer page, GameState state, PlayerState self)
    {
        if (services.Catalog.Villager(villager) is not { Island: { } island } islander)
        {
            return;
        }

        WorldFacts world = state.World;
        Note(page, $"{islander.Name}, {islander.Role}", 8, services.Ui.Heading);
        Note(page, islander.Pitch ?? "");

        if (world.Total("resident_" + islander.Id) > 0)
        {
            Note(page, "Will come to the valley.");
            return;
        }

        Button ask = services.Ui.Button("Ask Them to Come", () =>
        {
            send(new PlayerCommand { Kind = CommandKind.Recruit, Text = islander.Id });
            Close();
        });
        Bar(ask, world.Total("outpost_" + island) < islander.IslandLevel ? $"Needs outpost level {islander.IslandLevel}." : null);
        page.AddChild(ask);
    }

    private void Post(VBoxContainer page, GameState state, PlayerState self)
    {
        // A letter that drops in while the page is open is read there and then, so that its gift is handed over.
        int latest = state.World.Letters.Where(letter => letter.To is null || letter.To == self.Id).Select(letter => letter.Id).DefaultIfEmpty(0).Max();

        if (newest >= 0 && latest > newest)
        {
            send(new PlayerCommand { Kind = CommandKind.ReadMail });
        }

        newest = latest;
        Posting(page, state, self);
        Cargo(page, state, self);

        if (!state.World.Letters.Any(letter => letter.To is null || letter.To == self.Id))
        {
            Note(page, "No post yet.", 8);
        }

        foreach (Letter letter in Enumerable.Reverse(state.World.Letters).Where(letter => letter.To is null || letter.To == self.Id))
        {
            PanelContainer paper = services.Ui.Strip();
            page.AddChild(paper);
            HBoxContainer row = services.Ui.Row(6);
            paper.AddChild(row);
            Texture2D picture = services.Art.Get(letter.Gift is null ? "fx_parcel" : "item_" + letter.Gift);
            row.AddChild(services.Ui.Picture(picture, Vector2.One * Fit(picture)));
            VBoxContainer body = services.Ui.Column(1);
            body.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            row.AddChild(body);
            Label from = services.Ui.Text($"From {letter.From}, {state.World.Date(letter.Day)}", 8, services.Ui.Heading);
            from.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            body.AddChild(from);
            Label words = services.Ui.Text(letter.Text + (letter.Gift is null ? "" : $"  [Enclosed: {services.Catalog.Items[letter.Gift].Name}{(letter.Count > 1 ? $" x{letter.Count}" : "")}]"), 7);
            words.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            body.AddChild(words);
        }
    }

    // A note, and whatever is held, can be sent to another farmer, who has it in the morning.
    private void Cargo(VBoxContainer page, GameState state, PlayerState self)
    {
        List<PlayerState> farmers = [.. state.Players.Values.Where(other => other.Id != self.Id)];

        if (farmers.Count == 0)
        {
            return;
        }

        ItemStack? pack = self.Held is null ? null : self.Inventory[self.Selected];
        Note(page, "Write to Another Farmer", 8, services.Ui.Heading);

        if (pack is not null)
        {
            Note(page, $"Goes with your {services.Catalog.Items[pack.Item].Name.InSentence}{(pack.Count > 1 ? $" x{pack.Count}" : "")} ({services.Catalog.Freight}g)");
        }

        LineEdit words = new LineEdit { Text = draft ?? "", MaxLength = 200, PlaceholderText = "What should it say?" }.ShutMenuOnBack();
        words.TextChanged += text => draft = text;
        page.AddChild(words);
        GridContainer addresses = new() { Columns = 4 };
        page.AddChild(addresses);

        foreach (PlayerState farmer in farmers)
        {
            Button address = services.Ui.Button(farmer.Name, () =>
            {
                send(new PlayerCommand { Kind = CommandKind.SendCargo, Target = farmer.Id, Text = words.Text });
                draft = null;
                words.Text = "";
            });
            Bar(address, pack is not null && state.World.Money < services.Catalog.Freight ? "Not enough gold." : null);
            addresses.AddChild(address);
        }
    }

    // What is held can be sent from here to any neighbor who has not had presents enough.
    private void Posting(VBoxContainer page, GameState state, PlayerState self)
    {
        List<VillagerInfo> neighbors = [.. services.Catalog.Villagers.Where(info => state.Villagers.TryGetValue(info.Id, out VillagerState? living) && living.Arrived)];

        if (neighbors.Count == 0)
        {
            return;
        }

        if (self.Held is not { } item || !services.Catalog.Items[item].CanPost)
        {
            return;
        }

        List<VillagerInfo> waiting = [.. neighbors.Where(info => self.Relationships.GetValueOrDefault(info.Id) is not { } bond || (!bond.GiftedToday && bond.GiftsThisWeek < 2))];
        string name = services.Catalog.Items[item].Name.InSentence;

        if (waiting.Count == 0)
        {
            Note(page, $"Every neighbor has had presents enough from you, so your {name} stays with you.", 7);
            return;
        }

        Note(page, $"Post your {name} to a neighbor ({services.Catalog.Postage}g). It arrives in the morning.", 8, services.Ui.Heading);
        GridContainer addresses = new() { Columns = 5 };
        page.AddChild(addresses);

        foreach (VillagerInfo info in waiting)
        {
            Button address = services.Ui.Button(info.Name, () => send(new PlayerCommand { Kind = CommandKind.SendParcel, Text = info.Id }));
            Bar(address, state.World.Money < services.Catalog.Postage ? "Not enough gold." : null);
            addresses.AddChild(address);
        }
    }

    // Typing needs a keyboard, so the likeliest words are also a press away.
    private void Sign(VBoxContainer page, GameState state, PlayerState self)
    {
        if (state.Maps[self.Map].ObjectAt(chest) is not { Item: "signpost" } post)
        {
            Close();
            return;
        }

        LineEdit words = new LineEdit { Text = draft ?? post.Text ?? "", MaxLength = 60, PlaceholderText = "What should it say?" }.ShutMenuOnBack();
        words.TextChanged += text => draft = text;
        words.TextSubmitted += Write;
        page.AddChild(words);
        page.AddChild(services.Ui.Button("Write It", () => Write(words.Text)));

        foreach (string saying in (ReadOnlySpan<string>)["Home sweet home", "This way", "Keep off my crops!", "Seeds and tools", "Gone fishing", "Help yourself"])
        {
            page.AddChild(services.Ui.Choice(saying, () => Write(saying)));
        }

        page.AddChild(services.Ui.Button("Wipe It Clean", () => Write("")));
    }

    private void Write(string words)
    {
        send(new PlayerCommand { Kind = CommandKind.Write, X = chest.X, Y = chest.Y, Text = words });
        Close();
    }

    private void Chest(VBoxContainer page, GameState state, PlayerState self)
    {
        if (state.Maps[self.Map].ObjectAt(chest) is not { Contents: { } contents } box)
        {
            Close();
            return;
        }

        Note(page, box.Item switch
        {
            "harvest_golem" => "The Golem's Basket",
            "farm_stand" => "Farm Stand",
            "cellar_hatch" => "Cellar",
            "attic_trunk" => "Attic Trunk",
            "label_chest" or "sorting_chest" or "sorting_vault" => $"{services.Catalog.Items[box.Item].Name}: {(box.Text is { } label ? services.Catalog.Items[label].Name.InSentence : "unmarked")}",
            _ => "Chest",
        }, 8, services.Ui.Heading);
        Grid(page, contents, slot => send(new PlayerCommand { Kind = CommandKind.ChestTake, X = chest.X, Y = chest.Y, Number = slot }));
        Note(page, "Your Pack", 8, services.Ui.Heading);
        Grid(page, self.Inventory, slot => send(new PlayerCommand { Kind = CommandKind.ChestPut, X = chest.X, Y = chest.Y, Number = slot }));
        HBoxContainer tidying = services.Ui.Row();
        tidying.AddChild(services.Ui.Button("Add to Stacks", () => send(new PlayerCommand { Kind = CommandKind.ChestStack, X = chest.X, Y = chest.Y })));
        tidying.AddChild(services.Ui.IconButton("ui_sort", "Sort", () => send(new PlayerCommand { Kind = CommandKind.Sort, X = chest.X, Y = chest.Y, Number = 1 })));

        if (box.Item.IsSorter)
        {
            tidying.AddChild(services.Ui.Button("Mark", () => send(new PlayerCommand { Kind = CommandKind.Label, X = chest.X, Y = chest.Y })));
        }

        if (box.Item == "sorting_vault")
        {
            tidying.AddChild(services.Ui.Button("Draw In", () => send(new PlayerCommand { Kind = CommandKind.Gather, X = chest.X, Y = chest.Y })));
        }

        page.AddChild(tidying);
    }

    private void Pause(VBoxContainer page)
    {
        page.AddChild(services.Ui.Button("Resume", Close));

        if (IsHost)
        {
            page.AddChild(services.Ui.Button("Multiplayer", () => Open(MenuPage.Multiplayer)));
        }

        page.AddChild(services.Ui.Button("Settings", () => Open(MenuPage.Settings)));
        page.AddChild(services.Ui.Button(IsHost ? "Save and Quit" : "Leave", () => Open(MenuPage.Leave)));
    }

    private void Leaving(VBoxContainer page)
    {
        page.AddChild(services.Ui.Button("Back", Back));
        page.AddChild(services.Ui.Button("Main Menu", () => Quit?.Invoke()));
        page.AddChild(services.Ui.Button("Desktop", () => Exit?.Invoke()));
    }

    private void MovingOn(VBoxContainer page, GameState state)
    {
        Note(page, state.Phase.Label, 8, services.Ui.Heading, 96).HorizontalAlignment = HorizontalAlignment.Center;
        DayPhase? next = state.Phase.Following;
        int steps = 0;

        while (next is { } phase)
        {
            steps++;
            int taken = steps;
            page.AddChild(services.Ui.Button(phase.Label, () => MoveOn(taken)));
            next = phase.Following;
        }
    }

    private void MoveOn(int steps)
    {
        send(new PlayerCommand { Kind = CommandKind.MoveOn, Number = steps });
        Close();
    }

    // The subject is who asked and the part of the day, divided by a bar.
    private void Agreeing(VBoxContainer page)
    {
        string[] asked = villager.Split('|');

        if (asked.Length == 2)
        {
            Label heading = Note(page, $"{asked[0]}: {asked[1]}", 8, services.Ui.Heading, 110);
            heading.HorizontalAlignment = HorizontalAlignment.Center;
        }

        page.AddChild(services.Ui.Button("Accept", () => Answer(true)));
        page.AddChild(services.Ui.Button("Decline", () => Answer(false)));
    }

    private void Answer(bool agreed)
    {
        answered = true;
        send(new PlayerCommand { Kind = CommandKind.Vote, Number = agreed ? 1 : 0 });
        Close();
    }

    private void Lying(VBoxContainer page)
    {
        page.AddChild(services.Ui.Button("Sleep", () => Lie(0)));
        page.AddChild(services.Ui.Button("Rest", () => Lie(1)));
    }

    private void Lie(int resting)
    {
        send(new PlayerCommand { Kind = CommandKind.Sleep, Number = resting });
        Close();
    }

    private void Preference(VBoxContainer page, PlayerState self)
    {
        settingsPanel = new SettingsPanel(services, Preferences) { Width = 296, Without = self.CombatKnown ? [] : ["combat_attire"], Storytelling = IsHost };
        settingsPanel.Changed = () => Configured?.Invoke(settingsPanel.Chosen());
        page.AddChild(settingsPanel);
        page.AddChild(services.Ui.Button("Back", Back));
    }

    private IEnumerable<(string Id, string Name)> Guests(GameState state, PlayerState self)
        => state.Players.Values.Where(player => player.Connected && player.Id != self.Id).OrderBy(player => player.Id, StringComparer.Ordinal).Select(player => (player.Id, player.Name));

    private void Hosting(VBoxContainer page, GameState state, PlayerState self, string status)
    {
        IUiKit ui = services.Ui;

        if (status.Length > 0)
        {
            Note(page, status, 8);
        }

        LineEdit port = new LineEdit { Text = sharePort, MaxLength = 5, Editable = !IsShared, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();
        LineEdit password = new LineEdit { Text = sharePassword, MaxLength = 32, Secret = true, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();
        port.TextChanged += text => sharePort = text;
        password.TextChanged += text => sharePassword = text;
        GridContainer fields = new() { Columns = 2 };
        fields.AddThemeConstantOverride("h_separation", 3);
        fields.AddThemeConstantOverride("v_separation", 2);
        fields.AddChild(ui.Text("Port", 7));
        fields.AddChild(port);
        fields.AddChild(ui.Text("Password", 7));
        fields.AddChild(password);
        page.AddChild(fields);

        if (shareProblem.Length > 0)
        {
            Note(page, shareProblem, 7, ui.Bad);
        }

        if (!IsShared)
        {
            page.AddChild(ui.Button("Let Players Join", () =>
            {
                shareProblem = !int.TryParse(sharePort, out int chosen) ? "The port is a number from 1 to 65535." : Share is null ? "This game cannot be shared." : Share(chosen, sharePassword) ?? "";
                IsShared = shareProblem.Length == 0;
                Rebuild();
            }));
        }
        else
        {
            string addresses = string.Join(", ", IP.GetLocalAddresses().Where(address => address.Contains('.') && !address.StartsWith("127.", StringComparison.Ordinal)));
            Note(page, $"{addresses} (port {sharePort})");
            page.AddChild(ui.Button("Change Password", () =>
            {
                shareProblem = Share?.Invoke(0, sharePassword) ?? "";
                Rebuild();
            }));

            foreach ((string id, string name) in Guests(state, self))
            {
                HBoxContainer row = ui.Row();
                Label called = ui.Text(name, 7);
                called.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                row.AddChild(called);
                row.AddChild(ui.Button("Send Away", () => Kick?.Invoke(id)));
                page.AddChild(row);
            }

            page.AddChild(ui.Button("Stop Letting Players Join", () =>
            {
                Unshare?.Invoke();
                IsShared = false;
                shareProblem = "";
                Rebuild();
            }));
        }

        page.AddChild(ui.Button("Back", Back));
    }

    // The page is drawn again from what the session says now, which the next refresh does once the signature differs.
    private void Rebuild()
    {
        shown = "";
    }
}
