namespace Markwardt.TownSim;

/// <summary>What the villagers are to one another, the hours they keep and the occasions that need a player in the right place at the right time.</summary>
internal sealed partial class Catalog
{
    private FolkCatalog BuildFolk()
        => new()
        {
            Ties = FolkTies(),
            Scenes = FolkScenes(),
            Gossip = FolkGossip(),
            Meetings = FolkMeetings(),
            Disputes = FolkDisputes(),
            Hours = FolkHours(),
            Wares = FolkWares(),
            Appearances = FolkAppearances(),
            Occasions = [.. FolkOccasions(), .. FestivalOccasions(), .. TownEventOccasions()],
            Places = FolkPlaces(),
            Kinds = FolkKinds(),
            Mentions = FolkMentions(),
        };

    private TieInfo Tie(string a, string b, TieKind kind, int strength)
        => string.CompareOrdinal(a, b) < 0 ? new() { A = a, B = b, Kind = kind, Strength = strength } : new() { A = b, B = a, Kind = kind, Strength = strength };

    private DayPhase[] Phases(string letters)
        => [.. letters.Select(letter => letter switch { 'm' => DayPhase.Morning, 'a' => DayPhase.Afternoon, _ => DayPhase.Evening })];

    private Dictionary<string, string> FolkPlaces()
        => new()
        {
            ["home"] = "home",
            ["work"] = "the workshop",
            ["plaza"] = "the plaza",
            ["pond"] = "the pond",
            ["farm"] = "the farm",
            ["tavern"] = "the tavern",
            ["well"] = "the well",
            ["market"] = "the market",
            ["board"] = "the message board",
            ["post"] = "the post office",
            ["ranch"] = "the ranch",
            ["door"] = "their doorstep",
            ["forest_edge"] = "the edge of the forest",
            ["mine_entrance"] = "the mine entrance",
            ["river_path"] = "the river path",
            ["ruins_gate"] = "the ruins gate",
            ["player_home"] = "your home",
        };

    private Dictionary<TieKind, string> FolkKinds()
        => new()
        {
            [TieKind.Friends] = "Friends with",
            [TieKind.Family] = "Family of",
            [TieKind.Coworkers] = "Works with",
            [TieKind.Mentor] = "Teaches",
            [TieKind.Sweethearts] = "Sweet on",
            [TieKind.Engaged] = "Engaged to",
            [TieKind.Rivals] = "Rivals with",
            [TieKind.Feuding] = "Not speaking to",
        };

    private Dictionary<TieKind, IReadOnlyList<string>> FolkMentions()
        => new()
        {
            [TieKind.Friends] = ["{name} and I go back a way. Good company.", "If you see {name}, tell them I said hello.", "{name} is the one I tell things to."],
            [TieKind.Family] = ["{name} is family. You do not pick them, and you would not trade them.", "My family, {name}: loud at supper and loyal in a storm."],
            [TieKind.Coworkers] = ["{name} and I work well together, mostly in silence.", "I could not manage the work without {name}, and I would rather not tell them so."],
            [TieKind.Mentor] = ["{name} is learning fast. Faster than I did, and I try not to mind.", "I learned most of what I know from {name}."],
            [TieKind.Sweethearts] = ["I might have been looking for {name}. Might.", "Do not tell anyone, but {name} makes the day shorter in the best way."],
            [TieKind.Engaged] = ["{name} and I are to be married. I keep saying it out loud to see if it is real.", "I am promised to {name}. Say it with me: promised."],
            [TieKind.Rivals] = ["{name} thinks they are better at it than I am. We shall see.", "Do not mention {name} unless you have a spare hour."],
            [TieKind.Feuding] = ["I will not speak of {name}. Not today.", "{name} and I are not on speaking terms."],
        };
}
