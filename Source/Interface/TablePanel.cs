namespace Markwardt.TownSim;

/// <summary>The board of a table game, the upright frame of Acorns and Berries or the paddock of Fences and Fields, with whose turn it is.</summary>
internal sealed partial class TablePanel(ScreenServices services, Action<PlayerCommand> send) : Control
{
    private readonly float cell = 18;
    private readonly float span = 22;
    private readonly float margin = 4;
    private readonly float drop = 0.09f;
    private readonly string[] pieces = ["table_acorn", "table_berry"];
    private readonly Color hollow = new(0.2f, 0.11f, 0.08f);
    private PanelContainer panel = null!;
    private Label versus = null!;
    private Label status = null!;
    private Label title = null!;
    private Control frame = null!;
    private Button house = null!;
    private Button change = null!;
    private Button again = null!;
    private Button leave = null!;
    private MatchState? match;
    private int side;
    private int column = 3;
    private int lane = 5;
    private int line = 4;
    private int claimed;
    private bool pushing;
    private bool climbing;
    private int round;
    private int count;
    private int falling = -1;
    private float fallen;
    private float clock;

    /// <summary>Gets or sets a value indicating whether a gamepad is in use.</summary>
    public bool Pad { get; set; }

    /// <summary>Gets or sets a value indicating whether a chat line is open, while which nothing clicked here acts.</summary>
    public bool Typing { get; set; }

    /// <summary>Gets the column the next piece will go down.</summary>
    public int Column => column;

    /// <summary>Gets the rail that would be laid next in the paddock.</summary>
    public int Rail => RailAt(Across(line), line);

    /// <summary>Gets where the left edge of the panel lies on screen, or 0 while it is not shown.</summary>
    public float Edge => Visible ? panel.GlobalPosition.X : 0;

    /// <inheritdoc />
    public override void _Ready()
    {
        IUiKit ui = services.Ui;
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;

        CenterContainer middle = new() { MouseFilter = MouseFilterEnum.Ignore };
        AddChild(middle);
        middle.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        // Clear of the pack along the foot of the screen.
        middle.OffsetBottom = -24;
        panel = ui.Panel();
        middle.AddChild(panel);
        VBoxContainer stack = ui.Column(2);
        panel.AddChild(stack);

        title = ui.Text("Acorns and Berries", 9, ui.Heading);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        stack.AddChild(title);
        versus = ui.Text("", 8);
        versus.HorizontalAlignment = HorizontalAlignment.Center;
        stack.AddChild(versus);

        frame = new Control { CustomMinimumSize = Extent(TableGame.Acorns), SizeFlagsHorizontal = SizeFlags.ShrinkCenter, MouseFilter = MouseFilterEnum.Stop };
        frame.Draw += Paint;
        frame.GuiInput += Point;
        stack.AddChild(frame);

        status = ui.Text("", 8, ui.Heading);
        status.HorizontalAlignment = HorizontalAlignment.Center;
        status.CustomMinimumSize = new Vector2(180, 0);
        stack.AddChild(status);

        HBoxContainer buttons = ui.Row(4);
        buttons.Alignment = BoxContainer.AlignmentMode.Center;
        stack.AddChild(buttons);
        house = Press(ui, buttons, "Play the house", () => send(new PlayerCommand { Kind = CommandKind.Challenge, Text = "house" }));
        again = Press(ui, buttons, "Play again", () => send(new PlayerCommand { Kind = CommandKind.Rematch }));
        change = Press(ui, buttons, "Fences", () => send(new PlayerCommand { Kind = CommandKind.ChangeGame }));
        leave = Press(ui, buttons, "Leave", () => send(new PlayerCommand { Kind = CommandKind.LeaveTable }));
    }

