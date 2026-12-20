namespace Markwardt.TownSim;

/// <summary>Long-term goals that are met with something to keep and a little money: the neighbors' stories, the deep floors' words, the wards and the year's four seasons.</summary>
internal sealed partial class Catalog
{
    private AchievementInfo Honored(string id, string name, string description, string total, int goal, string gift)
        => new() { Id = id, Name = name, Description = description, Total = total, Goal = goal, Reward = 100, Gift = gift };

    private List<AchievementInfo> StoryGoals()
        =>
        [
            Honored("neighbors_story", "A Neighbor's Story", "Hear one neighbor's story to its end", "arcs_told", 1, "flat_cap"),
            Honored("six_stories", "Half a Dozen Hearths", "Hear six neighbors' stories to their ends", "arcs_told", 6, "boater"),
            Honored("twelve_stories", "A Dozen Doors", "Hear twelve neighbors' stories to their ends", "arcs_told", 12, "bowler_hat"),
            Honored("twenty_four_stories", "Two Dozen Stories", "Hear twenty-four neighbors' stories to their ends", "arcs_told", 24, "sun_hat"),
            Honored("hearth_valley", "Hearth of the Valley", "Hear every neighbor's story to its end", "arcs_told", Villagers.Count, "grandfather_clock"),
            Honored("every_chapter", "Every Chapter", "See every chapter of every story", "arc_scenes", Villagers.Count * 3, "garden_swing"),
            Honored("lore_ten", "Page Collector", "Find ten pages of the valley's lore", "lore", 10, "bookshelf"),
            Honored("lore_all", "The Whole Chronicle", "Find every page of the valley's lore", "lore", Chronicle.Count, "piano"),
            Honored("steles_six", "Reader of Stone", "Read six carvings in the deep floors", "steles", 6, "sundial"),
            Honored("steles_all", "Every Word in Stone", "Read every carving in the deep floors", "steles", Inscriptions.Count, "globe"),
        ];

    private List<AchievementInfo> DeepGoals()
        =>
        [
            Honored("lantern_rests", "Rested by Lanterns", "Rest by ten lanterns in the deep floors", "alcoves", 10, "stone_lantern"),
            Honored("shrine_blessed", "Blessed Thrice", "Be blessed by three shrines in the deep floors", "shrine_boons", 3, "gnome"),
            Honored("lair_breaker", "Lair Breaker", "Fell the lesser master of each dungeon", "mini_kinds", MiniBosses.Count, "fez"),
            Honored("lesser_masters", "Lesser Masters", "Fell ten lesser masters of the dungeons", "mini_bosses", 10, "cowboy_hat"),
            Honored("walker_first", "Ward Walker I", "Walk heat, cold and dark under a first-strength ward", "walker_1", 3, "bucket_hat"),
            Honored("walker_second", "Ward Walker II", "Walk heat, cold and dark under a second-strength ward", "walker_2", 3, "pith_helmet"),
            Honored("walker_third", "Ward Walker III", "Walk heat, cold and dark under a third-strength ward", "walker_3", 3, "lantern_hat"),
        ];

    private List<AchievementInfo> AlmanacGoals()
        =>
        [
            Honored("almanac_harvest", "Almanac: Harvest", "Harvest ten crops in each of the four seasons", "almanac_harvest", 4, "flower_basket"),
            Honored("almanac_fish", "Almanac: Catch", "Catch ten fish in each of the four seasons", "almanac_fish", 4, "bird_bath"),
            Honored("almanac_forage", "Almanac: Forage", "Gather ten wild things in each of the four seasons", "almanac_forage", 4, "hammock"),
            Honored("almanac_slain", "Almanac: Hunt", "Fell ten beasts in each of the four seasons", "almanac_slain", 4, "string_lights"),
            Honored("almanac_sold", "Almanac: Market", "Sell ten goods in each of the four seasons", "almanac_sold", 4, "brass_lamp"),
            Honored("almanac_year", "The Almanac", "Finish all five pages of the Almanac", "almanac", 5, "aquarium"),
        ];
}
