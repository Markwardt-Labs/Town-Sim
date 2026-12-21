namespace Markwardt.TownSim;

/// <summary>Tests of the arena's formats, weekly rotation, rewards and personal bests, and of companions fighting, taking orders and helping up.</summary>
internal sealed class ArmsArenaTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell gong = new(10, 4);
    private readonly Cell chest = new(15, 4);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world with Sable moved in and the farmer on the sand.</summary>
    [Setup]
    public void Start()
    {
        game = new TestGame();
        game.Arrive("sable");
        game.State.Enemies.Clear();
        player = game.Player;
        game.Stand(player, new Cell(gong.X, gong.Y + 1), "arena");
    }

    /// <summary>The strongbox cycles the formats between bouts, with the weekly one in season among them.</summary>
    [Test]
    public void TheStrongboxCyclesFormats()
    {
        List<string> seen = [];

        game.Stand(player, new Cell(chest.X, chest.Y + 1), "arena");

        for (int turn = 0; turn < 8; turn++)
        {
            game.Send(player, CommandKind.Interact, chest);
            seen.Add(game.State.Arena.Format);
            game.Run(0.5f);
        }

        seen.Distinct().Count().ShouldBeGreaterThanOrEqualTo(4);
        seen.Count(id => game.Services.Catalog.ArenaFormats.First(known => known.Id == id).Weekly).ShouldBeLessThanOrEqualTo(2);
        seen.Distinct().Where(id => game.Services.Catalog.ArenaFormats.First(known => known.Id == id).Weekly).Count().ShouldBeLessThanOrEqualTo(1);
    }

    /// <summary>A boss rush sends one great beast a wave, and clearing it pays its reward once and records the best.</summary>
    [Test]
    public void ABossRushPaysItsReward()
    {
        game.State.Arena.Format = "boss_rush";
        ArenaFormat rush = game.Services.Catalog.ArenaFormats.Single(known => known.Id == "boss_rush");
        game.Send(player, CommandKind.Interact, gong);

        for (int wave = 1; wave <= rush.Waves; wave++)
        {
            game.Run(7);
            game.State.Enemies.ShouldContain(enemy => enemy.Map == "arena" && enemy.Kind == rush.Bosses[wave - 1]);
            game.State.Enemies.RemoveAll(enemy => enemy.Map == "arena");
            player.Health = player.MaxHealth;
            game.Run(0.2f);

            if (wave < rush.Waves)
            {
                game.Send(player, CommandKind.Interact, gong);
            }
        }

        player.Inventory.CountOf(rush.Reward!).ShouldBe(1);
        player.Bests["boss_rush"].ShouldBe(rush.Waves);
        game.State.Arena.Running.ShouldBeFalse();
    }

    /// <summary>A challenge modifier changes the foes: frail ones hit harder with less health, armored ones turn blows.</summary>
    [Test]
    public void ModifiersChangeTheFoes()
    {
        game.State.Arena.Format = "ironclad";
        game.World.Day = ((game.Services.Catalog.ArenaFormats.Where(known => known.Weekly).ToList().FindIndex(known => known.Id == "ironclad")) * 7);
        game.Send(player, CommandKind.Interact, gong);
        game.Run(7);

        game.State.Enemies.Where(enemy => enemy.Map == "arena").ShouldAllBe(enemy => enemy.Plate == 30);
    }

    /// <summary>Companions carry their own classes, obey orders to hold fire and stay, and help a fallen farmer up.</summary>
    [Test]
    public void CompanionsFightObeyAndRevive()
    {
        game = new TestGame();
        player = game.Player;
        Cell field = TestAt.Of("settlement", 14, 34);
        game.Arrive("bram");
        game.Clear(game.Farm, field, 6);
        game.Stand(player, field);
        player.Relationship("bram").Points = 1500;
        player.Relationship("bram").Level = 3;
        game.Meet(player, "bram");
        player.Conversation = new Conversation { Villager = "bram" };
        game.Send(player, CommandKind.Companion, text: "bram");
        player.Conversation = null;
        game.State.Villagers["bram"].Following.ShouldBe(player.Id);
        game.Services.Catalog.CompanionClasses["bram"].ShouldBe("hammer");

        game.Send(player, CommandKind.Order, number: 2);
        game.State.Villagers["bram"].Order.ShouldBe(2);
        EnemyState slime = new() { Id = 9100, Kind = "slime", Map = game.Farm.Id, X = player.X + 2, Y = player.Y, Health = 500, Vigor = 500, Dozing = 30 };
        game.State.Enemies.Add(slime);
        game.Run(2);
        slime.Health.ShouldBe(500);

        game.Send(player, CommandKind.Order, number: 0);
        game.Run(2);
        slime.Health.ShouldBeLessThan(500);

        game.State.Enemies.Clear();
        player.Health = 0;
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 25;
        game.Run(8);
        player.Activity.ShouldNotBe(PlayerActivity.Downed);
        game.State.Villagers["bram"].Helped.ShouldBe(1);
        player.Ailments.ShouldContainKey("shielded");
    }

    /// <summary>Two farmers who strike the same foe close together give the second blow a bonus.</summary>
    [Test]
    public void CoOpHitsCombo()
    {
        game = new TestGame(7, "Ada", "Bea");
        PlayerState ada = game.State.Players.Values.First();
        PlayerState bea = game.State.Players.Values.Last();
        Cell field = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, field, 6);
        game.Stand(ada, field);
        game.Stand(bea, new Cell(field.X + 2, field.Y));
        EnemyState foe = new() { Id = 9200, Kind = "golem", Map = game.Farm.Id, X = ada.X + 1, Y = ada.Y, Health = 900, Vigor = 900, Dozing = 30 };
        game.State.Enemies.Add(foe);

        int first = game.Services.Combat.Combo(game.Context, ada, foe);
        int second = game.Services.Combat.Combo(game.Context, bea, foe);
        int third = game.Services.Combat.Combo(game.Context, bea, foe);

        first.ShouldBe(0);
        second.ShouldBeGreaterThan(0);
        third.ShouldBe(0);
    }
}
