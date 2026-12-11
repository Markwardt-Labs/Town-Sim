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

    /// <summary>The day only moves on once everyone playing is ready, and being ready can be taken back.</summary>
    [Test]
    public void EveryoneMustBeReadyToMoveOn()
    {
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);
        ada.ReadyToMoveOn.ShouldBeTrue();

        game.Send(ada, CommandKind.MoveOn, number: 0);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);

        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        game.State.Minutes.ShouldBe(840);
        ada.ReadyToMoveOn.ShouldBeFalse();
        bo.ReadyToMoveOn.ShouldBeFalse();
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.PhaseChanged && happened.Value == (int)DayPhase.Afternoon);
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

    /// <summary>Someone knocked down does not hold the others back.</summary>
    [Test]
    public void ADownedPlayerDoesNotBlockTheDay()
    {
        bo.Activity = PlayerActivity.Downed;
        bo.ActivitySeconds = 100;
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>In the evening, everyone being ready is going to bed, and the new day starts in the morning.</summary>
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
        ada.ReadyToMoveOn.ShouldBeFalse();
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

    /// <summary>Someone who leaves while the rest are ready does not hold the vote up, and comes back not ready.</summary>
    [Test]
    public void ALeaverDoesNotBlockTheDay()
    {
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Simulation.Leave(bo.Id);
        bo.ReadyToMoveOn.ShouldBeFalse();
        game.Simulation.Step(0.1f);
        game.State.Phase.ShouldBe(DayPhase.Afternoon);

        PlayerState back = game.Simulation.Join("Bo");
        back.ReadyToMoveOn.ShouldBeFalse();
        back.Connected.ShouldBeTrue();
    }

    /// <summary>The one who is waiting is the only one counted when the other leaves.</summary>
    [Test]
    public void TheLastOneReadyMovesOnWhenTheOtherLeaves()
    {
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Morning);

        game.Simulation.Leave(bo.Id);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
    }

    /// <summary>Someone who joins after the others voted starts in the same phase, not ready, and the vote does not stand without them.</summary>
    [Test]
    public void AJoinerIsNotReadyAndHoldsTheVote()
    {
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Simulation.Leave(bo.Id);
        game.Simulation.Step(0.1f);

        game.Send(ada, CommandKind.MoveOn, number: 1);
        PlayerState cy = game.Simulation.Join("Cy");
        cy.ReadyToMoveOn.ShouldBeFalse();
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Afternoon);
        ada.ReadyToMoveOn.ShouldBeTrue();

        game.Send(cy, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        game.State.Phase.ShouldBe(DayPhase.Evening);
    }

    /// <summary>Someone in a menu or a conversation, asleep, or in the saddle is counted like anyone else.</summary>
    [Test]
    public void EveryKindOfBusyPlayerIsCounted()
    {
        bo.InMenu = true;
        bo.Mounted = true;
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Afternoon);

        bo.Activity = PlayerActivity.Sleeping;
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
        game.State.Phase.ShouldBe(DayPhase.Evening);
    }

    /// <summary>A lone player moves on with their own vote, through the evening and into the next day.</summary>
    [Test]
    public void ALonePlayerMovesThroughTheDay()
    {
        TestGame alone = new(7, "Solo");
        PlayerState solo = alone.Player;

        foreach (DayPhase expected in new[] { DayPhase.Afternoon, DayPhase.Evening })
        {
            alone.Send(solo, CommandKind.MoveOn, number: 1);
            alone.Run(0.2f);
            alone.State.Phase.ShouldBe(expected);
        }

        alone.Send(solo, CommandKind.MoveOn, number: 1);
        alone.Run(0.2f);

        alone.World.Day.ShouldBe(2);
        alone.State.Phase.ShouldBe(DayPhase.Morning);
    }

    /// <summary>With eight players, one who is not ready holds all of them, and the last vote moves them all.</summary>
    [Test]
    public void EightPlayersMoveTogether()
    {
        TestGame crowd = new(7, "A", "B", "C", "D", "E", "F", "G", "H");
        List<PlayerState> everyone = [.. crowd.State.Players.Values];
        everyone.Count.ShouldBe(8);

        foreach (PlayerState player in everyone.Take(7))
        {
            crowd.Send(player, CommandKind.MoveOn, number: 1);
        }

        crowd.Run(0.2f);
        crowd.State.Phase.ShouldBe(DayPhase.Morning);

        crowd.Send(everyone[7], CommandKind.MoveOn, number: 1);
        crowd.Run(0.2f);

        crowd.State.Phase.ShouldBe(DayPhase.Afternoon);
        everyone.ShouldAllBe(player => !player.ReadyToMoveOn);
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
        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Send(bo, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);
    }
}
