namespace Markwardt.TownSim;

/// <summary>One seeded run of random use of a game screen, over a game played at random underneath it.</summary>
internal sealed class ScreenFuzz : IDisposable
{
    private readonly ScreenServices screens;
    private readonly Node scene;
    private readonly Random random;
    private readonly SoakWorld world;
    private readonly FakeSession session = new() { PlayerId = "ada", IsHost = true, IsShared = true };
    private readonly ErrorCatcher errors = new();
    private readonly Dictionary<string, string> faults = [];
    private readonly Queue<string> trail = new();
    private readonly List<string> left = [];
    private GameScreen screen = null!;
    private InputDice dice = null!;
    private int step;
    private int days;

    /// <summary>Makes a run.</summary>
    /// <param name="screens">What screens draw on.</param>
    /// <param name="scene">Where the screen is shown.</param>
    /// <param name="seed">The seed of every choice.</param>
    public ScreenFuzz(ScreenServices screens, Node scene, int seed)
    {
        this.screens = screens;
        this.scene = scene;
        random = new(seed);
        world = new SoakWorld(seed);
        session.IsHost = session.IsShared = seed % 2 == 1;
    }

    /// <summary>Gets what was found wrong, the first time each fault showed.</summary>
    public IReadOnlyList<string> Faults => [.. faults.Values];

    private GameMenu Menu => screen.Menu;

    private Hud Hud => screen.All<Hud>().Single();

    private FishingPanel Fishing => screen.All<FishingPanel>().Single();

    private DialoguePanel Dialogue => screen.All<DialoguePanel>().Single();

    private PlayerState Self => world.Game.Players[session.PlayerId];

    private bool Seated => world.Game.Matches.Any(match => match.Holds(session.PlayerId));

    private Control? Focus => scene.GetViewport().GuiGetFocusOwner();

    /// <summary>Uses the screen at random for a while.</summary>
    /// <param name="steps">How many things are done.</param>
    /// <returns>A task for the run.</returns>
    public async Task Play(int steps)
    {
        await scene.Frames();
        double nodes = Performance.GetMonitor(Performance.Monitor.ObjectNodeCount);
        double orphans = Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount);
        session.State = world.Game;
        screen = new GameScreen(screens, session, true) { Left = left.Add };
        scene.AddChild(screen);
        screen.SetProcess(false);
        dice = new InputDice(random, screen);
        await scene.Frames();
        errors.Clear();

        for (step = 0; step < steps && left.Count == 0; step++)
        {
            await Once();

            if (step % 60 == 59)
            {
                await Escape();
                Weigh(orphans);
            }

            if (faults.Count > 8)
            {
                break;
            }
        }

