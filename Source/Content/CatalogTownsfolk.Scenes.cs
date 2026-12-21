namespace Markwardt.TownSim;

/// <summary>The shapes the new neighbors' scenes share, so each is written as its words only.</summary>
internal sealed partial class Catalog
{
    private PlayInfo TownIntro(string who, params string[] lines)
        => Play($"{who}_intro", who, [Say(who, lines[0]), Emote(who, "wave"), .. lines[1..^1].Select(line => Say(who, line)), Teach(), Say(who, lines[^1])]);

    private PlayInfo TownBond(string who, int level, string[] lines, string warm, string warmReply, string other, string otherReply, string closing)
        => Play($"{who}_bond{level}", who, [Say(who, lines[0]), Emote(who, "lookout"), .. lines[1..].Select(line => Say(who, line)), Ask(Answer(warm, true, Say(who, warmReply), Spark(who, "heart")), Answer(other, false, Say(who, otherReply))), Say(who, closing)]);

    private PlayInfo TownHome(string id, string who, params string[] lines)
        => Play(id, who, [Say(who, lines[0]), Emote(who, "heart"), .. lines[1..].Select(line => Say(who, line))]);

    private PlayInfo TownAsk(string who, int level, string line)
        => Play($"{who}_ask{level}", who, Say(who, line));

    private TaskInfo[] TownTasks(string who, (string Item, int Count)[] cottage, (string Item, int Count)[] house, (string Item, int Count)[] villa)
        =>
        [
            new() { Id = $"{who}_cottage", Villager = who, Title = "Fixings for a cottage", Needs = Cost(cottage), Raises = 1 },
            new() { Id = $"{who}_house", Villager = who, Title = "Fixings for a house", Needs = Cost(house), Raises = 2, Home = 1 },
            new() { Id = $"{who}_villa", Villager = who, Title = "Fixings for a villa", Needs = Cost(villa), Raises = 3, Home = 2 },
        ];
}
