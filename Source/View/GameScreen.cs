namespace Markwardt.TownSim;

/// <summary>A running game on screen: reads the player's input, advances the session and shows the result.</summary>
internal sealed partial class GameScreen(ScreenServices services, IGameSession session, bool music) : Node
{
    private readonly CanvasLayer layer = new();
    private readonly Label waiting = new() { Text = "Connecting to the host..." };
    private WorldView world = null!;
    private WeatherOverlay weather = null!;
    private Hud hud = null!;
    private DialoguePanel dialogue = null!;
    private GameMenu menu = null!;
    private FishingPanel fishing = null!;
    private Vector2 heading;
    private bool reportedMenu;
    private float useSeconds;
    private bool ended;

    /// <summary>Gets or sets what returns to the main menu, with why when something went wrong.</summary>
    public Action<string>? Left { get; set; }

    /// <summary>Gets the session being played.</summary>
    public IGameSession Session => session;

    /// <summary>Gets the menus.</summary>
    public GameMenu Menu => menu;

    private PlayerState? Self => session.State?.Players.GetValueOrDefault(session.PlayerId);

    /// <inheritdoc />
    public override void _Ready()
    {
        world = new WorldView(services.Art, services.Catalog);
        AddChild(world);
        AddChild(layer);
        weather = new WeatherOverlay();
        hud = new Hud(services, session.Send);
        dialogue = new DialoguePanel(services, session.Send);
        menu = new GameMenu(services, session.Send);
        fishing = new FishingPanel();

        foreach (Control control in (Control[])[weather, hud, dialogue, fishing, menu])
        {
            layer.AddChild(control);
        }

        waiting.Position = new Vector2(180, 130);
        layer.AddChild(waiting);
        hud.Visible = false;
        menu.Quit = () => Leave("");
        dialogue.Shop = villager =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Shop, villager);
        };
        services.Sounds.Attach(this);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (ended)
        {
            return;
        }

        float seconds = MathF.Min((float)delta, 0.1f);
        IReadOnlyList<SimEvent> events = session.Update(seconds);

        if (session.Failure is { } failure)
        {
            Leave(failure);
            return;
        }

        if (session.State is not { } state || Self is not { } self)
        {
            return;
        }

        // Quick updates can move the player to a map before the message that carries it has arrived.
        if (!state.Maps.TryGetValue(self.Map, out MapState? map))
        {
            return;
        }

        waiting.Visible = false;
        hud.Visible = true;

        foreach (SimEvent happened in events)
        {
            Handle(happened, self);
        }

        Steer(self, seconds);
        world.Refresh(state, session.PlayerId, session.MapRevision, seconds);
        bool busy = menu.IsOpen || self.Conversation is not null || fishing.IsPlaying;
        (Cell Cell, string Prompt) nearby = Pick(state, self, map);
        world.Highlight(!busy && self.Held is { } held && services.Catalog.Items[held].Kind is ItemKind.Tool or ItemKind.Seed or ItemKind.Placeable ? Ahead(self) : null);
        hud.Refresh(state, self, busy ? "" : nearby.Prompt);
        dialogue.Refresh(state, self);
        menu.Refresh(state, self, session.Status);
        weather.Falling = map.IsIndoors ? Weather.Sunny : state.World.Weather;
        services.Sounds.Music(!music ? "" : map.Id.StartsWith("mine", StringComparison.Ordinal) ? "mine" : state.Minutes >= 1170 ? "night" : "day");

        if (fishing.IsPlaying && self.Activity != PlayerActivity.Reeling && self.Activity != PlayerActivity.Casting)
        {
            fishing.Cancel();
        }

        if (menu.IsOpen != reportedMenu)
        {
            reportedMenu = menu.IsOpen;
            session.Send(new PlayerCommand { Kind = CommandKind.Menu, Number = reportedMenu ? 1 : 0 });
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (ended || session.State is not { } state || Self is not { } self || fishing.IsPlaying)
        {
            return;
        }

        if (@event.IsActionPressed("menu_close"))
        {
            if (hud.IsTyping)
            {
                hud.CloseChat();
            }
            else if (menu.IsOpen)
            {
                menu.Close();
            }
            else if (self.Conversation is not null)
            {
                session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            }
            else
            {
                menu.Open(MenuPage.Pause);
            }

            GetViewport().SetInputAsHandled();
            return;
        }

        if (self.Conversation is not null)
        {
            if (@event is InputEventKey { Pressed: true, Keycode: >= Key.Key1 and <= Key.Key3 } pick)
            {
                dialogue.Choose((int)(pick.Keycode - Key.Key1));
            }

            return;
        }

        foreach ((string action, MenuPage page) in (ReadOnlySpan<(string, MenuPage)>)[("inventory", MenuPage.Pack), ("crafting", MenuPage.Craft), ("build_menu", MenuPage.Build), ("journal", MenuPage.Journal)])
        {
            if (@event.IsActionPressed(action))
            {
                if (menu.IsOpen && menu.Page == page)
                {
                    menu.Close();
                }
                else
                {
                    menu.Open(page);
                }

                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (menu.IsOpen)
        {
            return;
        }

        if (@event.IsActionPressed("chat"))
        {
            hud.OpenChat();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("use_tool"))
        {
            Use(self, @event is InputEventMouseButton);
        }
        else if (@event.IsActionPressed("interact"))
        {
            Cell target = @event is InputEventMouseButton && MathF.Abs(world.MouseCell().X + 0.5f - self.X) <= 2 && MathF.Abs(world.MouseCell().Y + 0.5f - self.Y) <= 2.2f
                ? world.MouseCell()
                : Pick(state, self, state.Maps[self.Map]).Cell;
            session.Send(new PlayerCommand { Kind = CommandKind.Interact, X = target.X, Y = target.Y });
        }
        else if (@event.IsActionPressed("next_item"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Select, Number = (self.Selected + 1) % 12 });
        }
        else if (@event.IsActionPressed("previous_item"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Select, Number = (self.Selected + 11) % 12 });
        }
        else if (@event is InputEventKey { Pressed: true } key)
        {
            int slot = key.Keycode switch { >= Key.Key1 and <= Key.Key9 => (int)(key.Keycode - Key.Key1), Key.Key0 => 9, Key.Minus => 10, Key.Equal => 11, _ => -1 };

            if (slot >= 0)
            {
                session.Send(new PlayerCommand { Kind = CommandKind.Select, Number = slot });
            }
        }
    }

    private void Leave(string reason)
    {
        if (!ended)
        {
            ended = true;
            services.Sounds.Music("");
            Left?.Invoke(reason);
        }
    }

    private void Steer(PlayerState self, float seconds)
    {
        bool free = !menu.IsOpen && !hud.IsTyping && self.Conversation is null && !fishing.IsPlaying && GetViewport().GuiGetFocusOwner() is not LineEdit;
        Vector2 wanted = free ? Input.GetVector("move_left", "move_right", "move_up", "move_down") : Vector2.Zero;

        if (wanted != heading)
        {
            heading = wanted;
            session.Send(new PlayerCommand { Kind = CommandKind.Move, X = wanted.X, Y = wanted.Y });
        }

        // Holding the key keeps swinging.
        useSeconds -= seconds;

        if (free && useSeconds <= 0 && self.Activity == PlayerActivity.Idle && Input.IsActionPressed("use_tool") && self.Held is { } held
            && services.Catalog.Items[held].Kind is ItemKind.Tool && !held.StartsWith("rod", StringComparison.Ordinal))
        {
            Use(self, Input.IsMouseButtonPressed(MouseButton.Left));
        }
    }

    private void Use(PlayerState self, bool mouse)
    {
        Cell pointed = world.MouseCell();
        bool near = mouse && MathF.Abs(pointed.X + 0.5f - self.X) <= 1.6f && MathF.Abs(pointed.Y + 0.5f - self.Y) <= 1.8f;
        Cell target = near ? pointed : Ahead(self);
        useSeconds = 0.38f;
        session.Send(new PlayerCommand { Kind = CommandKind.Use, X = target.X, Y = target.Y });
    }

    private Cell Ahead(PlayerState self)
    {
        Cell here = new((int)MathF.Floor(self.X), (int)MathF.Floor(self.Y - 0.1f));
        return self.Facing switch
        {
            Direction.Left => new Cell(here.X - 1, here.Y),
            Direction.Right => new Cell(here.X + 1, here.Y),
            Direction.Up => new Cell(here.X, here.Y - 1),
            _ => new Cell(here.X, here.Y + 1),
        };
    }

    // The tile an interaction without the mouse is meant for, and the words that say so.
    private (Cell Cell, string Prompt) Pick(GameState state, PlayerState self, MapState map)
    {
        if (state.Players.Values.FirstOrDefault(other => other != self && other.Connected && other.Map == self.Map && other.Activity == PlayerActivity.Downed && MathF.Abs(other.X - self.X) < 2 && MathF.Abs(other.Y - self.Y) < 2) is { } fallen)
        {
            return (new Cell((int)fallen.X, (int)fallen.Y), "E: Help " + fallen.Name + " up");
        }

        VillagerState? near = state.Villagers.Values
            .Where(villager => villager.Arrived && villager.Map == self.Map && MathF.Abs(villager.X - self.X) < 1.8f && MathF.Abs(villager.Y - self.Y) < 1.8f)
            .OrderBy(villager => MathF.Abs(villager.X - self.X) + MathF.Abs(villager.Y - self.Y))
            .FirstOrDefault();

        if (near is not null)
        {
            string name = services.Catalog.Villager(near.Id)!.Name;
            bool gift = self.Held is { } held && services.Catalog.Items[held].Kind is not (ItemKind.Tool or ItemKind.Seed or ItemKind.Placeable);
            return (new Cell((int)MathF.Floor(near.X), (int)MathF.Floor(near.Y)), gift ? $"E: Give to {name}" : $"E: Talk to {name}");
        }

        Cell ahead = Ahead(self);
        Cell under = new((int)MathF.Floor(self.X), (int)MathF.Floor(self.Y - 0.1f));

        foreach (Cell cell in (Cell[])[ahead, under, new(under.X, under.Y - 1), new(under.X - 1, under.Y), new(under.X + 1, under.Y), new(under.X, under.Y + 1)])
        {
            if (Prompt(map, cell) is { Length: > 0 } prompt)
            {
                return (cell, "E: " + prompt);
            }
        }

        return (ahead, "");
    }

    private string Prompt(MapState map, Cell cell)
    {
        if (map.SoilAt(cell) is { Crop: { } crop } soil && soil.Days >= (soil.Harvested ? services.Catalog.Crops[crop].Regrow : services.Catalog.Crops[crop].Days))
        {
            return "Harvest";
        }

        if (map.BuildingAt(cell) is { } building && cell.Y == building.Y + building.Height - 1 && MathF.Abs(cell.X - building.Door.X) < 1)
        {
            return building.Id == "home" || building.Id.StartsWith("house_", StringComparison.Ordinal) ? "Enter" : building.Id == "tavern" ? "Visit the tavern" : "";
        }

        return map.ObjectAt(cell) switch
        {
            { Kind: ObjectKind.Forage } => "Pick up",
            { Kind: ObjectKind.Bed } => "Sleep",
            { Kind: ObjectKind.ShippingBin } => "Sell what you hold",
            { Kind: ObjectKind.Board } => "Read requests",
            { Kind: ObjectKind.Scenery, Item: "mailbox" } => "Read mail",
            { Kind: ObjectKind.Placed, Item: "chest" } => "Open chest",
            { Kind: ObjectKind.Placed, Item: "workbench" or "furnace" or "campfire" } => "Craft",
            { Kind: ObjectKind.Obstacle } => "Clear the way",
            { Kind: ObjectKind.LadderDown } => "Climb down",
            { Kind: ObjectKind.Treasure } => "Open",
            _ => "",
        };
    }

    private void Handle(SimEvent happened, PlayerState self)
    {
        bool here = happened.Map.Length == 0 || happened.Map == self.Map;

        switch (happened.Kind)
        {
            case SimEventKind.Sound when here:
                services.Sounds.Play(happened.Text);
                break;
            case SimEventKind.Effect when here && happened.Map == world.Map:
                world.Spark(happened.Text, happened.X, happened.Y);
                break;
            case SimEventKind.Toast:
            case SimEventKind.Chat:
                hud.Toast(happened.Text);
                break;
            case SimEventKind.Announce:
                hud.Announce(happened.Text);
                break;
            case SimEventKind.DayStarted:
                menu.Close();
                hud.Announce(happened.Text);
                break;
            case SimEventKind.OpenShop:
                menu.Open(MenuPage.Shop, happened.Text);
                break;
            case SimEventKind.OpenBoard:
                menu.Open(MenuPage.Board);
                break;
            case SimEventKind.OpenMail:
                menu.Open(MenuPage.Mail);
                break;
            case SimEventKind.OpenChest:
                menu.Open(MenuPage.Chest, "", new Cell((int)happened.X, (int)happened.Y));
                break;
            case SimEventKind.OpenCrafting:
                menu.Open(MenuPage.Craft);
                break;
            case SimEventKind.FishBite:
                menu.Close();
                fishing.Start(happened.Value, landed => session.Send(new PlayerCommand { Kind = CommandKind.FishDone, Number = landed ? 1 : 0 }));
                break;
        }
    }
}
