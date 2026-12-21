namespace Markwardt.TownSim;

/// <summary>When the shops keep open, what they sell only at certain hours, and who turns up at certain places at certain hours.</summary>
internal sealed partial class Catalog
{
    private ShopHoursInfo Keeps(string villager, string phases, string posts, string roads = "")
        => new() { Villager = villager, Phases = Phases(phases), Posts = Words(posts), Roads = Words(roads) };

    private AppearanceInfo Turns(string id, string villager, string place, int from, int to, string doing, string needs = "", string seasons = "", string weathers = "", string weekdays = "")
        => new()
        {
            Id = id,
            Villager = villager,
            Place = place,
            Doing = doing,
            From = from,
            To = to,
            Needs = Words(needs),
            Seasons = [.. Words(seasons).Select(name => Enum.Parse<Season>(name, true))],
            Weathers = [.. Words(weathers).Select(name => Enum.Parse<Weather>(name, true))],
            Weekdays = [.. Words(weekdays).Select(int.Parse)],
        };

    private List<ShopHoursInfo> FolkHours()
        =>
        [
            Keeps("rowan", "ma", "work plaza", "forest_edge"),
            Keeps("marigold", "ma", "work farm market", "well"),
            Keeps("bram", "ma", "work", "mine_entrance"),
            Keeps("sable", "ma", "plaza ruins_gate forest_edge", "board"),
            Keeps("finn", "ma", "pond river_path"),
            Keeps("elowen", "ma", "work forest_edge", "well"),
            Keeps("juniper", "mae", "work market tavern"),
            Keeps("cassius", "ma", "work", "ruins_gate plaza"),
            Keeps("hazel", "ma", "ranch market"),
            Keeps("tamsin", "ma", "work market", "well plaza"),
            Keeps("wren", "ma", "ranch farm", "forest_edge"),
            Keeps("orrin", "ma", "mine_entrance work", "plaza"),
            Keeps("samira", "mae", "market work", "river_path plaza"),
            Keeps("ione", "ae", "work", "well mine_entrance"),
            Keeps("lark", "ae", "market tavern", "plaza"),
            Keeps("odile", "ma", "work", "river_path forest_edge"),
            Keeps("teasel", "ma", "work market", "plaza"),
            Keeps("halvard", "mae", "work", "pond plaza river_path"),
            Keeps("yarrow", "ma", "work", "plaza well pond"),
            Keeps("pell", "ma", "post", "plaza market"),
        ];

    private List<TimedWare> FolkWares()
        =>
        [
            new("juniper", "bread", 50, Phases("m")),
            new("juniper", "fish_stew", 140, Phases("a")),
            new("juniper", "berry_tart", 110, Phases("e")),
            new("juniper", "pumpkin_pie", 160, Phases("e")),
            new("hazel", "milk", 60, Phases("m")),
            new("hazel", "egg", 40, Phases("m")),
            new("marigold", "bouquet", 160, Phases("m")),
            new("elowen", "honey", 140, Phases("a")),
        ];

    private List<AppearanceInfo> FolkAppearances()
        =>
        [
            Turns("finn_first_light", "finn", "pond", 365, 450, "fishing at the pond in the first light"),
            Turns("hazel_dawn_milking", "hazel", "ranch", 360, 430, "milking at dawn on the ranch"),
            Turns("juniper_morning_loaves", "juniper", "work", 365, 470, "baking the morning loaves"),
            Turns("orrin_dawn_props", "orrin", "mine_entrance", 365, 440, "checking the mine props at dawn"),
            Turns("samira_dawn_road", "samira", "river_path", 375, 450, "watching the road for the first caravan"),
            Turns("marigold_dew", "marigold", "farm", 365, 440, "walking the beds in the morning dew", seasons: "spring summer"),
            Turns("teasel_early_stall", "teasel", "market", 400, 540, "setting out cloth at the market early", needs: "project:market"),
            Turns("wren_dusk_walk", "wren", "pond", 1120, 1200, "walking the dogs by the pond at dusk"),
            Turns("ansel_late_copying", "ansel", "ruins_gate", 1130, 1230, "copying inscriptions by lantern at the ruins gate", needs: "area:ruins villager:ansel"),
            Turns("cassius_late_study", "cassius", "tavern", 1140, 1260, "poring over notes by the tavern lamp", needs: "project:tavern"),
            Turns("ione_stargazing", "ione", "mine_entrance", 1170, 1290, "watching the stars from the mine path", weathers: "Sunny"),
            Turns("odile_late_experiment", "odile", "work", 1200, 1290, "tending a late experiment by lamplight"),
            Turns("tamsin_lamplight", "tamsin", "work", 1200, 1300, "tinkering by lamplight"),
            Turns("sable_night_round", "sable", "plaza", 1260, 1330, "walking the night round with a lantern"),
        ];
}
