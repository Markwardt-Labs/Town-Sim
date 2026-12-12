namespace Markwardt.TownSim;

/// <summary>Tests of the tackle tied to a fishing line.</summary>
internal sealed class TackleTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Tackle is fitted from the pack, swapped and taken off with its own number.</summary>
    [Test]
    public void TackleIsFittedSwappedAndTakenOff()
    {
        player.Inventory[15] = new ItemStack { Item = "spinner", Count = 1 };
        player.Inventory[16] = new ItemStack { Item = "cork_bobber", Count = 1 };
        player.Hat = "crown";

        Equip(15);
        player.Tackle.ShouldBe("spinner");
        player.Inventory[15].ShouldBeNull();

        Equip(16);
        player.Tackle.ShouldBe("cork_bobber");
        player.Inventory[16]!.Item.ShouldBe("spinner");

        Equip(-3);
        player.Tackle.ShouldBeNull();
        player.Hat.ShouldBe("crown");
        player.Inventory.CountOf("cork_bobber").ShouldBe(1);

        Equip(-3);
        player.Inventory.CountOf("cork_bobber").ShouldBe(1);
    }

    /// <summary>With a full pack the tackle stays on the line.</summary>
    [Test]
    public void AFullPackKeepsTheTackleOn()
    {
        player.Tackle = "spinner";

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }

        Equip(-3);

        player.Tackle.ShouldBe("spinner");
        game.Messages.ShouldContain("Your pack is full.");
    }

    /// <summary>Finn sells all three, and what is fitted is saved.</summary>
    [Test]
    public void FinnSellsTackleAndItIsKept()
    {
        new string[] { "spinner", "cork_bobber", "treasure_hook" }.ShouldBeSubsetOf(game.Services.Catalog.Villager("finn")!.Stock.Select(offer => offer.Item));
        player.Tackle = "treasure_hook";

        GameState read = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State));

        read.Players[player.Id].Tackle.ShouldBe("treasure_hook");
    }

    /// <summary>A spinner brings a bite in less than three quarters of the time.</summary>
    [Test]
    public void ASpinnerShortensTheWait()
    {
        float plain = Wait(null);
        Wait("spinner").ShouldBe(plain * 0.7f, 0.001f);
        Wait("cork_bobber").ShouldBe(plain);
    }

    /// <summary>A cork bobber takes twelve from the fight.</summary>
    [Test]
    public void ACorkBobberCalmsTheFish()
    {
        player.Practice.Clear();
        int plain = Difficulty(null);

        plain.ShouldBeGreaterThan(17, "the fish drawn must leave room to be calmed");
        Difficulty("cork_bobber").ShouldBe(plain - 12);
        Difficulty("spinner").ShouldBe(plain);
    }

    /// <summary>A treasure hook brings a sunken chest up on rolls a plain line would not.</summary>
    [Test]
    public void ATreasureHookFindsMoreChests()
    {
        Chests(null, 9).ShouldBe(1);
        Chests(null, 10).ShouldBe(0);
        Chests("treasure_hook", 29).ShouldBe(1);
        Chests("treasure_hook", 30).ShouldBe(0);
    }

    private void Equip(int slot)
        => game.Send(player, CommandKind.Equip, number: slot);

    private float Wait(string? tackle)
    {
        player.Tackle = tackle;
        player.Inventory.Remove("bait", player.Inventory.CountOf("bait"));
        Cell water = Water();
        game.Services.Fishing.Cast(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(1)), player, water).ShouldBeTrue();
        return player.ActivitySeconds;
    }

    private int Difficulty(string? tackle)
    {
        player.Tackle = tackle;
        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(20));
        game.Services.Fishing.Update(context, player, 0.1f);
        return (int)context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
    }

    private int Chests(string? tackle, int roll)
    {
        player.Tackle = tackle;
        SimContext context = new(game.State, game.Services.Catalog, new RiggedRandom(roll));
        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        int before = game.World.Total("treasures");
        game.Services.Fishing.Update(context, player, 0.1f);
        player.Hooked = "carp";
        game.Services.Fishing.Finish(context, player, true, true);
        return game.World.Total("treasures") - before;
    }

    private Cell Water()
    {
        MapState farm = game.Farm;
        return farm.CellAt(Enumerable.Range(0, farm.Width * farm.Height).First(index => farm.GroundAt(farm.CellAt(index)) == Ground.Water));
    }
}
