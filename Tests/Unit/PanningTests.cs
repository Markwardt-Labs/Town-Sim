namespace Markwardt.TownSim;

/// <summary>Tests of panning the shallows, and of notices that ask only for what can be had.</summary>
internal sealed class PanningTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = TestAt.Of("settlement", 38, 41);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player with a pan on the bank of the settlement's pond, where something glints.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, TestAt.Of("settlement", 36, 41), 1);
        game.Stand(player, TestAt.Of("settlement", 37, 41));
        player.Facing = Direction.Right;
        game.Hold(player, "gold_pan");
        // Stirred first, so that the part of the day passing does not sweep the glint away.
        game.Services.Shoals.Update(game.Context);
        game.State.Glints["settlement"] = new ShoalState { X = water.X, Y = water.Y, Left = 2 };
    }

    /// <summary>A pan at a glint turns something up, costs a little energy and in time washes the spot out.</summary>
    [Test]
    public void AGlintCanBeWashedTwice()
    {
        int energy = player.Energy;

        game.Send(player, CommandKind.Use, water);
        player.Energy.ShouldBe(energy - 2);
        game.World.Total("panned").ShouldBe(1);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "pan");
        game.State.Glints.ShouldContainKey("settlement");

        game.Run(1);
        game.Send(player, CommandKind.Use, water);

        game.World.Total("panned").ShouldBe(2);
        game.State.Glints.ShouldNotContainKey("settlement");
    }

    /// <summary>A full pack still spends the swill, so that nobody can turn down washes until the one they want comes up.</summary>
    [Test]
    public void AFullPackDoesNotPickTheWash()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "sword", Count = 1 };
        }

        game.Hold(player, "gold_pan");
        game.Send(player, CommandKind.Use, water);

        game.World.Total("panned").ShouldBe(1);
        game.State.Glints["settlement"].Left.ShouldBe(1);
    }

    /// <summary>A second swill waits for the first to finish.</summary>
    [Test]
    public void OneSwillAtATime()
    {
        game.Send(player, CommandKind.Use, water);
        game.Send(player, CommandKind.Use, water);

        game.World.Total("panned").ShouldBe(1);
    }

    /// <summary>Plain water gives nothing and costs nothing.</summary>
    [Test]
    public void PlainWaterGivesNothing()
    {
        game.State.Glints.Clear();
        int energy = player.Energy;

        game.Use(player, water);

        player.Energy.ShouldBe(energy);
        game.World.Total("panned").ShouldBe(0);
    }

    /// <summary>A notice may ask for what grows now or is gathered somewhere open, and never for what cannot be had.</summary>
    [Test]
    public void NoticesAskOnlyForWhatCanBeHad()
    {
        game.Arrive("marigold", "rowan");
        game.Services.Provisions.Requestable(game.Context, "wood").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "parsnip").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "pumpkin").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "apple").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "coconut").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "diamond").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "ale").ShouldBeFalse();

        game.World.Cleared.Add("causeway");

        game.Services.Provisions.Requestable(game.Context, "coconut").ShouldBeTrue();
        game.Services.Director.PostRequest(game.Context, "rowan", "pumpkin", 2, "Please.").ShouldContain("Nobody");
        game.World.Requests.ShouldBeEmpty();
    }

    /// <summary>A machine that now and then turns something up does not make it harder to ask for, and what is not yet to be had still is not.</summary>
    [Test]
    public void SideYieldsDoNotHideWhatIsGathered()
    {
        game.Services.Provisions.Requestable(game.Context, "fiber").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "wood").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "coal").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "cave_fish").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "black_pearl").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "large_egg").ShouldBeFalse();
        game.Services.Provisions.Requestable(game.Context, "large_milk").ShouldBeFalse();

        game.World.Cleared.Add("rockslide");

        game.Services.Provisions.Requestable(game.Context, "coal").ShouldBeTrue();
        game.Services.Provisions.Requestable(game.Context, "cave_fish").ShouldBeTrue();
    }

    /// <summary>An order left over from a season that has passed is put by, and goes back up with what was brought.</summary>
    [Test]
    public void AStaleOrderIsPutBy()
    {
        game.World.Order = new OrderState { Id = "crates", Given = 6 };
        game.World.Day = 30;
        int money = game.World.Money;

        game.Services.Orders.NewDay(game.Context);

        game.World.Order.ShouldBeNull();
        game.World.Money.ShouldBe(money);
        game.World.SetAside["crates"].ShouldBe(6);

        game.Arrive("marigold", "hazel");
        game.World.Day = 113;
        game.Services.Orders.NewDay(game.Context);

        game.World.Order!.Id.ShouldBe("crates");
        game.World.Order.Given.ShouldBe(6);
        game.World.SetAside.ShouldBeEmpty();
    }

    /// <summary>A villager whose usual spot has something on it stands beside it.</summary>
    [Test]
    public void WorkSpotsMadeSolidAreSteppedRound()
    {
        game.Arrive("rowan");
        Cell work = game.Farm.PlaceOf("settlement", "work_rowan");
        game.Farm.Objects[game.Farm.Index(work)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };

        game.Services.Villagers.Plan(game.Context);
        game.Run(1);

        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.Goal.ShouldNotBe(work);
        game.Farm.IsBlocked(rowan.Goal).ShouldBeFalse();
    }

    /// <summary>What only falls from a creature, or lies past a way still shut, is asked for once it can be won, and a boss's token never.</summary>
    [Test]
    public void SpoilsAreAskedForOnceTheyCanBeWon()
    {
        IProvisions provisions = game.Services.Provisions;
        string[] spoils = ["chitin", "yeti_fur", "tiki_charm", "frost_ore", "lodestone", "moonstone", "golem_core", "wyrm_scale", "king_seal"];

        foreach (string spoil in spoils)
        {
            provisions.Requestable(game.Context, spoil).ShouldBeFalse(spoil);
        }

        foreach (string way in (string[])["dunegate", "icefall", "skiff", "seastair", "bramble", "rockslide"])
        {
            game.World.Cleared.Add(way);
        }

        game.World.Count("depth", 15);

        foreach (string spoil in spoils.SkipLast(1))
        {
            provisions.Requestable(game.Context, spoil).ShouldBeTrue(spoil);
        }

        provisions.Requestable(game.Context, "king_seal").ShouldBeFalse();
    }
}
