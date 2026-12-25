namespace Markwardt.TownSim;

/// <summary>What the whole settlement shares: the calendar, the purse and its progress.</summary>
internal sealed class WorldFacts
{
    /// <summary>Gets or sets the name of the settlement.</summary>
    public string Name { get; set; } = "Fernhollow";

    /// <summary>Gets or sets the identifier of the character the host last played, which continuing takes up again.</summary>
    public string Host { get; set; } = "";

    /// <summary>Gets or sets where every waystone stands, as map, column, row and area, which the host keeps so that a player knows of stones on maps their copy of the game does not hold.</summary>
    public List<string> Stones { get; set; } = [];

    /// <summary>Gets or sets the seed the world was made from.</summary>
    public int Seed { get; set; }

    /// <summary>Gets or sets the day, counted from 1.</summary>
    public int Day { get; set; } = 1;

    /// <summary>Gets or sets the weather today.</summary>
    public Weather Weather { get; set; }

    /// <summary>Gets or sets the weather tomorrow.</summary>
    public Weather Forecast { get; set; }

    /// <summary>Gets or sets what the sky holds today.</summary>
    public SkyEvent Sky { get; set; }

    /// <summary>Gets or sets what the sky will hold tomorrow.</summary>
    public SkyEvent SkyTomorrow { get; set; }

    /// <summary>Gets or sets the phase whose sky has been brought in today, so that each is only welcomed once.</summary>
    public DayPhase? SkyShown { get; set; }

    /// <summary>Gets or sets the shared money.</summary>
    public int Money { get; set; }

    /// <summary>Gets or sets the shared projects begun, by identifier, with those done kept so that credit is not lost.</summary>
    public Dictionary<string, CrewState> Crew { get; set; } = [];

    /// <summary>Gets or sets the tiles of the water crossings that the seasons change, by crossing, as tile indexes; found the first time each is needed.</summary>
    public Dictionary<string, List<int>> Crossings { get; set; } = [];

    /// <summary>Gets or sets the day snow first closed the highlands pass, or 0 while it is open.</summary>
    public int DriftDay { get; set; }

    /// <summary>Gets or sets the settlement's size, from 1 (camp) to 4 (town).</summary>
    public int Tier { get; set; } = 1;

    /// <summary>Gets or sets how grand the players' home is, from 0 (tent) to 3.</summary>
    public int HomeTier { get; set; }

    /// <summary>Gets or sets which of the catalog's floors the players' home is laid with.</summary>
    public int FloorStyle { get; set; }

    /// <summary>Gets or sets which of the catalog's walls the players' home has.</summary>
    public int WallStyle { get; set; }

    /// <summary>Gets or sets which colour the outside of the home is painted.</summary>
    public int PaintStyle { get; set; }

    /// <summary>Gets or sets how many of the catalog's missions have been completed, which sets how much of the game is revealed.</summary>
    public int Mission { get; set; }

    /// <summary>Gets or sets the building plots with something delivered, by plot identifier.</summary>
    public Dictionary<string, SiteState> Sites { get; set; } = [];

    /// <summary>Gets or sets the villagers recruited at the message board who move in tomorrow.</summary>
    public List<string> Recruits { get; set; } = [];

    /// <summary>Gets or sets the projects built.</summary>
    public HashSet<string> Projects { get; set; } = [];

    /// <summary>Gets or sets the tasks whose events have been told, which is when what they open takes effect.</summary>
    public HashSet<string> Tasks { get; set; } = [];

    /// <summary>Gets or sets the tasks with everything brought, waiting for the villager to tell their event.</summary>
    public HashSet<string> Ready { get; set; } = [];

    /// <summary>Gets or sets what has been brought toward each favor not yet done, by favor and then item.</summary>
    public Dictionary<string, Dictionary<string, int>> Brought { get; set; } = [];

    /// <summary>Gets or sets the door of each villager's home that was put up where a player chose, by villager.</summary>
    public Dictionary<string, Cell> Homes { get; set; } = [];

    /// <summary>Gets or sets the obstacles cleared.</summary>
    public HashSet<string> Cleared { get; set; } = [];

    /// <summary>Gets or sets running totals, such as wood gathered.</summary>
    public Dictionary<string, int> Totals { get; set; } = [];

    /// <summary>Gets or sets the day's courses laid from starting posts, each under its map and tile.</summary>
    public Dictionary<string, CourseState> Courses { get; set; } = [];

