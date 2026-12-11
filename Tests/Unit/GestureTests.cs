namespace Markwardt.TownSim;

/// <summary>Tests of the gestures farmers show each other.</summary>
internal sealed class GestureTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A gesture goes out to everyone, then waits a second before the next.</summary>
    [Test]
    public void AGestureIsSeenByAllAndWaitsASecond()
    {
        Wave(2);

        SimEvent seen = Gestures().ShouldHaveSingleItem();
        seen.Text.ShouldBe(player.Id);
        seen.Value.ShouldBe(2);
        seen.Player.ShouldBeNullOrEmpty();

        game.Run(0.5f);
        Wave(1);
        Gestures().Count.ShouldBe(1);

        game.Run(0.6f);
        Wave(1);
        Gestures().Count.ShouldBe(2);
    }

    /// <summary>Only the four gestures there are can be made.</summary>
    [Test]
    public void UnknownGesturesAreIgnored()
    {
        Wave(-1);
        Wave(4);

        Gestures().ShouldBeEmpty();
        player.Hushed.ShouldBe(0);
    }

    /// <summary>Someone knocked down can still call for help.</summary>
    [Test]
    public void TheDownedCanStillGesture()
    {
        player.Activity = PlayerActivity.Downed;
        player.ActivitySeconds = 30;

        Wave(3);

        Gestures().ShouldHaveSingleItem().Value.ShouldBe(3);
    }

    private void Wave(int number)
        => game.Send(player, CommandKind.Emote, number: number);

    private List<SimEvent> Gestures()
        => [.. game.Context.Events.Where(happened => happened.Kind == SimEventKind.Emote)];
}
