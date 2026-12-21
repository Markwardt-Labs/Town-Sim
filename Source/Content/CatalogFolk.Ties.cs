namespace Markwardt.TownSim;

/// <summary>What the villagers are to one another when the settlement begins, and where close pairs seek one another out.</summary>
internal sealed partial class Catalog
{
    private List<TieInfo> FolkTies()
        =>
        [
            Tie("bram", "rowan", TieKind.Coworkers, 60),
            .. TownsfolkTies(),
            Tie("orrin", "rowan", TieKind.Friends, 45),
            Tie("rowan", "tamsin", TieKind.Friends, 35),
            Tie("bram", "orrin", TieKind.Coworkers, 55),
            Tie("bram", "sable", TieKind.Rivals, -30),
            Tie("isolde", "sable", TieKind.Rivals, -28),
            Tie("elowen", "marigold", TieKind.Friends, 55),
            Tie("hazel", "marigold", TieKind.Friends, 60),
            Tie("linden", "marigold", TieKind.Friends, 40),
            Tie("hazel", "wren", TieKind.Coworkers, 50),
            Tie("linden", "wren", TieKind.Friends, 35),
            Tie("juniper", "lark", TieKind.Friends, 55),
            Tie("juniper", "mags", TieKind.Coworkers, 40),
            Tie("lark", "teasel", TieKind.Friends, 45),
            Tie("rue", "teasel", TieKind.Friends, 40),
            Tie("cassius", "ione", TieKind.Sweethearts, 45),
            Tie("ansel", "cassius", TieKind.Rivals, -26),
            Tie("halvard", "ione", TieKind.Friends, 40),
            Tie("finn", "halvard", TieKind.Friends, 50),
            Tie("dace", "finn", TieKind.Rivals, -25),
            Tie("finn", "ivar", TieKind.Friends, 35),
            Tie("odile", "tamsin", TieKind.Friends, 40),
            Tie("pell", "tamsin", TieKind.Sweethearts, 35),
            Tie("pell", "samira", TieKind.Coworkers, 45),
            Tie("ottoline", "samira", TieKind.Rivals, -35),
            Tie("mags", "samira", TieKind.Friends, 30),
            Tie("brindle", "elowen", TieKind.Rivals, -27),
            Tie("elowen", "fenna", TieKind.Friends, 40),
            Tie("brindle", "fenna", TieKind.Friends, 35),
            Tie("elowen", "linden", TieKind.Mentor, 45),
            Tie("elowen", "odile", TieKind.Rivals, -30),
            Tie("cassius", "odile", TieKind.Friends, 30),
            Tie("hilde", "yarrow", TieKind.Friends, 45),
            Tie("tobias", "yarrow", TieKind.Coworkers, 35),
            Tie("fenna", "tobias", TieKind.Coworkers, 40),
            Tie("hilde", "tobias", TieKind.Friends, 30),
            Tie("pyra", "soot", TieKind.Friends, 35),
            Tie("pyra", "varga", TieKind.Coworkers, 55),
            Tie("rue", "varga", TieKind.Coworkers, 40),
            Tie("orrin", "soot", TieKind.Friends, 30),
            Tie("brisa", "ivar", TieKind.Sweethearts, 40),
            Tie("brisa", "ottoline", TieKind.Friends, 35),
            Tie("isolde", "mags", TieKind.Friends, 40),
            Tie("isolde", "lark", TieKind.Friends, 35),
            Tie("ansel", "sable", TieKind.Friends, 25),
            Tie("dace", "halvard", TieKind.Friends, 25),
            Tie("fenna", "ottoline", TieKind.Family, 50),
            Tie("brisa", "hilde", TieKind.Family, 45),
            Tie("marigold", "rowan", TieKind.Friends, 30),
            Tie("juniper", "orrin", TieKind.Friends, 25),
        ];

    private MeetingInfo Meeting(TieKind kind, DayPhase phase, int min, string place, string doing)
        => new(kind, phase, min, place, doing);

    private List<MeetingInfo> FolkMeetings()
        =>
        [
            Meeting(TieKind.Sweethearts, DayPhase.Evening, 20, "pond", "watching the water together after supper"),
            Meeting(TieKind.Sweethearts, DayPhase.Evening, 20, "plaza", "sitting close on a plaza bench"),
            Meeting(TieKind.Sweethearts, DayPhase.Evening, 25, "well", "sharing a quiet word at the well"),
            Meeting(TieKind.Sweethearts, DayPhase.Evening, 30, "tavern", "sharing a table by the tavern fire"),
            Meeting(TieKind.Engaged, DayPhase.Evening, 40, "plaza", "making plans for the wedding on the plaza"),
            Meeting(TieKind.Engaged, DayPhase.Evening, 40, "pond", "walking the pond bank hand in hand"),
            Meeting(TieKind.Friends, DayPhase.Evening, 55, "tavern", "sharing a pot of cider at the tavern"),
            Meeting(TieKind.Friends, DayPhase.Evening, 55, "plaza", "chatting on a plaza bench until the lamps come on"),
            Meeting(TieKind.Friends, DayPhase.Afternoon, 60, "market", "browsing the market together"),
            Meeting(TieKind.Friends, DayPhase.Afternoon, 60, "well", "catching up at the well"),
            Meeting(TieKind.Family, DayPhase.Evening, 30, "door", "sharing supper on the doorstep"),
            Meeting(TieKind.Family, DayPhase.Afternoon, 30, "well", "talking family news at the well"),
            Meeting(TieKind.Coworkers, DayPhase.Afternoon, 40, "plaza", "going over the day's work together"),
            Meeting(TieKind.Coworkers, DayPhase.Evening, 50, "tavern", "winding down together after work at the tavern"),
            Meeting(TieKind.Mentor, DayPhase.Morning, 30, "forest_edge", "running through a lesson at the forest edge"),
            Meeting(TieKind.Mentor, DayPhase.Afternoon, 30, "plaza", "talking over what was learned today"),
            Meeting(TieKind.Rivals, DayPhase.Afternoon, -100, "plaza", "each pretending the other is not there"),
            Meeting(TieKind.Rivals, DayPhase.Evening, -100, "tavern", "trading barbs over a drink"),
        ];
}
