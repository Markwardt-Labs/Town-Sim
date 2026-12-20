namespace Markwardt.TownSim;

/// <summary>Tests of the clock that runs the day: its pace, where it holds, when it stops, and what follows it.</summary>
internal sealed class ClockTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;

    /// <summary>Starts a world in the morning with the clock running at its own pace.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        game.Services.Days.Pace = null;
        ada = game.Player;
    }

    /// <summary>The pace and the stopping place are data, and fifteen minutes of running take the morning to the evening.</summary>
    [Test]
    public void MorningToEveningTakesFifteenMinutes()
    {
        game.Services.Catalog.ClockPace.ShouldBe(0.8f);
        game.Services.Catalog.ClockCap.ShouldBe(1380);
        ((DayPhase.Evening.Begins - DayPhase.Morning.Begins) / game.Services.Catalog.ClockPace).ShouldBe(900, 0.01f);
        game.State.Minutes.ShouldBe(360);

        game.Simulation.Step(450);

        game.State.Minutes.ShouldBe(720, 0.01f);
        game.State.Phase.ShouldBe(DayPhase.Afternoon);

        game.Simulation.Step(449);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.State.Minutes.ShouldBeLessThan(1080);

        game.Simulation.Step(1);

        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.State.Minutes.ShouldBe(1080, 0.01f);
    }

    /// <summary>Each part of the day is moved on to once as the clock reaches it, with what moving on does: the stomach is emptied by 120 each time.</summary>
    [Test]
    public void EachPartIsMovedOnToOnce()
    {
        ada.Fullness.ShouldBe(1000);

        game.Simulation.Step(450);
        game.Simulation.Step(0.5f);
        game.Simulation.Step(0.5f);

        ada.Fullness.ShouldBe(880);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.PhaseChanged && happened.Value == (int)DayPhase.Afternoon).ShouldBe(1);

        game.Simulation.Step(450);
        game.Simulation.Step(0.5f);

        ada.Fullness.ShouldBe(760);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.PhaseChanged && happened.Value == (int)DayPhase.Evening).ShouldBe(1);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.PhaseChanged).ShouldBe(2);
    }

    /// <summary>A long step across several parts of the day moves on to each of them once, in order.</summary>
    [Test]
    public void ALongStepCrossesEveryPartOnce()
    {
        game.Simulation.Step(1000);

        game.State.Phase.ShouldBe(DayPhase.Evening);
        ada.Fullness.ShouldBe(760);
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.PhaseChanged).Select(happened => happened.Value).ShouldBe([(int)DayPhase.Afternoon, (int)DayPhase.Evening]);
        game.State.Minutes.ShouldBe(360 + (1000 * 0.8f), 0.01f);
    }

    /// <summary>The clock runs on through the evening to 11 pm and holds there, with the part of the day staying the evening.</summary>
    [Test]
    public void TheClockHoldsAtNightUntilBed()
    {
        game.Simulation.Step(1000);
        game.State.Minutes.ShouldBeGreaterThan(1080);

        game.Simulation.Step(100000);

        game.State.Minutes.ShouldBe(1380);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        ada.Fullness.ShouldBe(760);

        game.Simulation.Step(100);

        game.State.Minutes.ShouldBe(1380);
        game.World.Day.ShouldBe(1);
    }

    /// <summary>The clock holds while every player has a menu or a talk open, and runs when only some do.</summary>
    [Test]
    public void TheClockWaitsWhileEveryoneIsInAMenu()
    {
        PlayerState bo = game.State.Players["bo"];
        ada.InMenu = true;
        bo.Conversation = new Conversation { Villager = "marigold" };
        game.Simulation.Step(100);
        game.State.Minutes.ShouldBe(360);

        bo.Conversation = null;
        game.Simulation.Step(100);
        game.State.Minutes.ShouldBe(440, 0.01f);

        ada.InMenu = false;
        game.Simulation.Step(100);
        game.State.Minutes.ShouldBe(520, 0.01f);
    }

    /// <summary>With nobody connected the day does not pass.</summary>
    [Test]
    public void TheClockStopsWithNoOneThere()
    {
        game.Simulation.Leave("ada");
        game.Simulation.Leave("bo");

        game.Simulation.Step(500);

        game.State.Minutes.ShouldBe(360);
        game.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>Someone asleep while another is up does not stop the day, and a rester in bed never does.</summary>
    [Test]
    public void ASleeperDoesNotStopTheClock()
    {
        PlayerState bo = game.State.Players["bo"];
        game.Stand(ada, new Cell(2, 3), "home");
        game.Send(ada, CommandKind.Interact, new Cell(2, 2));
        game.Send(ada, CommandKind.Sleep);
        ada.Activity.ShouldBe(PlayerActivity.Sleeping);
        bo.Activity.ShouldBe(PlayerActivity.Idle);

        game.Simulation.Step(100);

        game.World.Day.ShouldBe(1);
        game.State.Minutes.ShouldBe(440, 0.01f);
    }

    /// <summary>Moving on jumps the clock to where the chosen part begins, running each part passed once.</summary>
    [Test]
    public void MovingOnJumpsToTheBeginningOfAPart()
    {
        game.Simulation.Step(100);

        game.Send(ada, CommandKind.MoveOn, number: 2);
        game.Send(game.State.Players["bo"], CommandKind.Vote, number: 1);
        game.Simulation.Step(0.05f);

        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.State.Minutes.ShouldBe(1080, 0.1f);
        ada.Fullness.ShouldBe(760);
        game.Context.Events.Where(happened => happened.Kind == SimEventKind.PhaseChanged).Select(happened => happened.Value).ShouldBe([(int)DayPhase.Afternoon, (int)DayPhase.Evening]);
    }

    /// <summary>A part the clock reaches while the players are still deciding is not skipped past again.</summary>
    [Test]
    public void AVoteDoesNotOvershootAClockThatMovedOn()
    {
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Simulation.Step(500);
        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.Context.Events.Clear();

        game.Send(game.State.Players["bo"], CommandKind.Vote, number: 1);
        game.Simulation.Step(0.05f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.PhaseChanged);
    }

    /// <summary>Going to bed starts the next day at 6 am whatever the clock said.</summary>
    [Test]
    public void WakingResetsTheClock()
    {
        game.Simulation.Step(100000);
        game.State.Minutes.ShouldBe(1380);

        game.Sleep();

        game.State.Minutes.ShouldBe(360);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.World.Day.ShouldBe(2);

        game.Simulation.Step(10);

        game.State.Minutes.ShouldBe(368, 0.01f);
    }

    /// <summary>A saved game keeps the minute it was saved at.</summary>
    [Test]
    public void TheMinuteIsSavedAndLoaded()
    {
        game.Simulation.Step(700);
        float saved = game.State.Minutes;

        GameState loaded = game.Services.Json.Read<GameState>(game.Services.Json.Write(game.State))!;

        loaded.Minutes.ShouldBe(saved);
        loaded.Phase.ShouldBe(DayPhase.Afternoon);
        loaded.Time.ShouldBe(game.State.Time);
    }

    /// <summary>A minute told by the host puts a joined player's clock and part of the day where the host's are.</summary>
    [Test]
    public void AToldMinuteSetsTheClockAndThePart()
    {
        GameState seen = new();

        seen.Tell(1100);

        seen.Minutes.ShouldBe(1100);
        seen.Phase.ShouldBe(DayPhase.Evening);

        NetMessage message = game.Services.Wire.Unpack(game.Services.Wire.Pack(new NetMessage { Minutes = 777.5f }).ToArray(), 8_000_000)!;
        seen.Tell(message.Minutes!.Value);

        seen.Minutes.ShouldBe(777.5f);
        seen.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>The time is read on a twelve hour clock.</summary>
    [Test]
    public void TheTimeReadsOnATwelveHourClock()
    {
        DayPhase.Format(360).ShouldBe("6:00 am");
        DayPhase.Format(465).ShouldBe("7:45 am");
        DayPhase.Format(719.9f).ShouldBe("11:59 am");
        DayPhase.Format(720).ShouldBe("12:00 pm");
        DayPhase.Format(785).ShouldBe("1:05 pm");
        DayPhase.Format(1385.5f).ShouldBe("11:05 pm");
        DayPhase.Format(1440).ShouldBe("12:00 am");
        DayPhase.Format(1500).ShouldBe("1:00 am");
        game.State.Time.ShouldBe("6:00 am");
    }

    /// <summary>A boost lasts to its minute by the clock: one that is to end in the afternoon is gone when the clock reaches it.</summary>
    [Test]
    public void BuffsEndAtTheirMinute()
    {
        ada.Feed(BuffKind.Might, 1, DayPhase.Morning.BoostEnds, game.State.Minutes);
        ada.Feed(BuffKind.Vigor, 1, 400, game.State.Minutes);

        game.Simulation.Step(40 / 0.8f - 0.5f);
        ada.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(1);

        game.Simulation.Step(1);
        ada.Potency(BuffKind.Vigor, game.State.Minutes).ShouldBe(0);
        ada.Potency(BuffKind.Might, game.State.Minutes).ShouldBe(1);

        game.Simulation.Step(900);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        ada.Potency(BuffKind.Might, game.State.Minutes).ShouldBe(0);
    }

    /// <summary>The cordial gives its health once in each part of the day it reaches, not at every tick of the clock.</summary>
    [Test]
    public void TheCordialTricklesOncePerPart()
    {
        ada.Inventory[19] = new ItemStack { Item = "wellspring_cordial", Count = 1 };
        game.Send(ada, CommandKind.Eat, number: 19);
        ada.Health = 10;

        game.Simulation.Step(100);
        ada.Health.ShouldBe(10);

        game.Simulation.Step(400);
        game.Simulation.Step(0.1f);
        int healed = ada.Health;
        healed.ShouldBeGreaterThan(10);

        game.Simulation.Step(10);
        ada.Health.ShouldBe(healed);
    }

    /// <summary>The sky's color eases from look to look as the clock runs, with no jump anywhere in the day, and holds the old looks at the old times.</summary>
    [Test]
    public void TheLightEasesWithTheClock()
    {
        foreach (bool snowy in new[] { false, true })
        {
            Color before = DayPhase.Tint(360, snowy);

            for (float minute = 361; minute <= 1380; minute++)
            {
                Color now = DayPhase.Tint(minute, snowy);
                (MathF.Abs(now.R - before.R) + MathF.Abs(now.G - before.G) + MathF.Abs(now.B - before.B)).ShouldBeLessThan(0.02f, $"{minute} {snowy}");
                before = now;
            }
        }

        DayPhase.Tint(480, false).IsEqualApprox(new Color(0.9f, 0.97f, 1.04f)).ShouldBeTrue();
        DayPhase.Tint(840, false).IsEqualApprox(new Color(1, 0.84f, 0.6f)).ShouldBeTrue();
        DayPhase.Tint(1200, false).IsEqualApprox(new Color(0.23f, 0.25f, 0.48f)).ShouldBeTrue();
        DayPhase.Tint(1200, true).IsEqualApprox(new Color(0.27f, 0.33f, 0.53f)).ShouldBeTrue();
        DayPhase.Tint(1380, false).Luminance.ShouldBeLessThan(DayPhase.Tint(1200, false).Luminance);
        DayPhase.Tint(1050, false).IsEqualApprox(DayPhase.Tint(840, false)).ShouldBeTrue();
        DayPhase.Tint(1110, false).Luminance.ShouldBeLessThan(DayPhase.Tint(1050, false).Luminance);
        DayPhase.Nightfall(1049).ShouldBe(0);
        DayPhase.Nightfall(1110).ShouldBe(0.5f);
        DayPhase.Nightfall(1300).ShouldBe(1);
    }
}
