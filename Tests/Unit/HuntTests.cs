namespace Markwardt.TownSim;

/// <summary>Tests of the wardens' monster tallies.</summary>
internal sealed class HuntTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>A full tally brings one letter with the gift, once.</summary>
    [Test]
    public void AFullTallyIsRewardedOnce()
    {
        int money = game.World.Money;
        game.World.Count("slain_slime", 39);
        game.Services.Achievements.Check(game.Context);
        Letters().ShouldBeEmpty();
        game.World.Hunted.ShouldBeEmpty();

        game.World.Count("slain_slime");
        game.Services.Achievements.Check(game.Context);
        game.World.Count("slain_slime", 50);
        game.Services.Achievements.Check(game.Context);

        Letter letter = Letters().ShouldHaveSingleItem();
        letter.Gift.ShouldBe("slime_cap");
        letter.Text.ShouldContain("seen off 40 times over");
        letter.Day.ShouldBe(game.World.Day);
        game.World.Hunted.ShouldBe(["slime"]);
        game.Messages.Count(message => message == "The wardens have sent something. Ask the courier for it.").ShouldBe(1);
        game.World.Money.ShouldBe(money);
    }

    /// <summary>The tally is paid as the game runs, and stays paid after a save.</summary>
    [Test]
    public void TalliesArePaidWhileRunningAndSaved()
    {
        game.World.Count("slain_bat", 25);

        game.Run(2);

        Letters().ShouldHaveSingleItem().Gift.ShouldBe("bat_hood");
        game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State)).World.Hunted.ShouldBe(["bat"]);
    }

    /// <summary>Every tally is of a monster there is, with a gift there is.</summary>
    [Test]
    public void EveryTallyIsSound()
    {
        Catalog catalog = game.Services.Catalog;

        catalog.Hunts.Select(hunt => hunt.Enemy).ShouldBeUnique();

        foreach (HuntInfo hunt in catalog.Hunts)
        {
            catalog.Enemies.ShouldContainKey(hunt.Enemy);
            catalog.Items.ShouldContainKey(hunt.Gift);
            hunt.Goal.ShouldBeGreaterThan(0);
        }
    }

    private List<Letter> Letters()
        => [.. game.World.Letters.Where(letter => letter.From == "The valley wardens")];
}
