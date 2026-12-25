namespace Markwardt.TownSim;

/// <summary>Tests of casting, bites and landing.</summary>
internal sealed class FishingTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell water = TestAt.Of("settlement", 38, 41);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player at the settlement's pond with a rod.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Farm.GroundAt(water).ShouldBe(Ground.Water);
        game.Clear(game.Farm, TestAt.Of("settlement", 34, 41), 2);
        game.Stand(player, TestAt.Of("settlement", 35, 41));
        game.Hold(player, "rod");
    }

    /// <summary>A cast waits for a bite, and landing the fish puts it in the pack.</summary>
    [Test]
    public void ACastFishCanBeLanded()
    {
        Cast();
        player.Activity.ShouldBe(PlayerActivity.Casting);
        player.Bobber.Y.ShouldBe(water.Y);

        SimEvent bite = Bite();
        player.Activity.ShouldBe(PlayerActivity.Reeling);
        bite.Player.ShouldBe(player.Id);
        bite.Value.ShouldBeGreaterThanOrEqualTo(5);

        game.Run(3);
        game.Send(player, CommandKind.FishDone, number: 1);

        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Inventory.CountOf(bite.Text).ShouldBe(1);
        game.World.Total("fish").ShouldBe(1);
    }

    /// <summary>A rod used with no water within a cast says so.</summary>
    [Test]
    public void ACastOnDryLandIsRefused()
    {
        game.Stand(player, TestAt.Of("settlement", 34, 41));
        player.Facing = Direction.Left;

        game.Use(player, TestAt.Of("settlement", 33, 41));

        player.Activity.ShouldNotBe(PlayerActivity.Casting);
        game.Messages.ShouldContain("No water there.");
    }

    /// <summary>A fish said to be landed sooner than any gauge could fill gets away, and a chest claimed too soon stays down.</summary>
    [Test]
    public void ALandingTooSoonToBeTrueIsRefused()
    {
        Cast();
        string fish = Hook();
        game.Run(0.5f);
        game.Send(player, CommandKind.FishDone, number: 1);

        player.Inventory.CountOf(fish).ShouldBe(0);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("It got away.");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Effect && happened.Text == "splash");

        Cast();
        fish = Hook();
        player.Snagged = true;
        game.Run(2);
        game.Send(player, CommandKind.FishDone, number: 2);

        player.Inventory.CountOf(fish).ShouldBe(1);
        game.World.Total("treasures").ShouldBe(0);

        // A slow line never costs a catch, and the same fish is not landed twice.
        Cast();
        fish = Hook();
        int held = player.Inventory.CountOf(fish);
        game.Run(30);
        game.Send(player, CommandKind.FishDone, number: 1);
        game.Send(player, CommandKind.FishDone, number: 1);

        player.Inventory.CountOf(fish).ShouldBe(held + 1);
    }

    /// <summary>A line in the water waits while the world holds still.</summary>
    [Test]
    public void TheLineWaitsWithTheWorld()
    {
        Cast();
        float wait = player.ActivitySeconds;
        player.InMenu = true;
        game.Run(10);

        player.Activity.ShouldBe(PlayerActivity.Casting);
        player.ActivitySeconds.ShouldBe(wait);

        player.InMenu = false;
        Hook();
        player.InMenu = true;
        game.Run(60);

        player.Activity.ShouldBe(PlayerActivity.Reeling);
    }

    /// <summary>Every catch is measured, and the longest of each kind is remembered with who landed it.</summary>
    [Test]
    public void TheLongestOfEachKindIsRemembered()
    {
        FishInfo carp = game.Services.Catalog.Fish.Single(fish => fish.Id == "carp");

        Land("carp");

        FishRecord first = game.World.Records["carp"];
        first.Angler.ShouldBe(player.Name);
        first.Length.ShouldBeInRange((int)(carp.Length * 0.69f), (int)(carp.Length * 1.31f));
        game.Messages.ShouldContain($"You caught: Carp, {first.Length} cm!");
        game.Messages.ShouldNotContain(message => message.Contains("record"));

        game.World.Records["carp"] = first with { Length = 1 };
        Land("carp");

        int longer = game.World.Records["carp"].Length;
        longer.ShouldBeGreaterThan(1);
        game.Messages.ShouldContain($"{player.Name} set a new valley record: carp, {longer} cm!");

        game.World.Records["carp"] = first with { Length = 1000, Angler = "Old Timer" };
        Land("carp");
        game.World.Records["carp"].Angler.ShouldBe("Old Timer");
    }

    private void Land(string fish)
    {
        player.Activity = PlayerActivity.Reeling;
        player.Hooked = fish;
        game.Send(player, CommandKind.FishDone, number: 1);
    }

    /// <summary>A lost fight, or one that goes on too long, loses the fish.</summary>
    [Test]
    public void AFishCanGetAway()
    {
        Cast();
        string fish = Bite().Text;
        game.Send(player, CommandKind.FishDone, number: 0);
        player.Inventory.CountOf(fish).ShouldBe(0);
        game.Messages.ShouldContain("It got away.");

        Cast();
        Bite();
        game.Context.Events.Clear();
        game.Run(121);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Messages.ShouldContain("It got away.");

        game.Send(player, CommandKind.FishDone, number: 1);
        game.World.Total("fish").ShouldBe(0);
    }

    /// <summary>Walking, changing tools or using again draws the line back in.</summary>
    [Test]
    public void TheLineIsDrawnIn()
    {
        Cast();
        game.Walk(player, 0, 1);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        game.Walk(player, 0, 0);

        Cast();
        game.Send(player, CommandKind.Select, number: 0);
        player.Activity.ShouldBe(PlayerActivity.Idle);

        game.Hold(player, "rod");
        Cast();
        Cast();
        player.Activity.ShouldBe(PlayerActivity.Idle);
    }

    /// <summary>Moving the rod out of the hand draws the line in, and in the middle of a fight it stays where it is.</summary>
    [Test]
    public void TheRodStaysInHandWhileALineIsOut()
    {
        Cast();
        game.Send(player, CommandKind.Swap, number: 20, other: 21);
        player.Activity.ShouldBe(PlayerActivity.Casting);

        game.Send(player, CommandKind.Swap, number: player.Selected, other: 20);
        player.Activity.ShouldBe(PlayerActivity.Idle);
        player.Held.ShouldBeNull();
        game.Send(player, CommandKind.Swap, number: 20, other: player.Selected);

        Cast();
        Bite();
        game.Send(player, CommandKind.Swap, number: player.Selected, other: 20);

        player.Activity.ShouldBe(PlayerActivity.Reeling);
        player.Held.ShouldBe("rod");
    }

    /// <summary>Bait is used up and halves the wait.</summary>
    [Test]
    public void BaitMakesFishBiteSooner()
    {
        player.Inventory.Add(game.Services.Catalog.Items["bait"], 1);
        TestGame without = new();
        without.Stand(without.Player, TestAt.Of("settlement", 35, 41));
        without.Hold(without.Player, "rod");
        without.Send(without.Player, CommandKind.Use, water);

        Cast();

        player.ActivitySeconds.ShouldBe(without.Player.ActivitySeconds / 2, 0.001f);
        player.Inventory.CountOf("bait").ShouldBe(1, "bait is only used up by a bite");
        game.Services.Fishing.Update(game.Context, player, 10);
        player.Inventory.CountOf("bait").ShouldBe(0);
    }

    /// <summary>A better rod and the fisher's advice make fish easier to fight.</summary>
    [Test]
    public void RodAndFisherEaseTheFight()
    {
        int Difficulty(string rod, bool finn)
        {
            TestGame other = new();
            other.Stand(other.Player, TestAt.Of("settlement", 35, 41));

            if (finn)
            {
                other.Arrive("finn");
            }

            other.Hold(other.Player, rod);
            other.Send(other.Player, CommandKind.Use, water);
            other.Run(6);
            return other.Context.Events.Single(happened => happened.Kind == SimEventKind.FishBite).Value;
        }

        int plain = Difficulty("rod", false);

        Difficulty("rod_1", false).ShouldBe(Math.Max(5, plain - 12));
        Difficulty("rod", true).ShouldBe(Math.Max(5, plain - 8));
    }

    /// <summary>Only water in front of the player takes a line.</summary>
    [Test]
    public void ThereIsNoFishingOnLand()
    {
        game.Stand(player, TestAt.Of("settlement", 14, 34));
        game.Send(player, CommandKind.Use, TestAt.Of("settlement", 15, 34));

        player.Activity.ShouldBe(PlayerActivity.Idle);
    }

    /// <summary>Every season and water has something to catch, and the legend is announced.</summary>
    [Test]
    public void TheMoonfinIsNews()
    {
        player.Activity = PlayerActivity.Reeling;
        player.Hooked = "legend_fish";

        game.Send(player, CommandKind.FishDone, number: 1);

        game.Messages.ShouldContain(message => message.Contains("Moonfin"));

        foreach (string map in (string[])["settlement", "river", "forest", "ruins", "mine"])
        {
            foreach (Season season in Enum.GetValues<Season>())
            {
                game.Services.Catalog.Fish.ShouldContain(fish => fish.Waters.Contains(map) && fish.Seasons.Contains(season) && fish.Id != "old_boot", $"{map} in {season}");
            }
        }
    }

    // Waits for the bite and no longer, so that the fight has only just begun.
    private string Hook()
    {
        for (int step = 0; step < 100 && player.Activity == PlayerActivity.Casting; step++)
        {
            game.Run(0.1f);
        }

        player.Activity.ShouldBe(PlayerActivity.Reeling);
        return player.Hooked!;
    }

    private void Cast()
        => game.Send(player, CommandKind.Use, water);

    private SimEvent Bite()
    {
        game.Context.Events.Clear();
        game.Run(6);
        return game.Context.Events.Single(happened => happened.Kind == SimEventKind.FishBite);
    }
}
