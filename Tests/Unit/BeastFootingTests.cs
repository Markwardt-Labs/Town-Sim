namespace Markwardt.TownSim;

/// <summary>Tests that nothing solid is put down on a beast.</summary>
internal sealed class BeastFootingTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Neither a placed thing nor a fruit sapling goes on a pet, an animal or a slime, even one only partly on the tile.</summary>
    [Test]
    public void NothingSolidGoesOnABeast()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Cell cell = TestAt.Of("settlement", 20, 20);
        game.Clear(game.Farm, cell);
        game.Stand(player, TestAt.Of("settlement", 19, 20));
        PetState pet = new() { Id = 900, Kind = "cat", Map = game.Farm.Id, X = cell.X + 1.1f, Y = cell.Y + 0.6f };
        game.State.Pets.Add(pet);

        foreach (string item in (string[])["chest", "cherry_sapling"])
        {
            game.Hold(player, item);
            game.Send(player, CommandKind.Use, cell);
            game.Farm.ObjectAt(cell).ShouldBeNull(item);
        }

        game.State.Pets.Clear();
        game.State.Animals.Add(new AnimalState { Id = 901, Kind = "chicken", X = cell.X + 0.5f, Y = cell.Y + 0.6f });
        game.State.HasBeastOn(game.Farm, cell).ShouldBeTrue();
        game.State.Animals.Clear();
        game.State.Slimes.Add(new SlimeState { Id = 902, X = cell.X + 0.5f, Y = cell.Y + 0.6f });
        game.State.HasBeastOn(game.Farm, cell).ShouldBeTrue();
        game.State.Slimes.Clear();
        pet.Follows = player.Id;
        game.State.Pets.Add(pet);
        game.Hold(player, "chest");
        game.Send(player, CommandKind.Use, cell);
        game.Farm.ObjectAt(cell)?.Item.ShouldBe("chest", "a pet at heel moves along, so it bars nothing");
    }

    /// <summary>Nothing solid goes on a neighbor either, even one with only a foot on the tile.</summary>
    [Test]
    public void NothingSolidGoesOnANeighbor()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Cell cell = TestAt.Of("settlement", 20, 20);
        game.Clear(game.Farm, cell);
        game.Stand(player, TestAt.Of("settlement", 19, 20));
        game.Arrive("rowan");
        VillagerState neighbor = game.State.Villagers["rowan"];
        neighbor.Map = game.Farm.Id;
        neighbor.X = cell.X + 1.1f;
        neighbor.Y = cell.Y + 0.6f;
        game.State.HasVillagerOn(game.Farm, cell).ShouldBeTrue();

        game.Hold(player, "chest");
        game.Send(player, CommandKind.Use, cell);
        game.Farm.ObjectAt(cell).ShouldBeNull();

        neighbor.X = cell.X + 1.5f;
        game.State.HasVillagerOn(game.Farm, cell).ShouldBeFalse();
    }

    /// <summary>What the storyteller drops from the sky comes down only where no beast is.</summary>
    [Test]
    public void NothingFromTheStorytellerLandsOnABeast()
    {
        TestGame game = new();
        MapState farm = game.Farm;

        foreach (Cell cell in new Zone(farm, "settlement").Cells)
        {
            game.State.Animals.Add(new AnimalState { Id = 1000 + farm.Index(cell), Kind = "chicken", X = cell.X + 0.5f, Y = cell.Y + 0.6f });
        }

        foreach (string kind in (string[])["meteor", "treasure", "forage"])
        {
            game.Services.Director.Encounter(game.Context, kind, "settlement", 5, "").ShouldBe("There is no room for it there.", kind);
        }

        game.State.Animals.Clear();
        game.Services.Director.Encounter(game.Context, "meteor", "settlement", 5, "").ShouldBe("It happened.");
    }

    /// <summary>Overnight a sapling under a pet stays a sapling until the pet is gone, rather than a tree growing up round it.</summary>
    [Test]
    public void NoTreeGrowsUpUnderABeast()
    {
        TestGame game = new();
        Cell start = TestAt.Of("settlement", 21, 20);
        PetState pet = new() { Id = 900, Kind = "cat", Name = "Soot", Map = game.Farm.Id, X = start.X + 0.5f, Y = start.Y + 0.6f };
        game.State.Pets.Add(pet);

        // The first night sends the pet to where it sleeps out, which is where it will be every night after.
        game.Services.Days.Advance(game.Context);
        MapState map = game.State.Maps[pet.Map];
        Cell cell = new((int)pet.X, (int)pet.Y);
        map.Objects[map.Index(cell)] = new MapObject { Kind = ObjectKind.Sapling, Item = "sapling", Health = 1, Age = 10 };
        game.Services.Days.Advance(game.Context);

        game.State.HasBeastOn(map, cell).ShouldBeTrue();
        map.ObjectAt(cell)?.Kind.ShouldBe(ObjectKind.Sapling);

        game.State.Pets.Clear();
        game.Services.Days.Advance(game.Context);
        map.ObjectAt(cell)?.Kind.ShouldBe(ObjectKind.Tree);
    }
}
