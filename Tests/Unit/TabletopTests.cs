namespace Markwardt.TownSim;

/// <summary>Tests of Acorns and Berries: sitting down, taking turns, winning, leaving and the computer's play.</summary>
internal sealed class TabletopTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell table = new(30, 30);
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState bea = null!;

    /// <summary>Two farmers beside a game table, and a neighbor near the first.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Bea");
        ada = game.Player;
        bea = game.State.Players.Values.Last();
        game.Clear(game.Farm, table);
        game.Farm.Objects[game.Farm.Index(table)] = new MapObject { Kind = ObjectKind.Placed, Item = "game_table", Health = 1 };
        game.Stand(ada, new Cell(table.X - 1, table.Y));
        game.Stand(bea, new Cell(table.X + 1, table.Y));
        game.Arrive("finn");
        game.State.Villagers["finn"].X = ada.X;
        game.State.Villagers["finn"].Y = ada.Y + 1;
    }

    /// <summary>One farmer opens a game at the table and the next joins it, the first holding the acorns.</summary>
    [Test]
    public void TwoFarmersSitDown()
    {
        game.Send(ada, CommandKind.Interact, table);
        Match().Matched.ShouldBeFalse();
        game.Send(ada, CommandKind.Drop, number: 3);
        Match().Board.ShouldAllBe(piece => piece == 0);

        game.Send(bea, CommandKind.Interact, table);

        Match().SideOf(ada.Id).ShouldBe(1);
        Match().SideOf(bea.Id).ShouldBe(2);
    }

    /// <summary>Pieces fall to the foot of their column, only on the dropper's turn, and four in a row ends it.</summary>
    [Test]
    public void FourInARowWins()
    {
        Join();
        game.Send(bea, CommandKind.Drop, number: 0);
        Match().Board.ShouldAllBe(piece => piece == 0);

        foreach (int turn in Enumerable.Range(0, 3))
        {
            game.Send(ada, CommandKind.Drop, number: turn);
            game.Send(bea, CommandKind.Drop, number: turn);
        }

        Match().Board[35].ShouldBe(1);
        Match().Board[28].ShouldBe(2);
        game.Send(ada, CommandKind.Drop, number: 3);

        Match().Result.ShouldBe(1);
        Match().Run(Match().Last, 1).Count.ShouldBe(4);
        game.Send(bea, CommandKind.Drop, number: 3);
        Match().Board[31].ShouldBe(0);
    }

    /// <summary>A full column or one there is no such thing as takes nothing, and the turn stays.</summary>
    [Test]
    public void ABadColumnIsRefused()
    {
        Join();

        foreach (int turn in Enumerable.Range(0, 3))
        {
            game.Send(ada, CommandKind.Drop, number: 6);
            game.Send(bea, CommandKind.Drop, number: 6);
        }

        foreach (int column in (int[])[6, -1, 7, int.MaxValue])
        {
            game.Send(ada, CommandKind.Drop, number: column);
        }

        Match().Turn.ShouldBe(1);
        Match().Board.Count(piece => piece != 0).ShouldBe(6);
    }

    /// <summary>A new round clears the frame and gives the other side the first move.</summary>
    [Test]
    public void TheOtherSideOpensTheNextRound()
    {
        Join();
        game.Send(ada, CommandKind.Rematch);
        Match().Round.ShouldBe(1);
        Win();

        game.Send(bea, CommandKind.Rematch);

        Match().Round.ShouldBe(2);
        Match().Turn.ShouldBe(2);
        Match().Result.ShouldBe(0);
        Match().Board.ShouldAllBe(piece => piece == 0);
    }

    /// <summary>Getting up, walking off, or the table being taken up ends the game.</summary>
    [Test]
    public void LeavingEndsTheGame()
    {
        Join();
        game.Send(bea, CommandKind.LeaveTable);
        game.State.Matches.ShouldBeEmpty();
        game.Messages.ShouldContain(words => words.Contains("left the table"));

        Join();
        bea.X += 10;
        game.Run(0.2f);
        game.State.Matches.ShouldBeEmpty();

        game.Stand(bea, new Cell(table.X + 1, table.Y));
        Join();
        game.Farm.Objects.Remove(game.Farm.Index(table));
        game.Run(0.2f);
        game.State.Matches.ShouldBeEmpty();
    }

    /// <summary>A farmer alone at a table may play the house, which takes its turn after a moment.</summary>
    [Test]
    public void TheHouseMakesUpTheNumbers()
    {
        game.Send(ada, CommandKind.Interact, table);
        game.Send(ada, CommandKind.Challenge, text: "house");
        game.Send(ada, CommandKind.Drop, number: 3);
        Match().Turn.ShouldBe(2);

        game.Run(1.5f);

        Match().Turn.ShouldBe(1);
        Match().Board.Count(piece => piece == 2).ShouldBe(1);
    }

    /// <summary>A neighbor can be taken on only from a talk with them, stays for the game, and is warmed by it once a day.</summary>
    [Test]
    public void ANeighborPlaysAndIsWarmedOnceADay()
    {
        game.Send(ada, CommandKind.Challenge, text: "finn");
        game.State.Matches.ShouldBeEmpty();

        game.Services.Social.Talk(game.Context, ada, "finn");
        int before = ada.Relationship("finn").Points;
        game.Send(ada, CommandKind.Challenge, text: "finn");

        ada.Conversation.ShouldBeNull();
        Match().Neighbor.ShouldBe("finn");
        float x = game.State.Villagers["finn"].X;
        game.Run(2);
        game.State.Villagers["finn"].X.ShouldBe(x);

        Lose();
        ada.Relationship("finn").Points.ShouldBe(before + 20);
        game.World.Total("table_wins").ShouldBe(0);

        game.Send(ada, CommandKind.Rematch);
        Match().Turn = 1;
        Win();

        ada.Relationship("finn").Points.ShouldBe(before + 20);
        game.World.Total("table_wins").ShouldBe(1);
    }

    /// <summary>The computer takes a win when it has one, and stops the other side's when it has none.</summary>
    [Test]
    public void ASharpComputerWinsAndBlocks()
    {
        MatchState match = new() { Player = "a", Map = "settlement", Neighbor = "house" };
        match.Board[35] = match.Board[36] = match.Board[37] = 1;
        game.Services.Tabletop.Choose(match, 2, 1, new Random(1)).ShouldBe(3);

        match.Board[41] = match.Board[34] = match.Board[27] = 2;
        game.Services.Tabletop.Choose(match, 2, 1, new Random(1)).ShouldBe(6);
    }

    /// <summary>A dull computer still only ever plays a column with room in it, and finds none in a full frame.</summary>
    [Test]
    public void TheComputerPlaysWithinTheFrame()
    {
        Random random = new(3);
        MatchState match = new() { Player = "a", Map = "settlement", Neighbor = "house" };
        int side = 1;

        for (int move = 0; move < 42; move++)
        {
            int column = game.Services.Tabletop.Choose(match, side, random.NextSingle(), random);
            int place = match.Landing(column);
            place.ShouldBeGreaterThanOrEqualTo(0);
            match.Board[place] = side;
            side = 3 - side;
        }

        game.Services.Tabletop.Choose(match, side, 1, random).ShouldBe(-1);
    }

    /// <summary>A dining room saved before there was a game table is given one.</summary>
    [Test]
    public void AnOlderDiningRoomGainsATable()
    {
        MapState dining = game.State.Maps["tavern_room"];
        Cell corner = new(17, 7);
        dining.ObjectAt(corner)!.Item.ShouldBe("game_table");
        dining.Objects.Remove(dining.Index(corner));

        game.Services.Upgrade.Apply(game.State);

        dining.ObjectAt(corner)!.Item.ShouldBe("game_table");
    }

    /// <summary>A neighbor in a game stays for it, whatever another farmer asks of them.</summary>
    [Test]
    public void ANeighborAtPlayIsNotInvitedAway()
    {
        game.Services.Social.Talk(game.Context, ada, "finn");
        game.Send(ada, CommandKind.Challenge, text: "finn");
        game.Stand(bea, new Cell(table.X - 1, table.Y + 2));
        bea.Relationship("finn").Points = 1250;
        game.Services.Social.Talk(game.Context, bea, "finn");

        game.Send(bea, CommandKind.Companion, text: "finn");
        game.Run(0.2f);

        game.State.Villagers["finn"].Following.ShouldBeNull();
        Match().Neighbor.ShouldBe("finn");
        game.Messages.ShouldContain("Finn is in the middle of a game.");
    }

    /// <summary>A neighbor out with one farmer stays for another's game, and catches their own farmer up afterwards.</summary>
    [Test]
    public void ACompanionStaysForAnotherFarmersGame()
    {
        VillagerState finn = game.State.Villagers["finn"];
        finn.Following = bea.Id;
        game.Services.Social.Talk(game.Context, ada, "finn");
        game.Send(ada, CommandKind.Challenge, text: "finn");
        (float x, float y) = (finn.X, finn.Y);

        game.Clear(game.Farm, new Cell(table.X + 12, table.Y));
        game.Stand(bea, new Cell(table.X + 12, table.Y));
        game.Run(1);

        Match().Neighbor.ShouldBe("finn");
        (finn.X, finn.Y).ShouldBe((x, y));

        game.Send(ada, CommandKind.LeaveTable);
        game.Run(0.2f);
        MathF.Abs(finn.X - bea.X).ShouldBeLessThan(3);
    }

    /// <summary>A game does not carry over to the next morning, even at a table beside where farmers wake.</summary>
    [Test]
    public void TheNightEndsTheGame()
    {
        MapState home = game.State.Maps["home"];
        Cell spawn = home.Places["spawn"];
        Cell beside = new(spawn.X, spawn.Y - 1);
        game.Clear(home, beside);
        home.Objects[home.Index(beside)] = new MapObject { Kind = ObjectKind.Placed, Item = "game_table", Health = 1 };
        game.Stand(ada, spawn, "home");
        game.Send(ada, CommandKind.Interact, beside);
        game.Send(ada, CommandKind.Challenge, text: "house");
        Match().Neighbor.ShouldBe("house");
        int day = game.World.Day;
        game.State.Phase = DayPhase.Evening;

        game.Send(ada, CommandKind.MoveOn, number: 1);
        game.Send(bea, CommandKind.MoveOn, number: 1);
        game.Run(0.2f);

        game.World.Day.ShouldBe(day + 1);
        game.State.Matches.ShouldBeEmpty();
    }

    /// <summary>The game is changed before the first move or after a round, never to get out of one.</summary>
    [Test]
    public void TheGameChangesOnlyBetweenRounds()
    {
        Join();
        game.Send(bea, CommandKind.ChangeGame);
        Match().Game.ShouldBe(TableGame.Fences);
        Match().IsWhole.ShouldBeTrue();

        game.Send(ada, CommandKind.Drop, number: 0);
        game.Send(bea, CommandKind.ChangeGame);

        Match().Game.ShouldBe(TableGame.Fences);
        Match().Board[0].ShouldBe(1);
    }

    /// <summary>Whoever lays the fourth rail takes the field and goes again, and no rail is laid twice or off the paddock.</summary>
    [Test]
    public void ClosingAFieldEarnsAnotherRail()
    {
        Join();
        game.Send(ada, CommandKind.ChangeGame);
        game.Send(ada, CommandKind.Drop, number: 0);
        game.Send(bea, CommandKind.Drop, number: 0);

        foreach (int rail in (int[])[-1, MatchState.Rails, int.MaxValue])
        {
            game.Send(bea, CommandKind.Drop, number: rail);
        }

        Match().Turn.ShouldBe(2);
        game.Send(bea, CommandKind.Drop, number: 5);
        game.Send(ada, CommandKind.Drop, number: 30);
        game.Send(bea, CommandKind.Drop, number: 31);

        Match().Tally(2).ShouldBe(1);
        Match().Turn.ShouldBe(2);
    }

    /// <summary>The last field closed ends the round, the fuller paddock winning.</summary>
    [Test]
    public void TheFullerPaddockWins()
    {
        Join();
        game.Send(ada, CommandKind.ChangeGame);
        Array.Fill(Match().Board, 2);
        Array.Fill(Match().Board, 1, MatchState.Rails, 13);
        Match().Board[0] = Match().Board[MatchState.Rails] = 0;

        game.Send(ada, CommandKind.Drop, number: 0);

        Match().Result.ShouldBe(1);
        game.Send(bea, CommandKind.ChangeGame);
        Match().Game.ShouldBe(TableGame.Acorns);
        Match().Turn.ShouldBe(2);
        Match().IsBlank.ShouldBeTrue();
    }

    /// <summary>A sharp neighbor closes what lies open, and otherwise gives no third side away.</summary>
    [Test]
    public void ASharpNeighborMindsTheFences()
    {
        MatchState match = new() { Player = "ada", Map = "farm", Game = TableGame.Fences };
        match.Clear();
        match.Lay(0, 1);
        match.Lay(30, 1);

        foreach (int seed in Enumerable.Range(0, 20))
        {
            int rail = game.Services.Tabletop.Choose(match, 2, 1, new Random(seed));
            match.Beside(rail).ShouldAllBe(field => match.Sides(field) < 2);
        }

        match.Lay(5, 1);

        game.Services.Tabletop.Choose(match, 2, 1, new Random(1)).ShouldBe(31);
    }

    private void Join()
    {
        game.Send(ada, CommandKind.Interact, table);
        game.Send(bea, CommandKind.Interact, table);
    }

    private MatchState Match()
        => game.State.Matches.Single();

    // Sets up three acorns along the foot and drops the fourth.
    private void Win()
    {
        Array.Clear(Match().Board);
        Match().Board[35] = Match().Board[36] = Match().Board[37] = 1;
        Match().Turn = 1;
        game.Send(ada, CommandKind.Drop, number: 3);
    }

    // Sets up three berries along the foot and lets the neighbor finish them.
    private void Lose()
    {
        Array.Clear(Match().Board);
        Match().Board[35] = Match().Board[36] = Match().Board[37] = 2;
        Match().Turn = 1;
        game.Send(ada, CommandKind.Drop, number: 6);

        for (int tries = 0; tries < 20 && Match().Result == 0; tries++)
        {
            game.Run(1);

            if (Match().Result == 0)
            {
                Array.Clear(Match().Board);
                Match().Board[35] = Match().Board[36] = Match().Board[37] = 2;
                game.Send(ada, CommandKind.Drop, number: 6);
            }
        }

        Match().Result.ShouldBe(2);
    }
}
