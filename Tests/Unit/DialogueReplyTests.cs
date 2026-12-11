namespace Markwardt.TownSim;

/// <summary>Tests of what a villager's answer may hold.</summary>
internal sealed class DialogueReplyTests(Node testScene) : TestClass(testScene)
{
    /// <summary>An answer from a model that sends nulls is still spoken, with the missing parts empty.</summary>
    [Test]
    public void NullsInAnAnswerReadAsEmpty()
    {
        TestGame game = new();
        PlayerState player = game.Player;
        Cell cell = game.Meet(player, "rowan");
        game.Send(player, CommandKind.Interact, cell);
        TalkRequest request = game.Context.Talks.ShouldHaveSingleItem();

        game.Services.Social.Deliver(game.Context, request, game.Services.Json.Read<DialogueReply>("{\"Line\":\"Morning.\",\"Choices\":[\"Hello\",null],\"Mood\":null,\"Memory\":null}"));

        player.Conversation!.Line.ShouldBe("Morning.");
        player.Conversation.Choices.ShouldBe(["Hello"]);
        player.Conversation.Thinking.ShouldBeFalse();

        DialogueReply bare = game.Services.Json.Read<DialogueReply>("{\"Line\":null,\"Choices\":null}");
        bare.Line.ShouldBeEmpty();
        bare.Choices.ShouldBeEmpty();
    }
}
