namespace Markwardt.TownSim;

/// <summary>The talk with a villager: their face and words, and the answers to pick.</summary>
internal sealed partial class DialoguePanel(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private VBoxContainer holder = null!;
    private TextureRect face = null!;
    private Label tab = null!;
    private Label words = null!;
    private VBoxContainer choices = null!;
    private GridContainer deeds = null!;
    private ScrollContainer scroll = null!;
    private VBoxContainer talked = null!;
    private readonly List<string> offered = [];
    private string shown = "";
    private Button close = null!;
    private bool thinking;
    private bool stepping;
    private bool talking;
    private bool sent;
    private float dots;
    private (bool Pad, bool Keys) navigated;
    private bool keys;
    private string turn = "";

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets a value indicating whether a menu page lies over the talk, which has the focus and the keys.</summary>
    public bool Beneath { get; set; }

    /// <summary>Gets how far the view is held up while anyone talks, the height of a talk's usual panel whatever is said, so that the view does not move between lines.</summary>
    public float Shift => talking ? 130 : 0;

    /// <summary>Gets how much of the foot of the screen the panel lies over, or nothing while it is put away.</summary>
    public float Covering => Visible ? Size.Y - holder.Position.Y : 0;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;

        holder = ui.Column(-2);
        AddChild(holder);
        holder.AnchorLeft = holder.AnchorRight = 0.5f;
        holder.AnchorTop = holder.AnchorBottom = 1;
        holder.OffsetLeft = -200;
        holder.OffsetRight = 200;
        holder.OffsetTop = -130;
        holder.OffsetBottom = -8;
        holder.GrowVertical = GrowDirection.Begin;

        HBoxContainer tabs = ui.Row(0);
        holder.AddChild(tabs);
        PanelContainer nameplate = ui.Plank();
        nameplate.MouseFilter = MouseFilterEnum.Ignore;
        tabs.AddChild(nameplate);
        tab = ui.Text("", 9, ui.Light);
        nameplate.AddChild(tab);

        PanelContainer panel = ui.Panel();
        panel.SizeFlagsVertical = SizeFlags.ExpandFill;
        holder.AddChild(panel);

        // The panel's own space is a plain control, so that the close knob can sit in the frame's corner rim like a menu page's.
        Control inside = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        panel.AddChild(inside);
        HBoxContainer row = ui.Row(6);
        row.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        inside.AddChild(row);
        close = ui.CloseKnob(() => send(new PlayerCommand { Kind = CommandKind.EndTalk }));
        close.FocusMode = FocusModeEnum.None;
        close.AnchorLeft = close.AnchorRight = 1;
        close.AnchorTop = close.AnchorBottom = 0;
        close.OffsetLeft = -4;
        close.OffsetRight = 7;
        close.OffsetTop = -7;
        close.OffsetBottom = 4;
        inside.AddChild(close);
        face = ui.Picture(services.Art.Get("portrait_rowan"), new Vector2(64, 64));
        face.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(face);

        VBoxContainer column = ui.Column(3);
        column.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(column);
        // What is said and the answers scroll, so that a long talk never pushes the panel off the screen.
        scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
        column.AddChild(scroll);
        talked = ui.Column(3);
        talked.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(talked);
        words = ui.Text("", 8);
        words.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        words.CustomMinimumSize = new Vector2(310, 22);
        talked.AddChild(words);
        choices = ui.Column(1);
        talked.AddChild(choices);
        // What can be done with them sits two abreast under what can be said, so that it is all in view at once.
        deeds = new GridContainer { Columns = 2, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        deeds.AddThemeConstantOverride("h_separation", 2);
        deeds.AddThemeConstantOverride("v_separation", 1);
        talked.AddChild(deeds);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (Visible && stepping && !Beneath && !thinking && !sent && Advances(@event))
        {
            sent = true;
            Say(offered[0]);
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton)
        {
            keys = false;
        }
        else if (Visible && @event.IsArrow && services.Ui.StepOut(this, @event))
        {
            keys = true;
            navigated = (Pad, keys);
            GetViewport().SetInputAsHandled();
        }
        else if (Visible && !keys && @event.IsArrow)
        {
            // The first arrow only shows where the focus is.
            keys = true;

            if (!Pad)
            {
                services.Ui.Navigate(this, true);
                GetViewport().SetInputAsHandled();
            }
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // As tall as what is in it, up to what leaves those talking in sight above; wrapped text settles a frame late.
        scroll.CustomMinimumSize = new Vector2(310, MathF.Min(talked.GetCombinedMinimumSize().Y, stepping ? 80 : Math.Clamp(Size.Y - 142, 96, 200)));

        // Walking back up to the first answer brings what was said back into view with it.
        if ((Pad || keys) && choices.GetChildCount() > 0 && choices.GetChild<Control>(0) is { } top && top.HasFocus() && choices.Position.Y + top.Position.Y + top.Size.Y <= scroll.Size.Y)
        {
            scroll.ScrollVertical = 0;
        }

        if (thinking && Visible)
        {
            dots += (float)delta * 3;
            words.Text = new string('.', 1 + ((int)dots % 3));
        }
    }

    /// <summary>Brings the panel up to date with the player's conversation.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    public void Refresh(GameState state, PlayerState self)
    {
        talking = self.Conversation is not null;

        if (self.Conversation is not { } talk || (talk.Staged && talk.Line.Length == 0))
        {
            if (Visible)
            {
                Visible = false;
                shown = "";
                turn = "";
                keys = false;
            }

            return;
        }

        Visible = true;

        if (Beneath)
        {
            // Taken up afresh once the page is shut.
            navigated = default;
        }
        else if (navigated != (Pad, keys))
        {
            navigated = (Pad, keys);
            services.Ui.Navigate(this, Pad || keys);
        }

        string now = $"{talk.Villager}:{talk.Speaker}:{talk.Ticket}:{talk.Thinking}:{self.Kindnesses.GetValueOrDefault(talk.Villager)}:{state.Villagers.GetValueOrDefault(talk.Villager)?.Following}:{state.World.LostBy}:{state.World.LostFound}:{state.World.Commission?.Dye}{state.World.Commission?.Given}:{state.Matches.Any(match => match.Neighbor == talk.Villager)}:{state.Supper.Holds(talk.Villager)}:{state.SeekRefusal}:{self.Errands.Count}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Points}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Level}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Task?.Item}:{self.Inventory.CountOf(self.Relationships.GetValueOrDefault(talk.Villager)?.Task?.Item ?? string.Empty)}:{talk.Line}:{talk.Staged}:{string.Join(',', state.World.Ready)}";

        if (now == shown)
        {
            return;
        }

        shown = now;
        sent = false;
        // The same answers drawn again, as when a friend joins in on a task, leave the hand where it was.
        string asked = $"{talk.Villager}:{talk.Ticket}:{talk.Thinking}";
        int held = asked == turn ? services.Ui.Focused(this) : -1;

        if (asked != turn)
        {
            scroll.ScrollVertical = 0;
        }

        turn = asked;
        thinking = talk.Thinking;
        // A line in a scene with nothing but "Continue" to answer it is stepped past by a click anywhere, so it has no button and takes as little of the screen as it can.
        stepping = talk.Staged && talk.Choices.Count == 1 && talk.Choices[0] == "Continue";
        face.CustomMinimumSize = stepping ? new Vector2(40, 40) : new Vector2(64, 64);
        holder.OffsetTop = stepping ? -72 : -130;
        VillagerInfo info = services.Catalog.Villager(talk.Villager)!;
        Relationship? bond = self.Relationships.GetValueOrDefault(talk.Villager);
        string speaker = talk.Speaker.Length > 0 && services.Catalog.Villager(talk.Speaker) is not null ? talk.Speaker : talk.Villager;
        face.Texture = services.Art.Get("portrait_" + speaker);
        tab.Text = services.Catalog.Villager(speaker)!.Name;
        words.Text = thinking ? "..." : talk.Line;
        offered.Clear();

        foreach (Node child in choices.GetChildren().Concat(deeds.GetChildren()))
        {
            child.GetParent().RemoveChild(child);
            child.QueueFree();
        }

        if (!thinking)
        {
            services.Sounds.Play("talk");

            foreach (string choice in talk.Choices)
            {
                offered.Add(choice);

                if (stepping)
                {
                    continue;
                }

                Button button = services.Ui.Choice($"{offered.Count}. {choice}", () => Say(choice));
                button.Alignment = HorizontalAlignment.Left;
                button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                button.CustomMinimumSize = new Vector2(310, 0);
                choices.AddChild(button);
            }

            if (!talk.Staged && state.Villagers.GetValueOrDefault(talk.Villager) is { Unhappy: true })
            {
                Label glum = services.Ui.Text($"{services.Catalog.Villager(talk.Villager)!.Name} has gone without too long to help out. Leave a meal in the box outside their home.", 7);
                glum.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                glum.CustomMinimumSize = new Vector2(310, 0);
                deeds.AddChild(glum);
            }
            else if (!talk.Staged)
            {
                if (services.Errands.Open(services.Catalog, self, talk.Villager) is { } errand)
                {
                    Deed($"Errand: {errand.Title}", () => Errand?.Invoke(talk.Villager));
                }

                if (services.Errands.Personal(services.Catalog, self, talk.Villager) is { } task)
                {
                    ItemInfo needed = services.Catalog.Items[task.Item];
                    string words = self.Relationships.GetValueOrDefault(talk.Villager)?.Task is null ? $"Personal task: bring {task.Count} {needed.Name.ToLowerInvariant()}" : $"Bring {task.Count} {needed.Name.ToLowerInvariant()}: {Math.Min(self.Inventory.CountOf(task.Item), task.Count)}/{task.Count}";
                    Deed(words, () => send(new PlayerCommand { Kind = CommandKind.Personal, Text = talk.Villager }));
                }

                if (services.Errands.Chapter(services.Catalog, self, talk.Villager, state.Minutes) is { } chapter)
                {
                    Deed(chapter.Title, () => send(new PlayerCommand { Kind = CommandKind.Arc, Text = talk.Villager }));
                }

                if (services.Neighbors.Open(services.Catalog, self, talk.Villager, state.World.Day) is { } kindness)
                {
                    Deed($"Ask a kindness: {kindness.Title}", () => send(new PlayerCommand { Kind = CommandKind.Kindness, Text = talk.Villager }));
                }

                if (state.World.LostBy == talk.Villager && state.World.LostFound)
                {
                    string thing = services.Catalog.Keepsakes.First(keepsake => keepsake.Villager == talk.Villager).Name;
                    Deed($"Return the {thing}", () => send(new PlayerCommand { Kind = CommandKind.ReturnKeepsake, Text = talk.Villager }));
                }

                if (state.Villagers.GetValueOrDefault(talk.Villager) is { } friend && (friend.Following == self.Id || (friend.Following is null && bond is { Companionable: true } && !state.Supper.Holds(talk.Villager))))
                {
                    Deed(friend.Following == self.Id ? "Head on home" : "Come along with me", () => send(new PlayerCommand { Kind = CommandKind.Companion, Text = talk.Villager }));
                }

                foreach (TaskInfo done in services.Settlement.Asked(new SimContext(state, services.Catalog, Random.Shared), talk.Villager).Where(task => state.World.Ready.Contains(task.Id)))
                {
                    Deed(done.Title, () => send(new PlayerCommand { Kind = CommandKind.Tell, Text = done.Id }));
                }

                if (services.Catalog.Shelf(state.World, services.Catalog.Villager(talk.Villager)!).Count > 0)
                {
                    Deed("Browse wares", () => Shop?.Invoke(talk.Villager));
                }

                // The caravan master is the one to see about sending goods abroad.
                if (talk.Villager == "samira")
                {
                    Deed("Trade runs", () => Expedition?.Invoke(talk.Villager));
                }

                // The courier carries the post, so letters are read and parcels sent through them.
                if (talk.Villager == "pell")
                {
                    int unread = state.World.Letters.Count(letter => !letter.Read && (letter.To is null || letter.To == self.Id));
                    Deed(unread > 0 ? $"Letters and parcels ({unread} new)" : "Letters and parcels", () => Post?.Invoke(talk.Villager));
                }

                // Whoever teaches songs is a good one to play them beside.
                if (services.Catalog.Songs.Any(song => song.Teacher == talk.Villager && state.World.Songs.Contains(song.Id)))
                {
                    Deed("Play a song", () => Songs?.Invoke());
                }

                // The tailor takes the dye the sewing circle is waiting for.
                if (talk.Villager == "teasel" && state.World.Commission is { } circle && services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == circle.Dye) is { } wanted)
                {
                    Deed($"Sewing circle: {circle.Given}/{circle.Count} {wanted.Name.ToLowerInvariant()} dye", () => send(new PlayerCommand { Kind = CommandKind.Sew }));
                }

                // Any neighbor will sit down to a game, one farmer at a time.
                if (!state.Matches.Any(match => match.Neighbor == talk.Villager) && !state.Supper.Holds(talk.Villager))
                {
                    Deed("Play a table game", () => send(new PlayerCommand { Kind = CommandKind.Challenge, Text = talk.Villager }));
                }

                if (services.Catalog.Hiders.Any(hider => hider.Villager == talk.Villager) && state.SeekRefusal is null
                    && state.Villagers.GetValueOrDefault(talk.Villager) is { } playful && state.FreeToHide(playful))
                {
                    Deed("Play hide and seek", () => send(new PlayerCommand { Kind = CommandKind.HideAndSeek, Text = talk.Villager }));
                }

                // The astronomer is the one to ask what is coming overhead.
                if (talk.Villager == "ione")
                {
                    Deed("Ask about the sky", () => send(new PlayerCommand { Kind = CommandKind.Stargaze }));
                }
            }
        }

        if (Beneath)
        {
            return;
        }

        services.Ui.Navigate(this, Pad || keys, Math.Max(0, held));

        // With a gamepad a new answer is the one to land on, not whatever had the focus while waiting.
        if ((Pad || keys) && held < 0 && choices.GetChildren().Concat(deeds.GetChildren()).OfType<Button>().FirstOrDefault(button => !button.IsQueuedForDeletion()) is { } first)
        {
            first.GrabFocus();
        }
    }

    /// <summary>Gets or sets what opens a villager's shop.</summary>
    public Action<string>? Shop { get; set; }

    /// <summary>Gets or sets what opens a villager's errand.</summary>
    public Action<string>? Errand { get; set; }

    /// <summary>Gets or sets what opens the trade runs.</summary>
    public Action<string>? Expedition { get; set; }

    /// <summary>Gets or sets what opens the courier's post.</summary>
    public Action<string>? Post { get; set; }

    /// <summary>Gets or sets what opens the songs learned.</summary>
    public Action? Songs { get; set; }

    /// <summary>Picks an offered answer by its number.</summary>
    /// <param name="number">The number, from 0.</param>
    public void Choose(int number)
    {
        if (number < offered.Count)
        {
            Say(offered[number]);
        }
    }

    private bool Advances(InputEvent @event)
        => @event switch
        {
            InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click => !close.GetGlobalRect().HasPoint(click.Position),
            InputEventKey { Pressed: true, Echo: false } => @event.IsActionPressed("interact") || @event.IsActionPressed("ui_accept"),
            InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } => true,
            _ => false,
        };

    private Button Deed(string words, Action pressed)
    {
        Button button = services.Ui.Choice(words, pressed);
        button.Alignment = HorizontalAlignment.Left;
        button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        button.CustomMinimumSize = new Vector2(154, 0);
        button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        deeds.AddChild(button);
        return button;
    }

    private void Say(string text)
    {
        if (!thinking && text.Trim().Length > 0)
        {
            send(new PlayerCommand { Kind = CommandKind.Reply, Text = text });
        }
    }
}
