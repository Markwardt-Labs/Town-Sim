namespace Markwardt.TownSim;

/// <summary>Tests of the floors past the tenth, the wyrm and the weekly chests.</summary>
internal sealed class DeepMineTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a settlement.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>From floor eleven the embers and shades appear and the slimes and skeletons do not.</summary>
    [Test]
    public void DeepFloorsHaveTheirOwnCreatures()
    {
        HashSet<string> kinds = [];

        for (int floor = 11; floor <= 24; floor++)
        {
            string id = $"mine{floor}";
            game.State.Enemies.Clear();
            game.Services.Actions.Map(game.Context, id);
            kinds.UnionWith(game.State.Enemies.Where(enemy => enemy.Map == id && enemy.Kind != "wyrm" && !enemy.Disguised).Select(enemy => enemy.Kind));
        }

        kinds.ShouldContain("ember");
        kinds.ShouldContain("shade");
        kinds.ShouldContain("magma_slime");
        kinds.ShouldContain("cinder_bat");
        kinds.ShouldBeSubsetOf(["skeleton", "ember", "shade", "spider", "ghost", "magma_slime", "cinder_bat", "cliff_lynx", "steam_newt"]);

        game.State.Enemies.Clear();
        game.Services.Actions.Map(game.Context, "mine10");
        game.State.Enemies.ShouldNotContain(enemy => enemy.Kind == "ember" || enemy.Kind == "shade");
    }

    /// <summary>A wyrm lairs on floor fifteen and on every fifteenth after.</summary>
    [Test]
    public void AWyrmLairsOnFloorFifteen()
    {
        foreach ((int floor, int wyrms) in (ReadOnlySpan<(int, int)>)[(14, 0), (15, 1), (16, 0), (30, 1)])
        {
            game.State.Enemies.Clear();
            game.Services.Actions.Map(game.Context, $"mine{floor}");

            game.State.Enemies.Count(enemy => enemy.Kind == "wyrm").ShouldBe(wyrms, $"floor {floor}");
        }
    }

    /// <summary>Felling the wyrm always leaves its scale, is announced and counts.</summary>
    [Test]
    public void TheWyrmDropsItsScale()
    {
        MapState mine = game.Services.Actions.Map(game.Context, "mine15");
        game.State.Enemies.Clear();
        game.Services.Combat.Spawn(game.Context, "wyrm", mine, new Cell(15, 10));
        game.State.Enemies[0].Health = 1;
        game.Stand(player, new Cell(15, 11), "mine15");
        player.Facing = Direction.Up;

        game.Services.Combat.Strike(game.Context, player, 10);

        game.State.Enemies.ShouldBeEmpty();
        game.State.Drops.ShouldContain(drop => drop.Item == "wyrm_scale" && drop.Map == "mine15");
        game.Messages.ShouldContain("A cave wyrm has fallen!");
        game.World.Total("slain_wyrm").ShouldBe(1);
    }

    /// <summary>A fallen wyrm leaves its lair empty for a week.</summary>
    [Test]
    public void AFallenWyrmReturnsAfterAWeek()
    {
        game.World.Day = 3;
        MapState mine = game.Services.Actions.Map(game.Context, "mine15");
        game.State.Enemies.Clear();
        game.Services.Combat.Spawn(game.Context, "wyrm", mine, new Cell(15, 10));
        game.Services.Combat.Wound(game.Context, player, game.State.Enemies[0], 10000);

        foreach ((int day, int wyrms) in (ReadOnlySpan<(int, int)>)[(3, 0), (9, 0), (10, 1)])
        {
            game.World.Day = day;
            game.State.Enemies.Clear();
            game.State.Maps.Remove("mine15");
            game.Services.Actions.Map(game.Context, "mine15");

            game.State.Enemies.Count(enemy => enemy.Kind == "wyrm").ShouldBe(wyrms, $"day {day}");
        }
    }

    /// <summary>An opened chest stays empty for a week and is then filled again.</summary>
    [Test]
    public void AChestRefillsAfterAWeek()
    {
        game.World.Day = 3;
        MapState mine = game.Services.Actions.Map(game.Context, "mine5");
        Cell chest = Chest(mine)!.Value;
        game.State.Enemies.Clear();
        game.Stand(player, new Cell(chest.X, chest.Y + 1), "mine5");

        game.Send(player, CommandKind.Interact, chest);

        mine.ObjectAt(chest).ShouldBeNull();
        game.World.Total("looted_5").ShouldBe(3);

        foreach (int day in (int[])[4, 9])
        {
            game.World.Day = day;
            game.State.Maps.Remove("mine5");
            Chest(game.Services.Actions.Map(game.Context, "mine5")).ShouldBeNull($"day {day}");
        }

        game.World.Day = 10;
        game.State.Maps.Remove("mine5");
        Chest(game.Services.Actions.Map(game.Context, "mine5")).ShouldNotBeNull();
        Chest(game.Services.Actions.Map(game.Context, "mine10")).ShouldNotBeNull("each floor keeps its own count");
    }

    private Cell? Chest(MapState map)
        => map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => (Cell?)map.CellAt(pair.Key)).FirstOrDefault();
}
