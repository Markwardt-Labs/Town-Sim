namespace Markwardt.TownSim;

/// <summary>Tests of bombs: lighting, the fuse, and what the blast touches.</summary>
internal sealed class BombTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell spot = TestAt.Of("settlement", 14, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside a clear patch of the farm.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, spot, 4);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
    }

    /// <summary>Lighting takes one bomb from the pack and sets it on the tile with a two second fuse.</summary>
    [Test]
    public void LightingUsesOne()
    {
        game.Hold(player, "bomb", 3);

        game.Send(player, CommandKind.Use, spot);

        player.Inventory.CountOf("bomb").ShouldBe(2);
        BombState bomb = game.State.Bombs.ShouldHaveSingleItem();
        (bomb.Map, bomb.X, bomb.Y, bomb.Owner).ShouldBe((game.Farm.Id, spot.X, spot.Y, player.Id));
        bomb.Fuse.ShouldBe(2);

        game.Send(player, CommandKind.Use, spot);
        game.State.Bombs.Count.ShouldBe(1, "a tile takes one bomb");
        player.Inventory.CountOf("bomb").ShouldBe(2);
    }

    /// <summary>A bomb is not wasted on a tile that cannot take it.</summary>
    [Test]
    public void ABlockedTileTakesNone()
    {
        Put(spot, ObjectKind.Rock);
        game.Hold(player, "bomb");

        game.Send(player, CommandKind.Use, spot);

        game.State.Bombs.ShouldBeEmpty();
        player.Inventory.CountOf("bomb").ShouldBe(1);
    }

    /// <summary>Indoors nothing is lit, whether at home or in the greenhouse.</summary>
    [Test]
    public void IndoorsRefuses()
    {
        game.World.Projects.Add("greenhouse");
        game.Farm.Buildings.Add(new BuildingState { Id = "greenhouse", Sprite = "greenhouse", X = 2, Y = 28, Width = 5, Height = 3 });
        game.Hold(player, "bomb", 2);

        foreach ((string map, Cell stand) in (ReadOnlySpan<(string, Cell)>)[("home", new Cell(3, 4)), ("greenhouse", new Cell(5, 5))])
        {
            game.Stand(player, stand, map);
            game.Send(player, CommandKind.Use, new Cell(stand.X + 1, stand.Y));
        }

        game.State.Bombs.ShouldBeEmpty();
        player.Inventory.CountOf("bomb").ShouldBe(2);
    }

    /// <summary>The mines are no place to hold back.</summary>
    [Test]
    public void TheMinesAllowIt()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine1");
        Cell target = new(15, 12);
        mine.Objects.Remove(mine.Index(target));
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(15, 13), "mine1");
        game.Hold(player, "bomb");

        game.Send(player, CommandKind.Use, target);

        game.State.Bombs.ShouldHaveSingleItem().Map.ShouldBe("mine1");
        player.Inventory.CountOf("bomb").ShouldBe(0);
    }

    /// <summary>When the fuse is out, rock and growth give way and everything else stays.</summary>
    [Test]
    public void TheBlastBreaksOnlyRockAndGrowth()
    {
        Put(new Cell(spot.X + 1, spot.Y), ObjectKind.Rock);
        Put(new Cell(spot.X, spot.Y + 2), ObjectKind.Ore, "ore_copper");
        Put(new Cell(spot.X, spot.Y - 1), ObjectKind.Weed);
        Put(new Cell(spot.X + 2, spot.Y + 1), ObjectKind.Bush);
        Cell tree = new(spot.X + 1, spot.Y + 1);
        Cell chest = new(spot.X + 1, spot.Y - 1);
        Cell corner = new(spot.X + 2, spot.Y + 2);
        Cell far = new(spot.X + 3, spot.Y);
        Put(tree, ObjectKind.Tree);
        Put(chest, ObjectKind.Placed, "chest");
        Put(corner, ObjectKind.Rock);
        Put(far, ObjectKind.Rock);
        game.Hold(player, "bomb");
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Send(player, CommandKind.Use, spot);
        game.Stand(player, TestAt.Of("settlement", 2, 2));

        game.Run(1.8f);
        game.Farm.ObjectAt(new Cell(spot.X + 1, spot.Y)).ShouldNotBeNull();
        game.Run(0.4f);

        game.State.Bombs.ShouldBeEmpty();
        game.Farm.ObjectAt(new Cell(spot.X + 1, spot.Y)).ShouldBeNull();
        game.Farm.ObjectAt(new Cell(spot.X, spot.Y + 2)).ShouldBeNull();
        game.Farm.ObjectAt(new Cell(spot.X, spot.Y - 1)).ShouldBeNull();
        game.Farm.ObjectAt(new Cell(spot.X + 2, spot.Y + 1)).ShouldBeNull();
        game.Farm.ObjectAt(tree).ShouldNotBeNull();
        game.Farm.ObjectAt(chest).ShouldNotBeNull();
        game.Farm.ObjectAt(corner).ShouldNotBeNull("it is out of the radius");
        game.Farm.ObjectAt(far).ShouldNotBeNull();
        game.State.Drops.ShouldContain(drop => drop.Item == "stone");
        game.State.Drops.ShouldContain(drop => drop.Item == "copper_ore");
        game.State.Drops.Where(drop => drop.Item == "fiber").Sum(drop => drop.Count).ShouldBe(4);
        player.Practice[SkillKind.Mining].ShouldBe(12);
        game.Context.Events.ShouldContain(happened => happened.Text == "blast");
    }

    /// <summary>Enemies near it lose sixty health, nearby players twenty, and a kill is practice for its owner.</summary>
    [Test]
    public void TheBlastHurtsAndTeaches()
    {
        game.Simulation.Join("Bo");
        PlayerState bo = game.State.Players["bo"];
        EnemyState weak = Enemy("slime", spot.X + 1.5f, spot.Y + 0.5f, 20);
        EnemyState tough = Enemy("golem", spot.X - 0.5f, spot.Y + 0.5f, 360);
        EnemyState far = Enemy("slime", spot.X + 4.5f, spot.Y + 0.5f, 20);
        game.Stand(player, new Cell(spot.X - 1, spot.Y));
        game.Stand(bo, new Cell(spot.X + 5, spot.Y));
        Light();

        game.Services.Bombs.Update(game.Context, 2);

        game.State.Enemies.ShouldNotContain(weak);
        tough.Health.ShouldBe(300);
        far.Health.ShouldBe(20);
        player.Health.ShouldBe(80);
        bo.Health.ShouldBe(100);
        player.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBeGreaterThan(0);
        bo.Practice.GetValueOrDefault(SkillKind.Combat).ShouldBe(0);
        game.World.Total("slain_slime").ShouldBe(1);
    }

    /// <summary>The bomb still goes off when its owner has gone.</summary>
    [Test]
    public void TheOwnerMayHaveLeft()
    {
        Put(new Cell(spot.X + 1, spot.Y), ObjectKind.Rock);
        EnemyState slime = Enemy("slime", spot.X + 0.5f, spot.Y + 1.5f, 1);
        game.State.Bombs.Add(new BombState { Id = 900, Map = game.Farm.Id, X = spot.X, Y = spot.Y, Fuse = 1, Owner = "nobody" });

        Should.NotThrow(() => game.Services.Bombs.Update(game.Context, 1));

        game.State.Bombs.ShouldBeEmpty();
        game.State.Enemies.ShouldNotContain(slime);
        game.Farm.ObjectAt(new Cell(spot.X + 1, spot.Y)).ShouldBeNull();
    }

    /// <summary>A bomb on a map that is gone just disappears.</summary>
    [Test]
    public void AVanishedMapIsHarmless()
    {
        game.State.Bombs.Add(new BombState { Id = 901, Map = "mine7", X = 3, Y = 3, Fuse = 0.1f, Owner = player.Id });

        Should.NotThrow(() => game.Services.Bombs.Update(game.Context, 1));

        game.State.Bombs.ShouldBeEmpty();
    }

    /// <summary>A bomb does not outlast the day.</summary>
    [Test]
    public void TheDayEndClearsBombs()
    {
        game.State.Bombs.Add(new BombState { Id = 902, Map = game.Farm.Id, X = spot.X, Y = spot.Y, Fuse = 100, Owner = player.Id });

        game.Sleep();

        game.State.Bombs.ShouldBeEmpty();
    }

    private void Light()
    {
        game.Hold(player, "bomb");
        game.Send(player, CommandKind.Use, spot);
    }

    private void Put(Cell cell, ObjectKind kind, string item = "")
        => game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = kind, Item = item, Health = 2 };

    private EnemyState Enemy(string kind, float x, float y, int health)
    {
        EnemyState enemy = new() { Id = game.World.NextId++, Kind = kind, Map = game.Farm.Id, X = x, Y = y, Health = health };
        game.State.Enemies.Add(enemy);
        return enemy;
    }
}
