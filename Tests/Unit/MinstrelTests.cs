namespace Markwardt.TownSim;

/// <summary>Tests of Lark, the minstrel who comes once there is a tavern to sing in, and of the songs taught.</summary>
internal sealed class MinstrelTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Both an innkeeper and a tavern are needed.</summary>
    [Test]
    public void TheyComeToATavern()
    {
        game.World.Projects.Add("tavern");
        game.Services.Settlement.IsEligible(game.Context, "lark").ShouldBeFalse();
        game.Arrive("juniper");
        game.Services.Settlement.IsEligible(game.Context, "lark").ShouldBeTrue();
        game.World.Projects.Remove("tavern");
        game.Services.Settlement.IsEligible(game.Context, "lark").ShouldBeFalse();
    }

    /// <summary>A save from before the minstrel gains them, their places and a cleared plot to camp on.</summary>
    [Test]
    public void AnOlderSaveGainsThem()
    {
        GameState state = game.Services.Simulations.NewWorld(5);
        MapState farm = state.Maps["settlement"];
        Cell door = game.Services.Generator.DoorOf("lark");
        state.Villagers.Remove("lark");
        farm.Places.Remove("door_lark");
        farm.Places.Remove("work_lark");
        farm.Objects[farm.Index(door)] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };

        game.Services.Upgrade.Apply(state);

        state.Villagers["lark"].Arrived.ShouldBeFalse();
        farm.Places.ShouldContainKey("door_lark");
        farm.Places.ShouldContainKey("work_lark");
        farm.ObjectAt(door).ShouldBeNull();
    }

    /// <summary>Whatever the seed, the house stands clear of the others and can be walked to once wild growth is cleared.</summary>
    [Test]
    public void TheHouseCanAlwaysBeReached()
    {
        IMapGenerator generator = game.Services.Generator;
        Pathfinder pathfinder = new();
        BuildingState theirs = generator.House("house_lark", "house_lark", 3, generator.DoorOf("lark"));

        for (int seed = 0; seed < 100; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in from y in Enumerable.Range(theirs.Y, theirs.Height + 1) from x in Enumerable.Range(theirs.X, theirs.Width) select new Cell(x, y))
            {
                map.GroundAt(cell).ShouldBe(Ground.Grass, $"seed {seed} {cell}");
            }

            foreach (VillagerInfo info in game.Services.Catalog.Villagers)
            {
                map.Buildings.Add(generator.House("house_" + info.Id, "house_" + info.Id, 3, generator.DoorOf(info.Id)));
            }

            foreach (int index in map.Objects.Where(pair => pair.Value.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Bush or ObjectKind.Weed).Select(pair => pair.Key).ToList())
            {
                map.Objects.Remove(index);
            }

            map.Buildings.Where(building => building.Id != theirs.Id).ShouldAllBe(building => building.X >= theirs.X + theirs.Width || building.X + building.Width <= theirs.X
                || building.Y >= theirs.Y + theirs.Height || building.Y + building.Height <= theirs.Y, $"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["door_lark"]).ShouldNotBeEmpty($"seed {seed}");
            pathfinder.Find(map, map.Places["plaza"], map.Places["work_lark"]).ShouldNotBeEmpty($"seed {seed}");
        }
    }

    /// <summary>One song is taught at each talk, as far as the friendship has come, and each only once.</summary>
    [Test]
    public void SongsAreTaughtOneAtATime()
    {
        Cell cell = game.Meet(player, "lark");

        Talk(cell);
        player.Songs.ShouldBeEmpty();

        player.Relationship("lark").Points = 750;
        Talk(cell);
        player.Songs.ShouldBe(["homeward"]);
        Talk(cell);
        Talk(cell);
        Talk(cell);
        player.Songs.ShouldBe(["homeward", "strider", "furrow"], ignoreOrder: true);
        game.Messages.ShouldContain("Lark teaches you the Homeward Tune. Play it from your songs (N, or the journal).");

        player.Relationship("lark").Points = 2500;
        Talk(cell);
        Talk(cell);
        Talk(cell);
        player.Songs.Count.ShouldBe(game.Services.Catalog.Songs.Count);
    }

    /// <summary>A song nobody taught, or one that does not exist, does nothing.</summary>
    [Test]
    public void OnlyLearnedSongsPlay()
    {
        Play("strider");
        player.Songs.Add("nonsense");
        Play("nonsense");
        Play("");

        player.StrideUntil.ShouldBe(0);
        player.Sung.ShouldBeEmpty();
    }

    /// <summary>The reel quickens the step for the rest of the part of the day and the next, once a day, and is over by morning.</summary>
    [Test]
    public void TheReelQuickensTheStep()
    {
        player.Songs.Add("strider");
        float before = player.Speed(game.State.Minutes);

        Play("strider");

        player.Speed(game.State.Minutes).ShouldBe(before + 1.5f);
        player.Speed(DayPhase.Afternoon.Minute).ShouldBe(before + 1.5f);
        player.Speed(DayPhase.Evening.Minute).ShouldBe(before);
        player.Sung["strider"].ShouldBe(game.World.Day);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "song_strider");

        float until = player.StrideUntil;
        Play("strider");
        player.StrideUntil.ShouldBe(until);

        game.Services.Days.Advance(game.Context);
        player.StrideUntil.ShouldBe(0);
        Play("strider");
        player.StrideUntil.ShouldBeGreaterThan(0);
    }

    /// <summary>The tune carries a farmer home, and is not spent on one already there.</summary>
    [Test]
    public void TheTuneCarriesHome()
    {
        player.Songs.Add("homeward");
        game.Stand(player, new Cell(10, 16), "forest");
        player.Mounted = true;

        Play("homeward");

        player.Map.ShouldBe("home");
        player.Mounted.ShouldBeFalse();
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Map == "forest");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Player == player.Id && happened.Text == "song_homeward");

        player.Sung.Clear();
        Play("homeward");
        player.Sung.ShouldBeEmpty();
    }

    /// <summary>The furrow song waters what is thirsty nearby and no further.</summary>
    [Test]
    public void TheFurrowSongWatersNearby()
    {
        player.Songs.Add("furrow");
        game.Clear(game.Farm, new Cell(14, 34), 7);
        game.Stand(player, new Cell(14, 34));

        Play("furrow");
        player.Sung.ShouldBeEmpty();

        SoilState near = new() { Crop = "parsnip" };
        SoilState far = new() { Crop = "parsnip" };
        game.Farm.Soil[game.Farm.Index(new Cell(18, 34))] = near;
        game.Farm.Soil[game.Farm.Index(new Cell(21, 34))] = far;
        Play("furrow");

        near.Watered.ShouldBeTrue();
        far.Watered.ShouldBeFalse();
        player.Sung.ShouldContainKey("furrow");
    }

    /// <summary>The lullaby stills monsters, the great ones only briefly, and they wake again.</summary>
    [Test]
    public void TheLullabyStillsMonsters()
    {
        player.Songs.Add("lullaby");
        game.Clear(game.Farm, new Cell(14, 34), 8);
        game.Stand(player, new Cell(14, 34));

        Play("lullaby");
        player.Sung.ShouldBeEmpty();

        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(17, 34));
        game.Services.Combat.Spawn(game.Context, "golem", game.Farm, new Cell(11, 34));
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(25, 34));
        Play("lullaby");

        List<EnemyState> sung = [.. game.State.Enemies.Where(enemy => enemy.Map == "settlement")];
        sung.Select(enemy => enemy.Dozing).ShouldBe([8, 3, 0]);
        float at = sung[0].X;

        game.Services.Combat.Update(game.Context, 2);

        sung[0].X.ShouldBe(at);
        sung[0].Dozing.ShouldBe(6);

        game.Services.Combat.Update(game.Context, 7);
        game.Services.Combat.Update(game.Context, 0.5f);

        sung[0].X.ShouldBeLessThan(at);
    }

    /// <summary>The call pets the animals and the pets on the farm.</summary>
    [Test]
    public void TheCallPetsTheAnimals()
    {
        player.Songs.Add("herding");
        Play("herding");
        player.Sung.ShouldBeEmpty();

        AnimalState hen = new() { Id = 1, Kind = "chicken", Name = "Hen" };
        PetState dog = new() { Id = 2, Kind = "dog", Name = "Dog", Map = "settlement" };
        game.State.Animals.Add(hen);
        game.State.Pets.Add(dog);
        Play("herding");

        hen.Petted.ShouldBeTrue();
        hen.Affection.ShouldBe(10);
        dog.Petted.ShouldBeTrue();

        player.Sung.Clear();
        Play("herding");
        player.Sung.ShouldBeEmpty();

        game.Stand(player, new Cell(10, 16), "forest");
        hen.Petted = false;
        Play("herding");
        hen.Petted.ShouldBeFalse();
    }

    /// <summary>The rain song turns tomorrow wet, except into winter, and is not spent when rain is already coming.</summary>
    [Test]
    public void TheRainSongBringsRain()
    {
        player.Songs.Add("rain");
        game.World.Forecast = Weather.Storm;
        Play("rain");
        player.Sung.ShouldBeEmpty();

        game.World.Forecast = Weather.Sunny;
        game.World.SkyTomorrow = SkyEvent.MeteorShower;
        Play("rain");

        game.World.Forecast.ShouldBe(Weather.Rain);
        game.World.SkyTomorrow.ShouldBe(SkyEvent.None);

        player.Sung.Clear();
        game.World.Day = 84;
        game.World.Forecast = Weather.Sunny;
        Play("rain");
        game.World.Forecast.ShouldBe(Weather.Sunny);
        player.Sung.ShouldBeEmpty();
    }

    /// <summary>Each farmer keeps their own songs and their own day's playing, and none can be played mid talk.</summary>
    [Test]
    public void SongsAreEachFarmersOwn()
    {
        TestGame shared = new(7, "Ada", "Bo");
        PlayerState ada = shared.State.Players["ada"];
        PlayerState bo = shared.State.Players["bo"];
        ada.Songs.Add("strider");
        bo.Songs.Add("strider");

        shared.Send(ada, CommandKind.PlaySong, text: "strider");

        ada.StrideUntil.ShouldBeGreaterThan(0);
        bo.StrideUntil.ShouldBe(0);

        bo.Conversation = new Conversation { Villager = "lark" };
        shared.Send(bo, CommandKind.PlaySong, text: "strider");
        bo.StrideUntil.ShouldBe(0);

        bo.Conversation = null;
        shared.Send(bo, CommandKind.PlaySong, text: "strider");
        bo.StrideUntil.ShouldBeGreaterThan(0);
    }

    /// <summary>The favor of a close friend is that every song may be played again.</summary>
    [Test]
    public void AnEncoreFreesTheSongs()
    {
        Cell cell = game.Meet(player, "lark");
        player.Relationship("lark").Points = 2500;
        player.Songs.Add("strider");

        Talk(cell);
        game.Send(player, CommandKind.Kindness, text: "lark");
        player.Kindnesses.ShouldBeEmpty();
        game.Send(player, CommandKind.EndTalk);

        Play("strider");
        Talk(cell);
        game.Send(player, CommandKind.Kindness, text: "lark");

        player.Kindnesses.ShouldContainKey("lark");
        player.Sung.ShouldBeEmpty();
    }

    /// <summary>An encore frees the songs but leaves the Rain Song asked for, so it cannot be sung twice for one forecast.</summary>
    [Test]
    public void AnEncoreLeavesTheRainSongSung()
    {
        Cell cell = game.Meet(player, "lark");
        player.Relationship("lark").Points = 2500;
        player.Songs.Add("strider");
        player.Sung["rain"] = game.World.Day;
        player.Sung["strider"] = game.World.Day;

        Talk(cell);
        game.Send(player, CommandKind.Kindness, text: "lark");

        player.Kindnesses.ShouldContainKey("lark");
        player.Sung.Keys.ShouldBe(["rain"]);
    }

    /// <summary>Out for the day, the minstrel hums a monster that comes close to sleep.</summary>
    [Test]
    public void TheyHumMonstersToSleepAsACompanion()
    {
        game.Meet(player, "lark");
        game.Clear(game.Farm, new Cell(29, 26), 6);
        game.State.Villagers["lark"].Following = player.Id;
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, new Cell(31, 26));

        game.Services.Companions.Update(game.Context, 0.1f);

        game.State.Enemies.Single(enemy => enemy.Map == "settlement").Dozing.ShouldBe(2.5f);
    }

    /// <summary>Nothing the minstrel sells or teaches can be turned over for money.</summary>
    [Test]
    public void TheirWaresLoseMoneyWhenSoldBack()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (ShopItem offer in catalog.Villager("lark")!.Stock)
        {
            (catalog.Items[offer.Item].Price * 2).ShouldBeLessThan(offer.Price / offer.Count, offer.Item);
        }

        foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => recipe.Teacher == "lark"))
        {
            (catalog.Items[recipe.Output].Price * recipe.Count).ShouldBeLessThan(recipe.Ingredients.Sum(part => catalog.Items[part.Key].Price * part.Value), recipe.Output);
        }

        catalog.Recipes.Where(recipe => recipe.Teacher == "lark").Select(recipe => recipe.Output).ShouldBe(["hand_drum", "wind_chime"], ignoreOrder: true);
    }

    private void Talk(Cell cell)
    {
        game.Send(player, CommandKind.EndTalk);
        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, cell);
    }

    private void Play(string song)
        => game.Send(player, CommandKind.PlaySong, text: song);
}
