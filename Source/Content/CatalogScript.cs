namespace Markwardt.TownSim;

/// <summary>The words the scenes are written in.</summary>
internal sealed partial class Catalog
{
    /// <summary>Builds every scene, one villager's after another's.</summary>
    /// <returns>All of them.</returns>
    private List<PlayInfo> AllPlays()
        =>
        [
            .. RowanPlays(), .. MarigoldPlays(), .. BramPlays(), .. PellPlays(), .. HazelPlays(), .. ElowenPlays(), .. FinnPlays(), .. JuniperPlays(), .. OrrinPlays(), .. CassiusPlays(),
            .. AskPlays(), .. TamsinPlays(), .. IonePlays(), .. LarkPlays(), .. OdilePlays(), .. SablePlays(), .. SamiraPlays(), .. TeaselPlays(), .. WrenPlays(), .. YarrowPlays(), .. HalvardPlays(), .. IslanderPlays(), .. AnselPlays(), .. LindenPlays(), .. DacePlays(), .. RuePlays(), .. TownsfolkPlays(), .. GoodsPlays(),
        ];

    private BeatInfo Say(string who, string text)
        => new() { Kind = BeatKind.Say, Who = who, Text = text };

    private BeatInfo Emote(string who, string emote)
        => new() { Kind = BeatKind.Emote, Who = who, Text = emote };

    private BeatInfo Walk(string who, float x, float y)
        => new() { Kind = BeatKind.Walk, Who = who, X = x, Y = y };

    private BeatInfo Face(string who, string toward)
        => new() { Kind = BeatKind.Face, Who = who, Text = toward };

    private BeatInfo Pause(float seconds)
        => new() { Kind = BeatKind.Pause, Seconds = seconds };

    private BeatInfo Spark(string who, string effect)
        => new() { Kind = BeatKind.Spark, Who = who, Text = effect };

    private BeatInfo Teach()
        => new() { Kind = BeatKind.Teach };

    private BeatInfo Result()
        => new() { Kind = BeatKind.Result };

    private BeatInfo Ask(params ChoiceInfo[] options)
        => new() { Kind = BeatKind.Ask, Options = options };

    private ChoiceInfo Answer(string emote, bool warm, params BeatInfo[] then)
        => new() { Emote = emote, Warm = warm, Then = then };

    private PlayInfo Play(string id, string villager, params BeatInfo[] beats)
        => new() { Id = id, Villager = villager, Beats = beats };
}
