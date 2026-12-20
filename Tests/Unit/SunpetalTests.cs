namespace Markwardt.TownSim;

/// <summary>Tests of sunpetals and of the lemon, olive and tea.</summary>
internal sealed class SunpetalTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell ahead = TestAt.Of("settlement", 15, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Stand(player, here);
    }

    /// <summary>A new farmer has none, and each deed gives one petal once.</summary>
    [Test]
    public void ADeedGivesAPetalOnce()
    {
        game.Run(0.2f);
        player.Petals.ShouldBeEmpty();
        int fullness = player.MaxFullness;
        int health = player.MaxHealth;

        player.Relationship("rowan").Points = 2000;

        player.Relationship("rowan").Level = 4;
        game.Run(0.3f);

        player.Petals.ShouldBe(["kinship"]);
        player.MaxFullness.ShouldBe(fullness + 50);
        player.MaxHealth.ShouldBe(health + 5);
        game.Messages.Count(message => message.StartsWith("A sunpetal", StringComparison.Ordinal)).ShouldBe(1);
    }

    /// <summary>Every deed in the catalog can be done.</summary>
    [Test]
    public void EveryDeedCanBeDone()
    {
        ICatalog catalog = game.Services.Catalog;
        player.Relationship("rowan").Points = 2000;
        player.Relationship("rowan").Level = 4;
        player.Practice[SkillKind.Mining] = 3300;

        foreach (VillagerInfo villager in catalog.Villagers.Take(6))
        {
            player.Errands.Add(villager.Id);
        }

        foreach (FishInfo fish in catalog.Fish.Take(20))
        {
            game.World.Fish.Add(fish.Id);
        }

        game.World.Count("slain_wyrm");
        game.World.Count("slain_barrow_king");
        game.World.Collection.UnionWith(catalog.Collectibles);
        game.World.Boons.UnionWith(catalog.Offerings.Select(offering => offering.Id));
        game.Run(0.2f);

        player.Petals.ShouldBe(catalog.Petals.Select(petal => petal.Id), true);
    }

    /// <summary>A tea bush bears through three seasons and rests in winter keeping what is unpicked, and a lemon bears only then.</summary>
    [Test]
    public void BushesAndTreesKeepTheirSeasons()
    {
        MapObject bush = Planted("tea");
        MapObject lemon = Planted("lemon", TestAt.Of("settlement", 18, 34));

        game.Services.Orchard.NewDay(game.Context);
        bush.Fruit.ShouldBe(1);
        lemon.Fruit.ShouldBe(0);

        game.World.Day = 85;
        game.Services.Orchard.NewDay(game.Context);
        bush.Fruit.ShouldBe(1, "fruit not yet picked waits on the bush");
        lemon.Fruit.ShouldBe(1);
    }

    private MapObject Planted(string fruit, Cell? cell = null)
    {
        MapObject tree = new() { Kind = ObjectKind.FruitTree, Item = fruit, Health = 6, Age = 20 };
        game.Farm.Objects[game.Farm.Index(cell ?? ahead)] = tree;
        return tree;
    }
}
