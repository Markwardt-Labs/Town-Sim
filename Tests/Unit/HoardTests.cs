namespace Markwardt.TownSim;

/// <summary>Tests of treasure maps and the treasures they lead to.</summary>
internal sealed class HoardTests(Node testScene) : TestClass(testScene)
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
        game.Context.Events.Clear();
    }

    /// <summary>A map read while nowhere is open is kept.</summary>
    [Test]
    public void KeepsTheMapWhenNowhereIsOpen()
    {
        Read();

        player.Treasure.ShouldBeNull();
        player.Held.ShouldBe("treasure_map");
    }

    /// <summary>Reading marks open ground in an opened area, and only one hunt runs at a time.</summary>
    [Test]
    public void MarksASpotInOpenCountry()
    {
        game.World.Cleared.Add("log");
        Read();

        TreasureState hunt = player.Treasure.ShouldNotBeNull();
        hunt.Map.ShouldBe("overworld");
        MapState forest = game.State.MapOf("forest")!;
        Cell spot = new(hunt.X, hunt.Y);
        forest.IsBlocked(spot).ShouldBeFalse();
        forest.ObjectAt(spot).ShouldBeNull();
        player.Inventory.CountOf("treasure_map").ShouldBe(0);

        Read();
        player.Inventory.CountOf("treasure_map").ShouldBe(1);
        player.Treasure.ShouldBeSameAs(hunt);
    }

    /// <summary>Every seed offers a spot in every area that can be opened.</summary>
    [Test]
    public void FindsSpotsOnManySeeds()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            TestGame other = new(seed);

            foreach (ObstacleInfo obstacle in other.Services.Catalog.Obstacles)
            {
                other.World.Cleared.Add(obstacle.Id);
            }

            for (int attempt = 0; attempt < 12; attempt++)
            {
                other.Player.Treasure = null;
                other.Hold(other.Player, "treasure_map");
                other.Use(other.Player, TestAt.Of("settlement", 15, 34));
                other.Player.Treasure.ShouldNotBeNull($"seed {seed}");
            }
        }
    }

    /// <summary>The place an X lies is named as one would say it.</summary>
    [Test]
    public void NamesThePlace()
    {
        foreach (ObstacleInfo obstacle in game.Services.Catalog.Obstacles)
        {
            game.World.Cleared.Add(obstacle.Id);
        }

        for (int attempt = 0; attempt < 80; attempt++)
        {
            player.Treasure = null;
            Read();
        }

        game.Messages.ShouldContain(message => message.StartsWith("An X on the coast.", StringComparison.Ordinal));
        game.Messages.ShouldContain(message => message.StartsWith("An X by the river.", StringComparison.Ordinal));
        game.Messages.ShouldNotContain(message => message.StartsWith("An X in the coast", StringComparison.Ordinal) || message.StartsWith("An X in the river", StringComparison.Ordinal));
    }

    /// <summary>The hoe raises the treasure, for whoever digs it.</summary>
    [Test]
    public void TheHoeRaisesIt()
    {
        player.Treasure = new TreasureState { Map = game.Farm.Id, X = ahead.X, Y = ahead.Y };
        int money = game.World.Money;
        game.Hold(player, "hoe");
        game.Use(player, ahead);

        player.Treasure.ShouldBeNull();
        game.World.Money.ShouldBeGreaterThanOrEqualTo(money + 400);
        game.World.Total("hoards").ShouldBe(1);
        game.Farm.SoilAt(ahead).ShouldBeNull("the swing went on the treasure");
        game.Messages.ShouldContain(message => message.StartsWith("Ada unearthed", StringComparison.Ordinal));
    }

    /// <summary>A snowman built over the spot is knocked down by the hoe, its hat left lying, and the treasure is raised.</summary>
    [Test]
    public void TheHoeKnocksDownAFigureOnTheSpot()
    {
        player.Treasure = new TreasureState { Map = game.Farm.Id, X = ahead.X, Y = ahead.Y };
        game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Figure, Item = "snow_figure", Health = 3, Text = "straw_hat" };
        game.Hold(player, "hoe");
        game.Use(player, ahead);

        game.Farm.ObjectAt(ahead).ShouldBeNull();
        (player.Inventory.CountOf("straw_hat") + game.State.Drops.Count(drop => drop.Item == "straw_hat")).ShouldBe(1);
        player.Treasure.ShouldBeNull();
        game.World.Total("hoards").ShouldBe(1);
    }

    /// <summary>A figure on an ordinary tile is left standing by the hoe.</summary>
    [Test]
    public void TheHoeLeavesOtherFiguresStanding()
    {
        game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = ObjectKind.Figure, Item = "snow_figure", Health = 3 };
        game.Hold(player, "hoe");
        game.Use(player, ahead);

        game.Farm.ObjectAt(ahead).ShouldNotBeNull();
    }

    /// <summary>The director cannot hand maps out in the mail.</summary>
    [Test]
    public void NoLetterEnclosesAMap()
    {
        game.Services.Director.SendLetter(game.Context, "A", "hello", "treasure_map").ShouldStartWith("Sent without the gift");
        game.World.Letters[^1].Gift.ShouldBeNull();
    }

    private void Read()
    {
        game.Hold(player, "treasure_map");
        game.Use(player, ahead);
    }
}
