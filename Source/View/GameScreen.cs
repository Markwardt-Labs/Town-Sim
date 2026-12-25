namespace Markwardt.TownSim;

/// <summary>A running game on screen: reads the player's input, advances the session and shows the result.</summary>
internal sealed partial class GameScreen(ScreenServices services, IGameSession session, bool music) : Node
{
    private readonly CanvasLayer layer = new();
    private readonly List<SimEvent> pending = [];
    private (string Who, int Steps)? asking;
    private readonly Label waiting = new() { Text = "Connecting to the host..." };
    private WorldView world = null!;
    private readonly TextureRect vignette = new()
    {
        MouseFilter = Control.MouseFilterEnum.Ignore,
        StretchMode = TextureRect.StretchModeEnum.Scale,
        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
        Visible = false,
        Texture = new GradientTexture2D
        {
            Fill = GradientTexture2D.FillEnum.Radial,
            FillFrom = new Vector2(0.5f, 0.5f),
            FillTo = new Vector2(1, 1),
            Width = 64,
            Height = 64,
            Gradient = new Gradient { Offsets = [0, 0.5f, 1], Colors = [new Color(0.02f, 0, 0.06f, 0), new Color(0.02f, 0, 0.06f, 0), new Color(0.02f, 0, 0.06f, 0.6f)] },
        },
    };

