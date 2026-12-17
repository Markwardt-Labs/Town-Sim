namespace Markwardt.TownSim;

/// <summary>Tests of the children of married farmers: when they arrive, where they are and playing with them.</summary>
internal sealed class FamilyTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private MapState home = null!;

    /// <summary>Marries a farmer to Rowan in a roomy house, long enough ago.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        home = Enlarge();
        Marry(player, "rowan");
        game.World.Day = 20;
        game.World.Count("wed_" + player.Id + "_rowan", 1);
    }

    /// <summary>A lucky night brings a baby, which is announced and recorded.</summary>
    [Test]
    public void ALuckyNightBringsABaby()
    {
        List<string> heard = Night(0);

        ChildState child = game.World.Children.ShouldHaveSingleItem();
        child.Player.ShouldBe(player.Id);
        child.Villager.ShouldBe("rowan");
        child.Born.ShouldBe(20);
        child.Name.ShouldNotBeEmpty();
        child.Look.ShouldBeInRange(0, 1);
        child.IsBaby(20).ShouldBeTrue();
        heard.ShouldContain($"Ada and Rowan have welcomed a baby, {child.Name}!");
        game.World.Journal.ShouldContain(entry => entry.Contains(child.Name));
    }

    /// <summary>Only one night in five brings one.</summary>
    [Test]
    public void MostNightsBringNothing()
    {
        Night(1);

        game.World.Children.ShouldBeEmpty();
    }

    /// <summary>A cabin is too small, and courting is not enough.</summary>
    [Test]
    public void ARoomyHouseAndAMarriageAreNeeded()
    {
        game.World.HomeTier = 1;
        Night(0);
        game.World.Children.ShouldBeEmpty();

        game.World.HomeTier = 2;
        player.Relationship("rowan").Status = RelationshipStatus.Dating;
        Night(0);
        game.World.Children.ShouldBeEmpty();
    }

    /// <summary>The marriage must be a week old.</summary>
    [Test]
    public void TheMarriageMustHaveSettled()
    {
        game.World.Day = 7;
        Night(0);
        game.World.Children.ShouldBeEmpty();

        game.World.Day = 8;
        Night(0);
        game.World.Children.Count.ShouldBe(1);
    }

    /// <summary>A marriage from before the day was noted counts from the first night after.</summary>
    [Test]
    public void AnOldMarriageCountsFromNow()
    {
        game.World.Totals.Remove("wed_" + player.Id + "_rowan");

        Night(0);

        game.World.Children.ShouldBeEmpty();
        game.World.Total("wed_" + player.Id + "_rowan").ShouldBe(20);
        game.World.Day = 27;
        Night(0);
        game.World.Children.Count.ShouldBe(1);
    }

    /// <summary>Proposing notes the day of the wedding.</summary>
    [Test]
    public void ProposingNotesTheDay()
    {
        game.World.Totals.Clear();
        game.World.HomeTier = 1;
        Relationship bond = player.Relationship("marigold");
        player.Relationship("rowan").Status = RelationshipStatus.None;
        bond.Status = RelationshipStatus.Dating;
        bond.Points = 2500;
        bond.Level = 5;
        game.Arrive("marigold");
        game.Hold(player, "lantern_pendant");

        game.Services.Social.Give(game.Context, player, "marigold").ShouldBeTrue();

        bond.Status.ShouldBe(RelationshipStatus.Married);
        game.World.Total("wed_" + player.Id + "_marigold").ShouldBe(20);
    }

    /// <summary>A second child waits four weeks, and there is never a third.</summary>
    [Test]
    public void TwoChildrenFourWeeksApartAtMost()
    {
        Night(0);
        game.World.Day = 47;
        Night(0);
        game.World.Children.Count.ShouldBe(1);

        game.World.Day = 48;
        Night(0);
        game.World.Children.Count.ShouldBe(2);
        game.World.Children.Select(child => child.Name).Distinct().Count().ShouldBe(2);
        game.World.Children.Select(child => child.Id).Distinct().Count().ShouldBe(2);

        game.World.Day = 200;
        Night(0);
        game.World.Children.Count.ShouldBe(2);
    }

    /// <summary>Children stand on open floor, clear of the way in, the middle and each other.</summary>
    [Test]
    public void ChildrenKeepToOpenFloor()
    {
        Night(0);
        game.World.Day = 60;
        Night(0);

        for (int night = 0; night < 30; night++)
        {
            game.Services.Family.NewDay(game.Context, home);
            List<Cell> spots = [.. game.World.Children.Select(child => new Cell((int)child.X, (int)child.Y))];

            foreach (Cell spot in spots)
            {
                home.GroundAt(spot).ShouldBeOneOf(Ground.Floor, Ground.Rug);
                home.ObjectAt(spot).ShouldBeNull();
                Apart(spot, home.Places["spawn"]).ShouldBeGreaterThan(2);
                Apart(spot, home.Places["middle"]).ShouldBeGreaterThan(1);
            }

            Apart(spots[0], spots[1]).ShouldBeGreaterThan(1);
        }
    }

    /// <summary>Playing is once a day for each player, and the parent's marriage is the better for it.</summary>
    [Test]
    public void PlayingIsOnceADayAndPleasesTheParent()
    {
        ChildState child = Born();
        Relationship bond = player.Relationship("rowan");
        bond.Points = 1000;
        bond.Level = 2;

        Play(player, child);
        bond.Points.ShouldBe(1030);
        child.Played.ShouldContain(player.Id);
        game.Messages.ShouldContain($"You rock {child.Name}'s cradle.");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "heart" && happened.Map == "home");

        Play(player, child);
        bond.Points.ShouldBe(1030);
        game.Messages.ShouldContain($"{child.Name} is tired out from playing.");

        game.Services.Family.NewDay(game.Context, home);
        child.Played.ShouldBeEmpty();
        bond.Points = 2490;
        bond.Level = 5;
        Play(player, child);
        bond.Points.ShouldBe(2500);
    }

    /// <summary>An older child is played with, and someone who is not the parent may too.</summary>
    [Test]
    public void OthersMayPlayWithAnOlderChild()
    {
        game = new TestGame(7, "Ada", "Bo");
        player = game.Player;
        home = Enlarge();
        ChildState child = new() { Id = 900, Name = "Fern", Player = player.Id, Villager = "rowan", Born = 1, X = TestAt.Of("settlement", 4, 5).X + 0.5f, Y = TestAt.Of("settlement", 4, 5).Y + 0.6f };
        game.World.Children.Add(child);
        game.World.Day = 15;
        PlayerState other = game.State.Players.Values.Last();

        Play(other, child);

        game.Messages.ShouldContain("You play with Fern.");
        other.Relationships.GetValueOrDefault("rowan").ShouldBeNull();
        player.Relationships.GetValueOrDefault("rowan").ShouldBeNull();

        player.Relationship("rowan").Points = 100;
        Play(player, child);
        player.Relationship("rowan").Points.ShouldBe(130);
    }

    /// <summary>A child is played with from beside them, not from across the room.</summary>
    [Test]
    public void AChildIsOutOfReachFromAfar()
    {
        ChildState child = new() { Id = 1, Name = "Pip", Player = player.Id, Villager = "rowan", Born = 1, X = TestAt.Of("settlement", 3, 3).X + 0.5f, Y = TestAt.Of("settlement", 3, 3).Y + 0.6f };
        game.World.Children.Add(child);
        player.Map = "home";
        player.X = 8.5f;
        player.Y = 3.6f;

        game.Services.Family.Play(game.Context, player, new Cell(3, 3)).ShouldBeFalse();
        child.Played.ShouldBeEmpty();
    }

    /// <summary>There is no one to play with away from home or on an empty tile.</summary>
    [Test]
    public void ThereMustBeAChildThere()
    {
        ChildState child = Born();
        Cell at = new((int)child.X, (int)child.Y);

        game.Stand(player, at, "home");
        game.Services.Family.Play(game.Context, player, new Cell(at.X + 3, at.Y)).ShouldBeFalse();
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        game.Services.Family.Play(game.Context, player, at).ShouldBeFalse();
        child.Played.ShouldBeEmpty();
    }

    /// <summary>The night's end brings the family along with the rest of the day.</summary>
    [Test]
    public void SleepingBringsTheNewDayToTheFamily()
    {
        ChildState child = Born();
        child.Played.Add(player.Id);

        game.Sleep();

        child.Played.ShouldBeEmpty();
        home.GroundAt(new Cell((int)child.X, (int)child.Y)).ShouldBeOneOf(Ground.Floor, Ground.Rug);
    }

    /// <summary>A child stops being a baby after two weeks.</summary>
    [Test]
    public void BabiesGrowAfterTwoWeeks()
    {
        ChildState child = new() { Born = 10 };

        child.IsBaby(23).ShouldBeTrue();
        child.IsBaby(24).ShouldBeFalse();
    }

    /// <summary>Children are saved, and the storyteller hears of them.</summary>
    [Test]
    public void ChildrenAreKeptAndDescribed()
    {
        ChildState child = Born();
        game.World.Day += 3;

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.World.Children.ShouldHaveSingleItem().Name.ShouldBe(child.Name);
        using JsonDocument digest = JsonDocument.Parse(game.Services.Digest.World(game.Context));
        JsonElement told = digest.RootElement.GetProperty("children")[0];
        told.GetProperty("name").GetString().ShouldBe(child.Name);
        told.GetProperty("daysOld").GetInt32().ShouldBe(3);
        told.GetProperty("parents").EnumerateArray().Select(parent => parent.GetString()).ShouldBe(["Ada", "Rowan"]);
    }

    private void Marry(PlayerState farmer, string villager)
    {
        game.Arrive(villager);
        farmer.Relationship(villager).Status = RelationshipStatus.Married;
        game.State.Villagers[villager].Partner = farmer.Id;
    }

    private MapState Enlarge()
    {
        game.World.HomeTier = 2;
        return game.State.Maps["home"] = game.Services.Generator.Interior("home", 2, game.Farm.PlaceOf("settlement", "home"));
    }

    private List<string> Night(int roll)
    {
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(roll));
        game.Services.Family.NewDay(context, home);
        return [.. context.Events.Select(happened => happened.Text)];
    }

    private ChildState Born()
    {
        SimContext lucky = new(game.State, game.Services.Catalog, new RiggedRandom(0));
        game.Services.Family.NewDay(lucky, home);
        return game.World.Children.Single();
    }

    private void Play(PlayerState farmer, ChildState child)
    {
        Cell at = new((int)child.X, (int)child.Y);
        game.Stand(farmer, new Cell(at.X - 1, at.Y), "home");
        game.Send(farmer, CommandKind.Interact, at);
    }

    private int Apart(Cell first, Cell second)
        => Math.Max(Math.Abs(first.X - second.X), Math.Abs(first.Y - second.Y));
}
