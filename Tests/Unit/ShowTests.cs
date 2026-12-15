namespace Markwardt.TownSim;

/// <summary>Tests of the Valley Show and of the crown being handed out once.</summary>
internal sealed class ShowTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world on the seventh day.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.World.Day = 7;
        game.World.Money = 0;
    }

    /// <summary>Five fine and varied things win gold, which brings one rosette to keep.</summary>
    [Test]
    public void AFineSpreadWinsGold()
    {
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");

        game.Services.Show.Judge(game.Context);

        game.World.Money.ShouldBe(500);
        game.World.Total("show_golds").ShouldBe(1);
        player.Inventory.CountOf("show_rosette").ShouldBe(1);

        game.World.Day = 14;
        Stand("fire_opal", "angora_cloth", "lake_trout", "wool", "black_pearl");
        game.Services.Show.Judge(game.Context);
        player.Inventory.CountOf("show_rosette").ShouldBe(1);
    }

    /// <summary>The rosette and the racing trophy are won only once, so neither the bin nor a shop takes them, and each still counts as fine on show.</summary>
    [Test]
    public void AwardsAreNeverBought()
    {
        game.Arrive("marigold");

        foreach (string award in (string[])["show_rosette", "racing_trophy"])
        {
            game.Services.Economy.ValueOf(game.Context, player, award).ShouldBe(0);
            game.Hold(player, award);
            game.Send(player, CommandKind.Sell, number: 11, other: 1);
            player.Inventory.CountOf(award).ShouldBe(1);

            Cell bin = game.Farm.Objects.Where(pair => pair.Value.Kind == ObjectKind.ShippingBin).Select(pair => game.Farm.CellAt(pair.Key)).First();
            game.Stand(player, new Cell(bin.X, bin.Y + 1));
            game.Send(player, CommandKind.Interact, bin);

            player.Inventory.CountOf(award).ShouldBe(1);
            game.World.Money.ShouldBe(0);
            game.Services.Catalog.Items[award].Price.ShouldBe(100);
            player.Inventory[11] = null;
        }
    }

    /// <summary>The same things shown again score little, and copies score once.</summary>
    [Test]
    public void WhatWasSeenBeforeScoresLittle()
    {
        Stand("diamond", "diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");
        game.Services.Show.Judge(game.Context);
        int first = game.World.Money;

        game.World.Day = 14;
        game.Services.Show.Judge(game.Context);

        first.ShouldBeGreaterThan(0);
        game.World.Money.ShouldBe(first, "a display left standing wins nothing again");
    }

    /// <summary>A week with nothing on show lets the same things count as fresh the week after.</summary>
    [Test]
    public void AnEmptyWeekClearsWhatWasSeen()
    {
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");
        game.Services.Show.Judge(game.Context);
        int first = game.World.Money;

        game.World.Day = 14;
        game.Farm.Objects.Clear();
        game.Services.Show.Judge(game.Context);

        game.World.Day = 21;
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");
        game.Services.Show.Judge(game.Context);

        first.ShouldBeGreaterThan(0);
        game.World.Money.ShouldBeGreaterThan(first);
    }

    /// <summary>A display wider than the five that count does not take turns with itself.</summary>
    [Test]
    public void ALeftDisplayOfTenWinsOnce()
    {
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle", "fire_opal", "angora_cloth", "lake_trout", "wool", "black_pearl");
        game.Services.Show.Judge(game.Context);
        game.World.Money = 0;

        for (int week = 2; week <= 4; week++)
        {
            game.World.Day = week * 7;
            game.Services.Show.Judge(game.Context);
        }

        game.World.Money.ShouldBe(0);
    }

    /// <summary>A rosette there is no room for waits in the mail, even for one down the mine.</summary>
    [Test]
    public void AFullPackHasTheRosetteMailed()
    {
        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "stone", Count = 1 };
        }

        game.Stand(player, new Cell(2, 2), "mine1");
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");

        game.Services.Show.Judge(game.Context);

        game.State.Drops.ShouldNotContain(drop => drop.Item == "show_rosette");
        game.World.Letters.ShouldContain(letter => letter.Gift == "show_rosette" && !letter.Read);
    }

    /// <summary>A crown stored after saves were looked over leaves others still able to earn theirs.</summary>
    [Test]
    public void StoredCrownsAreNotedOnlyOnce()
    {
        foreach (ErrandInfo errand in game.Services.Catalog.Errands.Where(errand => errand.Villager != "odile"))
        {
            player.Errands.Add(errand.Villager);
        }

        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Contents = [new ItemStack { Item = "crown", Count = 1 }] };
        game.Farm.Objects[game.Farm.Index(new Cell(24, 32))] = chest;

        game.Services.Upgrade.Apply(game.State);

        player.Crowned.ShouldBeFalse();

        // A save from before anything was noted is still looked over.
        game.World.Count("crowns_noted", -1);
        game.Services.Upgrade.Apply(game.State);

        player.Crowned.ShouldBeTrue();
    }

    /// <summary>Nothing is judged on other days or with nothing on show.</summary>
    [Test]
    public void ThereIsNoShowWithoutEntries()
    {
        game.Services.Show.Judge(game.Context);
        game.Messages.ShouldBeEmpty();

        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");
        game.World.Day = 8;
        game.Services.Show.Judge(game.Context);
        game.World.Money.ShouldBe(0);
    }

    /// <summary>The show is judged as its day ends, and announced beforehand that morning.</summary>
    [Test]
    public void TheShowIsJudgedOvernight()
    {
        game.World.Day = 6;
        Stand("diamond", "truffle_oil", "tidewarden", "cheesecake", "truffle");

        game.Sleep();
        game.Messages.ShouldContain("The Valley Show judges your pedestals when the day ends.");
        game.World.Money.ShouldBe(0);

        game.Sleep();
        game.World.Money.ShouldBe(500);
    }

    /// <summary>A crown put away in a chest is not handed out a second time.</summary>
    [Test]
    public void TheCrownIsGivenOnce()
    {
        player.Crowned = true;

        foreach (ErrandInfo errand in game.Services.Catalog.Errands)
        {
            if (errand.Villager != "rowan")
            {
                player.Errands.Add(errand.Villager);
            }
        }

        Cell villager = game.Meet(player, "rowan");
        ErrandInfo last = game.Services.Catalog.Errands.Single(errand => errand.Villager == "rowan");
        player.Relationship("rowan").Points = 2000;

        foreach ((string item, int count) in last.Needs)
        {
            game.Context.Give(player, item, count);
        }

        game.Send(player, CommandKind.Errand, villager, text: "rowan");

        player.Errands.ShouldContain("rowan");
        player.Inventory.CountOf("crown").ShouldBe(0);
    }

    /// <summary>An animal standing at the coop door does not take the door's place.</summary>
    [Test]
    public void TheCoopDoorIsNeverBlockedByAnAnimal()
    {
        BuildingState coop = new() { Id = "coop", Sprite = "coop", X = 40, Y = 30, Width = 4, Height = 3 };
        game.Farm.Buildings.Add(coop);
        AnimalState hen = new() { Id = 1, Kind = "chicken", Name = "Hen", X = coop.Door.X + 0.5f, Y = coop.Door.Y + 0.9f };
        game.State.Animals.Add(hen);
        game.Stand(player, new Cell(coop.Door.X, coop.Door.Y + 1));

        game.Services.Ranch.Tend(game.Context, player, coop.Door).ShouldBeFalse();

        hen.Petted.ShouldBeFalse();
    }

    private void Stand(params string[] shown)
    {
        for (int index = 0; index < shown.Length; index++)
        {
            Cell cell = new(24 + (index * 2), 32);
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "pedestal", Text = shown[index] };
        }
    }
}
