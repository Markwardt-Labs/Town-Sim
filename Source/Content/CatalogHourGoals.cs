namespace Markwardt.TownSim;

/// <summary>The goals, honors and first steps that ask after the hours of the day and the lives of the neighbors: who was spoken to at dawn or dusk or after dark, who was found with company, what was seen when the clock came round to it.</summary>
internal sealed partial class Catalog
{
    private List<AchievementInfo> HourAchievements()
        =>
        [
            Goal("first_light", "Saw the First Light", "Talk with a neighbor at dawn", "talk_dawn", 1, 300),
            Goal("up_before_sun", "Up Before the Sun", "Talk with neighbors at dawn 20 times between you", "talk_dawn", 20, 900),
            Goal("dawn_regulars", "Dawn Regulars", "Greet 12 different neighbors at dawn", "dawn_kinds", 12, 1800),
            Goal("dawn_whole", "Everyone Up at Dawn", "Greet every neighbor at dawn", "dawn_kinds", Villagers.Count, 3500),
            Goal("midday_gossip", "Midday Gossip", "Talk with neighbors at midday 20 times between you", "talk_midday", 20, 700),
            Goal("golden_chats", "Golden Hour Chat", "Talk with neighbors in the late afternoon 20 times between you", "talk_lateafternoon", 20, 700),
            Goal("dusk_callers", "Dusk Callers", "Talk with neighbors at dusk 20 times between you", "talk_dusk", 20, 800),
            Goal("evening_with_each", "An Evening with Everyone", "Spend a dusk with every neighbor", "dusk_kinds", Villagers.Count, 3500),
            Goal("night_visitors", "Night Visitors", "Talk with neighbors after nine at night 20 times between you", "talk_night", 20, 900),
            Goal("midnight_oil", "Midnight Oil", "Talk with 12 different neighbors after nine at night", "night_kinds", 12, 1800),
            Goal("home_by_dark", "Home by Dark", "Go to bed before eight in the evening 5 times between you", "early_beds", 5, 600),
            Goal("one_more_hour", "One More Hour", "Go to bed after half past ten 10 times between you", "late_beds", 10, 900),
            Goal("joined_group", "Joined the Group", "Talk with a neighbor who is out with company", "talk_group", 1, 300),
            Goal("company_keeper", "Company Keeper", "Talk with neighbors who are out with company 30 times between you", "talk_group", 30, 1500),
            Goal("know_mornings", "Know Your Neighbors", "Find where 6 neighbors spend their mornings", "morning_kinds", 6, 1200),
            Goal("neighborly", "Neighborly", "Talk with 5 neighbors in a single day", "met_in_a_day", 5, 600),
            Goal("social_butterfly", "Social Butterfly", "Talk with 12 neighbors in a single day", "met_in_a_day", 12, 2000),
            Goal("overheard", "Overheard", "Overhear 20 exchanges between neighbors", "banter_heard", 20, 900),
            Goal("eavesdropper", "Eavesdropper", "Overhear 100 exchanges between neighbors", "banter_heard", 100, 2500),
            Goal("dawn_catches", "Dawn Catch", "Catch 5 fish at first light between you", "dawn_catch", 5, 600),
            Goal("night_catches", "Night Catch", "Catch 5 fish after nine at night between you", "night_catch", 5, 600),
            Goal("wished_on_star", "Wished on a Star", "Watch a shooting star cross the sky", "shooting_stars", 1, 500),
            Goal("lantern_walker", "Lantern Walker", "Be out for 3 lantern walks", "lantern_walks", 3, 800),
            Goal("last_one_up", "Last One Up", "Stay up for the midnight stragglers", "stragglers_seen", 1, 500),
            Goal("first_batch", "First Batch", "Be out when the first batch of bread comes out", "first_batches", 1, 400),
            Goal("into_the_mist", "Into the Mist", "Be out in the dawn mist 3 times", "dawn_mists", 3, 600),
            Goal("golden_hours", "Golden Hour", "Be out in the golden light 3 times", "golden_hours", 3, 600),
            Goal("lamplit", "Lamplit", "See the lamps lit at dusk 5 times", "lamplightings", 5, 700),
            Goal("night_market_goer", "Night Market", "Find the night market while it stands", "night_markets", 1, 600),
            Goal("owl_nights", "Hoot and Holler", "Be out in the forest on 3 owl nights", "owl_nights", 3, 700),
        ];

    private List<PerkInfo> HourPerks()
        =>
        [
            new() { Id = "firstlight", Skill = SkillKind.Fishing, Level = 10, Honor = "dawn_catches", Name = "First Light", Description = "Before eight in the morning fish bite twice as soon." },
            new() { Id = "eveningfriend", Skill = SkillKind.Cooking, Level = 10, Honor = "evening_with_each", Name = "Evening Friend", Description = "A first word at dusk or after dark warms a neighbor a fifth more." },
            new() { Id = "soundsleeper", Skill = SkillKind.Farming, Level = 10, Honor = "home_by_dark", Name = "Sound Sleeper", Description = "A night in bed before eight spares you the morning's hunger." },
        ];

    private List<MissionInfo> HourMissions()
        =>
        [
            new() { Title = "Find where three neighbors spend the morning", Counter = "morning_kinds", Target = 3 },
            new() { Title = "Talk with neighbors who are out together", Counter = "talk_group", Target = 1 },
            new() { Title = "Spend a dusk with a neighbor", Counter = "dusk_kinds", Target = 1 },
            new() { Title = "Stay up past half past ten", Counter = "late_beds", Target = 1 },
        ];
}