        // Quitting from the pause menu is one of the things that can be pressed, after which a new screen is shown.
        dice.LetGo();
        screen.QueueFree();
        await scene.Frames(3);
        double after = Performance.GetMonitor(Performance.Monitor.ObjectNodeCount);
        double astray = Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount);

        if (after > nodes || astray > orphans)
        {
            Fault("leak", $"the screen left {after - nodes} nodes behind, {astray - orphans} of them outside the tree");
        }

        Heed();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        world.Dispose();
    }

    private async Task Once()
    {
        bool covered = Menu.IsOpen || Hud.IsTyping;

        try
        {
            Note(Act());
            Deliver();
            screen._Process(0.05);
            Misdirected(covered);

            // A screen that has been quit draws nothing more.
            if (left.Count == 0)
            {
                Stale();
            }

            Answer();
        }
        catch (Exception failure)
        {
            Fault(failure.GetType().Name + failure.StackTrace?.Split('\n').FirstOrDefault(), $"threw: {failure}");
        }

        await scene.Frames(1);
        Heed();
        Focused();

        // A screen that was quit is taken up again with a new one, as from the title screen.
        if (left.Count > 0)
        {
            left.Clear();
            dice.LetGo();
            screen.QueueFree();
            screen = new GameScreen(screens, session, true) { Left = left.Add };
            scene.AddChild(screen);
            screen.SetProcess(false);
            dice = new InputDice(random, screen);
            session.Sent.Clear();
        }
    }

    private string Act()
    {
        int roll = random.Next(100);

        if (roll < 66)
        {
            return dice.Roll();
        }

        if (roll < 80)
        {
            world.Step();
            session.MapRevision++;
            return "the others play";
        }

        if (roll < 88)
        {
            return Page();
        }

        if (roll < 94)
        {
            return Befall();
        }

        return Vanish();
    }

    // The host's answer to something that opens a page, asked for or not.
    private string Page()
    {
        GameState state = world.Game;
        MapState map = state.Maps[Self.Map];
        SimEventKind kind = Any<SimEventKind>([SimEventKind.OpenShop, SimEventKind.OpenShop, SimEventKind.OpenBoard, SimEventKind.OpenShrine, SimEventKind.OpenMail, SimEventKind.OpenChest, SimEventKind.OpenChest, SimEventKind.OpenCauldron, SimEventKind.OpenSign, SimEventKind.OpenCrafting, SimEventKind.OpenBottle, SimEventKind.OpenWaystone, SimEventKind.Toast, SimEventKind.Announce, SimEventKind.Chat, SimEventKind.ChatHeld]);
        string text = kind == SimEventKind.OpenShop ? Any<string>(["merchant", "caravan", .. screens.Catalog.Villagers.Select(villager => villager.Id)]) : "Hear this, everyone on the farm and well beyond it.";
        Cell cell = default;
        string? wanted = kind switch { SimEventKind.OpenChest => "chest", SimEventKind.OpenCauldron => "cauldron", SimEventKind.OpenSign => "signpost", SimEventKind.OpenWaystone => "waystone", _ => null };

        if (wanted is not null)
        {
            List<int> found = [.. map.Objects.Where(pair => pair.Value.Item == wanted || (wanted == "chest" && pair.Value.Contents is not null)).Select(pair => pair.Key).Order()];

            if (found.Count == 0)
            {
                int put = map.Index(new Cell(random.Next(map.Width), random.Next(map.Height)));
                map.Objects[put] = new MapObject { Kind = ObjectKind.Placed, Item = wanted, Contents = wanted == "chest" ? [.. new ItemStack?[36]] : null };
                found = [put];
                session.MapRevision++;
            }

            cell = map.CellAt(Any(found));
        }
        else if (kind == SimEventKind.OpenBottle)
        {
            cell = new Cell(random.Next(screens.Catalog.Bottles.Count), 0);
        }

        session.Pending.Add(new SimEvent { Kind = kind, Text = text, X = cell.X, Y = cell.Y });
        return $"the host says {kind} {(kind == SimEventKind.OpenShop ? text : "")}";
    }

    // Something that befalls this player, whatever they are doing.
    private string Befall()
    {
        GameState state = world.Game;
        PlayerState self = Self;

        switch (random.Next(8))
        {
            case 0:
                string villager = Any(screens.Catalog.Villagers).Id;
                // Whoever is knocked down has no talk, as the rules end it.
                if (self.Activity == PlayerActivity.Downed)
                {
                    return "nothing";
                }

                self.Conversation = new Conversation { Villager = villager, Ticket = step, Thinking = random.Next(4) == 0, Line = "What a day it is, and how long a line can a neighbor say before the box must scroll?", Choices = [.. Enumerable.Range(0, random.Next(4)).Select(number => "Answer number " + number)] };
                return "a talk with " + villager;
            case 1:
                self.Conversation = null;
                return "the talk ends";
            case 2:
                self.Activity = self.Activity == PlayerActivity.Downed || Seated ? PlayerActivity.Idle : PlayerActivity.Downed;
                self.Conversation = self.Activity == PlayerActivity.Downed ? null : self.Conversation;
                return "knocked down or got up";
            case 3:
                string map = Any<string>(["settlement", "home", "forest", "river", "coast", "settlement"]);
                self.Map = map;
                self.X = 5.5f;
                self.Y = 6.6f;
                session.MapRevision++;
                return "carried to " + map;
            case 4:
                self.Activity = PlayerActivity.Reeling;
                session.Pending.Add(new SimEvent { Kind = SimEventKind.FishBite, Value = random.Next(10, 95), Chest = random.Next(2) == 0 });
                return "a bite";
            case 5 when self.Activity != PlayerActivity.Downed:
                state.Matches.RemoveAll(match => match.Holds(self.Id));
                state.Matches.Add(new MatchState { Map = self.Map, Table = new Cell(1, 1), Player = self.Id, Neighbor = random.Next(2) == 0 ? "house" : null, Turn = 1 });
                return "sat at a table";
            case 6:
                state.Matches.RemoveAll(match => match.Holds(self.Id));
                return "the table is cleared";
            default:
                if (random.Next(4) > 0)
                {
                    return "nothing";
                }

                world.Sleep(days++);
                session.MapRevision++;
                return "the day ends";
        }
    }

    // What a page lists goes away under the hand.
    private string Vanish()
    {
        GameState state = world.Game;
        PlayerState self = Self;

        switch (random.Next(8))
        {
            case 0:
                for (int slot = 0; slot < self.Inventory.Count; slot++)
                {
                    if (random.Next(2) == 0)
                    {
                        self.Inventory[slot] = null;
                    }
                }

                return "half the pack goes";
            case 1:
                state.World.Requests.Clear();
                state.World.Order = null;
                return "the board is cleared";
            case 2:
                state.World.Letters.Clear();
                return "the letters go";
            case 3:
                state.World.Money = random.Next(2) == 0 ? 0 : 1_000_000;
                return $"the purse is {state.World.Money}g";
            case 4:
                MapState map = state.Maps[self.Map];

                foreach (int index in map.Objects.Where(pair => pair.Value.Contents is not null || pair.Value.Item is "cauldron" or "signpost" or "waystone").Select(pair => pair.Key).ToList())
                {
                    map.Objects.Remove(index);
                }

                session.MapRevision++;
                return "the chests and posts here are gone";
            case 5:
                state.Pets.Clear();
                state.Animals.Clear();
                state.Slimes.Clear();
                return "the beasts are gone";
            case 6:
                foreach (PlayerState other in state.Players.Values.Where(other => other != self))
                {
                    other.Connected = !other.Connected;
                }

                return "friends come or go";
            default:
                world.Return(Any<string>(["Ada", "Bo", "Cy"]));
                return "a friend joins";
        }
    }

    // The host's side: what happened is told, and a player who the play had leave is taken back.
    private void Deliver()
    {
        if (!Self.Connected)
        {
            world.Return("Ada");
        }

        session.State = world.Game;
        session.Pending.AddRange(world.Happened.Where(happened => happened.Player is null || happened.Player == session.PlayerId));
        world.Happened.Clear();
    }

    private void Answer()
    {
        List<PlayerCommand> sent = [.. session.Sent];
        session.Sent.Clear();

        foreach (PlayerCommand command in sent)
        {
            world.Apply(session.PlayerId, command);
            session.MapRevision++;
        }
    }

    // What is pressed with a page or a chat line over the game is not also an order to the farmer.
    private void Misdirected(bool covered)
    {
        if (!covered || !(Menu.IsOpen || Hud.IsTyping))
        {
            return;
        }

        foreach (PlayerCommand command in session.Sent.Where(command => command.Kind is CommandKind.Use or CommandKind.Interact or CommandKind.Mount || (command.Kind == CommandKind.Move && (command.X != 0 || command.Y != 0))))
        {
            Fault("both " + command.Kind, $"{command.Kind} was sent with {(Menu.IsOpen ? "the " + Menu.Page + " page" : "the chat line")} open");
        }
    }

    // A page must show what a page opened this moment would.
    private void Stale()
    {
        if (!Menu.IsOpen || Menu.Page is MenuPage.Wardrobe or MenuPage.Sign || random.Next(3) > 0 || screen.Session.State is not { } state || !state.Maps.ContainsKey(Self.Map))
        {
            return;
        }

        // The copy takes the focus for itself as it is drawn, which is handed back once it is gone.
        Control? held = Focus;
        GameMenu fresh = new(screens, _ => { }) { IsHost = session.IsHost, IsShared = session.IsShared, Hearing = Menu.Hearing };
        screen.AddChild(fresh);
        fresh.Open(Menu.Page, (string)Held("villager").GetValue(Menu)!, (Cell)Held("chest").GetValue(Menu)!);
        fresh.Pad = Menu.Pad;
        Held("picked").SetValue(fresh, Held("picked").GetValue(Menu));
        Held("pickedItem").SetValue(fresh, Held("pickedItem").GetValue(Menu));
        Held("made").SetValue(fresh, Held("made").GetValue(Menu));
        ((List<string>)Held("pot").GetValue(fresh)!).AddRange((List<string>)Held("pot").GetValue(Menu)!);
        fresh.Refresh(state, Self, session.Status);

        if (fresh.IsOpen)
        {
            List<string> shown = Told(Menu);
            List<string> due = Told(fresh);

            if (!shown.SequenceEqual(due))
            {
                int at = Enumerable.Range(0, Math.Max(shown.Count, due.Count)).First(index => index >= shown.Count || index >= due.Count || shown[index] != due[index]);
                Fault("stale " + Menu.Page, $"the {Menu.Page} page shows '{(at < shown.Count ? shown[at] : "no more")}' where it should show '{(at < due.Count ? due[at] : "no more")}'");
            }
        }

        screen.RemoveChild(fresh);
        fresh.QueueFree();
        held?.GrabFocus();
    }

    private FieldInfo Held(string name)
        => typeof(GameMenu).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!;

    private List<string> Told(GameMenu menu)
        => [.. menu.All<Control>()
            .Where(control => control is Label or BaseButton or TextureRect && control.GetParent() is not ScrollBar && Shown(control, menu))
            .Select(control => control switch
            {
                Label label => label.Text,
                Button button => $"[{button.Text}{(button.Disabled ? " (disabled)" : "")}] {button.TooltipText}",
                TextureRect picture => picture.Texture is AtlasTexture atlas ? atlas.Region.ToString() : "picture",
                _ => control.GetType().Name,
            })];

    private bool Shown(Control control, Control root)
    {
        for (Node? at = control; at is Control part && part != root; at = at.GetParent())
        {
            if (!part.Visible || part is FocusHint)
            {
                return false;
            }
        }

        return true;
    }

    // Whoever plays with a gamepad always has something under their hand, and nothing out of sight ever does.
    private void Focused()
    {
        Control? owner = Focus;

        if (owner is not null && !owner.IsVisibleInTree())
        {
            Fault("hidden focus", $"the focus is on a hidden {owner.GetType().Name}");
        }

        if (Hud.IsTyping)
        {
            return;
        }

        Control? panel = Menu.IsOpen ? Menu : Dialogue.Visible ? Dialogue : null;

        if (panel is null)
        {
            if (owner is not null)
            {
                Fault("focus left " + owner.GetType().Name, $"nothing is open, yet the keys still go to a {owner.GetType().Name} '{(owner as Button)?.Text}'");
            }

            return;
        }

        if (Menu.Pad && Self.Activity != PlayerActivity.Reeling && !Fishing.IsPlaying && panel.All<BaseButton>().Any(button => button.IsVisibleInTree()) && (owner is null || !panel.IsAncestorOf(owner)))
        {
            Fault($"lost focus {(Menu.IsOpen ? Menu.Page.ToString() : "talk")}", $"a gamepad is in hand and the {(Menu.IsOpen ? Menu.Page + " page" : "talk")} is open, but the focus is {(owner is null ? "nowhere" : $"on a {owner.GetType().Name} outside it")}");
        }
    }

    // Whatever is open can be got out of.
    private async Task Escape()
    {
        dice.LetGo();
        bool pad = random.Next(2) == 0;

        for (int press = 0; press < 8; press++)
        {
            for (int frame = 0; frame < 2000 && Fishing.IsPlaying; frame++)
            {
                Fishing._Process(0.05);
            }

            if (!Menu.IsOpen && !Hud.IsTyping && Self.Conversation is null && !Seated && !Fishing.IsPlaying)
            {
                return;
            }

            Note(pad ? dice.Pad(JoyButton.B, false) : dice.Type(Key.Escape, false));
            Deliver();
            screen._Process(0.05);
            Answer();
            await scene.Frames(1);
            Heed();
        }

        if (left.Count == 0)
        {
            Fault("stuck " + (Menu.IsOpen ? Menu.Page.ToString() : Hud.IsTyping ? "chat" : Seated ? "table" : "talk"), $"eight presses of {(pad ? "B" : "Escape")} did not get out: menu {(Menu.IsOpen ? Menu.Page.ToString() : "closed")}, chat {Hud.IsTyping}, talk {Self.Conversation?.Villager}, table {Seated}, focus {Focus?.GetType().Name}");
        }
    }

    // Panels are rebuilt as they change, and whatever they held before has to go.
    private void Weigh(double orphans)
    {
        double astray = Performance.GetMonitor(Performance.Monitor.ObjectOrphanNodeCount) - orphans;

        if (astray > 0)
        {
            Fault("orphans", $"{astray} nodes are outside the tree");
        }

        int hud = Hud.All<Node>().Count();
        int talk = Dialogue.All<Node>().Count();

        if (hud > 400 || talk > 120)
        {
            Fault("growing", $"the hud holds {hud} nodes and the talk {talk}");
        }
    }

    private void Heed()
    {
        foreach (string error in errors.Errors)
        {
            Fault("error " + error.Split('\n')[0], error);
        }

        errors.Clear();
    }

    private void Note(string what)
    {
        trail.Enqueue($"{step}: {what}");

        while (trail.Count > 25)
        {
            trail.Dequeue();
        }
    }

    private void Fault(string key, string what)
        => faults.TryAdd(key, $"{what}\n  after {string.Join("; ", trail)}");

    private T Any<T>(IReadOnlyList<T> list)
        => list[random.Next(list.Count)];
}