    /// <summary>Brings the panel up to date with the player's game.</summary>
    /// <param name="state">The game.</param>
    /// <param name="self">This machine's player.</param>
    public void Refresh(GameState state, PlayerState self)
    {
        MatchState? now = state.Matches.FirstOrDefault(found => found.Holds(self.Id));

        if (now is null)
        {
            match = null;
            Visible = false;
            falling = -1;
            (column, lane, line) = (3, 5, 4);
            return;
        }

        bool paddock = now.Game == TableGame.Fences;
        int pieceCount = paddock ? now.Board.Take(MatchState.Rails).Count(rail => rail != 0) : now.Board.Count(piece => piece != 0);
        int fields = now.Tally(1) + now.Tally(2);

        if (match is not null && now.Round == round && pieceCount > count && now.Last >= 0)
        {
            // A rail is simply there, while a piece has a way to fall before it is heard.
            if (paddock)
            {
                services.Sounds.Play(fields > claimed ? "pickup" : "knock");
            }
            else
            {
                (falling, fallen) = (now.Last, 0);
            }
        }
        else if (match is null || now.Round != round)
        {
            falling = -1;
        }

        (match, round, count, claimed, side) = (now, now.Round, pieceCount, fields, now.SideOf(self.Id));
        Visible = true;
        title.Text = paddock ? "Fences and Fields" : "Acorns and Berries";
        frame.CustomMinimumSize = Extent(now.Game);

        string other = Other(state, now);
        string score = $"{now.Tally(side)} to {now.Tally(3 - side)}";
        versus.Text = !now.Matched ? "You have the acorns." : $"Your {(side == 1 ? "acorns" : "berries")} against {other}";
        status.Text = !now.Matched ? "Waiting for somebody to sit down."
            : falling >= 0 ? status.Text
            : now.Result == 3 ? "The frame is full: a draw."
            : now.Result == side ? paddock ? $"You win, {score}!" : "Four in a row, you win!"
            : now.Result != 0 ? paddock ? $"{Opening(other)} wins, {now.Tally(3 - side)} to {now.Tally(side)}." : $"{Opening(other)} makes four and wins."
            : now.Turn == side ? paddock ? $"Your turn, {score}." : "Your turn."
            : now.Neighbor is not null ? $"{Opening(other)} is thinking..."
            : $"{other}'s turn.";
        house.Visible = !now.Matched;
        again.Visible = now.Matched && now.Result != 0 && falling < 0;
        change.Visible = Changeable(now) && falling < 0;
        change.Text = $"{(paddock ? "Acorns" : "Fences")} ({(Pad ? "Y" : "Tab")})";
        leave.Text = Pad ? "Leave (B)" : "Leave (Esc)";
        house.Disabled = again.Disabled = change.Disabled = leave.Disabled = Typing;
        frame.QueueRedraw();
    }

    /// <summary>Takes a key or gamepad press meant for the game.</summary>
    /// <param name="event">The press.</param>
    /// <returns>Whether it was one of the game's.</returns>
    public bool Handle(InputEvent @event)
    {
        if (match is null || @event is not (InputEventKey or InputEventJoypadButton or InputEventJoypadMotion))
        {
            return false;
        }

        if (@event.IsActionPressed("inventory") && Changeable(match))
        {
            send(new PlayerCommand { Kind = CommandKind.ChangeGame });
            return true;
        }

        bool across = @event.IsActionPressed("move_left") || @event.IsActionPressed("move_right");
        bool along = match.Game == TableGame.Fences && (@event.IsActionPressed("move_up") || @event.IsActionPressed("move_down"));

        // A stick reports every waver past its dead zone, so one push is one step until it comes back.
        if (@event is InputEventJoypadMotion { Axis: JoyAxis.LeftX })
        {
            bool held = pushing;
            pushing = across;

            if (held)
            {
                return across;
            }
        }

        if (@event is InputEventJoypadMotion { Axis: JoyAxis.LeftY } && match.Game == TableGame.Fences)
        {
            bool held = climbing;
            climbing = along;

            if (held)
            {
                return along;
            }
        }

        if (across)
        {
            Step(@event.IsActionPressed("move_left") ? -1 : 1);
            return true;
        }

        if (along)
        {
            line = Mathf.PosMod(line + (@event.IsActionPressed("move_up") ? -1 : 1), (MatchState.Fields * 2) + 1);
            frame.QueueRedraw();
            return true;
        }

        if (@event.IsActionPressed("interact") || @event.IsActionPressed("use_tool"))
        {
            if (!match.Matched)
            {
                send(new PlayerCommand { Kind = CommandKind.Challenge, Text = "house" });
            }
            else if (match.Result != 0)
            {
                send(new PlayerCommand { Kind = CommandKind.Rematch });
            }
            else
            {
                Play();
            }

            return true;
        }

        return false;
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        clock += (float)delta;

        if (falling >= 0)
        {
            fallen += (float)delta;

            // It gathers speed on the way down, so a deeper drop takes only a little longer.
            if (fallen >= drop * MathF.Sqrt((falling / MatchState.Columns) + 2))
            {
                falling = -1;
                services.Sounds.Play("knock");
            }
        }

        frame.QueueRedraw();
    }

