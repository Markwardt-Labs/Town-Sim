namespace Markwardt.TownSim;

/// <summary>Tests of sunken chests and of the wyrm's trophy.</summary>
internal sealed class TreasureTests(Node testScene) : TestClass(testScene)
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

    /// <summary>A lucky catch drags up a chest, whose first prize may be the pirate hat.</summary>
    [Test]
    public void AChestMayHoldThePirateHat()
    {
        Land("carp", new RiggedRandom(0));

        player.Inventory.CountOf("pirate_hat").ShouldBe(1);
        game.World.Total("treasures").ShouldBe(1);
        game.Messages.ShouldContain("A sunken chest came up too: Pirate Hat!");
    }

    /// <summary>A farmer who carries or wears the pirate hat is not given another.</summary>
    [Test]
    public void ThePirateHatComesOnce()
    {
        player.Inventory.Add(game.Services.Catalog.Items["pirate_hat"]);
        Land("carp", new RiggedRandom(0));
        player.Inventory.CountOf("pirate_hat").ShouldBe(1);
        player.Inventory.CountOf("bait").ShouldBe(10);
        game.Messages.ShouldContain("A sunken chest came up too: Bait x10!");

        player.Inventory.Remove("pirate_hat");
        player.Hat = "pirate_hat";
        Land("carp", new RiggedRandom(0));

        player.Inventory.CountOf("pirate_hat").ShouldBe(0);
        player.Inventory.CountOf("bait").ShouldBe(19, "ten more, less the one that went with the bite");
    }

    /// <summary>Most catches bring up no chest, and a boot never does.</summary>
    [Test]
    public void OtherCatchesBringNoChest()
    {
        Land("carp", new RiggedRandom(10));
        Land("old_boot", new RiggedRandom(0));

        game.World.Total("treasures").ShouldBe(0);
        player.Inventory.CountOf("pirate_hat").ShouldBe(0);
    }

    /// <summary>A chest that was not hooked stays on the bottom, and none comes up without a fish.</summary>
    [Test]
    public void AChestHasToBeWon()
    {
        Land("carp", new RiggedRandom(0), lifted: false);
        game.World.Total("treasures").ShouldBe(0);

        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        game.Services.Fishing.Update(new SimContext(game.State, game.Services.Catalog, new RiggedRandom(0)), player, 0.1f);
        player.Snagged.ShouldBeTrue();
        game.Services.Fishing.Finish(game.Context, player, false, true);
        player.Snagged.ShouldBeFalse();
        game.World.Total("treasures").ShouldBe(0);
    }

    /// <summary>Over many catches every kind of prize turns up, and ten chests earn the achievement.</summary>
    [Test]
    public void ChestsHoldAVarietyOfThings()
    {
        Random random = new(11);
        HashSet<string> found = [];

        for (int cast = 0; cast < 4000; cast++)
        {
            for (int slot = 0; slot < player.Inventory.Count; slot++)
            {
                player.Inventory[slot] = null;
            }

            game.World.Books.Clear();
            Land("carp", random);
            found.UnionWith(player.Inventory.Where(stack => stack is not null && stack.Item is not ("carp" or "message_bottle" or "river_shrimp")).Select(stack => stack!.Item));
        }

        found.ShouldBe(["bait", "geode", "gold_ore", "ancient_coin", "silver_ring", "amethyst", "bomb", "ruby", "diamond", "pirate_hat", "treasure_map"], ignoreOrder: true);
        game.World.Total("treasures").ShouldBeInRange(300, 500);

        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("treasure");
    }

    /// <summary>Everyone on the floor where a wyrm falls gets the horned helm, once.</summary>
    [Test]
    public void SlayingAWyrmEarnsTheHelm()
    {
        game = new TestGame(7, "Ada", "Bo", "Cy", "Di");
        List<PlayerState> players = [.. game.State.Players.Values];
        MapState mine = game.Services.Actions.Map(game.Context, "mine15");
        game.State.Enemies.Clear();

        foreach (PlayerState one in players.Take(3))
        {
            game.Stand(one, new Cell(15, 11), "mine15");
        }

        players[1].Hat = "horned_helm";
        players[2].Inventory.Add(game.Services.Catalog.Items["horned_helm"]);

        for (int kill = 0; kill < 2; kill++)
        {
            game.Services.Combat.Spawn(game.Context, "wyrm", mine, new Cell(15, 10));
            game.Services.Combat.Wound(game.Context, players[0], game.State.Enemies[^1], 10000);
        }

        players[0].Inventory.CountOf("horned_helm").ShouldBe(1);
        players[1].Inventory.CountOf("horned_helm").ShouldBe(0);
        players[2].Inventory.CountOf("horned_helm").ShouldBe(1);
        players[3].Inventory.CountOf("horned_helm").ShouldBe(0);
    }

    private void Land(string fish, Random random, bool lifted = true)
    {
        SimContext context = new(game.State, game.Services.Catalog, random);
        player.Activity = PlayerActivity.Casting;
        player.ActivitySeconds = 0;
        game.Services.Fishing.Update(context, player, 0.1f);
        player.Hooked = fish;
        game.Services.Fishing.Finish(context, player, true, lifted);
        game.Context.Events.AddRange(context.Events);
    }
}
