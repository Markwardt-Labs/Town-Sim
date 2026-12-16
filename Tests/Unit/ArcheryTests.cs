namespace Markwardt.TownSim;

/// <summary>Tests of loosing arrows, what they hit and what stops them.</summary>
internal sealed class ArcheryTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player with a bow and arrows in a clear field.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 10);

        for (int x = here.X - 10; x <= here.X + 10; x++)
        {
            for (int y = here.Y - 3; y <= here.Y + 3; y++)
            {
                game.Farm.SetGround(new Cell(x, y), Ground.Grass);
            }
        }

        game.Stand(player, here);
        player.Inventory.Add(game.Services.Catalog.Items["arrow"], 5);
        game.Hold(player, "bow");
        game.Context.Events.Clear();
    }

    /// <summary>The bow shoots toward a tile however far, using an arrow.</summary>
    [Test]
    public void AShotFliesTowardTheTarget()
    {
        game.Send(player, CommandKind.Use, new Cell(here.X + 8, here.Y));

        ArrowState arrow = game.State.Arrows.ShouldHaveSingleItem();
        game.State.AreaOf(arrow).ShouldBe("settlement");
        arrow.Owner.ShouldBe(player.Id);
        arrow.Y.ShouldBe(player.Y - 0.3f);
        arrow.DriftX.ShouldBe(13, 0.1f);
        MathF.Sqrt((arrow.DriftX * arrow.DriftX) + (arrow.DriftY * arrow.DriftY)).ShouldBe(13, 0.001f);
        arrow.Power.ShouldBe(12);
        player.Inventory.CountOf("arrow").ShouldBe(4);
        player.Activity.ShouldBe(PlayerActivity.Swinging);
        player.Facing.ShouldBe(Direction.Right);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Sound && happened.Text == "swing");
    }

    /// <summary>A target right beside the archer only says which way, so the shot is dead straight.</summary>
    [Test]
    public void ANearTargetShootsStraight()
    {
        (Cell Target, float X, float Y)[] shots =
        [
            (new(here.X - 1, here.Y), -13, 0),
            (new(here.X + 1, here.Y), 13, 0),
            (new(here.X, here.Y - 1), 0, -13),
            (new(here.X, here.Y + 1), 0, 13),
        ];

        foreach ((Cell target, float x, float y) in shots)
        {
            game.State.Arrows.Clear();
            player.Activity = PlayerActivity.Idle;

            game.Send(player, CommandKind.Use, target);

            ArrowState arrow = game.State.Arrows.ShouldHaveSingleItem();
            arrow.DriftX.ShouldBe(x);
            arrow.DriftY.ShouldBe(y);
        }
    }

    /// <summary>With no arrows the bow only says so.</summary>
    [Test]
    public void AnEmptyQuiverShootsNothing()
    {
        player.Inventory.Remove("arrow", 5);

        game.Send(player, CommandKind.Use, new Cell(here.X + 5, here.Y));

        game.State.Arrows.ShouldBeEmpty();
        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("You are out of arrows.");
    }

    /// <summary>Practice, ring, meal and perk all put weight behind the arrow.</summary>
    [Test]
    public void SkillAndGearAddPower()
    {
        player.Practice[SkillKind.Combat] = 750;
        player.Ring = "ruby_ring";
        player.Buff = BuffKind.Might;
        player.BuffUntil = 2000;
        player.Perks.Add("fighter");

        game.Send(player, CommandKind.Use, new Cell(here.X + 5, here.Y));

        game.State.Arrows.ShouldHaveSingleItem().Power.ShouldBe(12 + 5 + 5 + 6 + 6);
    }

    /// <summary>An arrow wounds the first enemy in its way and is gone.</summary>
    [Test]
    public void AnArrowWoundsAnEnemy()
    {
        EnemyState slime = Spawn("slime", new Cell(here.X + 4, here.Y));
        int health = slime.Health;
        game.Services.Archery.Loose(game.Context, player, new Cell(here.X + 4, here.Y));
        game.State.Arrows[0].DriftY = 0;

        game.Services.Archery.Update(game.Context, 0.5f);

        slime.Health.ShouldBe(health - 12);
        slime.Hurt.ShouldBeGreaterThan(0);
        game.State.Arrows.ShouldBeEmpty();

        slime.Health = 1;
        player.Activity = PlayerActivity.Idle;
        game.Services.Archery.Loose(game.Context, player, new Cell(here.X + 4, here.Y));
        game.Services.Archery.Update(game.Context, 0.5f);

        game.State.Enemies.ShouldNotContain(slime);
        game.World.Total("slain_slime").ShouldBe(1);
        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBeGreaterThan(0);
    }

    /// <summary>A fast arrow cannot pass through an enemy between two moments.</summary>
    [Test]
    public void ALongStepStillHits()
    {
        EnemyState slime = Spawn("slime", new Cell(here.X + 3, here.Y));
        int health = slime.Health;
        Loose();

        game.Services.Archery.Update(game.Context, 0.6f);

        slime.Health.ShouldBeLessThan(health);
    }

    /// <summary>Enemies on other maps, and arrows of nobody known, touch nothing.</summary>
    [Test]
    public void NothingIsStruckElsewhere()
    {
        EnemyState slime = Spawn("slime", new Cell(here.X + 3, here.Y));
        int health = slime.Health;
        slime.Map = "home";
        Loose();
        game.Services.Archery.Update(game.Context, 0.3f);
        slime.Health.ShouldBe(health);

        slime.Map = game.Farm.Id;
        game.State.Arrows.Clear();
        Loose();
        game.State.Arrows[0].Owner = "nobody";
        game.Services.Archery.Update(game.Context, 0.3f);
        slime.Health.ShouldBe(health);
        game.State.Arrows.Count.ShouldBe(1);
    }

    /// <summary>An arrow falls when its flight is spent.</summary>
    [Test]
    public void AnArrowOnlyFliesSoFar()
    {
        Loose();
        ArrowState arrow = game.State.Arrows[0];
        float start = arrow.X;

        game.Services.Archery.Update(game.Context, 0.3f);

        game.State.Arrows.ShouldBe([arrow]);
        arrow.X.ShouldBe(start + 3.9f, 0.01f);
        arrow.Life.ShouldBe(0.35f, 0.001f);

        game.Services.Archery.Update(game.Context, 0.4f);

        game.State.Arrows.ShouldBeEmpty();
    }

    /// <summary>Walls, buildings, trees and rock stop an arrow.</summary>
    [Test]
    public void SolidThingsStopArrows()
    {
        Cell ahead = new(here.X + 3, here.Y);

        foreach (ObjectKind kind in (ObjectKind[])[ObjectKind.Tree, ObjectKind.Rock, ObjectKind.Ore, ObjectKind.Scenery, ObjectKind.Obstacle, ObjectKind.GiantCrop])
        {
            game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = kind, Item = "stone" };
            Stopped().ShouldBeTrue(kind.ToString());
        }

        game.Farm.Objects.Remove(game.Farm.Index(ahead));

        foreach (Ground ground in (Ground[])[Ground.Wall, Ground.CaveWall, Ground.Void])
        {
            game.Farm.SetGround(ahead, ground);
            Stopped().ShouldBeTrue(ground.ToString());
        }

        game.Farm.SetGround(ahead, Ground.Grass);
        game.Farm.Buildings.Add(new BuildingState { Id = "shed", Sprite = "coop", X = ahead.X, Y = here.Y - 1, Width = 1, Height = 2 });
        Stopped().ShouldBeTrue("a building");
    }

    /// <summary>Water, weeds, bushes and placed things let an arrow by.</summary>
    [Test]
    public void LowThingsLetArrowsBy()
    {
        Cell ahead = new(here.X + 3, here.Y);
        game.Farm.SetGround(ahead, Ground.Water);
        Stopped().ShouldBeFalse("water");
        game.Farm.SetGround(ahead, Ground.Grass);

        foreach (ObjectKind kind in (ObjectKind[])[ObjectKind.Weed, ObjectKind.Placed])
        {
            game.Farm.Objects[game.Farm.Index(ahead)] = new MapObject { Kind = kind, Item = "weed" };
            Stopped().ShouldBeFalse(kind.ToString());
        }
    }

    /// <summary>An arrow over a map that is gone is dropped.</summary>
    [Test]
    public void AnArrowWithNoMapIsDropped()
    {
        Loose();
        game.State.Arrows[0].Map = "mine7";

        game.Services.Archery.Update(game.Context, 0.01f);

        game.State.Arrows.ShouldBeEmpty();
    }

    /// <summary>The running game flies the arrows.</summary>
    [Test]
    public void TheClockFliesArrows()
    {
        Loose();

        game.Run(1);

        game.State.Arrows.ShouldBeEmpty();
    }

    private void Loose()
    {
        player.Activity = PlayerActivity.Idle;
        player.Facing = Direction.Right;
        game.Services.Archery.Loose(game.Context, player, new Cell(here.X + 1, here.Y));
    }

    // An arrow loosed along the row ends before its flight is spent when something is in the way.
    private bool Stopped()
    {
        game.State.Arrows.Clear();
        player.Inventory.Add(game.Services.Catalog.Items["arrow"], 1);
        Loose();
        game.Services.Archery.Update(game.Context, 0.4f);
        return game.State.Arrows.Count == 0;
    }

    private EnemyState Spawn(string kind, Cell cell)
    {
        game.Services.Combat.Spawn(game.Context, kind, game.Farm, cell);
        return game.State.Enemies[^1];
    }
}
