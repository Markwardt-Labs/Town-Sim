namespace Markwardt.TownSim;

/// <summary>The answers to pick in a talk with a villager, and what can be done with them; what is said is shown by the speech balloons.</summary>
internal sealed partial class DialoguePanel(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private VBoxContainer holder = null!;
    private VBoxContainer choices = null!;
    private GridContainer deeds = null!;
    private ScrollContainer scroll = null!;
    private Control inside = null!;
    private VBoxContainer talked = null!;
    private readonly List<string> offered = [];
    private readonly float width = 400;
    // What lies under the panel, and above and below a balloon at the top of the screen.
    private readonly float clearance = 18;
    private string shown = "";
    private Button close = null!;
    private bool thinking;
    private bool stepping;
    private bool staged;
    private bool talking;
    private bool sent;
    private float reserve;
    private (bool Pad, bool Keys) navigated;
    private bool keys;
    private string turn = "";

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets a value indicating whether a menu page lies over the talk, which has the focus and the keys.</summary>
    public bool Beneath { get; set; }

    /// <summary>Gets or sets how tall the balloon of the line being spoken is, which the panel stays clear of at large text.</summary>
    public float Spoken { get; set; }

    /// <summary>Gets how far the view is held up while anyone talks, the height of the tallest panel the talk has had so far, so that the view does not move between lines.</summary>
    public float Shift => talking ? reserve : 0;

    /// <summary>Gets how much of the foot of the screen the panel lies over, or nothing while it is put away.</summary>
    public float Covering => Visible ? Size.Y - holder.Position.Y : 0;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;

        holder = ui.Column(0);
        AddChild(holder);
        holder.AnchorLeft = holder.AnchorRight = 0.5f;
        holder.AnchorTop = holder.AnchorBottom = 1;
        holder.OffsetLeft = -width / 2;
        holder.OffsetRight = width / 2;
        holder.OffsetTop = holder.OffsetBottom = -8;
        holder.GrowVertical = GrowDirection.Begin;

        PanelContainer panel = ui.Panel();
        holder.AddChild(panel);

        // The panel's own space is a plain control, so that the close knob can sit in the frame's corner rim like a menu page's.
        inside = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        panel.AddChild(inside);
        close = ui.CloseKnob(() => send(new PlayerCommand { Kind = CommandKind.EndTalk }));
        close.FocusMode = FocusModeEnum.None;
        close.AnchorLeft = close.AnchorRight = 1;
        close.AnchorTop = close.AnchorBottom = 0;
        close.OffsetLeft = -4;
        close.OffsetRight = 7;
        close.OffsetTop = -7;
        close.OffsetBottom = 4;
        // The answers are as tall as they are, up to a share of the screen, past which they scroll.
        scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true, CustomMinimumSize = new Vector2(width - 40, 0) };
        scroll.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        inside.AddChild(scroll);
        inside.AddChild(close);
        talked = ui.Column(3);
        talked.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        scroll.AddChild(talked);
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
        if (stepping && !Beneath && !thinking && !sent && Advances(@event))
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
        // As tall as what is in it, up to two fifths of the screen, past which it scrolls; wrapped text settles a frame late.
        float chrome = holder.GetCombinedMinimumSize().Y - inside.CustomMinimumSize.Y;
        float room = MathF.Floor(Size.Y * 0.4f) - chrome;

        // Large text fits too few answers in that share, so there it grows until three show, as far as the balloon over the speaker leaves.
        if (services.Art.Access.TextScale > 100)
        {
            float three = choices.GetChildren().OfType<Control>().Take(3).Sum(choice => choice.GetCombinedMinimumSize().Y + 1);
            room = MathF.Max(room, MathF.Min(three, Size.Y - Spoken - clearance - chrome));
        }

        room = MathF.Max(32, room);
        Vector2 fit = new(width - 40, MathF.Min(talked.GetCombinedMinimumSize().Y, room));
        scroll.CustomMinimumSize = inside.CustomMinimumSize = fit;
        reserve = Visible ? MathF.Max(reserve, Covering) : reserve;

        // Walking back up to the first answer brings the top of the panel back into view with it.
        if ((Pad || keys) && choices.GetChildCount() > 0 && choices.GetChild<Control>(0) is { } top && top.HasFocus() && choices.Position.Y + top.Position.Y + top.Size.Y <= scroll.Size.Y)
        {
            scroll.ScrollVertical = 0;
        }
    }

    /// <summary>Brings the panel up to date with the player's conversation.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    public void Refresh(GameState state, PlayerState self)
    {
        talking = self.Conversation is not null;

        if (!talking)
        {
            reserve = 0;
        }

        if (self.Conversation is not { } talk || (talk.Staged && talk.Line.Length == 0))
        {
            if (Visible || stepping)
            {
                Visible = false;
                stepping = false;
                shown = "";
                turn = "";
                keys = false;
            }

            return;
        }

        reserve = MathF.Max(reserve, 44);
        // A line in a scene with nothing to answer is stepped past by a click anywhere, so it has no panel at all.
        bool passing = (talk.Staged || talk.Encounter.Length > 0) && talk.Choices is ["Continue"];
        Visible = !talk.Thinking && !passing;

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

        string now = $"{talk.Villager}:{talk.Speaker}:{talk.Ticket}:{talk.Thinking}:{self.Kindnesses.GetValueOrDefault(talk.Villager)}:{state.Villagers.GetValueOrDefault(talk.Villager)?.Following}:{state.World.LostBy}:{state.World.LostFound}:{state.World.Commission?.Dye}{state.World.Commission?.Given}:{state.Matches.Any(match => match.Neighbor == talk.Villager)}:{state.Supper.Holds(talk.Villager)}:{state.SeekRefusal}:{self.Errands.Count}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Points}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Level}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Task?.Item}:{self.Inventory.CountOf(self.Relationships.GetValueOrDefault(talk.Villager)?.Task?.Item ?? string.Empty)}:{talk.Line}:{talk.Staged}:{string.Join(',', state.World.Ready)}:{(talk.Encounter.Length > 0 ? talk.Closing : Folk(state, self, talk.Villager))}";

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
        staged = talk.Staged || talk.Encounter.Length > 0;
        stepping = passing;
        Relationship? bond = self.Relationships.GetValueOrDefault(talk.Villager);
        offered.Clear();

        foreach (Node child in choices.GetChildren().Concat(deeds.GetChildren()))
        {
            child.GetParent().RemoveChild(child);
            child.QueueFree();
        }

        if (passing)
        {
            offered.Add(talk.Choices[0]);
            return;
        }

        if (!thinking)
        {
            foreach (string choice in talk.Choices)
            {
                offered.Add(choice);
                Button button = services.Ui.Choice($"{offered.Count}. {choice}", () => Say(choice));
                button.Alignment = HorizontalAlignment.Left;
                button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                button.CustomMinimumSize = new Vector2(width - 58, 0);
                choices.AddChild(button);
            }

            if (!talk.Staged && talk.Encounter.Length == 0 && state.Villagers.GetValueOrDefault(talk.Villager) is not { Unhappy: true })
            {
                if (services.Errands.Open(services.Catalog, self, talk.Villager) is { } errand)
                {
                    Deed($"Errand: {errand.Title}", () => Errand?.Invoke(talk.Villager));
                }

                if (services.Errands.Personal(services.Catalog, self, talk.Villager) is { } task)
                {
                    ItemInfo needed = services.Catalog.Items[task.Item];
                    string words = self.Relationships.GetValueOrDefault(talk.Villager)?.Task is null ? $"Personal task: bring {task.Count} {needed.Name.InSentence.Counted(task.Count)}" : $"Bring {task.Count} {needed.Name.InSentence.Counted(task.Count)}: {Math.Min(self.Inventory.CountOf(task.Item), task.Count)}/{task.Count}";
                    Deed(words, () => send(new PlayerCommand { Kind = CommandKind.Personal, Text = talk.Villager }));
                }

                if (services.Errands.Chapter(new SimContext(state, services.Catalog, Random.Shared), self, talk.Villager, state.Minutes) is { } chapter)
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

                Finished(state, talk.Villager);

                if (services.Catalog.Wares(state, services.Catalog.Villager(talk.Villager)!).Count > 0 || services.Catalog.Shelf(state.World, services.Catalog.Villager(talk.Villager)!).Count > 0)
                {
                    if (state.Villagers.GetValueOrDefault(talk.Villager) is { Closed: true })
                    {
                        Deed("Closed", () => { }).Disabled = true;
                    }
                    else
                    {
                        Deed(state.Villagers.GetValueOrDefault(talk.Villager) is { Road: true } ? "Browse what they carry" : "Browse wares", () => Shop?.Invoke(talk.Villager));
                    }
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
                    Deed($"Sewing circle: {circle.Given}/{circle.Count} {wanted.Name.InSentence} dye", () => send(new PlayerCommand { Kind = CommandKind.Sew }));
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

                SimContext reading = new(state, services.Catalog, Random.Shared);

                if (services.Timetable.Joinable(reading, self, talk.Villager) is { } occasion)
                {
                    Deed($"Join: {services.Catalog.Folk.Occasions.First(known => known.Id == occasion.Id).Title}", () => send(new PlayerCommand { Kind = CommandKind.Occasion, Text = occasion.Id }));
                }

                if (services.Timetable.Missed(reading, self, talk.Villager) is { } missed)
                {
                    Deed($"Hear how {services.Catalog.Folk.Occasions.First(known => known.Id == missed.Id).Title} went", () => send(new PlayerCommand { Kind = CommandKind.Occasion, Text = "recap:" + missed.Id }));
                }

                foreach (BondOffer offer in services.Bonds.Offers(reading, self, talk.Villager))
                {
                    Deed(offer.Label, () => send(new PlayerCommand { Kind = CommandKind.Folk, Text = offer.Text }));
                }

                // The astronomer is the one to ask what is coming overhead.
                if (talk.Villager == "ione")
                {
                    Deed("Ask about the sky", () => send(new PlayerCommand { Kind = CommandKind.Stargaze }));
                }
            }
            else if (!talk.Staged && talk.Encounter.Length == 0)
            {
                // Gone hungry they help with nothing, but what was brought for them can still be told of.
                Finished(state, talk.Villager);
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

    /// <summary>Gets or sets what is told of the answer a player picks, so that it is said over their head.</summary>
    public Action<string>? Replied { get; set; }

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

    // What the talk can do about the ties and the day's occasions, as one string, so that the answers are drawn again when it changes.
    private string Folk(GameState state, PlayerState self, string villager)
    {
        SimContext reading = new(state, services.Catalog, Random.Shared);
        return string.Join(',', services.Bonds.Offers(reading, self, villager).Select(offer => offer.Text)) + services.Timetable.Joinable(reading, self, villager)?.Id + services.Timetable.Missed(reading, self, villager)?.Id + state.Villagers.GetValueOrDefault(villager)?.Closed;
    }

    private void Finished(GameState state, string villager)
    {
        foreach (TaskInfo done in services.Settlement.Asked(new SimContext(state, services.Catalog, Random.Shared), villager).Where(task => state.World.Ready.Contains(task.Id)))
        {
            Deed(done.Title, () => send(new PlayerCommand { Kind = CommandKind.Tell, Text = done.Id }));
        }
    }

    private bool Advances(InputEvent @event)
        => @event switch
        {
            InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } => true,
            InputEventKey { Pressed: true, Echo: false } => @event.IsActionPressed("interact") || @event.IsActionPressed("ui_accept"),
            InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } => true,
            _ => false,
        };

    private Button Deed(string words, Action pressed)
    {
        Button button = services.Ui.Choice(words, pressed);
        button.Alignment = HorizontalAlignment.Left;
        button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        button.CustomMinimumSize = new Vector2((width - 60) / 2, 0);
        button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        deeds.AddChild(button);
        return button;
    }

    private void Say(string text)
    {
        if (!thinking && text.Trim().Length > 0)
        {
            if (!staged)
            {
                Replied?.Invoke(text);
            }

            send(new PlayerCommand { Kind = CommandKind.Reply, Text = text });
        }
    }
}
