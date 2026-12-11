namespace Markwardt.TownSim;

/// <summary>The talk with a villager: their face and words, answers to pick, and a line to say anything.</summary>
internal sealed partial class DialoguePanel(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private TextureRect face = null!;
    private Label title = null!;
    private Label words = null!;
    private VBoxContainer choices = null!;
    private ScrollContainer scroll = null!;
    private VBoxContainer talked = null!;
    private LineEdit line = null!;
    private readonly List<string> offered = [];
    private string shown = "";
    private bool thinking;
    private float dots;
    private bool navigated;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;

        PanelContainer panel = ui.Panel();
        AddChild(panel);
        panel.AnchorLeft = panel.AnchorRight = 0.5f;
        panel.AnchorTop = panel.AnchorBottom = 1;
        panel.OffsetLeft = -200;
        panel.OffsetRight = 200;
        panel.OffsetTop = -142;
        panel.OffsetBottom = -38;
        panel.GrowVertical = GrowDirection.Begin;

        HBoxContainer row = ui.Row(6);
        panel.AddChild(row);
        face = ui.Picture(services.Art.Get("portrait_rowan"), new Vector2(64, 64));
        face.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(face);

        VBoxContainer column = ui.Column(3);
        column.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        row.AddChild(column);
        title = ui.Text("", 8, new Color(1, 0.82f, 0.45f));
        column.AddChild(title);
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

        HBoxContainer input = ui.Row();
        column.AddChild(input);
        line = new LineEdit { PlaceholderText = "Say anything...", MaxLength = 200, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        line.TextSubmitted += Say;
        input.AddChild(line);
        input.AddChild(ui.Button("Say", () => Say(line.Text)));
        input.AddChild(ui.Button("Goodbye (Esc)", () => send(new PlayerCommand { Kind = CommandKind.EndTalk })));
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        // As tall as what is in it, up to what the screen has room for; wrapped text settles a frame late.
        scroll.CustomMinimumSize = new Vector2(310, MathF.Min(talked.GetCombinedMinimumSize().Y, 180));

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
                line.Clear();
                line.ReleaseFocus();
            }

            return;
        }

        Visible = true;

        if (navigated != Pad)
        {
            navigated = Pad;
            services.Ui.Navigate(this, Pad);
        }

        string now = $"{talk.Villager}:{talk.Ticket}:{talk.Thinking}:{self.Kindnesses.GetValueOrDefault(talk.Villager)}:{state.Villagers.GetValueOrDefault(talk.Villager)?.Following}:{state.World.LostBy}:{state.World.LostFound}:{state.World.Commission?.Dye}{state.World.Commission?.Given}";

        if (now == shown)
        {
            return;
        }

        shown = now;
        scroll.ScrollVertical = 0;
        thinking = talk.Thinking;
        VillagerInfo info = services.Catalog.Villager(talk.Villager)!;
        Relationship? bond = self.Relationships.GetValueOrDefault(talk.Villager);
        face.Texture = services.Art.Get("portrait_" + talk.Villager);
        title.Text = $"{info.Name}, {info.Role}   {bond?.Hearts ?? 0}/10 hearts{(bond?.Status is RelationshipStatus.Dating ? " (courting)" : bond?.Status is RelationshipStatus.Married ? " (married)" : "")}";
        words.Text = thinking ? "..." : talk.Line;
        offered.Clear();

        foreach (Node child in choices.GetChildren())
        {
            child.QueueFree();
        }

        if (!thinking)
        {
            services.Sounds.Play("talk");

            foreach (string choice in talk.Choices)
            {
                offered.Add(choice);
                Button button = services.Ui.Button($"{offered.Count}. {choice}", () => Say(choice));
                button.Alignment = HorizontalAlignment.Left;
                button.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                button.CustomMinimumSize = new Vector2(310, 0);
                choices.AddChild(button);
            }

            if (services.Errands.Open(services.Catalog, self, talk.Villager) is { } errand)
            {
                choices.AddChild(services.Ui.Button($"Errand: {errand.Title}", () => Errand?.Invoke(talk.Villager)));
            }

            if (services.Neighbors.Open(services.Catalog, self, talk.Villager, state.World.Day) is { } kindness)
            {
                choices.AddChild(services.Ui.Button($"Ask a kindness: {kindness.Title}", () => send(new PlayerCommand { Kind = CommandKind.Kindness, Text = talk.Villager })));
            }

            if (state.World.LostBy == talk.Villager && state.World.LostFound)
            {
                string thing = services.Catalog.Keepsakes.First(keepsake => keepsake.Villager == talk.Villager).Name;
                choices.AddChild(services.Ui.Button($"Return the {thing}", () => send(new PlayerCommand { Kind = CommandKind.ReturnKeepsake, Text = talk.Villager })));
            }

            if (state.Villagers.GetValueOrDefault(talk.Villager) is { } friend && (friend.Following == self.Id || (friend.Following is null && bond is { Companionable: true })))
            {
                choices.AddChild(services.Ui.Button(friend.Following == self.Id ? "Head on home" : "Come along with me", () => send(new PlayerCommand { Kind = CommandKind.Companion, Text = talk.Villager })));
            }

            if (services.Catalog.Villager(talk.Villager)!.Stock.Count > 0)
            {
                choices.AddChild(services.Ui.Button("Browse wares", () => Shop?.Invoke(talk.Villager)));
            }

            // The caravan master is the one to see about sending goods abroad.
            if (talk.Villager == "samira")
            {
                choices.AddChild(services.Ui.Button("Trade runs", () => Expedition?.Invoke(talk.Villager)));
            }

            // Whoever teaches songs is a good one to play them beside.
            if (services.Catalog.Songs.Any(song => song.Teacher == talk.Villager && self.Songs.Contains(song.Id)))
            {
                choices.AddChild(services.Ui.Button("Play a song", () => Songs?.Invoke()));
            }

            // The tailor takes the dye the sewing circle is waiting for.
            if (talk.Villager == "teasel" && state.World.Commission is { } circle && services.Catalog.Dyes.FirstOrDefault(dye => dye.Id == circle.Dye) is { } wanted)
            {
                choices.AddChild(services.Ui.Button($"Sewing circle: {circle.Given}/{circle.Count} {wanted.Name} dye", () => send(new PlayerCommand { Kind = CommandKind.Sew })));
            }

            // The astronomer is the one to ask what is coming overhead.
            if (talk.Villager == "ione")
            {
                choices.AddChild(services.Ui.Button("Ask about the sky", () => send(new PlayerCommand { Kind = CommandKind.Stargaze })));
            }
        }

        services.Ui.Navigate(this, Pad);

        // With a gamepad the first answer is the one to land on, not whatever had the focus while waiting.
        if (Pad && choices.GetChildren().OfType<Button>().FirstOrDefault(button => !button.IsQueuedForDeletion()) is { } first)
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