    /// <summary>Gets or sets the mail, newest last.</summary>
    public List<Letter> Letters { get; set; } = [];

    /// <summary>Gets or sets the trade runs the fleet is out on.</summary>
    public List<ShipRun> Runs { get; set; } = [];

    /// <summary>Gets or sets the identifiers of what the open sea holds today.</summary>
    public List<string> SeaToday { get; set; } = [];

    /// <summary>Gets or sets what has happened, newest last, for the storyteller to read.</summary>
    public List<string> Journal { get; set; } = [];

    /// <summary>Gets or sets today's festival, or empty.</summary>
    public string Festival { get; set; } = "";

    /// <summary>Gets or sets what the town remembers of itself, newest last.</summary>
    public List<AnnalEntry> Annals { get; set; } = [];

    /// <summary>Gets or sets the tiles of the settlement a flood has turned to mud, so that they can be dried again.</summary>
    public List<int> Mired { get; set; } = [];

    /// <summary>Gets or sets the next identifier for things in the world.</summary>
    public int NextId { get; set; } = 1;

    /// <summary>Gets or sets the gems and artifacts given to the collection.</summary>
    public HashSet<string> Collection { get; set; } = [];

    /// <summary>Gets or sets the colours of slime that have been raised in the hutch.</summary>
    public HashSet<string> SlimeColours { get; set; } = [];

    /// <summary>Gets or sets the achievements reached.</summary>
    public HashSet<string> Achievements { get; set; } = [];

    /// <summary>Gets or sets who has taken part in today's festival.</summary>
    public HashSet<string> Attended { get; set; } = [];

    /// <summary>Gets or sets each player's score in today's contest: fish caught, eggs found or spirits seen off.</summary>
    public Dictionary<string, int> Derby { get; set; } = [];

    /// <summary>Gets or sets the day a festival was last declared apart from the calendar's, or 0 before the first.</summary>
    public int FestivalDeclared { get; set; }

    /// <summary>Gets or sets the day tomorrow's weather was last settled by a song, or 0 before the first.</summary>
    public int ForecastSung { get; set; }

    /// <summary>Gets or sets whether today's festival has had its closing event.</summary>
    public bool FestivalClosed { get; set; }

    /// <summary>Gets or sets what today's potluck pot is worth.</summary>
    public int Pot { get; set; }

    /// <summary>Gets or sets whether today's contest has begun: the eggs hidden or the spirits let loose.</summary>
    public bool FestivalOpened { get; set; }

    /// <summary>Gets or sets the rooms added to the home and the level each has reached.</summary>
    public Dictionary<string, int> Rooms { get; set; } = [];

    /// <summary>Gets or sets the sets of furniture that stand complete enough in the home to give their bonus now.</summary>
    public HashSet<string> Furnished { get; set; } = [];

    /// <summary>Gets or sets the kinds of furniture standing in the home, for a joined player who may not hold that map.</summary>
    public HashSet<string> Standing { get; set; } = [];

    /// <summary>Gets or sets the sets of furniture the home has ever been furnished with.</summary>
    public HashSet<string> Matched { get; set; } = [];

    /// <summary>Gets or sets the ways of fighting that fish have shown on the line.</summary>
    public HashSet<string> Fought { get; set; } = [];

    /// <summary>Gets or sets the day of the latest Anglers' Cup, or 0 before the first.</summary>
    public int CupDay { get; set; }

    /// <summary>Gets or sets each player's points in the latest Anglers' Cup.</summary>
    public Dictionary<string, int> CupScores { get; set; } = [];

    /// <summary>Gets or sets what each neighbor in the latest Anglers' Cup finishes with.</summary>
    public Dictionary<string, int> CupRivals { get; set; } = [];

    /// <summary>Gets or sets the villager whose keepsake is missing, if any.</summary>
    public string? LostBy { get; set; }

    /// <summary>Gets or sets the map it was lost on.</summary>
    public string LostMap { get; set; } = "";

    /// <summary>Gets or sets the tile of that map it lies on, as an index.</summary>
    public int LostCell { get; set; }

    /// <summary>Gets or sets the words for where it was lost, for a joined player who may not hold that map.</summary>
    public string LostWhere { get; set; } = "";

    /// <summary>Gets or sets whether a farmer has picked it up and still has to give it back.</summary>
    public bool LostFound { get; set; }

