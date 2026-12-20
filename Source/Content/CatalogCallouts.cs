namespace Markwardt.TownSim;

/// <summary>What villagers call out to a player who comes near while there is something to talk about.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Callouts { get; } = new Dictionary<string, IReadOnlyList<string>>
    {
        ["task"] = ["It is done! Come and see.", "Good news, over here!", "Everything is ready. Have a look!"],
        ["errand"] = ["You have all of it! Over here.", "Is that what I asked for? Come closer!", "Oh, you brought it. Come, come."],
        ["personal"] = ["You have what I asked for! Come here.", "I think you have it. Come and show me.", "Is that for me? Come over."],
        ["request"] = ["Is that a dish for me? Over here!", "That smells like what I was after!", "Is that what I think it is?"],
        ["story"] = ["A moment? I would like to tell you something.", "Do you have a minute for me?", "There is something I have wanted to say."],
        ["keepsake"] = ["You found it! My thing, you found it!", "Is that what I lost? Bring it here!", "Over here, please, I think you have it!"],
        ["present"] = ["I have something put by for you!", "Wait, I have something for you.", "Come by, I have a little something."],
        ["birthday"] = ["It is my birthday today!", "Today is my birthday, you know.", "Another year older, and glad you are here."],
        ["post"] = ["There is post for you!", "A letter for you, come and get it!", "Post for you, over here!"],
    };
}