    private Button Press(IUiKit ui, HBoxContainer row, string words, Action pressed)
    {
        Button button = ui.Button(words, pressed);
        // The keys belong to the frame, so a button never takes them from it.
        button.FocusMode = FocusModeEnum.None;
        row.AddChild(button);
        return button;
    }

    private bool Changeable(MatchState now)
        => now.Result != 0 || now.IsBlank;

    private void Step(int way)
    {
        if (match!.Game == TableGame.Fences)
        {
            // Rails running across lie on the odd places of their line, and rails running down on the even ones.
            int lowest = (line + 1) % 2;
            int choices = MatchState.Fields + 1 - lowest;
            lane = lowest + (Mathf.PosMod(((Across(line) - lowest) / 2) + way, choices) * 2);
        }
        else
        {
            column = Mathf.PosMod(column + way, MatchState.Columns);
        }

        frame.QueueRedraw();
    }

    // The paddock is pointed at as a lattice of half fields: where the sum of the two numbers is odd there is a rail.
    private int Across(int down)
        => (lane + down) % 2 == 1 ? lane : lane == 0 ? 1 : lane - 1;

    private int RailAt(int across, int down)
        => down % 2 == 0
            ? (down / 2 * MatchState.Fields) + (across / 2)
            : (MatchState.Fields * (MatchState.Fields + 1)) + (down / 2 * (MatchState.Fields + 1)) + (across / 2);

    private Vector2 Extent(TableGame game)
        // A row over the frame holds the piece about to be dropped.
        => game == TableGame.Fences
            ? Vector2.One * ((MatchState.Fields * span) + (margin * 2))
            : new Vector2(MatchState.Columns * cell, (MatchState.Rows + 1) * cell);

    private Vector2 Post(int across, int down)
        => new Vector2(margin, margin) + (new Vector2(across, down) * span);

    private string Other(GameState state, MatchState now)
        => now.Neighbor == "house" ? "the house"
            : now.Neighbor is { } neighbor ? services.Catalog.Villager(neighbor)?.Name ?? neighbor
            : (side == 1 ? now.Rival : now.Player) is { } rival && state.Players.TryGetValue(rival, out PlayerState? found) ? found.Name
            : "";

    private string Opening(string name)
        => name.Length > 0 ? char.ToUpperInvariant(name[0]) + name[1..] : name;