    /// <summary>Gets or sets the neighbors who have already shopped at the farm stand today.</summary>
    public HashSet<string> StandBuyers { get; set; } = [];

    /// <summary>Gets or sets the part of the day (as its number) of the latest visit to the farm stand today, or 0 before the first.</summary>
    public int StandVisit { get; set; }

    /// <summary>Gets the minute the glow of a long soak wears off: the rest of the phase and the next one, or in the cold air of winter the rest of the day.</summary>
    /// <param name="phase">The phase the soak ended in.</param>
    /// <returns>The minute of the day.</returns>
    public int GlowEnds(DayPhase phase)
        => Season == Season.Winter ? 1560 : phase.BoostEnds;

    /// <summary>Gets or sets the day the headland's beacon was last lit for, or 0 before the first.</summary>
    public int BeaconDay { get; set; }

    /// <summary>Gets a value indicating whether the beacon is lit for tonight, the night that ends the day.</summary>
    [JsonIgnore]
    public bool BeaconLit => BeaconDay == Day;

    /// <summary>Gets a value indicating whether the beacon was lit last night, so that the day's fishing is guided.</summary>
    [JsonIgnore]
    public bool Guided => BeaconDay > 0 && BeaconDay == Day - 1;

    /// <summary>Gets or sets the fireworks launched in the festival's evening, newest last, which the evening's show counts.</summary>
    public List<int> Launches { get; set; } = [];

    /// <summary>Gets how hard the wind blows today.</summary>
    [JsonIgnore]
    public Wind Wind => WindOn(Day, Weather);

    /// <summary>Gets how hard the wind will blow tomorrow, as far as the forecast goes.</summary>
    [JsonIgnore]
    public Wind WindTomorrow => WindOn(Day + 1, Forecast);

    /// <summary>Lights the beacon for tonight and counts the night.</summary>
    /// <returns>False when it was already lit.</returns>
    public bool Kindle()
    {
        if (BeaconLit)
        {
            return false;
        }

        BeaconDay = Day;
        Count("beacons");
        return true;
    }

    /// <summary>Gets or sets whether the latest Anglers' Cup has been judged.</summary>
    public bool CupJudged { get; set; }

    /// <summary>Gets or sets how many notes from bottles have been read.</summary>
    public int Bottles { get; set; }

    /// <summary>Gets or sets how many letters the storyteller has sent today.</summary>
    public int LettersToday { get; set; }

    /// <summary>Gets or sets the multi-day event that is running, or nothing.</summary>
    public string Episode { get; set; } = "";

    /// <summary>Gets or sets the stage the running event has reached, from 0.</summary>
    public int EpisodeStage { get; set; }

    /// <summary>Gets or sets how many things the storyteller has made happen today.</summary>
    public int EncountersToday { get; set; }

    /// <summary>Gets or sets how many things that belong to an hour of the day have happened today.</summary>
    public int MomentsToday { get; set; }

    /// <summary>Gets or sets the day each happening last took place on, by identifier.</summary>
    public Dictionary<string, int> Happened { get; set; } = [];

    /// <summary>Gets or sets what the underground floors are like today, by identifier, or empty for nothing in particular.</summary>
    public string Delve { get; set; } = "";

    /// <summary>Gets or sets the last morning each lingering happening's enemies come on, by identifier.</summary>
    public Dictionary<string, int> Lingering { get; set; } = [];

    /// <summary>Gets or sets how much news the storyteller has announced today.</summary>
    public int AnnouncementsToday { get; set; }

    /// <summary>Gets or sets how many notes the storyteller has added to the event log today.</summary>
    public int NotesToday { get; set; }

    /// <summary>Gets or sets what the travelling merchant still has for sale.</summary>
    public List<ShopItem> Wares { get; set; } = [];

    /// <summary>Gets or sets the kinds of bird watched at least once.</summary>
    public HashSet<string> Birds { get; set; } = [];

    /// <summary>Gets or sets the creatures anyone has found in a tide pool.</summary>
    public HashSet<string> TideFinds { get; set; } = [];

    /// <summary>Gets or sets the old machines of the Aurel anyone has sketched.</summary>
    public HashSet<string> Studies { get; set; } = [];

    /// <summary>Gets or sets the great works that stand.</summary>
    public HashSet<string> Works { get; set; } = [];

    /// <summary>Gets or sets the steam vehicles that have been built.</summary>
    public HashSet<string> Vehicles { get; set; } = [];