    private WeatherOverlay weather = null!;
    private Hud hud = null!;
    private DialoguePanel dialogue = null!;
    private SpeechLayer speech = null!;
    private GameMenu menu = null!;
    private FishingPanel fishing = null!;
    private TablePanel table = null!;
    private EmoteWheel wheel = null!;
    private readonly DayTally tally = new(services.Catalog.FarmTroubles);
    private readonly ColorRect curtain = new() { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
    private float lifting = 3;
    private Vector2 heading;
    private bool hurrying;
    private bool forgotten;
    private AiSettings told = new();
    private string stood = "";
    private bool reportedMenu;
    private string? placing;
    // Where the mouse last was on the screen, until a gamepad is used instead; what is used or placed then goes to the tile under it.
    private Vector2? pointer;
    private PlacementInfo? held;
    private float heldSeconds;
    private bool opening;
    // Where the area started when the ground just ahead was taken, kept until the farmer walks or turns.
    private (Cell Here, Direction Facing, Cell At)? aside;
    private float useSeconds;
    private bool swinging;
    private float heldSwing;
    private bool charging;
    private bool guarding;
    private OrderWheel orders = null!;
    private bool ended;
    private CharacterCreator? creator;
    private readonly IVitalCues cues = new VitalCues();
    private (DayPhase, Season, Weather, Wind, string, string, bool) sounding;
    private AmbienceScene? scene;
    private int stop;
    private readonly IFlicks flicks = new Flicks();
    // The stick or trigger movement that began a push, which alone of its movements presses anything.
    private InputEvent? flicked;
    private readonly string[] slotActions = [.. Enumerable.Range(1, 12).Select(number => $"slot_{number}")];
    private readonly string[] gestureActions = [.. Enumerable.Range(1, 6).Select(number => $"gesture_{number}")];
    private readonly (string Action, MenuPage Page)[] keyed = [("inventory", MenuPage.Pack), ("character", MenuPage.Self), ("journal", MenuPage.Journal), ("calendar", MenuPage.Calendar), ("map", MenuPage.Map), ("songs", MenuPage.Songs)];

    /// <summary>Gets or sets what returns to the main menu, with why when something went wrong.</summary>
    public Action<string>? Left { get; set; }

    /// <summary>Gets the session being played.</summary>
    public IGameSession Session => session;

    /// <summary>Gets the menus.</summary>
    public GameMenu Menu => menu;

    private PlayerState? Self => session.State?.Players.GetValueOrDefault(session.PlayerId);

    /// <summary>Gets or sets a value indicating whether sound effects play.</summary>
    public bool Effects { get; set; } = true;

    /// <summary>Gets or sets what this machine remembers, which the settings page starts from.</summary>
    public Settings Preferences { get; set; } = new();

    /// <summary>Gets or sets what is told the settings once the player changes them, to be remembered.</summary>
    public Action<Settings>? Configured { get; set; }

    /// <summary>Gets or sets what closes the game for the desktop once the player asks, after it is saved.</summary>
    public Action? Exiting { get; set; }

    /// <summary>Gets or sets whether the tile a held tool would act on is outlined, which the tile marker key switches.</summary>
    public bool Marker { get; set; }

    /// <summary>Gets the words for what the interact key would do right now, or empty. They are not shown, since the key is only tried, but they say what is faced.</summary>
    public string Offered { get; private set; } = "";

    /// <summary>Tells the player something that has gone wrong on this machine.</summary>
    /// <param name="words">What to tell them.</param>
    public void Warn(string words)
        => hud.Toast(words);

    /// <inheritdoc />
    public override void _Ready()
    {
        world = new WorldView(services.Art, services.Catalog, services.Characters) { Bubbles = services.Bubbles, Sounded = services.Sounds.Play, Plotter = state => services.Settlement.Plots(new SimContext(state, services.Catalog, Random.Shared)) };
        world.Stepped = services.Sounds.Footstep;
        AddChild(world);
        AddChild(layer);
        waiting.AddThemeFontOverride("font", services.Art.Lettering(8));
        vignette.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(vignette);
        curtain.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        weather = new WeatherOverlay { Art = services.Art, Thundered = () => services.Sounds.Play("thunder") };
        hud = new Hud(services, session.Send) { MarkerToggled = () => Marker = !Marker, MoveOnAsked = AskToMoveOn };
        dialogue = new DialoguePanel(services, session.Send);
        speech = new SpeechLayer(services);
        dialogue.Replied = speech.Echo;
        menu = new GameMenu(services, session.Send) { IsHost = session.IsHost, IsShared = session.IsShared };
        fishing = new FishingPanel(services.Ui);
        table = new TablePanel(services, session.Send);
        wheel = new EmoteWheel(services.Ui, number => session.Send(new PlayerCommand { Kind = CommandKind.Emote, Number = number }));
        orders = new OrderWheel(services.Ui, number => session.Send(new PlayerCommand { Kind = CommandKind.Order, Number = number }));

        // The curtain hides the world and its weather as they change, never the hud or a page.
        foreach (Control control in (Control[])[weather, curtain, speech, hud, dialogue, table, fishing, wheel, orders, menu])
        {
            layer.AddChild(control);
        }

        waiting.HorizontalAlignment = HorizontalAlignment.Center;
        waiting.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);
        waiting.OffsetTop = 130;
        layer.AddChild(waiting);
        hud.Visible = false;
        menu.Quit = () => Leave("");
        services.Sounds.Muted = !Effects;
        services.Sounds.Ambience = Preferences.Ambience;
        told = Preferences.Ai;
        menu.Exit = () => Exiting?.Invoke();
        menu.Preferences = Preferences with { Music = music, Sounds = Effects };
        menu.Configured = chosen =>
        {
            (music, Effects) = (chosen.Music, chosen.Sounds);
            services.Sounds.Muted = !chosen.Sounds;
            services.Sounds.Ambience = chosen.Ambience;
            Preferences = chosen;
            Configured?.Invoke(chosen);
        };
        menu.Share = (port, password) => session.Share(port, password);
        menu.Unshare = session.Unshare;
        menu.Kick = session.Kick;
        dialogue.Shop = villager =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Shop, villager);
        };
        dialogue.Errand = villager =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Errand, villager);
        };
        dialogue.Songs = () =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Songs);
        };
        dialogue.Post = villager =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Post, villager);
        };
        dialogue.Expedition = villager =>
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            menu.Open(MenuPage.Expedition, villager);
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

        // Taken up once the settings are left, not at every press on the way through the choices.
        if (Preferences.Ai != told && !(menu.IsOpen && menu.Page == MenuPage.Settings))
        {
            told = Preferences.Ai;
            session.Retell(told);
        }

        pending.AddRange(session.Update(seconds));

        if (pending.Count > 200)
        {
            pending.RemoveRange(0, pending.Count - 200);
        }

        if (session.Failure is { } failure)
        {
            Leave(failure);
            return;
        }

        if (session.State is not { } state || Self is not { } self)
        {
            if (session.NeedsCharacter && creator is null)
            {
                Create();
            }

            waiting.Visible = creator is null;
            return;
        }

        // Quick updates can move the player to a map before the message that carries it has arrived.
        if (!state.Maps.TryGetValue(self.Map, out MapState? map))
        {
            return;
        }

        // A shop, chest or board is left behind by whoever is knocked down or carried elsewhere, so its page is shut.
        if ((self.Map != stood || self.Activity == PlayerActivity.Downed) && menu.IsOpen && menu.Page > MenuPage.Map && menu.Page is not (MenuPage.Pause or MenuPage.Multiplayer or MenuPage.Settings or MenuPage.Leave or MenuPage.MoveOn or MenuPage.Agree or MenuPage.Songs or MenuPage.Bottle or MenuPage.Wardrobe))
        {
            menu.Close();
        }

        stood = self.Map;

        waiting.Visible = false;
        hud.Visible = true;

        SimEvent[] events = [.. pending];
        pending.Clear();

        foreach (SimEvent happened in events)
        {
            Handle(happened, self);
        }

        Steer(self, seconds);

        // Asked in the middle of something else, the question waits until the screen is free.
        if (asking is { } question && !menu.IsOpen && self.Conversation is null && self.Activity != PlayerActivity.Downed)
        {
            asking = null;
            menu.Open(MenuPage.Agree, $"{question.Who}|{PhaseAfter(state.Phase, question.Steps).Label}");
        }

        world.Covered = dialogue.Shift;
        world.Kept = hud.Mission;
        hud.Under = dialogue.Covering;
        world.Refresh(state, session.PlayerId, session.MapRevision, stop > 0 && !services.Art.Access.ReducedMotion ? 0 : seconds);
        stop = Math.Max(0, stop - 1);
        Sense(state, self, map, seconds);

        // Only now is the view on the map an arrival's effects belong to.
        foreach (SimEvent happened in events.Where(happened => happened.Kind == SimEventKind.Effect && happened.Map == world.Map))
        {
            world.Spark(happened.Text, happened.X, happened.Y, happened.Value);
            Felt(happened, self);
        }

        tally.Watch(state.World);
        Unveil(seconds);
        bool seated = Seated(state, self);
        if (orders.IsOpen && (menu.IsOpen || self.Conversation is not null))
        {
            orders.Close();
        }

        if (wheel.IsOpen && (menu.IsOpen || self.Conversation is not null))
        {
            wheel.Close();
        }

        bool busy = menu.IsOpen || self.Conversation is not null || fishing.IsPlaying || seated;
        (Cell Cell, string Prompt) nearby = Pick(state, self, map);
        Place(state, self, map, seconds);

        bool aiming = !busy && !self.Afloat && !self.Flying && self.Held is { } held && Aims(held);
        if (Marker && aiming)
        {
            // What is wide shows every tile it would take.
            MapObject thing = new() { Kind = ObjectKind.Placed, Item = self.Held ?? "" };
            world.Highlight(thing.Footing(Aimed(self, map), self.X), thing.Width);
        }
        else
        {
            world.Highlight(null);
        }
        hud.Pad = menu.Pad;
        hud.Aiming = aiming;
        hud.Covered = menu.IsOpen || self.Conversation is not null || seated;
        hud.Paged = menu.IsOpen;
        hud.Talking = !menu.IsOpen && self.Conversation is not null;
        hud.Beside = menu.IsOpen ? menu.Edge : table.Edge;
        // At the game table the hotbar is away anyway, and the timer of a supper goes below the board.
        hud.Raised = !menu.IsOpen && (seated || world.NearsBottom(self));
        fishing.Aside = world.NearsRight(self);
        hud.Reeling = fishing.IsPlaying;
        // Whoever is asleep, knocked down or soaking is offered nothing, since nothing would answer; a line in the water can be drawn in.
        string offered = self.Activity == PlayerActivity.Casting ? "Space: Reel in" : nearby.Prompt;
        Offered = busy || self.Activity is PlayerActivity.Sleeping or PlayerActivity.Downed or PlayerActivity.Soaking ? "" : Buttoned(offered);
        hud.Refresh(state, self);
        table.Typing = hud.IsTyping;
        table.Refresh(state, self);
        // A page can shut itself as it is drawn, which the talk under it has to know of.
        menu.IsShared = session.IsShared;
        menu.Refresh(state, self, session.Status);
        dialogue.Spoken = speech.Tallness;
        dialogue.Beneath = menu.IsOpen;
        dialogue.Refresh(state, self);
        speech.Floor = dialogue.Covering;
        speech.Refresh(state, self, world, !menu.IsOpen, seconds);
        weather.Corner = world.Corner;
        weather.Falling = map.Falling(state.World.Weather, state.AreaOf(self));
        if (map.IsIndoors)
        {
            weather.Dismiss();
        }
        else
        {
            weather.Overhead = state.Overhead;
        }
        // The edges of the screen close in down the mine, and more gently out of doors after dark.
        vignette.Visible = map.Id.IsMine || map.Id.IsVault || world.Night > 0;
        // The wind-up owl's lantern pushes the dark back.
        vignette.Modulate = Colors.White with { A = (map.Id.IsMine ? 1 : map.Id.IsVault ? 0.7f : world.Night * 0.8f) * (state.HasOwl(self) ? 0.35f : 1) };
        services.Sounds.Music(music ? Mood(state, map, state.AreaOf(self)) : "");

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
    public override void _Input(InputEvent @event)
    {
        // Menus take the focus a gamepad needs only while one is in use, which leaves the keys to the game otherwise.
        if (@event is InputEventMouse mouse)
        {
            pointer = mouse.Position;
        }

        if (@event is InputEventJoypadMotion motion)
        {
            flicked = flicks.Read(motion) ? motion : null;
        }

        if (@event is InputEventJoypadButton or InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f })
        {
            menu.Pad = dialogue.Pad = table.Pad = wheel.Pad = orders.Pad = true;
            pointer = null;
        }
        else if (@event is InputEventMouseButton or InputEventKey)
        {
            menu.Pad = dialogue.Pad = table.Pad = wheel.Pad = orders.Pad = false;
        }

        // A box being typed in takes Escape for itself, so it is answered before the box sees it.
        if (@event is InputEventKey && @event.IsActionPressed("menu_close") && Dismiss())
        {
            GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (!ended && session.State is null && @event.IsActionPressed("menu_close"))
        {
            GetViewport().SetInputAsHandled();
            Leave("");
            return;
        }

        if (ended || session.State is not { } state || Self is not { } self || fishing.IsPlaying)
        {
            return;
        }

        // A table takes the sticks a step at a time by itself; everything else answers one push of a stick or trigger once.
        if (@event is InputEventJoypadMotion && @event != flicked && !(Seated(state, self) && !menu.IsOpen))
        {
            return;
        }

        if (orders.IsOpen)
        {
            if (@event is InputEventJoypadButton)
            {
                services.Ui.Navigate(orders, true);
            }

            if (@event.IsActionPressed("menu_close") || @event.IsActionPressed("orders"))
            {
                orders.Close();
            }
            else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.Key1 and <= Key.Key4 } number)
            {
                orders.Pick((int)(number.Keycode - Key.Key1));
            }
            else if (@event is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } && GetViewport().GuiGetFocusOwner() is BaseButton { Disabled: false } focused)
            {
                focused.EmitSignal(BaseButton.SignalName.Pressed);
            }

            if (@event is InputEventKey or InputEventJoypadButton)
            {
                GetViewport().SetInputAsHandled();
            }

            return;
        }

        if (wheel.IsOpen)
        {
            if (@event is InputEventJoypadButton)
            {
                services.Ui.Navigate(wheel, true);
            }

            if (@event.IsActionPressed("menu_close") || @event.IsActionPressed("emote"))
            {
                wheel.Close();
            }
            else if (@event is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.Key1 and <= Key.Key6 } number)
            {
                wheel.Pick((int)(number.Keycode - Key.Key1));
            }
            else if (@event is InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.A } && GetViewport().GuiGetFocusOwner() is BaseButton { Disabled: false } focused)
            {
                focused.EmitSignal(BaseButton.SignalName.Pressed);
            }

            // Nothing else is done while the wheel is up.
            if (@event is InputEventKey or InputEventJoypadButton)
            {
                GetViewport().SetInputAsHandled();
            }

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
                menu.Back();
            }
            else if (self.Conversation is not null)
            {
                session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
            }
            else if (Seated(state, self))
            {
                session.Send(new PlayerCommand { Kind = CommandKind.LeaveTable });
            }
            else if (held is not null)
            {
                Cancel();
            }
            else
            {
                menu.Open(MenuPage.Pause);
            }

            GetViewport().SetInputAsHandled();
            return;
        }

        // What a chat box does not take for itself, a function key, the wheel or a click beside it, is still no order to the game.
        if (hud.IsTyping)
        {
            return;
        }

        if (@event is InputEventJoypadButton { Pressed: true } pad && (menu.IsOpen || self.Conversation is not null))
        {
            if (pad.ButtonIndex == JoyButton.A && GetViewport().GuiGetFocusOwner() is BaseButton { Disabled: false } focused)
            {
                // A box to tick is flipped, which announcing a press would not do.
                if (focused.ToggleMode && focused is CheckBox)
                {
                    focused.ButtonPressed = !focused.ButtonPressed;
                }
                else
                {
                    focused.EmitSignal(BaseButton.SignalName.Pressed);
                }

                GetViewport().SetInputAsHandled();
                return;
            }

            if (menu.IsOpen && pad.ButtonIndex is JoyButton.LeftShoulder or JoyButton.RightShoulder)
            {
                menu.Turn(pad.ButtonIndex == JoyButton.LeftShoulder ? -1 : 1);
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (menu.IsOpen && @event is InputEventKey { Pressed: true, Echo: false, Keycode: >= Key.Key1 and <= Key.Key9 } digit && GetViewport().GuiGetFocusOwner() is not LineEdit && menu.Go((int)(digit.Keycode - Key.Key1)))
        {
            GetViewport().SetInputAsHandled();
            return;
        }

        // At the table the keys move the pieces, and only the pause menu lies over it.
        if (!menu.IsOpen && self.Conversation is null && Seated(state, self))
        {
            if (table.Handle(@event))
            {
                GetViewport().SetInputAsHandled();
            }
            else if (@event.IsActionPressed("chat"))
            {
                hud.OpenChat();
                GetViewport().SetInputAsHandled();
            }
            else if (Numbered(@event, gestureActions) is >= 0 and int gesture)
            {
                session.Send(new PlayerCommand { Kind = CommandKind.Emote, Number = gesture });
            }

            return;
        }

        if (self.Conversation is not null)
        {
            if (!menu.IsOpen && @event is InputEventKey { Pressed: true, Keycode: >= Key.Key1 and <= Key.Key3 } pick)
            {
                dialogue.Choose((int)(pick.Keycode - Key.Key1));
            }
            else if (menu.IsOpen && keyed.Any(pair => pair.Page == menu.Page && @event.IsActionPressed(pair.Action)))
            {
                menu.Close();
                GetViewport().SetInputAsHandled();
            }

            return;
        }

        foreach ((string action, MenuPage page) in keyed)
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

        if (@event.IsActionPressed("move_on"))
        {
            AskToMoveOn();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("mount"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Mount });
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("next_ride"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.PickRide });
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("combat_attire"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Arm });
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("tile_marker"))
        {
            Marker = !Marker;
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("mission"))
        {
            hud.ToggleMission();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("emote"))
        {
            wheel.Open();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("orders"))
        {
            orders.Open();
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("dodge"))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Roll, X = heading.X, Y = heading.Y });
            GetViewport().SetInputAsHandled();
        }
        else if (@event.IsActionPressed("chat"))
        {
            hud.OpenChat();
            GetViewport().SetInputAsHandled();
        }
        // Only an area that is shown takes the keys: indoors, or anywhere it cannot go, they do what they always do.
        else if (held is not null && (@event.IsActionPressed("interact") || @event.IsActionPressed("use_tool")))
        {
            Settle();
        }
        else if (@event.IsActionPressed("use_tool"))
        {
            swinging = true;
            heldSwing = 0;

            if (services.Catalog.WeaponOf(self.Held) is { } weapon && services.Catalog.ClassOf(weapon).Shape == WeaponShape.Guard)
            {
                guarding = true;
                session.Send(new PlayerCommand { Kind = CommandKind.Charge, Number = 1 });
            }
            else
            {
                Use(self);
            }
        }
        else if (@event.IsActionPressed("interact") && state.Maps.TryGetValue(self.Map, out MapState? around))
        {
            Cell target = Pick(state, self, around).Cell;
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
        else if (Numbered(@event, gestureActions) is >= 0 and int wave)
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Emote, Number = wave });
        }
        else if (Numbered(@event, slotActions) is >= 0 and int slot)
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Select, Number = slot });
        }
    }

    private int Numbered(InputEvent input, string[] actions)
    {
        if (input is not (InputEventKey { Echo: false } or InputEventJoypadButton or InputEventMouseButton) || !input.IsPressed())
        {
            return -1;
        }

        InputEvent seen = input is InputEventKey { PhysicalKeycode: Key.None } bare ? new InputEventKey { Pressed = true, PhysicalKeycode = bare.Keycode } : input;
        return Array.FindIndex(actions, action => seen.IsActionPressed(action));
    }

    // What is heard of a blow depends on what the player holds when it lands at their feet.
    private string Flavored(string sound, float heard, PlayerState self)
    {
        if (sound != "hit" || heard > 3.5f || self.Held is not { } held)
        {
            return sound;
        }

        if (services.Catalog.WeaponOf(held) is { } weapon)
        {
            return services.Catalog.ClassOf(weapon).Shape switch
            {
                WeaponShape.Arc or WeaponShape.Thrust or WeaponShape.Flurry or WeaponShape.Spin => "hit_blade",
                WeaponShape.Bolt => "hit_bow",
                _ => "hit_blunt",
            };
        }

        return held.Split('_')[0] switch
        {
            "axe" => "hit_axe",
            "pickaxe" => "hit_pick",
            "hoe" or "scythe" or "net" => "hit_crop",
            _ => "hit_blunt",
        };
    }

    // A blow landing near the player rattles the view and holds it a moment; one that falls on them rattles it harder.
    private void Felt(SimEvent happened, PlayerState self)
    {
        float distance = MathF.Sqrt(((happened.X - self.X) * (happened.X - self.X)) + ((happened.Y - self.Y) * (happened.Y - self.Y)));

        if (happened.Text == "damage" && distance < 4)
        {
            services.Sounds.Play("enemy_hurt", distance);
            stop = 2;
            world.Shake(1, 0.12f);
        }
        else if (happened.Text == "harm" && distance < 2.5f && happened.Value > 0)
        {
            stop = 3;
            world.Shake(3, 0.3f);
        }
    }

    private void Sense(GameState state, PlayerState self, MapState map, float seconds)
    {
        string area = state.AreaOf(self);
        Weather weather = map.IsIndoors ? state.World.Weather : map.Falling(state.World.Weather, area);
        (DayPhase, Season, Weather, Wind, string, string, bool) key = (state.Phase, state.World.Season, weather, state.World.Wind, map.Id, area, map.IsIndoors);

        if (key != sounding)
        {
            sounding = key;
            scene = new AmbienceScene(key.Item1, key.Item2, key.Item3, key.Item4, key.Item5, key.Item6, key.Item7);
        }

        services.Sounds.Ambient(scene, seconds);

        if (cues.Watch(self, state.Minutes, seconds) is { } cue)
        {
            services.Sounds.Play(cue);
        }
    }

    private bool Dismiss()
    {
        if (ended || GetViewport().GuiGetFocusOwner() is not LineEdit || Self is not { } self)
        {
            return false;
        }

        if (hud.IsTyping)
        {
            hud.CloseChat();
        }
        else if (menu.IsOpen)
        {
            menu.Back();
        }
        else if (self.Conversation is not null)
        {
            session.Send(new PlayerCommand { Kind = CommandKind.EndTalk });
        }
        else if (session.State is { } state && Seated(state, self))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.LeaveTable });
        }
        else
        {
            return false;
        }

        return true;
    }

    // A game joined for the first time has no character of this player's: one is made while the connection waits.
    private void Create()
    {
        creator = new CharacterCreator(services, "Farmer", Appearances.Pleasant(Random.Shared, []))
        {
            Done = made =>
            {
                session.Introduce(made);
                creator?.QueueFree();
                creator = null;
            },
            Back = () => Leave(""),
        };
        layer.AddChild(creator);
    }

    private bool Seated(GameState state, PlayerState self)
        => state.Matches.Any(match => match.Holds(self.Id));

    private string Mood(GameState state, MapState map, string area)
        => map.Id.IsMine ? "mine"
            : map.Id.IsBarrow ? "barrow"
            : map.Id.IsVault ? "vault"
            : state.World.Festival.Length > 0 && state.Phase == DayPhase.Evening && area == "settlement" ? "festival"
            : area is "reef" or "volcano" or "arena" ? area
            : area == "cinder" ? "volcano"
            : map.Id == "seacave" ? "mine"
            : state.Phase == DayPhase.Evening ? "night"
            : area is "coast" or "marsh" or "dunes" or "isle" or "frostpeak" or "headland" or "hollow" or "skyholm" ? area
            : area is "corsair" or "mangrove" or "sea" ? "isle"
            : area == "glacier" ? "frostpeak"
            : state.World.Season.ToString().ToLowerInvariant();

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
        bool free = !menu.IsOpen && !wheel.IsOpen && !orders.IsOpen && !hud.IsTyping && self.Conversation is null && !fishing.IsPlaying && !(session.State is { } state && Seated(state, self)) && GetViewport().GuiGetFocusOwner() is not LineEdit;
        Vector2 wanted = free ? Input.GetVector("move_left", "move_right", "move_up", "move_down") : Vector2.Zero;

        // Standing still there is nothing to hurry, so the key alone says nothing.
        bool sprint = wanted != Vector2.Zero && Input.IsActionPressed("sprint");

        if (wanted != heading || sprint != hurrying || forgotten)
        {
            forgotten = false;
            heading = wanted;
            hurrying = sprint;
            session.Send(new PlayerCommand { Kind = CommandKind.Move, X = wanted.X, Y = wanted.Y, Number = sprint ? 1 : 0 });
        }

        // Holding the key keeps swinging, and a weapon held long enough begins its charge, which lets go with the key.
        useSeconds -= seconds;
        swinging &= Input.IsActionPressed("use_tool");
        heldSwing = swinging ? heldSwing + seconds : 0;

        if (!swinging && (charging || guarding))
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Charge, Number = 0 });
            (charging, guarding) = (false, false);
        }

        bool armed = services.Catalog.WeaponOf(self.Held) is not null;

        if (armed && free && swinging && !charging && !guarding && heldSwing >= 0.4f && self.Activity == PlayerActivity.Idle)
        {
            charging = true;
            session.Send(new PlayerCommand { Kind = CommandKind.Charge, Number = 1 });
        }

        // Only a press that reached the world repeats, so holding a click on a button never swings the tool.
        if (free && swinging && !armed && useSeconds <= 0 && self.Activity == PlayerActivity.Idle && self.Held is { } held
            && services.Catalog.Items[held].Kind is ItemKind.Tool && held != "diving_helmet" && !held.StartsWith("rod", StringComparison.Ordinal))
        {
            Use(self);
        }
    }

    // Only what is used on a chosen tile shows which one: weapons swing the way one faces and a line is cast ahead.
    private bool Aims(string held)
        => services.Catalog.Items[held].Kind switch
        {
            ItemKind.Tool => held is "net" or "bow" || services.Catalog.WeaponOf(held) is { Class: "bow" or "crossbow" or "staff" } || held.Split('_')[0] is "hoe" or "watering" or "axe" or "pickaxe",
            ItemKind.Seed or ItemKind.Placeable or ItemKind.Sapling or ItemKind.Painting => true,
            _ => held is "fertilizer" or "mulch" or "bone_meal" or "acorn" or "pinecone" or "bomb" or "slime_jar" or "gold_pan" || held.StartsWith("jar_", StringComparison.Ordinal),
        };

    // A tool works on the tile faced. A blade strikes toward the mouse, an arrow or snowball flies to it, and what is sown or set down goes at the tile under it, as near the farmer as that can be reached. Without a mouse all of them go to the tile faced.
    private void Use(PlayerState self)
    {
        Cell target = session.State?.Maps.GetValueOrDefault(self.Map) is { } map ? Aimed(self, map) : Ahead(self);
        useSeconds = 0.38f;
        session.Send(new PlayerCommand { Kind = CommandKind.Use, X = target.X, Y = target.Y });
    }

    // While a construction's place is chosen, its area is held centered on the mouse, or just ahead of the farmer without one, green where it can go and red where it cannot.
    private void Place(GameState state, PlayerState self, MapState map, float seconds)
    {
        string plot = placing is null ? "" : placing.StartsWith("move:", StringComparison.Ordinal) ? placing[5..] : placing;
        SimContext reading = new(state, services.Catalog, Random.Shared);

        if (placing is null || services.Settlement.AreaSize(reading, plot) is not var (width, height) || map != state.MapOf("settlement") || menu.IsOpen || self.Conversation is not null)
        {
            held = null;
            world.Hold(null);
            return;
        }

        heldSeconds -= seconds;
        Cell here = map.Underfoot(self.X, self.Y);
        Cell ahead = self.Facing switch
        {
            Direction.Left => new Cell(here.X - width, here.Y - (height / 2)),
            Direction.Right => new Cell(here.X + 1, here.Y - (height / 2)),
            Direction.Up => new Cell(here.X - (width / 2), here.Y - height),
            _ => new Cell(here.X - (width / 2), here.Y + 1),
        };

        if (opening)
        {
            opening = false;
            aside = Pointed() is null && Freest(reading, plot, ahead) is { } free && free != ahead ? (here, self.Facing, free) : null;
        }

        if (aside is { } kept && (kept.Here != here || kept.Facing != self.Facing || Pointed() is not null))
        {
            aside = null;
        }

        Cell at = Pointed() is { } pointed
            ? new Cell(pointed.X - (width / 2), pointed.Y - (height / 2))
            : aside?.At ?? ahead;

        if (held is null || held.Area.X != at.X || held.Area.Y != at.Y || heldSeconds <= 0)
        {
            held = services.Settlement.Layout(reading, plot, at);
            heldSeconds = 0.25f;
            world.Hold(held);
        }
    }

    // The free spot nearest to the one asked for that is still on screen, if there is any.
    private Cell? Freest(SimContext reading, string plot, Cell ahead)
        => (from y in Enumerable.Range(-6, 13)
            from x in Enumerable.Range(-10, 21)
            orderby Math.Abs(x) + Math.Abs(y), Math.Abs(y), y, x
            let corner = new Cell(ahead.X + x, ahead.Y + y)
            where services.Settlement.Layout(reading, plot, corner) is { Valid: true }
            select (Cell?)corner).FirstOrDefault();

    private void Settle()
    {
        if (placing is null || held is not { } layout)
        {
            return;
        }

        if (!layout.Valid)
        {
            Refuse("That ground is not free.");
            return;
        }

        bool moving = placing.StartsWith("move:", StringComparison.Ordinal);
        string plot = moving ? placing[5..] : placing;
        session.Send(new PlayerCommand { Kind = moving ? CommandKind.Relocate : CommandKind.Begin, Text = plot, X = layout.Area.X, Y = layout.Area.Y, Other = 1 });
        Cancel(false);
    }

    private void Cancel(bool tell = true)
    {
        placing = null;
        held = null;
        world.Hold(null);

        if (tell)
        {
            session.Send(new PlayerCommand { Kind = CommandKind.Plan });
        }
    }

    private void AskToMoveOn()
    {
        if (!menu.IsOpen && Self is { Conversation: null, Activity: not (PlayerActivity.Downed or PlayerActivity.Sleeping) } && session.State?.Phase.Following is not null)
        {
            menu.Open(MenuPage.MoveOn);
        }
    }

    private DayPhase PhaseAfter(DayPhase phase, int steps)
    {
        for (int step = 0; step < steps && phase.Following is { } next; step++)
        {
            phase = next;
        }

        return phase;
    }

    private Cell? Pointed()
        => pointer is { } at ? new Cell((int)MathF.Floor((world.Corner.X + at.X) / 16), (int)MathF.Floor((world.Corner.Y + at.Y) / 16)) : null;

    private Cell Aimed(PlayerState self, MapState map)
    {
        if (self.Held is not { } held || Pointed() is not { } pointed || !services.Catalog.Items.TryGetValue(held, out ItemInfo? item))
        {
            return Ahead(self);
        }

        Cell here = map.Underfoot(self.X, self.Y);
        string kind = held.Split('_')[0];

        if (services.Catalog.WeaponOf(held) is { Class: "bow" or "crossbow" or "staff" })
        {
            return pointed;
        }

        if (services.Catalog.WeaponOf(held) is not null)
        {
            float dx = pointed.X + 0.5f - self.X;
            float dy = pointed.Y + 0.5f - (self.Y - 0.2f);
            return MathF.Abs(dx) > MathF.Abs(dy) ? new Cell(here.X + (dx < 0 ? -1 : 1), here.Y) : new Cell(here.X, here.Y + (dy < 0 ? -1 : 1));
        }

        if (kind is "sword" or "spear" or "war" or "khopesh" or "obsidian" or "gladius")
        {
            float dx = pointed.X + 0.5f - self.X;
            float dy = pointed.Y + 0.5f - (self.Y - 0.2f);
            return MathF.Abs(dx) > MathF.Abs(dy) ? new Cell(here.X + (dx < 0 ? -1 : 1), here.Y) : new Cell(here.X, here.Y + (dy < 0 ? -1 : 1));
        }

        if (held is "bow" or "snowball" or "wet_sand")
        {
            return pointed;
        }

        return item.Kind is ItemKind.Seed or ItemKind.Placeable or ItemKind.Painting or ItemKind.Sapling or ItemKind.Special ? here.Reaching(pointed) : Ahead(self);
    }

    private Cell Ahead(PlayerState self)
    {
        // A quick update can name a map that has not arrived yet, on which there is nothing to stand behind.
        Cell here = session.State?.Maps.GetValueOrDefault(self.Map) is { } map ? map.Underfoot(self.X, self.Y) : new((int)MathF.Floor(self.X), (int)MathF.Floor(self.Y - 0.1f));
        return self.Facing switch
        {
            Direction.Left => new Cell(here.X - 1, here.Y),
            Direction.Right => new Cell(here.X + 1, here.Y),
            Direction.Up => new Cell(here.X, here.Y - 1),
            _ => new Cell(here.X, here.Y + 1),
        };
    }

    // The tile an interaction without the mouse is meant for, and the words that say so. Prompts name the key that answers them, which on a gamepad is its A button.
    private string Buttoned(string prompt)
        => !menu.Pad ? prompt
            : prompt.StartsWith("E: ", StringComparison.Ordinal) ? "A: " + prompt[3..]
            : prompt.StartsWith("Space: ", StringComparison.Ordinal) ? "X: " + prompt[7..]
            : prompt.StartsWith("H: ", StringComparison.Ordinal) ? "Left stick: " + prompt[3..]
            // A gamepad has no button for one gesture: they are on the wheel.
            : prompt.StartsWith("F5: ", StringComparison.Ordinal) ? "Select: " + prompt[4..]
            : prompt;

    private (Cell Cell, string Prompt) Pick(GameState state, PlayerState self, MapState map)
    {
        // Nothing on the ground is in reach from the air.
        if (self.Flying)
        {
            return (Ahead(self), "H: Set down");
        }

        if (self.Activity == PlayerActivity.Sitting)
        {
            return (self.Seat ?? Ahead(self), "E: Get up");
        }

        if (state.Players.Values.FirstOrDefault(other => other != self && other.Connected && other.Map == self.Map && other.Activity == PlayerActivity.Downed && MathF.Abs(other.X - self.X) < 2 && MathF.Abs(other.Y - self.Y) < 2) is { } fallen)
        {
            return (new Cell((int)fallen.X, (int)fallen.Y), "E: Help " + fallen.Name + " up");
        }

        // From a boat there is little to reach but what floats, and the bank; interacting with anyone ashore only steps out.
        if (self.Afloat)
        {
            return Rowing(state, self, map);
        }

        if (Table(state, self, map) is { } table)
        {
            return table;
        }

        // Only what is faced or stood on gives a hider away, never mere nearness.
        if (state.Seek.Count <= 0 && state.Seek.Hiders.FirstOrDefault(hider => !hider.Found && hider.Map == self.Map
            && MathF.Abs(hider.Spot.X + 0.5f - self.X) <= 2.4f && MathF.Abs(hider.Spot.Y + 0.6f - self.Y) <= 2.4f
            && (Ahead(self) == hider.Spot || map.Anchor(Ahead(self)) == hider.Cover || map.Underfoot(self.X, self.Y) == hider.Spot)) is { } hidden)
        {
            return (hidden.Cover, "E: Found you!");
        }

        VillagerState? near = state.Villagers.Values
            .Where(villager => villager.Arrived && villager.Following is null && villager.Map == self.Map && MathF.Abs(villager.X - self.X) < 1.8f && MathF.Abs(villager.Y - self.Y) < 1.8f
                && state.Supper.Diners.All(diner => diner.Villager != villager.Id))
            .OrderBy(villager => MathF.Abs(villager.X - self.X) + MathF.Abs(villager.Y - self.Y))
            .FirstOrDefault();

        if (near is not null)
        {
            string name = services.Catalog.Villager(near.Id)!.Name;
            return (new Cell((int)MathF.Floor(near.X), (int)MathF.Floor(near.Y)), $"E: {Approach(state, self, near.Id, name)}");
        }

        if (self.Map == "home" && state.World.Children
            .Where(child => !child.Played.Contains(self.Id) && MathF.Abs(child.X - self.X) < 1.8f && MathF.Abs(child.Y - self.Y) < 1.8f)
            .OrderBy(child => MathF.Abs(child.X - self.X) + MathF.Abs(child.Y - self.Y))
            .FirstOrDefault() is { } little)
        {
            return (new Cell((int)little.X, (int)little.Y), little.IsBaby(state.World.Day) ? $"E: Rock {little.Name}" : $"E: Play with {little.Name}");
        }

        if (services.Catalog.Villagers.FirstOrDefault(known => known.Island == self.Map && !state.Villagers[known.Id].Arrived && state.World.Total("outpost_" + self.Map) >= known.IslandLevel - 1
            && map.Places.TryGetValue("res" + (known.IslandLevel - 1), out Cell spot) && MathF.Abs(spot.X + 0.5f - self.X) < 1.8f && MathF.Abs(spot.Y + 0.5f - self.Y) < 1.8f) is { } islander)
        {
            return (map.Places["res" + (islander.IslandLevel - 1)], $"E: {islander.Name}");
        }

        // Whoever faces a shelter's door or hay rack is offered that, however near an animal stands.
        if (state.AreaOf(self) is "settlement" or "coop" or "barn" && !map.Buildings.Any(building => building.Id is "coop" or "barn" && building.Door == Ahead(self)) && map.ObjectAt(Ahead(self)) is not { Item: "hay_rack" } && state.Animals
            .Where(animal => animal.Map == self.Map && MathF.Abs(animal.X - self.X) < 1.8f && MathF.Abs(animal.Y - self.Y) < 1.8f)
            .OrderBy(animal => MathF.Abs(animal.X - self.X) + MathF.Abs(animal.Y - self.Y))
            .FirstOrDefault() is { } beast)
        {
            string deed = beast.Ready ? "Collect from " : self.Held == "sweet_mash" ? "Offer sweet mash to " : beast.Petted ? "Check on " : "Pet ";
            return (new Cell((int)MathF.Floor(beast.X), (int)MathF.Floor(beast.Y)), $"E: {deed}{beast.Name}");
        }

        // Whoever faces the hutch door is offered the door, however many slimes crowd it.
        if (state.AreaOf(self) == "settlement" && !map.Buildings.Any(building => building.Id == "hutch" && building.Door == Ahead(self)) && state.Slimes
            .Where(slime => MathF.Abs(slime.X - self.X) < 1.8f && MathF.Abs(slime.Y - self.Y) < 1.8f)
            .OrderBy(slime => MathF.Abs(slime.X - self.X) + MathF.Abs(slime.Y - self.Y))
            .FirstOrDefault() is { } blob)
        {
            string deed = blob.Ready ? "Collect from the " : "Greet the ";
            return (new Cell((int)MathF.Floor(blob.X), (int)MathF.Floor(blob.Y)), $"E: {deed}{services.Catalog.Slimes.First(known => known.Id == blob.Colour).Name.ToLowerInvariant()}");
        }

        Cell ahead = Ahead(self);
        Cell under = map.Underfoot(self.X, self.Y);
        PetState? pet = state.Pets
            .Where(pet => pet.Map == self.Map && MathF.Abs(pet.X - self.X) < 1.5f && MathF.Abs(pet.Y - self.Y) < 1.5f)
            .OrderBy(pet => MathF.Abs(pet.X - self.X) + MathF.Abs(pet.Y - self.Y))
            .FirstOrDefault();

        foreach (Cell cell in (Cell[])[ahead, under, new(under.X, under.Y - 1), new(under.X - 1, under.Y), new(under.X + 1, under.Y), new(under.X, under.Y + 1)])
        {
            if (Prompt(state, self, map, cell) is { Length: > 0 } prompt)
            {
                return (cell, OnTop(state, self, map, cell) ?? "E: " + prompt);
            }
        }

        // What is held can be handed to a friend standing where there is nothing else.
        foreach (Cell cell in (Cell[])[ahead, under])
        {
            if (Handing(state, self, cell) is { } gift)
            {
                return (cell, gift);
            }
        }

        // So is a friend tagging along, where nothing on their own tile would answer first.
        if (state.Villagers.Values.FirstOrDefault(villager => villager.Arrived && villager.Following is not null && villager.Map == self.Map && MathF.Abs(villager.X - self.X) < 1.8f && MathF.Abs(villager.Y - self.Y) < 1.8f) is { } along
            && Prompt(state, self, map, new Cell((int)MathF.Floor(along.X), (int)MathF.Floor(along.Y))).Length == 0)
        {
            string name = services.Catalog.Villager(along.Id)!.Name;
            Cell there = new((int)MathF.Floor(along.X), (int)MathF.Floor(along.Y));
            return (there, Handing(state, self, there) ?? $"E: {Approach(state, self, along.Id, name)}");
        }

        // A pet is offered only where there is nothing else to do, as it is forever underfoot.
        if (pet is not null)
        {
            Cell there = new((int)MathF.Floor(pet.X), (int)MathF.Floor(pet.Y));
            // A friend on the same tile is handed what is held before any pet is reached.
            return (there, Handing(state, self, there) ?? $"E: {Deed(self, pet)}{pet.Name}");
        }

        // Standing in a ring that has not yet had its dance out of them, unless there is something else to hand.
        if (!self.Mounted && self.RingDay != state.World.Day && map.ObjectAt(ahead) is null or { Kind: ObjectKind.FairyRing } && InRing(map, map.Underfoot(self.X, self.Y)))
        {
            return (ahead, "F5: Dance in the ring");
        }

        (Cell Cell, string Text) offer = (ahead, Shaking(state, map, ahead) is { Length: > 0 } shake ? shake
            : self.Held == "stone" && map.GroundAt(ahead) == Ground.Water && map.ObjectAt(ahead) is null ? "Space: Skip a stone"
            : self.Held == "stone" && map.ObjectAt(ahead) is { Kind: ObjectKind.Placed, Item: "cairn" } pile && pile.Look < services.Catalog.CairnHeight ? "Space: Balance a stone"
            : self.Held == "gold_pan" && Glinting(state, map, ahead) ? "Space: Pan the glinting water"
            : self.Held == "toy_ball" && Fetcher(state, self) ? "Space: Throw the ball"
            : self.Held == "bubble_wand" && map.Id != "tavern_room" ? "Space: Blow bubbles"
            : self.Held == "rowboat" && map.GroundAt(ahead) == Ground.Water ? "Space: Launch the boat"
            : self.Held == "bark_boat" && map.GroundAt(ahead) == Ground.Water && map.ObjectAt(ahead) is null ? "Space: Float your bark boat"
            : Gathering(state, self, map, ahead));

        // The whales are only mentioned where there is nothing nearer to do, as they pass all afternoon.
        if (offer.Text.Length > 0 || map.IsIndoors || self.Mounted)
        {
            return offer;
        }

        return state.Phase == DayPhase.Evening && state.World.Moon == MoonPhase.Full && self.MoonDay != state.World.Day ? (ahead, "F5: Dance in the moonlight")
            : state.Overhead == SkyEvent.Whales && self.WhaleDay != state.World.Day ? (ahead, "F5: Dance for the sky whales")
            : offer;
    }

    private bool InRing(MapState map, Cell feet)
        => Enumerable.Range(-1, 3).Any(y => Enumerable.Range(-1, 3).Any(x => map.ObjectAt(new Cell(feet.X + x, feet.Y + y)) is { Kind: ObjectKind.FairyRing }));

    private (Cell Cell, string Text) Rowing(GameState state, PlayerState self, MapState map)
    {
        Cell ahead = Ahead(self);
        Cell under = map.Underfoot(self.X, self.Y);

        foreach (Cell cell in (Cell[])[ahead, under, new(under.X, under.Y - 1), new(under.X - 1, under.Y), new(under.X + 1, under.Y), new(under.X, under.Y + 1)])
        {
            if (map.ObjectAt(cell) is { } there && (there.Kind == ObjectKind.Forage || (there.Item is { } potted && services.Catalog.Pots.Contains(potted))) && Prompt(state, self, map, cell) is { Length: > 0 } prompt)
            {
                return (cell, "E: " + prompt);
            }
        }

        return (ahead, ahead.X >= 0 && ahead.Y >= 0 && ahead.X < map.Width && ahead.Y < map.Height && map.GroundAt(ahead) != Ground.Water ? "E: Step ashore" : "");
    }

    // Whether there is a dog close enough to run after a ball, and room to throw one.
    private static bool Fetcher(GameState state, PlayerState self)
        => self.Map != "tavern_room" && !state.Pets.Any(pet => pet.Fetching == self.Id)
            && state.Pets.Any(dog => dog.Kind == "dog" && dog.Map == self.Map && dog.Fetching is null && new Vector2(dog.X - self.X, dog.Y - self.Y).Length() < 9);

    private static bool Glinting(GameState state, MapState map, Cell cell)
        => map.GroundAt(cell) == Ground.Water && state.Glints.TryGetValue(map.AreaAt(cell), out ShoalState? glint) && Math.Abs(glint.X - cell.X) <= 1 && Math.Abs(glint.Y - cell.Y) <= 1;

    private string? Handing(GameState state, PlayerState self, Cell cell)
        => self.Held is { } handful && services.Catalog.Items[handful].Stacks
            && state.Players.Values.FirstOrDefault(other => other != self && other.Connected && other.Map == self.Map && other.Activity != PlayerActivity.Downed
                && session.State?.Maps.GetValueOrDefault(other.Map)?.Underfoot(other.X, other.Y) == cell) is { } friend
            ? $"E: Give {services.Catalog.Items[handful].Name.InSentence} to {friend.Name}"
            : null;

    // Whoever is on a seat or a rug is reached before it: a friend who can be handed what is held, then a villager tagging along, then a pet.
    private string? OnTop(GameState state, PlayerState self, MapState map, Cell cell)
    {
        if (map.ObjectAt(cell) is not { Kind: ObjectKind.Placed } under || !(under.Item.IsSeat || (under.Item.IsWalkThrough && services.Catalog.Dyeable.Contains(under.Item))))
        {
            return null;
        }

        if (Handing(state, self, cell) is { } gift)
        {
            return gift;
        }

        bool Within(float x, float y, float reach, float down)
            => MathF.Abs(x - cell.X - 0.5f) < 0.9f && MathF.Abs(y - cell.Y - down) < reach && MathF.Abs(x - self.X) < 2.2f && MathF.Abs(y - self.Y) < 2.2f;

        if (state.Villagers.Values.FirstOrDefault(villager => villager.Arrived && villager.Following is not null && villager.Map == self.Map && Within(villager.X, villager.Y, 1.3f, 0.7f)) is { } along)
        {
            return $"E: {Approach(state, self, along.Id, services.Catalog.Villager(along.Id)!.Name)}";
        }

        return state.Pets.FirstOrDefault(pet => pet.Map == self.Map && Within(pet.X, pet.Y, 1, 0.6f)) is { } found ? $"E: {Deed(self, found)}{found.Name}" : null;
    }

    private string Deed(PlayerState self, PetState pet)
        => !pet.Petted ? "Pet " : pet.Follows == self.Id ? "Send home " : "Call ";

    // Trees and bushes are all about, so only the one faced is offered, and only while it has not been shaken or picked today.
    private string Shaking(GameState state, MapState map, Cell cell)
        => map.ObjectAt(cell) switch
        {
            { Kind: ObjectKind.Tree } tree when tree.Yield != state.World.Day => "E: Shake the tree",
            { Kind: ObjectKind.Bush } bush when bush.Yield != state.World.Day && state.World.Season != Season.Winter => "E: Pick berries",
            _ => "",
        };

    private string Feeder(GameState state, PlayerState self, Cell cell)
    {
        BirdState? bird = state.Birds.FirstOrDefault(perched => perched.Map == self.Map && perched.X == cell.X && perched.Y == cell.Y);

        if (bird is { Watched: false })
        {
            return $"Watch the {services.Catalog.Birds.First(known => known.Id == bird.Kind).Name.ToLowerInvariant()}";
        }

        // Filling is offered only when the feeder will take it: the same food as is in it, and room for more.
        if (self.Held is { } held && services.Catalog.Birds.Any(known => known.Diet.Contains(held)) && (state.Maps[self.Map].ObjectAt(cell) is { } feeder && (feeder.Yield == 0 || (feeder.Text == held && feeder.Yield < 10))))
        {
            return $"Fill the feeder with {services.Catalog.Items[held].Name.InSentence}";
        }

        return bird is null ? "Check the feeder" : bird.Watched ? "" : $"Watch the {services.Catalog.Birds.First(known => known.Id == bird.Kind).Name.ToLowerInvariant()}";
    }

    // What can be taken up from clear ground, offered when there is nothing at all else to do.
    private string Gathering(GameState state, PlayerState self, MapState map, Cell cell)
    {
        if (map.ObjectAt(cell) is not null || map.SoilAt(cell) is not null || map.BuildingAt(cell) is not null)
        {
            return "";
        }

        return map.SnowLies(cell, state.World.Season) && self.Held is null or "snowball" ? "E: Gather snow"
            : map.SandLies(cell, state.World.Season) && self.Held is null or "wet_sand" ? "E: Gather wet sand"
            : "";
    }

    // The diner within reach, one whose dish is carried first, as the host chooses among those at a seat.
    private (Cell Cell, string Prompt)? Table(GameState state, PlayerState self, MapState map)
    {
        if (self.Map != "tavern_room" || !state.Supper.Running)
        {
            return null;
        }

        // What the farmer faces comes first, as the host only serves a seat next to the tile it is used on.
        Cell facing = Ahead(self);
        bool Faced(Cell seat)
            => Math.Abs(seat.X - facing.X) <= 1 && Math.Abs(seat.Y - facing.Y) <= 1;

        (Cell Cell, string Prompt)? table = state.Supper.Diners
            .Select(diner => (Diner: diner, Seat: map.Places["seat_" + diner.Seat]))
            .Where(pair => pair.Diner.Waiting && MathF.Abs(pair.Seat.X + 0.5f - self.X) <= 1.8f && MathF.Abs(pair.Seat.Y + 0.5f - self.Y) <= 1.8f)
            .OrderByDescending(pair => Faced(pair.Seat))
            .ThenByDescending(pair => self.Inventory.CountOf(pair.Diner.Dish) > 0)
            .ThenBy(pair => MathF.Abs(pair.Seat.X + 0.5f - self.X) + MathF.Abs(pair.Seat.Y + 0.5f - self.Y))
            .Select(pair => ((Cell, string)?)(pair.Seat, self.Inventory.CountOf(pair.Diner.Dish) > 0
                ? $"E: Serve {services.Catalog.Items[pair.Diner.Dish].Name} to {pair.Diner.Name}"
                : $"E: {pair.Diner.Name} wants {services.Catalog.Items[pair.Diner.Dish].Name}"))
            .FirstOrDefault();

        return table is { } found && !Faced(found.Cell) && Prompt(state, self, map, facing) is { Length: > 0 } ? null : table;
    }

    // What interacting with a villager would do, which a festival changes.
    private string Approach(GameState state, PlayerState self, string villager, string name)
    {
        ItemInfo? held = self.Held is { } item ? services.Catalog.Items[item] : null;
        WorldFacts world = state.World;

        if (villager == "orrin" && self.Held == "geode")
        {
            return "Crack the geode (25g)";
        }

        if (held is { } wreath && services.Catalog.Wreaths.Contains(wreath.Id) && state.Villagers[villager].Crowned != world.Day)
        {
            return $"Set the wreath on {name}";
        }

        if (world.Festival.Length > 0 && state.Phase == DayPhase.Evening && !world.Attended.Contains(self.Id) && !(self.Key is { } key && world.Attended.Contains(key)))
        {
            if (world.Holiday is null)
            {
                if (held is not { IsGift: true })
                {
                    return $"Celebrate with {name}";
                }
            }
            else if (world.Holiday == "Blossom Dance" && held is not { IsGift: true } && self.Relationships.GetValueOrDefault(villager)?.Hearts >= 4)
            {
                return $"Dance with {name}";
            }

            if (world.Holiday == "Harvest Fair" && held is { Kind: ItemKind.Produce or ItemKind.Artisan or ItemKind.AnimalGood, Price: > 0 })
            {
                return $"Show it to {name}";
            }

            if (world.Holiday == "Lantern Night" && held is { Id: "paper_lantern" })
            {
                return $"Send a lantern up with {name}";
            }

            if (world.Holiday == "Potluck" && held is { Kind: ItemKind.Food } && !world.FestivalClosed && !services.Errands.Awaits(services.Catalog, world, self, villager, held.Id))
            {
                return "Add it to the pot";
            }

            if (world.Holiday == "Gift Exchange" && held is { IsGift: true, Id: not ("bouquet" or "lantern_pendant") } && !services.Errands.Awaits(services.Catalog, world, self, villager, held.Id))
            {
                return $"Trade presents with {name}";
            }

            if (services.Catalog.Gathering(world.Holiday) is { } gathering && !world.FestivalClosed && held is not null && gathering.Accepts(held) && !services.Errands.Awaits(services.Catalog, world, self, villager, held.Id))
            {
                return $"{gathering.Prompt} {name}";
            }
        }

        if (held is { Id: "umbrella" } && services.Catalog.Villager(villager) is { Umbrella: null } && state.Maps[self.Map].Falling(world.Weather, state.AreaOf(self)) is Weather.Rain or Weather.Storm
            && world.Total($"covered_{self.Id}_{villager}") != world.Day)
        {
            return $"Share your umbrella with {name}";
        }

        return held is { IsGift: true } && !services.Errands.Awaits(services.Catalog, world, self, villager, held.Id) && Accepts(world, self, villager, held.Id) ? $"Give to {name}" : $"Talk to {name}";
    }

    // Past a neighbor's presents for the day or week, interacting only talks; courtship tokens are always answered.
    private bool Accepts(WorldFacts world, PlayerState self, string villager, string item)
        => item is "bouquet" or "lantern_pendant" || self.Relationships.GetValueOrDefault(villager) is not { } bond
            || (!bond.GiftedToday && (bond.GiftsThisWeek < 2 || services.Catalog.Villager(villager)!.BornOn(world)));

    private string Vase(PlayerState self, MapObject vase)
    {
        IReadOnlyList<string> blooms = vase.Blooms;
        string name = services.Catalog.Items[vase.Item].Name.InSentence;

        if (self.Held is { } held && services.Catalog.Blooms.ContainsKey(held))
        {
            string flower = services.Catalog.Items[held].Name.InSentence;
            return vase.IsDried ? $"Start afresh with the {flower}" : blooms.Count < services.Catalog.Vases[vase.Item] ? $"Stand the {flower} in the {name}" : "The vase is full";
        }

        if (blooms.Count == 0)
        {
            return $"Look at the {name}";
        }

        // What it makes is said over it, so that a farmer can tell a fine one from a mere bunch.
        string? made = services.Catalog.Arrangements.FirstOrDefault(known => known.Fits(blooms, services.Catalog.Vases[vase.Item], services.Catalog.Blooms))?.Name;
        string deed = vase.IsDried ? "Admire the dried flowers" : "Take a flower out";
        return made is null ? deed : $"{deed} ({made})";
    }

    private string Picnic(PlayerState self, MapObject blanket)
    {
        int laid = blanket.Contents?.Count(dish => dish is not null) ?? 0;

        if (self.Held is { } held && services.Catalog.Items[held].Kind == ItemKind.Food && laid < (blanket.Contents?.Count ?? int.MaxValue))
        {
            return $"Set out the {services.Catalog.Items[held].Name.InSentence}";
        }

        return laid > 0 ? "Sit down to eat" : "Sit down";
    }

    private string Tank(PlayerState self, MapObject tank)
    {
        string name = services.Catalog.Items[tank.Item].Name.InSentence;
        int kept = tank.Contents?.Count(slot => slot is not null) ?? 0;

        if (self.Held is { } held && services.Displays.Houses(services.Catalog, tank.Item, held))
        {
            return kept < (tank.Contents?.Count ?? int.MaxValue) ? $"Add the {services.Catalog.Items[held].Name.InSentence}" : $"The {name} is full";
        }

        return tank.Contents?.LastOrDefault(slot => slot is not null) is { } last ? $"Take out the {services.Catalog.Items[last.Item].Name.InSentence}" : $"Look at the {name}";
    }

    private string Machine(MapObject machine)
    {
        string name = services.Catalog.Items[machine.Item].Name.InSentence;
        bool takes = services.Catalog.Machines.Any(recipe => recipe.Machine == machine.Item && recipe.Input is not null);
        return machine.Making is null ? $"{(takes ? "Load" : "Check")} the {name}" : machine.Age <= 0 ? $"Collect from the {name}" : $"Check the {name}";
    }

    private string Prompt(GameState state, PlayerState self, MapState map, Cell cell)
    {
        if (map.SoilAt(cell) is { Crop: { } crop } soil && soil.Ripe(services.Catalog.Crops[crop]))
        {
            return "Harvest";
        }

        if (map.BuildingAt(cell) is { } building && (building.Id == "dive_raft" || cell.Y == building.Y + building.Height - 1))
        {
            return building.Id switch
            {
                "home" or "greenhouse" => "Enter",
                "merchant" => "Browse the cart",
                "dive_raft" => "Dive to the reef",
                "arena_gate" => state.Villagers["sable"].Arrived ? "Enter the arena" : "Try the gate",
                "caravan" => "Trade at the caravan",
                "shrine" => "Make an offering",
                "barrow" => state.World.Cleared.Contains("barrowdoor") ? "Enter the barrow" : "Try the door",
                "vault_gate" => state.World.Cleared.Contains("vaultdoor") ? "Enter the Undervault" : "Try the hatch",
                "workshop" => "Visit the workshop",
                "work_airship" => "Board at the mast",
                _ when building.Id.StartsWith("work_", StringComparison.Ordinal) => "Look over the machine",
                "hot_spring" => self.Bathed == state.World.Day ? "Soaked enough for today" : "Soak in the spring",
                "bathhouse" => state.Villagers["yarrow"].Arrived ? "Visit the bathhouse" : "",
                "lighthouse" => state.World.BeaconLit ? "The beacon is lit" : state.Phase != DayPhase.Evening ? "Light the beacon in the evening" : "Light the beacon",
                "well" => self.Wished == state.World.Day ? "The well has heard your wish" : state.World.Money < 50 ? "A wish costs 50g" : "Make a wish (50g)",
                "tavern" => state.Supper.Running ? "Join the supper" : state.Villagers["juniper"].Arrived ? "Visit the tavern" : "",
                "coop" or "barn" => self.Held == "hay" ? "Store the hay" : "Enter",
                "hutch" => self.Held == "fiber" ? "Fill the trough" : self.Held?.StartsWith("jar_", StringComparison.Ordinal) == true ? "Let it in" : "Look in on the hutch",
                // A sign that is faced is answered before a fire or a bench beside it.
                _ when building.Id.StartsWith("site_", StringComparison.Ordinal) => "Look at the sign",
                _ => building.Id.StartsWith("house_", StringComparison.Ordinal) ? "Enter" : "",
            };
        }

        if (map.GroundAt(cell) == Ground.Onsen && map.ObjectAt(cell) is null)
        {
            return "Soak in the pool";
        }

        return map.ObjectAt(map.BedAt(cell) ?? cell) switch
        {
            { Kind: ObjectKind.Forage or ObjectKind.Keepsake } => "Pick up",
            { Kind: ObjectKind.RainbowEnd } => "Reach into the light",
            { Kind: ObjectKind.TidePool, Item: "hermit" } when self.Held == "shell" => "Offer the hermit crab your shell",
            { Kind: ObjectKind.TidePool } => "Peer into the pool",
            // Whoever is inside one with their dance still to come is told of that instead.
            { Kind: ObjectKind.FairyRing } => self.RingDay != state.World.Day && InRing(map, map.Underfoot(self.X, self.Y)) ? "" : "Look at the toadstools",
            { Kind: ObjectKind.Bed } => "Sleep",
            { Kind: ObjectKind.Board } => "Read the board",
            { Kind: ObjectKind.Supplies } => "Look in the supply box",
            { Kind: ObjectKind.Figure, Item: "snow_figure", Health: >= 3, Text: { } worn } => $"Take back the {services.Catalog.Items[worn].Name.InSentence}",
            { Kind: ObjectKind.Figure, Item: "snow_figure", Health: >= 3 } => self.Held is { } hat && services.Catalog.Items[hat].Kind == ItemKind.Hat ? "Give it the hat" : "",
            { Kind: ObjectKind.Placed, Item: "scarecrow", Text: { } lent } => $"Take back the {services.Catalog.Items[lent].Name.InSentence}",
            { Kind: ObjectKind.Placed, Item: "scarecrow" } => self.Held is { } spare && services.Catalog.Items[spare].Kind == ItemKind.Hat ? "Give it the hat" : "Change its look",
            { Kind: ObjectKind.Scenery } old when old.Item.StartsWith("relic_", StringComparison.Ordinal) => state.World.Studies.Contains(old.Item["relic_".Length..]) ? "Already sketched" : "Sketch the old machine",
            { Item: "game_table" } => state.Matches.FirstOrDefault(match => match.Map == map.Id && match.Table == cell) switch
            {
                null => "Play a table game",
                { Matched: false } => "Join the game",
                _ => "Table in use",
            },
            { Kind: ObjectKind.Placed, Item: "chest" } => services.Catalog.Dyes.Any(dye => dye.Item == self.Held) ? "Open chest (use to dye it)" : "Open chest",
            { Kind: ObjectKind.Placed } sorter when sorter.Item.IsChest => $"Open the {services.Catalog.Items[sorter.Item].Name.InSentence}",
            { Kind: ObjectKind.Placed, Item: "harvest_golem" } => "See what it gathered",
            { Kind: ObjectKind.Placed, Item: "farm_stand" } => "Stock the stand",
            { Kind: ObjectKind.Placed, Item: "bird_feeder" } => Feeder(state, self, cell),
            { Kind: ObjectKind.Placed, Item: "weathervane" or "whale_vane" } => "Read the vane",
            { Kind: ObjectKind.Placed, Item: "storm_bell" } => self.Held == "skystone" ? "Ring the bell" : "Listen to the sky",
            { Kind: ObjectKind.Scenery, Item: "ferry_post" } => "Ferry",
            { Kind: ObjectKind.Scenery, Item: "caravan_wagon" } => "Caravan",
            { Kind: ObjectKind.Scenery, Item: "lift_balloon" } => "Take the balloon down",
            { Kind: ObjectKind.Placed, Item: "bug_hotel" } => "Peek inside",
            { Kind: ObjectKind.Placed, Item: "easel" } => self.Act == PlayerAct.Painting ? "" : services.Catalog.Views.Any(view => view.Id == map.AreaAt(cell)) ? self.Inventory.CountOf("canvas") > 0 ? "Paint the view" : "Look at the easel (a blank canvas would let you paint)" : "Look at the easel",
            { Kind: ObjectKind.Placed } picture when services.Catalog.Paintings.ContainsKey(picture.Item) => "Look at the painting",
            { Kind: ObjectKind.Placed, Item: "telescope" } => "Look through the telescope and change its look",
            { Kind: ObjectKind.Placed, Item: "grandfather_clock" } => "Read the clock and change its look",
            { Kind: ObjectKind.Placed, Item: "moon_dial" } => "Read the dial",
            { Kind: ObjectKind.Placed, Item: "waystone" } => "Travel",
            { Kind: ObjectKind.Placed, Item: "race_post" } => self.Dash is null ? "Run the course" : "Give up the run",
            { Kind: ObjectKind.Placed, Item: "signpost" } => "Write on the sign",
            { Kind: ObjectKind.Placed } vessel when services.Catalog.Vases.ContainsKey(vessel.Item) && !(services.Catalog.Dyeable.Contains(vessel.Item) && services.Catalog.Dyes.Any(dye => dye.Item == self.Held)) => Vase(self, vessel),
            { Kind: ObjectKind.Placed, Text: { } shown } stand when stand.Item.IsPedestal => $"Take the {services.Catalog.Items[shown].Name.InSentence}",
            { Kind: ObjectKind.Placed } stand when stand.Item.IsPedestal => self.Held is { } held and not ("snowball" or "wet_sand") && services.Catalog.Items[held].Kind != ItemKind.Tool ? $"Show the {services.Catalog.Items[held].Name.InSentence}" : self.Held is null ? "Change its look" : "",
            { Kind: ObjectKind.Placed } ornament when services.Catalog.Looks.ContainsKey(ornament.Item) => "Change its look",
            { Kind: ObjectKind.Placed } woven when services.Catalog.Dyeable.Contains(woven.Item) && !woven.Item.IsSeat => services.Catalog.Dyes.Any(dye => dye.Item == self.Held) ? $"Dye the {services.Catalog.Items[woven.Item].Name.InSentence}" : $"Look at the {services.Catalog.Items[woven.Item].Name.InSentence}",
            { Kind: ObjectKind.Placed, Item: "picnic_blanket" } blanket => Picnic(self, blanket),
            { Kind: ObjectKind.Placed } seat when seat.Item.IsSeat => seat.Item == "hammock" ? "Lie in the hammock" : "Sit down",
            { Kind: ObjectKind.Scenery, Item: "hay_rack" } => self.Held == "hay" ? "Store the hay" : "Look at the hay rack",
            { Kind: ObjectKind.Placed } made when made.Item.IsInstrument => made.Item switch
            {
                "music_box" => "Wind the music box",
                "wind_chime" => "Ring the wind chime",
                "music_stand" => "Sing from the music stand",
                "lute" => "Play the lute",
                _ => $"Play the {services.Catalog.Items[made.Item].Name.InSentence}",
            },
            { Kind: ObjectKind.Placed } tank when tank.Item.IsTank => Tank(self, tank),
            { Kind: ObjectKind.FruitTree, Fruit: > 0 } => "Pick fruit",
            { Kind: ObjectKind.FruitTree, Item: "tea" } => "Check the bush",
            { Kind: ObjectKind.FruitTree } => "Check the tree",
            { Kind: ObjectKind.Placed, Item: "cauldron", Making: null } => "Fill the cauldron",
            { Kind: ObjectKind.Placed, Item: "cauldron", Age: <= 0, Making: { } brewed } => $"Bottle the {services.Catalog.Items[brewed].Name.InSentence}",
            { Kind: ObjectKind.Placed, Item: "cauldron" } => "Watch it bubble",
            { Kind: ObjectKind.Placed } machine when services.Catalog.Machines.Any(recipe => recipe.Machine == machine.Item) => Machine(machine),
            { Kind: ObjectKind.Placed, Item: "campfire" } or { Kind: ObjectKind.Scenery, Item: "fireplace" } when self.Held is { } raw && services.Catalog.Roasts.ContainsKey(raw) => $"Toast the {services.Catalog.Items[raw].Name.InSentence}",
            { Kind: ObjectKind.Placed, Item: "workbench" or "joiner_bench" or "furnace" or "campfire" or "stove" or "oven" } => "Craft",
            { Kind: ObjectKind.Scenery, Item: "fireplace" } => "Craft",
            { Kind: ObjectKind.Scenery, Item: "tavern_counter" } => "Visit the counter",
            { Kind: ObjectKind.Scenery } ship when ship.Item == "ship_berth" || services.Catalog.Islands.Any(island => ship.Item == "ship_" + island.Hull) => "Board",
            { Kind: ObjectKind.Scenery, Item: "camp_site" } => state.World.Total("outpost_" + self.Map) switch { 0 => "Raise a camp", 1 => "Raise a hut", 2 => "Raise a hall", _ => "" },
            { Kind: ObjectKind.Scenery, Item: "merchant_ship" } => "Trade at the ship",
            { Kind: ObjectKind.Scenery, Item: "ship_wreck" } => "Salvage",
            { Kind: ObjectKind.Scenery, Item: "lookout_glass" } => "Look out through the glass",
            { Kind: ObjectKind.Scenery, Item: "war_gong" } => !state.Arena.Running ? "Strike the gong to start a bout" : state.Arena.Fighting ? "" : $"Call the next wave now ({state.Arena.Pot}g stays at stake)",
            { Kind: ObjectKind.Scenery, Item: "prize_chest" } => !state.Arena.Running ? "Look in Sable's strongbox" : state.Arena.Fighting ? "" : state.Arena.Pot > 0 ? $"Take the pot ({state.Arena.Pot}g) and end the bout" : "Call the bout off",
            { Kind: ObjectKind.Obstacle } => "Clear the way",
            { Kind: ObjectKind.LadderDown } => "Climb down",
            { Kind: ObjectKind.Urn } => "Smash",
            { Kind: ObjectKind.Treasure } => "Open",
            _ => "",
        };
    }

    // Only a new day comes up out of the dark. Going from map to map is never hidden: the maps beside a player's are already held, so the next one is there at once.
    private void Unveil(float seconds)
    {
        if (curtain.Visible)
        {
            curtain.Color = curtain.Color with { A = MathF.Max(0, curtain.Color.A - (seconds * lifting)) };
        }

        curtain.Visible = curtain.Color.A > 0;
    }

    // Why what was just tried did nothing, with a soft sound when the words go up, not each time a held key is refused again.
    private void Refuse(string words)
    {
        if (hud.Toast(words))
        {
            services.Sounds.Play("refuse");
        }
    }

    private void Handle(SimEvent happened, PlayerState self)
    {
        bool here = happened.Map.Length == 0 || happened.Map == self.Map;

        switch (happened.Kind)
        {
            case SimEventKind.Sound when here:
                float heard = happened.Map.Length == 0 ? 0 : MathF.Sqrt(((happened.X - self.X) * (happened.X - self.X)) + ((happened.Y - self.Y) * (happened.Y - self.Y)));
                services.Sounds.Play(Flavored(happened.Text, heard, self), heard);
                break;
            case SimEventKind.Chat:
                hud.Toast(happened.Text, true);
                break;
            case SimEventKind.Refused:
                Refuse(happened.Text);
                break;
            case SimEventKind.Trouble:
                Warn(happened.Text);
                break;
            case SimEventKind.Learned:
                hud.Notice(happened.Text);
                break;
            case SimEventKind.ChatHeld:
                hud.Restore(happened.Text);
                break;
            case SimEventKind.DayStarted:
                // The host forgets who was walking overnight, so a key still held is told again.
                forgotten = true;
                menu.Close();

                if (session.State is { } morning)
                {
                    tally.Watch(morning.World);
                }

                hud.Recap(tally.Close());
                // A new day dawns slowly out of the dark.
                curtain.Color = curtain.Color with { A = 1 };
                curtain.Visible = true;
                lifting = 0.9f;
                break;
            case SimEventKind.OpenShop:
                menu.Open(MenuPage.Shop, happened.Text);
                break;
            case SimEventKind.OpenBoard:
                menu.Open(MenuPage.Board);
                break;
            case SimEventKind.OpenTown:
                menu.Open(MenuPage.Town);
                break;
            case SimEventKind.OpenBed:
                menu.Open(MenuPage.Bed);
                break;
            case SimEventKind.OpenSupplies:
                menu.Open(MenuPage.Supplies, happened.Text);
                break;
            case SimEventKind.AskMoveOn:
                asking = (happened.Text, happened.Value);
                break;
            case SimEventKind.MoveOnEnded:
                asking = null;
                menu.Withdraw();
                break;
            case SimEventKind.OpenShrine:
                menu.Open(MenuPage.Shrine);
                break;
            case SimEventKind.OpenVoyage:
                menu.Open(MenuPage.Voyage);
                break;
            case SimEventKind.OpenChart:
                menu.Open(MenuPage.Chart);
                break;
            case SimEventKind.OpenLift:
                menu.Open(MenuPage.Lift);
                break;
            case SimEventKind.OpenResident:
                menu.Open(MenuPage.Resident, happened.Text);
                break;
            case SimEventKind.OpenWorkshop:
                menu.Open(MenuPage.Workshop);
                break;
            case SimEventKind.OpenSite:
                menu.Open(MenuPage.Site, happened.Text);
                break;
            case SimEventKind.OpenStop:
                menu.Open(MenuPage.Stop, happened.Text);
                break;
            case SimEventKind.OpenReading:
                menu.Open(MenuPage.Reading, happened.Text);
                break;
            case SimEventKind.OpenNeeds:
                menu.Open(MenuPage.Needs, happened.Text);
                break;
            case SimEventKind.Place:
                menu.Close();
                placing = happened.Text;
                opening = true;
                heldSeconds = 0;
                break;
            case SimEventKind.OpenChest:
                menu.Open(MenuPage.Chest, "", new Cell((int)happened.X, (int)happened.Y));
                break;
            case SimEventKind.OpenCauldron:
                menu.Open(MenuPage.Cauldron, "", new Cell((int)happened.X, (int)happened.Y));
                break;
            case SimEventKind.OpenPainting:
                menu.Open(MenuPage.Painting, happened.Text);
                break;
            case SimEventKind.OpenSign:
                menu.Open(MenuPage.Sign, "", new Cell((int)happened.X, (int)happened.Y));
                break;
            case SimEventKind.OpenCrafting:
                menu.Open(MenuPage.Craft, happened.Text);
                break;
            case SimEventKind.OpenBottle:
                menu.Open(MenuPage.Bottle, "", new Cell((int)happened.X, 0));
                break;
            case SimEventKind.OpenWaystone:
                menu.Open(MenuPage.Travel, "", new Cell((int)happened.X, (int)happened.Y));
                break;
            case SimEventKind.Emote:
                world.Gesture(happened.Text, happened.Value);
                break;
            case SimEventKind.FishBite:
                menu.Close();
                // A half typed line would take the keys the line in the water is drawn in with.
                hud.CloseChat(true);
                RodInfo rod = services.Catalog.RodOf(self.Held);
                fishing.Start(happened.Value, happened.Chest, (landed, lifted) => session.Send(new PlayerCommand { Kind = CommandKind.FishDone, Number = !landed ? 0 : lifted ? 2 : 1 }), services.Catalog.Fish.FirstOrDefault(known => known.Id == happened.Text)?.Behavior ?? FishBehavior.Steady, rod.Bar + (services.Catalog.Bonus(self, GearEffect.CatchBar) / 100f), rod.Lift);
                break;
        }
    }
}
