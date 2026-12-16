namespace Markwardt.TownSim;

/// <summary>Tests of what walls stop, what bombs and placing say when refused, and who is asked to help the fallen.</summary>
internal sealed class BlowAndBombTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 20, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with a cleared patch around the farmer, who faces right.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 4);
        game.Stand(player, here);
        player.Facing = Direction.Right;
    }

    /// <summary>A blow lands across open ground and not through a wall of cliff.</summary>
    [Test]
    public void ABlowDoesNotGoThroughAWall()
    {
        EnemyState slime = Set(new Cell(here.X + 2, here.Y));
        slime.X = here.X + 2.05f;
        int health = slime.Health;

        game.Farm.SetGround(new Cell(here.X + 1, here.Y), Ground.Cliff);
        game.Services.Combat.Strike(game.Context, player, 5);
        slime.Health.ShouldBe(health);

        game.Farm.SetGround(new Cell(here.X + 1, here.Y), Ground.Grass);
        game.Services.Combat.Strike(game.Context, player, 5);
        slime.Health.ShouldBeLessThan(health);
    }

    /// <summary>Every kind of wall the far places are built of stops an arrow.</summary>
    [Test]
    public void CliffsAndBluffsShield()
    {
        Cell ahead = new(here.X + 1, here.Y);

        foreach (Ground ground in (Ground[])[Ground.Cliff, Ground.Bluff, Ground.Crag, Ground.SandWall])
        {
            game.Farm.SetGround(ahead, ground);
            game.Farm.Shields(ahead).ShouldBeTrue(ground.ToString());
        }

        game.Farm.SetGround(ahead, Ground.Water);
        game.Farm.Shields(ahead).ShouldBeFalse();
    }

    /// <summary>A bomb says why it was not set down, and may be set down in the sea cave.</summary>
    [Test]
    public void ABombSaysWhyItStays()
    {
        player.Inventory.Add(game.Services.Catalog.Items["bomb"], 2);
        game.Farm.Objects[game.Farm.Index(new Cell(here.X + 1, here.Y))] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 2 };
        game.Services.Bombs.Light(game.Context, player, game.Farm, new Cell(here.X + 1, here.Y));
        game.Messages.ShouldContain("Set it down on open ground beside what you want to break.");

        game.Services.Bombs.Light(game.Context, player, game.State.Maps["home"], new Cell(2, 3));
        game.Messages.ShouldContain("There is nothing in here that needs blowing up.");
        player.Inventory.CountOf("bomb").ShouldBe(2);

        MapState cave = game.State.Maps["seacave"];
        Cell open = Enumerable.Range(0, cave.Width * cave.Height).Select(cave.CellAt).First(cell => !cave.IsBlocked(cell));
        game.Services.Bombs.Light(game.Context, player, cave, open);
        player.Inventory.CountOf("bomb").ShouldBe(1);
    }

    /// <summary>Setting something down underground is answered.</summary>
    [Test]
    public void NothingIsSetDownUnderground()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        Cell open = Enumerable.Range(0, mine.Width * mine.Height).Select(mine.CellAt)
            .First(cell => !mine.IsBlocked(cell) && !mine.IsBlocked(new Cell(cell.X + 1, cell.Y)) && mine.ObjectAt(new Cell(cell.X + 1, cell.Y)) is null);
        game.Stand(player, open, "mine1");
        game.State.Enemies.Clear();
        game.Hold(player, "torch");

        game.Use(player, new Cell(open.X + 1, open.Y));

        game.Messages.ShouldContain("Nothing can be set down this far underground.");
        player.Inventory.CountOf("torch").ShouldBe(1);
    }

    /// <summary>A slime is jarred at half of what it appeared with, which is more in company.</summary>
    [Test]
    public void ASlimeIsWeighedAgainstWhatItAppearedWith()
    {
        EnemyState slime = Set(new Cell(here.X + 1, here.Y));
        slime.Vigor.ShouldBe(slime.Health);
        slime.Vigor = slime.Health = 100;
        slime.Health = 50;
        game.Hold(player, "slime_jar");

        game.Use(player, new Cell(here.X + 1, here.Y));

        game.Messages.ShouldNotContain(message => message.Contains("too lively"));
    }

    /// <summary>Only when somebody is left standing is anyone asked to help.</summary>
    [Test]
    public void HelpIsAskedForOnlyWhenThereIsAHelper()
    {
        Fell(game);
        game.Messages.ShouldContain("Ada is down!");

        TestGame shared = new(7, "Ada", "Bo");
        Fell(shared);
        shared.Messages.ShouldContain("Ada is down! Reach them to help them up.");
    }

    private void Fell(TestGame where)
    {
        PlayerState ada = where.State.Players["ada"];
        where.Clear(where.Farm, here, 4);
        where.Stand(ada, here);
        where.State.Enemies.Clear();
        ada.Health = 1;
        ada.Inventory.Add(where.Services.Catalog.Items["bomb"]);
        where.Services.Bombs.Light(where.Context, ada, where.Farm, new Cell(here.X + 1, here.Y));
        // Alone, a farmer wakes at home at once, so only what was said shows that they fell.
        where.Run(2.5f);
    }

    private EnemyState Set(Cell cell)
    {
        game.State.Enemies.Clear();
        game.Services.Combat.Spawn(game.Context, "slime", game.Farm, cell);
        return game.State.Enemies.Single();
    }
}