    /// <summary>Gets or sets the paints bought for the vehicles, each as "vehicle:paint".</summary>
    public HashSet<string> Liveries { get; set; } = [];

    /// <summary>Gets or sets the great work or vehicle being built, or empty when none is.</summary>
    public string Underway { get; set; } = "";

    /// <summary>Gets or sets the day the work being built is finished.</summary>
    public int UnderwayDue { get; set; }

    /// <summary>Gets or sets the course the airship flies.</summary>
    public string Voyage { get; set; } = "cities";

    /// <summary>Gets a value indicating whether the boiler house warms the fields, so that no crop out of doors minds the season.</summary>
    [JsonIgnore]
    public bool Heated => Works.Contains("boiler");

    /// <summary>Gets or sets the dishes anyone has cooked at least once, by item.</summary>
    public HashSet<string> Dishes { get; set; } = [];

    /// <summary>Gets or sets the pictures anyone has painted at least once, by item.</summary>
    public HashSet<string> Paintings { get; set; } = [];

    /// <summary>Gets or sets the named arrangements anyone has made in a vase.</summary>
    public HashSet<string> Arrangements { get; set; } = [];

    /// <summary>Gets or sets the shapes anyone has made out in the sky.</summary>
    public HashSet<string> Daydreams { get; set; } = [];

    /// <summary>Gets or sets the part of which day the waters were last stirred for.</summary>
    public int ShoalSpan { get; set; }

    /// <summary>Gets or sets the day on which birds have been coming to feeders, counted in <see cref="BirdVisits" />.</summary>
    public int BirdDay { get; set; }

    /// <summary>Gets or sets the part of that day in which they have been coming.</summary>
    public DayPhase BirdPhase { get; set; }

    /// <summary>Gets or sets how many birds have come to feeders in <see cref="BirdPhase" /> of <see cref="BirdDay" />.</summary>
    public int BirdVisits { get; set; }

    /// <summary>Gets or sets the kinds of insect netted at least once.</summary>
    public HashSet<string> Insects { get; set; } = [];

    /// <summary>Gets or sets the kinds of fish landed at least once.</summary>
    public HashSet<string> Fish { get; set; } = [];

    /// <summary>Gets or sets the longest of each kind of fish landed so far.</summary>
    public Dictionary<string, FishRecord> Records { get; set; } = [];

    /// <summary>Gets or sets the trade run that is away, or null.</summary>
    public ExpeditionState? Expedition { get; set; }

    /// <summary>Gets or sets the cross-bred flowers raised at least once.</summary>
    public HashSet<string> Hybrids { get; set; } = [];

    /// <summary>Gets or sets the flowers that have gone into a flower press, which the whole settlement's flower book shows.</summary>
    public HashSet<string> Pressed { get; set; } = [];

    /// <summary>Gets or sets the brews discovered, which the whole settlement's brew book shows.</summary>
    public HashSet<string> Brews { get; set; } = [];

    /// <summary>Gets or sets what each villager has taught the settlement in their events, as the home level they had at the time, plus one; a villager not listed has taught nothing, and what they taught is known to every player.</summary>
    public Dictionary<string, int> Lessons { get; set; } = [];

    /// <summary>Gets or sets the entries of the valley's lore that have been found, by identifier, shared by everyone.</summary>
    public HashSet<string> Lore { get; set; } = [];

    /// <summary>Gets or sets the recipes a villager's story has taught, by the item they make, shared by everyone.</summary>
    public HashSet<string> Taught { get; set; } = [];

    /// <summary>Gets or sets the wares a villager's story has put on their shelf, as the villager and the item joined by a colon.</summary>
    public HashSet<string> Stocked { get; set; } = [];

    /// <summary>Gets or sets the villagers whose personal story someone has seen to its end.</summary>
    public HashSet<string> Told { get; set; } = [];

    /// <summary>Gets or sets the songs the settlement has learned, by identifier.</summary>
    public HashSet<string> Songs { get; set; } = [];

    /// <summary>Gets or sets the colours of dye made at least once, which every farmer may then wear.</summary>
    public HashSet<string> Dyes { get; set; } = [];

    /// <summary>Gets or sets the tailor's commission pinned up for the sewing circle, or null.</summary>
    public CommissionState? Commission { get; set; }

    /// <summary>Gets or sets the mixes that have been tried and made only murk.</summary>
    public HashSet<string> Murk { get; set; } = [];