    private void Point(InputEvent @event)
    {
        if (@event is InputEventMouse mouse)
        {
            if (match?.Game == TableGame.Fences)
            {
                (lane, line) = Enumerable.Range(0, (MatchState.Fields * 2) + 1)
                    .SelectMany(down => Enumerable.Range(0, (MatchState.Fields * 2) + 1).Where(across => (across + down) % 2 == 1).Select(across => (across, down)))
                    .MinBy(rail => mouse.Position.DistanceSquaredTo(new Vector2(margin, margin) + (new Vector2(rail.across, rail.down) * span / 2)));
            }
            else
            {
                column = Math.Clamp((int)(mouse.Position.X / cell), 0, MatchState.Columns - 1);
            }

            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && !Typing)
            {
                Play();
            }

            frame.AcceptEvent();
        }
    }

    private void Play()
    {
        if (match is not { Matched: true, Result: 0 } || match.Turn != side)
        {
            return;
        }

        bool paddock = match.Game == TableGame.Fences;

        if (paddock ? match.CanLay(Rail) : match.Landing(column) >= 0)
        {
            send(new PlayerCommand { Kind = CommandKind.Drop, Number = paddock ? Rail : column });
        }
    }

    private void Paint()
    {
        if (match is null)
        {
            return;
        }

        if (match.Game == TableGame.Fences)
        {
            PaintPaddock(match);
            return;
        }

        frame.DrawRect(new Rect2(0, cell, MatchState.Columns * cell, MatchState.Rows * cell), hollow);
        Vector2 inset = new(1, 1);

        for (int place = 0; place < match.Board.Length; place++)
        {
            if (match.Board[place] != 0 && place != falling)
            {
                frame.DrawTexture(services.Art.Get(pieces[match.Board[place] - 1]), At(place) + inset);
            }
        }

        if (falling >= 0)
        {
            float depth = At(falling).Y;
            float y = MathF.Min(depth, cell * MathF.Pow(fallen / drop, 2) - cell);
            frame.DrawTexture(services.Art.Get(pieces[match.Board[falling] - 1]), new Vector2(At(falling).X, y) + inset);
        }

        Texture2D wood = services.Art.Get("table_frame");

        for (int place = 0; place < match.Board.Length; place++)
        {
            frame.DrawTexture(wood, At(place));
        }

        if (falling >= 0)
        {
            return;
        }

        if (match.Result is 1 or 2 && match.Last >= 0)
        {
            float glow = 0.55f + (0.45f * MathF.Sin(clock * 6));

            foreach (int place in match.Run(match.Last, match.Result))
            {
                frame.DrawArc(At(place) + new Vector2(cell / 2, cell / 2), 8, 0, MathF.Tau, 24, new Color(1, 0.95f, 0.55f, glow), 2);
            }
        }
        else if (match is { Matched: true, Result: 0 } && match.Turn == side)
        {
            float bob = MathF.Round(MathF.Sin(clock * 4));
            float fade = match.Landing(column) >= 0 ? 1 : 0.35f;
            frame.DrawTexture(services.Art.Get(pieces[side - 1]), new Vector2((column * cell) + 1, bob), new Color(1, 1, 1, fade));
        }
    }

    private void PaintPaddock(MatchState board)
    {
        IArt art = services.Art;

        for (int field = 0; field < MatchState.Fields * MatchState.Fields; field++)
        {
            int owner = board.Board[MatchState.Rails + field];
            frame.DrawTexture(art.Get(owner == 0 ? "table_field" : "table_field_" + owner), Post(field % MatchState.Fields, field / MatchState.Fields));
        }

        for (int down = 0; down <= MatchState.Fields * 2; down++)
        {
            for (int across = 0; across <= MatchState.Fields * 2; across++)
            {
                if ((across + down) % 2 == 0)
                {
                    continue;
                }

                int rail = RailAt(across, down);

                if (board.Board[rail] != 0)
                {
                    float glow = rail == board.Last && board.Result == 0 ? 1.15f + (0.15f * MathF.Sin(clock * 6)) : 1;
                    DrawRail(across, down, board.Board[rail], new Color(glow, glow, glow));
                }
            }
        }

        if (board is { Matched: true, Result: 0 } && board.Turn == side)
        {
            int across = Across(line);
            bool free = board.CanLay(Rail);
            float fade = free ? 0.55f + (0.3f * MathF.Sin(clock * 5)) : 0.9f;

            if (free)
            {
                DrawRail(across, line, side, new Color(1, 1, 1, fade));
            }
            else
            {
                frame.DrawArc(new Vector2(margin, margin) + (new Vector2(across, line) * span / 2), 5, 0, MathF.Tau, 16, new Color(1, 0.95f, 0.55f, fade), 1);
            }
        }

        Texture2D post = art.Get("table_post");

        for (int down = 0; down <= MatchState.Fields; down++)
        {
            for (int across = 0; across <= MatchState.Fields; across++)
            {
                frame.DrawTexture(post, Post(across, down) - (post.GetSize() / 2));
            }
        }
    }

    // Draws the rail at a place on the lattice, from the one post to the next.
    private void DrawRail(int across, int down, int owner, Color tint)
    {
        bool level = down % 2 == 0;
        Texture2D rail = services.Art.Get((level ? "table_rail_" : "table_upright_") + owner);
        frame.DrawTexture(rail, Post(across / 2, down / 2) + (level ? new Vector2(2, -3) : new Vector2(-3, 2)), tint);
    }

    private Vector2 At(int place)
        => new(place % MatchState.Columns * cell, ((place / MatchState.Columns) + 1) * cell);
}
