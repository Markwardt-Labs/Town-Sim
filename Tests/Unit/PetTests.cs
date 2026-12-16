namespace Markwardt.TownSim;

/// <summary>Tests of the pets.</summary>
internal sealed class PetTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell field = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with the kennel keeper moved in and money to spend.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("wren");
        game.World.Money = 10000;
    }

    /// <summary>Nothing is adopted before the kennel keeper arrives, nor of a kind that is not kept.</summary>
    [Test]
    public void AdoptingNeedsTheKennelKeeperAndAKnownKind()
    {
        game.State.Villagers["wren"].Arrived = false;
        Adopt("dog");
        game.State.Pets.ShouldBeEmpty();

        game.State.Villagers["wren"].Arrived = true;
        Adopt("dragon");
        Adopt("");

        game.State.Pets.ShouldBeEmpty();
        game.World.Money.ShouldBe(10000);
    }

    /// <summary>Each kind has its price, and one that cannot be paid for stays at the kennel.</summary>
    [Test]
    public void APetCostsItsPrice()
    {
        game.World.Money = 999;
        Adopt("cat");
        game.State.Pets.ShouldBeEmpty();
        game.Messages.ShouldContain("Not enough money.");
        game.World.Money.ShouldBe(999);

        game.World.Money = 2500;
        Adopt("cat");
        game.World.Money.ShouldBe(1500);
        Adopt("dog");
        game.World.Money.ShouldBe(0);

        game.State.Pets.Select(pet => (pet.Kind, pet.Name)).ShouldBe([("cat", "Soot"), ("dog", "Bracken")]);
        game.State.Pets.Select(pet => pet.Id).Distinct().Count().ShouldBe(2);
        game.State.Pets.ShouldAllBe(pet => game.State.AreaOf(pet) == "settlement" && pet.Follows == null);
        game.Messages.ShouldContain("Bracken the dog has come to live on the farm.");
    }

    /// <summary>A pet told to come along waits on the bank while its farmer is out in the boat.</summary>
    [Test]
    public void APetCanBeNamedAtTheKennelKeepersCounter()
    {
        Adopt("dog");
        PetState dog = game.State.Pets.Single();

        foreach (string? elsewhere in (string?[])[null, "hazel"])
        {
            player.Visiting = elsewhere;
            game.Send(player, CommandKind.Christen, number: dog.Id, text: "Rex");
            dog.Name.ShouldBe("Bracken");
        }

        player.Visiting = "wren";
        game.Send(player, CommandKind.Christen, number: dog.Id, text: "Rex");
        dog.Name.ShouldBe("Rex");
        game.Messages.ShouldContain("The dog answers to Rex now.");
        game.Send(player, CommandKind.Christen, number: dog.Id, text: "");
        dog.Name.ShouldBe("Bracken");
    }

    [Test]
    public void APetStandsStillToEatATreat()
    {
        PetState dog = Beside("dog");
        (float x, float y) = (dog.X, dog.Y);
        dog.Follows = player.Id;
        game.Stand(player, new Cell((int)x - 1, (int)y));
        game.Hold(player, "bone", 1);

        Tend(dog).ShouldBeTrue();

        (dog.Treated, dog.Petted, dog.Affection, player.Inventory.CountOf("bone")).ShouldBe((true, false, 15, 0));
        game.Services.Pets.Update(game.Context, 1);
        (dog.X, dog.Y, dog.Moving).ShouldBe((x, y, false));
    }

    [Test]
    public void APetWaitsOnTheBankForARower()
    {
        Adopt("dog");
        PetState dog = game.State.Pets.Single();
        dog.Follows = player.Id;
        game.Stand(player, TestAt.Of("coast", 10, 30), "coast");
        player.Afloat = true;
        MapState coast = game.State.MapOf("coast")!;

        for (int step = 0; step < 20; step++)
        {
            game.Run(0.1f);
            game.State.AreaOf(dog).ShouldBe("coast");
            coast.GroundAt(new Cell((int)MathF.Floor(dog.X), (int)MathF.Floor(dog.Y))).ShouldNotBe(Ground.Water);
        }
    }

    /// <summary>A pet told to come along sits still on the nearest bank while its farmer rows far out.</summary>
    [Test]
    public void APetSitsStillOnTheBankWhileItsFarmerRowsFarOut()
    {
        Adopt("dog");
        PetState dog = game.State.Pets.Single();
        dog.Follows = player.Id;
        game.Stand(player, TestAt.Of("coast", 46, 31), "coast");
        player.Afloat = true;
        game.State.Enemies.Clear();
        MapState coast = game.State.MapOf("coast")!;
        game.Run(3);

        for (int step = 0; step < 20; step++)
        {
            game.Run(0.1f);
            dog.Moving.ShouldBeFalse();
            game.State.AreaOf(dog).ShouldBe("coast");
            coast.GroundAt(new Cell((int)MathF.Floor(dog.X), (int)MathF.Floor(dog.Y))).ShouldNotBe(Ground.Water);
        }
    }

    /// <summary>A rabbit noses nothing out while its farmer is rowing rather than walking.</summary>
    [Test]
    public void ARabbitFindsNothingWhileItsFarmerRows()
    {
        Adopt("rabbit");
        PetState rabbit = game.State.Pets.Single();
        rabbit.Follows = player.Id;
        rabbit.Affection = 100;
        game.Stand(player, TestAt.Of("coast", 46, 31), "coast");
        player.Afloat = true;
        player.Moving = true;

        Step(90);

        rabbit.Found.ShouldBe(0);
        game.State.Drops.ShouldBeEmpty();
    }

    /// <summary>There is only ever one dog and one cat.</summary>
    [Test]
    public void OnlyOneOfEachKind()
    {
        Adopt("dog");
        int money = game.World.Money;

        Adopt("dog");

        game.State.Pets.Count.ShouldBe(1);
        game.World.Money.ShouldBe(money);
        game.Messages.ShouldContain("You already have a dog.");
    }

    /// <summary>A pet is petted once a day, and after that told to come along or head home.</summary>
    [Test]
    public void PettingOnceADayThenFollowingOrGoingHome()
    {
        PetState dog = Beside("dog");

        Tend(dog).ShouldBeTrue();
        dog.Petted.ShouldBeTrue();
        dog.Affection.ShouldBe(10);
        dog.Follows.ShouldBeNull();
        game.World.Total("pet_days").ShouldBe(1);

        Tend(dog);
        dog.Follows.ShouldBe(player.Id);
        dog.Affection.ShouldBe(10);
        game.Messages.ShouldContain("Bracken is following you.");

        Tend(dog);
        dog.Follows.ShouldBeNull();
        game.Messages.ShouldContain("Bracken runs off home.");
        game.World.Total("pet_days").ShouldBe(1);

        game.Services.Pets.NewDay(game.Context);
        dog.Petted.ShouldBeFalse();
    }

    /// <summary>Fondness stops at two hundred.</summary>
    [Test]
    public void AffectionHasALimit()
    {
        PetState dog = Beside("dog");
        dog.Affection = 195;

        Tend(dog);

        dog.Affection.ShouldBe(200);
    }

    /// <summary>A pet far from the player, or on another map, cannot be reached.</summary>
    [Test]
    public void APetOutOfReachIsNotTended()
    {
        PetState dog = Beside("dog");
        Cell cell = new((int)dog.X, (int)dog.Y);
        game.Stand(player, new Cell(cell.X - 5, cell.Y));
        game.Services.Pets.Tend(game.Context, player, cell).ShouldBeFalse();

        dog = Beside("cat");
        dog.Map = "home";
        Tend(dog).ShouldBeFalse();
        dog.Petted.ShouldBeFalse();
    }

    /// <summary>Interacting with the tile a pet waits on pets it.</summary>
    [Test]
    public void InteractingPetsTheAnimal()
    {
        Adopt("dog");
        PetState dog = game.State.Pets.Single();
        Cell cell = new((int)dog.X, (int)dog.Y);
        game.Clear(game.Farm, cell, 1);
        game.Stand(player, new Cell(cell.X, cell.Y + 1));

        game.Send(player, CommandKind.Interact, cell);

        dog.Petted.ShouldBeTrue();
    }

    /// <summary>A pet left alone heads for its place at home, and one following walks after its owner.</summary>
    [Test]
    public void AFollowingPetWalksAfterItsOwner()
    {
        PetState dog = Beside("dog");
        game.Clear(game.Farm, field, 5);
        dog.X = field.X + 0.5f;
        dog.Y = field.Y + 0.6f;
        game.Stand(player, new Cell(field.X + 4, field.Y));

        Step(1);
        dog.X.ShouldBeGreaterThan(field.X + 1.5f);
        dog.Y.ShouldBeLessThan(field.Y + 0.6f);
        dog.X = field.X + 0.5f;
        dog.Y = field.Y + 0.6f;

        dog.Follows = player.Id;
        Step(0.2f);
        dog.X.ShouldBeGreaterThan(field.X + 0.5f);
        dog.Moving.ShouldBeTrue();
        dog.FacingLeft.ShouldBeFalse();

        Step(2);
        MathF.Abs(dog.X - player.X).ShouldBeLessThanOrEqualTo(1.4f);
        dog.Moving.ShouldBeFalse();
    }

    /// <summary>A follower goes where its owner goes, and finds its own way home when told to stay.</summary>
    [Test]
    public void AFollowingPetCrossesMaps()
    {
        PetState dog = Beside("dog");
        dog.Follows = player.Id;

        game.Services.Actions.Travel(game.Context, player, "mine1", null);
        Step(0.1f);

        dog.Map.ShouldBe("mine1");
        MathF.Abs(dog.X - player.X).ShouldBeLessThan(2);
        MathF.Abs(dog.Y - player.Y).ShouldBeLessThan(2);

        dog.Follows = null;
        Step(0.1f);
        AtHome(dog);
    }

    /// <summary>A pet that falls far behind catches up at once.</summary>
    [Test]
    public void AFollowerLeftFarBehindCatchesUp()
    {
        PetState dog = Beside("dog");
        dog.Follows = player.Id;
        game.Stand(player, new Cell((int)dog.X, (int)dog.Y + 12));

        Step(0.1f);

        MathF.Abs(dog.Y - player.Y).ShouldBeLessThan(2);
    }

    /// <summary>A pet whose owner disconnects goes home.</summary>
    [Test]
    public void ADisconnectSendsThePetHome()
    {
        PetState dog = Beside("dog");
        game.Simulation.Join("Bo");
        dog.Follows = player.Id;
        game.Services.Actions.Travel(game.Context, player, "mine1", null);
        Step(0.1f);

        game.Simulation.Leave(player.Id);
        Step(0.1f);

        dog.Follows.ShouldBeNull();
        AtHome(dog);
    }

    /// <summary>A new day finds a follower still with its owner, and the others at home.</summary>
    [Test]
    public void ANewDaySettlesThePets()
    {
        PetState dog = Beside("dog");
        PetState cat = Beside("cat");
        dog.Follows = player.Id;
        cat.X = 5;

        game.Sleep();

        dog.Map.ShouldBe("home");
        dog.Follows.ShouldBe(player.Id);
        AtHome(cat);
    }

    /// <summary>A fond dog bites what comes near its owner, and the kill is its owner's.</summary>
    [Test]
    public void AFondDogBitesAndEarnsTheKill()
    {
        PetState dog = Guard(60);
        EnemyState slime = Enemy(field.X + 1.2f, field.Y + 0.6f);
        slime.Health = 15;

        Step(0.1f);
        slime.Health.ShouldBe(4);
        Step(0.1f);
        slime.Health.ShouldBe(4, "it has to wait before the next bite");
        Step(1.2f);
        Step(0.1f);

        game.State.Enemies.ShouldNotContain(slime);
        game.World.Total("slain_slime").ShouldBe(1);
        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBeGreaterThan(0);
        dog.Follows.ShouldBe(player.Id);
    }

    /// <summary>A dog not yet fond, and any cat, leave enemies alone.</summary>
    [Test]
    public void OnlyAFondDogFights()
    {
        PetState dog = Guard(59);
        PetState cat = Beside("cat");
        cat.Affection = 200;
        cat.Follows = player.Id;
        cat.X = field.X + 0.5f;
        cat.Y = field.Y + 0.6f;
        EnemyState slime = Enemy(field.X + 1.2f, field.Y + 0.6f);

        Step(3);

        slime.Health.ShouldBe(24);
        dog.Follows.ShouldBe(player.Id);
    }

    /// <summary>A fond pet sometimes leaves a present on the doorstep, and one not fond never does.</summary>
    [Test]
    public void FondPetsLeavePresents()
    {
        PetState dog = Beside("dog");
        PetState cat = Beside("cat");
        dog.Affection = 59;
        cat.Affection = 59;

        for (int day = 0; day < 40; day++)
        {
            game.Services.Pets.NewDay(game.Context);
        }

        game.State.Drops.ShouldBeEmpty();

        dog.Affection = 60;
        cat.Affection = 60;

        for (int day = 0; day < 80; day++)
        {
            game.Services.Pets.NewDay(game.Context);
        }

        string[] dogFinds = ["geode", "ancient_coin", "bone", "clay_idol", "wild_mushroom"];
        string[] catFinds = ["sardine", "carp", "perch", "shell", "mint_herb"];
        game.State.Drops.Count.ShouldBeInRange(10, 80);
        game.State.Drops.ShouldAllBe(drop => game.State.AreaOf(drop) == "settlement" && drop.Count == 1 && (dogFinds.Contains(drop.Item) || catFinds.Contains(drop.Item)));
        game.State.Drops.ShouldContain(drop => dogFinds.Contains(drop.Item));
        game.State.Drops.ShouldContain(drop => catFinds.Contains(drop.Item));
        game.State.Drops.ShouldAllBe(drop => game.Services.Catalog.Items.ContainsKey(drop.Item));
        game.Messages.ShouldContain(message => message.StartsWith("Soot left something on the doorstep: ", StringComparison.Ordinal));
    }

    /// <summary>Every kind of pet can be taken in, each waiting at its own spot.</summary>
    [Test]
    public void EveryKindCanBeTakenIn()
    {
        foreach (PetInfo info in game.Services.Catalog.Pets.Where(pet => pet.Builder is null))
        {
            Beside(info.Kind);
        }

        game.State.Pets.Select(pet => pet.Name).ShouldBe(["Bracken", "Soot", "Thistle", "Mango", "Pebble", "Conker"]);
        game.State.Pets.Select(pet => (pet.X, pet.Y)).ShouldBeUnique();
    }

    /// <summary>The tinker builds a wind-up owl from parts, which draws things in from farther off once wound and at heel.</summary>
    [Test]
    public void AWoundOwlDrawsThingsIn()
    {
        game.Arrive("tamsin");
        game.World.Projects.Add("workshop");
        Adopt("cogowl");
        game.State.Pets.ShouldBeEmpty("there are no parts for it yet");

        game.Hold(player, "brass_bar", 3);
        player.Inventory.Add(game.Context.Catalog.Items["brass_cog"], 10);
        player.Inventory.Add(game.Context.Catalog.Items["coil_spring"], 6);
        Adopt("cogowl");

        PetState owl = game.State.Pets.Single();
        player.Visiting = "tamsin";
        game.Send(player, CommandKind.Christen, number: owl.Id, text: "Ticker");
        owl.Name.ShouldBe("Ticker", "its builder can name it, whether or not the pet keeper has moved in");
        game.Send(player, CommandKind.Christen, number: owl.Id, text: "Tick");
        (game.World.Money, player.Inventory.CountOf("brass_cog")).ShouldBe((8500, 0));
        game.State.HasOwl(player).ShouldBeFalse();

        player.Inventory[player.Selected] = null;
        game.Stand(player, new Cell((int)owl.X - 1, (int)owl.Y));
        Tend(owl);
        game.Messages.ShouldContain("You wind Tick up for the day.");
        Tend(owl);
        game.Run(0.2f);
        game.State.HasOwl(player).ShouldBeTrue();

        game.Clear(game.Farm, field, 8);
        game.Stand(player, field);
        game.Context.Drop("wood", 1, game.Farm.Id, player.X + 5, player.Y);
        DropState drop = game.State.Drops.Last();
        game.Run(0.2f);
        drop.X.ShouldBeLessThan(player.X + 5);

        game.Services.Pets.NewDay(game.Context);
        game.State.HasOwl(player).ShouldBeFalse("it has wound down overnight");
    }

    /// <summary>A fond rabbit out walking noses out wild food, a few times a day at most.</summary>
    [Test]
    public void AFondRabbitFindsForage()
    {
        PetState rabbit = Beside("rabbit");
        rabbit.Follows = player.Id;
        rabbit.Affection = 60;
        player.Map = "overworld";
        player.Moving = true;

        for (int step = 0; step < 100; step++)
        {
            game.Services.Pets.Update(game.Context, 1);
        }

        rabbit.Found.ShouldBe(3);
        game.State.Drops.Count.ShouldBe(3);
        game.Services.Pets.NewDay(game.Context);
        rabbit.Found.ShouldBe(0);
    }

    /// <summary>A fond parrot greets each neighbor once a day, who warms to its owner.</summary>
    [Test]
    public void AFondParrotGreetsNeighbors()
    {
        game.Meet(player, "rowan");
        PetState parrot = Beside("parrot");
        game.Meet(player, "rowan");
        parrot.Map = "overworld";
        parrot.Follows = player.Id;
        parrot.Affection = 60;
        parrot.X = player.X;
        parrot.Y = player.Y;

        game.Services.Pets.Update(game.Context, 0.1f);
        game.Services.Pets.Update(game.Context, 0.1f);

        player.Relationship("rowan").Points.ShouldBe(20);
        game.State.Villagers["rowan"].Bubble.ShouldBe("Hello to you too, Mango!");
    }

    /// <summary>A fond turtle beside the angler takes some of the fight out of a fish.</summary>
    [Test]
    public void AFondTurtleCalmsTheFish()
    {
        PetState turtle = Beside("turtle");
        turtle.Follows = player.Id;
        int wild = Difficulty();
        turtle.Affection = 60;

        Difficulty().ShouldBe(wild - 10);
    }

    // The same cast every time, so only the helpers differ.
    private int Difficulty()
    {
        game.Context.Events.Clear();
        player.Map = "overworld";
        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        Fishing fishing = new(game.Services.Skills, game.Services.Festivals, game.Services.Pages, game.Services.Bottles, game.Services.Library, game.Services.Shoals);
        SimContext context = new(game.State, game.Services.Catalog, new Random(3));
        fishing.Update(context, player, 0.1f);
        return context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
    }

    private void Adopt(string kind)
        => game.Send(player, CommandKind.AdoptPet, text: kind);

    /// <summary>A very fond pet answers a gesture with a trick, stands still for it, and grows fonder by the first of the day.</summary>
    [Test]
    public void AFondPetAnswersAGestureWithATrick()
    {
        PetState dog = Beside("dog");
        dog.Affection = 60;

        game.Send(player, CommandKind.Emote, number: 4);

        dog.Trick.ShouldBe(PetTrick.Spin);
        dog.Affection.ShouldBe(63);
        Step(3);
        dog.Trick.ShouldBe(PetTrick.None);

        game.Run(1.1f);
        game.Send(player, CommandKind.Emote, number: 0);
        dog.Trick.ShouldBe(PetTrick.Greet);
        dog.Affection.ShouldBe(63, "only the first of a day");
    }

    /// <summary>A pet that hardly knows its farmer only looks.</summary>
    [Test]
    public void AShyPetDoesNoTricks()
    {
        PetState dog = Beside("dog");
        dog.Affection = 20;

        game.Send(player, CommandKind.Emote, number: 0);

        dog.Trick.ShouldBe(PetTrick.None);
        dog.Affection.ShouldBe(20);
    }

    /// <summary>A pet standing on a path stone can still be petted.</summary>
    [Test]
    public void APetOnAPathCanStillBePetted()
    {
        PetState dog = Beside("dog");
        Cell cell = new((int)dog.X, (int)dog.Y);
        game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "path_stone", Health = 1 };

        game.Send(player, CommandKind.Interact, cell);

        dog.Petted.ShouldBeTrue();
    }

    private PetState Beside(string kind)
    {
        Adopt(kind);
        PetState pet = game.State.Pets.Single(known => known.Kind == kind);
        game.Stand(player, new Cell((int)pet.X - 1, (int)pet.Y));
        return pet;
    }

    private bool Tend(PetState pet)
        => game.Services.Pets.Tend(game.Context, player, new Cell((int)pet.X, (int)pet.Y));

    private PetState Guard(int affection)
    {
        PetState dog = Beside("dog");
        game.Clear(game.Farm, field, 6);
        game.Stand(player, field);
        dog.Affection = affection;
        dog.Follows = player.Id;
        dog.X = field.X + 0.5f;
        dog.Y = field.Y + 0.6f;
        return dog;
    }

    private EnemyState Enemy(float x, float y)
    {
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, field);
        EnemyState enemy = game.State.Enemies[^1];
        enemy.X = x;
        enemy.Y = y;
        return enemy;
    }

    private void Step(float seconds)
    {
        for (float left = seconds; left > 0.001f; left -= 0.1f)
        {
            game.Services.Pets.Update(game.Context, MathF.Min(0.1f, left));
        }
    }

    private void AtHome(PetState pet)
    {
        Cell door = game.Services.Generator.DoorOf("player");
        game.State.AreaOf(pet).ShouldBe("settlement");
        pet.X.ShouldBe(door.X + (pet.Kind == "dog" ? -0.5f : 1.5f));
        pet.Y.ShouldBe(door.Y + 1.6f);
    }
}
