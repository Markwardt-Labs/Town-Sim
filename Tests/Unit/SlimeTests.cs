namespace Markwardt.TownSim;

/// <summary>Tests of jarring slimes, keeping them in the hutch and breeding new colours.</summary>
internal sealed class SlimeTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private readonly Cell pen = TestAt.Of("settlement", 36, 35);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with a hutch standing and open ground to fight on.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, field);
        game.Clear(game.Farm, pen, 5);
        game.Stand(player, field);
    }

    /// <summary>A lively slime stays out of the jar, and one worn down to half goes in without counting as a kill.</summary>
    [Test]
    public void OnlyAWeakenedSlimeIsJarred()
    {
        EnemyState slime = Wild("slime");
        game.Hold(player, "slime_jar");

        Use(Beside());

        game.State.Enemies.ShouldContain(slime);
        player.Inventory.CountOf("jar_green").ShouldBe(0);

        slime.Health = 12;
        Place(slime);
        Use(Beside());

        game.State.Enemies.ShouldNotContain(slime);
        player.Inventory.CountOf("jar_green").ShouldBe(1);
        player.Inventory.CountOf("slime_jar").ShouldBe(0);
        game.World.Total("slain").ShouldBe(0);
    }

    /// <summary>Nothing but a slime goes in a jar, and nothing out of reach.</summary>
    [Test]
    public void JarsTakeOnlySlimesWithinReach()
    {
        EnemyState boar = Wild("boar");
        boar.Health = 1;
        game.Hold(player, "slime_jar");

        Use(Beside());

        game.State.Enemies.ShouldContain(boar);

        game.State.Enemies.Clear();
        EnemyState far = Wild("slime");
        far.Health = 1;
        (far.X, far.Y) = (field.X + 8.5f, field.Y + 0.6f);

        Use(new Cell(field.X + 8, field.Y));

        game.State.Enemies.ShouldContain(far);
        player.Inventory.CountOf("slime_jar").ShouldBe(1);
    }

    /// <summary>Slimes of the mine are blue, and jarring the last of an infested floor clears it.</summary>
    [Test]
    public void TheMineGivesCaveSlimesAndAJarClearsAFloor()
    {
        MapState floor = game.Services.Actions.Map(game.Context, "mine2");
        floor.Theme = "infested";
        game.State.Enemies.Clear();
        Cell entrance = floor.Places["spawn"];
        game.Stand(player, entrance, "mine2");
        Cell beside = new(entrance.X + 1, entrance.Y);
        game.Services.Combat.Spawn(game.Context, "slime", floor, beside);
        game.State.Enemies[0].Health = 5;
        game.Hold(player, "slime_jar");

        game.Services.Hutch.Use(game.Context, player, beside);

        player.Inventory.CountOf("jar_blue").ShouldBe(1);
        floor.ObjectAt(new Cell(entrance.X + 1, entrance.Y - 2))?.Kind.ShouldBe(ObjectKind.LadderDown);
    }

    /// <summary>A strong blow from someone carrying an empty jar leaves a lively slime weak instead of felling it.</summary>
    [Test]
    public void CarryingAJarPullsTheFirstBlow()
    {
        EnemyState slime = Wild("slime");
        player.Inventory.Add(game.Services.Catalog.Items["slime_jar"]);

        game.Services.Combat.Strike(game.Context, player, 500, 3, -1);

        slime.Health.ShouldBe(1);
        game.State.Enemies.ShouldContain(slime);

        game.Services.Combat.Strike(game.Context, player, 500, 30, -1);

        game.State.Enemies.ShouldNotContain(slime);
    }

    /// <summary>Without a jar a strong blow fells a slime at once.</summary>
    [Test]
    public void WithoutAJarBlowsAreNotPulled()
    {
        EnemyState slime = Wild("slime");

        game.Services.Combat.Strike(game.Context, player, 500, 3, -1);

        game.State.Enemies.ShouldNotContain(slime);
    }

    /// <summary>A jarred slime cannot be sold, given away as a present or let go with no hutch.</summary>
    [Test]
    public void JarsMakeNoMoneyAndNeedAHutch()
    {
        foreach (ItemInfo item in game.Services.Catalog.Items.Values.Where(item => item.Id == "slime_jar" || item.Id.StartsWith("jar_", StringComparison.Ordinal)))
        {
            item.Price.ShouldBe(0);
            item.IsGift.ShouldBeFalse();
        }

        game.Hold(player, "jar_green");
        game.Stand(player, pen);

        Use(new Cell(pen.X + 1, pen.Y));
        game.Services.Hutch.Visit(game.Context, player);

        game.State.Slimes.ShouldBeEmpty();
        player.Inventory.CountOf("jar_green").ShouldBe(1);
    }

    /// <summary>The hutch is put on free ground beside what stands where it would go, and none of it is disturbed.</summary>
    [Test]
    public void BuildingTheHutchKeepsWhatWasThere()
    {
        game.Arrive("rowan", "hazel");
        MapState farm = game.Farm;
        farm.Objects[farm.Index(TestAt.Of("settlement", 36, 32))] = new MapObject { Kind = ObjectKind.Placed, Item = "chest" };
        farm.Objects[farm.Index(TestAt.Of("settlement", 39, 36))] = new MapObject { Kind = ObjectKind.Placed, Item = "torch" };
        farm.Objects[farm.Index(TestAt.Of("settlement", 35, 35))] = new MapObject { Kind = ObjectKind.Tree, Item = "tree_oak", Health = 6 };
        game.World.Money = 5000;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 100);
        player.Inventory.Add(game.Services.Catalog.Items["stone"], 80);
        player.Inventory.Add(game.Services.Catalog.Items["slime_gel"], 10);

        game.Send(player, CommandKind.Build, text: "hutch");

        game.World.Projects.ShouldContain("hutch");
        farm.Buildings.ShouldContain(building => building.Id == "hutch");
        game.World.Money.ShouldBe(3500);
        farm.Objects.Count(found => found.Value.Item == "chest" && farm.AreaAt(farm.CellAt(found.Key)) == "settlement").ShouldBe(1);
        farm.ObjectAt(TestAt.Of("settlement", 39, 36))!.Item.ShouldBe("torch");
        farm.ObjectAt(TestAt.Of("settlement", 35, 35))!.Item.ShouldBe("tree_oak");
        BuildingState hutch = farm.Buildings.Single(building => building.Id == "hutch");
        game.Services.Catalog.Projects.Single(project => project.Id == "hutch").AreaOf(hutch).Cells.ShouldNotContain(TestAt.Of("settlement", 35, 35));
    }

    /// <summary>A slime let in leaves the jar behind, is recorded, eats fiber and then gives its jelly.</summary>
    [Test]
    public void AKeptSlimeEatsAndGives()
    {
        Build();
        game.Stand(player, pen);
        game.Hold(player, "jar_green");

        Use(new Cell(pen.X + 1, pen.Y));

        SlimeState slime = game.State.Slimes.ShouldHaveSingleItem();
        player.Inventory.CountOf("slime_jar").ShouldBe(1);
        game.World.SlimeColours.ShouldBe(["green"]);
        game.World.Total("slime_kinds").ShouldBe(1);

        game.Services.Hutch.NewDay(game.Context);

        slime.Fed.ShouldBeFalse();
        slime.Ready.ShouldBeFalse();

        game.Hold(player, "fiber", 5);
        game.Services.Hutch.Visit(game.Context, player);
        game.Services.Hutch.NewDay(game.Context);

        slime.Ready.ShouldBeTrue();
        game.World.Total("slime_feed").ShouldBe(4);

        Beside(slime);
        game.Send(player, CommandKind.Interact, new Cell((int)slime.X, (int)slime.Y));

        player.Inventory.CountOf("slime_gel").ShouldBe(2);
        slime.Ready.ShouldBeFalse();
        game.World.Total("slime_goods").ShouldBe(2);

        game.Send(player, CommandKind.Interact, new Cell((int)slime.X, (int)slime.Y));

        player.Inventory.CountOf("slime_gel").ShouldBe(2);
    }

    /// <summary>A kept slime goes back in the jar, but not while it has something waiting.</summary>
    [Test]
    public void AKeptSlimeCanBeJarredAgain()
    {
        Build();
        SlimeState slime = Keep("violet");
        slime.Ready = true;
        Beside(slime);
        game.Hold(player, "slime_jar");

        Use(new Cell((int)slime.X, (int)slime.Y));

        game.State.Slimes.ShouldContain(slime);

        slime.Ready = false;
        Beside(slime);
        Use(new Cell((int)slime.X, (int)slime.Y));

        game.State.Slimes.ShouldBeEmpty();
        player.Inventory.CountOf("jar_violet").ShouldBe(1);
    }

    /// <summary>The hutch holds eight, whoever asks.</summary>
    [Test]
    public void TheHutchHasRoomForEight()
    {
        Build();

        for (int count = 0; count < 8; count++)
        {
            Keep("green");
        }

        game.Hold(player, "jar_blue");
        game.Services.Hutch.Visit(game.Context, player);

        game.State.Slimes.Count.ShouldBe(8);
        player.Inventory.CountOf("jar_blue").ShouldBe(1);
    }

    /// <summary>Fed parents have a young one of a new colour overnight, one at a time and never a second while it is about.</summary>
    [Test]
    public void FedParentsBreedANewColour()
    {
        Build();
        Keep("green");
        Keep("ember");
        game.World.Count("slime_feed", 100);

        for (int night = 0; night < 40; night++)
        {
            game.Services.Hutch.NewDay(game.Context);
        }

        game.State.Slimes.Select(slime => slime.Colour).ShouldBe(["green", "ember", "amber"], ignoreOrder: true);
        game.World.SlimeColours.ShouldContain("amber");
    }

    /// <summary>Hungry parents have no young.</summary>
    [Test]
    public void HungryParentsDoNotBreed()
    {
        Build();
        Keep("green");
        Keep("ember");

        for (int night = 0; night < 40; night++)
        {
            game.Services.Hutch.NewDay(game.Context);
        }

        game.State.Slimes.Count.ShouldBe(2);
    }

    /// <summary>The rare colours only come of breeding, and raising every colour earns the achievements.</summary>
    [Test]
    public void EveryColourCanBeHad()
    {
        IReadOnlyList<SlimeInfo> slimes = game.Services.Catalog.Slimes;
        HashSet<string> had = [.. slimes.Where(slime => slime.Wild is not null).Select(slime => slime.Id)];

        for (int round = 0; round < slimes.Count; round++)
        {
            had.UnionWith(slimes.Where(slime => slime.Parents.Count == 2 && slime.Parents.All(had.Contains)).Select(slime => slime.Id));
        }

        had.Count.ShouldBe(slimes.Count);
        slimes.Where(slime => slime.Wild is null).ShouldAllBe(slime => slime.Parents.Count == 2 && slime.Chance > 0);
        slimes.Where(slime => slime.Wild is not null).ShouldAllBe(slime => game.Services.Catalog.Enemies.ContainsKey(slime.Wild!));

        game.World.Count("slime_kinds", slimes.Count);
        game.Services.Achievements.Check(game.Context);

        game.World.Achievements.ShouldContain("slimes");
        game.World.Achievements.ShouldContain("slimes_all");
    }

    /// <summary>Even the richest hutch earns less in a day than a barn of the best beasts.</summary>
    [Test]
    public void KeepingSlimesPaysModestly()
    {
        ICatalog catalog = game.Services.Catalog;
        int best = catalog.Slimes.Max(slime => catalog.Items[slime.Product].Price * slime.Count / slime.Days) * game.Services.Hutch.Room;
        int barn = catalog.Animals.Values.Where(animal => animal.Home == "barn").Max(animal => catalog.Items[animal.Product].Price / animal.Days) * game.Services.Ranch.Room;

        best.ShouldBeLessThan(barn);

        // Nothing made of a jelly is worth much more than what goes into it.
        foreach (RecipeInfo recipe in catalog.Recipes.Where(recipe => recipe.Ingredients.Keys.Any(item => item.EndsWith("_jelly", StringComparison.Ordinal))))
        {
            (catalog.Items[recipe.Output].Price * recipe.Count).ShouldBeLessThan(recipe.Ingredients.Sum(cost => catalog.Items[cost.Key].Price * cost.Value), recipe.Output);
        }
    }

    /// <summary>Kept slimes hop about and stay in their pen.</summary>
    [Test]
    public void KeptSlimesStayInThePen()
    {
        Build();
        SlimeState slime = Keep("green");
        BuildingState hutch = game.Farm.Buildings.Single(building => building.Id == "hutch");
        Footprint area = game.Services.Catalog.Projects.Single(project => project.Id == "hutch").AreaOf(hutch);

        for (int step = 0; step < 600; step++)
        {
            game.Services.Hutch.Update(game.Context, 0.1f);
            slime.X.ShouldBeInRange(area.X, area.X + area.Width);
            slime.Y.ShouldBeInRange(hutch.Y + hutch.Height, area.Y + area.Height);
        }
    }

    /// <summary>Whatever the seed, the hutch and its pen stand on dry ground clear of every other building, and its door can be walked to.</summary>
    [Test]
    public void TheHutchHasDryGroundOfItsOwn()
    {
        IMapGenerator generator = game.Services.Generator;
        BuildingState hutch = new() { Id = "hutch", Sprite = "hutch", X = 34, Y = 31, Width = 5, Height = 3 };
        List<Cell> ground = [.. from y in Enumerable.Range(31, 7) from x in Enumerable.Range(33, 8) select new Cell(x, y)];

        for (int seed = 0; seed < 50; seed++)
        {
            MapState map = generator.Settlement(seed);

            foreach (Cell cell in ground)
            {
                map.GroundAt(cell).ShouldNotBe(Ground.Water);
                map.BuildingAt(cell).ShouldBeNull();
            }
        }

        game.Services.Catalog.Villagers.Select(villager => generator.House("x", "house_" + villager.Id, 3, Local(generator.DoorOf(villager.Id))))
            .ShouldAllBe(house => !ground.Any(house.Covers));
        hutch.Door.ShouldBe(new Cell(36, 33));
    }

    /// <summary>The door takes fiber for the trough, asked for as any player would ask.</summary>
    [Test]
    public void TheDoorFillsTheTrough()
    {
        Build();
        game.Stand(player, TestAt.Of("settlement", 36, 34));
        game.Hold(player, "fiber", 7);

        game.Send(player, CommandKind.Interact, TestAt.Of("settlement", 36, 33));

        game.World.Total("slime_feed").ShouldBe(7);
        player.Inventory.CountOf("fiber").ShouldBe(0);
    }

    /// <summary>A slime sitting up against the hutch does not take what is meant for the door.</summary>
    [Test]
    public void TheDoorAnswersPastASlime()
    {
        Build();
        SlimeState slime = Keep("green");
        (slime.X, slime.Y) = (TestAt.Of("settlement", 36, 34).X + 0.5f, TestAt.Of("settlement", 36, 34).Y + 0.5f);
        game.Stand(player, TestAt.Of("settlement", 36, 34));
        game.Hold(player, "fiber", 4);

        game.Send(player, CommandKind.Interact, TestAt.Of("settlement", 36, 33));

        game.World.Total("slime_feed").ShouldBe(4);
    }

    /// <summary>No wild growth comes up in the pen, however many mornings pass.</summary>
    [Test]
    public void NothingSproutsInThePen()
    {
        List<Cell> ground = [.. from y in Enumerable.Range(34, 6) from x in Enumerable.Range(33, 8) select TestAt.Of("settlement", x, y)];

        foreach (Cell cell in ground)
        {
            game.Farm.Objects.Remove(game.Farm.Index(cell));
        }

        for (int night = 0; night < 60; night++)
        {
            game.Services.Days.Advance(game.Context);
        }

        ground.Where(cell => game.Farm.ObjectAt(cell) is { Kind: not ObjectKind.GiantCrop }).ShouldBeEmpty();
    }

    /// <summary>The AI is told of the slimes along with the other animals.</summary>
    [Test]
    public void TheDirectorHearsOfTheSlimes()
    {
        Keep("violet");

        game.Services.Digest.World(game.Context).ShouldContain("\"hutchSlimes\":[{\"kind\":\"violet slime\"");
    }

    private Cell Local(Cell cell)
        => game.Farm.Local("settlement", cell) is var (x, y) ? new Cell(x, y) : cell;

    private void Build()
    {
        game.World.Projects.Add("hutch");
        Cell corner = TestAt.Of("settlement", 34, 31);
        game.Farm.Buildings.Add(new BuildingState { Id = "hutch", Sprite = "hutch", X = corner.X, Y = corner.Y, Width = 5, Height = 3 });
    }

    private SlimeState Keep(string colour)
    {
        SlimeState slime = new() { Id = game.World.NextId++, Colour = colour, X = pen.X + 0.5f, Y = pen.Y + 0.6f };
        game.State.Slimes.Add(slime);
        return slime;
    }

    private void Beside(SlimeState slime)
    {
        game.Stand(player, new Cell((int)slime.X - 1, (int)slime.Y));
        player.Activity = PlayerActivity.Idle;
    }

    private Cell Beside()
        => new(field.X + 1, field.Y);

    private EnemyState Wild(string kind)
    {
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, Beside());
        return game.State.Enemies[^1];
    }

    private void Place(EnemyState enemy)
        => (enemy.X, enemy.Y) = (field.X + 1.5f, field.Y + 0.6f);

    private void Use(Cell cell)
        => game.Send(player, CommandKind.Use, cell);
}