    /// <summary>Gets or sets the ten minute span of the clock the cauldrons last boiled in, counted across days.</summary>
    public int BrewSpan { get; set; }

    /// <summary>Gets or sets the shrine's boons that have been won.</summary>
    public HashSet<string> Boons { get; set; } = [];

    /// <summary>Gets or sets how many pages of the founders' journal have been found.</summary>
    public int Pages { get; set; }

    /// <summary>Gets or sets the children of the married farmers.</summary>
    public List<ChildState> Children { get; set; } = [];

    /// <summary>Gets or sets the monster tallies already rewarded.</summary>
    public HashSet<string> Hunted { get; set; } = [];

    /// <summary>Gets or sets which AI the stored sessions belong to.</summary>
    public string AiSignature { get; set; } = "";

    /// <summary>Gets or sets the last day the storyteller planned.</summary>
    public int PlannedDay { get; set; }

    /// <summary>Gets or sets the AI session that directs the world.</summary>
    public string? DirectorSessionId { get; set; }

    /// <summary>Gets the presents on their way by post.</summary>
    public List<ParcelState> Parcels { get; set; } = [];

    /// <summary>Gets the season.</summary>
    [JsonIgnore]
    public Season Season => (Season)((Day - 1) / 28 % 4);

    /// <summary>Gets how much of the moon shows tonight, in a cycle of eight days.</summary>
    [JsonIgnore]
    public MoonPhase Moon => (MoonPhase)(Day % 8);

    /// <summary>Gets how much of the moon will show tomorrow night.</summary>
    [JsonIgnore]
    public MoonPhase MoonTomorrow => (MoonPhase)((Day + 1) % 8);

    /// <summary>Gets a sentence about tonight's moon and tomorrow's.</summary>
    [JsonIgnore]
    public string MoonNews => $"The moon is {Moon.Label} tonight, and will be {MoonTomorrow.Label} tomorrow.";

    /// <summary>Gets a sentence about where the year stands and the next festival.</summary>
    [JsonIgnore]
    public string CalendarNews
    {
        get
        {
            for (int ahead = 0; ahead <= 112; ahead++)
            {
                int day = Day + ahead;
                string? festival = ((Season)((day - 1) / 28 % 4)).FestivalOn(((day - 1) % 28) + 1);

                if (festival is not null)
                {
                    string when = ahead == 0 ? "today" : ahead == 1 ? "tomorrow" : $"in {ahead} days";
                    return $"It is {Season} {DayOfSeason}, year {Year}. The {festival} is {when}.";
                }
            }

            return $"It is {Season} {DayOfSeason}, year {Year}.";
        }
    }

    /// <summary>Gets the day within the season, from 1.</summary>
    [JsonIgnore]
    public int DayOfSeason => ((Day - 1) % 28) + 1;

    /// <summary>Gets a value indicating whether the day is the season's Anglers' Cup.</summary>
    [JsonIgnore]
    public bool IsCupDay => DayOfSeason == 7;

    /// <summary>Gets a value indicating whether the Valley Show judges the pedestals tonight.</summary>
    [JsonIgnore]
    public bool IsShowDay => DayOfSeason % 7 == 0;

    /// <summary>Gets or sets what stood on show when the Valley Show last judged.</summary>
    public List<string> Shown { get; set; } = [];

    /// <summary>Gets or sets the lost books found for the settlement's library.</summary>
    public HashSet<string> Books { get; set; } = [];

    /// <summary>Gets or sets the kinds of hiding place a neighbor has been found at.</summary>
    public HashSet<string> HidingPlaces { get; set; } = [];

    /// <summary>Gets today's festival when it is one the calendar holds, rather than one the storyteller declared.</summary>
    [JsonIgnore]
    public string? Holiday => Festival.Length > 0 && Festival == Season.FestivalOn(DayOfSeason) ? Festival : null;

    /// <summary>Gets the year, from 1.</summary>
    [JsonIgnore]
    public int Year => ((Day - 1) / 112) + 1;

    /// <summary>Works out the wind of a day from its weather: storms blow a gale, wet and snowy days are calm, and a clear day is breezy about two times in five, fixed by the world's seed.</summary>
    /// <param name="day">The day.</param>
    /// <param name="weather">Its weather.</param>
    /// <returns>The wind.</returns>
    public Wind WindOn(int day, Weather weather)
        => weather switch
        {
            Weather.Storm => Wind.Gale,
            Weather.Sunny => new Random(unchecked((Seed * 104729) + (day * 7919) + 61)).Next(5) < 2 ? Wind.Breezy : Wind.Calm,
            _ => Wind.Calm,
        };

