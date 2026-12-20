namespace Markwardt.TownSim;

/// <summary>Birds and insects that are only about at one hour of the day: the dawn singers, the noon visitors, the dusk fliers and what comes out once night has settled.</summary>
internal sealed partial class Catalog
{
    private List<BirdInfo> HourBirds()
    {
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        return
        [
            new() { Id = "song_thrush", Name = "Song Thrush", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["settlement", "forest"], Diet = ["bread", "snail"], Hint = "It sings the sun up from the highest twig, and comes down for a crumb once the song is done.", Phases = [DayPhase.Morning], From = 360, To = 480, Weight = 10 },
            new() { Id = "noon_dove", Name = "Noon Dove", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "river"], Diet = ["bread", "blueberry"], Hint = "It coos through the noon heat from the shadiest bough, and will come down for something sweet.", Phases = [DayPhase.Morning, DayPhase.Afternoon], From = 660, To = 840, Weight = 8 },
            new() { Id = "dusk_robin", Name = "Dusk Robin", Seasons = all, Maps = ["settlement", "forest"], Diet = ["bread", "honey"], Hint = "Only when the lamps are being lit, to sing one tune at a window and be gone.", Phases = [DayPhase.Evening], From = 1080, To = 1200, Weight = 8 },
            new() { Id = "tawny_owl", Name = "Tawny Owl", Seasons = all, Maps = ["forest", "ruins"], Diet = ["egg", "cricket"], Hint = "Not until the night is properly down, and then it wants something from the henhouse or the grass.", Phases = [DayPhase.Evening], From = 1260, To = 1560, Weight = 5 },
            new() { Id = "night_heron", Name = "Night Heron", Seasons = [Season.Summer, Season.Fall], Maps = ["river", "marsh", "coast"], Diet = ["perch", "crayfish"], Hint = "A grey shape at the edge of dark water, and only when the last light has gone.", Phases = [DayPhase.Evening], From = 1230, To = 1560, Weight = 4 },
        ];
    }

    private List<(string Id, string Name, int Price)> HourInsects()
        =>
        [
            ("dew_beetle", "Dew Beetle", 45),
            ("hover_fly", "Hover Fly", 40),
            ("dusk_hawkmoth", "Dusk Hawkmoth", 90),
            ("moon_moth", "Moon Moth", 120),
        ];

    private List<CritterInfo> HourCritters()
        =>
        [
            new() { Id = "dew_beetle", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["settlement", "forest", "river"], Phases = [DayPhase.Morning], From = 390, To = 540, Weight = 12, Crawls = true },
            new() { Id = "hover_fly", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "river", "forest"], Phases = [DayPhase.Morning, DayPhase.Afternoon], From = 660, To = 840, Weight = 10 },
            new() { Id = "dusk_hawkmoth", Seasons = [Season.Summer, Season.Fall], Maps = ["settlement", "forest", "marsh"], Phases = [DayPhase.Evening], From = 1110, To = 1260, Weight = 8 },
            new() { Id = "moon_moth", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["forest", "ruins", "marsh", "settlement"], Phases = [DayPhase.Evening], From = 1260, To = 1560, Weight = 5 },
        ];
}
