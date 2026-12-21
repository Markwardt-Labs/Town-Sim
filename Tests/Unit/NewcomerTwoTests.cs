namespace Markwardt.TownSim;

/// <summary>Tests of Dace the ferryman and Rue the potter, who are recruited from the board once the valley has what they wait for.</summary>
internal sealed class NewcomerTwoTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with the neighbors who must arrive first.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan", "finn", "orrin");
    }

    /// <summary>Both are valley villagers with their own look, errand, keepsake, chores, kindnesses and chats.</summary>
    [Test]
    public void BothAreCatalogued()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string id in (string[])["dace", "rue"])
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

    /// <summary>Each has a door and the ground in front of the house on real ground, whatever the seed, clear of every other home.</summary>
    [Test]
    public void TheirDoorsHaveGroundToStandOn()
    {
        foreach (int seed in (int[])[1, 7, 21, 42, 99, 123])
        {
            TestGame other = new(seed);
            MapState farm = other.State.MapOf("settlement")!;

            foreach (string id in (string[])["dace", "rue"])
            {
                Cell door = farm.PlaceOf("settlement", "door_" + id);
                Cell work = farm.PlaceOf("settlement", "work_" + id);
                BuildingState house = other.Services.Generator.House("house_" + id, "house_" + id, 3, other.Services.Generator.DoorOf(id));

                for (int x = door.X - 3; x <= door.X; x++)
                {
                    for (int y = house.Y; y <= door.Y; y++)
                    {
                        farm.GroundAt(new Cell(x, y)).ShouldBeOneOf([Ground.Grass, Ground.Dirt, Ground.Path], $"{id} at {x},{y} seed {seed}");
                    }
                }

                farm.GroundAt(door).ShouldBeOneOf([Ground.Grass, Ground.Dirt, Ground.Path], $"{id} door seed {seed}");

                foreach (string neighbor in game.Services.Catalog.Villagers.Select(villager => villager.Id).Where(candidate => candidate != id))
                {
                    BuildingState near = other.Services.Generator.House("house_" + neighbor, "house_" + neighbor, 3, other.Services.Generator.DoorOf(neighbor));
                    (house.X < near.X + near.Width && near.X < house.X + house.Width && house.Y < near.Y + near.Height && near.Y < house.Y + house.Height).ShouldBeFalse($"{id} overlaps {neighbor}");
                    other.Services.Generator.DoorOf(neighbor).ShouldNotBe(other.Services.Generator.DoorOf(id));
                    (door.X >= near.X && door.X < near.X + near.Width && door.Y >= near.Y && door.Y < near.Y + near.Height).ShouldBeFalse($"{id} door inside {neighbor}");
                    (work.X >= near.X && work.X < near.X + near.Width && work.Y >= near.Y && work.Y < near.Y + near.Height).ShouldBeFalse($"{id} work inside {neighbor}");
                }
            }
        }
    }

    /// <summary>Dace is listed once Finn has come and moves in once the sloop is launched, through the tent and its supplies.</summary>
    [Test]
    public void DaceIsRecruitedAfterTheSloop()
    {
        Recruit("dace", () => game.World.Cleared.Add("sloop"), fresh: "finn");
    }

    /// <summary>Rue is listed once Orrin has come and moves in once the market square is built, through the tent and its supplies.</summary>
    [Test]
    public void RueIsRecruitedAfterTheMarket()
    {
        Recruit("rue", () => game.World.Projects.Add("market"), fresh: "orrin");
    }

    /// <summary>What each teaches is learned in their lesson once their home has grown to it, and not before.</summary>
    [Test]
    public void TheirRecipesAreTaught()
    {
        Catalog catalog = game.Services.Catalog;

        foreach (string id in (string[])["dace", "rue"])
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
        foreach ((string id, string hat) in (ReadOnlySpan<(string, string)>)[("dace", "ferrymans_cap"), ("rue", "potters_scarf")])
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
        foreach (string id in (string[])["dace", "rue"])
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

    private void Recruit(string id, Action met, string fresh)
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

        met();
        settlement.CanMoveIn(game.Context, id).ShouldBeTrue();
        game.Sleep();
        game.Sleep();

        game.State.Villagers[id].Arrived.ShouldBeTrue();
        game.Farm.Buildings.Count(building => building.Id == "house_" + id).ShouldBe(1);
        game.World.Letters.ShouldContain(letter => letter.From == game.Services.Catalog.Villager(id)!.Name);
    }
}
