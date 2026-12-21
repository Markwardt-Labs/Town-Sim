namespace Markwardt.TownSim;

/// <summary>How the valley is thought of: five sides of its reputation, what each level of them is called and what each opens.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<StandingInfo> Standings { get; } =
    [
        new()
        {
            Id = "hospitality", Name = "Hospitality", Levels = ["Fair Welcome", "Open Door", "Warm Hearth", "Famed Table", "House of the Valley"], Thresholds = [15, 45, 100, 180, 300],
            Sources = [("meals_hosted", 5, 1), ("strangers_fed", 2, 1), ("supper_renown", 1, 2), ("kindnesses", 1, 1), ("mediations", 6, 1), ("neighbors", 6, 1), ("visitor_gifts", 2, 1), ("rep_hospitality", 1, 1)],
        },
        new()
        {
            Id = "safety", Name = "Safety", Levels = ["Watched Roads", "Safe Lanes", "Quiet Nights", "Warded Valley", "Untroubled Land"], Thresholds = [15, 45, 100, 180, 300],
            Sources = [("bosses", 30, 1), ("mini_bosses", 8, 1), ("ward_bosses", 10, 1), ("slain", 1, 10), ("troubles_turned", 3, 1), ("rep_safety", 1, 1)],
        },
        new()
        {
            Id = "prosperity", Name = "Prosperity", Levels = ["Honest Trade", "Busy Stalls", "Full Larders", "Thriving Market", "Wealthy Valley"], Thresholds = [15, 45, 100, 180, 300],
            Sources = [("takings", 1, 200), ("sold", 1, 15), ("stand_sales", 1, 1), ("upgrades", 6, 1), ("harvest", 1, 40), ("rep_prosperity", 1, 1)],
        },
        new()
        {
            Id = "culture", Name = "Culture", Levels = ["Known Tunes", "Festival Town", "Town of Songs", "Hall of Letters", "Heart of the Valley"], Thresholds = [15, 45, 100, 180, 300],
            Sources = [("festivals", 4, 1), ("occasions", 1, 1), ("songs", 3, 1), ("arc_scenes", 2, 1), ("saga_scenes", 4, 1), ("pictures_painted", 3, 1), ("lore", 2, 1), ("rep_culture", 1, 1)],
        },
        new()
        {
            Id = "renown", Name = "Renown", Levels = ["Heard Of", "Known on the Coast", "Named Abroad", "Spoken Of Overseas", "Famed Far and Wide"], Thresholds = [15, 45, 100, 180, 300],
            Sources = [("rides", 2, 1), ("voyages", 8, 1), ("islands", 20, 1), ("outposts", 15, 1), ("notices", 3, 1), ("bosses", 10, 1), ("rep_renown", 1, 1)],
        },
    ];

    /// <inheritdoc />
    public IReadOnlyList<UnlockInfo> Unlocks { get; } =
    [
        new() { Id = "hosp_bakery", Axis = "hospitality", Level = 1, Name = "Bakery plot", Text = "The bakery can be raised.", Effect = "gate:project:bakery" },
        new() { Id = "hosp_events", Axis = "hospitality", Level = 1, Name = "Harvest sharing", Text = "The harvest blight can reach the valley, and a decision to share stores.", Effect = "gate:event:harvest_blight" },
        new() { Id = "hosp_school", Axis = "hospitality", Level = 2, Name = "School plot", Text = "The school can be raised, and a teacher will come.", Effect = "gate:project:school" },
        new() { Id = "hosp_baker", Axis = "hospitality", Level = 2, Name = "A baker's welcome", Text = "A baker will move in once the bakery stands.", Effect = "gate:villager:wynn" },
        new() { Id = "hosp_stock", Axis = "hospitality", Level = 3, Name = "Bakery's second shelf", Text = "The bakery sells richer bakes.", Effect = "stock:bakery:3" },
        new() { Id = "hosp_royal", Axis = "hospitality", Level = 4, Name = "A royal visit", Text = "The crown may send word of a visit.", Effect = "gate:event:royal_visit" },
        new() { Id = "hosp_hearth", Axis = "hospitality", Level = 5, Name = "Hearth of the valley", Text = "The monument of the valley is raised on the green.", Effect = "monument:founder_statue" },
        new() { Id = "safe_clinic", Axis = "safety", Level = 1, Name = "Clinic plot", Text = "The clinic can be raised, and a physician will come.", Effect = "gate:project:clinic" },
        new() { Id = "safe_events", Axis = "safety", Level = 1, Name = "Road watch", Text = "The bandit toll can reach the road, and a decision on how to meet it.", Effect = "gate:event:bandit_toll" },
        new() { Id = "safe_tower", Axis = "safety", Level = 2, Name = "Watchtower plot", Text = "The watchtower can be raised, and a watchman will come.", Effect = "gate:project:watchtower" },
        new() { Id = "safe_watch", Axis = "safety", Level = 2, Name = "A watchman's welcome", Text = "A watchman will move in once the tower stands.", Effect = "gate:villager:osric" },
        new() { Id = "safe_lanterns", Axis = "safety", Level = 3, Name = "Lamplit lanes", Text = "Festival dressing includes lamps along the lanes.", Effect = "decor:lantern_post" },
        new() { Id = "safe_rats", Axis = "safety", Level = 3, Name = "Ratcatchers", Text = "The rat plague can be met with a hired catcher.", Effect = "gate:event:rat_plague" },
        new() { Id = "safe_ward", Axis = "safety", Level = 4, Name = "Warded valley", Text = "The comet's fall is met by a watch on the hill.", Effect = "gate:event:comet" },
        new() { Id = "prosp_market", Axis = "prosperity", Level = 1, Name = "Market hall plot", Text = "The market hall can be raised.", Effect = "gate:project:market_hall" },
        new() { Id = "prosp_baths", Axis = "prosperity", Level = 1, Name = "Baths plot", Text = "The public baths can be raised.", Effect = "gate:project:baths" },
        new() { Id = "prosp_reeve", Axis = "prosperity", Level = 2, Name = "A reeve's welcome", Text = "A reeve will move in once the hall stands.", Effect = "gate:villager:garrick" },
        new() { Id = "prosp_wares", Axis = "prosperity", Level = 2, Name = "A fuller cart", Text = "The cart brings one more thing each visit.", Effect = "wares:1" },
        new() { Id = "prosp_stock", Axis = "prosperity", Level = 3, Name = "Market hall's second shelf", Text = "The market hall sells goods of the next tier.", Effect = "stock:market_hall:3" },
        new() { Id = "prosp_fair", Axis = "prosperity", Level = 3, Name = "Drought relief", Text = "The valley can pay for a well in the dry year.", Effect = "gate:event:drought" },
        new() { Id = "prosp_wares2", Axis = "prosperity", Level = 4, Name = "A fuller cart again", Text = "The cart brings two more things each visit.", Effect = "wares:2" },
        new() { Id = "prosp_banner", Axis = "prosperity", Level = 5, Name = "The valley fountain", Text = "A fountain is raised on the green.", Effect = "monument:fountain" },
        new() { Id = "cult_library", Axis = "culture", Level = 1, Name = "Library plot", Text = "The library can be raised, and a librarian will come.", Effect = "gate:project:town_library" },
        new() { Id = "cult_librarian", Axis = "culture", Level = 1, Name = "A librarian's welcome", Text = "A librarian will move in once the library stands.", Effect = "gate:villager:pilar" },
        new() { Id = "cult_bunting", Axis = "culture", Level = 2, Name = "Festival bunting", Text = "Festival days are dressed in bunting.", Effect = "decor:bunting" },
        new() { Id = "cult_stage", Axis = "culture", Level = 2, Name = "Stage plot", Text = "The open-air stage can be raised.", Effect = "gate:project:stage" },
        new() { Id = "cult_player", Axis = "culture", Level = 2, Name = "A player's welcome", Text = "A player will move in once the stage stands.", Effect = "gate:villager:calla" },
        new() { Id = "cult_fair", Axis = "culture", Level = 2, Name = "The travelling fair", Text = "The travelling fair can pitch on the green.", Effect = "gate:event:travelling_fair" },
        new() { Id = "cult_banners", Axis = "culture", Level = 3, Name = "Festival banners", Text = "Festival days fly banners over the plaza.", Effect = "decor:banner" },
        new() { Id = "cult_stock", Axis = "culture", Level = 4, Name = "Library's second lending", Text = "The library lends two volumes a day.", Effect = "reads:2" },
        new() { Id = "cult_lights", Axis = "culture", Level = 5, Name = "Festival of lights", Text = "Festival days end in a line of paper lights.", Effect = "decor:string_lights" },
        new() { Id = "ren_harbour", Axis = "renown", Level = 1, Name = "Harbour office plot", Text = "The harbour office can be raised, and a harbourmaster will come.", Effect = "gate:project:harbour" },
        new() { Id = "ren_master", Axis = "renown", Level = 1, Name = "A harbourmaster's welcome", Text = "A harbourmaster will move in once the office stands.", Effect = "gate:villager:nerys" },
        new() { Id = "ren_fare1", Axis = "renown", Level = 2, Name = "Fares a little lower", Text = "Ferry and caravan fares are a tenth lower.", Effect = "fare:10" },
        new() { Id = "ren_banner", Axis = "renown", Level = 2, Name = "Town banner", Text = "The town's banner flies on the green.", Effect = "monument:banner" },
        new() { Id = "ren_flood", Axis = "renown", Level = 3, Name = "River wardens", Text = "The spring flood brings help from downstream.", Effect = "gate:event:spring_flood" },
        new() { Id = "ren_fjord", Axis = "renown", Level = 3, Name = "A berth at the fjord", Text = "The ferry can take farmers to Northern Fjord Landing.", Effect = "gate:stop:fjord_landing" },
        new() { Id = "ren_fare2", Axis = "renown", Level = 4, Name = "Fares lower again", Text = "Ferry and caravan fares are a quarter lower.", Effect = "fare:25" },
        new() { Id = "ren_fleet", Axis = "renown", Level = 5, Name = "A name on every chart", Text = "Ferry and caravan fares are two fifths lower.", Effect = "fare:40" },
    ];

    /// <inheritdoc />
    public int StandingPoints(WorldFacts world, string axis)
        => Standings.FirstOrDefault(known => known.Id == axis) is { } standing ? standing.Sources.Sum(source => world.Total(source.Total) * source.Weight / source.Per) : 0;

    /// <inheritdoc />
    public int StandingLevel(WorldFacts world, string axis)
        => Standings.FirstOrDefault(known => known.Id == axis) is { } standing ? standing.Thresholds.Count(threshold => StandingPoints(world, axis) >= threshold) : 0;

    /// <inheritdoc />
    public bool Unlocked(WorldFacts world, string unlock)
        => Unlocks.FirstOrDefault(known => known.Id == unlock) is { } found && StandingLevel(world, found.Axis) >= found.Level;

    /// <inheritdoc />
    public int FareOff(WorldFacts world)
        => Unlocks.Where(known => known.Effect.StartsWith("fare:", StringComparison.Ordinal) && Unlocked(world, known.Id)).Select(known => int.Parse(known.Effect[5..], System.Globalization.CultureInfo.InvariantCulture)).DefaultIfEmpty().Max();

    /// <inheritdoc />
    public int ExtraWares(WorldFacts world)
        => Unlocks.Where(known => known.Effect.StartsWith("wares:", StringComparison.Ordinal) && Unlocked(world, known.Id)).Select(known => int.Parse(known.Effect[6..], System.Globalization.CultureInfo.InvariantCulture)).DefaultIfEmpty().Max();
}
