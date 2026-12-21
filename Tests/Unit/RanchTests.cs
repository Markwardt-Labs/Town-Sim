namespace Markwardt.TownSim;

/// <summary>Tests of buying, petting, collecting from, feeding and watching farm animals.</summary>
internal sealed class RanchTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell yard = TestAt.Of("settlement", 55, 43);
    private TestGame game = null!;
    private PlayerState player = null!;

    private Cell Origin => game.Farm.Origin("settlement");

    /// <summary>Stands a player in a clear animal yard.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, yard, 8);
        game.Stand(player, new Cell(yard.X - 1, yard.Y));
        game.World.Money = 100_000;
    }

    /// <summary>An animal answers to a typed name, cut to fit, or to the next of the rancher's suggestions, from whoever is at the counter.</summary>
    [Test]
    public void AnAnimalCanBeNamedAtTheRanchersCounter()
    {
        game.Arrive("hazel");
        game.World.Projects.Add("coop");
        Buy("chicken");
        AnimalState hen = game.State.Animals.Single();

        player.Visiting = null;
        Christen(hen.Id, "Henrietta");
        hen.Name.ShouldBe("Clover");

        player.Visiting = "hazel";
        Christen(hen.Id, "  Henrietta\nthe Magnificent  ");
        hen.Name.ShouldBe("Henriettathe Mag");
        Christen(hen.Id, "");
        hen.Name.ShouldBe("Clover");
        Christen(hen.Id, "");
        hen.Name.ShouldBe("Biscuit");
        Christen(-5, "Nobody");
        hen.Name.ShouldBe("Biscuit");
    }

    /// <summary>A favorite food handed over is eaten once a day, for more fondness than petting, and anything else is left in the hand.</summary>
    [Test]
    public void AnAnimalTakesAFavoriteFoodOnceADay()
    {
        AnimalState hen = new() { Id = 1, Kind = "chicken", Name = "Clover", X = yard.X + 0.5f, Y = yard.Y + 0.6f };
        game.State.Animals.Add(hen);
        game.Hold(player, "bread", 2);
        int carried = player.Inventory.CountOf("bread");
        Interact();
        (hen.Petted, hen.Treated, player.Inventory.CountOf("bread")).ShouldBe((true, false, carried));

        game.Hold(player, "corn", 3);
        Interact();
        (hen.Affection >= 15, player.Inventory.CountOf("corn"), game.World.Total("treats")).ShouldBe((true, 2, 1));
        hen.Munching.ShouldBeGreaterThan(0);
        int fond = hen.Affection;
        Interact();
        (hen.Affection, player.Inventory.CountOf("corn")).ShouldBe((fond, 2));
    }

    /// <summary>An animal is sold only by the rancher, into a building with room, for money.</summary>
    [Test]
    public void AnimalsNeedARancherAHomeAndMoney()
    {
        Buy("chicken");
        game.State.Animals.ShouldBeEmpty("there is no rancher yet");
        game.Messages.ShouldBeEmpty();

        game.Arrive("hazel");
        Buy("unicorn");
        Buy("chicken");
        game.Messages.ShouldContain("A chicken needs a coop to live in.");

        game.World.Projects.Add("coop");
        game.World.Money = 399;
        Buy("chicken");
        game.Messages.ShouldContain("Not enough money.");
        game.State.Animals.ShouldBeEmpty();

        game.World.Money = 100_000;

        for (int number = 0; number < 7; number++)
        {
            Buy(number % 2 == 0 ? "chicken" : "duck");
        }

        game.State.Animals.Count.ShouldBe(game.Services.Ranch.Room);
        game.Messages.ShouldContain("The coop is full.");
        game.World.Money.ShouldBe(100_000 - (3 * 400) - (3 * 700));
        game.State.Animals.Select(animal => animal.Name).Distinct().Count().ShouldBe(6);
        game.State.Animals.Select(animal => animal.Id).Distinct().Count().ShouldBe(6);
        game.State.Animals.ShouldAllBe(animal => animal.X >= Origin.X + 50 && animal.X < Origin.X + 63 && animal.Y >= Origin.Y + 42 && animal.Y < Origin.Y + 45);

        Buy("cow");
        game.Messages.ShouldContain("A cow needs a barn to live in.");
        game.World.Projects.Add("barn");
        Buy("cow");
        game.State.Animals.Count.ShouldBe(7);
    }

    /// <summary>An animal is fond of a first petting each day, and content after.</summary>
    [Test]
    public void PettingOnceADayWinsAffection()
    {
        AnimalState hen = Keep("chicken");

        Interact();
        hen.Affection.ShouldBeInRange(7, 15);
        hen.Petted.ShouldBeTrue();
        int won = hen.Affection;
        Interact();
        hen.Affection.ShouldBe(won);
        game.Messages.ShouldContain("Clover is content.");

        hen.Petted = false;
        hen.Affection = 195;
        Interact();
        hen.Affection.ShouldBe(200);
    }

    /// <summary>Only an animal within reach in the settlement is tended.</summary>
    [Test]
    public void AFarAnimalIsLeftAlone()
    {
        Keep("chicken");

        game.Services.Ranch.Tend(game.Context, player, new Cell(yard.X + 3, yard.Y)).ShouldBeFalse();
        game.Stand(player, new Cell(yard.X - 4, yard.Y));
        game.Services.Ranch.Tend(game.Context, player, yard).ShouldBeFalse();
        game.Stand(player, TestAt.Of("forest", 20, 20), "forest");
        game.Services.Ranch.Tend(game.Context, player, yard).ShouldBeFalse();
    }

    /// <summary>What an animal gives is collected once, and waits for room in the pack.</summary>
    [Test]
    public void ProductsAreCollected()
    {
        AnimalState hen = Keep("chicken");
        hen.Ready = true;
        List<ItemStack?> pack = player.Inventory;
        player.Inventory = [.. Enumerable.Range(0, 36).Select(_ => (ItemStack?)new ItemStack { Item = "axe", Count = 1 })];

        Interact();
        hen.Ready.ShouldBeTrue();
        game.Messages.ShouldContain("Your pack is full.");

        player.Inventory = pack;
        Interact();
        hen.Ready.ShouldBeFalse();
        player.Inventory.CountOf("egg").ShouldBeInRange(1, 2);
        game.World.Total("animal_goods").ShouldBe(player.Inventory.CountOf("egg"));
        player.Practice[SkillKind.Farming].ShouldBe(5);
        hen.Petted.ShouldBeFalse("collecting is not petting");
    }

    /// <summary>A fond animal gives its finer goods some of the time.</summary>
    [Test]
    public void FondAnimalsGiveFinerGoods()
    {
        AnimalState hen = Keep("chicken");
        hen.Affection = 100;

        for (int time = 0; time < 40; time++)
        {
            hen.Ready = true;
            Interact();
        }

        player.Inventory.CountOf("egg").ShouldBeGreaterThan(0);
        player.Inventory.CountOf("large_egg").ShouldBeGreaterThan(0);
        (player.Inventory.CountOf("egg") + player.Inventory.CountOf("large_egg")).ShouldBeGreaterThanOrEqualTo(40);
    }

    /// <summary>Held hay goes into the store from the door, and empty handed the door leads in, to the rack that tells of it.</summary>
    [Test]
    public void TheDoorTakesHayOrLetsYouIn()
    {
        BuildingState coop = Raise("coop", 51, 4);
        game.Stand(player, new Cell(coop.Door.X, coop.Door.Y + 1));
        game.Hold(player, "hay", 12);

        game.Send(player, CommandKind.Interact, coop.Door);
        game.World.Total("hay").ShouldBe(12);
        player.Inventory.CountOf("hay").ShouldBe(0);
        game.Messages.ShouldContain("The coop holds 12 hay for rainy days.");
        game.State.AreaOf(player).ShouldBe("settlement");

        game.Hold(player, null);
        game.Send(player, CommandKind.Interact, coop.Door);
        player.Map.ShouldBe("coop");
        game.Context.Events.Clear();
        game.Stand(player, new Cell(1, 3), "coop");
        game.Send(player, CommandKind.Interact, new Cell(1, 2));
        game.Messages.ShouldContain("The coop holds 12 hay for rainy days.");
    }

    /// <summary>Animals go in for the evening, foul weather and winter, and come out again on a fine day.</summary>
    [Test]
    public void AnimalsShelterAndComeOutAgain()
    {
        Raise("coop", 51, 4);
        Raise("barn", 56, 5);
        game.World.Projects.UnionWith(["coop", "barn"]);
        game.Arrive("hazel");
        Buy("chicken");
        Buy("cow");

        foreach ((DayPhase phase, Weather weather, int day) in ((DayPhase, Weather, int)[])[(DayPhase.Evening, Weather.Sunny, 1), (DayPhase.Morning, Weather.Rain, 1), (DayPhase.Morning, Weather.Sunny, 90)])
        {
            (game.State.Phase, game.World.Weather, game.World.Day) = (phase, weather, day);
            game.Run(0.2f);
            game.State.Animals.Select(animal => animal.Map).ShouldBe(["coop", "barn"]);
            game.State.Animals.ShouldAllBe(animal => !game.State.Maps[animal.Map].IsBlocked(new Cell((int)animal.X, (int)animal.Y)));

            (game.State.Phase, game.World.Weather, game.World.Day) = (DayPhase.Morning, Weather.Sunny, 1);
            game.Run(0.2f);
            game.State.Animals.ShouldAllBe(animal => game.State.AreaOf(animal) == "settlement");
        }
    }

    /// <summary>An animal inside is petted there, and not from the yard it left.</summary>
    [Test]
    public void AnimalsAreTendedWhereTheyAre()
    {
        Raise("coop", 51, 4);
        game.World.Projects.Add("coop");
        game.Arrive("hazel");
        Buy("chicken");
        AnimalState hen = game.State.Animals[0];
        Cell outside = new((int)hen.X, (int)hen.Y);
        game.World.Weather = Weather.Rain;
        game.Run(0.2f);
        game.State.Phase = DayPhase.Evening;

        game.Stand(player, new Cell(outside.X - 1, outside.Y));
        game.Send(player, CommandKind.Interact, outside);
        hen.Petted.ShouldBeFalse();

        Cell inside = new((int)hen.X, (int)hen.Y);
        game.Stand(player, new Cell(inside.X - 1, inside.Y), "coop");
        game.Send(player, CommandKind.Interact, inside);
        hen.Petted.ShouldBeTrue();
    }

    /// <summary>Animals graze on sunny days outside winter, and otherwise eat stored hay or wait for some.</summary>
    [Test]
    public void AnimalsGrazeOrEatHay()
    {
        AnimalState hen = Keep("chicken");
        AnimalState sheep = Keep("sheep");
        hen.Petted = true;
        hen.Affection = 20;

        game.Services.Ranch.NewDay(game.Context);
        hen.Fed.ShouldBeTrue();
        hen.Ready.ShouldBeTrue();
        hen.Petted.ShouldBeFalse();
        sheep.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        game.Services.Ranch.NewDay(game.Context);
        sheep.Ready.ShouldBeTrue();
        sheep.Days.ShouldBe(0);

        hen.Ready = false;
        game.World.Weather = Weather.Rain;
        game.World.Count("hay", 1);
        game.Services.Ranch.NewDay(game.Context);
        game.World.Total("hay").ShouldBe(0);
        game.State.Animals.Count(animal => animal.Fed).ShouldBe(1);
        game.Messages.ShouldContain("1 of your animals is waiting for hay. It carries on once there is some in the coop or barn.");

        hen.Affection = 20;
        hen.Ready = false;
        hen.Days = 0;
        game.World.Weather = Weather.Sunny;
        game.World.Day = 90;
        game.Services.Ranch.NewDay(game.Context);
        hen.Fed.ShouldBeFalse("nothing grows in winter");
        hen.Ready.ShouldBeFalse();
        hen.Affection.ShouldBe(20, "waiting for hay costs no trust");
        game.Services.Ranch.NewDay(game.Context);
        hen.Affection.ShouldBe(20);
        hen.Ready.ShouldBeFalse();
    }

    /// <summary>The day rollover feeds the animals.</summary>
    [Test]
    public void SleepingFeedsTheAnimals()
    {
        AnimalState hen = Keep("chicken");
        game.World.Forecast = Weather.Sunny;

        game.Sleep();

        hen.Ready.ShouldBeTrue();
    }

    /// <summary>Animals wander their yard by day and rest at night and in bad weather.</summary>
    [Test]
    public void AnimalsWanderByDay()
    {
        game.Services.Ranch.Update(game.Context, 0.1f);
        AnimalState hen = Keep("chicken");
        bool moved = false;
        bool left = false;

        for (int step = 0; step < 600; step++)
        {
            float before = hen.X;
            game.Services.Ranch.Update(game.Context, 0.1f);
            moved |= hen.Moving;
            left |= hen.FacingLeft;
            hen.X.ShouldBeInRange(Origin.X + 50.4f, Origin.X + 62.6f);
            hen.Y.ShouldBeInRange(Origin.Y + 42.4f, Origin.Y + 45.2f);

            if (hen.Moving && hen.X < before)
            {
                hen.FacingLeft.ShouldBeTrue();
            }
        }

        moved.ShouldBeTrue();
        left.ShouldBeTrue();

        float x = hen.X;
        game.State.Phase = DayPhase.Evening;
        game.Services.Ranch.Update(game.Context, 5);
        hen.Moving.ShouldBeFalse();
        game.State.Phase = DayPhase.Morning;
        game.World.Weather = Weather.Rain;
        game.Services.Ranch.Update(game.Context, 5);
        hen.X.ShouldBe(x);
    }

    private AnimalState Keep(string kind)
    {
        AnimalState animal = new() { Id = game.World.NextId++, Kind = kind, Name = "Clover", X = yard.X + 0.5f, Y = yard.Y + 0.6f };
        game.State.Animals.Add(animal);
        return animal;
    }

    private void Christen(int id, string name)
        => game.Send(player, CommandKind.Christen, number: id, text: name);

    private void Buy(string kind)
        => game.Send(player, CommandKind.BuyAnimal, text: kind);

    private void Interact()
        => game.Send(player, CommandKind.Interact, yard);

    private BuildingState Raise(string id, int x, int width)
    {
        BuildingState raised = new() { Id = id, Sprite = id, X = Origin.X + x, Y = Origin.Y + 39, Width = width, Height = 3 };
        game.Farm.Buildings.Add(raised);
        return raised;
    }
}
