namespace Markwardt.TownSim;

/// <summary>Tests of the Anglers' Cup.</summary>
internal sealed class CupTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world on the morning of a cup, with two neighbors who fish.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Arrive("finn", "orrin");
        game.World.Day = 5;
        game.Sleep();
        game.Sleep();
        game.Context.Events.Clear();
    }

    /// <summary>The seventh day opens a cup against the neighbors who live here, announced the day before.</summary>
    [Test]
    public void TheSeventhDayHoldsACup()
    {
        game.World.CupDay.ShouldBe(7);
        game.World.CupRivals.ShouldBe(new Dictionary<string, int> { ["finn"] = 380, ["orrin"] = 290 });
        game.World.Letters.ShouldContain(letter => letter.From == "The valley anglers" && letter.Day == 6);
        game.State.CupStandings().ShouldAllBe(entry => entry.Villager && entry.Points == 0);
    }

    /// <summary>Catches score by how hard the fish fought, and a neighbor's tally mounts with each part of the day.</summary>
    [Test]
    public void CatchesScoreByDifficulty()
    {
        game.State.Phase = DayPhase.Afternoon;
        game.Services.Festivals.Caught(game.Context, player, "carp", 2);

        game.World.CupScores[player.Id].ShouldBe(50);
        game.State.CupStandings().Select(entry => (entry.Id, entry.Points)).ShouldBe([("finn", 190), ("orrin", 145), (player.Id, 50)]);
        game.Messages.ShouldContain("Cup points: 50 (place 3).");
    }

    /// <summary>The cup runs the whole day, and the judging as the day ends pays the winner and takes no more catches.</summary>
    [Test]
    public void TheDayEndPaysThePlaces()
    {
        game.Services.Festivals.Caught(game.Context, player, "legend_fish", 5);
        game.State.Phase = DayPhase.Evening;
        game.Services.Festivals.Update(game.Context);
        game.World.CupJudged.ShouldBeFalse("nothing judges the cup before the day ends");
        game.Services.Festivals.Caught(game.Context, player, "carp", 1);
        game.World.CupScores[player.Id].ShouldBe(475);
        game.World.CupScores[player.Id] = 450;
        int money = game.World.Money;

        game.Services.Festivals.Conclude(game.Context);
        game.Services.Festivals.Caught(game.Context, player, "carp", 1);

        game.World.Money.ShouldBe(money + 800);
        game.World.CupScores[player.Id].ShouldBe(450);
        game.World.Total("cups").ShouldBe(1);
        player.Inventory.CountOf("treasure_hook").ShouldBe(1);
        player.Inventory.CountOf("bait").ShouldBe(15);
        game.Messages.ShouldContain($"{player.Name} wins the Anglers' Cup with 450 points!");
        game.Messages.ShouldContain("You took place 1 in the Anglers' Cup: 800g, a treasure hook and 15 bait.");
    }

    /// <summary>Going to bed early still has the cup judged, and a neighbor can win it.</summary>
    [Test]
    public void SleepingJudgesTheCup()
    {
        game.Sleep();

        game.World.CupJudged.ShouldBeTrue();
        game.State.CupStandings()[0].ShouldBe(("finn", true, 380));
        game.World.Total("cups").ShouldBe(0);
    }

    /// <summary>The storyteller hears of the cup the day before, while it is fished and once it is judged.</summary>
    [Test]
    public void TheStorytellerHearsOfTheCup()
    {
        game.State.Phase = DayPhase.Evening;
        game.Services.Digest.World(game.Context).ShouldContain("Finn leads with 380 points.");
        game.Services.Festivals.Caught(game.Context, player, "legend_fish", 5);
        game.Services.Festivals.Conclude(game.Context);
        game.Services.Digest.World(game.Context).ShouldContain($"{player.Name} won with 450 points.");

        game.World.Day = 33;
        game.Services.Digest.World(game.Context).ShouldNotContain("competitive fishing");
        game.World.Day = 34;
        game.Services.Digest.World(game.Context).ShouldContain("competitive fishing, is tomorrow.");
    }

    /// <summary>A winner who has left with a full pack is sent the prize, rather than having it left on the ground.</summary>
    [Test]
    public void AnAbsentWinnersPrizeComesByMail()
    {
        game.Services.Festivals.Caught(game.Context, player, "legend_fish", 5);

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] ??= new ItemStack { Item = "wood", Count = 1 };
        }

        game.Simulation.Leave(player.Id);
        game.Simulation.Join("Bo");
        game.Sleep();

        game.State.Drops.ShouldNotContain(drop => drop.Item == "treasure_hook" || drop.Item == "bait");
        List<Letter> sent = [.. game.World.Letters.Where(letter => letter.To == player.Id)];
        sent.Select(letter => (letter.Gift, letter.Count)).ShouldBe([("bait", 15), ("treasure_hook", 1)], ignoreOrder: true);

        game.Simulation.Resume(player.Id);
        player.Inventory[20] = null;
        player.Inventory[21] = null;
        player.Inventory[22] = null;
        game.Send(player, CommandKind.ReadMail);

        player.Inventory.CountOf("bait").ShouldBe(15);
        player.Inventory.CountOf("treasure_hook").ShouldBe(1);
    }

    /// <summary>With nobody to fish against, no cup is held.</summary>
    [Test]
    public void NoCupWithoutRivals()
    {
        TestGame empty = new();
        empty.World.Day = 6;
        empty.Sleep();

        empty.World.CupDay.ShouldBe(0);
    }
}
