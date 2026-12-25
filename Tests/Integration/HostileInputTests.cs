namespace Markwardt.TownSim;

/// <summary>Tests that nothing a machine sends or a file holds, however broken, breaks the game that reads it.</summary>
internal sealed class HostileInputTests(Node testScene) : TestClass(testScene)
{
    private readonly TestServices services = new();
    private TempFolder folder = null!;

    /// <summary>Makes an empty folder.</summary>
    [Setup]
    public void Setup()
        => folder = new TempFolder();

    /// <summary>Removes the folder.</summary>
    [Cleanup]
    public void Cleanup()
        => folder.Dispose();

    /// <summary>A message from a host that does not fit the game held is not taken in, and ends the visit with a reason.</summary>
    [Test]
    public void AClientLeavesAHostThatSendsWhatDoesNotFit()
    {
        TestGame game = new();
        string whole = services.Json.Write(new NetMessage { PlayerId = "ada", State = game.State });
        (string Message, bool Told)[] cases =
        [
            ("""{"Cells":[{"Map":"overworld","Index":-1,"Ground":"Grass"}]}""", true),
            ("""{"Cells":[{"Map":"overworld","Index":99999999,"Ground":"Grass"}]}""", true),
            ("""{"Map":{"Id":"overworld","Width":9,"Height":9}}""", true),
            ("""{"Player":{"Id":"ada","Inventory":[]}}""", true),
            ("""{"State":{},"PlayerId":"ada"}""", true),
            ("""{"Cells":[null]}""", false),
            ("""{"Cells":[{"Map":null,"Index":0,"Ground":"Grass"}]}""", false),
            ("""{"Map":{"Id":null}}""", false),
            ("""{"Player":{"Id":null}}""", false),
            ("""{"Villager":{"Id":null}}""", false),
            ("""{"Events":[null]}""", false),
            ("""{"State":{"Players":null},"PlayerId":"ada"}""", false),
            ("""{"Snapshot":{"Arena":null,"Supper":null,"Matches":null,"Players":null,"Villagers":null,"Enemies":null,"Animals":null,"Slimes":null,"Pets":null,"Critters":null,"Birds":null,"Shoals":null,"Glints":null,"Arrows":null,"Shots":null,"Drops":null,"Bombs":null}}""", false),
        ];

        foreach ((string message, bool told) in cases)
        {
            FakeTransport link = new();
            ClientSession client = new(link, services.Wire, services.Movement, "Ada", "key");
            link.Pending.Add(Data(1, Raw(whole)));
            link.Pending.Add(Data(1, Raw(message)));
            client.Send(new PlayerCommand { Kind = CommandKind.Move, X = 1 });

            Should.NotThrow(() => client.Update(0.1f), message);
            client.State.ShouldNotBeNull(message);
            (client.Failure is not null).ShouldBe(told, message);
        }
    }

