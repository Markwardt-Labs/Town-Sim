namespace Markwardt.TownSim;

/// <summary>The talk with a villager: their face and words, answers to pick, and a line to say anything.</summary>
internal sealed partial class DialoguePanel(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private VBoxContainer holder = null!;
    private TextureRect face = null!;
    private Label title = null!;
    private HBoxContainer standing = null!;
    private Label tab = null!;
    private Label words = null!;
    private VBoxContainer choices = null!;
    private GridContainer deeds = null!;
    private ScrollContainer scroll = null!;
    private VBoxContainer talked = null!;
    private LineEdit line = null!;
    private Button farewell = null!;
    private readonly List<string> offered = [];
    private string shown = "";
    private bool thinking;
    private float dots;
    private (bool Pad, bool Keys) navigated;
    private bool keys;
    private string turn = "";

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets a value indicating whether a menu page lies over the talk, which has the focus and the keys.</summary>
    public bool Beneath { get; set; }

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

        HBoxContainer row = ui.Row(6);
        panel.AddChild(row);
        face = ui.Picture(services.Art.Get("portrait_rowan"), new Vector2(64, 64));
        face.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(face);

        VBoxContainer column = ui.Column(3);
        column.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(column);
        standing = ui.Row(5);
        column.AddChild(standing);
        title = ui.Text("", 8, ui.Heading);
        standing.AddChild(title);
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

        HBoxContainer input = ui.Row();
        column.AddChild(input);
        line = new LineEdit { PlaceholderText = "Say anything...", MaxLength = 200, SizeFlagsHorizontal = SizeFlags.ExpandFill }.ShutMenuOnBack();
        line.TextSubmitted += Say;
        input.AddChild(line);
        input.AddChild(ui.Button("Say", () => Say(line.Text)));
        farewell = ui.Button("Goodbye", () => send(new PlayerCommand { Kind = CommandKind.EndTalk }));
        input.AddChild(farewell);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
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
        else if (Visible && !keys && @event.IsArrow && GetViewport().GuiGetFocusOwner() is not LineEdit)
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
        scroll.CustomMinimumSize = new Vector2(310, MathF.Min(talked.GetCombinedMinimumSize().Y, Math.Clamp(Size.Y - 142, 96, 200)));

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
        if (self.Conversation is not { } talk)
        {
            if (Visible)
            {
                Visible = false;
                shown = "";
                turn = "";
                keys = false;
                line.Clear();
                line.ReleaseFocus();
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
            farewell.Text = Pad ? "Goodbye (B)" : "Goodbye";
            services.Ui.Navigate(this, Pad || keys);
        }

        string now = $"{talk.Villager}:{talk.Ticket}:{talk.Thinking}:{self.Kindnesses.GetValueOrDefault(talk.Villager)}:{state.Villagers.GetValueOrDefault(talk.Villager)?.Following}:{state.World.LostBy}:{state.World.LostFound}:{state.World.Commission?.Dye}{state.World.Commission?.Given}:{state.Matches.Any(match => match.Neighbor == talk.Villager)}:{state.Supper.Holds(talk.Villager)}:{state.SeekRefusal}:{self.Errands.Count}:{self.Relationships.GetValueOrDefault(talk.Villager)?.Points}:{talk.Line}:{self.Lessons.GetValueOrDefault(talk.Villager)}:{string.Join(',', services.Settlement.Asked(new SimContext(state, services.Catalog, Random.Shared), talk.Villager).Select(favor => $"{favor.Id}{state.World.Brought.GetValueOrDefault(favor.Id)?.Values.Sum()}{favor.Needs.Keys.Sum(item => self.Inventory.CountOf(item))}"))}";

        if (now == shown)
        {
            return;
        }

        shown = now;
        // The same answers drawn again, as when a friend joins in on a task, leave the hand where it was.
        string asked = $"{talk.Villager}:{talk.Ticket}:{talk.Thinking}";
        int held = asked == turn ? services.Ui.Focused(this) : -1;

        if (asked != turn)
        {
            scroll.ScrollVertical = 0;
        }

        turn = asked;
        thinking = talk.Thinking;
        VillagerInfo info = services.Catalog.Villager(talk.Villager)!;
        Relationship? bond = self.Relationships.GetValueOrDefault(talk.Villager);
        face.Texture = services.Art.Get("portrait_" + talk.Villager);
        tab.Text = info.Name;
        title.Text = $"{info.Role}{(bond?.Status is RelationshipStatus.Dating ? " (courting)" : bond?.Status is RelationshipStatus.Married ? " (married)" : "")}";

        foreach (Node old in standing.GetChildren().Skip(1))
        {
            standing.RemoveChild(old);
            old.QueueFree();
        }

        standing.AddChild(services.Ui.Hearts(bond?.Hearts ?? 0));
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
                Button button = services.Ui.Choice($"{offered.Count}. {choice}", () => Say(choice));
                button.Alignment = HorizontalAlignment.Left;
                button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                button.CustomMinimumSize = new Vector2(310, 0);
                choices.AddChild(button);
            }

            if (state.Villagers.GetValueOrDefault(talk.Villager) is { Unhappy: true })
            {
                Label glum = services.Ui.Text($"{services.Catalog.Villager(talk.Villager)!.Name} has gone without too long to help out. Feed them at the message board.", 7);
                glum.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                glum.CustomMinimumSize = new Vector2(310, 0);
                deeds.AddChild(glum);
            }
            else
            {
                if (services.Errands.Open(services.Catalog, self, talk.Villager) is { } errand)
                {
                    Deed($"Errand: {errand.Title}", () => Errand?.Invoke(talk.Villager));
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

                foreach (TaskInfo favor in services.Settlement.Asked(new SimContext(state, services.Catalog, Random.Shared), talk.Villager))
                {
                    Dictionary<string, int> brought = state.World.Brought.GetValueOrDefault(favor.Id) ?? [];
                    Deed($"Favor: {favor.Title}", () => send(new PlayerCommand { Kind = CommandKind.Provide, Text = favor.Id })).Disabled = !favor.Needs.Any(need => brought.GetValueOrDefault(need.Key) < need.Value && self.Inventory.CountOf(need.Key) > 0);
                }

                if (services.Settlement.Lessons(new SimContext(state, services.Catalog, Random.Shared), self, talk.Villager) is { Count: > 0 } lessons)
                {
                    Deed($"Learn {lessons.Count} {(lessons.Count == 1 ? "recipe" : "recipes")}", () => send(new PlayerCommand { Kind = CommandKind.Learn, Text = talk.Villager }));
                }

                if (services.Catalog.Villager(talk.Villager)!.Stock.Count > 0)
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
                if (services.Catalog.Songs.Any(song => song.Teacher == talk.Villager && self.Songs.Contains(song.Id)))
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
            line.Clear();
            line.ReleaseFocus();
        }
    }
}
