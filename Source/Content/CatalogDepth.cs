namespace Markwardt.TownSim;

/// <summary>Goals and perks that deepen the long game.</summary>
internal sealed partial class Catalog
{
    private List<AchievementInfo> DepthAchievements()
        =>
        [
            Goal("harvest_vast", "Granary Full", "Harvest 2000 crops", "harvest", 2000, 4500),
            Goal("planted_vast", "Furrows to the Horizon", "Plant 3000 seeds between you", "planted", 3000, 4000),
            Goal("giants", "Giants of the Field", "Grow and fell 10 giant crops", "giant", 10, 3500),
            Goal("animal_goods_vast", "Full Pails", "Collect 300 animal goods", "animal_goods", 300, 3000),
            Goal("fruit_vast", "Orchard Keeper", "Pick 300 fruit", "fruit", 300, 3000),
            Goal("births_vast", "A Full Barnyard", "Raise 25 young ones on the farm", "births", 25, 3500),
            Goal("artisan_vast", "Cellar Master", "Collect 400 goods from machines", "artisan", 400, 3500),
            Goal("bars", "Furnace Tender", "Smelt 200 bars between you", "bars", 200, 2000),
            Goal("forage_vast", "Hedge Walker", "Gather 600 wild things", "forage", 600, 2500),
            Goal("fish_vast", "Salt of the Sea", "Catch 500 fish", "fish", 500, 3500),
            Goal("treasures_vast", "Wreck Diver", "Haul up 40 sunken chests", "treasures", 40, 3000),
            Goal("cups_vast", "Cup Collector", "Win the Anglers' Cup 5 times", "cups", 5, 3500),
            Goal("pearls_vast", "Pearl Merchant", "Bring up 50 sea pearls between you", "pearls", 50, 3500),
            Goal("depth_bedrock", "Bedrock", "Reach mine floor 100", "depth", 100, 7500),
            Goal("geodes_vast", "Geode Cracker", "Crack 100 geodes", "geodes", 100, 2500),
            Goal("cleared_vast", "Pest Controller", "Clear 25 infested mine floors", "cleared_floors", 25, 4000),
            Goal("quenched_vast", "Fire Marshal", "Quench 500 tiles of lava between you", "quenched", 500, 3000),
            Goal("slain_vast", "Scourge of the Dark", "Fell 1000 monsters", "slain", 1000, 5000),
            Goal("champions_vast", "Crown Collector", "Bring down 50 champion monsters", "champions", 50, 4000),
            Goal("arena_peak", "Undefeated", "Win wave 20 in the warden's arena", "arena_best", 20, 3500),
            Goal("bounties_vast", "Warden's Pride", "Claim 30 weekly bounties", "bounties", 30, 5000),
            Goal("runs_vast", "Merchant Prince", "Bring 25 trade runs home", "runs", 25, 5000),
            Goal("chests_vast", "Pirate's Share", "Open 15 chests on the far islands and the sea", "island_chests", 15, 3000),
            Goal("festivals_vast", "Never Missed a Party", "Take part in festivals 40 times", "festivals", 40, 4000),
            Goal("errands_vast", "Neighbor of the Year", "Run 40 errands for neighbors", "errands", 40, 4000),
            Goal("companions_vast", "Everybody's Friend", "Spend a good while out with 12 different neighbors", "companions", 12, 3500),
            Goal("recruits_vast", "Full Hall", "Welcome twenty neighbors to the settlement", "recruited", 20, 4000),
            Goal("homes_vast", "Roofs Over All", "Raise fifteen neighbors' homes above their tents", "upgrades", 15, 4000),
            Goal("fed_vast", "Feeding the Valley", "Feed your neighbors 500 meals from the message board", "fed", 500, 4000),
            Goal("supper_vast", "House Full", "Feed 150 diners at the tavern's supper", "supper_served", 150, 3000),
            Goal("meals_vast", "Banquet Hall", "Cook 500 servings between you", "meals", 500, 4000),
            Goal("sold_vast", "Tycoon", "Sell 5000 items", "sold", 5000, 6000),
            Goal("takings", "Fortune Made", "Take 100000g in sales between you", "takings", 100000, 3000),
            Goal("takings_vast", "Old Money", "Take 500000g in sales between you", "takings", 500000, 8000),
            Goal("stand_vast", "Market Day", "Sell 500 goods from a farm stand", "stand_sales", 500, 3000),
            Goal("year", "A Year in the Valley", "Live through a whole year", "days", 113, 1500),
            Goal("years", "Old Timers", "Live through four years", "days", 449, 5000),
            Goal("masteries_three", "Many Trades", "Raise skills to level 10 three times between you", "masteries", 3, 3500),
            Goal("masteries_all", "Grand Master", "Raise skills to level 10 six times between you", "masteries", 6, 8000),
        ];

    private List<PerkInfo> DepthPerks()
        =>
        [
            new() { Id = "marketeer", Skill = SkillKind.Farming, Level = 10, Honor = "harvest_vast", Name = "Market Gardener", Description = "Crops you sell fetch a tenth more." },
            new() { Id = "cellarman", Skill = SkillKind.Farming, Level = 10, Honor = "artisan_vast", Name = "Cellarman", Description = "Machines sometimes give one more." },
            new() { Id = "hedgewarden", Skill = SkillKind.Foraging, Level = 10, Honor = "forage_vast", Name = "Hedge Warden", Description = "Wild finds you sell fetch 15% more." },
            new() { Id = "smelter", Skill = SkillKind.Mining, Level = 10, Honor = "bars", Name = "Smelter", Description = "One smelting in five gives a bar more." },
            new() { Id = "oldsalt", Skill = SkillKind.Fishing, Level = 10, Honor = "fish_vast", Name = "Old Salt", Description = "Fish put up a little less of a fight." },
            new() { Id = "crownbreaker", Skill = SkillKind.Combat, Level = 10, Honor = "champions_vast", Name = "Crown Breaker", Description = "Champion monsters drop one more of everything." },
            new() { Id = "wardenpride", Skill = SkillKind.Combat, Level = 10, Honor = "bounties_vast", Name = "Bounty Master", Description = "Bounties pay a fifth more." },
            new() { Id = "supperhost", Skill = SkillKind.Cooking, Level = 10, Honor = "supper_vast", Name = "Host", Description = "Diners tip a fifth more." },
        ];
}