    /// <summary>A game edited or damaged so that it could not be played is said to be unreadable, and its file is left as it was.</summary>
    [Test]
    public void ABrokenCampaignIsReportedAndKept()
    {
        TestGame game = new();
        string good = services.Json.Write(game.State);
        SaveStore store = new(services.Json, folder.Data);
        Mock<IStoryDirector.IFactory> directors = new();
        Mock<ITransport.IFactory> transports = new();
        GameLauncher launcher = new(services.Simulations, directors.Object, transports.Object, services.Wire, services.Json, store, services.Movement, folder.Data);
        string path = Path.Combine(folder.Data.Root, "saves", "town.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Action<JsonNode>[] edits =
        [
            root => root["Players"]!["ada"] = null,
            root => root["Players"]!["ada"]!["Id"] = "other",
            root => root["Players"]!["ada"]!["Map"] = null,
            root => root["Players"]!["ada"]!["Selected"] = 40,
            root => root["Players"]!["ada"]!["Inventory"] = null,
            root => root["Players"]!["ada"]!["Inventory"] = new JsonArray(),
            root => root["Players"]!["ada"]!["Inventory"]![0] = new JsonObject { ["Item"] = "moonbeam", ["Count"] = 1 },
            root => root["Players"]!["ada"]!["Hat"] = "moonbeam",
            root => root["Villagers"]!["bram"] = null,
            root => root["Villagers"]!["nobody"] = new JsonObject { ["Id"] = "nobody", ["Map"] = "settlement" },
            root => root["Maps"]!["arena"] = null,
            root => root["Maps"]!["overworld"] = new JsonObject(),
            root => root["Maps"]!["overworld"]!["Tiles"] = "AAAA",
            root => root["Maps"]!["overworld"]!["Width"] = -5,
            root => root["Maps"]!["overworld"]!["Places"] = null,
            root => root["Maps"]!["overworld"]!["Objects"]!["-3"] = new JsonObject { ["Kind"] = "Rock" },
            root => root["Enemies"] = new JsonArray((JsonNode?)null),
            root => root["Arena"] = null,
            root => root["World"]!["Day"] = -100,
        ];

        for (int index = 0; index < edits.Length; index++)
        {
            JsonNode root = JsonNode.Parse(good)!;
            edits[index](root);
            string text = root.ToJsonString();
            File.WriteAllText(path, text);

            (IGameSession? session, string problem) = launcher.Host("town", false, new Settings(), null);

            session.ShouldBeNull($"edit {index}");
            problem.ShouldBe("The save 'town' could not be read.", $"edit {index}");
            launcher.Knows("town", new Settings()).ShouldBeTrue($"edit {index}");
            File.ReadAllText(path).ShouldBe(text, $"edit {index}");
        }

        transports.Assert(factory => factory.Host(24680), Invoked.Never);
    }

    /// <summary>Settings edited to nothing where something is expected read as though left out, and a tool that is none is no tool.</summary>
    [Test]
    public void EditedSettingsStayUsable()
    {
        SettingsStore store = new(services.Json, folder.Data);
        File.WriteAllText(Path.Combine(folder.Data.Root, "settings.json"), """{"Ai":{"Provider":99,"LocalModel":null,"LocalServer":null},"Address":null,"Key":"mine"}""");

        Settings read = store.Load();

        read.Key.ShouldBe("mine");
        read.Address.ShouldBe(new Settings().Address);
        read.Ai.ShouldBe(new AiSettings { Provider = AiProvider.Off });
    }

    /// <summary>What the page of a bed or a supply box asks for is heeded only from beside it, though the page was opened there.</summary>
    [Test]
    public void APageOpenedAtAThingIsHeededOnlyBesideIt()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Cell beside = TestAt.Of("settlement", 20, 20);
        game.Stand(player, beside);
        game.Context.Show(player, new SimEvent { Kind = SimEventKind.OpenBed, Player = player.Id, Map = player.Map, X = beside.X, Y = beside.Y });

        player.X += 12;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Sleep });
        player.Activity.ShouldBe(PlayerActivity.Idle);

        player.X -= 12;
        game.Simulation.Apply(player.Id, new PlayerCommand { Kind = CommandKind.Sleep });
        player.Activity.ShouldBe(PlayerActivity.Sleeping);
    }

    /// <summary>What a screen asks for is heeded only from where it was opened, wherever its keeper has gone.</summary>
    [Test]
    public void AScreenIsHeededOnlyFromWhereItWasOpened()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Cell counter = TestAt.Of("settlement", 20, 20);
        game.World.Works.Add("airship");
        game.Context.Give(player, "parsnip", 2);
        int slot = player.Inventory.FindIndex(stack => stack?.Item == "parsnip");
        (string Screen, SimEventKind Kind, PlayerCommand Command, Func<bool> Done)[] cases =
        [
            ("marigold", SimEventKind.OpenShop, new() { Kind = CommandKind.Sell, Number = slot, Other = 1 }, () => player.Inventory.CountOf("parsnip") == 1),
            ("", SimEventKind.OpenVoyage, new() { Kind = CommandKind.Steer, Text = game.Services.Catalog.Voyages[^1].Id }, () => game.World.Voyage == game.Services.Catalog.Voyages[^1].Id),
            ("", SimEventKind.OpenBoard, new() { Kind = CommandKind.Begin, Text = "tent_rowan" }, () => game.Context.Events.Any(happened => happened.Kind == SimEventKind.Refused)),
        ];

        foreach ((string screen, SimEventKind kind, PlayerCommand command, Func<bool> done) in cases)
        {
            game.Stand(player, counter);
            game.Context.Show(player, new SimEvent { Kind = kind, Player = player.Id, Text = screen });
            game.Context.Events.Clear();

            player.X += 12;
            game.Simulation.Apply(player.Id, command);
            done().ShouldBeFalse(command.Kind.ToString());

            player.X -= 12;
            player.Map = "home";
            game.Simulation.Apply(player.Id, command);
            done().ShouldBeFalse(command.Kind.ToString());
        }

        game.Stand(player, counter);
        game.Context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "marigold" });
        game.Simulation.Apply(player.Id, cases[0].Command);
        player.Inventory.CountOf("parsnip").ShouldBe(1);

        game.Context.Show(player, new SimEvent { Kind = SimEventKind.OpenVoyage, Player = player.Id });
        game.Simulation.Apply(player.Id, cases[1].Command);
        cases[1].Done().ShouldBeTrue();
    }

    /// <summary>A button held down reaches the others only a few times a second.</summary>
    [Test]
    public void AHeldButtonDoesNotBuryTheOtherPlayers()
    {
        TestGame game = new(7, "Ada", "Bo");
        game.World.Projects.Add("stable");
        game.Stand(game.Player, TestAt.Of("settlement", 20, 20));

        for (int press = 0; press < 500; press++)
        {
            game.Send(game.Player, CommandKind.MoveOn, number: press % 2 == 0 ? 1 : 0);
            game.Send(game.Player, CommandKind.Mount);
        }

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Toast).ShouldBeLessThan(20);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Sound).ShouldBeLessThan(20);
    }

    /// <summary>A flood of what is refused is answered with a line for each reason, not one for each try.</summary>
    [Test]
    public void AFloodOfRefusalsIsAnsweredOnce()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState player = game.Player;
        Cell plot = TestAt.Of("settlement", 20, 20);
        game.Clear(game.Farm, plot);
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState();
        game.Hold(player, "pumpkin_seeds");
        game.Context.Events.Clear();

        for (int press = 0; press < 500; press++)
        {
            game.Send(player, CommandKind.Mount);
            game.Send(player, CommandKind.Use, plot);
            game.Send(player, CommandKind.Chat, text: "again");
        }

        string[] told = [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Refused).Select(happened => happened.Text)];
        told.ShouldContain("You have no horse.");
        told.ShouldContain("Pumpkin will not grow in spring.");
        told.Length.ShouldBeLessThan(20);
        told.ShouldBeUnique();
    }

    /// <summary>A machine joining under name after name cannot swell a campaign without end, and those already in it can still come back.</summary>
    [Test]
    public void ACampaignHoldsOnlySoManyCharacters()
    {
        TestGame game = new();
        FakeNetwork network = new();
        HostSession host = new(game.Simulation, new FakeDirector(), network.Host, services.Wire, services.Json, new Mock<ISaveStore>().Object, "town", "Ada", "ada-key");
        NetMessage Greet(string name, string key)
        {
            FakeTransport client = network.Connect();
            client.Send(1, services.Wire.Pack(new NetMessage { Version = HostSession.Version, Name = name, Key = key }));
            host.Update(0.01f);
            NetMessage answer = client.Pending.Where(happened => happened.Kind == TransportEventKind.Data).Select(happened => services.Wire.Unpack(happened.Data, 8_000_000)!).First(message => message.State is not null || message.Rejected is not null);
            client.Dispose();
            network.Host.Pending.Add(new TransportEvent(TransportEventKind.Disconnected, network.Host.Links.Keys.Max(), []));
            host.Update(0.01f);
            return answer;
        }

        for (int number = 0; number < 80; number++)
        {
            Greet($"guest{number}", $"key{number}");
        }

        game.State.Players.Count.ShouldBe(64);
        Greet("one more", "new").Rejected.ShouldBe("This campaign has no room for another farmer.");
        Greet("guest3", "key3").PlayerId.ShouldBe("guest3");
    }

    /// <summary>A connection that never says who it is gives up its place, while one that has asked and is making a character keeps it.</summary>
    [Test]
    public void ASilentConnectionIsLetGo()
    {
        TestGame game = new();
        FakeNetwork network = new();
        HostSession host = new(game.Simulation, new FakeDirector(), network.Host, services.Wire, services.Json, new Mock<ISaveStore>().Object, "town", "Ada", "ada-key");
        FakeTransport mute = network.Connect();
        FakeTransport newcomer = network.Connect();
        newcomer.Send(1, services.Wire.Pack(new NetMessage { Version = HostSession.Version, Key = "new-key" }));

        for (int second = 0; second < 11; second++)
        {
            host.Update(1);
        }

        mute.Links.ShouldBeEmpty();
        newcomer.Links.ShouldNotBeEmpty();

        for (int minute = 0; minute < 16; minute++)
        {
            host.Update(60);
        }

        newcomer.Links.ShouldBeEmpty();
    }

    /// <summary>Real messages bent at random, cut short or filled with noise break neither the host nor a client. HOSTILE_ROUNDS and HOSTILE_SEED make it run longer or elsewhere.</summary>
    [Test]
    [Timeout(600000)]
    public void BentMessagesBreakNeitherSide()
    {
        int rounds = int.TryParse(OS.GetEnvironment("HOSTILE_ROUNDS"), out int asked) ? asked : 400;
        Random random = new(int.TryParse(OS.GetEnvironment("HOSTILE_SEED"), out int seed) ? seed : 11);
        TestGame game = new(7, "Ada");
        FakeNetwork network = new();
        HostSession host = new(game.Simulation, new FakeDirector(), network.Host, services.Wire, services.Json, new Mock<ISaveStore>().Object, "town", "Ada", "ada-key");
        NetMessage[] toHost =
        [
            new() { Version = HostSession.Version, Name = "Bo", Key = "bo-key", Look = Appearances.Farmer(1) },
            new() { Version = HostSession.Version, Key = "bo-key" },
            new() { Command = new PlayerCommand { Kind = CommandKind.Chat, Text = "hello" } },
            new() { Command = new PlayerCommand { Kind = CommandKind.Interact, X = 20, Y = 20, Number = 1, Other = 1, Text = "wood", Target = "bram" } },
        ];
        NetMessage[] toClient =
        [
            new() { PlayerId = "ada", State = game.State },
            new() { Map = game.State.Maps["home"] },
            new() { Cells = [new CellUpdate { Map = "home", Index = 3, Ground = Ground.Floor, Object = new MapObject { Kind = ObjectKind.Rock } }] },
            new() { Player = game.Player },
            new() { Villager = game.State.Villagers["bram"] },
            new() { World = game.World },
            new() { Events = [new SimEvent { Kind = SimEventKind.Toast, Text = "hi" }] },
            new() { Snapshot = new Snapshot { Arena = new(), Supper = new(), Seek = new(), Matches = [], Players = [new Mover { Id = "ada", Map = "home", X = 2, Y = 3 }], Villagers = [], Enemies = [], Animals = [], Slimes = [], Pets = [], Critters = [], Birds = [], Balloons = [], Shoals = [], Glints = [], Arrows = [], Shots = [], Drops = [], Bombs = [] } },
        ];
        string[] hostSamples = [.. toHost.Select(services.Json.Write)];
        string[] clientSamples = [.. toClient.Select(services.Json.Write)];
        FakeTransport? joiner = null;

        for (int round = 0; round < rounds; round++)
        {
            // A greeting is heard once from each machine, so new ones keep turning up.
            if (round % 5 == 0)
            {
                joiner?.Dispose();
                host.Update(0.05f);
                joiner = network.Connect();
            }

            string sent = Bend(hostSamples[random.Next(hostSamples.Length)], random);
            joiner!.Send(1, Spoil(sent, random));
            Should.NotThrow(() => host.Update(0.05f), $"round {round} to the host: {sent}");

            FakeTransport link = new();
            ClientSession client = new(link, services.Wire, services.Movement, "Ada", "key");
            string given = Bend(clientSamples[random.Next(clientSamples.Length)], random);
            link.Pending.Add(Data(1, services.Wire.Pack(toClient[0])));
            link.Pending.Add(Data(1, Spoil(given, random)));
            client.Send(new PlayerCommand { Kind = CommandKind.Move, X = 1 });
            Should.NotThrow(() => client.Update(0.05f), $"round {round} to a client: {(given.Length > 2000 ? given[..2000] : given)}");
        }
    }

    private TransportEvent Data(int peer, byte[] packet)
        => new(TransportEventKind.Data, peer, packet);

    private byte[] Raw(string text)
        => [0, .. Encoding.UTF8.GetBytes(text)];

    // Now and then the packet itself is damaged on the way.
    private byte[] Spoil(string text, Random random)
    {
        byte[] packet = Raw(text);

        switch (random.Next(20))
        {
            case 0:
                return packet[..random.Next(packet.Length)];
            case 1:
                packet[random.Next(packet.Length)] = (byte)random.Next(256);
                return packet;
            case 2:
                byte[] noise = new byte[random.Next(64)];
                random.NextBytes(noise);
                return noise;
            default:
                return packet;
        }
    }

    // Replaces or removes a few things anywhere in a message with what the game would never write there.
    private string Bend(string sample, Random random)
    {
        string[] odd = ["null", "-1", "0", "36", "2147483647", "-2147483648", "1e40", "true", "\"\"", "\"zzz\"", "\"\\u0000\\n[b]\"", "\"HALF\"", "[]", "{}", "[null]", "{\"a\":null}", $"\"{new string('x', 3000)}\""];
        JsonNode root = JsonNode.Parse(sample)!;

        for (int change = random.Next(1, 4); change > 0; change--)
        {
            JsonNode parent = root;

            while (true)
            {
                if (parent is JsonObject holder && holder.Count > 0)
                {
                    string key = holder.ElementAt(random.Next(holder.Count)).Key;

                    if (holder[key] is JsonObject or JsonArray && random.Next(4) != 0)
                    {
                        parent = holder[key]!;
                        continue;
                    }

                    if (random.Next(8) == 0)
                    {
                        holder.Remove(key);
                    }
                    else
                    {
                        holder[key] = JsonNode.Parse(odd[random.Next(odd.Length)]);
                    }
                }
                else if (parent is JsonArray list && list.Count > 0)
                {
                    int at = random.Next(list.Count);

                    if (list[at] is JsonObject or JsonArray && random.Next(4) != 0)
                    {
                        parent = list[at]!;
                        continue;
                    }

                    list[at] = JsonNode.Parse(odd[random.Next(odd.Length)]);
                }

                break;
            }
        }

        // Half a character can only be written into the text itself.
        return root.ToJsonString().Replace("\"HALF\"", "\"\\ud800\"", StringComparison.Ordinal);
    }
}
