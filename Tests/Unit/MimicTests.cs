namespace Markwardt.TownSim;

/// <summary>Tests of the chest that bites.</summary>
internal sealed class MimicTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell lair = TestAt.Of("settlement", 40, 36);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Lays a mimic on cleared ground, well away from the farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, lair, 6);
        game.Stand(player, new Cell(lair.X - 5, lair.Y));
        game.Services.Combat.Ambush(game.Context, game.Farm, lair);
    }

    private EnemyState Mimic => game.State.Enemies.Single(enemy => enemy.Kind == "mimic");

    /// <summary>It does not stir while nobody is near, however long it waits.</summary>
    [Test]
    public void ItLiesStill()
    {
        (float x, float y) = (Mimic.X, Mimic.Y);

        game.Run(30);

        Mimic.Disguised.ShouldBeTrue();
        (Mimic.X, Mimic.Y).ShouldBe((x, y));
    }

    /// <summary>Coming close springs it, with a moment before it bites.</summary>
    [Test]
    public void ItSpringsOnWhoeverComesNear()
    {
        game.Stand(player, new Cell(lair.X - 1, lair.Y));
        int health = player.Health;

        game.Run(0.2f);

        Mimic.Disguised.ShouldBeFalse();
        game.Messages.ShouldContain("That chest has teeth!");
        player.Health.ShouldBe(health);

        game.Run(2);
        player.Health.ShouldBeLessThan(health);
    }

    /// <summary>Hurting it from farther off springs it too.</summary>
    [Test]
    public void ItSpringsWhenHurt()
    {
        Mimic.Health -= 5;

        game.Run(0.2f);

        Mimic.Disguised.ShouldBeFalse();
    }

    /// <summary>A loyal dog is as fooled as anyone, and does not go for a chest.</summary>
    [Test]
    public void ADogLeavesItBe()
    {
        game.State.Pets.Add(new PetState { Id = 700, Kind = "dog", Name = "Biscuit", Map = "overworld", X = player.X, Y = player.Y, Follows = player.Id, Affection = 100 });
        game.Stand(player, new Cell(lair.X - 3, lair.Y));

        game.Run(5);

        Mimic.Disguised.ShouldBeTrue();
    }

    /// <summary>They lie in wait only deeper in the mine, and never where a floor has to be cleared.</summary>
    [Test]
    public void TheyHideOnlyDeepInTheMine()
    {
        game.State.Enemies.Clear();
        int found = 0;

        for (int floor = 1; floor <= 40; floor++)
        {
            MapState map = game.Services.Actions.Map(game.Context, "mine" + floor);
            EnemyState? hidden = game.State.Enemies.FirstOrDefault(enemy => enemy.Map == map.Id && enemy.Kind == "mimic");

            if (hidden is null)
            {
                continue;
            }

            floor.ShouldBeGreaterThanOrEqualTo(4);
            map.Theme.ShouldNotBe("infested");
            hidden.Disguised.ShouldBeTrue();
            map.IsBlocked(new Cell((int)hidden.X, (int)hidden.Y)).ShouldBeFalse();
            found++;
        }

        found.ShouldBeInRange(1, 25);
    }
}
