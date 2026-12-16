namespace Markwardt.TownSim;

/// <summary>Tests of the goat, pig and rabbit, the newest crops, machines and recipes.</summary>
internal sealed class NewProduceTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Goats, pigs and rabbits are bought into their buildings.</summary>
    [Test]
    public void TheNewAnimalsAreSold()
    {
        game.Arrive("hazel");
        game.World.Projects.Add("coop");
        game.World.Projects.Add("barn");
        game.World.Money = 10_000;

        foreach (string kind in (string[])["rabbit", "goat", "pig"])
        {
            game.Send(player, CommandKind.BuyAnimal, text: kind);
        }

        game.State.Animals.Select(animal => animal.Kind).ShouldBe(["rabbit", "goat", "pig"]);
        game.World.Money.ShouldBe(10_000 - 900 - 1500 - 3200);
    }

    /// <summary>A goat gives milk every second fed day and a rabbit wool every third, whatever the weather.</summary>
    [Test]
    public void GoatsAndRabbitsGiveOnHayToo()
    {
        AnimalState goat = Keep("goat");
        AnimalState rabbit = Keep("rabbit");
        game.World.Weather = Weather.Rain;
        game.World.Count("hay", 20);

        game.Services.Ranch.NewDay(game.Context);
        goat.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        goat.Ready.ShouldBeTrue();
        rabbit.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        rabbit.Ready.ShouldBeTrue();
    }

    /// <summary>A pig only comes nearer a truffle on a day it can graze: not in rain, nor in winter.</summary>
    [Test]
    public void APigRootsOnlyOutOfDoors()
    {
        AnimalState pig = Keep("pig");
        game.World.Count("hay", 20);
        game.World.Weather = Weather.Rain;

        game.Services.Ranch.NewDay(game.Context);
        game.Services.Ranch.NewDay(game.Context);
        pig.Fed.ShouldBeTrue();
        pig.Days.ShouldBe(0);
        pig.Ready.ShouldBeFalse();

        game.World.Weather = Weather.Sunny;
        game.World.Day = 90;
        game.Services.Ranch.NewDay(game.Context);
        game.Services.Ranch.NewDay(game.Context);
        pig.Days.ShouldBe(0);

        game.World.Day = 1;
        game.Services.Ranch.NewDay(game.Context);
        pig.Ready.ShouldBeFalse();
        game.Services.Ranch.NewDay(game.Context);
        pig.Ready.ShouldBeTrue();
    }

    /// <summary>The seed merchant sells coffee, hops, tulips and rice, and the seed maker can make more.</summary>
    [Test]
    public void TheNewCropsAreSoldByTheSeedMerchant()
    {
        VillagerInfo marigold = game.Services.Catalog.Villager("marigold")!;

        foreach (string crop in (string[])["coffee", "hops", "tulip", "rice"])
        {
            game.Services.Catalog.Crops.ShouldContainKey(crop);
            marigold.Stock.ShouldContain(offer => offer.Item == crop + "_seeds");
            game.Services.Catalog.Machines.ShouldContain(recipe => recipe.Machine == "seed_maker" && recipe.Output == crop + "_seeds");
        }

        game.Arrive("marigold");
        game.World.Money = 1000;
        game.Send(player, CommandKind.Buy, text: "coffee_seeds", target: "marigold");
        player.Inventory.CountOf("coffee_seeds").ShouldBe(1);
        game.World.Money.ShouldBe(850);
    }

    /// <summary>A compost bin turns ten fiber into three fertilizer in two days, and takes no fewer.</summary>
    [Test]
    public void ACompostBinMakesFertilizer()
    {
        MapObject bin = Put("compost_bin");
        game.Hold(player, "fiber", 9);
        Interact();
        bin.Making.ShouldBeNull();
        game.Messages.ShouldContain("Not enough fiber for the compost bin: it takes 10 at a time.");

        game.Hold(player, "fiber", 10);
        Interact();
        bin.Making.ShouldBe("fertilizer");
        Days(2);
        Interact();

        player.Inventory.CountOf("fertilizer").ShouldBe(3);
        player.Inventory.CountOf("fiber").ShouldBe(0);
    }

    /// <summary>A mushroom log grows mushrooms by itself, mostly wild ones, in three days.</summary>
    [Test]
    public void AMushroomLogGrowsByItself()
    {
        MapObject log = Put("mushroom_log");
        List<string> grown = [];

        for (int time = 0; time < 60; time++)
        {
            log.Making = null;
            game.Services.Machines.NewDay(game.Context);
            log.Age.ShouldBe(3);
            log.Yield.ShouldBe(log.Making == "wild_mushroom" ? 2 : 1);
            grown.Add(log.Making!);
        }

        grown.Distinct().ShouldBe(["wild_mushroom", "glowcap"], true);
        grown.Count(item => item == "wild_mushroom").ShouldBeGreaterThan(grown.Count(item => item == "glowcap"));
        game.Services.Machines.IsBusy(game.Context, log).ShouldBeFalse("nothing was put in");
    }

    /// <summary>A mushroom log lies idle in winter.</summary>
    [Test]
    public void AMushroomLogRestsInWinter()
    {
        MapObject log = Put("mushroom_log");
        game.World.Day = 90;

        game.Services.Machines.NewDay(game.Context);
        log.Making.ShouldBeNull();
        Interact();

        log.Making.ShouldBeNull();
        game.Messages.ShouldContain("Nothing grows on the log in this cold.");
    }

    /// <summary>Each new input gives its good after its days.</summary>
    [Test]
    public void TheNewGoodsAreMade()
    {
        (string Machine, string Input, int Count, string Output, int Days)[] cases =
        [
            ("oil_press", "truffle", 1, "truffle_oil", 2),
            ("keg", "coffee", 5, "coffee_cup", 1),
            ("keg", "hops", 1, "pale_ale", 2),
            ("loom", "angora", 1, "angora_cloth", 2),
            ("cheese_press", "goat_milk", 1, "goat_cheese", 1),
        ];

        foreach ((string machine, string input, int count, string output, int days) in cases)
        {
            MapObject placed = Put(machine);
            game.Hold(player, input, count);

            Interact();
            placed.Making.ShouldBe(output);
            placed.Age.ShouldBe(days);
            player.Inventory.CountOf(input).ShouldBe(0);
            Days(days);
            game.Hold(player, null);
            Interact();

            player.Inventory.CountOf(output).ShouldBe(1);
        }
    }

    /// <summary>A keg takes no fewer than five coffee.</summary>
    [Test]
    public void AKegWantsFiveCoffee()
    {
        MapObject keg = Put("keg");
        game.Hold(player, "coffee", 4);

        Interact();

        keg.Making.ShouldBeNull();
        player.Inventory.CountOf("coffee").ShouldBe(4);
    }

    /// <summary>The new recipes are taught by neighbors, and cooked once the teacher lives here.</summary>
    [Test]
    public void TheNewRecipesNeedTheirTeachers()
    {
        (string Output, string Teacher)[] taught = [("compost_bin", "marigold"), ("mushroom_log", "elowen"), ("oil_press", "tamsin"), ("rice_pudding", "juniper"), ("truffle_pasta", "hazel"), ("cheese_salad", "hazel")];

        foreach ((string output, string teacher) in taught)
        {
            game.Services.Catalog.Recipes.Single(recipe => recipe.Output == output).Teacher.ShouldBe(teacher, output);
        }

        Put("campfire");
        player.Inventory.Add(game.Services.Catalog.Items["rice"], 2);
        player.Inventory.Add(game.Services.Catalog.Items["milk"], 1);
        game.Send(player, CommandKind.Craft, text: "rice_pudding");
        player.Inventory.CountOf("rice_pudding").ShouldBe(0);

        game.Arrive("juniper");
        game.Send(player, CommandKind.Craft, text: "rice_pudding");
        player.Inventory.CountOf("rice_pudding").ShouldBe(1);
    }

    private AnimalState Keep(string kind)
    {
        AnimalState animal = new() { Id = game.World.NextId++, Kind = kind, Name = "Clover" };
        game.State.Animals.Add(animal);
        return animal;
    }

    private MapObject Put(string item)
    {
        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        game.Farm.Objects[game.Farm.Index(spot)] = placed;
        return placed;
    }

    private void Days(int days)
    {
        for (int day = 0; day < days; day++)
        {
            game.Services.Machines.NewDay(game.Context);
        }
    }

    private void Interact()
        => game.Send(player, CommandKind.Interact, spot);
}
