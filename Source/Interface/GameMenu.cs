namespace Markwardt.TownSim;

/// <summary>Every menu of a running game, one page at a time.</summary>
internal sealed partial class GameMenu(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private PanelContainer panel = null!;
    private FocusHint hint = null!;
    private Label heading = null!;
    private HBoxContainer purse = null!;
    private HBoxContainer tabs = null!;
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
    private int revealed = int.MaxValue;
    private bool opened = true;
    private string pickedItem = "";
    private string made = "";
    private string shown = "";
    private readonly int readStep = 40;
    private bool fresh;
    private int newest = -1;
    private MenuPage dressedFrom = MenuPage.Pack;
    private Tween? fade;

    /// <summary>Gets a value indicating whether the game runs and is saved on this machine.</summary>
    public bool IsHost { get; init; }

    /// <summary>Gets a value indicating whether friends can join the game run on this machine.</summary>
    public bool IsShared { get; init; }

    /// <summary>Gets a value indicating whether a menu is open.</summary>
    public bool IsOpen => Visible;

    /// <summary>Gets where the left edge of the page lies on screen, or 0 while none is open.</summary>
    public float Edge => Visible ? panel.GlobalPosition.X : 0;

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

    /// <summary>Gets or sets whether music and sound effects are on, as the pause page shows them.</summary>
    public (bool Music, bool Effects) Hearing { get; set; } = (true, true);

    /// <summary>Gets or sets what is told when either is switched on the pause page.</summary>
    public Action<bool, bool>? Heard { get; set; }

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
        ColorRect dim = new() { Color = new Color(0.08f, 0.04f, 0.02f, 0.35f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        panel = ui.Panel();
        AddChild(panel);
        panel.AnchorLeft = panel.AnchorRight = panel.AnchorTop = panel.AnchorBottom = 0.5f;
        panel.OffsetLeft = -160;
        panel.OffsetRight = 160;
        panel.OffsetTop = -126;
        panel.OffsetBottom = 118;

        VBoxContainer column = ui.Column(4);
        panel.AddChild(column);
        HBoxContainer top = ui.Row();
        column.AddChild(top);
        heading = ui.Text("", 9, services.Ui.Heading);
        heading.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(heading);
        purse = ui.Row(0);
        top.AddChild(purse);
        top.AddChild(ui.Button("X", Close));
        tabs = ui.Row(2);
        column.AddChild(tabs);

        foreach (MenuPage page in Tabbed())
        {
            Button tab = ui.Tab(page.ToString(), services.Art.Get(TabIcon(page)), () => Open(page));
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

        if (page == MenuPage.Board && Page != MenuPage.Board)
        {
            boardTab = 0;
        }

        // Leaving the wardrobe goes back to the page it was opened from.
        if (page == MenuPage.Wardrobe && Page != MenuPage.Wardrobe)
        {
            dressedFrom = Page;
        }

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

    /// <summary>Closes the menu.</summary>
    public void Close()
    {
        Visible = false;
        keys = false;
    }

    /// <summary>Redraws the page when what it shows has changed.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    /// <param name="status">A line about the connection and the storyteller.</param>
    public void Refresh(GameState state, PlayerState self, string status)
    {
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
        int position = scroll.ScrollVertical;
        int focus = fresh ? 0 : services.Ui.Focused(panel);
        string? held = fresh ? null : Marked().FirstOrDefault(known => known.Button.HasFocus()).Mark;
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

        foreach (Node child in purse.GetChildren())
        {
            purse.RemoveChild(child);
            child.QueueFree();
        }

        purse.AddChild(services.Ui.Price(state.World.Money));
        VBoxContainer page = services.Ui.Column(3);
        page.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(page);
        tabs.Visible = Tabbed().Contains(Page);

        revealed = state.World.Mission;
        opened = state.World.Cleared.Count > 0;

        foreach ((MenuPage tabbed, Button tab) in tabButtons)
        {
            tab.Visible = Unlocked(tabbed);
            tab.ThemeTypeVariation = tabbed == Page ? "TabSelected" : "Tab";
        }

        bool wide = Page == MenuPage.Wardrobe;
        (panel.OffsetLeft, panel.OffsetRight, panel.OffsetTop, panel.OffsetBottom) = wide ? (-232, 232, -130, 130) : (-160, 160, -132, 132);
        heading.Text = Page switch
        {
            MenuPage.Shop => villager == "merchant" ? "Traveling merchant" : villager == "caravan" ? "Caravan stall" : services.Catalog.Villager(villager)!.Name + "'s wares",
            MenuPage.Board => "Message Board",
            MenuPage.Expedition => "Trade runs",
            MenuPage.Voyage => "The Skylark",
            MenuPage.Travel => "Waystones",
            MenuPage.Bottle => "A message in a bottle",
            MenuPage.Songs => "Songs",
            MenuPage.Sign => "Signpost",
            MenuPage.Painting => "Painting",
            MenuPage.Cauldron => "Cauldron",
            MenuPage.Workshop => "Workshop",
            MenuPage.Site => services.Settlement.Plots(new SimContext(state, services.Catalog, Random.Shared)).FirstOrDefault(known => known.Id == villager)?.Name ?? "Construction",
            MenuPage.Craft => villager switch { "workbench" => "Workbench", "furnace" => "Furnace", "campfire" => "Campfire", _ => "Craft" },
            MenuPage.Pause => "Paused",
            MenuPage.Chest => state.Maps[self.Map].ObjectAt(chest)?.Item switch { "farm_stand" => "Farm stand", "harvest_golem" => "Golem", _ => "Chest" },
            MenuPage.Errand => services.Catalog.Villager(villager)!.Name + "'s errand",
            MenuPage.Post => services.Catalog.Villager(villager)!.Name + "'s post",
            _ => Page.ToString(),
        };

        // The pack and its neighbors stay open to whoever is down, but the host hears none of their buttons.
        if (self.Activity == PlayerActivity.Downed && Page is MenuPage.Pack or MenuPage.Self or MenuPage.Craft)
        {
            Note(page, "You are knocked down: nothing here can be done until you are back on your feet.", 8, services.Ui.Bad);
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
            case MenuPage.Relationships:
                Relationships(page, state, self);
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
            case MenuPage.Map:
                Map(page, state, self);
                break;
            case MenuPage.Shop:
                Shop(page, state, self);
                break;
            case MenuPage.Board:
                Board(page, state, self);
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
            case MenuPage.Expedition:
                Expeditions(page, state);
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
                Pause(page, status);
                break;
            case MenuPage.Wardrobe:
                Dressing(page, self);
                break;
        }

        services.Ui.Navigate(panel, Walking, Math.Max(0, focus));

        if (Walking && held is not null)
        {
            Marked().FirstOrDefault(known => known.Mark == held).Button?.GrabFocus();
        }

        scroll.SetDeferred(ScrollContainer.PropertyName.ScrollVertical, position);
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
        AppearanceEditor editor = new(services, self.Appearance, "Apply", () => Open(dressedFrom))
        {
            SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter,
            Dye = services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == self.Outfit) is { } dyed ? Color.FromHtml(dyed.Color).ToHtml(false) : null,
            Accepted = look =>
            {
                send(new PlayerCommand { Kind = CommandKind.Customize, Text = look.Code });
                Open(dressedFrom);
            },
        };
        page.AddChild(editor);
    }

    private string Signature(GameState state, PlayerState self, string status)
    {
        // Redrawing would take the choices away from whoever is making them, so only the page itself is watched.
        if (Page == MenuPage.Wardrobe)
        {
            return $"{Page}";
        }

        // Redrawing would take the typing away from whoever is at the keys, so only the post itself is watched.
        if (Page == MenuPage.Sign)
        {
            return $"{Page}|{state.Maps[self.Map].ObjectAt(chest)?.Item}";
        }

        WorldFacts world = state.World;
        StringBuilder now = new($"{Page}|{villager}|{picked}|{made}|{world.Money}|{world.Day}|{world.Tier}|{world.HomeTier}|{world.Projects.Count}|{world.Cleared.Count}|{world.Mission}|{self.Seen.Count}|{string.Join(',', world.Sites.Select(site => site.Key + site.Value.Gold + site.Value.Delivered.Values.Sum()))}|");
        now.AppendJoin(',', self.Inventory.Select(slot => slot is null ? "" : slot.Item + slot.Count));
        now.Append('|').AppendJoin(',', state.Villagers.Values.Select(other => $"{other.Arrived}{other.Mood}{self.Relationships.GetValueOrDefault(other.Id)?.Points}{other.HomeTier}{other.RequestGiven}{other.Neglect}{other.FedDay}{self.Lessons.GetValueOrDefault(other.Id)}"));
        now.Append('|').AppendJoin(',', world.Requests.Select(request => $"{request.Id}:{request.Progress}"));
        now.Append('|').Append($"{Page is MenuPage.Pause or MenuPage.Journal && Pad}|{world.Collection.Count}|{world.Total("hay")}|{self.Ring}|{world.Achievements.Count}|");
        now.AppendJoin(',', state.Animals.Select(animal => $"{animal.Id}:{animal.Affection}{animal.Fed}{animal.Name}{animal.Expecting}{animal.IsYoung(state.World.Day)}")).Append('|');
        now.AppendJoin(',', state.Pets.Select(pet => $"{pet.Id}:{pet.Affection}{pet.Name}")).Append('|');
        now.AppendJoin(',', world.Wares.Select(ware => ware.Item)).Append('|');
        now.AppendJoin(',', self.Practice.Select(practiced => $"{practiced.Key}{practiced.Value}"));
        now.Append('|').Append(self.Petals.Count).Append('|').AppendJoin(',', self.Perks).Append('|').Append(world.Insects.Count).Append('|').Append(world.TideFinds.Count).Append('|').Append(world.Birds.Count).Append('|').Append(world.Boons.Count);
        now.Append('|').Append(self.Hat).Append('|').Append(self.Errands.Count).Append('|').Append(state.World.Books.Count);
        now.Append('|').Append(self.Outfit).Append(world.Dyes.Count).Append(world.Commission?.Given).Append('|').Append(self.Tackle).Append('|').Append(self.Appearance.Code).Append('|').Append(world.FloorStyle).Append(world.WallStyle).Append(world.PaintStyle).Append('|').Append(self.Map == "home").Append('|').Append(world.Children.Count).Append('|').Append(world.Pages);
        now.Append('|').Append(self.Boots).Append('|').Append(world.Fish.Count).Append('|').Append(world.Records.Values.Sum(record => record.Length)).Append('|').Append(world.Order?.Id).Append(world.Order?.Given);
        now.Append('|').Append(state.Phase).Append(self.ReadyToMoveOn).Append(self.Energy < self.MaxEnergy || self.Health < self.MaxHealth);
        now.Append('|').Append(self.Health).Append('/').Append(self.Energy).Append('/').Append(self.MaxHealth).Append('/').Append(self.MaxEnergy).Append(self.Name);
        now.AppendJoin(',', state.Players.Values.Select(other => $"{other.Connected}{other.Activity is PlayerActivity.Downed}{other.ReadyToMoveOn || other.Activity == PlayerActivity.Sleeping}"));
        now.Append('|').Append(world.Expedition?.Route).Append('|').Append(world.Bottles).Append('|').Append(world.LostBy).Append(world.LostFound).Append('|').AppendJoin(',', self.Enchants.Values);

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
            now.Append('|').AppendJoin(',', self.Songs).Append('|').AppendJoin(',', self.Sung.Select(song => $"{song.Key}{song.Value}"));
        }

        if (Page == MenuPage.Cauldron)
        {
            now.Append('|').AppendJoin(',', pot).Append('|').Append(state.Maps[self.Map].ObjectAt(chest)?.Item).Append(state.Maps[self.Map].ObjectAt(chest)?.Making).Append(world.Brews.Count).Append(world.Murk.Count);
        }

        if (Page == MenuPage.Board)
        {
            now.Append('|').Append(boardTab).Append(world.Recruits.Count).Append(state.Villagers.Values.Sum(other => other.Neglect + (other.FedDay >= world.Day ? 1 : 0))).Append(world.Sites.Count).Append(world.Total("tents")).Append(world.CupDay).Append(world.CupJudged).AppendJoin(',', state.CupStandings());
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
        if (Page is MenuPage.Expedition or MenuPage.Site or MenuPage.Workshop || (Page == MenuPage.Shop && villager is "tamsin" or "rowan"))
        {
            now.Append('|').AppendJoin(',', state.Players.Values.Where(player => player.Connected).SelectMany(player => player.Inventory).Select(slot => slot is null ? "" : slot.Item + slot.Count));
        }

        // Sketches, works, rides and the airship's course all change what these pages offer.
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
        if (Page is MenuPage.Site or MenuPage.Board || (Page == MenuPage.Shop && villager == "rowan"))
        {
            now.Append('|').Append(world.Sites.Count).Append(':').Append(world.Sites.Values.Sum(site => site.Gold + site.Delivered.Values.Sum()));
            SimContext asking = new(state, services.Catalog, Random.Shared);
            now.Append('|').AppendJoin(',', services.Catalog.Recruits.Where(recruit => services.Settlement.IsEligible(asking, recruit.Villager)).Select(recruit => recruit.Villager));
        }

        if (Page == MenuPage.Journal)
        {
            // A mission can change with a total that nothing else here shows, such as the wood gathered.
            now.Append('|').Append(world.Mission).Append(world.Mission < services.Catalog.Missions.Count ? services.Settlement.Progress(new SimContext(state, services.Catalog, Random.Shared), services.Catalog.Missions[world.Mission]) : 0).AppendJoin(',', world.Recruits);
            now.Append('|').Append(world.Total("hiders_found")).Append('|').AppendJoin(',', state.Villagers.Values.Select(other => other.Partner));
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

        return Page == MenuPage.Pause ? now.Append(status).ToString() : now.ToString();
    }

    private string TabIcon(MenuPage page)
        => page switch
        {
            MenuPage.Pack => "item_chest",
            MenuPage.Self => "heart",
            MenuPage.Journal => "icon_book",
            MenuPage.Relationships => "icon_friends",
            MenuPage.Calendar => "icon_festival",
            _ => "item_treasure_map",
        };

    // The calendar and map tabs come once a neighbor has come.
    private bool Unlocked(MenuPage page)
        => page switch
        {
            MenuPage.Relationships or MenuPage.Calendar => revealed > services.Catalog.Missions.ToList().FindIndex(mission => mission.Counter == "recruited"),
            MenuPage.Map => opened,
            _ => true,
        };

    private MenuPage[] Tabbed()
        => [MenuPage.Pack, MenuPage.Self, MenuPage.Journal, MenuPage.Relationships, MenuPage.Calendar, MenuPage.Map];

    private void Map(VBoxContainer page, GameState state, PlayerState self)
    {
        PanelContainer frame = services.Ui.Inset();
        frame.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
        frame.AddChild(new MapView(state, self, services) { CustomMinimumSize = new Vector2(290, 182) });
        page.AddChild(frame);
    }

    private void Animals(VBoxContainer page, GameState state)
    {
        Note(page, "Farm animals", 8, services.Ui.Heading);

        foreach (AnimalInfo animal in services.Catalog.Animals.Values)
        {
            int kept = services.Ranch.Taken(state.Animals, services.Catalog, animal.Home);
            bool built = state.World.Projects.Contains(animal.Home);
            string room = built ? $"{kept}/{services.Ranch.Room} in the {animal.Home}" : $"needs a {animal.Home}";
            Rect2 strip = services.Art.Region("animal_" + animal.Id);
            AtlasTexture face = new() { Atlas = services.Art.Sheet, Region = new Rect2(strip.Position, new Vector2(strip.Size.X / 2, strip.Size.Y)) };
            HBoxContainer row = Entry(page, face, $"{animal.Name}, gives {services.Catalog.Items[animal.Product].Name.ToLowerInvariant()} ({room}). Treats: {Listed(animal.Treats)}", Fit(face));
            Cost(row, state, animal.Price);
            Button buy = services.Ui.Button("Buy", () => send(new PlayerCommand { Kind = CommandKind.BuyAnimal, Text = animal.Id }));
            buy.Disabled = !built || kept >= services.Ranch.Room || state.World.Money < animal.Price;
            row.AddChild(buy);
        }

        Roll(page, "Names", [.. state.Animals.Select(animal => (animal.Id, services.Art.Beast(animal, state.World.Day), animal.Name))]);
    }

    private string Listed(IReadOnlyList<string> items)
        => string.Join(", ", items.Select(item => services.Catalog.Items[item].Name.ToLowerInvariant()));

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

            foreach (Button button in (Button[])[services.Ui.Button("Call it that", () => Name(word.Text)), services.Ui.Button("Suggest", () => Name(""))])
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
        Note(page, "Wind-up friends", 8, services.Ui.Heading);

        foreach (PetInfo info in services.Catalog.Pets.Where(pet => pet.Builder == "tamsin"))
        {
            bool kept = state.Pets.Any(pet => pet.Kind == info.Kind);
            Rect2 strip = services.Art.Region("pet_" + info.Kind);
            AtlasTexture face = new() { Atlas = services.Art.Sheet, Region = new Rect2(strip.Position, new Vector2(strip.Size.X / 2, strip.Size.Y)) };
            IReadOnlyDictionary<string, int> materials = info.Materials ?? new Dictionary<string, int>();
            HBoxContainer row = Entry(page, face, $"A {info.Species}, which {info.Knack}{(kept ? " (yours already)" : "")}: {Costs(materials, info.Price)}", Fit(face));
            Button build = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.AdoptPet, Text = info.Kind }));
            build.Disabled = kept || Unaffordable(state, materials, info.Price);
            row.AddChild(build);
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
            take.Disabled = kept || state.World.Money < price;
            row.AddChild(take);
        }

        Roll(page, "Names", [.. state.Pets.Select(pet => (pet.Id, services.Art.Coat("pet_" + pet.Kind, pet.Id), pet.Name))]);
    }

    private void Collection(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, $"The collection: {state.World.Collection.Count}/{services.Catalog.Collectibles.Count} (a reward every third piece)", 8, services.Ui.Heading);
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

    }

    private Label Note(VBoxContainer page, string text, int size = 7, Color? color = null, int width = 290)
    {
        Label label = services.Ui.Text(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(width, 0);
        page.AddChild(label);
        return label;
    }

    // An effect lasts while the day's minute, which only the phase sets, is before its end.
    private string Until(float ends)
        => Enum.GetValues<DayPhase>().Cast<DayPhase?>().FirstOrDefault(phase => phase!.Value.Minute >= ends) is { } over ? $"the {over.Label.ToLowerInvariant()}" : "bed";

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
        return row;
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
        return Hinted(row, icon, text);
    }

    private string Costs(IReadOnlyDictionary<string, int> costs, int gold = 0)
        => string.Join(", ", costs.Select(cost => $"{services.Catalog.Items[cost.Key].Name} x{cost.Value}").Concat(gold > 0 ? [$"{gold}g"] : []));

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

            if (info.Energy + info.Health > 0)
            {
                int percent = self.Relish(info, state.World);
                Note(text, $"+{info.Energy * percent / 100} energy, +{info.Health * percent / 100} health", 7, services.Ui.Good, 240);
            }

            if (info.Kind == ItemKind.Ring)
            {
                Note(text, $"Worn, {Boon(info.Id)}.", 7, null, 240);
            }

            HBoxContainer row = services.Ui.Row();
            int slot = picked;

            if (info.Kind == ItemKind.Tackle)
            {
                Note(text, $"On the line, {Knack(info.Id)}.", 7, null, 240);
            }

            if (info.Kind == ItemKind.Boots)
            {
                Note(text, $"Worn, {Tread(info.Id)}.", 7, null, 240);
            }

            if (info.Kind is ItemKind.Ring or ItemKind.Hat or ItemKind.Tackle or ItemKind.Boots)
            {
                row.AddChild(services.Ui.Button(info.Kind == ItemKind.Tackle ? "Fit to rod" : "Wear", () =>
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
                eat.Disabled = self.Activity == PlayerActivity.Sleeping || !self.Wants(info);
                row.AddChild(eat);
            }

            if (info.Stacks)
            {
                row.AddChild(services.Ui.Button("Throw away", () => send(new PlayerCommand { Kind = CommandKind.Trash, Number = slot })));
            }

            text.AddChild(row);
        }

        string phase = state.Phase == DayPhase.Evening ? "bed" : $"the {state.Phase.Following?.Label.ToLowerInvariant()}";
        List<PlayerState> here = [.. state.Players.Values.Where(player => player.Connected && player.Activity != PlayerActivity.Downed)];

        // Whoever is already asleep counts as ready, as the rules have it.
        int ready = here.Count(player => player.ReadyToMoveOn || player.Activity == PlayerActivity.Sleeping);
        string waiting = ready > 0 ? $" Ready: {ready}/{here.Count}." : "";
        HBoxContainer clock = Entry(page, state.Dial, $"It is the {state.Phase.Label.ToLowerInvariant()}, and it stays so until everyone is ready for {phase}.{waiting}");
        clock.AddChild(services.Ui.Button(self.ReadyToMoveOn ? "Wait a little longer" : state.Phase == DayPhase.Evening ? "Go to bed" : "Move on", () => send(new PlayerCommand { Kind = CommandKind.MoveOn, Number = self.ReadyToMoveOn ? 0 : 1 })));

        if (self.Map == "home")
        {
            // A tent has no boards until some are laid: its first floor is the earth it stands on.
            IReadOnlyList<StyleInfo> floors = state.World.HomeTier == 0
                ? [new() { Id = "dirt", Name = "Bare earth" }, .. services.Catalog.Floors.Skip(1)]
                : services.Catalog.Floors;
            Decor(page, "floor", "Floor", "Change floor", floors, state.World.FloorStyle);
            Decor(page, "wall", "Walls", "Change walls", services.Catalog.Walls, state.World.WallStyle);
            Decor(page, "paint", "Outside paint", "Change paint", services.Catalog.Paints, state.World.PaintStyle);
        }

        // Sorting moves things about, so anything picked up is put down first.
        Button sort = services.Ui.Button("Sort pack (hotbar stays)", () =>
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
        facts.AddChild(services.Ui.Text($"Energy {self.Energy}/{self.MaxEnergy}", 7));
        Button customize = services.Ui.Button("Customize", () => Open(MenuPage.Wardrobe));
        customize.SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        facts.AddChild(customize);

        if (self.ActiveBuff(state.Minutes) is not BuffKind.None and BuffKind buff)
        {
            Entry(page, "ui_energy", $"{buff.Telling} until {Until(self.BuffUntil)}.");
        }

        if (services.Catalog.Brews.FirstOrDefault(brew => brew.Effect == self.ActiveBrew(state.Minutes)) is { } drunk)
        {
            Entry(page, "item_" + drunk.Id, $"{services.Catalog.Items[drunk.Id].Name} until {Until(self.BrewUntil)}.");
        }

        if (self.Ring is { } worn)
        {
            HBoxContainer wearing = Entry(page, "item_" + worn, $"Wearing the {services.Catalog.Items[worn].Name.ToLowerInvariant()}: {Boon(worn)}.");
            wearing.AddChild(services.Ui.Button("Take off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -1 })));
        }

        if (self.Hat is { } hat)
        {
            HBoxContainer wearing = Entry(page, "item_" + hat, $"Wearing the {services.Catalog.Items[hat].Name.ToLowerInvariant()}.");
            wearing.AddChild(services.Ui.Button("Take off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -2 })));
        }

        if (self.Tackle is { } tackle)
        {
            HBoxContainer fitted = Entry(page, "item_" + tackle, $"On your line, the {services.Catalog.Items[tackle].Name.ToLowerInvariant()}: {Knack(tackle)}.");
            fitted.AddChild(services.Ui.Button("Take off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -3 })));
        }

        if (self.Boots is { } boots)
        {
            HBoxContainer shod = Entry(page, "item_" + boots, $"On your feet, the {services.Catalog.Items[boots].Name.ToLowerInvariant()}: {Tread(boots)}.");
            shod.AddChild(services.Ui.Button("Take off", () => send(new PlayerCommand { Kind = CommandKind.Equip, Number = -4 })));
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
            outfit.AddChild(services.Ui.Button("Change outfit", () => send(new PlayerCommand { Kind = CommandKind.Outfit, Text = next ?? "" })));
        }

        Rides(page, state, self);

        if (self.Practice.Values.Any(practiced => practiced > 0))
        {
            Skills(page, self);
        }
    }

    // The home is everyone's, so what is chosen here shows to all.
    private void Decor(VBoxContainer page, string part, string label, string press, IReadOnlyList<StyleInfo> styles, int chosen)
    {
        int now = Math.Clamp(chosen, 0, styles.Count - 1);
        HBoxContainer row = Entry(page, styles[now].Id, $"{label}: {styles[now].Name.ToLowerInvariant()} ({now + 1} of {styles.Count}).");
        row.AddChild(services.Ui.Button(press, () => send(new PlayerCommand { Kind = CommandKind.Decorate, Text = part, Number = (now + 1) % styles.Count })));
    }

    private void Craft(VBoxContainer page, GameState state, PlayerState self)
    {
        List<RecipeInfo> known = [.. services.Catalog.Recipes
            .Where(recipe => (villager == "" || services.Catalog.StationOf(recipe) == villager) && recipe.Taught(state) && recipe.KnownBy(self) && recipe.Renown <= state.World.Total("supper_renown") && recipe.Ingredients.Keys.All(self.Seen.Contains))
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

        foreach (IGrouping<int, RecipeInfo> shelf in known.GroupBy(Shelf))
        {
            Note(page, shelf.Key switch { 0 => state.World.Dishes.Count == 0 ? "Kitchen" : $"Kitchen ({state.World.Dishes.Count} dishes cooked)", 1 => "Machines", 2 => "Things to set down", _ => "Gear and supplies" }, 8, services.Ui.Heading);
            GridContainer grid = new() { Columns = 13 };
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
        words.AddChild(services.Ui.Text(recipe.Count > 1 ? $"{item.Name} x{recipe.Count}" : item.Name, 8, services.Ui.Heading));
        HFlowContainer needs = new() { CustomMinimumSize = new Vector2(190, 0) };
        needs.AddThemeConstantOverride("h_separation", 8);
        needs.AddThemeConstantOverride("v_separation", 0);
        words.AddChild(needs);

        foreach ((string ingredient, int count) in recipe.Ingredients)
        {
            int carried = self.Inventory.CountOf(ingredient);
            needs.AddChild(services.Ui.Text($"{services.Catalog.Items[ingredient].Name} {carried}/{count}", 7, carried >= count ? services.Ui.Good : services.Ui.Bad));
        }

        if (item.Kind == ItemKind.Food && !state.World.Dishes.Contains(recipe.Output))
        {
            words.AddChild(services.Ui.Text("Not yet in the cookbook.", 6));
        }

        // Both are always there, so that a gamepad's place in the grid below does not shift as the pack changes.
        Button make = services.Ui.Button("Make", () => Make(recipe, 1));
        make.Disabled = !self.Inventory.Covers(recipe.Ingredients) || (item.Kind == ItemKind.Tool && self.Inventory.CarriesTool(recipe.Output)) || !self.Inventory.HasRoomAfter(recipe.Ingredients, item);
        Button handful = services.Ui.Button("x5", () => Make(recipe, 5));
        handful.Disabled = make.Disabled || !services.Catalog.Items[recipe.Output].Stacks || !self.Inventory.Covers(recipe.Ingredients.ToDictionary(cost => cost.Key, cost => cost.Value * 2));

        foreach (Button button in (Button[])[make, handful])
        {
            button.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(button);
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
        Section(leaves, page, "Mission");
        Note(page, "Mission", 8, services.Ui.Heading);

        if (world.Mission < services.Catalog.Missions.Count)
        {
            MissionInfo mission = services.Catalog.Missions[world.Mission];
            Note(page, $"{mission.Title} ({Math.Min(services.Settlement.Progress(reading, mission), mission.Target)}/{mission.Target})", 8);
            Note(page, mission.Text);
        }

        foreach (string moving in world.Recruits)
        {
            Note(page, $"- {services.Catalog.Villager(moving)!.Name} moves in tomorrow.");
        }

        if (self.Songs.Count > 0)
        {
            page.AddChild(services.Ui.Button(Pad ? "Play a song" : "Play a song (N)", () => Open(MenuPage.Songs)));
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

        if (world.Bottles > 0)
        {
            Messages(page, state);
        }

        Tavern(page, state, self);

        if (world.Hunted.Count > 0 || world.Total("arena_best") > 0 || world.Totals.Keys.Any(key => key.StartsWith("slain_", StringComparison.Ordinal)))
        {
            Ledger(page, state);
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
                Note(page, $"* {goal.Name}: {goal.Description} (done)", 7, services.Ui.Good);
            }
        }
    }

    private void Relationships(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        List<VillagerInfo> here = [.. services.Catalog.Villagers.Where(info => state.Villagers[info.Id].Arrived).OrderByDescending(info => services.Settlement.Teaches(reading, self, info.Id))];

        if (here.Count == 0)
        {
            Note(page, "Nobody has moved in yet.");
            return;
        }

        foreach (VillagerInfo info in here)
        {
            VillagerState other = state.Villagers[info.Id];
            Relationship? bond = self.Relationships.GetValueOrDefault(info.Id);
            bool teaches = services.Settlement.Teaches(reading, self, info.Id);
            PanelContainer card = services.Ui.Strip();
            page.AddChild(card);
            HBoxContainer row = services.Ui.Row(6);
            card.AddChild(row);
            PanelContainer frame = services.Ui.Well();
            frame.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            frame.AddChild(services.Ui.Picture(services.Art.Get("portrait_" + info.Id), new Vector2(36, 36)));
            row.AddChild(frame);
            VBoxContainer words = services.Ui.Column(2);
            words.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            words.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(words);

            HBoxContainer title = services.Ui.Row(4);
            words.AddChild(title);
            title.AddChild(services.Ui.Text(info.Name, 8, services.Ui.Heading));
            title.AddChild(services.Ui.Text(info.Role, 6));

            if (teaches)
            {
                title.AddChild(services.Ui.Picture(services.Art.Get("exclaim"), new Vector2(4, 8)));
            }

            words.AddChild(services.Ui.Hearts(bond?.Hearts ?? 0));
            string love = bond?.Status switch { RelationshipStatus.Dating => "Courting you", RelationshipStatus.Married => "Married to you", _ => other.Partner is null ? "" : "Spoken for" };
            string told = bond?.Heard > 0 ? $"Secrets {bond.Heard}/{services.Catalog.Scenes.Count(scene => scene.Villager == info.Id)}" : "";
            string today = string.Join(", ", new[] { bond?.TalkedToday == true ? "talked" : "", bond?.GiftedToday == true ? "gift given" : "" }.Where(part => part.Length > 0));
            string facts = string.Join(". ", new[] { love, $"Feeling {other.Mood}", told, today.Length > 0 ? today[..1].ToUpperInvariant() + today[1..] : "" }.Where(part => part.Length > 0)) + ".";
            Note(words, facts, 6, null, 200);

            if (bond is { Hearts: > 0 })
            {
                Note(words, $"Loves {string.Join(", ", info.Loved.Select(item => services.Catalog.Items[item].Name))}.", 6, null, 200);
            }

            if (teaches)
            {
                List<string> shows = [.. services.Settlement.Lessons(reading, self, info.Id).Select(recipe => services.Catalog.Items[recipe.Output].Name.ToLowerInvariant())];
                shows.AddRange(services.Catalog.Songs.Where(song => song.Teacher == info.Id && (bond?.Hearts ?? 0) >= song.Hearts && !self.Songs.Contains(song.Id)).Select(song => "the " + song.Name.ToLowerInvariant()));
                Note(words, $"Can teach: {string.Join(", ", shows)}.", 6, new Color(0.7f, 0.38f, 0), 200);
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

        Note(page, "Hide and seek", 8, services.Ui.Heading);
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

        Button light = services.Ui.Button("Light the fire", () =>
        {
            send(new PlayerCommand { Kind = CommandKind.Brew, X = chest.X, Y = chest.Y, Text = string.Join(',', pot) });
            Close();
        });
        light.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        // At the far end, in line with the buttons below, where a step up from them finds it.
        light.SizeFlagsHorizontal = SizeFlags.Expand | SizeFlags.ShrinkEnd;
        light.Disabled = pot.Count < 2 || pot.All(item => services.Catalog.Items[item].Kind == ItemKind.Gem);
        over.AddChild(light);

        if (state.World.Brews.Count > 0)
        {
            Note(page, "Brews you know", 8, services.Ui.Heading);
        }

        foreach (BrewInfo brew in services.Catalog.Brews.Where(brew => state.World.Brews.Contains(brew.Id)))
        {
            HBoxContainer row = Entry(page, "item_" + brew.Id, $"{services.Catalog.Items[brew.Id].Name}: {Parts(brew)}");
            Button fill = services.Ui.Button("Fill", () =>
            {
                pot.Clear();
                pot.AddRange(brew.Ingredients);
            });
            fill.Disabled = brew.Ingredients.Any(item => self.Inventory.CountOf(item) == 0);
            row.AddChild(fill);
        }

        Note(page, "From your pack", 8, services.Ui.Heading);
        List<string> usable = [.. self.Inventory.OfType<ItemStack>().Select(stack => stack.Item).Distinct().Where(item => !pot.Contains(item) && services.Alchemy.Refusal(services.Catalog, item) is null)];

        if (usable.Count == 0)
        {
            Note(page, pot.Count == 0 ? "Nothing you carry will go in." : "Nothing else you carry will go in.");
        }

        foreach (string item in usable)
        {
            HBoxContainer row = Entry(page, "item_" + item, $"{services.Catalog.Items[item].Name} ({self.Inventory.CountOf(item)})");
            Button add = services.Ui.Button("Add", () => pot.Add(item));
            add.Disabled = pot.Count >= 3;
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

        Note(page, $"Brew book {services.Catalog.Brews.Count(brew => state.World.Brews.Contains(brew.Id))}/{services.Catalog.Brews.Count}", 8, services.Ui.Heading);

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
                : $"({brew.Hearts} hearts with {services.Catalog.Villager(brew.Teacher)!.Name} would tell you more.)";
            Entry(page, "item_murky_draught", $"???: {brew.Riddle} {clue}");
        }
    }

    private void DyeBook(VBoxContainer page, GameState state)
    {
        if (!state.Villagers["teasel"].Arrived && state.World.Dyes.Count == 0)
        {
            return;
        }

        Note(page, $"Dye book {state.World.Dyes.Count}/{services.Catalog.Dyes.Count}", 8, services.Ui.Heading);

        foreach (DyeInfo dye in services.Catalog.Dyes)
        {
            if (state.World.Dyes.Contains(dye.Id))
            {
                Entry(page, "item_" + dye.Item, $"{dye.Name}: from {string.Join(", ", dye.Sources.Select(source => $"{services.Catalog.Items[source.Key].Name.ToLowerInvariant()} x{source.Value}"))}.");
                continue;
            }

            Entry(page, "item_linen_bolt", $"???: {dye.Hint}");
        }

        if (state.World.Commission is { } order && services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == order.Dye) is { } wanted)
        {
            Entry(page, "item_" + wanted.Item, $"The sewing circle wants {order.Count} {wanted.Name.ToLowerInvariant()} dye ({order.Given}/{order.Count}). Bring it to Teasel in a talk.");
        }
    }

    // The flowers pressed, shown once somebody can teach the press or anything has been pressed.
    private void FlowerBook(VBoxContainer page, GameState state)
    {
        if (!state.Villagers["elowen"].Arrived && state.World.Pressed.Count == 0)
        {
            return;
        }

        Note(page, $"Flower book {state.World.Pressed.Count}/{services.Catalog.Blooms.Count}", 8, services.Ui.Heading);

        foreach (BloomInfo bloom in services.Catalog.Blooms.Values)
        {
            bool pressed = state.World.Pressed.Contains(bloom.Id);
            string when = bloom.Season is { } season ? season.ToString().ToLowerInvariant() : "no one season";
            Entry(page, pressed ? "item_" + bloom.Id : "item_pressed_flower", $"{(pressed ? services.Catalog.Items[bloom.Id].Name : "???")}: {when}");
        }
    }

    private void Songbook(VBoxContainer page, GameState state, PlayerState self)
    {

        foreach (SongInfo song in services.Catalog.Songs)
        {
            if (!self.Songs.Contains(song.Id))
            {
                Entry(page, "item_song", $"???: {song.Hearts} {(song.Hearts == 1 ? "heart" : "hearts")} with {services.Catalog.Villager(song.Teacher)!.Name}");
                continue;
            }

            HBoxContainer row = Entry(page, "item_song", $"{song.Name}: {song.Effect}");
            bool played = self.Sung.GetValueOrDefault(song.Id) == state.World.Day;
            Button play = services.Ui.Button(played ? "Played" : "Play", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.PlaySong, Text = song.Id });
                Close();
            });
            play.Disabled = played;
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

    private void Skills(VBoxContainer page, PlayerState self)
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


        foreach (SkillKind skill in Enum.GetValues<SkillKind>())
        {
            foreach (IGrouping<int, PerkInfo> pair in services.Catalog.Perks.Where(perk => perk.Skill == skill && self.Level(skill) >= perk.Level).GroupBy(perk => perk.Level))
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
        }
    }

    // Ten rungs, set apart at five where the first perk is chosen; the next one fills as practice mounts.
    private HBoxContainer Rungs(int level, float toward)
    {
        HBoxContainer rungs = services.Ui.Row(1);
        rungs.SizeFlagsVertical = SizeFlags.ShrinkCenter;

        for (int rung = 0; rung < 10; rung++)
        {
            ColorRect frame = new() { Color = new Color(0.42f, 0.2f, 0.08f), CustomMinimumSize = new Vector2(8, 8) };
            float filled = rung < level ? 1 : rung == level ? toward : 0;
            frame.AddChild(new ColorRect { Color = new Color(0.86f, 0.68f, 0.45f), Position = new Vector2(1, 1), Size = new Vector2(6, 6) });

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

        Entry(page, "item_" + errand.Hat, $"For it: the {services.Catalog.Items[errand.Hat].Name.ToLowerInvariant()}, {errand.Reward}g and their friendship.");
        Button hand = services.Ui.Button("Hand it over", () => send(new PlayerCommand { Kind = CommandKind.Errand, Text = villager }));
        hand.Disabled = !self.Inventory.Covers(errand.Needs);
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
            : "lost " + (state.Maps.TryGetValue(state.World.LostMap, out MapState? lostOn) ? lostOn.Whereabouts(lostOn.AreaAt(lostOn.CellAt(state.World.LostCell))) : "somewhere");
        Note(page, "Lost property", 8, services.Ui.Heading);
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

    private void Founders(VBoxContainer page, GameState state)
    {
        Note(page, $"Founders' journal {state.World.Pages}/{services.Catalog.Pages.Count}", 8, services.Ui.Heading);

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
        Note(page, $"Tavern supper: {rank.Name}", 8, services.Ui.Heading);
        Note(page, $"Renown {renown}{(next is null ? ", the best there is" : $", {next.Name} at {next.Renown}")}. Tips up to {rank.TipJar}g a night.");

        if (supper.MenuDay == state.World.Day && supper.Menu.Count > 0)
        {
            Note(page, "This evening's bill of fare:");

            foreach (string dish in supper.Menu)
            {
                RecipeInfo? recipe = services.Catalog.Recipes.FirstOrDefault(known => known.Output == dish);
                string makings = recipe is null ? "" : $" ({Costs(recipe.Ingredients)})";
                Entry(page, "item_" + dish, $"{services.Catalog.Items[dish].Name}{makings}, you carry {self.Inventory.CountOf(dish)}");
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

        Note(page, $"Wardens' tallies {state.World.Hunted.Count}/{services.Catalog.Hunts.Count}", 8, services.Ui.Heading);

        foreach (HuntInfo hunt in services.Catalog.Hunts)
        {
            bool done = state.World.Hunted.Contains(hunt.Enemy);
            string progress = done ? "done" : $"{Math.Min(state.World.Total("slain_" + hunt.Enemy), hunt.Goal)}/{hunt.Goal}";
            Note(page, $"{(done ? "*" : "-")} {services.Catalog.Enemies[hunt.Enemy].Name}: {progress}, {services.Catalog.Items[hunt.Gift].Name.ToLowerInvariant()}", 7, done ? services.Ui.Good : null);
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
        Note(page, $"Tide pools {state.World.TideFinds.Count}/{services.Catalog.Tidelings.Count}", 8, services.Ui.Heading);

        foreach (TideInfo creature in services.Catalog.Tidelings)
        {
            bool seen = state.World.TideFinds.Contains(creature.Id);
            string when = creature.Seasons.Count == 4 ? "All year" : string.Join("/", creature.Seasons);
            Entry(page, seen ? "tidepool_" + creature.Id : "item_shell", seen ? $"{creature.Name}: {when}" : $"???: {when}{(creature.Weight < 3 ? ", and seldom" : "")}");
        }

        Note(page, $"Birds {state.World.Birds.Count}/{services.Catalog.Birds.Count}", 8, services.Ui.Heading);

        foreach (BirdInfo bird in services.Catalog.Birds)
        {
            bool seen = state.World.Birds.Contains(bird.Id);
            string where = string.Join(", ", bird.Maps.Select(place => place switch { "settlement" => "farm", "isle" => "Gull Isle", "frostpeak" => "Frostpeak", "headland" => "Gannet Head", "seacave" => "the sea cave", "hollow" => "the Steaming Hollow", "skyholm" => "Skyholm", _ => place }));
            string eats = string.Join(", ", bird.Diet.Select(food => services.Catalog.Items[food].Name.ToLowerInvariant()));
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
            Entry(page, made ? "item_flower_basket" : "item_posy_jar", made
                ? $"{arrangement.Name}: {arrangement.Hint}"
                : $"???: {arrangement.Hint} ({arrangement.Reward}g)");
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

        Note(page, $"Slime record {state.World.SlimeColours.Count}/{services.Catalog.Slimes.Count}", 8, services.Ui.Heading);

        if (built)
        {
            Note(page, $"{state.Slimes.Count}/{services.Hutch.Room} in the hutch, {state.World.Total("slime_feed")} fiber in the trough.");
        }

        foreach (SlimeInfo slime in services.Catalog.Slimes)
        {
            bool raised = state.World.SlimeColours.Contains(slime.Id);
            int kept = state.Slimes.Count(other => other.Colour == slime.Id);
            string product = services.Catalog.Items[slime.Product].Name.ToLowerInvariant();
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
        Note(page, $"Cross-bred flowers {state.World.Hybrids.Count}/{hybrids.Count}", 8, services.Ui.Heading);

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
            Entry(page, caught ? "item_" + fish.Id : "item_rod", $"{(caught ? services.Catalog.Items[fish.Id].Name : "???")}{(fish.Legendary ? " (a great fish)" : "")}: {where}; {when}{best}");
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
                Entry(page, "item_" + item, $"{services.Catalog.Items[item].Name} {given}/{needed}{(self.Inventory.CountOf(item) > 0 ? $" (you carry {self.Inventory.CountOf(item)})" : "")}");
            }

            Button offer = services.Ui.Button("Offer what you carry", () => send(new PlayerCommand { Kind = CommandKind.Offer, Text = offering.Id }));
            offer.Disabled = !carried;
            page.AddChild(offer);
        }
    }

    private string Boon(string ring)
        => ring switch
        {
            "ruby_ring" => "your weapons hit harder",
            "topaz_ring" => "monsters hurt you less",
            "amethyst_ring" => "things on the ground come to you from further off",
            "emerald_ring" => "you walk faster",
            "scarab_ring" => "the barrow's traps cannot hurt you",
            "pearl_ring" => "you swim almost as fast as you walk under the sea",
            "fire_opal_ring" => "quenching lava costs no extra energy",
            "star_ring" => "you are rested a little as the evening begins",
            _ => "you are luckier at harvest, forage, ore and cooking",
        };

    private string Tread(string boots)
        => boots switch
        {
            "springheel_boots" or "gel_boots" => "you walk faster and are hurt a little less",
            "linen_boots" => "you walk faster and are hurt a fifth less",
            "ember_boots" => "monsters and bombs hurt you a quarter less",
            "wyrmscale_boots" => "monsters and bombs hurt you a third less and you walk faster",
            "flippers" => "you swim faster and are hurt a little less",
            "salamander_boots" => "monsters and bombs hurt you nearly a third less and you walk faster",
            "fur_boots" => "monsters and bombs hurt you nearly a third less and you walk a little faster",
            "piston_boots" => "monsters and bombs hurt you a quarter less and you walk much faster",
            "sea_boots" => "monsters and bombs hurt you a fifth less and you walk faster",
            _ => "monsters and bombs hurt you a little less",
        };

    private string Knack(string tackle)
        => tackle switch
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
            Label label = services.Ui.Text(number.ToString(), 7, day < world.Day ? new Color(0.55f, 0.4f, 0.28f) : null);
            label.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            inside.AddChild(label);

            foreach ((string icon, _) in events.Take(2))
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
        words.AddChild(services.Ui.Text(plot.Name, 9, services.Ui.Heading));
        Label description = services.Ui.Text(plot.Description, 7);
        description.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        words.AddChild(description);
        words.AddChild(Meter(done, total, services.Ui.Good, 7));
        words.AddChild(services.Ui.Text($"{(int)(done * 100 / Math.Max(1, total))}%", 6));

        GridContainer cards = new() { Columns = 3 };
        cards.AddThemeConstantOverride("h_separation", 3);
        cards.AddThemeConstantOverride("v_separation", 3);
        page.AddChild(cards);

        foreach ((string item, int needed) in plot.Materials)
        {
            ItemInfo info = services.Catalog.Items[item];
            Card(cards, plot.Id, item, info.Name, services.Art.Get("item_" + item), plot.Delivered.GetValueOrDefault(item), needed, self.Inventory.CountOf(item), "Pack", [1, 10], services.Catalog.Describe(item));
        }

        if (plot.Gold > 0)
        {
            Card(cards, plot.Id, "gold", "Gold", services.Art.Get("ui_coin"), plot.Paid, plot.Gold, state.World.Money, "Purse", [10, 100], "");
        }
    }

    // One thing a construction wants: its picture, how much is in and of how much, and buttons to drop in some or all of what is carried.
    private void Card(GridContainer cards, string plot, string item, string name, Texture2D icon, int have, int needed, int carried, string carrying, int[] steps, string tip)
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
        socket.AddChild(services.Ui.Picture(icon, item == "gold" ? new Vector2(24, 24) : new Vector2(32, 32)));
        column.AddChild(socket);

        Label label = services.Ui.Text(name, 6);
        label.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(label);
        Label figure = services.Ui.Text($"{Math.Min(have, needed)}/{needed}", 8, full ? services.Ui.Good : null);
        figure.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(figure);
        column.AddChild(Meter(Math.Min(have, needed), needed, item == "gold" ? services.Ui.Gold : services.Ui.Good, 4));
        Label pack = services.Ui.Text($"{carrying} {carried:N0}", 6);
        pack.HorizontalAlignment = HorizontalAlignment.Center;
        column.AddChild(pack);

        HBoxContainer drops = services.Ui.Row(2);
        drops.Alignment = BoxContainer.AlignmentMode.Center;
        column.AddChild(drops);

        foreach (int step in steps.Append(0))
        {
            Button drop = services.Ui.Button(step == 0 ? "All" : step.ToString(), () => send(new PlayerCommand { Kind = CommandKind.Deposit, Text = plot, Target = item, Number = step }));
            drop.Disabled = full || carried == 0;
            drops.AddChild(drop);
        }
    }

    private ProgressBar Meter(double value, double most, Color fill, int height)
    {
        ProgressBar bar = new() { ShowPercentage = false, MinValue = 0, MaxValue = Math.Max(1, most), Value = value, CustomMinimumSize = new Vector2(0, height), SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        bar.AddThemeStyleboxOverride("background", new StyleBoxFlat { BgColor = new Color(0.25f, 0.14f, 0.07f, 0.85f), BorderColor = new Color(0.12f, 0.06f, 0.03f), BorderWidthTop = 1, BorderWidthBottom = 1, BorderWidthLeft = 1, BorderWidthRight = 1 });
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
            : plot.Id.StartsWith("tent_", StringComparison.Ordinal) ? "item_wood"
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
            HBoxContainer row = Entry(page, services.Art.Get(PlotPicture(state, plot)), $"{plot.Name}: {plot.Description}\nNeeds: {Costs(plot.Remaining, plot.RemainingGold)}", 36);
            Button start = services.Ui.Button("Build", () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Plan, Text = plot.Id });
                Close();
            });
            start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(start);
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

    private bool Unaffordable(GameState state, IReadOnlyDictionary<string, int> materials, int gold)
        => state.World.Money < gold || materials.Any(need => state.Players.Values.Where(player => player.Connected).Sum(player => player.Inventory.CountOf(need.Key)) < need.Value);

    // The machines of the old makers that a villager can build anew, each with what stands in the way of it.
    private void GreatWorks(VBoxContainer page, GameState state, PlayerState self)
    {
        Note(page, "Great works", 8, services.Ui.Heading);
        Note(page, $"Old machines sketched in the Undervault: {state.World.Studies.Count} of {services.Catalog.Studies.Count}.");

        foreach (WorkInfo work in services.Catalog.Works)
        {
            bool built = state.World.Works.Contains(work.Id);
            string? refusal = work.Refusal(state, services.Catalog);
            string terms = built ? "" : $"\n{Costs(work.Materials, work.Gold)}; {services.Catalog.Villager(work.Villager)!.Name}, {work.Days} {(work.Days == 1 ? "night" : "nights")}";
            HBoxContainer row = Entry(page, services.Art.Get(work.Sprite), $"{work.Name}: {work.Boon}{terms}{(refusal is null ? "" : "\n" + refusal)}", 36);

            if (refusal is null)
            {
                Button start = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Commission, Text = work.Id }));
                start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                start.Disabled = Unaffordable(state, work.Materials, work.Gold);
                row.AddChild(start);
            }
        }

        Commissions(page, state);
    }

    // The steam vehicles not yet built, each built once its great work stands.
    private void Commissions(VBoxContainer page, GameState state)
    {
        Note(page, "Steam vehicles", 8, services.Ui.Heading);

        foreach (VehicleInfo vehicle in services.Catalog.Vehicles.Where(known => !state.World.Vehicles.Contains(known.Id)))
        {
            string? refusal = vehicle.Refusal(state, services.Catalog);
            string terms = $"\n{Costs(vehicle.Materials, vehicle.Gold)}; {services.Catalog.Villager(vehicle.Villager)!.Name}, {vehicle.Days} {(vehicle.Days == 1 ? "night" : "nights")}";
            HBoxContainer row = Entry(page, services.Art.Get(vehicle.Icon), $"{vehicle.Name}: {vehicle.Boon}{terms}{(refusal is null ? "" : "\n" + refusal)}", 36);

            if (refusal is null)
            {
                Button start = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Commission, Text = vehicle.Id }));
                start.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                start.Disabled = Unaffordable(state, vehicle.Materials, vehicle.Gold);
                row.AddChild(start);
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
            choose.Disabled = self.PaintOf(ride) == paint.Key || (locked && self.Inventory.CountOf(services.Catalog.Dyes.First(dye => dye.Id == paint.Dye).Item) == 0);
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
            Button open = services.Ui.Button("Open the supper service", () =>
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
            _ => services.Catalog.Villager(villager)!.Stock.Where(offer => offer.Tier <= state.World.Tier),
        };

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
            buy.Disabled = state.World.Money < offer.Price || (info.Kind == ItemKind.Tool && self.Inventory.CarriesTool(offer.Item)) || !self.Inventory.HasRoom(info);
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
                        Note(page, "Tool upgrades (5 bars each)", 8, services.Ui.Heading);
                        headed = true;
                    }

                    int index = slot;
                    HBoxContainer row = Entry(page, "item_" + upgrade.Result, $"{services.Catalog.Items[upgrade.Result].Name}: {services.Catalog.Items[upgrade.Bar].Name} x5, {upgrade.Gold}g");
                    Button better = services.Ui.Button("Upgrade", () => send(new PlayerCommand { Kind = CommandKind.Upgrade, Number = index }));
                    better.Disabled = state.World.Money < upgrade.Gold || self.Inventory.CountOf(upgrade.Bar) < 5;
                    row.AddChild(better);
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

        Note(page, "Sell from your pack", 8, services.Ui.Heading);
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
        Note(page, "Gem settings", 8, services.Ui.Heading);

        foreach (EnchantInfo setting in services.Catalog.Enchants)
        {
            string tool = setting.Tool.Replace('_', ' ');
            HBoxContainer row = Entry(page, "item_" + setting.Gem, $"{setting.Name} ({tool}): {setting.Description} {services.Catalog.Items[setting.Gem].Name} x{setting.Count}, {setting.Gold}g");
            Button set = services.Ui.Button(self.Enchanted(setting.Id) ? "In place" : "Set", () => send(new PlayerCommand { Kind = CommandKind.Enchant, Text = setting.Id }));
            set.Disabled = self.Enchanted(setting.Id) || state.World.Money < setting.Gold || self.Inventory.CountOf(setting.Gem) < setting.Count;
            row.AddChild(set);
        }
    }

    private void Order(GridContainer notes, GameState state, PlayerState self)
    {
        if (state.World.Order is not { } order || services.Catalog.Orders.FirstOrDefault(known => known.Id == order.Id) is not { } info)
        {
            return;
        }

        VillagerInfo asker = services.Catalog.Villager(info.Villager)!;
        notes.AddChild(services.Ui.Pinned(0, out VBoxContainer body));
        body.AddChild(Written($"Settlement order: {info.Title}", 8, services.Ui.Heading));
        body.AddChild(Written($"{asker.Name}: \"{info.Text}\""));
        HBoxContainer wanted = services.Ui.Row(4);
        body.AddChild(wanted);
        wanted.AddChild(services.Ui.Picture(services.Art.Get("item_" + info.Item), new Vector2(14, 14)));
        Label progress = Written($"{services.Catalog.Items[info.Item].Name} {order.Given}/{info.Count} for {info.Reward}g and a prize.");
        progress.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        wanted.AddChild(progress);
        Button bring = services.Ui.Button("Bring", () => send(new PlayerCommand { Kind = CommandKind.GiveOrder }));
        bring.Disabled = self.Inventory.CountOf(info.Item) == 0;
        body.AddChild(bring);
    }

    private Label Written(string text, int size = 7, Color? color = null)
    {
        Label label = services.Ui.Text(text, size, color);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(100, 0);
        return label;
    }

    private void Cup(GridContainer notes, GameState state, PlayerState self)
    {
        WorldFacts world = state.World;

        if (world.CupDay == 0)
        {
            return;
        }

        bool today = world.CupDay == world.Day;
        string when = !today ? world.Date(world.CupDay) : world.CupJudged ? "judged" : "judged when the day ends";
        notes.AddChild(services.Ui.Pinned(1, out VBoxContainer body));
        body.AddChild(Written($"Anglers' Cup, {when}", 8, services.Ui.Heading));
        IReadOnlyList<(string Id, bool Villager, int Points)> standings = state.CupStandings();

        for (int place = 0; place < standings.Count; place++)
        {
            (string id, bool villager, int points) = standings[place];
            string name = villager ? services.Catalog.Villager(id)!.Name : state.Players.GetValueOrDefault(id)?.Name ?? id;
            body.AddChild(Written($"{place + 1}. {name}  {points}", 7, !villager && id == self.Id ? services.Ui.Good : null));
        }
    }

    private void Messages(VBoxContainer page, GameState state)
    {
        Note(page, $"Messages in bottles {state.World.Bottles}/{services.Catalog.Bottles.Count}", 8, services.Ui.Heading);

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

    private void Board(VBoxContainer page, GameState state, PlayerState self)
    {
        HBoxContainer leaves = services.Ui.Row(2);
        page.AddChild(leaves);

        foreach ((string name, int index) in (ReadOnlySpan<(string, int)>)[("Neighbors", 0), ("Requests", 1)])
        {
            Button leaf = services.Ui.Button(name, () => boardTab = index);
            leaf.ThemeTypeVariation = boardTab == index ? "TabSelected" : "Tab";
            leaf.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            leaves.AddChild(leaf);
        }

        if (boardTab == 0)
        {
            Recruiting(page, state, self);
        }
        else
        {
            Requests(page, state, self);
        }
    }

    private void Recruiting(VBoxContainer page, GameState state, PlayerState self)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        int listed = services.Settlement.BoardTier(reading);
        List<RecruitInfo> waiting = [.. services.Catalog.Recruits.Where(recruit => recruit.Tier <= listed && !state.Villagers[recruit.Villager].Arrived)];

        if (waiting.Count > 0)
        {
            Note(page, "Looking for a home", 8, services.Ui.Heading);
            PanelContainer cork = services.Ui.Corkboard();
            cork.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            page.AddChild(cork);
            GridContainer notes = new() { Columns = 2 };
            notes.AddThemeConstantOverride("h_separation", 6);
            notes.AddThemeConstantOverride("v_separation", 6);
            cork.AddChild(notes);

            foreach (RecruitInfo recruit in waiting.OrderByDescending(known => services.Settlement.IsEligible(reading, known.Villager)).ThenBy(known => known.Tier))
            {
                VillagerInfo info = services.Catalog.Villager(recruit.Villager)!;
                notes.AddChild(services.Ui.Pinned(recruit.Villager.Length, out VBoxContainer body));

                if (!services.Settlement.IsEligible(reading, recruit.Villager))
                {
                    body.Modulate = new Color(1, 1, 1, 0.7f);
                    HBoxContainer unknown = services.Ui.Row(4);
                    body.AddChild(unknown);
                    unknown.AddChild(services.Ui.Picture(services.Art.Get("quest_board"), new Vector2(22, 22)));
                    Label who = services.Ui.Text("Someone", 8, services.Ui.Heading);
                    who.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                    unknown.AddChild(who);
                    body.AddChild(Written(info.ArrivalHint));
                    continue;
                }

                bool tent = state.MapOf("settlement")!.Buildings.Any(building => building.Id == "house_" + recruit.Villager);
                string? refusal = services.Settlement.Refusal(reading, self, recruit.Villager);
                bool coming = state.World.Recruits.Contains(recruit.Villager);
                PlotInfo? plot = services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == "tent_" + recruit.Villager);
                string tentWords = tent ? "Tent: up." : plot is null ? $"Tent: {Costs(recruit.Tent, recruit.TentGold)}." : $"Tent {(plot.Started ? "still needs" : "needs")}: {Costs(plot.Remaining, plot.RemainingGold)}.{(plot.Stocked ? $" Brought: {Costs(plot.Delivered, plot.Paid)}." : "")}";
                string wants = coming ? "Moving in tomorrow." : $"{tentWords} Supplies: {Costs(recruit.Supplies)}.";
                HBoxContainer head = services.Ui.Row(4);
                body.AddChild(head);
                head.AddChild(services.Ui.Picture(services.Art.Get("portrait_" + recruit.Villager), new Vector2(22, 22)));
                VBoxContainer name = services.Ui.Column(0);
                name.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                head.AddChild(name);
                name.AddChild(services.Ui.Text(info.Name, 8, services.Ui.Heading));
                name.AddChild(services.Ui.Text(info.Role, 6));
                body.AddChild(Written(info.Offers));
                body.AddChild(Written(wants, 6));
                Button join = tent || coming
                    ? services.Ui.Button("Recruit", () => send(new PlayerCommand { Kind = CommandKind.Recruit, Text = recruit.Villager }))
                    : services.Ui.Button("Build tent", () => send(new PlayerCommand { Kind = CommandKind.Begin, Text = "tent_" + recruit.Villager }));
                join.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                join.Disabled = tent || coming
                    ? refusal is not null
                    : plot is null || plot.Started;
                body.AddChild(join);
            }
        }

        List<VillagerInfo> here = [.. services.Catalog.Villagers.Where(info => state.Villagers[info.Id].Arrived)];

        if (here.Count == 0)
        {
            return;
        }

        Note(page, "Your neighbors", 8, services.Ui.Heading);

        foreach (VillagerInfo info in here)
        {
            VillagerState neighbor = state.Villagers[info.Id];
            int worth = services.Settlement.Meal(reading, info.Id);
            string home = neighbor.HomeTier == 0 ? "tent" : services.Catalog.Upgrades[neighbor.HomeTier - 1].Name.ToLowerInvariant();
            string mood = neighbor.Unhappy ? "Unhappy, and not helping out." : neighbor.Neglect > 0 ? $"Hungry, {neighbor.Neglect} {(neighbor.Neglect == 1 ? "day" : "days")} without a meal." : neighbor.FedDay >= state.World.Day ? "Fed today." : "Wants a meal today.";
            PanelContainer card = services.Ui.Strip();
            page.AddChild(card);
            VBoxContainer column = services.Ui.Column(3);
            card.AddChild(column);
            HBoxContainer row = services.Ui.Row(5);
            column.AddChild(row);
            row.AddChild(services.Ui.Picture(services.Art.Get("portrait_" + info.Id), new Vector2(32, 32)));
            Label account = services.Ui.Text($"{info.Name} the {info.Role}, in a {home}. {mood}\nWants a meal worth {worth}g or more.{(services.Settlement.Craving(reading, info.Id) is { } craving ? $" Craving {services.Catalog.Items[craving].Name.ToLowerInvariant()} today." : "")}", 7);
            account.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            account.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            account.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(account);

            if (services.Settlement.Teaches(reading, self, info.Id))
            {
                Control mark = services.Ui.Picture(services.Art.Get("exclaim"), new Vector2(4, 8));
                mark.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                row.AddChild(mark);
            }

            Button feed = services.Ui.Button("Feed", () => send(new PlayerCommand { Kind = CommandKind.Feed, Text = info.Id }));
            feed.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            feed.Disabled = (neighbor.FedDay >= state.World.Day && neighbor.Neglect == 0) || !self.Inventory.Any(slot => slot is not null && services.Catalog.Items[slot.Item] is { IsEdible: true, Kind: not ItemKind.Brew } food && food.Price >= worth);
            row.AddChild(feed);

            if (services.Settlement.RequestOf(reading, info.Id) is { } request && neighbor.RequestGiven < request.Count)
            {
                ItemInfo asked = services.Catalog.Items[request.Item];
                int carried = self.Inventory.CountOf(request.Item);
                HBoxContainer ask = services.Ui.Row(5);
                column.AddChild(ask);
                PanelContainer socket = services.Ui.Well();
                socket.AddChild(services.Ui.Picture(services.Art.Get("item_" + request.Item), new Vector2(16, 16)));
                socket.TooltipText = services.Catalog.Describe(request.Item);
                ask.AddChild(socket);
                VBoxContainer figures = services.Ui.Column(1);
                figures.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                figures.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                ask.AddChild(figures);
                figures.AddChild(services.Ui.Text($"Request: {asked.Name} {neighbor.RequestGiven}/{request.Count}", 7, services.Ui.Heading));
                figures.AddChild(Meter(neighbor.RequestGiven, request.Count, services.Ui.Good, 4));
                Button give = services.Ui.Button("Deliver", () => send(new PlayerCommand { Kind = CommandKind.Provide, Text = info.Id }));
                give.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                give.Disabled = carried == 0;
                ask.AddChild(give);
            }
            else if (services.Settlement.Plots(reading).FirstOrDefault(known => known.Id == "upgrade_" + info.Id) is { } upgrade)
            {
                HBoxContainer build = services.Ui.Row(5);
                column.AddChild(build);
                build.AddChild(services.Ui.Picture(services.Art.Get(PlotPicture(state, upgrade)), new Vector2(32, 32)));
                Label needs = services.Ui.Text($"{upgrade.Name}: {(upgrade.Started ? "still needs" : "needs")} {Costs(upgrade.Remaining, upgrade.RemainingGold)}", 7);
                needs.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                needs.SizeFlagsHorizontal = SizeFlags.ExpandFill;
                needs.SizeFlagsVertical = SizeFlags.ShrinkCenter;
                build.AddChild(needs);
                build.AddChild(RaiseButton(upgrade));
            }
        }
    }

    private Button RaiseButton(PlotInfo upgrade)
    {
        Button raise = services.Ui.Button("Build", () => send(new PlayerCommand { Kind = CommandKind.Begin, Text = upgrade.Id }));
        raise.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        raise.Disabled = upgrade.Started;
        return raise;
    }

    private void Requests(VBoxContainer page, GameState state, PlayerState self)
    {
        PanelContainer cork = services.Ui.Corkboard();
        cork.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        cork.CustomMinimumSize = new Vector2(0, 176);
        page.AddChild(cork);
        GridContainer notes = new() { Columns = 2 };
        notes.AddThemeConstantOverride("h_separation", 6);
        notes.AddThemeConstantOverride("v_separation", 6);
        cork.AddChild(notes);
        Cup(notes, state, self);
        Order(notes, state, self);

        if (state.World.Requests.Count == 0)
        {
            // A lone note hangs in the middle of the board rather than in its corner.
            if (notes.GetChildCount() == 0)
            {
                notes.SizeFlagsHorizontal = notes.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            }

            notes.AddChild(services.Ui.Pinned(2, out VBoxContainer empty));
            empty.AddChild(Written(state.World.Order is null ? "Nothing pinned up today." : "No other requests today.", 8));
        }

        foreach (RequestState request in state.World.Requests)
        {
            VillagerInfo info = services.Catalog.Villager(request.Villager)!;
            bool bounty = request.Enemy is not null;
            string wanted = request.Enemy is { } enemy
                ? $"Bounty on {services.Catalog.Enemies[enemy].Name} ({request.Progress}/{request.Count})"
                : $"{services.Catalog.Items[request.Item].Name} x{request.Count}";
            bool ready = bounty ? request.Progress >= request.Count : self.Inventory.CountOf(request.Item) >= request.Count;
            notes.AddChild(services.Ui.Pinned(request.Id, out VBoxContainer body));
            HBoxContainer who = services.Ui.Row(4);
            body.AddChild(who);
            who.AddChild(services.Ui.Picture(services.Art.Get("portrait_" + info.Id), new Vector2(22, 22)));
            Label name = services.Ui.Text(info.Name, 8, services.Ui.Heading);
            name.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            who.AddChild(name);
            body.AddChild(Written($"\"{request.Text}\""));
            HBoxContainer need = services.Ui.Row(4);
            body.AddChild(need);
            need.AddChild(services.Ui.Picture(services.Art.Get(bounty ? "item_sword" : "item_" + request.Item), new Vector2(14, 14)));
            Label what = Written(wanted, 7, ready ? services.Ui.Good : null);
            what.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            what.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            need.AddChild(what);
            HBoxContainer pay = services.Ui.Row(4);
            body.AddChild(pay);
            HBoxContainer reward = services.Ui.Price(request.Reward);
            reward.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            pay.AddChild(reward);
            Button deliver = services.Ui.Button(bounty ? "Claim" : "Deliver", () => send(new PlayerCommand { Kind = CommandKind.Fulfill, Number = request.Id }));
            deliver.Disabled = !ready;
            deliver.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            pay.AddChild(deliver);
            pay.AddChild(services.Ui.Button("Take down", () => send(new PlayerCommand { Kind = CommandKind.TakeDown, Number = request.Id })));
        }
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

        foreach (IGrouping<string, (string Map, Cell Cell)> place in stones.GroupBy(stone => state.Maps[stone.Map].AreaAt(stone.Cell)))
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
            Note(page, "This stone has nowhere to send you yet. Raise another somewhere and the two will answer each other.");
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
            HBoxContainer row = Entry(page, "item_" + route.Needs.Keys.First(), $"{char.ToUpperInvariant(route.Name[0])}{route.Name[1..]}: {route.Text}\n{Costs(route.Needs)} for {route.Pay}g, {route.Days} days.");
            Dictionary<string, int> carried = route.Needs.Keys.ToDictionary(item => item, item => state.Players.Values.Where(player => player.Connected).Sum(player => player.Inventory.CountOf(item)));
            bool lacking = route.Needs.Any(need => carried[need.Key] < need.Value);
            Label held = services.Ui.Text("Carried " + string.Join(", ", route.Needs.Select(need => $"{Math.Min(carried[need.Key], need.Value)}/{need.Value}")), 7, lacking ? services.Ui.Bad : services.Ui.Good);
            held.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(held);
            Button load = services.Ui.Button("Send", () => send(new PlayerCommand { Kind = CommandKind.Expedition, Text = route.Id }));
            load.Disabled = lacking;
            load.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(load);
        }
    }

    // One course is flown at a time, and may be changed any day before she is due home.
    private void Voyages(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;

        if (!world.Works.Contains("airship"))
        {
            Note(page, "There is no airship to send anywhere yet.");
            return;
        }

        HBoxContainer lift = Entry(page, "item_skystone", "Skyholm");
        Button rise = services.Ui.Button("Go up", () =>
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
            HBoxContainer row = Entry(page, picture, $"{char.ToUpperInvariant(voyage.Name[0])}{voyage.Name[1..]}: {voyage.Draw}.\n{voyage.LeastGold}g to {voyage.MostGold}g.");
            Button choose = services.Ui.Button(world.Voyage == voyage.Id ? "Bound there" : "Set course", () => send(new PlayerCommand { Kind = CommandKind.Steer, Text = voyage.Id }));
            choose.Disabled = world.Voyage == voyage.Id;
            choose.SizeFlagsVertical = SizeFlags.ShrinkCenter;
            row.AddChild(choose);
        }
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
            Note(page, "There is no post for you.", 8);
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
            body.AddChild(services.Ui.Text($"From {letter.From}, {state.World.Date(letter.Day)}", 8, services.Ui.Heading));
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
        Note(page, pack is null ? "Write to another farmer" : $"Write to another farmer, with your {services.Catalog.Items[pack.Item].Name.ToLowerInvariant()}{(pack.Count > 1 ? $" x{pack.Count}" : "")} ({services.Catalog.Freight}g)", 8, services.Ui.Heading);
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
            address.Disabled = pack is not null && state.World.Money < services.Catalog.Freight;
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
        string name = services.Catalog.Items[item].Name.ToLowerInvariant();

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
            address.Disabled = state.World.Money < services.Catalog.Postage;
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
        page.AddChild(services.Ui.Button("Write it", () => Write(words.Text)));

        foreach (string saying in (ReadOnlySpan<string>)["Home sweet home", "This way", "Keep off my crops!", "Seeds and tools", "Gone fishing", "Help yourself"])
        {
            page.AddChild(services.Ui.Choice(saying, () => Write(saying)));
        }

        page.AddChild(services.Ui.Button("Wipe it clean", () => Write("")));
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
            "harvest_golem" => "The golem's basket",
            "farm_stand" => "Farm stand",
            _ => "Chest",
        }, 8);
        Grid(page, contents, slot => send(new PlayerCommand { Kind = CommandKind.ChestTake, X = chest.X, Y = chest.Y, Number = slot }));
        Note(page, "Your pack", 8);
        Grid(page, self.Inventory, slot => send(new PlayerCommand { Kind = CommandKind.ChestPut, X = chest.X, Y = chest.Y, Number = slot }));
        HBoxContainer tidying = services.Ui.Row();
        tidying.AddChild(services.Ui.Button("Add to stacks", () => send(new PlayerCommand { Kind = CommandKind.ChestStack, X = chest.X, Y = chest.Y })));
        tidying.AddChild(services.Ui.Button(box.Item == "chest" ? "Sort chest" : "Sort", () => send(new PlayerCommand { Kind = CommandKind.Sort, X = chest.X, Y = chest.Y, Number = 1 })));
        page.AddChild(tidying);
    }

    private void Pause(VBoxContainer page, string status)
    {
        Note(page, status, 8);
        if (IsShared)
        {
            string addresses = string.Join(", ", IP.GetLocalAddresses().Where(address => address.Contains('.') && !address.StartsWith("127.", StringComparison.Ordinal)));
            Note(page, $"Friends on your network can join at: {addresses} (port 24680)");
        }

        HBoxContainer gestures = services.Ui.Row();

        foreach ((string label, int number) in (ReadOnlySpan<(string, int)>)[("Wave", 0), ("Heart", 1), ("Laugh", 2), ("Look out!", 3), ("Dance", 4), ("Angel", 5)])
        {
            gestures.AddChild(services.Ui.Button(label, () =>
            {
                send(new PlayerCommand { Kind = CommandKind.Emote, Number = number });
                Close();
            }));
        }

        page.AddChild(gestures);
        HBoxContainer sound = services.Ui.Row(10);
        CheckBox tunes = new() { Text = "Music", ButtonPressed = Hearing.Music, FocusMode = FocusModeEnum.None };
        CheckBox effects = new() { Text = "Sound effects", ButtonPressed = Hearing.Effects, FocusMode = FocusModeEnum.None };
        tunes.Toggled += on => Switch((on, Hearing.Effects));
        effects.Toggled += on => Switch((Hearing.Music, on));
        sound.AddChild(tunes);
        sound.AddChild(effects);
        page.AddChild(sound);
        page.AddChild(services.Ui.Button("Resume", Close));
        page.AddChild(services.Ui.Button("Customize", () => Open(MenuPage.Wardrobe)));
        page.AddChild(services.Ui.Button(IsHost ? "Save and quit to the main menu" : "Leave for the main menu", () => Quit?.Invoke()));
    }

    private void Switch((bool Music, bool Effects) choice)
    {
        Hearing = choice;
        Heard?.Invoke(choice.Music, choice.Effects);
    }
}
