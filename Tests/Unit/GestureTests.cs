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
        Wave(2);
        Gestures().Count.ShouldBe(1);

        game.Run(0.6f);
        Wave(2);
        Gestures().Count.ShouldBe(2);
    }

    /// <summary>A different gesture cuts the one being made short, once a moment has passed, though the same one still has to wait.</summary>
    [Test]
    public void ADifferentGestureReplacesTheCurrentOne()
    {
        Wave(0);
        player.Waving.ShouldBeGreaterThan(0);

        game.Run(0.3f);
        Wave(1);

        Gestures().Select(seen => seen.Value).ShouldBe([0, 1]);
        player.Waving.ShouldBe(0);
    }

    /// <summary>Only the six gestures there are can be made.</summary>
    [Test]
    public void UnknownGesturesAreIgnored()
    {
        Wave(-1);
        Wave(6);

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