    /// <summary>Gets what something sells for, with the market and the shrine's favor.</summary>
    /// <param name="price">The plain price.</param>
    /// <returns>The price paid.</returns>
    public int SaleOf(int price)
        => price * (100 + (Projects.Contains("market") ? 15 : 0) + (Boons.Contains("plenty") ? 10 : 0)) / 100;

    /// <summary>Writes a day as the calendar shows it.</summary>
    /// <param name="day">The day, counted from 1.</param>
    /// <returns>The season and day, with the year after the first.</returns>
    public string Date(int day)
        => $"{(Season)((day - 1) / 28 % 4)} {((day - 1) % 28) + 1}{(day > 112 ? $", year {((day - 1) / 112) + 1}" : "")}";

    /// <summary>Reads a running total.</summary>
    /// <param name="key">The total.</param>
    /// <returns>The value, or zero.</returns>
    public int Total(string key)
        => Totals.GetValueOrDefault(key);

    /// <summary>Adds to a running total, and for the five kinds of work the Almanac asks after, tallies the season it was done in.</summary>
    /// <param name="key">The total.</param>
    /// <param name="amount">The amount.</param>
    public void Count(string key, int amount = 1)
    {
        int before = Total(key);
        Totals[key] = before + amount;

        if (key is not ("harvest" or "fish" or "forage" or "slain" or "sold"))
        {
            return;
        }

        string season = $"almanac_{key}_{(int)Season}";
        int seasonal = Total(season);
        Totals[season] = seasonal + amount;

        if (seasonal < 10 && seasonal + amount >= 10)
        {
            Count($"almanac_{key}");

            if (Total($"almanac_{key}") == 4)
            {
                Count("almanac");
            }
        }
    }

    /// <summary>Adds a line to the town's chronicle, which keeps the newest three hundred.</summary>
    /// <param name="kind">What kind of thing it was.</param>
    /// <param name="text">What happened.</param>
    public void Annal(string kind, string text)
    {
        Annals.Add(new AnnalEntry { Day = Day, Kind = kind, Text = text });

        if (Annals.Count > 300)
        {
            Annals.RemoveAt(0);
        }
    }

    /// <summary>Records something that happened, keeping the newest sixty.</summary>
    /// <param name="entry">What happened.</param>
    public void Record(string entry)
    {
        Journal.Add($"{Date(Day)}: {entry}");

        if (Journal.Count > 60)
        {
            Journal.RemoveAt(0);
        }
    }
}

/// <summary>What the open market asks of the fields, a crop at a time.</summary>
internal static class WorldFactsExtensions
{
    extension(WorldFacts world)
    {
        /// <summary>Gets the week the world is in, counted from 0.</summary>
        public int Week => (world.Day - 1) / 7;

        /// <summary>Picks the crop the market calls for in a week: one that grows in that week's season and whose seed somebody sells, fixed by the world's seed so that it can be told ahead and planted for.</summary>
        /// <param name="catalog">The catalog.</param>
        /// <param name="week">The week, counted from 0.</param>
        /// <returns>The crop, or null before the market is built.</returns>
        public CropInfo? Called(ICatalog catalog, int week)
        {
            if (!world.Projects.Contains("market"))
            {
                return null;
            }

            Season season = (Season)(week / 4 % 4);
            HashSet<string> sold = [.. catalog.Villagers.SelectMany(villager => villager.Stock).Select(offer => offer.Item)];
            List<CropInfo> grown = [.. catalog.Crops.Values.Where(crop => !crop.IsHybrid && crop.Seasons.Contains(season) && sold.Contains(crop.Id + "_seeds")).OrderBy(crop => crop.Id, StringComparer.Ordinal)];
            return grown.Count == 0 ? null : grown[new Random(unchecked((world.Seed * 48611) + (week * 7907) + 17)).Next(grown.Count)];
        }

        /// <summary>Gets how much more an item sells for because the market calls for it this week.</summary>
        /// <param name="catalog">The catalog.</param>
        /// <param name="item">The item.</param>
        /// <returns>The hundredths added to its price.</returns>
        public int CallPremium(ICatalog catalog, string item)
            => world.Called(catalog, world.Week)?.Id == item ? 50 : 0;
    }
}
