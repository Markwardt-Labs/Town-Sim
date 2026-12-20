namespace Markwardt.TownSim;

/// <summary>Tests of making offerings at the forest shrine and of the boons they win.</summary>
internal sealed class ShrineTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell door = TestAt.Of("forest", 11, 9);
    private readonly Cell foot = TestAt.Of("forest", 11, 10);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player before the shrine.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Stand(player, foot, "forest");
        game.Context.Events.Clear();
    }

    /// <summary>A new forest has the shrine, with a way to it from the town side.</summary>
    [Test]
    public void TheShrineCanBeWalkedTo()
    {
        for (int seed = 1; seed <= 5; seed++)
        {
            MapState forest = game.Services.Generator.Forest(seed);
            BuildingState shrine = forest.Buildings.Single(building => building.Id == "shrine");
            shrine.Sprite.ShouldBe("shrine");
            Cell step = new(shrine.Door.X, shrine.Y + shrine.Height);

            Reachable(forest, new Cell(46, 19)).ShouldContain(step, $"seed {seed}");
        }
    }

    /// <summary>Using the shrine's front asks for its page to be opened.</summary>
    [Test]
    public void TheShrineOpensFromItsFront()
    {
        game.Hold(player, null);

        game.Send(player, CommandKind.Interact, door);

        SimEvent opened = game.Context.Events.Single(happened => happened.Kind == SimEventKind.OpenShrine);
        opened.Player.ShouldBe(player.Id);
    }

    /// <summary>What is carried goes toward the offering, no more than it wants, and counts for later.</summary>
    [Test]
    public void OfferingsFillBitByBit()
    {
        Carry("parsnip", 2);

        Offer("verdant");

        Given("verdant", "parsnip").ShouldBe(2);
        player.Inventory.CountOf("parsnip").ShouldBe(0);
        game.World.Boons.ShouldBeEmpty();
        game.Messages.ShouldContain("The shrine accepts your gifts.");

        Carry("parsnip", 10);
        Carry("cauliflower", 1);
        Carry("wood", 4);
        Offer("verdant");

        Given("verdant", "parsnip").ShouldBe(5);
        Given("verdant", "cauliflower").ShouldBe(1);
        player.Inventory.CountOf("parsnip").ShouldBe(7);
        player.Inventory.CountOf("wood").ShouldBe(4);

        game.Context.Events.Clear();
        Carry("cauliflower", 1);
        player.Inventory.Remove("parsnip", 7);
        Offer("verdant");
        game.Messages.ShouldContain("The shrine accepts your gift.");
    }

    /// <summary>Nothing wanted, or an offering asked for wrongly, changes nothing.</summary>
    [Test]
    public void BadOfferingsAreRefused()
    {
        Offer("verdant");
        game.Messages.ShouldContain("You carry nothing this offering still wants.");

        Carry("parsnip", 5);
        game.Context.Events.Clear();
        Offer("nonsense");
        game.World.Boons.Add("verdant");
        Offer("verdant");
        game.World.Boons.Clear();
        game.Stand(player, TestAt.Of("forest", 20, 20));
        Offer("verdant");

        player.Inventory.CountOf("parsnip").ShouldBe(5);
        Given("verdant", "parsnip").ShouldBe(0);
        game.Context.Events.ShouldBeEmpty();
    }

    /// <summary>Several hands fill an offering, and its boon blesses everyone, even those away.</summary>
    [Test]
    public void ACompleteOfferingBlessesEveryone()
    {
        game.Simulation.Join("Bo");
        PlayerState friend = game.State.Players["bo"];
        game.Simulation.Leave("bo");
        player.Fullness = 10;
        Fill("sun");

        Offer("sun");

        game.World.Boons.ShouldBe(["sun"]);
        game.World.Total("offerings").ShouldBe(1);
        player.MaxFullness.ShouldBe(1120);
        player.Fullness.ShouldBe(130);
        friend.MaxFullness.ShouldBe(1120);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Announce && happened.Text == "The Offering of Sun is complete! Everyone's stomach holds 120 more.");

        game.Simulation.Join("Cy").MaxFullness.ShouldBe(1120);
    }

    /// <summary>Someone who joins later is given the boons won without them.</summary>
    [Test]
    public void LatecomersGetTheBoons()
    {
        game.Simulation.Join("Bo");
        game.Simulation.Leave("bo");
        game.World.Boons.Add("heart");

        PlayerState friend = game.Simulation.Join("Bo");

        friend.MaxHealth.ShouldBe(130);
        friend.Health.ShouldBe(130);
    }

    /// <summary>All six offerings fill the bowl with gold and light the shrine.</summary>
    [Test]
    public void EveryOfferingLightsTheShrine()
    {
        int money = game.World.Money;

        foreach (OfferingInfo offering in game.Services.Catalog.Offerings)
        {
            game.World.Money.ShouldBe(money);
            game.Context.ChangedMaps.Clear();
            Fill(offering.Id);
            Offer(offering.Id);
        }

        game.World.Boons.Count.ShouldBe(6);
        game.World.Money.ShouldBe(money + 10000);
        game.State.MapOf("forest")!.Buildings.Single(building => building.Id == "shrine").Sprite.ShouldBe("shrine_lit");
        game.Context.ChangedMaps.ShouldContain(game.State.MapOf("forest")!.Id);
        player.MaxFullness.ShouldBe(1120);
        player.MaxHealth.ShouldBe(130);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("shrine");
    }

    /// <summary>The boon of plenty adds a tenth to every sale, on top of the market.</summary>
    [Test]
    public void PlentyRaisesPrices()
    {
        game.World.SaleOf(100).ShouldBe(100);
        game.World.Boons.Add("plenty");
        game.World.SaleOf(100).ShouldBe(110);
        game.Services.Economy.ValueOf(game.Context, game.Player, "cauliflower").ShouldBe(game.Services.Catalog.Items["cauliflower"].Price * 110 / 100);
        game.World.Projects.Add("market");
        game.World.SaleOf(100).ShouldBe(125);
        game.World.Boons.Clear();
        game.World.SaleOf(100).ShouldBe(115);
    }

    /// <summary>The verdant boon sometimes grows a watered crop two days in one night.</summary>
    [Test]
    public void VerdantCropsSometimesLeapAhead()
    {
        Grown(false, 0).ShouldBe(1);
        Grown(true, 0).ShouldBe(2);
        Grown(true, 3).ShouldBe(1);
    }

    private int Grown(bool blessed, int roll)
    {
        TestGame night = new();
        Cell plot = TestAt.Of("forest", 14, 34);
        night.Clear(night.Farm, plot);
        SoilState soil = new() { Crop = "parsnip", Watered = true };
        night.Farm.Soil[night.Farm.Index(plot)] = soil;

        if (blessed)
        {
            night.World.Boons.Add("verdant");
        }

        night.Services.Days.Advance(new SimContext(night.State, night.Services.Catalog, new RiggedRandom(roll)));
        return soil.Days;
    }

    private void Offer(string offering)
        => game.Send(player, CommandKind.Offer, text: offering);

    private int Given(string offering, string item)
        => game.Services.Shrine.Given(game.World, offering, item);

    private void Carry(string item, int count)
        => player.Inventory.Add(game.Services.Catalog.Items[item], count);

    private void Fill(string offering)
    {
        foreach ((string item, int needed) in game.Services.Catalog.Offerings.Single(known => known.Id == offering).Needs)
        {
            Carry(item, needed);
        }
    }

    private HashSet<Cell> Reachable(MapState map, Cell from)
    {
        HashSet<Cell> seen = [from];
        Queue<Cell> next = new([from]);

        while (next.TryDequeue(out Cell at))
        {
            foreach (Cell cell in (Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)])
            {
                if (!map.IsBlocked(cell) && seen.Add(cell))
                {
                    next.Enqueue(cell);
                }
            }
        }

        return seen;
    }
}
