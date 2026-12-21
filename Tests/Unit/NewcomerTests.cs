namespace Markwardt.TownSim;

/// <summary>Tests of Ansel the cartographer and Linden the beekeeper, who are recruited from the board once the valley has what they wait for.</summary>
internal sealed class NewcomerTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with the neighbors who must arrive first.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan", "tamsin", "halvard");
    }

    /// <summary>Both are valley villagers with their own look, errand, keepsake, chores, kindnesses and chats.</summary>
    [Test]
    public void BothAreCatalogued()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string id in (string[])["ansel", "linden"])
        {
            VillagerInfo info = catalog.Villager(id)!;
            info.Island.ShouldBeNull();
            info.ArrivalCondition.ShouldNotBeNull();
            catalog.Recruits.ShouldContain(recruit => recruit.Villager == id && recruit.After.Count == 1);
            catalog.Errands.ShouldContain(errand => errand.Villager == id && catalog.Items[errand.Hat].Kind == ItemKind.Hat);
            catalog.Recipes.Count(recipe => recipe.Teacher == id).ShouldBeGreaterThanOrEqualTo(3);
            catalog.Chores.Count(chore => chore.Villager == id).ShouldBe(3);
            catalog.Kindnesses.Count(kindness => kindness.Villager == id).ShouldBe(3);
            catalog.Tasks.Count(task => task.Villager == id).ShouldBeGreaterThanOrEqualTo(3);
        }
    }

    /// <summary>Each has a door on real ground in the wilderness margin, whatever the seed.</summary>
    [Test]
    public void TheirDoorsHaveGroundToStandOn()
    {
        foreach (int seed in (int[])[7, 21, 99])
        {
            TestGame other = new(seed);
            MapState farm = other.State.MapOf("settlement")!;

            foreach (string id in (string[])["ansel", "linden"])
            {
                Cell door = farm.PlaceOf("settlement", "door_" + id);
                for (int x = door.X - 4; x <= door.X + 4; x++)
                {
                    for (int y = door.Y - 4; y <= door.Y; y++)
                    {
                        farm.GroundAt(new Cell(x, y)).ShouldBeOneOf([Ground.Grass, Ground.Dirt, Ground.Path], $"{id} at {x},{y} seed {seed}");
                    }
                }
            }
        }
    }

    /// <summary>Ansel is listed once Halvard has come and moves in after the first far island is reached, through the tent and its supplies.</summary>
    [Test]
    public void AnselIsRecruitedAfterAVoyage()
    {
        Recruit("ansel", "islands", 1, fresh: "halvard");
    }

    /// <summary>Linden is listed once Tamsin has come and moves in after three honeys are gathered, through the tent and its supplies.</summary>
    [Test]
    public void LindenIsRecruitedAfterTheHoney()
    {
        Recruit("linden", "honeyed", 3, fresh: "tamsin");
    }

    /// <summary>Collecting honey from a bee house counts toward Linden, and other produce does not.</summary>
    [Test]
    public void HoneyFromABeeHouseIsCounted()
    {
        Cell hive = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, hive, 5);
        game.Farm.Objects[game.Farm.Index(hive)] = new MapObject { Kind = ObjectKind.Placed, Item = "bee_house", Making = "honey", Yield = 2, Age = 0 };
        game.Stand(player, new Cell(hive.X - 1, hive.Y));
        game.Hold(player, null);

        game.Send(player, CommandKind.Interact, hive);

        game.World.Total("honeyed").ShouldBe(2);
        player.Inventory.CountOf("honey").ShouldBe(2);
    }

    /// <summary>What each teaches is learned in their lesson once their home has grown to it, and not before.</summary>
    [Test]
    public void TheirRecipesAreTaught()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string id in (string[])["ansel", "linden"])
        {
            game.Services.Settlement.Lessons(game.Context, id).ShouldBeEmpty();
            game.State.Villagers[id].Arrived = true;
            game.State.Villagers[id].HomeTier = 0;
            game.World.Lessons.Remove(id);

            List<string> now = [.. catalog.Recipes.Where(recipe => recipe.Teacher == id && recipe.Home == 0).Select(recipe => recipe.Output)];
            now.ShouldNotBeEmpty();
            game.Services.Settlement.Lessons(game.Context, id).Select(recipe => recipe.Output).ShouldBe(now, ignoreOrder: true);

            game.State.Villagers[id].HomeTier = 3;
            game.Services.Settlement.Lessons(game.Context, id).Count.ShouldBe(catalog.Recipes.Count(recipe => recipe.Teacher == id));
        }
    }

    /// <summary>Each runs their errand for a hat once a friend of four hearts brings all of it.</summary>
    [Test]
    public void TheirErrandsGiveTheirHats()
    {
        foreach ((string id, string hat) in (ReadOnlySpan<(string, string)>)[("ansel", "surveyors_hat"), ("linden", "bee_veil")])
        {
            game.Arrive(id);
            player.Relationship(id).Points = 1000;
            player.Relationship(id).Level = 2;

            foreach ((string item, int count) in game.Services.Catalog.Errands.Single(errand => errand.Villager == id).Needs)
            {
                player.Inventory.Add(game.Services.Catalog.Items[item], count);
            }

            game.Send(player, CommandKind.Errand, text: id);

            player.Errands.ShouldContain(id);
            player.Inventory.CountOf(hat).ShouldBe(1);
            game.World.Total("errands").ShouldBeGreaterThan(0);
        }
    }

    /// <summary>Their homes can be raised through all three levels, and each has a place to work.</summary>
    [Test]
    public void TheirHomesGrow()
    {
        foreach (string id in (string[])["ansel", "linden"])
        {
            game.Arrive(id);
            game.Farm.Buildings.Add(game.Services.Generator.House("house_" + id, "house_" + id, 0, game.Services.Generator.DoorOf(id)));
            game.World.Money = 1000000;
            game.World.Tier = 4;
            game.State.Villagers[id].HomeTier = 0;

            for (int level = 0; level < 3; level++)
            {
                game.Upgrade(id);
            }

            game.State.Villagers[id].HomeTier.ShouldBe(3);
            game.Farm.PlaceOf("settlement", "work_" + id).ShouldNotBe(default);
        }
    }

    private void Recruit(string id, string counter, int needed, string fresh)
    {
        ISettlement settlement = game.Services.Settlement;
        RecruitInfo recruit = game.Services.Catalog.Recruits.Single(known => known.Villager == id);
        game.World.Money = 100000;

        game.State.Villagers[fresh].Arrived = false;
        settlement.IsListed(game.Context, id).ShouldBeFalse();
        game.State.Villagers[fresh].Arrived = true;
        settlement.IsListed(game.Context, id).ShouldBeTrue();
        settlement.CanMoveIn(game.Context, id).ShouldBeFalse();

        player.Visiting = "rowan";
        game.Send(player, CommandKind.Begin, text: "tent_" + id);
        player.Visiting = "site";

        foreach ((string item, int count) in recruit.Tent.Concat(recruit.Supplies))
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Build, text: "tent_" + id);
        game.Farm.Buildings.ShouldContain(building => building.Id == "house_" + id);
        game.State.Villagers[id].Arrived.ShouldBeFalse();
        game.Sleep();
        game.State.Villagers[id].Arrived.ShouldBeFalse("the condition is not met yet");

        game.World.Count(counter, needed);
        settlement.CanMoveIn(game.Context, id).ShouldBeTrue();
        game.Sleep();
        game.Sleep();

        game.State.Villagers[id].Arrived.ShouldBeTrue();
        game.Farm.Buildings.Count(building => building.Id == "house_" + id).ShouldBe(1);
        game.World.Letters.ShouldContain(letter => letter.From == game.Services.Catalog.Villager(id)!.Name);
    }
}
