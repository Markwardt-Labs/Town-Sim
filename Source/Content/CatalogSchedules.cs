namespace Markwardt.TownSim;

/// <summary>What villagers spend the stretches of a day on, which the planner draws from where the settlement has the place and the weather allows it.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<ActivityInfo> Activities { get; }

    /// <inheritdoc />
    public IReadOnlyList<HabitInfo> Habits { get; }

    /// <inheritdoc />
    public HabitInfo? Habit(string villager)
        => Habits.FirstOrDefault(habit => habit.Id == villager);

    private IReadOnlyList<string> Words(string words)
        => words.Length == 0 ? [] : [.. words.Split(' ')];

    private IReadOnlyList<string> Wordings(string texts)
        => [.. texts.Split('|')];

    private ActivityInfo Pastime(string id, string places, string tags, string texts, Cover cover = Cover.Open, string needs = "", string seasons = "", DayPart part = DayPart.Free, int from = 360, int to = 1380, int weight = 10, int shortest = 45, int longest = 150)
        => new()
        {
            Id = id,
            Places = Words(places),
            Texts = Wordings(texts),
            Tags = Words(tags),
            Needs = Words(needs),
            Seasons = [.. Words(seasons).Select(name => Enum.Parse<Season>(name, true))],
            Part = part,
            From = from,
            To = to,
            Weight = weight,
            Shortest = shortest,
            Longest = longest,
            Cover = cover,
        };

    private ActivityInfo Together(string id, string places, string tags, string texts, string lines, int fewest = 2, int most = 3, Cover cover = Cover.Open, string needs = "", string seasons = "", DayPart part = DayPart.Free, int from = 360, int to = 1380, int weight = 10, int shortest = 45, int longest = 150)
        => Pastime(id, places, tags, texts, cover, needs, seasons, part, from, to, weight, shortest, longest) with { Fewest = fewest, Most = most, Lines = Wordings(lines) };

    private List<ActivityInfo> Pastimes()
        =>
        [
            Pastime("wake_tea", "home", "", "having a quiet cup of tea|stretching and putting the kettle on|having breakfast by the window|reading the post over breakfast", Cover.Indoors, part: DayPart.Wake, weight: 14),
            Pastime("wake_chores", "home", "", "tidying up after breakfast|airing out the bedding|sweeping the floor before breakfast|laying the table for breakfast", Cover.Indoors, part: DayPart.Wake, weight: 8),
            Pastime("wake_porch", "door", "early", "stretching in the morning air at the door|having breakfast on the doorstep|greeting the day from the doorstep", part: DayPart.Wake, weight: 14),
            Pastime("wake_slow", "home", "late", "sleeping in|dozing past sunrise|lying in with a book|rubbing sleep from their eyes over a cup of tea", Cover.Indoors, part: DayPart.Wake, weight: 24),
            Pastime("wake_cook", "home", "cooking", "frying eggs for breakfast|baking something for breakfast|stirring a porridge pot", Cover.Indoors, part: DayPart.Wake, weight: 12),
            Pastime("wake_read", "home", "reading writing", "reading over breakfast|jotting notes over breakfast|going through a book over breakfast", Cover.Indoors, part: DayPart.Wake, weight: 12),

            Pastime("lunch_home", "home", "", "having lunch at home|eating bread and cheese at the table|warming up leftovers for lunch", Cover.Indoors, part: DayPart.Lunch, weight: 14),
            Pastime("lunch_plaza", "plaza", "", "eating lunch on a plaza bench|picnicking on the plaza|sharing crumbs with the sparrows on the plaza", part: DayPart.Lunch),
            Pastime("lunch_tavern", "tavern", "", "having lunch at the tavern|ordering the lunch special at the tavern|eating a hot lunch at the tavern", Cover.Indoors, "project:tavern", part: DayPart.Lunch, weight: 14),
            Pastime("lunch_market", "market", "trading", "grabbing a bite at the market stalls|sampling the stalls over lunch|eating lunch among the market stalls", Cover.Roofed, "project:market", part: DayPart.Lunch),
            Pastime("lunch_pond", "pond", "calm fishing", "eating lunch on the pond bank|having lunch beside the pond|watching the water over lunch", part: DayPart.Lunch),
            Pastime("lunch_door", "door", "", "having lunch on the doorstep|eating lunch in the sun at the door|taking lunch on the front step", part: DayPart.Lunch),
            Pastime("lunch_work", "work", "crafting tinkering building", "eating lunch at the workbench|having lunch where the work is|eating lunch among the tools", Cover.Roofed, part: DayPart.Lunch, weight: 8),
            Pastime("lunch_sight", "landmark:*", "nature art", "having lunch at the {place}|eating lunch near the {place}|taking lunch out to the {place}", part: DayPart.Lunch, weight: 6),

            Pastime("supper_home", "home", "", "having supper at home|cooking supper|eating supper by the lamp|clearing the table after supper", Cover.Indoors, part: DayPart.Supper, weight: 14),
            Pastime("supper_tavern", "tavern", "", "having supper at the tavern|ordering the stew at the tavern|eating supper in the tavern's warmth", Cover.Indoors, "project:tavern", part: DayPart.Supper, weight: 16),
            Pastime("supper_door", "door", "", "having supper on the doorstep|eating supper in the last of the light|watching the sky go red over supper", part: DayPart.Supper, weight: 8),
            Pastime("supper_plaza", "plaza", "gossip", "eating supper on the plaza|having a plaza bench supper|sharing a plaza supper with the pigeons", part: DayPart.Supper, weight: 6),
            Pastime("supper_cook", "home", "cooking", "simmering a stew for supper|trying a new recipe for supper|baking supper in the oven", Cover.Indoors, part: DayPart.Supper, weight: 12),

            Pastime("night_in", "home", "", "turning in for the night|banking the fire and going to bed|blowing out the lamp|going to bed with a book", Cover.Indoors, part: DayPart.Night),
            Pastime("night_owl", "home", "late", "winding down by the last of the lamp|writing up the day before bed|going to bed with the lamp still lit", Cover.Indoors, part: DayPart.Night, weight: 14),

            Pastime("fish_pond", "pond", "fishing", "fishing the pond|casting a line into the pond|waiting on a bite at the pond|fishing for the one that got away", from: 360, to: 1140, weight: 16),
            Pastime("fish_river", "river_path", "fishing", "fishing along the river|trying the river for trout|casting from the river bank|fishing the river bend", needs: "area:river", from: 360, to: 1140, weight: 16),
            Pastime("sit_pond", "pond", "calm weather", "sitting by the pond|skipping stones on the pond|watching dragonflies at the pond|reading the weather in the water", weight: 8),
            Pastime("forage_edge", "forest_edge", "foraging herbs nature", "gathering herbs at the forest edge|picking berries along the tree line|looking for mushrooms at the forest edge|collecting kindling at the forest edge", to: 1140, weight: 12),
            Pastime("forage_forest", "forest_edge", "foraging nature", "foraging in the pinewood|gathering mushrooms in the forest|picking nuts under the pines|searching the forest floor for roots", needs: "area:forest", to: 1140, weight: 14),
            Pastime("forage_landmark", "landmark:*", "foraging nature herbs", "foraging near the {place}|picking flowers at the {place}|gathering herbs by the {place}|looking for berries around the {place}", to: 1140, weight: 12),
            Pastime("sketch_landmark", "landmark:*", "art history nature", "sketching the {place}|painting the {place}|drawing the {place} in a notebook|taking notes on the {place}", to: 1140, weight: 12),
            Pastime("wander_landmark", "landmark:*", "hiking nature calm", "wandering out to the {place}|resting at the {place}|looking over the {place}|taking a long look at the {place}", to: 1140, weight: 8),
            Pastime("watch_ruins", "ruins_gate", "history hiking fighting", "looking over the ruins gate|pacing the old wall|reading the carvings on the old gate|keeping an eye on the ruins gate", weight: 10),
            Pastime("walk_ruins", "ruins_gate", "history hiking", "studying the ruins beyond the gate|taking notes on the brambles over the ruins|looking for a way into the ruins", needs: "area:ruins", weight: 12),
            Pastime("watch_headland", "ruins_gate", "weather sailing stargazing", "watching the headland light from the gate|looking east for the lighthouse beam|reading the sky over the headland", needs: "area:headland", weight: 10),
            Pastime("hike_highlands", "mine_entrance", "hiking mining nature", "walking the highland trail|looking up at the highland ridge|climbing toward the highlands|picking fir cones on the highland path", needs: "area:highlands", to: 1140, weight: 12),
            Pastime("watch_peak", "mine_entrance", "weather hiking stargazing", "gazing up at the frozen peak|reading the snow line on the peak|watching cloud gather over the peak", needs: "area:frostpeak", weight: 10),
            Pastime("watch_hollow", "mine_entrance", "healing calm nature", "watching steam rise over the hollow|breathing the warm air from the hollow|listening to the hollow gurgle", needs: "area:hollow", weight: 10),
            Pastime("hike_marsh", "river_path", "herbs nature foraging", "picking over the reeds on the way to the marsh|looking for marsh herbs along the road|gathering rushes by the boardwalk", needs: "area:marsh", to: 1140, weight: 12),
            Pastime("hike_coast", "river_path", "sailing nature calm", "combing the coast road for shells|watching gulls over the shore road|taking the long way to the coast", needs: "area:coast", to: 1140, weight: 12),
            Pastime("hike_dunes", "river_path", "trading hiking", "dusting off the caravan road to the dunes|watching for caravans on the dune road|picking over sand-blown stones", needs: "area:dunes", to: 1140, weight: 10),
            Pastime("sail_watch", "river_path", "sailing weather", "watching the river traffic|reading the current at the landing|looking down the river for sails|coiling rope at the landing", weight: 8),
            Pastime("mine_edge", "mine_entrance", "mining building crafting", "tapping the stone at the mine entrance|picking over ore by the mine entrance|listening at the mine mouth|checking the props at the mine entrance", weight: 12),
            Pastime("stargaze_rise", "mine_entrance", "stargazing weather", "stargazing from the north rise|charting the stars from the north rise|watching the stars come out above the mine road", from: 1140, weight: 22),
            Pastime("stargaze_pond", "pond", "stargazing calm", "watching the stars come out over the pond|counting stars from the pond bank|finding constellations in the pond's reflection", from: 1140, weight: 18),
            Pastime("stargaze_plaza", "plaza", "stargazing", "watching the stars from the plaza|lying back on a plaza bench to watch the sky|naming stars on the plaza", from: 1140, weight: 12),
            Pastime("walk_plaza", "plaza", "gossip walking trading", "strolling the plaza|taking a turn round the plaza|watching the plaza go by|pacing the plaza in thought", weight: 8),
            Pastime("read_plaza", "plaza", "reading writing", "reading on a plaza bench|writing in a notebook on the plaza|studying a book in the shade of the plaza", seasons: "spring summer fall", weight: 10),
            Pastime("music_plaza", "plaza", "music", "practicing scales on the plaza|trying a tune on the plaza|busking on the plaza|working out a song on the plaza", to: 1230, weight: 16),
            Pastime("music_market", "market", "music trading", "busking at the market|playing for the market crowd|singing over the market stalls", Cover.Roofed, "project:market", weight: 14),
            Pastime("music_door", "door", "music", "humming a half-finished tune on the doorstep|composing on the doorstep|picking out a melody at the door", weight: 12),
            Pastime("tidy_door", "door", "", "sweeping the doorstep|watering the flowers by the door|tidying up the doorstep|beating a rug at the door", weight: 7),
            Pastime("door_craft", "door", "crafting tinkering art", "working at a small project on the doorstep|whittling on the doorstep|sorting odds and ends on the doorstep", weight: 10),
            Pastime("door_tea", "door", "tea calm", "sipping tea on the doorstep|watching the day from the doorstep|sitting on the doorstep with a warm cup", weight: 8),
            Pastime("board_notices", "board", "gossip writing walking", "reading the notices on the board|looking over the board for news|pinning a note to the board", weight: 8),
            Pastime("post_parcels", "post", "trading walking gossip", "waiting on a parcel at the post|posting a letter|sorting through the post|queuing for the post", Cover.Roofed, weight: 7),
            Pastime("well_water", "well", "gossip calm herbs", "drawing water at the well|resting on the well wall|dropping a pebble down the well|filling a pail at the well", needs: "building:well", weight: 8),
            Pastime("market_browse", "market", "trading gossip cooking", "browsing the market stalls|comparing prices at the market|picking over the greens at the market|looking for a bargain at the market", Cover.Roofed, "project:market", weight: 12),
            Pastime("farm_watch", "farm", "farming nature", "watching the crops grow at the farm|leaning on the fence at the farm|walking the farm rows|looking over the farm", to: 1140, weight: 10),
            Pastime("ranch_visit", "ranch", "animals", "leaning on the ranch fence|petting the animals at the ranch|scratching a calf at the ranch|looking in on the ranch", to: 1140, weight: 12),
            Pastime("barn_visit", "building:barn", "animals farming", "scratching the cows at the barn|forking hay at the barn|looking in on the barn", Cover.Roofed, "building:barn", weight: 8),
            Pastime("coop_visit", "building:coop", "animals farming cooking", "feeding the chickens at the coop|collecting eggs from the coop|talking to the hens at the coop", Cover.Roofed, "building:coop", weight: 8),
            Pastime("stable_visit", "building:stable", "animals hiking", "brushing down a horse at the stable|feeding a horse at the stable|stroking a horse's nose at the stable", Cover.Roofed, "building:stable", weight: 8),
            Pastime("hutch_visit", "building:hutch", "animals nature", "watching the slimes at the hutch|counting the slimes at the hutch|poking a slime at the hutch", Cover.Roofed, "building:hutch", weight: 6),
            Pastime("greenhouse_visit", "building:greenhouse", "farming herbs nature", "checking the seedlings in the greenhouse|enjoying the warm air at the greenhouse|looking over the glass at the greenhouse", Cover.Indoors, "building:greenhouse", weight: 8),
            Pastime("workshop_visit", "building:workshop", "tinkering crafting building", "borrowing tools at the workshop|admiring the crane at the workshop|looking over the benches at the workshop|asking the workshop about a part", Cover.Roofed, "building:workshop", weight: 10),
            Pastime("tavern_sit", "tavern", "gossip", "nursing a drink at the tavern|sitting in a corner of the tavern|watching the tavern fire|chatting over the tavern bar", Cover.Indoors, "project:tavern", from: 1020, weight: 12),
            Pastime("tavern_music", "tavern", "music", "playing a quiet tune at the tavern|trying a new song at the tavern|tuning up by the tavern fire", Cover.Indoors, "project:tavern", from: 1020, weight: 14),
            Pastime("tavern_write", "tavern", "writing reading history", "scribbling at a tavern table|reading by the tavern fire|working through a book at the tavern", Cover.Indoors, "project:tavern", from: 960, weight: 10),
            Pastime("tavern_games", "tavern", "games", "playing a game of patience at the tavern|working out a puzzle at the tavern|setting up a board at the tavern", Cover.Indoors, "project:tavern", from: 960, weight: 10),
            Pastime("tavern_brew", "tavern", "brewing cooking", "tasting a brew at the tavern|talking hops at the tavern|checking a cask at the tavern", Cover.Indoors, "project:tavern", from: 960, weight: 10),
            Pastime("lamps_glow", "plaza", "tinkering stargazing", "admiring the aether lamps on the plaza|checking the aether lamps on the plaza|watching the aether lamps come on", needs: "work:lamps", from: 1080, weight: 10),
            Pastime("airship_gaze", "plaza", "sailing weather hiking", "watching the Skylark ride her mast|gazing up at the Skylark|checking the Skylark's rigging from the plaza", needs: "work:airship", weight: 10),
            Pastime("tower_watch", "plaza", "tinkering history", "listening to the clockwork tower tick|setting their watch by the clockwork tower|looking up at the clockwork tower", needs: "work:tower", weight: 10),
            Pastime("work_putter", "work", "", "tidying up at work|catching up on work|sweeping out the workplace|putting the tools in order", Cover.Roofed, weight: 9),
            Pastime("work_craft", "work", "crafting tinkering building art", "working on a side project at the bench|trying something new at the bench|fixing up an old favorite at the bench", Cover.Roofed, weight: 12),
            Pastime("work_cook", "work", "cooking herbs brewing", "stirring a pot at the stove|preparing a batch for later|trying a new mix at the stove", Cover.Roofed, weight: 10),
            Pastime("spring_blossom", "landmark:*", "nature art calm", "admiring the spring blossom near the {place}|watching bees round the {place}|walking out to the {place} among the blossom", seasons: "spring", to: 1110, weight: 12),
            Pastime("summer_shade", "well", "calm gossip", "cooling off in the shade by the well|splashing water on their face at the well|resting out of the summer sun", needs: "building:well", seasons: "summer", from: 720, to: 1020, weight: 14),
            Pastime("summer_pond", "pond", "calm fishing nature", "cooling their feet in the pond|dozing in the shade by the pond|watching the summer glare off the pond", seasons: "summer", from: 720, to: 1050, weight: 14),
            Pastime("fall_leaves", "forest_edge", "nature foraging", "gathering fallen leaves at the forest edge|collecting acorns at the forest edge|sweeping leaves off the forest edge path", seasons: "fall", to: 1140, weight: 14),
            Pastime("winter_stamp", "plaza", "walking gossip", "stamping the cold out of their feet on the plaza|blowing on their hands on the plaza|pacing the plaza to keep warm", seasons: "winter", weight: 10),
            Pastime("winter_tavern", "tavern", "gossip tea", "warming up by the tavern hearth|thawing out with a hot cup at the tavern|holding their hands out to the tavern fire", Cover.Indoors, "project:tavern", seasons: "winter", from: 720, weight: 16),

            Pastime("home_read", "home", "reading history writing", "reading by the window|working through a thick book|re-reading a favorite|marking passages in a book", Cover.Indoors, weight: 12),
            Pastime("home_tea", "home", "tea calm", "brewing a pot of tea|sipping tea by the window|watching the weather over a hot cup", Cover.Indoors, weight: 10),
            Pastime("home_cook", "home", "cooking brewing herbs", "baking bread|simmering a stew|trying out a new recipe|preserving the last of the harvest", Cover.Indoors, weight: 12),
            Pastime("home_mend", "home", "crafting art", "mending a coat|sorting through a box of odds and ends|patching a boot|carving a small figure", Cover.Indoors, weight: 12),
            Pastime("home_write", "home", "writing history art", "writing a long letter|keeping a journal|drafting a few lines of verse|copying out notes", Cover.Indoors, weight: 10),
            Pastime("home_music", "home", "music", "humming a tune over the hearth|tuning an instrument|working out a melody at the table", Cover.Indoors, weight: 12),
            Pastime("home_tinker", "home", "tinkering building crafting", "taking a clock apart on the table|tinkering with something that hums|sketching a new gadget", Cover.Indoors, weight: 12),
            Pastime("home_plants", "home", "farming herbs nature", "potting cuttings on the sill|watering a crowded windowsill|drying herbs by the fire", Cover.Indoors, weight: 10),
            Pastime("home_study", "home", "history stargazing weather", "poring over old maps|checking charts against the window|working out tomorrow's weather", Cover.Indoors, weight: 10),
            Pastime("home_animals", "home", "animals", "brushing a drowsy animal|mending a harness by the fire|sharing a crust with a pet by the hearth", Cover.Indoors, weight: 8),
            Pastime("home_nap", "home", "", "dozing in a chair|taking a nap|resting their eyes for a moment|watching the rain from the armchair", Cover.Indoors, weight: 6),
            Pastime("home_sort", "home", "trading writing", "going through the accounts|counting the day's takings|making a list of tomorrow's errands", Cover.Indoors, weight: 8),
            Pastime("home_heal", "home", "healing herbs", "grinding a remedy|labeling little jars|stirring a tonic on the stove", Cover.Indoors, weight: 10),
            Pastime("home_hunt", "home", "foraging fighting hiking", "oiling traps by the stove|sharpening a blade by the fire|waxing a bowstring", Cover.Indoors, weight: 8),
            Pastime("home_net", "home", "fishing sailing", "mending a net by the fire|tying new flies|coiling and recoiling a line", Cover.Indoors, weight: 10),
        ];
}
