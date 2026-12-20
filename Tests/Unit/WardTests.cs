namespace Markwardt.TownSim;

/// <summary>Tests of what holds heat, cold and dark off, and of the bane their foes carry without it.</summary>
internal sealed class WardTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a full farmer.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Each strength of the matching meal effect slows the drain more, and the third stops it.</summary>
    [Test]
    public void StrainFallsWithPotency()
    {
        float now = game.State.Minutes;
        game.Services.Wards.Strain(player, "mine25", now).ShouldBe(1f);

        float[] expected = [1f, 0.6f, 0.25f, 0f];

        for (int potency = 1; potency <= 3; potency++)
        {
            player.Buffs.Clear();
            player.Feed(BuffKind.Warmth, potency, now + 300, now);
            game.Services.Wards.Strain(player, "mine25", now).ShouldBe(expected[potency]);
        }
    }

    /// <summary>Islands and the dark floors are harsher than the first hazard floors.</summary>
    [Test]
    public void IslandsAndTheDarkAreHarsher()
    {
        float now = game.State.Minutes;
        IWards wards = game.Services.Wards;
        wards.Strain(player, "mine35", now).ShouldBe(1f);
        wards.Strain(player, "cinder", now).ShouldBe(1.5f);
        wards.Strain(player, "glacier", now).ShouldBe(1.5f);
        wards.Strain(player, "mine45", now).ShouldBe(2f);
        wards.Strain(player, "mine15", now).ShouldBe(0f);
        wards.Strain(player, "settlement", now).ShouldBe(0f);
    }

    /// <summary>Only the matching ring or effect counts against a hazard.</summary>
    [Test]
    public void OnlyTheMatchingWardCounts()
    {
        float now = game.State.Minutes;
        IWards wards = game.Services.Wards;
        player.Feed(BuffKind.Coolness, 3, now + 300, now);
        player.Feed(BuffKind.Sight, 3, now + 300, now);
        player.Ring = "frost_ring";
        wards.Strain(player, "mine25", now).ShouldBe(1f);
        wards.Strain(player, "mine35", now).ShouldBe(0f);
        wards.Strain(player, "mine45", now).ShouldBe(0f);

        player.Ring = "ember_ring";
        wards.Strain(player, "cinder", now).ShouldBe(0f);
        wards.Strain(player, "glacier", now).ShouldBe(0f);
    }

    /// <summary>Forty seconds in the heat cost 400 fullness bare and less with each strength of Warmth, and nothing with the third or the ring.</summary>
    [Test]
    public void TheDrainFollowsTheWard()
    {
        Spent(0, "").ShouldBe(400);
        Spent(1, "").ShouldBeInRange(200, 240);
        Spent(2, "").ShouldBe(80);
        Spent(3, "").ShouldBe(0);
        Spent(0, "ember_ring").ShouldBe(0);
    }

    /// <summary>A farmer with an empty stomach is worn down more slowly with a ward, and never below ten health.</summary>
    [Test]
    public void HealthWearsSlowerAndStopsAtTen()
    {
        int bare = Worn(0, 60);
        int first = Worn(1, 60);
        int second = Worn(2, 60);

        bare.ShouldBe(30);
        first.ShouldBeInRange(13, 17);
        second.ShouldBeInRange(6, 9);
        first.ShouldBeLessThan(bare);
        second.ShouldBeLessThan(first);
        Worn(3, 60).ShouldBe(0);

        Worn(0, 3000).ShouldBe(90);
        Worn(1, 3000).ShouldBe(90);
        Worn(2, 3000).ShouldBe(90);
    }

    /// <summary>A hazard with no hazard floor, and a settlement, drain nothing.</summary>
    [Test]
    public void PlacesWithoutHazardsDrainNothing()
    {
        foreach (string map in (string[])["mine15", "settlement", "mine5"])
        {
            player.Map = map;

            for (int second = 0; second < 40; second++)
            {
                game.Services.Exposure.Update(game.Context, [player], 1f);
            }
        }

        player.Fullness.ShouldBe(1000);
        player.Health.ShouldBe(player.MaxHealth);
    }

    /// <summary>A blow of an element hurts more by a third unless the ring or any strength of the effect is there, and the second and third strengths turn some of it aside.</summary>
    [Test]
    public void ElementalBlowsHurtLessWithWards()
    {
        float now = game.State.Minutes;
        IWards wards = game.Services.Wards;
        wards.Bane(player, "heat", now).ShouldBe(135);
        wards.Bane(player, "", now).ShouldBe(100);

        int[] expected = [135, 100, 85, 70];

        for (int potency = 1; potency <= 3; potency++)
        {
            player.Buffs.Clear();
            player.Feed(BuffKind.Warmth, potency, now + 300, now);
            wards.Bane(player, "heat", now).ShouldBe(expected[potency]);
            wards.Bane(player, "cold", now).ShouldBe(135);
        }

        player.Buffs.Clear();
        player.Ring = "ember_ring";
        wards.Bane(player, "heat", now).ShouldBe(100);
        wards.Bane(player, "cold", now).ShouldBe(135);
        player.Ring = "abyss_ring";
        wards.Bane(player, "dark", now).ShouldBe(100);
    }

    /// <summary>The place a blow falls in decides its element, else the foe's own, and the great beasts of fire, ice and the deep carry theirs.</summary>
    [Test]
    public void FoesCarryTheirElement()
    {
        IWards wards = game.Services.Wards;
        wards.ElementOf("mine25", "cold").ShouldBe("heat");
        wards.ElementOf("mine45", "").ShouldBe("dark");
        wards.ElementOf("settlement", "cold").ShouldBe("cold");
        wards.ElementOf("mine15", "").ShouldBe("");

        IReadOnlyDictionary<string, EnemyInfo> enemies = game.Services.Catalog.Enemies;
        enemies["hoarfang"].Element.ShouldBe("cold");
        enemies["rime_tyrant"].Element.ShouldBe("cold");
        enemies["rime_sentinel"].Element.ShouldBe("cold");
        enemies["caldera_drake"].Element.ShouldBe("heat");
        enemies["cinder_titan"].Element.ShouldBe("heat");
        enemies["ember_colossus"].Element.ShouldBe("heat");
        enemies["abyss_warden"].Element.ShouldBe("dark");
        enemies["skeleton"].Element.ShouldBeNull();
        enemies["wyrm"].Element.ShouldBeNull();
    }

    /// <summary>A touch on a hazard floor hurts a third more bare, as it would otherwise with a ward, and the ring.</summary>
    [Test]
    public void ATouchOnAHazardFloorFollowsTheWard()
    {
        Touched("mine25", p => { }).ShouldBe(18);
        Touched("mine25", p => p.Feed(BuffKind.Warmth, 1, p.Health + 9999, 0)).ShouldBe(14);
        Touched("mine25", p => p.Feed(BuffKind.Warmth, 2, p.Health + 9999, 0)).ShouldBe(11);
        Touched("mine25", p => p.Feed(BuffKind.Warmth, 3, p.Health + 9999, 0)).ShouldBe(9);
        Touched("mine25", p => p.Ring = "ember_ring").ShouldBe(14);
        Touched("mine25", p => p.Feed(BuffKind.Coolness, 3, p.Health + 9999, 0)).ShouldBe(18);
        Touched("mine15", p => { }).ShouldBe(14);
        Touched("mine15", p => p.Feed(BuffKind.Warmth, 3, p.Health + 9999, 0)).ShouldBe(14);
    }

    /// <summary>Guard works on every blow and stacks with a ward.</summary>
    [Test]
    public void GuardCombinesWithAWard()
    {
        int guarded = Touched("mine25", p => p.Feed(BuffKind.Guard, 3, 9999, 0));
        int both = Touched("mine25", p =>
        {
            p.Feed(BuffKind.Guard, 3, 9999, 0);
            p.Feed(BuffKind.Warmth, 3, 9999, 0);
        });

        guarded.ShouldBe(13);
        both.ShouldBe(7);
        Touched("mine15", p => p.Feed(BuffKind.Guard, 3, 9999, 0)).ShouldBe(10);
    }

    /// <summary>A ward changes nothing about how fast a farmer walks, so a joined player's prediction agrees.</summary>
    [Test]
    public void WardsLeaveSpeedAlone()
    {
        float now = game.State.Minutes;
        float before = player.Speed(now);
        player.Feed(BuffKind.Warmth, 3, now + 300, now);
        player.Feed(BuffKind.Coolness, 3, now + 300, now);
        player.Feed(BuffKind.Sight, 3, now + 300, now);
        player.Speed(now).ShouldBe(before);
    }

    // The fullness lost over forty seconds on a heat floor, with Warmth of a strength (0 for none) and perhaps a ring.
    private int Spent(int potency, string ring)
    {
        TestGame fresh = new();
        PlayerState farmer = fresh.Player;
        float now = fresh.State.Minutes;
        farmer.Map = "mine25";
        farmer.Ring = ring;

        if (potency > 0)
        {
            farmer.Feed(BuffKind.Warmth, potency, now + 9999, now);
        }

        for (int second = 0; second < 40; second++)
        {
            fresh.Services.Exposure.Update(fresh.Context, [farmer], 1f);
        }

        return 1000 - farmer.Fullness;
    }

    // The health lost over some seconds on a heat floor with an empty stomach, with Warmth of a strength (0 for none).
    private int Worn(int potency, int seconds)
    {
        TestGame fresh = new();
        PlayerState farmer = fresh.Player;
        float now = fresh.State.Minutes;
        farmer.Map = "mine25";
        farmer.Fullness = 0;
        farmer.Health = 100;

        if (potency > 0)
        {
            farmer.Feed(BuffKind.Warmth, potency, now + 99999, now);
        }

        for (int second = 0; second < seconds; second++)
        {
            fresh.Services.Exposure.Update(fresh.Context, [farmer], 1f);
            farmer.Health.ShouldBeGreaterThanOrEqualTo(10);
        }

        return 100 - farmer.Health;
    }

    // The health a skeleton's touch takes on a floor from a farmer dressed by the given action.
    private int Touched(string map, Action<PlayerState> dress)
    {
        TestGame fresh = new();
        PlayerState farmer = fresh.Player;
        fresh.Services.Actions.Travel(fresh.Context, farmer, map, null);
        fresh.State.Enemies.RemoveAll(enemy => enemy.Map == map);
        dress(farmer);
        farmer.Health = farmer.MaxHealth;
        farmer.Invulnerable = 0;
        fresh.Services.Combat.Spawn(fresh.Context, "skeleton", fresh.State.Maps[map], new Cell((int)farmer.X, (int)farmer.Y));
        EnemyState foe = fresh.State.Enemies[^1];
        (foe.X, foe.Y, foe.Fierce) = (farmer.X, farmer.Y, 0);
        fresh.Services.Combat.Update(fresh.Context, 0.05f);
        return farmer.MaxHealth - farmer.Health;
    }
}
