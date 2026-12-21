namespace Markwardt.TownSim;

/// <summary>The other ways past the obstacles: a key, a crossing built by hand, a grade of tool, a favor done for a neighbor, or a friend good at the work.</summary>
internal sealed partial class Catalog
{
    private List<ItemInfo> ObstacleItems()
        =>
        [
            Thing("gate_key", "Gate Key", ItemKind.Special, 0),
        ];

    private IReadOnlyList<ObstacleWay> ObstacleWays(string obstacle)
        => obstacle switch
        {
            "bridge" => [Bridge("rope", 20, "strung a rope bridge across the river"), Friend(CompanionKnack.Timber, "laid felled timber across the river with a friend")],
            "rockslide" => [Digger(2, "dug the rockslide out by hand"), Friend(CompanionKnack.Stone, "cleared the rockslide with a friend")],
            "log" => [Tool("axe", 2, "cut through the fallen log"), Friend(CompanionKnack.Timber, "sawed the fallen log through with a friend")],
            "causeway" => [Bridge("plank", 40, "laid planks over the washed-out causeway"), Owed("hazel_barn", "crossed the causeway on a neighbor's word")],
            "rockfall" => [Digger(3, "broke the rockfall apart"), Friend(CompanionKnack.Stone, "cleared the rockfall with a friend"), Open("gate_key", "opened a sealed pass")],
            "boardwalk" => [Bridge("plank", 30, "relaid the boardwalk"), Friend(CompanionKnack.Water, "waded the marsh with a friend who knows it")],
            "dunegate" => [Open("gate_key", "unlocked the caravan gate"), Owed("marigold_herbs", "was led over the buried road")],
            "skiff" => [Friend(CompanionKnack.Angler, "patched the sailboat with a friend")],
            "craterpath" => [Digger(3, "cleared the crater path"), Open("gate_key", "unlocked the crater gate")],
            "seastair" => [Bridge("rope", 16, "hung a rope ladder down the sea stair"), Friend(CompanionKnack.Stone, "rebuilt the sea stair with a friend")],
            "hollowfall" => [Digger(2, "dug through the steaming rockfall"), Friend(CompanionKnack.Water, "cooled and cleared the rockfall with a friend")],
            "vaultdoor" => [Open("gate_key", "unlocked the brass hatch"), Friend(CompanionKnack.Tinker, "freed the brass hatch with a friend")],
            "icefall" => [Digger(3, "cut steps up the icefall"), Friend(CompanionKnack.Guard, "climbed the icefall behind a friend")],
            "barrowdoor" => [Open("gate_key", "unlocked the barrow door"), Owed("juniper_songs", "sang the barrow door open")],
            "shaft20" => [Digger(3, "cleared the collapsed shaft"), Friend(CompanionKnack.Stone, "shored up the shaft with a friend")],
            "shaft30" => [Open("gate_key", "opened the pressure hatch"), Friend(CompanionKnack.Tinker, "bled the pressure hatch with a friend")],
            "shaft40" => [Open("gate_key", "opened the abyssal door"), Digger(4, "broke the abyssal door")],
            "bramble" => [Tool("sword", 2, "cut the thorn ward down"), Friend(CompanionKnack.Forage, "was shown the way through the thorns")],
            _ => [],
        };

    private ObstacleWay Open(string key, string text)
        => new() { Kind = WayKind.Key, Text = text, Materials = Cost((key, 1)) };

    private ObstacleWay Bridge(string item, int count, string text)
        => new() { Kind = WayKind.Bridge, Text = text, Materials = Cost((item, count)) };

    private ObstacleWay Tool(string tool, int tier, string text)
        => new() { Kind = WayKind.Tool, Text = text, Tool = tool, Tier = tier };

    private ObstacleWay Digger(int tier, string text)
        => Tool("pickaxe", tier, text);

    private ObstacleWay Owed(string favor, string text)
        => new() { Kind = WayKind.Favor, Text = text, Task = favor };

    private ObstacleWay Friend(CompanionKnack knack, string text)
        => new() { Kind = WayKind.Companion, Text = text, Knack = knack };
}
