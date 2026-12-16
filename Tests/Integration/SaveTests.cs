namespace Markwardt.TownSim;

/// <summary>Tests of saving and loading games and settings in a folder of their own.</summary>
internal sealed class SaveTests(Node testScene) : TestClass(testScene)
{
    private TempFolder folder = null!;
    private GameJson json = null!;
    private SaveStore saves = null!;

    /// <summary>Makes an empty data folder.</summary>
    [Setup]
    public void Setup()
    {
        folder = new TempFolder();
        json = new GameJson();
        saves = new SaveStore(json, folder.Data);
    }

    /// <summary>Removes the folder.</summary>
    [Cleanup]
    public void Cleanup()
        => folder.Dispose();

    /// <summary>A game saved and loaded is the same game, and can be played on.</summary>
    [Test]
    public void AGameSurvivesARoundTrip()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState player = game.Player;
        game.Arrive("rowan");
        game.World.Count("wood", 12);
        game.World.Projects.Add("well");
        game.World.Cleared.Add("log");
        game.World.Requests.Add(new RequestState { Id = 5, Villager = "rowan", Item = "wood", Count = 2 });
        player.Relationship("rowan").Points = 700;
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 14, 34))] = new SoilState { Crop = "parsnip", Days = 2, Watered = true };
        game.State.Maps["home"].Objects.Values.Single(found => found.Contents is not null).Contents![3] = new ItemStack { Item = "coal", Count = 7 };
        game.Services.Actions.Map(game.Context, "mine2");
        game.Services.Actions.Map(game.Context, "house_rowan");
        game.Context.Drop("sap", 2, "forest", 4, 5);

        saves.Save("one", game.State);
        GameState loaded = saves.Load("one")!;

        json.Write(loaded).ShouldBe(json.Write(game.State));
        loaded.MapOf("settlement")!.Soil.Values.ShouldHaveSingleItem().Crop.ShouldBe("parsnip");
        loaded.MapOf("settlement")!.PlaceOf("settlement", "plaza").ShouldBe(TestAt.Of("settlement", 32, 25));
        loaded.Players["ada"].Relationship("rowan").Hearts.ShouldBe(2);
        Directory.GetFiles(Path.Combine(folder.Root, "saves")).ShouldHaveSingleItem().ShouldEndWith("one.json");

        ISimulation simulation = game.Services.Simulations.Create(loaded);
        loaded.Players.Values.ShouldAllBe(someone => !someone.Connected);
        simulation.Join("Ada").Inventory.CountOf("parsnip_seeds").ShouldBe(15);
        simulation.Step(0.1f);
    }

    /// <summary>A golem's basket and the perks of both tiers are saved.</summary>
    [Test]
    public void GolemsAndMasteriesSurviveARoundTrip()
    {
        TestGame game = new();
        Cell post = TestAt.Of("settlement", 15, 34);
        game.Farm.Objects[game.Farm.Index(post)] = new MapObject { Kind = ObjectKind.Placed, Item = "harvest_golem", Health = 1, Contents = [new ItemStack { Item = "parsnip", Count = 4 }, null] };
        game.Player.Perks.Add("grower");
        game.Player.Perks.Add("seedsaver");
        game.World.Count("masteries", 2);

        saves.Save("golem", game.State);
        GameState loaded = saves.Load("golem")!;

        json.Write(loaded).ShouldBe(json.Write(game.State));
        MapObject golem = loaded.MapOf("settlement")!.ObjectAt(post)!;
        golem.Item.ShouldBe("harvest_golem");
        golem.Contents!.Count.ShouldBe(2);
        golem.Contents.CountOf("parsnip").ShouldBe(4);
        loaded.Players["ada"].Perks.ShouldBe(["grower", "seedsaver"], true);
        loaded.World.Total("masteries").ShouldBe(2);
    }

    /// <summary>Loading stands people up from what they were doing, but the fallen stay down.</summary>
    [Test]
    public void LoadingEndsActivities()
    {
        TestGame game = new(7, "Ada", "Bo");
        PlayerState[] players = [.. game.State.Players.Values];
        players[0].Activity = PlayerActivity.Reeling;
        players[0].Hooked = "carp";
        players[0].Conversation = new Conversation();
        players[0].InMenu = true;
        players[1].Activity = PlayerActivity.Downed;

        game.Services.Simulations.Create(game.State);

        players[0].Activity.ShouldBe(PlayerActivity.Idle);
        players[0].Hooked.ShouldBeNull();
        players[0].Conversation.ShouldBeNull();
        players[0].InMenu.ShouldBeFalse();
        players[1].Activity.ShouldBe(PlayerActivity.Downed);
    }

    /// <summary>A new world has every area, a first letter and enemies out in the wild.</summary>
    [Test]
    public void NewWorldsAreComplete()
    {
        TestServices services = new();

        GameState state = services.Simulations.NewWorld(3);

        state.Maps.Keys.ShouldBe(["overworld", "isles", "seacave", "reef", "arena", "tavern_room", "home"], true);
        state.Maps["overworld"].AreaIds.ShouldBe(["settlement", "forest", "river", "ruins", "coast", "highlands", "marsh", "dunes", "frostpeak", "headland", "hollow"], true);
        state.Maps["isles"].AreaIds.ShouldBe(["isle", "volcano"], true);
        state.Villagers.Count.ShouldBe(20);
        state.World.Seed.ShouldBe(3);
        state.World.Money.ShouldBe(0);
        state.World.Mission.ShouldBe(0);
        state.MapOf("settlement")!.Objects.Values.ShouldNotContain(found => found.Kind == ObjectKind.Board);
        state.World.Letters.Count.ShouldBe(1);
        state.Villagers.Values.ShouldNotContain(villager => villager.Arrived);
        state.Enemies.ShouldContain(enemy => enemy.Kind == "golem");
        state.Enemies.ShouldNotContain(enemy => state.AreaOf(enemy) == "settlement");

        ISimulation simulation = services.Simulations.Create(state);
        simulation.Context.State.ShouldBeSameAs(state);
        state.Villagers["rowan"].Schedule.ShouldNotBeEmpty();
    }

    /// <summary>The newest save is listed first and odd names stay inside the folder.</summary>
    [Test]
    public void SavesAreListedByAge()
    {
        saves.List().ShouldBeEmpty();
        GameState state = new() { Maps = { ["settlement"] = new MapState { Id = "settlement", Width = 1, Height = 1, Tiles = new byte[1] } } };
        saves.Save("old", state);
        saves.Save("new/../er", state);
        File.SetLastWriteTimeUtc(Path.Combine(folder.Root, "saves", "old.json"), DateTime.UtcNow.AddDays(-1));

        saves.List().ShouldBe(["new..er", "old"]);
        saves.Load("new/../er").ShouldNotBeNull();
    }

    /// <summary>A missing or damaged save is reported as nothing rather than an error.</summary>
    [Test]
    public void DamagedSavesDoNotThrow()
    {
        saves.Load("absent").ShouldBeNull();
        Directory.CreateDirectory(Path.Combine(folder.Root, "saves"));
        File.WriteAllText(Path.Combine(folder.Root, "saves", "bad.json"), "{ \"World\": ");
        saves.Load("bad").ShouldBeNull();

        foreach (string hollow in (string[])["{}", "{ \"World\": null }", "{ \"Maps\": null }", "null"])
        {
            File.WriteAllText(Path.Combine(folder.Root, "saves", "bad.json"), hollow);
            saves.Load("bad").ShouldBeNull(hollow);
        }
    }

    /// <summary>The save before the latest is kept, and stands in when the latest cannot be read, without showing up as a game of its own.</summary>
    [Test]
    public void TheLastSaveBacksUpTheOneBefore()
    {
        TestGame game = new();
        game.World.Money = 111;
        saves.Save("run", game.State);
        game.World.Money = 222;
        saves.Save("run", game.State);

        saves.List().ShouldBe(["run"]);
        saves.Load("run")!.World.Money.ShouldBe(222);

        File.WriteAllText(Path.Combine(folder.Root, "saves", "run.json"), "{ \"World\": ");

        saves.Load("run")!.World.Money.ShouldBe(111);
    }

    /// <summary>Settings are kept, and defaults are given when there are none or they are damaged.</summary>
    [Test]
    public void SettingsAreRemembered()
    {
        SettingsStore settings = new(json, folder.Data);
        Settings first = settings.Load();
        first.Key.ShouldNotBeEmpty();
        (first with { Key = "" }).ShouldBe(new Settings());
        settings.Load().Key.ShouldBe(first.Key);
        Settings chosen = new() { Key = "mine", Open = false, Music = false, Address = "10.0.0.2", Ai = new AiSettings { Provider = AiProvider.Local } };

        settings.Save(chosen);
        settings.Load().ShouldBe(chosen);

        File.WriteAllText(Path.Combine(folder.Root, "settings.json"), "nonsense");
        (settings.Load() with { Key = "" }).ShouldBe(new Settings());
    }

    /// <summary>Settings written when the name and look were kept with the machine still give up their secret, which holds its characters.</summary>
    [Test]
    public void EarlierSettingsKeepTheSecret()
    {
        File.WriteAllText(Path.Combine(folder.Root, "settings.json"), "{ \"Name\": \"Bo\", \"Look\": null, \"Key\": \"mine\" }");

        new SettingsStore(json, folder.Data).Load().ShouldBe(new Settings { Key = "mine" });
    }

    /// <summary>A member a hand edit left null is read as though it were not there.</summary>
    [Test]
    public void NulledSettingsTakeTheirDefaults()
    {
        File.WriteAllText(Path.Combine(folder.Root, "settings.json"), "{ \"Ai\": null, \"Address\": null, \"Key\": null }");

        Settings read = new SettingsStore(json, folder.Data).Load();

        (read with { Key = "" }).ShouldBe(new Settings());
        read.Key.ShouldNotBeEmpty();
    }

    /// <summary>A damaged settings file is set aside rather than written over, and none is left half written.</summary>
    [Test]
    public void DamagedSettingsAreSetAside()
    {
        SettingsStore settings = new(json, folder.Data);
        string path = Path.Combine(folder.Root, "settings.json");
        File.WriteAllText(path, "nonsense");

        Settings made = settings.Load();

        File.ReadAllText(path + ".damaged").ShouldBe("nonsense");
        settings.Load().Key.ShouldBe(made.Key);
        File.Exists(path + ".tmp").ShouldBeFalse();
    }

    /// <summary>The fingerprint of a character who is about ignores mere movement.</summary>
    [Test]
    public void FingerprintsIgnoreMotion()
    {
        PlayerState player = new() { Id = "a", Connected = true };
        VillagerState villager = new() { Id = "v", Arrived = true };
        string first = json.Fingerprint(player);
        string second = json.Fingerprint(villager);

        player.X = 5;
        player.Facing = Direction.Up;
        player.Invulnerable = 2;
        player.Sprinting = true;
        villager.Y = 9;
        villager.BubbleSeconds = 3;
        json.Fingerprint(player).ShouldBe(first);
        json.Fingerprint(villager).ShouldBe(second);

        player.Energy = 1;
        json.Fingerprint(player).ShouldNotBe(first);
        json.Write(player).ShouldContain("\"X\":5");

        // Nothing else tells where one who is not about has been put, so it is a change like any other.
        player.Connected = false;
        villager.Arrived = false;
        first = json.Fingerprint(player);
        second = json.Fingerprint(villager);
        player.X = 6;
        villager.Y = 10;
        json.Fingerprint(player).ShouldNotBe(first);
        json.Fingerprint(villager).ShouldNotBe(second);
        Should.Throw<JsonException>(() => json.Read<GameState>("null"));
    }
}
