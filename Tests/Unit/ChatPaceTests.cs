namespace Markwardt.TownSim;

/// <summary>Tests that nobody can flood the others with talk.</summary>
internal sealed class ChatPaceTests(Node testScene) : TestClass(testScene)
{
    /// <summary>A flood is cut off after a few messages, its sender told once, and they are heard again a little later.</summary>
    [Test]
    public void AFloodIsHeldBack()
    {
        TestGame game = new(3, "Ada", "Bo");
        PlayerState player = game.Player;

        for (int message = 0; message < 50; message++)
        {
            game.Send(player, CommandKind.Chat, text: "again");
        }

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Chat).ShouldBe(5);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Refused && happened.Player == player.Id && happened.Text == "You are talking too fast.").ShouldBe(1);
        game.Context.Events.Count(happened => happened.Kind == SimEventKind.ChatHeld && happened.Player == player.Id && happened.Text == "again").ShouldBe(45);
        game.Run(1.1f);
        game.Context.Events.Clear();
        game.Send(player, CommandKind.Chat, text: "sorry");
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Chat);
    }

    /// <summary>Half an emoji from another machine is dropped, so that no later step can fail on text that is not valid.</summary>
    [Test]
    public void BrokenTextIsDropped()
    {
        TestGame game = new(3, "Ada", "Bo");

        game.Send(game.Player, CommandKind.Chat, text: "hi \ud83d there \ude00 \ud83d\ude00");

        SimEvent chat = game.Context.Events.Single(happened => happened.Kind == SimEventKind.Chat);
        chat.Text.ShouldEndWith("hi  there  \ud83d\ude00");
        Should.NotThrow(() => JsonSerializer.Serialize(chat.Text));
    }

    /// <summary>A quick typist, a line every second and a half, is never held back.</summary>
    [Test]
    public void AQuickTypistIsHeard()
    {
        TestGame game = new(3, "Ada");

        for (int message = 0; message < 40; message++)
        {
            game.Send(game.Player, CommandKind.Chat, text: "and another thing");
            game.Run(1.5f);
        }

        game.Context.Events.Count(happened => happened.Kind == SimEventKind.Chat).ShouldBe(40);
    }
}
