namespace Markwardt.TownSim;

/// <summary>Tests of the gestures and swings the host reports so that characters can be drawn doing them.</summary>
internal sealed class ActTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;
    private Cell plot;

    /// <summary>Starts a game with a farmer by an empty plot.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        plot = TestAt.Of("settlement", 20, 20);
        game.Clear(game.Farm, plot);
        game.Stand(player, new Cell(plot.X - 1, plot.Y));
    }

    /// <summary>Eating makes the farmer eat for a moment, and it ends by itself.</summary>
    [Test]
    public void EatingIsAnActThatEnds()
    {
        string food = game.Services.Catalog.Items.Values.First(item => item.IsEdible && item.Fill > 0 && item.Buff == BuffKind.None && item.Kind == ItemKind.Food).Id;
        player.Fullness = 10;
        game.Hold(player, food);

        game.Send(player, CommandKind.Use, plot);

        player.Act.ShouldBe(PlayerAct.Eating);
        player.ActSeconds.ShouldBe(2.05f, 0.01f);
        player.Activity.ShouldBe(PlayerActivity.Idle);

        game.Run(2.2f);

        player.Act.ShouldBe(PlayerAct.None);
    }

    /// <summary>Picking a ripe crop is a crouch that does not hold the farmer still.</summary>
    [Test]
    public void HarvestingIsAnActThatDoesNotBlock()
    {
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState { Crop = "parsnip", Days = 10 };

        game.Send(player, CommandKind.Interact, plot);

        player.Act.ShouldBe(PlayerAct.Gathering);
        player.ActItem.ShouldBe("parsnip");
        player.Activity.ShouldBe(PlayerActivity.Idle);
        float before = player.X;
        game.Walk(player, -1, 0);
        game.Run(0.3f);
        player.X.ShouldBeLessThan(before);
    }

    /// <summary>Planting is a use.</summary>
    [Test]
    public void PlantingIsAUse()
    {
        game.Farm.Soil[game.Farm.Index(plot)] = new SoilState();
        game.Hold(player, "parsnip_seeds", 5);

        game.Send(player, CommandKind.Use, plot);

        player.Act.ShouldBe(PlayerAct.Using);
    }

    /// <summary>A song is played for as long as it lasts.</summary>
    [Test]
    public void PlayingASongIsAnActForItsLength()
    {
        game.World.Songs.Add("strider");

        game.Send(player, CommandKind.PlaySong, text: "strider");

        player.Act.ShouldBe(PlayerAct.Playing);
        player.ActSeconds.ShouldBeGreaterThan(1.0f);
    }

    /// <summary>Handing over a gift is an act.</summary>
    [Test]
    public void GivingAGiftIsAnAct()
    {
        Cell rowan = game.Meet(player, "rowan");
        player.Conversation = null;
        game.Hold(player, "pumpkin_pie");

        game.Send(player, CommandKind.Interact, rowan);

        player.Act.ShouldBe(PlayerAct.Gifting);
    }

    /// <summary>Each swing is counted, which is how the two strokes of a sword are told apart.</summary>
    [Test]
    public void SwingsAreCounted()
    {
        game.Hold(player, "hoe");
        player.Swings.ShouldBe(0);

        game.Use(player, plot);
        game.Use(player, plot);

        player.Swings.ShouldBe(2);
    }

    /// <summary>A whole player sent to another carries what is being drawn, which alone is no cause to send them.</summary>
    [Test]
    public void ActsTravelWithThePlayerButDoNotResendThem()
    {
        string before = game.Services.Json.Fingerprint(player);
        player.Do(PlayerAct.Eating, 1);
        player.Swings = 3;

        PlayerState read = game.Services.Json.Read<PlayerState>(game.Services.Json.Write(player));

        read.Act.ShouldBe(PlayerAct.Eating);
        read.Swings.ShouldBe(3);
        game.Services.Json.Fingerprint(player).ShouldBe(before);
    }

    /// <summary>A loaded game starts nobody half way through a gesture.</summary>
    [Test]
    public void LoadingDropsAGesture()
    {
        player.Do(PlayerAct.Eating, 1);

        game.Services.Simulations.Create(game.State);

        player.Act.ShouldBe(PlayerAct.None);
        player.ActSeconds.ShouldBe(0);
    }

    /// <summary>A bow shot counts as a swing, so that the bow animation restarts every time.</summary>
    [Test]
    public void ShootingCountsASwing()
    {
        game.Hold(player, "bow");
        player.Inventory[0] = new ItemStack { Item = "arrow", Count = 5 };

        game.Send(player, CommandKind.Use, new Cell(plot.X + 3, plot.Y));

        player.Swings.ShouldBe(1);
        player.Activity.ShouldBe(PlayerActivity.Swinging);
    }
}
