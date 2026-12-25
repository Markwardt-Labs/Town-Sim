namespace Markwardt.TownSim;

/// <summary>Tests of the favors close friends do.</summary>
internal sealed class NeighborsTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Every villager has three favors, with things that exist.</summary>
    [Test]
    public void EveryVillagerHasAFavor()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            List<KindnessInfo> favors = [.. catalog.Kindnesses.Where(known => known.Villager == villager.Id)];
            favors.Count.ShouldBe(3, villager.Id);

            foreach (KindnessInfo kindness in favors.Where(favor => favor.Kind == KindnessKind.Gift))
            {
                catalog.Items.ShouldContainKey(kindness.Item.ShouldNotBeNull());
                kindness.Count.ShouldBeGreaterThan(0);
            }
        }

        catalog.Kindnesses.Count.ShouldBe(catalog.Villagers.Count * 3);
    }

    /// <summary>A favor takes friendship, a talk and a week between.</summary>
    [Test]
    public void ComesOnceAWeekToFriends()
    {
        Talk("rowan", 1499);
        Ask("rowan");
        player.Inventory.CountOf("wood").ShouldBe(0);

        Talk("rowan", 1500);
        player.Conversation = null;
        Ask("rowan");
        player.Inventory.CountOf("wood").ShouldBe(0);

        Talk("rowan", 1500);
        Ask("rowan");
        Ask("rowan");
        player.Inventory.CountOf("wood").ShouldBe(40);

        game.World.Day += 6;
        Ask("rowan");
        player.Inventory.CountOf("wood").ShouldBe(40);

        game.World.Day++;
        Ask("rowan");
        player.Inventory.CountOf("wood").ShouldBe(40);
        player.Inventory.CountOf("plank").ShouldBe(20);
    }

    /// <summary>Marigold waters what is dry, and keeps the favor when nothing is.</summary>
    [Test]
    public void WateringWaitsForSomethingDry()
    {
        Talk("marigold", 2500);
        Ask("marigold");
        player.Kindnesses.ShouldBeEmpty();
        game.Messages.ShouldContain("Marigold finds nothing to do today.");

        SoilState soil = new();
        game.Farm.Soil[game.Farm.Index(TestAt.Of("settlement", 14, 34))] = soil;
        Ask("marigold");

        soil.Watered.ShouldBeTrue();
        player.Kindnesses.ShouldContainKey("marigold");
    }

    /// <summary>Elowen heals, Hazel fills the hay store and Sable's drill lasts the day.</summary>
    [Test]
    public void HealingHayAndTheDrill()
    {
        player.Health = 1;
        Talk("elowen", 1500);
        Ask("elowen");
        player.Health.ShouldBe(player.MaxHealth);
        player.Fullness.ShouldBe(player.MaxFullness);

        int hay = game.World.Total("hay");
        Talk("hazel", 1500);
        Ask("hazel");
        game.World.Total("hay").ShouldBe(hay + 20);

        Talk("sable", 1500);
        Ask("sable");
        player.Potency(BuffKind.Might).ShouldBe(1);
        player.Conversation = null;
        game.Sleep();
        player.ActiveBuffs().ShouldBeEmpty();
    }

    /// <summary>Sable's drill is held back, and not spent, while one as long is running.</summary>
    [Test]
    public void TheDrillWaitsOutAnotherDrill()
    {
        player.Feed(BuffKind.Might, 1);
        Talk("sable", 1500);
        Ask("sable");

        player.Potency(BuffKind.Might).ShouldBe(1);
        player.Kindnesses.ShouldNotContainKey("sable");
    }

    /// <summary>Tamsin brings machines on and Wren sees to the animals.</summary>
    [Test]
    public void MachinesAndAnimals()
    {
        Talk("tamsin", 1500);
        Ask("tamsin");
        player.Kindnesses.ShouldBeEmpty();

        MapObject keg = new() { Kind = ObjectKind.Placed, Item = "keg", Making = "ale", Age = 2 };
        game.Farm.Objects[game.Farm.Index(TestAt.Of("settlement", 14, 34))] = keg;
        Ask("tamsin");
        keg.Age.ShouldBe(1);

        AnimalState hen = new() { Id = 900, Kind = "chicken" };
        PetState dog = new() { Id = 901, Kind = "dog" };
        game.State.Animals.Add(hen);
        game.State.Pets.Add(dog);
        Talk("wren", 1500);
        Ask("wren");

        hen.Petted.ShouldBeTrue();
        hen.Affection.ShouldBe(10);
        dog.Affection.ShouldBe(10);
    }

    /// <summary>What a neighbor says on doing a favor is said in the talk, where it can be read.</summary>
    [Test]
    public void TheirWordsAreSaidInTheTalk()
    {
        Talk("rowan", 1500);
        KindnessInfo favor = game.Services.Catalog.Kindnesses.First(known => known.Villager == "rowan");
        Ask("rowan");
        player.Conversation!.Line.ShouldBe(favor.Words);
    }

    private void Talk(string villager, int points)
    {
        player.Relationship(villager).Points = points;
        player.Relationship(villager).Level = points / 500;
        player.Conversation = new Conversation { Villager = villager, Line = "Hello.", Ticket = 1 };
    }

    private void Ask(string villager)
        => game.Send(player, CommandKind.Kindness, text: villager);
}
