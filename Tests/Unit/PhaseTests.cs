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

    /// <summary>Anyone can ask to move the day on, and it moves only once every other player has agreed.</summary>
    [Test]
    public void AllMustAgreeToMoveTheDayOn()
    {
        game.Send(bo, CommandKind.MoveOn);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.AskMoveOn && happened.Player == ada.Id && happened.Text == "Bo" && happened.Value == 1);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.AskMoveOn && happened.Player == bo.Id);

        game.Send(ada, CommandKind.Vote, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.State.Minutes.ShouldBe(840);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.PhaseChanged && happened.Value == (int)DayPhase.Afternoon);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.MoveOnEnded);
    }

    /// <summary>One refusal, a player leaving, or waiting too long ends the asking without moving anything, and another can be asked after.</summary>
    [Test]
    public void ARefusedOrIgnoredAskingMovesNothing()
    {
        game.Send(ada, CommandKind.MoveOn);
        game.Send(bo, CommandKind.Vote, number: 0);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.MoveOnEnded);

        game.Send(ada, CommandKind.MoveOn);
        game.Run(31);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        game.Send(bo, CommandKind.Vote, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);

        game.Send(ada, CommandKind.MoveOn);
        game.Simulation.Leave(bo.Id);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Afternoon, "someone who left no longer has to agree");
    }

    /// <summary>While one asking is open another is ignored, and a vote with nothing asked does nothing.</summary>
    [Test]
    public void OneAskingAtATime()
    {
        game.Send(bo, CommandKind.Vote, number: 1);
        game.Send(ada, CommandKind.MoveOn, number: 2);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.Send(bo, CommandKind.Vote, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Evening);
    }

    /// <summary>A move names how many parts of the day to pass at once, no more than the day has left, and never reaches the next morning.</summary>
    [Test]
    public void SeveralPartsCanBePassedAtOnce()
    {
        game.MoveOn(ada, 2);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Day.ShouldBe(1);

        game.Context.Events.Clear();
        game.MoveOn(ada, 3);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Day.ShouldBe(1);
        game.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.AskMoveOn);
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

    /// <summary>Someone knocked down is not asked, and does not stop the day moving on.</summary>
    [Test]
    public void ADownedPlayerDoesNotBlockTheDay()
    {
        bo.Activity = PlayerActivity.Downed;
        bo.ActivitySeconds = 100;
        game.Send(ada, CommandKind.MoveOn);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>The evening cannot be moved past: only everyone in bed ends the day, and the new day starts in the morning.</summary>
    [Test]
    public void TheEveningEndsInBed()
    {
        game.MoveOn(ada, 2);
        game.State.Phase.ShouldBe(DayPhase.Evening);
        game.World.Day.ShouldBe(1);

        game.MoveOn(ada);
        game.World.Day.ShouldBe(1);

        game.Sleep();

        game.World.Day.ShouldBe(2);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        ada.Energy.ShouldBe(ada.MaxEnergy);
        ada.Map.ShouldBe("home");
    }

    /// <summary>Beds still end the day at any time, once everyone is asleep, and not before.</summary>
    [Test]
    public void ABedEndsTheDayAtAnyTime()
    {
        game.Stand(ada, new Cell(2, 3), "home");
        game.Stand(bo, new Cell(3, 3), "home");
        game.Send(ada, CommandKind.Interact, new Cell(2, 2));
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenBed && happened.Player == ada.Id);
        ada.Activity.ShouldBe(PlayerActivity.Idle);
        game.Send(ada, CommandKind.Sleep);
        game.Run(0.5f);
        ada.Activity.ShouldBe(PlayerActivity.Sleeping);
        game.World.Day.ShouldBe(1);

        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        game.Send(bo, CommandKind.Sleep);
        game.Run(0.5f);

        game.World.Day.ShouldBe(2);
        game.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>Lying down needs the bed's question first, so a command to sleep from nowhere does nothing.</summary>
    [Test]
    public void SleepingIsOnlyFromABed()
    {
        game.Stand(ada, new Cell(2, 3), "home");
        ada.Visiting = null;
        game.Simulation.Apply(ada.Id, new PlayerCommand { Kind = CommandKind.Sleep });

        ada.Activity.ShouldBe(PlayerActivity.Idle);
    }

    /// <summary>A sleeper agrees to moving on, so one awake asks only the ones awake, and a rester is not asked or counted at all.</summary>
    [Test]
    public void SleepersAgreeAndRestersAreLeftOut()
    {
        TestGame crowd = new(7, "Ada", "Bo", "Cy");
        PlayerState[] three = [.. crowd.State.Players.Values];
        crowd.Stand(three[1], new Cell(2, 3), "home");
        crowd.Send(three[1], CommandKind.Interact, new Cell(2, 2));
        crowd.Send(three[1], CommandKind.Sleep);
        crowd.Stand(three[2], new Cell(3, 3), "home");
        crowd.Send(three[2], CommandKind.Interact, new Cell(2, 2));
        crowd.Send(three[2], CommandKind.Sleep, number: 1);
        three[2].Resting.ShouldBeTrue();

        crowd.Send(three[0], CommandKind.MoveOn);
        crowd.Run(0.2f);

        crowd.Context.Events.ShouldNotContain(happened => happened.Kind == SimEventKind.AskMoveOn);
        crowd.State.Phase.ShouldBe(DayPhase.Afternoon);
        three[1].Activity.ShouldBe(PlayerActivity.Sleeping);
        three[2].Activity.ShouldBe(PlayerActivity.Sleeping);
    }

    /// <summary>Someone who lies down after the question was asked counts as agreed too.</summary>
    [Test]
    public void FallingAsleepAfterBeingAskedAgrees()
    {
        game.Send(ada, CommandKind.MoveOn);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);

        game.Stand(bo, new Cell(3, 3), "home");
        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        game.Send(bo, CommandKind.Sleep);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>The day turns without a rester, who stays in bed through it, and wakes only when they get up.</summary>
    [Test]
    public void AResterStaysInBedThroughTheNight()
    {
        game.Stand(bo, new Cell(3, 3), "home");
        game.Send(bo, CommandKind.Interact, new Cell(2, 2));
        game.Send(bo, CommandKind.Sleep, number: 1);
        game.World.Day.ShouldBe(1);
        float x = bo.X;
        float y = bo.Y;
        bo.Energy = 10;

        game.Stand(ada, new Cell(2, 3), "home");
        game.Send(ada, CommandKind.Interact, new Cell(2, 2));
        game.Send(ada, CommandKind.Sleep);
        game.Run(0.5f);

        game.World.Day.ShouldBe(2);
        bo.Activity.ShouldBe(PlayerActivity.Sleeping);
        bo.Resting.ShouldBeTrue();
        (bo.X, bo.Y).ShouldBe((x, y));
        bo.Energy.ShouldBe(bo.MaxEnergy);
        ada.Activity.ShouldBe(PlayerActivity.Idle);

        game.Walk(bo, 1, 0);
        game.Run(0.1f);
        bo.Activity.ShouldNotBe(PlayerActivity.Sleeping);
        bo.Resting.ShouldBeFalse();
    }

    /// <summary>Resting alone never ends the day, however long.</summary>
    [Test]
    public void RestingAloneDoesNotEndTheDay()
    {
        TestGame alone = new(7, "Solo");
        PlayerState solo = alone.Player;
        alone.Stand(solo, new Cell(2, 3), "home");
        alone.Send(solo, CommandKind.Interact, new Cell(2, 2));
        alone.Send(solo, CommandKind.Sleep, number: 1);
        alone.Run(5);

        alone.World.Day.ShouldBe(1);
        solo.Activity.ShouldBe(PlayerActivity.Sleeping);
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

    /// <summary>A lone player moves through the day to the evening, and the next day comes with bed.</summary>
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
        alone.World.Day.ShouldBe(1);

        alone.Sleep();

        alone.World.Day.ShouldBe(2);
        alone.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>With eight players the day moves on only once the other seven have said yes.</summary>
    [Test]
    public void EightPlayersAllAgree()
    {
        TestGame crowd = new(7, "A", "B", "C", "D", "E", "F", "G", "H");
        List<PlayerState> everyone = [.. crowd.State.Players.Values];
        everyone.Count.ShouldBe(8);

        crowd.Send(everyone[0], CommandKind.MoveOn);

        foreach (PlayerState player in everyone.Skip(1).Take(6))
        {
            crowd.Send(player, CommandKind.Vote, number: 1);
        }

        crowd.Run(0.2f);
        crowd.State.Phase.ShouldBe(DayPhase.Morning);

        crowd.Send(everyone[7], CommandKind.Vote, number: 1);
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

        game.Sleep();

        game.World.Day.ShouldBe(2);
        ada.BuffUntil.ShouldBe(0);
        ada.ActiveBuff(game.State.Minutes).ShouldBe(BuffKind.None);
    }

    private void MoveOn()
        => game.MoveOn(ada);
}
