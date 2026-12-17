namespace Markwardt.TownSim;

/// <summary>Tests of the static parts of the day and the players moving on from one to the next.</summary>
internal sealed class PhaseTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bo = null!;

    /// <summary>Starts a world with two players in the morning.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bo");
        ada = game.Player;
        bo = game.State.Players.Values.Last();
    }

    /// <summary>A new world is in the morning, and time passing in the world does not move it on.</summary>
    [Test]
    public void TimeDoesNotPassByItself()
    {
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.State.Minutes.ShouldBe(480);

        game.Run(600);

        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.World.Day.ShouldBe(1);
    }

    /// <summary>Only the host moves the day on, at once, and nobody else's press does anything.</summary>
    [Test]
    public void OnlyTheHostMovesTheDayOn()
    {
        game.Send(bo, CommandKind.MoveOn);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.Messages.ShouldContain("Only the host moves time on.");

        game.Send(ada, CommandKind.MoveOn);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.State.Minutes.ShouldBe(840);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.PhaseChanged && happened.Value == (int)DayPhase.Afternoon);
    }

    /// <summary>A move can name how many parts of the day to pass at once, up to the next morning, and no more than the day has.</summary>
    [Test]
    public void SeveralPartsCanBePassedAtOnce()
    {
        game.Send(ada, CommandKind.MoveOn, number: 2);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Day.ShouldBe(1);

        game.Send(ada, CommandKind.MoveOn, number: 3);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.World.Day.ShouldBe(2);

        game.Send(ada, CommandKind.MoveOn, number: 99);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.World.Day.ShouldBe(3);
    }

    /// <summary>Moving on gives back a third of energy and health, and never more than the most.</summary>
    [Test]
    public void MovingOnRestsThem()
    {
        ada.Energy = 10;
        ada.Health = 5;
        bo.Energy = bo.MaxEnergy - 1;

        MoveOn();

        ada.Energy.ShouldBe(10 + (ada.MaxEnergy / 3));
        ada.Health.ShouldBe(5 + (ada.MaxHealth / 3));
        bo.Energy.ShouldBe(bo.MaxEnergy);
    }

    /// <summary>Someone knocked down does not stop the host moving the day on.</summary>
    [Test]
    public void ADownedPlayerDoesNotBlockTheDay()
    {
        bo.Activity = PlayerActivity.Downed;
        bo.ActivitySeconds = 100;
        game.Send(ada, CommandKind.MoveOn);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>In the evening, the host moving on ends the day, and the new day starts in the morning.</summary>
    [Test]
    public void TheEveningEndsInBed()
    {
        MoveOn();
        MoveOn();
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Day.ShouldBe(1);

        MoveOn();

        game.World.Day.ShouldBe(2);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        ada.Energy.ShouldBe(ada.MaxEnergy);
        ada.Map.ShouldBe("home");
    }

    /// <summary>Beds still end the day at any time, for everyone asleep.</summary>
    [Test]
    public void ABedEndsTheDayAtAnyTime()
    {
        game.Stand(ada, new Cell(2, 3), "home");
        game.Stand(bo, new Cell(3, 3), "home");
        game.Send(ada, CommandKind.Interact, new Cell(2, 2));
        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        game.Run(0.5f);

        game.World.Day.ShouldBe(2);
        game.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>A minute of the day set from an older save is taken as the part of the day it falls in.</summary>
    [Test]
    public void OldMinutesAreTakenAsPhases()
    {
        foreach ((float minutes, DayPhase phase) in ((float, DayPhase)[])[(360, DayPhase.Morning), (719, DayPhase.Morning), (720, DayPhase.Afternoon), (1079, DayPhase.Afternoon), (1080, DayPhase.Evening), (1500, DayPhase.Evening)])
        {
            game.State.Minutes = minutes;
            game.State.Phase.ShouldBe(phase, minutes.ToString());
        }

        game.State.Phase = DayPhase.Morning;
        string old = game.Services.Json.Write(game.State).Replace("\"Minutes\":480", "\"Minutes\":1100", StringComparison.Ordinal);
        game.Services.Json.Read<GameState>(old).Phase.ShouldBe(DayPhase.Evening);
    }

    /// <summary>Phases follow one another and stop at evening.</summary>
    [Test]
    public void PhasesFollowOnToEvening()
    {
        DayPhase.Morning.Following.ShouldBe(DayPhase.Afternoon);
        DayPhase.Afternoon.Following.ShouldBe(DayPhase.Evening);
        DayPhase.Evening.Following.ShouldBeNull();
        DayPhase.Evening.Label.ShouldBe("Evening");
    }

    /// <summary>A lone host moves through the day, the evening and into the next day.</summary>
    [Test]
    public void ALoneHostMovesThroughTheDay()
    {
        TestGame alone = new(7, "Solo");
        PlayerState solo = alone.Player;

        foreach (DayPhase expected in new[] { DayPhase.Afternoon, DayPhase.Evening })
        {
            alone.Send(solo, CommandKind.MoveOn);
            alone.Run(0.2f);
            alone.State.Phase.ShouldBe(expected);
        }

        alone.Send(solo, CommandKind.MoveOn);
        alone.Run(0.2f);

        alone.World.Day.ShouldBe(2);
        alone.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>With eight players, nobody but the host moves anything, and the host moves them all.</summary>
    [Test]
    public void EightPlayersMoveWithTheHost()
    {
        TestGame crowd = new(7, "A", "B", "C", "D", "E", "F", "G", "H");
        List<PlayerState> everyone = [.. crowd.State.Players.Values];
        everyone.Count.ShouldBe(8);

        foreach (PlayerState player in everyone.Skip(1))
        {
            crowd.Send(player, CommandKind.MoveOn);
        }

        crowd.Run(0.2f);
        crowd.State.Phase.ShouldBe(DayPhase.Morning);

        crowd.Send(everyone[0], CommandKind.MoveOn);
        crowd.Run(0.2f);

        crowd.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>When everyone is down there is nobody to wait for, and they all get up rather than being stuck.</summary>
    [Test]
    public void EveryoneDownedIsNotStuck()
    {
        foreach (PlayerState player in new[] { ada, bo })
        {
            player.Activity = PlayerActivity.Downed;
            player.ActivitySeconds = 3;
        }

        game.Run(4);

        ada.Activity.ShouldNotBe(PlayerActivity.Downed);
        bo.Activity.ShouldNotBe(PlayerActivity.Downed);
        game.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>A boost lasts through the rest of its phase and the next, and a new day clears every one.</summary>
    [Test]
    public void BoostsLastTwoPhasesAndEndWithTheDay()
    {
        ada.Buff = BuffKind.Might;
        ada.BuffUntil = game.State.Phase.BoostEnds;
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.Might);

        MoveOn();
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.Might);

        MoveOn();
        game.State.Phase.ShouldBe(DayPhase.Evening);
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.None);

        ada.Buff = BuffKind.Might;
        ada.BuffUntil = game.State.Phase.BoostEnds;
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.Might);

        MoveOn();

        game.World.Day.ShouldBe(2);
        ada.BuffUntil.ShouldBe(0);
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.None);
    }

    private void MoveOn()
    {
        game.Send(ada, CommandKind.MoveOn);
        game.Run(0.2f);
    }
}
