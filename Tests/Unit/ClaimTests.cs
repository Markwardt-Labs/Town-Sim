namespace Markwardt.TownSim;

/// <summary>Tests that a character belongs to the machine that made it.</summary>
internal sealed class ClaimTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a settlement with one unclaimed character, who is away.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        game.Simulation.Leave("ada");
    }

    /// <summary>The same machine gets its character back, and the secret is never kept as written.</summary>
    [Test]
    public void TheSameMachineGetsItsCharacter()
    {
        PlayerState bo = game.Simulation.Join("Bo", "secret");
        bo.Key.ShouldNotBeNullOrEmpty();
        bo.Key.ShouldNotBe("secret");
        game.Simulation.Leave("bo");

        game.Simulation.Join("BO", "secret").ShouldBeSameAs(bo);
    }

    /// <summary>Another machine, or none, with the same name gets a second character.</summary>
    [Test]
    public void AnotherMachineGetsItsOwn()
    {
        PlayerState bo = game.Simulation.Join("Bo", "secret");
        game.Simulation.Leave("bo");

        PlayerState second = game.Simulation.Join("Bo", "other");

        second.ShouldNotBeSameAs(bo);
        second.Id.ShouldBe("bo 2");
        second.Name.ShouldBe("Bo 2");
        game.Simulation.Leave("bo 2");
        game.Simulation.Join("Bo", "other").ShouldBeSameAs(second);
        game.Simulation.Leave("bo 2");
        game.Simulation.Join("Bo").Id.ShouldBe("bo 3");
    }

    /// <summary>An unclaimed character is claimed by the first machine to play it.</summary>
    [Test]
    public void AnUnclaimedCharacterCanBeClaimed()
    {
        PlayerState ada = game.State.Players["ada"];
        ada.Key.ShouldBeNull();

        game.Simulation.Join("Ada", "mine").ShouldBeSameAs(ada);
        ada.Key.ShouldNotBeNull();
        game.Simulation.Leave("ada");

        game.Simulation.Join("Ada", "theirs").Id.ShouldBe("ada 2");
    }

    /// <summary>Starter seeds and bread come only with a machine's first character.</summary>
    [Test]
    public void SuppliesComeOncePerMachine()
    {
        PlayerState first = game.Simulation.Join("Bo", "secret");
        PlayerState again = game.Simulation.Join("Cy", "secret");

        first.Inventory.CountOf("parsnip_seeds").ShouldBe(15);
        first.Inventory.CountOf("bread").ShouldBe(3);
        again.Inventory.CountOf("parsnip_seeds").ShouldBe(0);
        again.Inventory.CountOf("bread").ShouldBe(0);
        again.Inventory.CountOf("hoe").ShouldBe(1);
        again.Inventory.CountOf("rod").ShouldBe(1);
    }

    /// <summary>A world supplies only its first eight characters.</summary>
    [Test]
    public void SuppliesStopAfterEightCharacters()
    {
        for (int number = 2; number <= 8; number++)
        {
            game.Simulation.Join("P" + number, "key" + number).Inventory.CountOf("bread").ShouldBe(3, $"character {number}");
        }

        PlayerState ninth = game.Simulation.Join("P9", "key9");

        ninth.Inventory.CountOf("bread").ShouldBe(0);
        ninth.Inventory.CountOf("parsnip_seeds").ShouldBe(0);
        ninth.Inventory.CountOf("axe").ShouldBe(1);
    }

    /// <summary>The Harvest Fair pays one prize to a machine, whichever character asks.</summary>
    [Test]
    public void OnePrizePerMachineAtTheFair()
    {
        game.World.Day = 70;
        game.World.Festival = "Harvest Fair";
        game.State.Minutes = 1100;
        PlayerState first = game.Simulation.Join("Bo", "secret");
        PlayerState second = game.Simulation.Join("Cy", "secret");
        PlayerState other = game.Simulation.Join("Di", "elsewhere");
        game.Arrive("rowan");

        foreach (PlayerState player in (PlayerState[])[first, second, other])
        {
            game.Hold(player, "pumpkin");
        }

        int money = game.World.Money;
        Join(first).ShouldBeTrue();
        Join(second).ShouldBeFalse();
        Join(other).ShouldBeTrue();
        game.World.Money.ShouldBe(money + 1120);

        game.Services.Festivals.NewDay(game.Context);
        game.World.Festival = "Harvest Fair";
        Join(second).ShouldBeTrue("each festival starts afresh");
    }

    private bool Join(PlayerState player)
        => game.Services.Festivals.Join(game.Context, player, "rowan");
}
