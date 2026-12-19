namespace Markwardt.TownSim;

/// <summary>Tests of the favors villagers ask of good friends.</summary>
internal sealed class ErrandTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with Rowan in town.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("rowan");
    }

    /// <summary>Each villager asks one favor, for things and a hat that exist.</summary>
    [Test]
    public void EveryVillagerHasOneErrand()
    {
        Catalog catalog = game.Services.Catalog;

        catalog.Errands.Select(errand => errand.Villager).ShouldBe(catalog.Villagers.Select(villager => villager.Id), ignoreOrder: true);
        catalog.Errands.Select(errand => errand.Hat).ShouldBeUnique();

        foreach (ErrandInfo errand in catalog.Errands)
        {
            catalog.Items[errand.Hat].Kind.ShouldBe(ItemKind.Hat, errand.Villager);
            errand.Needs.ShouldNotBeEmpty();
            errand.Needs.ShouldAllBe(need => need.Value > 0 && catalog.Items.ContainsKey(need.Key), errand.Villager);
            errand.Reward.ShouldBePositive();
            errand.Title.ShouldNotBeEmpty();
            errand.Ask.ShouldNotBeEmpty();
            errand.Thanks.ShouldNotBeEmpty();
        }
    }

    /// <summary>An errand is only asked of a friend of four hearts who has not run it.</summary>
    [Test]
    public void AnErrandNeedsFourHearts()
    {
        Open("rowan").ShouldBeNull();

        player.Relationship("rowan").Points = 999;

        player.Relationship("rowan").Level = 1;
        Open("rowan").ShouldBeNull();

        player.Relationship("rowan").Points = 1000;

        player.Relationship("rowan").Level = 2;
        Open("rowan")!.Hat.ShouldBe("carpenters_cap");
        Open("nobody").ShouldBeNull();

        player.Errands.Add("rowan");
        Open("rowan").ShouldBeNull();
    }

    /// <summary>Handing it all over pays, befriends, is remembered and gives the hat, once.</summary>
    [Test]
    public void AnErrandIsRunOnce()
    {
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        Carry("rowan");
        Carry("rowan");
        int money = game.World.Money;

        Deliver("rowan");

        player.Errands.ShouldBe(["rowan"]);
        player.Inventory.CountOf("wood").ShouldBe(100);
        player.Inventory.CountOf("stone").ShouldBe(50);
        player.Inventory.CountOf("copper_bar").ShouldBe(2);
        player.Inventory.CountOf("carpenters_cap").ShouldBe(1);
        player.Relationship("rowan").Points.ShouldBe(1250);
        game.World.Money.ShouldBe(money + 300);
        game.World.Total("errands").ShouldBe(1);
        game.State.Villagers["rowan"].Memories.ShouldHaveSingleItem().ShouldContain("ran my errand, a proper frame");
        game.Messages.ShouldContain("Ada finished Rowan's errand and was given the carpenter's cap.");

        Deliver("rowan");

        player.Inventory.CountOf("wood").ShouldBe(100);
        game.World.Money.ShouldBe(money + 300);
        player.Inventory.CountOf("carpenters_cap").ShouldBe(1);
        player.Inventory.CountOf("crown").ShouldBe(0);
    }

    /// <summary>Nothing is taken when something is short.</summary>
    [Test]
    public void AShortDeliveryTakesNothing()
    {
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 100);

        Deliver("rowan");

        player.Errands.ShouldBeEmpty();
        player.Inventory.CountOf("wood").ShouldBe(100);
        game.Messages.ShouldContain("You do not have all of it yet.");
    }

    /// <summary>A villager who has not come, an unknown one, or one not yet close, is ignored.</summary>
    [Test]
    public void OthersAreIgnored()
    {
        Carry("rowan");
        Carry("marigold");
        player.Relationship("marigold").Points = 1000;
        player.Relationship("marigold").Level = 2;
        game.State.Villagers["marigold"].Arrived = false;

        Deliver("rowan");
        Deliver("marigold");
        Deliver("nobody");

        player.Errands.ShouldBeEmpty();
        player.Inventory.CountOf("wood").ShouldBe(100);
        player.Inventory.CountOf("parsnip").ShouldBe(5);
        game.Messages.ShouldBeEmpty();
    }

    /// <summary>With the pack still full after handing over, the hat is left at their feet.</summary>
    [Test]
    public void AHatWithNoRoomIsDropped()
    {
        player.Relationship("rowan").Points = 1000;
        player.Relationship("rowan").Level = 2;

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = new ItemStack { Item = "axe", Count = 1 };
        }

        player.Inventory[0] = new ItemStack { Item = "wood", Count = 101 };
        player.Inventory[1] = new ItemStack { Item = "stone", Count = 51 };
        player.Inventory[2] = new ItemStack { Item = "copper_bar", Count = 3 };

        Deliver("rowan");

        game.State.Drops.ShouldContain(drop => drop.Item == "carpenters_cap");
        player.Errands.ShouldContain("rowan");
    }

    /// <summary>The last errand brings the valley's crown and the achievement.</summary>
    [Test]
    public void EveryErrandEarnsTheCrown()
    {
        List<string> all = [.. game.Services.Catalog.Errands.Select(errand => errand.Villager)];
        game.Arrive([.. all]);

        foreach (string villager in all)
        {
            player.Inventory.CountOf("crown").ShouldBe(0);
            player.Relationship(villager).Points = 1000;
            player.Relationship(villager).Level = 2;
            Carry(villager);
            Deliver(villager);

            for (int slot = 0; slot < player.Inventory.Count; slot++)
            {
                if (player.Inventory[slot] is { } held && held.Item != "crown" && game.Services.Catalog.Items[held.Item].Kind == ItemKind.Hat)
                {
                    player.Inventory[slot] = null;
                }
            }
        }

        player.Errands.Count.ShouldBe(all.Count);
        player.Inventory.CountOf("crown").ShouldBe(1);
        game.Messages.ShouldContain("Every neighbor has had help from Ada, who is given the valley's crown.");
        game.World.Total("errands").ShouldBe(all.Count);

        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("errands");
    }

    /// <summary>The storyteller is told what a villager is waiting on this farmer for.</summary>
    [Test]
    public void TheStorytellerHearsOfTheErrand()
    {
        Told().ShouldNotContain("cut one house");
        Told().ShouldNotContain(game.Services.Catalog.Errands.Single(errand => errand.Villager == "rowan").Ask);

        player.Relationship("rowan").Points = 1000;

        player.Relationship("rowan").Level = 2;

        Told().ShouldContain("I want to frame one house in this valley the old way.");
    }

    private string Told()
        => JsonSerializer.Serialize(game.Services.Digest.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "rowan", Ticket = 1 }));

    private ErrandInfo? Open(string villager)
        => game.Services.Errands.Open(game.Services.Catalog, player, villager);

    private void Carry(string villager)
    {
        foreach ((string item, int count) in game.Services.Catalog.Errands.Single(errand => errand.Villager == villager).Needs)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count);
        }
    }

    private void Deliver(string villager)
        => game.Send(player, CommandKind.Errand, text: villager);
}
