namespace Markwardt.TownSim;

/// <summary>Goals and honors for the newer parts of the valley: the great beasts, neighbors, songs, crops, dishes and gatherings.</summary>
internal sealed partial class Catalog
{
    private List<AchievementInfo> DepthAchievements2()
        =>
        [
            Goal("boss_hoarfang", "Frostpeak Hush", "Fell Hoarfang of the frost peak", "slain_hoarfang", 1, 3000),
            Goal("boss_drake", "Cooled Caldera", "Fell the caldera drake", "slain_caldera_drake", 1, 4000),
            Goal("boss_leviathan", "Calm Waters", "Fell the leviathan of the open sea", "slain_leviathan", 1, 5000),
            Goal("bosses_all", "Nothing Left Under the Bed", "Fell all ten great beasts", "bosses", Bosses.Count, 8000),
            Goal("beasts_some", "Know Your Neighbors' Pests", "Fell 25 different kinds of monster", "beast_kinds", 25, 2000),
            Goal("beasts_many", "The Whole Bestiary", "Fell 45 different kinds of monster", "beast_kinds", 45, 5000),
            Goal("kindnesses", "Looked After", "Accept 30 small kindnesses from neighbors", "kindnesses", 30, 2000),
            Goal("kindnesses_vast", "Never Short of Help", "Accept 150 small kindnesses from neighbors", "kindnesses", 150, 4500),
            Goal("chores", "Little Hands", "Have your children finish 20 chores", "chores", 20, 1500),
            Goal("chores_vast", "Family Business", "Have your children finish 80 chores", "chores", 80, 3500),
            Goal("books_ten", "Half a Shelf", "Find ten lost books", "books", 10, 1500),
            Goal("songs_half", "Humming Along", "Learn six songs", "songs", 6, 1500),
            Goal("songs_all", "Full Repertoire", "Learn every song the valley knows", "songs", Songs.Count, 3500),
            Goal("crops_some", "Seed Catalogue", "Harvest 20 different kinds of crop", "crop_kinds", 20, 2000),
            Goal("crops_many", "Every Furrow Tried", "Harvest 40 different kinds of crop", "crop_kinds", 40, 5000),
            Goal("dishes_vast", "A Bulging Cookbook", "Cook 120 different dishes between you", "dishes", 120, 4500),
            Goal("gatherings", "Small Occasions", "Take part in 8 of the small gatherings between you", "gatherings", 8, 1500),
            Goal("gatherings_all", "Every Season's Table", "Take part in a Seed Swap, a Tide Day, a Cider Day and a Hearth Night", "gathering_kinds", Gatherings.Count, 3000),
            Goal("lessons", "Eager Student", "Sit through 25 lessons from neighbors", "lessons", 25, 2000),
            Goal("lessons_vast", "Top of the Class", "Sit through 60 lessons from neighbors", "lessons", 60, 4500),
            Goal("valley_folk", "A Full Valley", "Have every valley neighbor move in", "valley_folk", Villagers.Count(villager => villager.Island is null), 5000),
            Goal("neighbors_all", "Every Hearth Lit", "Have every neighbor, valley and island, move in", "neighbors", Villagers.Count, 7500),
            Goal("armors", "Dressed for It", "Put on every kind of armor", "armors", Items.Values.Count(item => item.Kind == ItemKind.Armor), 3000),
            Goal("fish_many", "Well Stocked Creel", "Catch 45 different kinds of fish", "fish_kinds", 45, 3500),
            Goal("bugs_vast", "Worn-Out Net", "Net 400 insects", "bugs", 400, 2500),
            Goal("birds_vast", "Feeder Regular", "Watch 400 visitors to feeders", "birds_watched", 400, 2500),
        ];

    private List<PerkInfo> DepthPerks2()
        =>
        [
            new() { Id = "seedbank", Skill = SkillKind.Farming, Level = 10, Honor = "crops_many", Name = "Seed Bank", Description = "Harvests sometimes come up double." },
            new() { Id = "dearneighbor", Skill = SkillKind.Foraging, Level = 10, Honor = "kindnesses_vast", Name = "Dear Neighbor", Description = "Presents warm a neighbor a fifth more." },
            new() { Id = "hoardkeeper", Skill = SkillKind.Mining, Level = 10, Honor = "boss_drake", Name = "Hoard Keeper", Description = "Ore veins sometimes give one more." },
            new() { Id = "fullcreel", Skill = SkillKind.Fishing, Level = 10, Honor = "fish_many", Name = "Full Creel", Description = "Now and then two fish on one line." },
            new() { Id = "ironclad", Skill = SkillKind.Combat, Level = 10, Honor = "armors", Name = "Ironclad", Description = "Worn armor turns aside 10% more of every hurt." },
            new() { Id = "bigpot", Skill = SkillKind.Cooking, Level = 10, Honor = "dishes_vast", Name = "Big Pot", Description = "One batch of a dish in five gives a serving more." },
        ];
}
