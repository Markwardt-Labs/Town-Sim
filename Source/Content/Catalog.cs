namespace Markwardt.TownSim;

/// <summary>All of the game's fixed content.</summary>
internal partial interface ICatalog
{
    /// <summary>Gets every item by identifier.</summary>
    IReadOnlyDictionary<string, ItemInfo> Items { get; }

    /// <summary>Gets the flower wreaths, one for each season, which a neighbor will wear for the day.</summary>
    IReadOnlyList<string> Wreaths { get; }

    /// <summary>Gets how many stones can be balanced on a cairn's base.</summary>
    int CairnHeight { get; }

    /// <summary>Gets how many fireworks lit on Lantern Night bring on the show.</summary>
    int ShowRockets { get; }

    /// <summary>Gets how many minutes of the day pass in a second of the world running: 0.8, so that morning gives way to evening in fifteen minutes.</summary>
    float ClockPace { get; }

    /// <summary>Gets the minute of the day, 11 pm, where the clock stops in the evening until the farmers sleep.</summary>
    int ClockCap { get; }

    /// <summary>Gets what it costs to send a present by post.</summary>
    int Postage { get; }

    /// <summary>Gets what the courier charges to carry a pack of goods to another farmer.</summary>
    int Freight { get; }

    /// <summary>Gets the items that are drunk rather than eaten.</summary>
    IReadOnlySet<string> Drinks { get; }

    /// <summary>Gets every crop by identifier.</summary>
    IReadOnlyDictionary<string, CropInfo> Crops { get; }

    /// <summary>Gets the crafting recipes.</summary>
    IReadOnlyList<RecipeInfo> Recipes { get; }

    /// <summary>Gets every villager, in the order they are expected to arrive.</summary>
    IReadOnlyList<VillagerInfo> Villagers { get; }

    /// <summary>Gets where each place of the outdoors lies in the map it is part of.</summary>
    IReadOnlyList<RegionInfo> Regions { get; }

    /// <summary>Gets the far-off landmarks seen past the edge of the land.</summary>
    IReadOnlyList<FarInfo> FarLandmarks { get; }

    /// <summary>Gets every fish.</summary>
    IReadOnlyList<FishInfo> Fish { get; }

    /// <summary>Gets every enemy by identifier.</summary>
    IReadOnlyDictionary<string, EnemyInfo> Enemies { get; }

    /// <summary>Gets what perks, great works, shared projects ("crew:" and the project) and buildings give, by their identifier.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<BonusInfo>> Bonuses { get; }

    /// <summary>Gets the sets of gear that give something more when worn together.</summary>
    IReadOnlyList<GearSet> GearSets { get; }

    /// <summary>Gets how far each kind of sprinkler reaches, in tiles.</summary>
    IReadOnlyDictionary<string, int> Sprinklers { get; }

    /// <summary>Gets the pots and nets that are set at the water's edge or in the water, and fill with catches.</summary>
    IReadOnlySet<string> Pots { get; }

    /// <summary>Gets how each fishing rod handles.</summary>
    IReadOnlyList<RodInfo> Rods { get; }

    /// <summary>Gets the sets of furniture that give the home something when enough of them stand in it.</summary>
    IReadOnlyList<FurnitureSet> FurnitureSets { get; }

    /// <summary>Gets the rooms that can be added to the home, a row for each level.</summary>
    IReadOnlyList<RoomInfo> Rooms { get; }

    /// <summary>Gets the placed things that are part of the house and cannot be taken up: the fixtures of its rooms.</summary>
    IReadOnlySet<string> Fixtures { get; }

    /// <summary>Gets what farm animals do when petted, in the character of their kind.</summary>
    IReadOnlyList<PetBark> AnimalBarks { get; }

    /// <summary>Gets what the blacksmith asks to reforge a tool.</summary>
    ReforgeInfo Reforging { get; }

    /// <summary>Gets how many places each kind of tank has.</summary>
    IReadOnlyDictionary<string, int> Tanks { get; }

    /// <summary>Gets the recipe cards, by the item, with the recipe each teaches.</summary>
    IReadOnlyDictionary<string, string> Cards { get; }

    /// <summary>Gets where each recipe card is to be found, as the discovery list tells it.</summary>
    IReadOnlyDictionary<string, string> CardHints { get; }

    /// <summary>Gets the shared building projects.</summary>
    IReadOnlyList<ProjectInfo> Projects { get; }

    /// <summary>Gets the sides of the town's reputation.</summary>
    IReadOnlyList<StandingInfo> Standings { get; }

    /// <summary>Gets what each level of the town's reputation opens.</summary>
    IReadOnlyList<UnlockInfo> Unlocks { get; }

    /// <summary>Gets what the buildings of the town's growth are for.</summary>
    IReadOnlyList<CivicInfo> Civics { get; }

    /// <summary>Gets the happenings that take in the whole town.</summary>
    IReadOnlyList<TownEventInfo> TownEvents { get; }

    /// <summary>Gets the ground cleared beside the settlement for the town's growth, as the column, row, width and height in the settlement's coordinates.</summary>
    IReadOnlyList<(int X, int Y, int Width, int Height)> TownGrounds { get; }

    /// <summary>Gets the doors of the neighbors who come as the town grows, in the settlement's coordinates.</summary>
    IReadOnlyDictionary<string, (int X, int Y)> TownDoors { get; }

    /// <summary>Works out the points of one side of the town's reputation.</summary>
    /// <param name="world">The world.</param>
    /// <param name="axis">The side.</param>
    /// <returns>The points.</returns>
    int StandingPoints(WorldFacts world, string axis);

    /// <summary>Works out the level of one side of the town's reputation.</summary>
    /// <param name="world">The world.</param>
    /// <param name="axis">The side.</param>
    /// <returns>The level, from 0.</returns>
    int StandingLevel(WorldFacts world, string axis);

    /// <summary>Tells whether the town's reputation has opened something.</summary>
    /// <param name="world">The world.</param>
    /// <param name="unlock">What it opens.</param>
    /// <returns>True when it has.</returns>
    bool Unlocked(WorldFacts world, string unlock);

    /// <summary>Works out how much cheaper rides are, as a percentage.</summary>
    /// <param name="world">The world.</param>
    /// <returns>The percentage.</returns>
    int FareOff(WorldFacts world);

    /// <summary>Works out how many more things the cart brings.</summary>
    /// <param name="world">The world.</param>
    /// <returns>The number.</returns>
    int ExtraWares(WorldFacts world);

    /// <summary>Finds what a building of the town's growth is for.</summary>
    /// <param name="id">The project.</param>
    /// <returns>Its use, or null for a project that is not one.</returns>
    CivicInfo? CivicOf(string id);

    /// <summary>Tells whether the town's reputation allows a building of its growth to be offered.</summary>
    /// <param name="world">The world.</param>
    /// <param name="project">The project.</param>
    /// <returns>True when it does, which a project with nothing asked does.</returns>
    bool CivicOpen(WorldFacts world, string project);

    /// <summary>Lists what a building of the town's growth has on its shelves now.</summary>
    /// <param name="world">The world.</param>
    /// <param name="project">The project.</param>
    /// <returns>The wares.</returns>
    IReadOnlyList<ShopItem> CivicShelves(WorldFacts world, string project);

    /// <summary>Lists what a neighbor who comes as the town grows needs to have happened, in the catalog's words for conditions.</summary>
    /// <param name="villager">The neighbor.</param>
    /// <returns>The conditions, or null for one who is not such a neighbor.</returns>
    IReadOnlyList<string>? ArrivalNeeds(string villager);

    /// <summary>Gets what each villager asks before moving in.</summary>
    IReadOnlyList<RecruitInfo> Recruits { get; }

    /// <summary>Gets the guided first steps, in order.</summary>
    IReadOnlyList<MissionInfo> Missions { get; }

    /// <summary>Gets the three levels a villager's home can be raised to.</summary>
    IReadOnlyList<UpgradeInfo> Upgrades { get; }

    /// <summary>Gets the favors villagers ask for, which open up the settlement and the world.</summary>
    IReadOnlyList<TaskInfo> Tasks { get; }

    /// <summary>Gets what each villager says around a task's event.</summary>
    IReadOnlyList<ChatInfo> Chats { get; }

    /// <summary>Gets how many neighbors have to live here before each tier of the board is listed, from the first.</summary>

    /// <summary>Gets the obstacles.</summary>
    IReadOnlyList<ObstacleInfo> Obstacles { get; }

    /// <summary>Gets the optional challenge areas, each shut until a way in is found.</summary>
    IReadOnlyList<ChallengeInfo> Challenges { get; }

    /// <summary>Gets the great works that can be built from what the Aurel left, in the order they can first be had.</summary>
    IReadOnlyList<WorkInfo> Works { get; }

    /// <summary>Gets the old machines that can be sketched in the Undervault, by floor.</summary>
    IReadOnlyList<StudyInfo> Studies { get; }

    /// <summary>Gets the steam vehicles that can be built once the great works stand, in the order they can first be had.</summary>
    IReadOnlyList<VehicleInfo> Vehicles { get; }

    /// <summary>Gets the coats the horse can be had in, the usual first.</summary>
    IReadOnlyList<PaintInfo> Coats { get; }

    /// <summary>Gets the paints a steam vehicle can be given, the works finish first.</summary>
    IReadOnlyList<PaintInfo> Liveries { get; }

    /// <summary>Gets the courses the airship can fly.</summary>
    IReadOnlyList<VoyageInfo> Voyages { get; }

    /// <summary>Gets every kind of farm animal by identifier.</summary>
    IReadOnlyDictionary<string, AnimalInfo> Animals { get; }

    /// <summary>Gets the colours of slime the hutch can keep, the wild ones first.</summary>
    IReadOnlyList<SlimeInfo> Slimes { get; }

    /// <summary>Gets what machines make.</summary>
    IReadOnlyList<MachineRecipe> Machines { get; }

    /// <summary>Gets the fruit trees by the fruit they bear.</summary>
    IReadOnlyDictionary<string, FruitInfo> Fruits { get; }

    /// <summary>Gets what can be toasted over a fire, and what each comes off it as.</summary>
    IReadOnlyDictionary<string, string> Roasts { get; }

    /// <summary>Gets the gems and artifacts that make up the collection.</summary>
    IReadOnlyList<string> Collectibles { get; }

    /// <summary>Gets the pieces of the collection that only come out of the Undervault, or home from it on the airship.</summary>
    IReadOnlyList<string> Curios { get; }

    /// <summary>Gets the achievements.</summary>
    IReadOnlyList<AchievementInfo> Achievements { get; }

    /// <summary>Gets the insects that can be netted.</summary>
    IReadOnlyList<CritterInfo> Critters { get; }

    /// <summary>Gets the birds that come to feeders, in the order they are listed.</summary>
    IReadOnlyList<BirdInfo> Birds { get; }

    /// <summary>Gets the creatures of the tide pools, in the order they are listed.</summary>
    IReadOnlyList<TideInfo> Tidelings { get; }

    /// <summary>Gets the shapes to be made out in the sky, in the order they are listed.</summary>
    IReadOnlyList<DaydreamInfo> Daydreams { get; }

    /// <summary>Gets the flowers and sprigs that can stand in a vase, by item.</summary>
    IReadOnlyDictionary<string, BloomInfo> Blooms { get; }

    /// <summary>Gets how many blooms each kind of vase holds, by item.</summary>
    IReadOnlyDictionary<string, int> Vases { get; }

    /// <summary>Gets the named arrangements, the finest first.</summary>
    IReadOnlyList<ArrangementInfo> Arrangements { get; }

    /// <summary>Gets the ornaments that can be given another look once set down, and how many looks each has.</summary>
    IReadOnlyDictionary<string, int> Looks { get; }

    /// <summary>Gets what anyone might say to a farmer for what they have with them.</summary>
    IReadOnlyList<HeldLine> HeldLines { get; }

    /// <summary>Gets what the shrine asks for.</summary>
    IReadOnlyList<OfferingInfo> Offerings { get; }

    /// <summary>Gets the ways a skill can be taken further.</summary>
    IReadOnlyList<PerkInfo> Perks { get; }

    /// <summary>Gets the favors villagers ask of friends.</summary>
    IReadOnlyList<ErrandInfo> Errands { get; }

    /// <summary>Gets what villagers say to a farmer who is hungry, running a meal's effect or ready for the far places.</summary>
    IReadOnlyList<HungerLine> HungerLines { get; }

    /// <summary>Gets what neighbors say only in one stretch of the clock.</summary>
    IReadOnlyList<HourLine> HourLines { get; }

    /// <summary>Gets what neighbors say about what they are doing, which suits any activity or one kind of them.</summary>
    IReadOnlyList<DoingLine> DoingLines { get; }

    /// <summary>Gets what neighbors say about those they are out with, which suits any activity or one kind of them.</summary>
    IReadOnlyList<DoingLine> CompanionLines { get; }

    /// <summary>Gets what particular pairs of neighbors say to one another while they spend a stretch of the day together.</summary>
    IReadOnlyList<PairBanter> Banter { get; }

    /// <summary>Gets what a villager can spend a stretch of the day on, alone or together.</summary>
    IReadOnlyList<ActivityInfo> Activities { get; }

    /// <summary>Gets what villagers like to do with a day.</summary>
    IReadOnlyList<HabitInfo> Habits { get; }

    /// <summary>Finds what a villager likes to do with a day.</summary>
    /// <param name="villager">The villager's identifier.</param>
    /// <returns>Their habits, or null when none are written for them.</returns>
    HabitInfo? Habit(string villager);

    /// <summary>Gets the dishes villagers ask friends for by the effect they give.</summary>
    IReadOnlyList<DishRequestInfo> DishRequests { get; }

    /// <summary>Gets the lost books of the library, in the order they are listed.</summary>
    IReadOnlyList<BookInfo> Books { get; }

    /// <summary>Gets every scene a villager plays out: their introduction, how well they come to know a player, and the end of each of their tasks.</summary>
    IReadOnlyList<PlayInfo> Plays { get; }

    /// <summary>Gets two other ways of wording each ask, keyed by the identifier of the scene whose wording they replace (villager_ask1 to villager_ask5).</summary>
    IReadOnlyDictionary<string, IReadOnlyList<string>> AskVariants { get; }

    /// <summary>Finds a scene.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns>The scene, or null.</returns>
    PlayInfo? Play(string id);

    /// <summary>Gets how well a villager can know a player, from a stranger up.</summary>
    IReadOnlyList<BondInfo> Bonds { get; }

    /// <summary>Gets what the villagers are to one another and the hours they keep.</summary>
    FolkCatalog Folk { get; }

    /// <summary>Gets the pages of the founders' journal, in order.</summary>
    IReadOnlyList<string> Pages { get; }

    /// <summary>Gets the monster tallies that earn a present.</summary>
    IReadOnlyList<HuntInfo> Hunts { get; }

    /// <summary>Gets what the caravan stall in the dunes sells.</summary>
    IReadOnlyList<ShopItem> Caravan { get; }

    /// <summary>Gets the ways a trade run can go.</summary>
    IReadOnlyList<RouteInfo> Routes { get; }

    /// <summary>Gets the floors the players' home can be laid with, the one it starts with first.</summary>
    IReadOnlyList<StyleInfo> Floors { get; }

    /// <summary>Gets the walls the players' home can be given, the one it starts with first.</summary>
    IReadOnlyList<StyleInfo> Walls { get; }

    /// <summary>Gets the colours the outside of the home can be painted, the first being as it was built.</summary>
    IReadOnlyList<StyleInfo> Paints { get; }

    /// <summary>Gets what each villager is like to have along for a day.</summary>
    IReadOnlyList<CompanionInfo> Companions { get; }

    /// <summary>Gets the neighbors who like a game of hide and seek.</summary>
    IReadOnlyList<HiderInfo> Hiders { get; }

    /// <summary>Gets the songs villagers teach, in the order they are learned.</summary>
    IReadOnlyList<SongInfo> Songs { get; }

    /// <summary>Gets the mixes a cauldron makes something of.</summary>
    IReadOnlyList<BrewInfo> Brews { get; }

    /// <summary>Gets the colours the dye vat makes, the common ones first.</summary>
    IReadOnlyList<DyeInfo> Dyes { get; }

    /// <summary>Gets the placed things that take a colour from a dye held against them.</summary>
    IReadOnlySet<string> Dyeable { get; }

    /// <summary>Gets how well known the tavern's supper can become, the lowest first.</summary>
    IReadOnlyList<SupperRankInfo> SupperRanks { get; }

    /// <summary>Gets the travellers who stop for supper.</summary>
    IReadOnlyList<SupperGuestInfo> SupperGuests { get; }

    /// <summary>Gets what the villagers say in their own voices and the stories they tell among themselves: the lines that fit a moment, the stories of several villagers, the notices, the festival acts, the letters and the review of the year.</summary>
    StoryCatalog Tales { get; }

    /// <summary>Gets the food nobody orders at supper, being physic rather than a dish.</summary>
    IReadOnlySet<string> NotSupper { get; }

    /// <summary>Gets what drifts on the water out of reach from the bank in each season, by the season's number.</summary>
    IReadOnlyList<IReadOnlyList<string>> DriftFinds { get; }

    /// <summary>Gets what can be picked up wild near home in each season, by the season's number.</summary>
    IReadOnlyList<IReadOnlyList<string>> ForageFinds { get; }

    /// <summary>Gets the ways gems can be set into tools.</summary>
    IReadOnlyList<EnchantInfo> Enchants { get; }

    /// <summary>Gets the thing each villager treasures and may lose.</summary>
    IReadOnlyList<KeepsakeInfo> Keepsakes { get; }

    /// <summary>Gets what each villager's child does to help once old enough.</summary>
    IReadOnlyList<ChoreInfo> Chores { get; }

    /// <summary>Gets the favors close friends do.</summary>
    IReadOnlyList<KindnessInfo> Kindnesses { get; }

    /// <summary>Gets what the headland's beacon can burn, and how much of each a night takes.</summary>
    IReadOnlyDictionary<string, int> Fuels { get; }

    /// <summary>Gets how the wild country round each place of the overworld and the isles is made, by the area's identifier.</summary>
    IReadOnlyDictionary<string, GrowthInfo> Growths { get; }

    /// <summary>Gets the landmarks laid in the wild country round each place, by area.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<LandmarkInfo>> Landmarks { get; }

    /// <summary>Gets the set pieces laid on the floors of the mine, the barrow, the Undervault and the sea cave, by the kind of floor.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<LandmarkInfo>> SetPieces { get; }

    /// <summary>Gets everything that may turn up on a random day.</summary>
    IReadOnlyList<HappeningInfo> Happenings { get; }

    /// <summary>Gets what the underground floors may be like on a given day.</summary>
    IReadOnlyList<DelveInfo> Delves { get; }

    /// <summary>Gets the rooms and conditions a single dungeon floor may have for a day.</summary>
    IReadOnlyList<FloorEventInfo> FloorEvents { get; }

    /// <summary>Gets the lesser lairs of the dungeons, whose masters leave a crafting drop rather than a trophy.</summary>
    IReadOnlyList<BossInfo> MiniBosses { get; }

    /// <summary>Gets the personal stories of the villagers, one each.</summary>
    IReadOnlyList<ArcInfo> Arcs { get; }

    /// <summary>Gets the pages of the valley's lore.</summary>
    IReadOnlyList<LoreInfo> Chronicle { get; }

    /// <summary>Gets the words cut into stone in the dungeons and the country.</summary>
    IReadOnlyList<InscriptionInfo> Inscriptions { get; }

    /// <summary>Gets what the worn pieces of gear do, by item.</summary>
    IReadOnlyDictionary<string, GearInfo> Gear { get; }

    /// <summary>Gets what the hermit of the deep floors sells.</summary>
    IReadOnlyList<ShopItem> HermitWares { get; }

    /// <summary>Gets the enemies that roam each area every day.</summary>
    IReadOnlyList<PopulationInfo> Populations { get; }

    /// <summary>Gets the dangerous islands that ships reach, in the order their ships can be built.</summary>
    IReadOnlyList<IslandInfo> Islands { get; }

    /// <summary>Gets the strata far down the mine, from the shallowest.</summary>
    IReadOnlyList<DepthInfo> Depths { get; }

    /// <summary>Gets the monsters of mine floors 1 to 19 by band of floors, with what each theme of floor adds.</summary>
    IReadOnlyList<MineTier> MineTiers { get; }

    /// <summary>Gets the named monsters that hold the far islands and the floors of the deep mine.</summary>
    IReadOnlyList<BossInfo> Bosses { get; }

    /// <summary>Gets the small one-day gatherings of the calendar, one a season, between the great festivals.</summary>
    IReadOnlyList<GatheringInfo> Gatherings { get; }

    /// <summary>Gets the natures a farm animal can have.</summary>
    IReadOnlyList<TemperamentInfo> Temperaments { get; }

    /// <summary>Gets the troubles that can strike the planted fields.</summary>
    IReadOnlyList<FarmTroubleInfo> FarmTroubles { get; }

    /// <summary>Gets the wild forage that sprouts by area and season.</summary>
    IReadOnlyList<GleaningInfo> Gleanings { get; }

    /// <summary>Gets the museum sets that pay out when completed.</summary>
    IReadOnlyList<CollectionSet> CollectionSets { get; }

    /// <summary>Gets the hidden places of the wild.</summary>
    IReadOnlyList<SecretInfo> Secrets { get; }

    /// <summary>Gets the wayfarers, strays, shrines and troubles of the open country.</summary>
    IReadOnlyList<EncounterInfo> Encounters { get; }

    /// <summary>Gets the events that run over two or three mornings.</summary>
    IReadOnlyList<EpisodeInfo> Episodes { get; }

    /// <summary>Gets the puzzles of the dungeons and the wild country.</summary>
    IReadOnlyList<PuzzleInfo> Puzzles { get; }

    /// <summary>Gets the travelling visitors who bring a cart on market-less days.</summary>
    IReadOnlyList<VisitorInfo> Visitors { get; }

    /// <summary>Gets the deeds two players do together.</summary>
    IReadOnlyList<DuoInfo> Duos { get; }

    /// <summary>Finds the visitor who comes on a day.</summary>
    /// <param name="day">The day number.</param>
    /// <returns>The visitor, or null when none comes.</returns>
    VisitorInfo? Visitor(int day);

    /// <summary>Gets the letters the authored storyteller writes as the settlement comes to stand a certain way.</summary>
    IReadOnlyList<RumorInfo> Rumors { get; }

    /// <summary>Finds a small gathering by the name the calendar gives it.</summary>
    /// <param name="name">The name, or null on a day with none.</param>
    /// <returns>The gathering, or null when the name is not one.</returns>
    GatheringInfo? Gathering(string? name);

    /// <summary>Gets the pool the week's bounties are drawn from.</summary>
    IReadOnlyList<BountyInfo> Bounties { get; }

    /// <summary>Gets the refits that raise the fleet, from the first.</summary>
    IReadOnlyList<RefitInfo> Refits { get; }

    /// <summary>Gets what can be met on the open sea.</summary>
    IReadOnlyList<SeaEventInfo> SeaEvents { get; }

    /// <summary>Gets what the merchant ship sells.</summary>
    IReadOnlyList<ShopItem> SeaWares { get; }

    /// <summary>Gets the roles a player can take in the crew.</summary>
    IReadOnlyList<RoleInfo> Roles { get; }

    /// <summary>Gets the shared projects that several players work at together.</summary>
    IReadOnlyList<CrewProjectInfo> CrewProjects { get; }

    /// <summary>Gets where ferries and caravans stop.</summary>
    IReadOnlyList<StopInfo> Stops { get; }

    /// <summary>Gets what the stalls at the far stops sell, by stop.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<ShopItem>> Stalls { get; }

    /// <summary>Gets the ways across the land that the seasons and the weather change.</summary>
    IReadOnlyList<PassageInfo> Passages { get; }

    /// <summary>Gets the trophy each mythril tool is made with, by the tool it is made from.</summary>
    IReadOnlyDictionary<string, string> Trophies { get; }

    /// <summary>Gets where the finer materials come from when trees are felled and rocks are broken.</summary>
    IReadOnlyList<SourceInfo> Sources { get; }

    /// <summary>Gets the kind of country each area where trees grow wild is, by the area's identifier.</summary>
    IReadOnlyDictionary<string, BiomeInfo> Biomes { get; }

    /// <summary>Gets what anyone might say about the weather, while it lasts.</summary>
    IReadOnlyList<WeatherLine> WeatherLines { get; }

    /// <summary>Gets what neighbors call out to a player who comes near with something outstanding between them, by the kind of business.</summary>
    IReadOnlyDictionary<string, IReadOnlyList<string>> Callouts { get; }

    /// <summary>Gets what neighbors say over a lantern on Lantern Night, and over a wish made on the water.</summary>
    IReadOnlyList<string> LanternLines { get; }

    /// <summary>Gets the rubbish that comes up on a line in place of a fish.</summary>
    IReadOnlyList<string> Junk { get; }

    /// <summary>Gets what may lie to be kept at the foot of a rainbow, each with a picture of its own there.</summary>
    IReadOnlyList<string> RainbowFinds { get; }

    /// <summary>Gets what a fairy ring may leave at a dancer's feet, in each season that rings come up in.</summary>
    IReadOnlyDictionary<Season, IReadOnlyList<string>> RingFavors { get; }

    /// <summary>Gets what a guided ship may leave on the coast, none of which fetches anything worth the trouble.</summary>
    IReadOnlyList<Present> ShipGifts { get; }

    /// <summary>Gets the deeds that earn a sunpetal.</summary>
    IReadOnlyList<PetalInfo> Petals { get; }

    /// <summary>Gets the kinds of pet, in the order the kennel offers them.</summary>
    IReadOnlyList<PetInfo> Pets { get; }

    /// <summary>Gets the neighbors who fish in the Anglers' Cup.</summary>
    IReadOnlyList<AnglerInfo> Anglers { get; }

    /// <summary>Gets the notes that come up in bottles, in the order they are read.</summary>
    IReadOnlyList<BottleInfo> Bottles { get; }

    /// <summary>Gets the views that can be painted, in the order the journal lists them.</summary>
    IReadOnlyList<ViewInfo> Views { get; }

    /// <summary>Gets every picture that can be painted, by the item it is.</summary>
    IReadOnlyDictionary<string, PaintingInfo> Paintings { get; }

    /// <summary>Finds a villager.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns>The villager, or null.</returns>
    VillagerInfo? Villager(string id);

    /// <summary>Finds a favor a villager asks for.</summary>
    /// <param name="id">The identifier.</param>
    /// <returns>The favor, or null.</returns>
    TaskInfo? Task(string id);

    /// <summary>Finds where a place was laid out.</summary>
    /// <param name="area">The identifier of the area.</param>
    /// <returns>The region, or null for an area that fills a map of its own.</returns>
    RegionInfo? Region(string area);

    /// <summary>Gets the tile where one comes in from another place, given in the coordinates the place was authored in: a tile within three of an edge is carried out to the same edge of the whole area, wild country and all.</summary>
    /// <param name="area">The identifier of the area.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The tile on the map the area is part of.</returns>
    Cell Entry(string area, int x, int y);

    /// <summary>Gets a tile of a place, given in the coordinates the place was authored in.</summary>
    /// <param name="area">The identifier of the area.</param>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The tile on the map the area is part of; the same tile for an area that fills a map.</returns>
    Cell Spot(string area, int x, int y);

    /// <summary>Gets the identifier of the map an area is part of.</summary>
    /// <param name="area">The identifier of the area.</param>
    /// <returns>The map; the area's own identifier for one that fills a map.</returns>
    string MapOf(string area);
}

/// <inheritdoc />
internal sealed partial class Catalog : ICatalog
{
    /// <summary>Builds the content tables.</summary>
    public Catalog()
    {
        Season[] spring = [Season.Spring];
        Season[] summer = [Season.Summer];
        Season[] fall = [Season.Fall];
        Season[] warm = [Season.Spring, Season.Summer, Season.Fall];
        Season[] all = [Season.Spring, Season.Summer, Season.Fall, Season.Winter];

        Crops = new CropInfo[]
        {
            new() { Id = "parsnip", Name = "Parsnip", Days = 3, Seasons = spring, SeedPrice = 20, Price = 40 },
            new() { Id = "potato", Name = "Potato", Days = 5, Seasons = spring, SeedPrice = 45, Price = 90 },
            new() { Id = "cauliflower", Name = "Cauliflower", Days = 8, Seasons = spring, SeedPrice = 80, Price = 190, Giant = true },
            new() { Id = "wheat", Name = "Wheat", Days = 4, Seasons = [Season.Summer, Season.Fall], SeedPrice = 15, Price = 35 },
            new() { Id = "strawberry", Name = "Strawberry", Days = 6, Regrow = 3, Seasons = spring, SeedPrice = 100, Price = 70 },
            new() { Id = "tomato", Name = "Tomato", Days = 7, Regrow = 3, Seasons = summer, SeedPrice = 60, Price = 65 },
            new() { Id = "blueberry", Name = "Blueberry", Days = 9, Regrow = 3, Seasons = summer, SeedPrice = 90, Price = 80 },
            new() { Id = "corn", Name = "Corn", Days = 8, Regrow = 4, Seasons = [Season.Summer, Season.Fall], SeedPrice = 100, Price = 75 },
            new() { Id = "pumpkin", Name = "Pumpkin", Days = 9, Seasons = fall, SeedPrice = 100, Price = 280, Giant = true },
            new() { Id = "winterroot", Name = "Winter Root", Days = 5, Seasons = [Season.Winter], SeedPrice = 40, Price = 100 },
            new() { Id = "radish", Name = "Radish", Days = 4, Seasons = spring, SeedPrice = 30, Price = 65 },
            new() { Id = "melon", Name = "Melon", Days = 10, Seasons = summer, SeedPrice = 90, Price = 250, Giant = true },
            new() { Id = "pepper", Name = "Pepper", Days = 5, Regrow = 3, Seasons = summer, SeedPrice = 50, Price = 45 },
            new() { Id = "eggplant", Name = "Eggplant", Days = 6, Regrow = 4, Seasons = fall, SeedPrice = 45, Price = 70 },
            new() { Id = "cranberry", Name = "Cranberry", Days = 7, Regrow = 3, Seasons = fall, SeedPrice = 120, Price = 60 },
            new() { Id = "grape", Name = "Grape", Days = 8, Regrow = 4, Seasons = fall, SeedPrice = 90, Price = 90 },
            new() { Id = "frost_cabbage", Name = "Frost Cabbage", Days = 7, Seasons = [Season.Winter], SeedPrice = 70, Price = 180 },
            new() { Id = "garlic", Name = "Garlic", Days = 4, Seasons = spring, SeedPrice = 40, Price = 85 },
            new() { Id = "carrot", Name = "Carrot", Days = 3, Seasons = spring, SeedPrice = 25, Price = 50 },
            new() { Id = "sunflower", Name = "Sunflower", Days = 8, Seasons = summer, SeedPrice = 110, Price = 140 },
            new() { Id = "onion", Name = "Onion", Days = 5, Seasons = summer, SeedPrice = 40, Price = 90 },
            new() { Id = "beet", Name = "Beet", Days = 6, Seasons = fall, SeedPrice = 55, Price = 130 },
            new() { Id = "kale", Name = "Kale", Days = 6, Seasons = [Season.Spring, Season.Fall], SeedPrice = 60, Price = 115 },
            new() { Id = "leek", Name = "Leek", Days = 6, Seasons = spring, SeedPrice = 50, Price = 110 },
            new() { Id = "zucchini", Name = "Zucchini", Days = 6, Regrow = 3, Seasons = summer, SeedPrice = 70, Price = 55 },
            new() { Id = "turnip", Name = "Turnip", Days = 4, Seasons = fall, SeedPrice = 30, Price = 70 },
            new() { Id = "coffee", Name = "Coffee", Days = 8, Regrow = 3, Seasons = [Season.Spring, Season.Summer], SeedPrice = 150, Price = 30 },
            new() { Id = "hops", Name = "Hops", Days = 8, Regrow = 2, Seasons = summer, SeedPrice = 80, Price = 40 },
            new() { Id = "tulip", Name = "Tulip", Days = 4, Seasons = spring, SeedPrice = 30, Price = 65 },
            new() { Id = "lavender", Name = "Lavender", Days = 7, Regrow = 4, Seasons = summer, SeedPrice = 90, Price = 55 },
            new() { Id = "rice", Name = "Rice", Days = 5, Seasons = [Season.Spring, Season.Summer], SeedPrice = 35, Price = 60 },
            new() { Id = "sunfruit", Name = "Sunfruit", Days = 12, Seasons = summer, SeedPrice = 200, Price = 450 },
            new() { Id = "oats", Name = "Oats", Days = 4, Seasons = spring, SeedPrice = 20, Price = 40 },
            new() { Id = "cucumber", Name = "Cucumber", Days = 6, Regrow = 3, Seasons = summer, SeedPrice = 55, Price = 55 },
            new() { Id = "yam", Name = "Yam", Days = 7, Seasons = fall, SeedPrice = 65, Price = 145 },
            new() { Id = "rye", Name = "Rye", Days = 6, Seasons = [Season.Winter], SeedPrice = 35, Price = 70 },
            new() { Id = "poppy", Name = "Poppy", Days = 5, Seasons = [Season.Spring, Season.Summer], SeedPrice = 40, Price = 75 },
            new() { Id = "aster", Name = "Aster", Days = 6, Seasons = [Season.Summer, Season.Fall], SeedPrice = 50, Price = 95 },
            new() { Id = "pansy", Name = "Pansy", Days = 5, Seasons = [Season.Fall, Season.Winter], SeedPrice = 45, Price = 80 },
            new() { Id = "snow_pea", Name = "Snow Pea", Days = 6, Regrow = 3, Seasons = [Season.Winter], SeedPrice = 80, Price = 55 },
            new() { Id = "saffron", Name = "Saffron", Days = 8, Seasons = [Season.Fall, Season.Winter], SeedPrice = 80, Price = 200 },
            new() { Id = "artichoke", Name = "Artichoke", Days = 8, Regrow = 4, Seasons = fall, SeedPrice = 90, Price = 85 },
            new() { Id = "lettuce", Name = "Lettuce", Days = 4, Seasons = spring, SeedPrice = 35, Price = 75 },
            new() { Id = "asparagus", Name = "Asparagus", Days = 9, Regrow = 4, Seasons = spring, SeedPrice = 90, Price = 75 },
            new() { Id = "raspberry", Name = "Raspberry", Days = 9, Regrow = 3, Seasons = summer, SeedPrice = 110, Price = 70 },
            new() { Id = "brussels_sprout", Name = "Brussels Sprouts", Days = 7, Regrow = 3, Seasons = [Season.Winter], SeedPrice = 75, Price = 70 },
            new() { Id = "broccoli", Name = "Broccoli", Days = 7, Regrow = 4, Seasons = fall, SeedPrice = 70, Price = 80 },
            // No shop sells the seed of these three: the airship brings it home from the Spice Isles.
            new() { Id = "sky_melon", Name = "Sky Melon", Days = 9, Seasons = summer, SeedPrice = 200, Price = 420 },
            new() { Id = "ember_chili", Name = "Ember Chili", Days = 7, Regrow = 3, Seasons = [Season.Summer, Season.Fall], SeedPrice = 200, Price = 115 },
            new() { Id = "silver_bean", Name = "Silver Bean", Days = 6, Regrow = 3, Seasons = spring, SeedPrice = 160, Price = 100 },
            new() { Id = "gear_gourd", Name = "Gear Gourd", Days = 8, Seasons = fall, SeedPrice = 90, Price = 210 },
            new() { Id = "salt_rice", Name = "Salt Rice", Days = 6, Regrow = 3, Seasons = [Season.Spring, Season.Summer], SeedPrice = 90, Price = 120 },
            new() { Id = "ember_pepper", Name = "Ember Pepper", Days = 7, Regrow = 3, Seasons = [Season.Summer, Season.Fall], SeedPrice = 110, Price = 150 },
            new() { Id = "frost_turnip", Name = "Frost Turnip", Days = 5, Seasons = [Season.Winter], SeedPrice = 80, Price = 170 },
            new() { Id = "glimmerberry", Name = "Glimmerberry", Days = 8, Regrow = 3, Seasons = [Season.Winter], SeedPrice = 120, Price = 65 },
            // Cross-bred flowers come up ripe where two others bloom side by side, and have no seed.
            new() { Id = "flame_tulip", Name = "Flame Tulip", Days = 5, Seasons = spring, SeedPrice = 0, Price = 220, Parents = ["tulip", "poppy"] },
            new() { Id = "dusk_sunflower", Name = "Dusk Sunflower", Days = 8, Seasons = summer, SeedPrice = 0, Price = 380, Parents = ["sunflower", "lavender"] },
            new() { Id = "star_poppy", Name = "Starburst Poppy", Days = 6, Seasons = summer, SeedPrice = 0, Price = 260, Parents = ["poppy", "aster"] },
            new() { Id = "moon_aster", Name = "Moonlit Aster", Days = 6, Seasons = fall, SeedPrice = 0, Price = 300, Parents = ["aster", "pansy"] },
        }.Concat(FarmCrops()).Concat(HarvestCrops()).Concat(GoodsCrops()).ToDictionary(crop => crop.Id);

        List<ItemInfo> items = [];
        void Add(string id, string name, ItemKind kind, int price = 0, int fill = 0, int health = 0, BuffKind buff = BuffKind.None, bool supply = false, bool award = false)
            => items.Add(new ItemInfo { Id = id, Name = name, Kind = kind, Price = price, Fill = fill, Health = health, Buffs = buff == BuffKind.None ? [] : [new(buff, 1)], IsSupply = supply, IsAward = award });

        (string Id, string Name)[] tools = [("hoe", "Hoe"), ("watering_can", "Watering Can"), ("axe", "Axe"), ("pickaxe", "Pickaxe"), ("rod", "Fishing Rod"), ("sword", "Sword")];

        foreach ((string id, string name) in tools)
        {
            Add(id, name, ItemKind.Tool);
            Add(id + "_1", "Copper " + name, ItemKind.Tool);
            Add(id + "_2", "Iron " + name, ItemKind.Tool);
            Add(id + "_3", "Gold " + name, ItemKind.Tool);
            Add(id + "_4", "Mythril " + name, ItemKind.Tool);
        }

        foreach (CropInfo crop in Crops.Values)
        {
            if (crop.HasSeed)
            {
                Add(crop.Id + "_seeds", crop.Name + " Seeds", ItemKind.Seed, crop.SeedPrice / 2);
            }

            Add(crop.Id, crop.Name, ItemKind.Produce, crop.Price, 60, 6);
        }

        Add("wood", "Wood", ItemKind.Resource, 2);
        Add("stone", "Stone", ItemKind.Resource, 2);
        Add("fiber", "Fiber", ItemKind.Resource, 1);
        Add("sap", "Sap", ItemKind.Resource, 2);
        Add("coal", "Coal", ItemKind.Resource, 15);
        Add("copper_ore", "Copper Ore", ItemKind.Resource, 5);
        Add("iron_ore", "Iron Ore", ItemKind.Resource, 10);
        Add("gold_ore", "Gold Ore", ItemKind.Resource, 25);
        Add("crystal", "Crystal", ItemKind.Resource, 80);
        Add("copper_bar", "Copper Bar", ItemKind.Resource, 60);
        Add("iron_bar", "Iron Bar", ItemKind.Resource, 120);
        Add("gold_bar", "Gold Bar", ItemKind.Resource, 250);
        Add("plank", "Plank", ItemKind.Resource, 8);
        Add("brick", "Brick", ItemKind.Resource, 10);
        Add("rope", "Rope", ItemKind.Resource, 12);
        Add("hardwood", "Hardwood", ItemKind.Resource, 24);
        Add("granite", "Granite", ItemKind.Resource, 14);
        Add("steel_bar", "Steel Bar", ItemKind.Resource, 260);
        Add("frost_bar", "Frost Bar", ItemKind.Resource, 420);
        Add("beam", "Beam", ItemKind.Resource, 40);
        Add("slab", "Slab", ItemKind.Resource, 28);
        Add("steel_plate", "Steel Plate", ItemKind.Resource, 700);
        Add("mythril_ore", "Mythril Ore", ItemKind.Resource, 110);
        Add("mythril_bar", "Mythril Bar", ItemKind.Resource, 1100);
        Add("mythril_plate", "Mythril Plate", ItemKind.Resource, 1800);
        Add("croc_hide", "Croc Hide", ItemKind.Resource, 70);
        Add("cinder_core", "Cinder Core", ItemKind.Resource, 260);
        Add("rime_shard", "Rime Shard", ItemKind.Resource, 190);
        Add("captains_spyglass", "Captain's Spyglass", ItemKind.Resource, 1400);
        Add("kraken_ink", "Kraken Ink", ItemKind.Resource, 600);
        Add("ghost_lantern", "Ghost Lantern", ItemKind.Resource, 700);
        Add("ship_in_bottle", "Ship in a Bottle", ItemKind.Resource, 1200);
        Add("croc_crown", "Croc King's Crown", ItemKind.Resource, 1500);
        Add("titan_heart", "Titan's Heart", ItemKind.Resource, 1900);
        Add("rime_crown", "Rime Tyrant's Crown", ItemKind.Resource, 2300);
        Add("colossus_core", "Colossus Core", ItemKind.Resource, 2000);
        Add("sentinel_eye", "Sentinel's Eye", ItemKind.Resource, 2200);
        Add("warden_sigil", "Warden's Sigil", ItemKind.Resource, 3200);
        Add("drake_fang", "Caldera Fang", ItemKind.Resource, 2400);
        Add("hoarfang_pelt", "Hoarfang's Pelt", ItemKind.Resource, 1800);
        Add("leviathan_tooth", "Leviathan Tooth", ItemKind.Resource, 3000);
        Add("frost_plate", "Frost Plate", ItemKind.Resource, 1100);
        Add("slime_gel", "Slime Gel", ItemKind.Resource, 8);
        Add("bat_wing", "Bat Wing", ItemKind.Resource, 15);
        Add("bone", "Bone", ItemKind.Resource, 18);
        Add("wisp_dust", "Wisp Dust", ItemKind.Resource, 40);
        Add("golem_core", "Golem Core", ItemKind.Resource, 600);
        Add("boar_hide", "Boar Hide", ItemKind.Resource, 30);
        Add("wild_mushroom", "Wild Mushroom", ItemKind.Forage, 40, 72, 8);
        Add("daffodil", "Daffodil", ItemKind.Forage, 30);
        Add("blackberry", "Blackberry", ItemKind.Forage, 20, 60, 6);
        Add("mint_herb", "Wild Mint", ItemKind.Forage, 35, 40, 5);
        Add("nettle", "Nettle Tops", ItemKind.Forage, 25);
        Add("elderflower", "Elderflower", ItemKind.Forage, 30);
        Add("rosehip", "Rosehip", ItemKind.Forage, 35, 48, 5);
        Add("spruce_tips", "Spruce Tips", ItemKind.Forage, 30, 32, 3);
        Add("glowcap", "Glowcap", ItemKind.Forage, 90, 80, 10);
        Add("snow_flower", "Snow Flower", ItemKind.Forage, 70);
        Add("watercress", "Watercress", ItemKind.Forage, 40, 48, 5);
        Add("water_lily", "Water Lily", ItemKind.Forage, 65);
        Add("water_chestnut", "Water Chestnut", ItemKind.Forage, 55, 60, 6);
        Add("sea_glass", "Sea Glass", ItemKind.Forage, 70);
        Add("rowboat", "Rowboat", ItemKind.Special, 100, supply: true);
        Add("shell", "River Shell", ItemKind.Forage, 25);
        Add("four_leaf_clover", "Four-Leaf Clover", ItemKind.Forage, 60);
        Add("sunfish", "Sunfish", ItemKind.Fish, 30, 40, 5);
        Add("carp", "Carp", ItemKind.Fish, 30, 40, 5);
        Add("trout", "Rainbow Trout", ItemKind.Fish, 65, 60, 8);
        Add("salmon", "Salmon", ItemKind.Fish, 75, 60, 8);
        Add("catfish", "Catfish", ItemKind.Fish, 120, 60, 8);
        Add("bass", "Bass", ItemKind.Fish, 90, 60, 8);
        Add("eel", "Eel", ItemKind.Fish, 85, 60, 8);
        Add("icefish", "Icefish", ItemKind.Fish, 100, 60, 8);
        Add("cave_fish", "Blind Cavefish", ItemKind.Fish, 140, 60, 8);
        Add("legend_fish", "Moonfin", ItemKind.Fish, 900, 160, 20);
        Add("old_boot", "Old Boot", ItemKind.Resource, 1);
        Add("tin_can", "Tin Can", ItemKind.Resource, 2);
        Add("driftwood", "Driftwood", ItemKind.Resource, 2);
        Add("odd_sock", "Odd Sock", ItemKind.Resource, 1);
        Add("rusty_key", "Rusty Key", ItemKind.Resource, 2);
        Add("cracked_plate", "Cracked Plate", ItemKind.Resource, 2);
        Add("tangled_line", "Tangled Line", ItemKind.Resource, 1);
        Add("bent_spoon", "Bent Spoon", ItemKind.Resource, 2);
        Add("tar_pitch", "Tar Pitch", ItemKind.Resource, 1);
        Add("oakum", "Oakum", ItemKind.Resource, 1);
        Add("cork_float", "Cork Float", ItemKind.Resource, 1);
        Add("recycling_machine", "Recycling Machine", ItemKind.Placeable, 40);
        Add("bread", "Bread", ItemKind.Food, 30, 180, 20);
        Add("berry_compote", "Berry Compote", ItemKind.Food, 60, 220, 25);
        Add("mint_tea", "Mint Tea", ItemKind.Food, 50, 160, 15);
        Add("forager_plate", "Forager's Plate", ItemKind.Food, 130, 360, 35);
        Add("mushroom_skewers", "Mushroom Skewers", ItemKind.Food, 120, 280, 25);
        Add("mushroom_soup", "Mushroom Soup", ItemKind.Food, 120, 360, 40, BuffKind.Miner);
        Add("fish_stew", "Fish Stew", ItemKind.Food, 160, 440, 50, BuffKind.Angler);
        Add("berry_tart", "Berry Tart", ItemKind.Food, 140, 320, 30, BuffKind.Speed);
        Add("watercress_soup", "Watercress Soup", ItemKind.Food, 220, 280, 30);
        Add("chestnut_dumplings", "Chestnut Dumplings", ItemKind.Food, 160, 340, 35, BuffKind.Speed);
        Add("salad", "Spring Salad", ItemKind.Food, 90, 240, 30);
        Add("pumpkin_pie", "Pumpkin Pie", ItemKind.Food, 450, 600, 70, BuffKind.Might);
        Add("health_potion", "Health Potion", ItemKind.Food, 80, 0, 75);
        Add("vigor_tonic", "Vigor Tonic", ItemKind.Food, 80, 480, 0, BuffKind.Vigor);
        Add("fence", "Fence", ItemKind.Placeable, 2);
        Add("chest", "Chest", ItemKind.Placeable, 10);
        Add("sprinkler", "Sprinkler", ItemKind.Placeable, 40);
        Add("scarecrow", "Scarecrow", ItemKind.Placeable, 30);
        Add("furnace", "Furnace", ItemKind.Placeable, 20);
        Add("workbench", "Workbench", ItemKind.Placeable, 10);
        Add("game_table", "Game Table", ItemKind.Placeable, 40);
        Add("torch", "Lamp Torch", ItemKind.Placeable, 3);
        Add("path_stone", "Stone Path", ItemKind.Placeable, 1);
        Add("bench", "Bench", ItemKind.Placeable, 20);
        Add("flower_pot", "Flower Pot", ItemKind.Placeable, 15);
        Add("campfire", "Campfire", ItemKind.Placeable, 5);
        Add("bouquet", "Bouquet", ItemKind.Special, 50);
        Add("keg", "Keg", ItemKind.Placeable, 40);
        Add("preserves_jar", "Preserves Jar", ItemKind.Placeable, 40);
        Add("cheese_press", "Cheese Press", ItemKind.Placeable, 40);
        Add("mayo_maker", "Mayonnaise Churn", ItemKind.Placeable, 30);
        Add("loom", "Loom", ItemKind.Placeable, 50);
        Add("bee_house", "Bee House", ItemKind.Placeable, 40);
        Add("bug_hotel", "Bug Hotel", ItemKind.Placeable, 40);
        Add("salvage_sorter", "Salvage Sorter", ItemKind.Placeable, 120);
        Add("aether_condenser", "Aether Condenser", ItemKind.Placeable, 250);
        Add("sky_sorbet", "Sky Melon Sorbet", ItemKind.Food, 720, 680, 75, BuffKind.Speed);
        Add("ember_stew", "Ember Stew", ItemKind.Food, 640, 760, 90, BuffKind.Might);
        Add("silver_bake", "Silver Bean Bake", ItemKind.Food, 620, 720, 80, BuffKind.Miner);
        Add("gourd_soup", "Gear Gourd Soup", ItemKind.Food, 400, 600, 70, BuffKind.Miner);
        Add("glimmer_tart", "Glimmerberry Tart", ItemKind.Food, 420, 560, 60, BuffKind.Speed);
        Add("aurel_coin", "Aurel Coin", ItemKind.Artifact, 120);
        Add("glass_eye", "Automaton's Glass Eye", ItemKind.Artifact, 160);
        Add("tuning_fork", "Humming Fork", ItemKind.Artifact, 220);
        Add("windup_dancer", "Wind-up Dancer", ItemKind.Artifact, 280);
        Add("star_plate", "Etched Star Plate", ItemKind.Artifact, 400);
        Add("hay", "Hay", ItemKind.Special, 3, supply: true);
        Add("sweet_mash", "Sweet Mash", ItemKind.Special, 40, supply: true);
        Add("fertilizer", "Fertilizer", ItemKind.Special, 5, supply: true);
        Add("snowball", "Snowball", ItemKind.Special, supply: true);
        Add("wet_sand", "Wet Sand", ItemKind.Special, supply: true);

        Add("egg", "Egg", ItemKind.AnimalGood, 50, 60, 5);
        Add("large_egg", "Large Egg", ItemKind.AnimalGood, 95, 100, 10);
        Add("duck_egg", "Duck Egg", ItemKind.AnimalGood, 95, 100, 10);
        Add("milk", "Milk", ItemKind.AnimalGood, 125, 120, 12);
        Add("large_milk", "Large Milk", ItemKind.AnimalGood, 190, 180, 20);
        Add("wool", "Wool", ItemKind.AnimalGood, 340);

        Add("cheese", "Cheese", ItemKind.Artisan, 230, 240, 25);
        Add("mayonnaise", "Mayonnaise", ItemKind.Artisan, 150, 80, 8);
        Add("duck_mayonnaise", "Duck Mayonnaise", ItemKind.Artisan, 260, 120, 12);
        Add("cloth", "Cloth", ItemKind.Artisan, 480);
        Add("honey", "Honey", ItemKind.Artisan, 100, 120, 10);
        Add("ale", "Ale", ItemKind.Artisan, 150, 120, 0);

        Add("amethyst", "Amethyst", ItemKind.Gem, 100);
        Add("topaz", "Topaz", ItemKind.Gem, 90);
        Add("emerald", "Emerald", ItemKind.Gem, 250);
        Add("ruby", "Ruby", ItemKind.Gem, 300);
        Add("diamond", "Diamond", ItemKind.Gem, 750);
        Add("ancient_coin", "Ancient Coin", ItemKind.Artifact, 60);
        Add("clay_idol", "Clay Idol", ItemKind.Artifact, 120);
        Add("fossil", "Fossil", ItemKind.Artifact, 150);
        Add("silver_ring", "Silver Ring", ItemKind.Artifact, 180);
        Add("rune_tablet", "Rune Tablet", ItemKind.Artifact, 260);
        Add("old_compass", "Old Compass", ItemKind.Artifact, 200);
        Add("star_shard", "Star Shard", ItemKind.Gem, 120);
        Add("cloud_amber", "Cloud Amber", ItemKind.Forage, 180);
        Add("pearl", "Sea Pearl", ItemKind.Gem, 260);
        Add("doubloon", "Sunken Doubloon", ItemKind.Artifact, 220);
        foreach ((string id, string name, int price) in MoreRelics().Concat(MoreCurios()).Concat(SetRelics()))
        {
            Add(id, name, ItemKind.Artifact, price);
        }

        Collectibles = [.. items.Where(item => item.Kind is ItemKind.Gem or ItemKind.Artifact).Select(item => item.Id)];

        Add("pike", "Pike", ItemKind.Fish, 110, 60, 8);
        Add("perch", "Perch", ItemKind.Fish, 45, 40, 5);
        Add("bluegill", "Bluegill", ItemKind.Fish, 50, 40, 5);
        Add("walleye", "Walleye", ItemKind.Fish, 130, 60, 8);
        Add("flounder", "Flounder", ItemKind.Fish, 100, 60, 8);
        Add("grayling", "Grayling", ItemKind.Fish, 110, 60, 8);
        Add("glowfish", "Glowfish", ItemKind.Fish, 180, 80, 10);
        Add("sardine", "Sardine", ItemKind.Fish, 40, 40, 5);
        Add("mackerel", "Mackerel", ItemKind.Fish, 60, 40, 5);
        Add("tuna", "Tuna", ItemKind.Fish, 140, 80, 10);
        Add("pufferfish", "Pufferfish", ItemKind.Fish, 200, 0, 0);
        Add("octopus", "Octopus", ItemKind.Fish, 220, 80, 10);
        Add("snapper", "Red Snapper", ItemKind.Fish, 90, 60, 8);
        Add("hazelnut", "Hazelnut", ItemKind.Forage, 50, 80, 8);
        Add("holly", "Holly", ItemKind.Forage, 60);
        Add("coconut", "Coconut", ItemKind.Forage, 70, 120, 10);
        Add("coral", "Coral", ItemKind.Forage, 90);
        Add("seaweed", "Seaweed", ItemKind.Forage, 25, 40, 5);

        Add("omelet", "Omelet", ItemKind.Food, 240, 360, 40);
        Add("pancakes", "Honey Pancakes", ItemKind.Food, 220, 400, 40, BuffKind.Speed);
        Add("pizza", "Pizza", ItemKind.Food, 420, 600, 60);
        Add("fish_taco", "Fish Taco", ItemKind.Food, 300, 480, 55, BuffKind.Angler);
        Add("fruit_salad", "Fruit Salad", ItemKind.Food, 260, 440, 50, BuffKind.Speed);
        Add("lotus_dumplings", "Lotus Dumplings", ItemKind.Food, 165, 400, 45, BuffKind.Speed);
        Add("cloudberry_cream", "Cloudberry Cream", ItemKind.Food, 300, 520, 60, BuffKind.Angler);
        Add("marshmallow", "Marshmallow", ItemKind.Food, 10, 40, 4);
        Add("toasted_marshmallow", "Toasted Marshmallow", ItemKind.Food, 20, 140, 14);
        Add("roast_corn", "Roast Corn", ItemKind.Food, 100, 200, 22);
        Add("baked_potato", "Baked Potato", ItemKind.Food, 120, 220, 24);
        Add("mushroom_skewer", "Mushroom Skewer", ItemKind.Food, 55, 180, 20);
        Add("baked_apple", "Baked Apple", ItemKind.Food, 130, 200, 22);
        Add("spit_trout", "Trout on a Stick", ItemKind.Food, 85, 180, 20);
        Add("roast_hazelnuts", "Roast Hazelnuts", ItemKind.Food, 65, 160, 18);
        Roasts = new Dictionary<string, string>
        {
            ["marshmallow"] = "toasted_marshmallow",
            ["corn"] = "roast_corn",
            ["potato"] = "baked_potato",
            ["wild_mushroom"] = "mushroom_skewer",
            ["apple"] = "baked_apple",
            ["trout"] = "spit_trout",
            ["hazelnut"] = "roast_hazelnuts",
        };
        Add("cattail_fritters", "Cattail Fritters", ItemKind.Food, 115, 340, 35, BuffKind.Miner);
        Add("cress_sandwich", "Cress Sandwich", ItemKind.Food, 90, 360, 40, BuffKind.Speed);
        Add("clifftop_omelet", "Clifftop Omelet", ItemKind.Food, 260, 500, 55, BuffKind.Might);
        Add("hot_pot", "Hollow Hot Pot", ItemKind.Food, 140, 480, 60, BuffKind.Miner);
        Add("chowder", "Chowder", ItemKind.Food, 250, 520, 60, BuffKind.Miner);
        Add("cranberry_sauce", "Cranberry Sauce", ItemKind.Food, 200, 400, 40, BuffKind.Miner);
        Add("stuffed_pepper", "Stuffed Pepper", ItemKind.Food, 280, 480, 60, BuffKind.Might);
        Add("cheesecake", "Cheesecake", ItemKind.Food, 480, 680, 70, BuffKind.Might);

        Fruits = new FruitInfo[]
        {
            new() { Id = "cherry", Seasons = [Season.Spring] },
            new() { Id = "peach", Seasons = [Season.Summer] },
            new() { Id = "orange", Seasons = [Season.Summer] },
            new() { Id = "apple", Seasons = [Season.Fall] },
            new() { Id = "apricot", Seasons = [Season.Spring] },
            new() { Id = "plum", Seasons = [Season.Summer] },
            new() { Id = "pomegranate", Seasons = [Season.Fall] },
            new() { Id = "pear", Seasons = [Season.Fall] },
            new() { Id = "fig", Seasons = [Season.Summer] },
            new() { Id = "lemon", Seasons = [Season.Winter] },
            new() { Id = "olive", Seasons = [Season.Fall] },
            new() { Id = "tea", Seasons = [Season.Spring, Season.Summer, Season.Fall] },
            new() { Id = "lime", Seasons = [Season.Spring] },
            new() { Id = "mango", Seasons = [Season.Summer] },
            new() { Id = "dragonfruit", Seasons = [Season.Fall] },
            new() { Id = "ice_pear", Seasons = [Season.Winter] },
        }.ToDictionary(fruit => fruit.Id);

        foreach ((string id, string name, int price) in (ReadOnlySpan<(string, string, int)>)[("cherry", "Cherry", 80), ("peach", "Peach", 120), ("orange", "Orange", 100), ("apple", "Apple", 100), ("apricot", "Apricot", 90), ("plum", "Plum", 95), ("pomegranate", "Pomegranate", 140), ("lemon", "Lemon", 90), ("olive", "Olive", 85), ("pear", "Pear", 105), ("fig", "Fig", 115), ("lime", "Lime", 90), ("mango", "Mango", 130), ("dragonfruit", "Dragonfruit", 170), ("ice_pear", "Ice Pear", 150)])
        {
            Add(id, name, ItemKind.Produce, price, 100, 10);
            Add(id + "_sapling", name + " Sapling", ItemKind.Sapling, price * 3);
        }

        // Tea is a bush rather than a tree, and picked rather than eaten.
        Add("tea", "Tea Leaves", ItemKind.Produce, 40);
        Add("tea_sapling", "Tea Bush", ItemKind.Sapling, 120);
        Add("ratatouille", "Ratatouille", ItemKind.Food, 330, 560, 60);
        Add("mushroom_risotto", "Mushroom Risotto", ItemKind.Food, 580, 600, 60, BuffKind.Miner);
        Add("seafood_paella", "Seafood Paella", ItemKind.Food, 260, 560, 60, BuffKind.Angler);
        Add("blueberry_muffin", "Blueberry Muffin", ItemKind.Food, 130, 280, 25, BuffKind.Speed);
        Add("beet_salad", "Beet Salad", ItemKind.Food, 780, 520, 55, BuffKind.Might);
        Add("melon_sorbet", "Melon Sorbet", ItemKind.Food, 420, 480, 40);
        Add("nettle_soup", "Nettle Soup", ItemKind.Food, 170, 400, 40, BuffKind.Miner);
        Add("elderflower_cordial", "Elderflower Cordial", ItemKind.Food, 220, 320, 30, BuffKind.Speed);
        Add("rosehip_syrup", "Rosehip Syrup", ItemKind.Food, 210, 360, 45, BuffKind.Might);
        Add("spruce_tea", "Spruce Tea", ItemKind.Food, 160, 280, 30, BuffKind.Angler);
        Add("poached_pear", "Poached Pear", ItemKind.Food, 310, 440, 45, BuffKind.Angler);
        Add("fig_tart", "Fig Tart", ItemKind.Food, 520, 600, 60, BuffKind.Might);
        Add("olive_oil", "Olive Oil", ItemKind.Artisan, 260, 80, 8);
        Add("green_tea", "Green Tea", ItemKind.Food, 150, 200, 20, BuffKind.Speed);
        Add("lemonade", "Lemonade", ItemKind.Food, 290, 360, 30);
        Add("lemon_tart", "Lemon Tart", ItemKind.Food, 260, 400, 35, BuffKind.Angler);
        Add("bruschetta", "Bruschetta", ItemKind.Food, 420, 520, 55, BuffKind.Might);

        // Kegs and jars make a different good, with its own price, from each thing put in.
        List<MachineRecipe> machines = [];
        void Preserve(string input, string prefix, string suffix, string machine, int percent, int bonus, int days, int fill)
        {
            ItemInfo source = items.First(item => item.Id == input);
            Add($"{prefix}_{input}", $"{source.Name} {suffix}", ItemKind.Artisan, (source.Price * percent / 100) + bonus, fill, fill / 12);
            machines.Add(new MachineRecipe { Machine = machine, Input = input, Output = $"{prefix}_{input}", Days = days });
        }

        foreach (string fruit in (string[])["apple", "cherry", "peach", "orange", "strawberry", "blueberry", "cranberry", "grape", "melon", "blackberry", "apricot", "plum", "pomegranate", "sunfruit", "lemon", "raspberry", "pear", "fig", "sky_melon", "glimmerberry", .. FarmFruits, .. HarvestFruits])
        {
            Preserve(fruit, "wine", "Wine", "keg", 300, 0, 3, 120);
            Preserve(fruit, "jam", "Jam", "preserves_jar", 200, 50, 2, 160);
        }

        foreach (string vegetable in (string[])["salt_rice", "ember_pepper", "frost_turnip", "parsnip", "potato", "cauliflower", "tomato", "corn", "pumpkin", "radish", "pepper", "eggplant", "frost_cabbage", "winterroot", "garlic", "carrot", "onion", "beet", "kale", "cucumber", "yam", "leek", "zucchini", "turnip", "snow_pea", "artichoke", "lettuce", "asparagus", "broccoli", "brussels_sprout", "ember_chili", "silver_bean", "gear_gourd", .. FarmVegetables, .. HarvestVegetables])
        {
            Preserve(vegetable, "juice", "Juice", "keg", 225, 0, 2, 180);
            Preserve(vegetable, "pickles", "Pickles", "preserves_jar", 200, 50, 2, 120);
        }

        Add("cloudberry_jam", "Cloudberry Jam", ItemKind.Artisan, 170, 180, 15);

        machines.AddRange(
        [
            new() { Machine = "preserves_jar", Input = "cloudberry", Output = "cloudberry_jam", Days = 2 },
            new() { Machine = "keg", Input = "wheat", Output = "ale", Days = 2 },
            new() { Machine = "cheese_press", Input = "milk", Output = "cheese", Days = 1 },
            new() { Machine = "cheese_press", Input = "large_milk", Output = "cheese", Count = 2, Days = 1 },
            new() { Machine = "mayo_maker", Input = "egg", Output = "mayonnaise", Days = 1 },
            new() { Machine = "mayo_maker", Input = "large_egg", Output = "mayonnaise", Count = 2, Days = 1 },
            new() { Machine = "mayo_maker", Input = "duck_egg", Output = "duck_mayonnaise", Days = 1 },
            new() { Machine = "loom", Input = "wool", Output = "cloth", Days = 1 },
            new() { Machine = "bee_house", Output = "honey", Days = 3 },
            new() { Machine = "tapper", Output = "maple_syrup", Days = 4 },
            new() { Machine = "kiln", Input = "wood", InputCount = 10, Output = "coal", Days = 1 },
            new() { Machine = "kiln", Input = "clay", InputCount = 4, Output = "terracotta_tile", Count = 4, Days = 1 },
            new() { Machine = "sawmill", Input = "wood", InputCount = 20, Output = "plank", Count = 15, Days = 1 },
            new() { Machine = "sawmill", Input = "hardwood", InputCount = 10, Output = "beam", Count = 6, Days = 1 },
            new() { Machine = "potters_wheel", Input = "clay", InputCount = 3, Output = "clay_pot", Days = 1 },
            new() { Machine = "potters_wheel", Input = "kaolin", InputCount = 3, Output = "tea_set", Days = 2 },
        ]);

        Animals = new AnimalInfo[]
        {
            new() { Id = "chicken", Name = "Chicken", Home = "coop", Price = 400, Product = "egg", FineProduct = "large_egg", Days = 1, Call = "cluck", Treats = ["corn", "wheat"] },
            new() { Id = "duck", Name = "Duck", Home = "coop", Price = 700, Product = "duck_egg", Days = 2, Call = "quack", Treats = ["lettuce", "oats"] },
            new() { Id = "cow", Name = "Cow", Home = "barn", Price = 1200, Product = "milk", FineProduct = "large_milk", Days = 1, Call = "moo", Treats = ["apple", "turnip"] },
            new() { Id = "sheep", Name = "Sheep", Home = "barn", Price = 1800, Product = "wool", Days = 3, Call = "baa", Treats = ["kale", "parsnip"] },
            new() { Id = "rabbit", Name = "Rabbit", Home = "coop", Price = 900, Product = "angora", Days = 3, Call = "cluck", Treats = ["carrot", "lettuce"] },
            new() { Id = "goat", Name = "Goat", Home = "barn", Price = 1500, Product = "goat_milk", Days = 2, Call = "baa", Treats = ["beet", "broccoli"] },
            new() { Id = "pig", Name = "Pig", Home = "barn", Price = 3200, Product = "truffle", Days = 2, Roots = true, Call = "moo", Treats = ["yam", "acorn"] },
            new() { Id = "quail", Name = "Quail", Home = "coop", Price = 600, Product = "quail_egg", Days = 1, Call = "cluck", Treats = ["rice", "blueberry"] },
            new() { Id = "alpaca", Name = "Alpaca", Home = "barn", Price = 2600, Product = "fleece", Days = 3, Call = "baa", Treats = ["cucumber", "oats"] },
            new() { Id = "goose", Name = "Goose", Home = "coop", Price = 1500, Product = "goose_egg", Days = 2, Call = "honk", Treats = ["zucchini", "cranberry"] },
            new() { Id = "yak", Name = "Yak", Home = "barn", Price = 2800, Product = "yak_milk", Days = 2, Call = "grunt", Treats = ["rye", "pumpkin"] },
            new() { Id = "turkey", Name = "Turkey", Home = "coop", Price = 1800, Product = "turkey_egg", Days = 2, Call = "gobble", Treats = ["cranberry", "hazelnut"] },
        }.ToDictionary(animal => animal.Id);
        Add("lantern_pendant", "Lantern Pendant", ItemKind.Special, 500);
        Add("bait", "Bait", ItemKind.Special, 1, supply: true);
        Add("crab_pot", "Crab Pot", ItemKind.Placeable, 60);
        Add("seed_maker", "Seed Maker", ItemKind.Placeable, 60);
        Add("kiln", "Charcoal Kiln", ItemKind.Placeable, 50);
        Add("sawmill", "Sawmill", ItemKind.Placeable, 120);
        Add("fish_smoker", "Fish Smoker", ItemKind.Placeable, 70);
        Add("tapper", "Tapper", ItemKind.Placeable, 40);
        Add("flower_bed", "Flower Bed", ItemKind.Placeable, 15);
        Add("posy_jar", "Posy Jar", ItemKind.Placeable, 4);
        Add("flower_basket", "Flower Basket", ItemKind.Placeable, 10);
        Add("glazed_vase", "Glazed Vase", ItemKind.Placeable, 12);
        Add("hay_bale", "Hay Bale", ItemKind.Placeable, 8);
        Add("gnome", "Garden Gnome", ItemKind.Placeable, 40);
        Add("lamp_post", "Lamp Post", ItemKind.Placeable, 60);
        Add("bird_bath", "Bird Bath", ItemKind.Placeable, 30);
        Add("bird_feeder", "Bird Feeder", ItemKind.Placeable, 20);
        Add("birdseed", "Birdseed", ItemKind.Special, 4, supply: true);
        Add("feather", "Feather", ItemKind.Resource, 6);
        Add("gravel_path", "Gravel Path", ItemKind.Placeable, 1);
        Add("plank_path", "Plank Path", ItemKind.Placeable, 1);
        Add("brick_path", "Brick Path", ItemKind.Placeable, 2);
        Add("mossy_path", "Mossy Path", ItemKind.Placeable, 1);
        Add("picnic_blanket", "Picnic Blanket", ItemKind.Placeable, 8);
        Add("hedge", "Hedge", ItemKind.Placeable, 2);
        Add("flowering_hedge", "Flowering Hedge", ItemKind.Placeable, 10);
        Add("topiary", "Topiary", ItemKind.Placeable, 8);
        Add("stone_wall", "Stone Wall", ItemKind.Placeable, 3);
        Add("iron_fence", "Iron Fence", ItemKind.Placeable, 10);
        Add("stone_lantern", "Stone Lantern", ItemKind.Placeable, 30);
        Add("garden_arch", "Garden Arch", ItemKind.Placeable, 30);
        Add("sundial", "Sundial", ItemKind.Placeable, 50);
        Add("string_lights", "String Lights", ItemKind.Placeable, 6);
        Add("clay", "Clay", ItemKind.Resource, 3);
        Add("kaolin", "Kaolin", ItemKind.Resource, 6);
        Add("potters_wheel", "Potter's Wheel", ItemKind.Placeable, 60);
        Add("clay_pot", "Clay Pot", ItemKind.Placeable, 14);
        Add("garden_urn", "Garden Urn", ItemKind.Placeable, 40);
        Add("terracotta_tile", "Terracotta Tile", ItemKind.Placeable, 2);
        Add("tea_set", "Tea Set", ItemKind.Artisan, 90, 160, 14);
        Add("signpost", "Signpost", ItemKind.Placeable, 5);
        Add("race_post", "Starting Post", ItemKind.Placeable, 10);
        Add("pedestal", "Display Pedestal", ItemKind.Placeable, 20);
        Add("show_rosette", "Show Rosette", ItemKind.Placeable, 100, award: true);
        Add("racing_trophy", "Racing Trophy", ItemKind.Placeable, 100, award: true);
        Add("bomb", "Bomb", ItemKind.Special, 25, supply: true);

        Add("ruby_ring", "Ruby Ring", ItemKind.Ring, 420);
        Add("ember_ring", "Ember Ring", ItemKind.Ring, 800);
        Add("frost_ring", "Frost Ring", ItemKind.Ring, 900);
        Add("abyss_ring", "Abyss Ring", ItemKind.Ring, 1500);
        Add("leviathan_ring", "Leviathan Ring", ItemKind.Ring, 2200);
        Add("topaz_ring", "Topaz Ring", ItemKind.Ring, 150);
        Add("amethyst_ring", "Amethyst Ring", ItemKind.Ring, 160);
        Add("emerald_ring", "Emerald Ring", ItemKind.Ring, 360);
        Add("diamond_ring", "Diamond Ring", ItemKind.Ring, 950);

        Add("ember_shard", "Ember Shard", ItemKind.Resource, 90);
        Add("wyrm_scale", "Wyrm Scale", ItemKind.Resource, 900);
        Add("maple_syrup", "Maple Syrup", ItemKind.Artisan, 110, 80, 8);
        Add("crayfish", "Crayfish", ItemKind.Forage, 30, 60, 6);
        Add("mussel", "Mussel", ItemKind.Forage, 25, 40, 5);
        Add("snail", "Pond Snail", ItemKind.Forage, 20, 40, 5);
        Add("oyster", "Oyster", ItemKind.Forage, 45, 60, 8);
        Add("lobster", "Lobster", ItemKind.Forage, 110, 80, 10);

        Add("edelweiss", "Edelweiss", ItemKind.Forage, 90);
        Add("cloudberry", "Cloudberry", ItemKind.Forage, 60, 80, 8);

        // What grows and lies about on Skyholm.
        Add("skyberry", "Skyberry", ItemKind.Forage, 75, 88, 8);
        Add("cloud_cap", "Cloud Cap", ItemKind.Forage, 95, 72, 6);
        Add("drift_down", "Drift Down", ItemKind.Forage, 55);
        Add("skystone", "Skystone", ItemKind.Resource, 90);
        Add("cloud_minnow", "Cloud Minnow", ItemKind.Fish, 70, 40, 5);
        Add("glass_carp", "Glass Carp", ItemKind.Fish, 240, 80, 10);
        Add("sky_ray", "Sky Ray", ItemKind.Fish, 620, 140, 18);
        Add("skyberry_tart", "Skyberry Tart", ItemKind.Food, 360, 520, 55, BuffKind.Speed);
        Add("cloud_broth", "Cloud Cap Broth", ItemKind.Food, 440, 680, 75, BuffKind.Angler);
        Add("storm_bell", "Storm Bell", ItemKind.Placeable, 200);
        Add("cloud_globe", "Cloud Globe", ItemKind.Placeable, 220);
        Add("windsock", "Windsock", ItemKind.Placeable, 150);
        Add("balloon_bunch", "Balloon Bunch", ItemKind.Placeable, 150);
        Add("geode", "Geode", ItemKind.Resource, 50);
        Add("char", "Arctic Char", ItemKind.Fish, 130, 60, 8);
        Add("golden_trout", "Golden Trout", ItemKind.Fish, 260, 80, 10);
        Add("sturgeon", "Sturgeon", ItemKind.Fish, 320, 100, 12);

        Add("net", "Bug Net", ItemKind.Tool);
        Add("gold_pan", "Gold Pan", ItemKind.Special, 40, supply: true);
        Add("toy_ball", "Fetch Ball", ItemKind.Special, 10, supply: true);
        Add("bubble_wand", "Bubble Wand", ItemKind.Special, 6, supply: true);
        Add("bark_boat", "Bark Boat", ItemKind.Special, 8, supply: true);
        Add("cairn", "Cairn", ItemKind.Placeable, 5);
        Add("umbrella", "Umbrella", ItemKind.Special, 60, supply: true);
        Add("bow", "Bow", ItemKind.Tool);
        Add("arrow", "Arrow", ItemKind.Special, supply: true);

        Add("armchair", "Armchair", ItemKind.Placeable, 30);
        Add("log_stool", "Log Stool", ItemKind.Placeable, 4);
        Add("rocking_chair", "Rocking Chair", ItemKind.Placeable, 25);
        Add("garden_swing", "Garden Swing", ItemKind.Placeable, 40);
        Add("hammock", "Hammock", ItemKind.Placeable, 40);
        Add("deck_chair", "Deck Chair", ItemKind.Placeable, 30);
        Add("dining_table", "Dining Table", ItemKind.Placeable, 45);
        Add("bookshelf", "Bookshelf", ItemKind.Placeable, 50);
        Add("floor_lamp", "Floor Lamp", ItemKind.Placeable, 35);
        Add("red_rug", "Red Rug", ItemKind.Placeable, 20);
        Add("waystone", "Waystone", ItemKind.Placeable, 100);
        Add("treasure_map", "Treasure Map", ItemKind.Special, 60, supply: true);
        Add("silk_rug", "Silk Rug", ItemKind.Placeable, 120);
        Add("brass_lamp", "Brass Lamp", ItemKind.Placeable, 120);
        Add("carved_screen", "Carved Screen", ItemKind.Placeable, 160);
        Add("potted_fern", "Potted Fern", ItemKind.Placeable, 18);
        Add("easel", "Easel", ItemKind.Placeable, 80);
        Add("canvas", "Blank Canvas", ItemKind.Special, 20, supply: true);
        Add("gilded_palette", "Gilded Palette", ItemKind.Placeable, 100, award: true);
        Add("grandfather_clock", "Grandfather Clock", ItemKind.Placeable, 180);
        Add("piano", "Piano", ItemKind.Placeable, 300);
        Add("aquarium", "Aquarium", ItemKind.Placeable, 120);
        Add("terrarium", "Terrarium", ItemKind.Placeable, 60);
        Add("globe", "Globe", ItemKind.Placeable, 100);
        Add("banner", "Banner", ItemKind.Placeable, 30);

        (string Id, string Name, int Price)[] insects = [("white_butterfly", "White Butterfly", 30), ("orange_tip", "Orange Tip", 50), ("peacock_butterfly", "Peacock Butterfly", 90), ("cicada", "Cicada", 65), ("hercules_beetle", "Hercules Beetle", 220), ("walking_leaf", "Walking Leaf", 120), ("emperor_dragonfly", "Emperor Dragonfly", 190), ("lantern_bug", "Lantern Bug", 170), ("brass_scarab", "Brass Scarab", 260), ("ladybug", "Ladybug", 40), ("bumblebee", "Bumblebee", 45), ("monarch", "Monarch", 80), ("dragonfly", "Dragonfly", 90), ("cricket", "Cricket", 50), ("firefly", "Firefly", 70), ("grasshopper", "Grasshopper", 45), ("stag_beetle", "Stag Beetle", 160), ("snow_moth", "Snow Moth", 120), ("glow_beetle", "Glow Beetle", 140), ("apollo", "Apollo Butterfly", 200), ("damselfly", "Damselfly", 75), ("water_strider", "Water Strider", 55), ("scarab", "Scarab", 150), ("desert_moth", "Desert Moth", 130), ("blue_morpho", "Blue Morpho", 220), ("atlas_moth", "Atlas Moth", 240), ("swallowtail", "Swallowtail", 85), ("rose_chafer", "Rose Chafer", 65), ("mantis", "Mantis", 110), ("luna_moth", "Luna Moth", 170), ("cloud_moth", "Cloud Moth", 190), ("ember_beetle", "Ember Beetle", 230), ("cinder_moth", "Cinder Moth", 200), ("burnet_moth", "Burnet Moth", 110), ("tiger_beetle", "Tiger Beetle", 130), ("jade_skimmer", "Jade Skimmer", 150), ("glasswing", "Glasswing", 210), ("frost_beetle", "Frost Beetle", 220), ("cave_weta", "Cave Weta", 120), ("gear_dragonfly", "Clockwork Dragonfly", 260), ("painted_lady", "Painted Lady", 70), ("click_beetle", "Click Beetle", 60), ("katydid", "Katydid", 55), ("fritillary", "Marsh Fritillary", 100)];

        foreach ((string id, string name, int price) in insects)
        {
            Add(id, name, ItemKind.Bug, price);
        }

        Season[] bright = [Season.Summer, Season.Fall];
        string[] meadows = ["settlement", "forest"];
        DayPhase[] daytime = [DayPhase.Morning, DayPhase.Afternoon];
        DayPhase[] evening = [DayPhase.Evening];
        Critters =
        [
            new() { Id = "white_butterfly", Seasons = [Season.Spring, Season.Summer], Maps = meadows, Phases = daytime, Weight = 20 },
            new() { Id = "painted_lady", Seasons = [Season.Spring, Season.Fall], Maps = ["settlement", "river", "forest"], Phases = daytime, Weight = 10 },
            new() { Id = "fritillary", Seasons = summer, Maps = ["marsh", "river"], Phases = daytime, Weight = 6 },
            new() { Id = "ladybug", Seasons = warm, Maps = ["settlement", "river", "forest"], Phases = daytime, Weight = 15, Crawls = true },
            new() { Id = "bumblebee", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "highlands"], Phases = daytime, Weight = 12 },
            new() { Id = "monarch", Seasons = bright, Maps = ["forest", "river", "highlands"], Phases = daytime, Weight = 8 },
            new() { Id = "dragonfly", Seasons = summer, Maps = ["river", "forest", "coast", "marsh"], Phases = daytime, Weight = 10 },
            new() { Id = "cricket", Seasons = bright, Maps = ["settlement", "forest", "ruins"], Phases = evening, Weight = 12, Crawls = true },
            new() { Id = "click_beetle", Seasons = warm, Maps = ["forest", "ruins", "river"], Phases = evening, Weight = 8, Crawls = true },
            new() { Id = "katydid", Seasons = bright, Maps = ["settlement", "forest", "river"], Phases = evening, Weight = 8, Crawls = true },
            new() { Id = "firefly", Seasons = summer, Maps = ["settlement", "forest", "river", "marsh"], Phases = evening, Weight = 14 },
            new() { Id = "grasshopper", Seasons = bright, Maps = ["settlement", "river", "coast"], Phases = daytime, Weight = 12, Crawls = true },
            new() { Id = "stag_beetle", Seasons = bright, Maps = ["forest", "ruins"], Weight = 4, Crawls = true },
            new() { Id = "snow_moth", Seasons = [Season.Winter], Maps = ["settlement", "forest", "highlands", "frostpeak"], Weight = 10 },
            new() { Id = "glow_beetle", Seasons = all, Maps = ["mine"], Weight = 8, Crawls = true },
            new() { Id = "apollo", Seasons = [Season.Spring, Season.Summer], Maps = ["highlands"], Phases = daytime, Weight = 5 },
            new() { Id = "damselfly", Seasons = [Season.Spring, Season.Summer], Maps = ["marsh"], Phases = daytime, Weight = 12 },
            new() { Id = "water_strider", Seasons = warm, Maps = ["marsh"], Weight = 10, Crawls = true },
            new() { Id = "scarab", Seasons = all, Maps = ["dunes"], Phases = daytime, Weight = 10, Crawls = true },
            new() { Id = "desert_moth", Seasons = all, Maps = ["dunes"], Phases = evening, Weight = 10 },
            new() { Id = "blue_morpho", Seasons = all, Maps = ["isle"], Phases = daytime, Weight = 10 },
            new() { Id = "atlas_moth", Seasons = all, Maps = ["isle"], Phases = evening, Weight = 10 },
            new() { Id = "swallowtail", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "river", "highlands"], Phases = daytime, Weight = 8 },
            new() { Id = "rose_chafer", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "ruins"], Phases = daytime, Weight = 8, Crawls = true },
            new() { Id = "mantis", Seasons = bright, Maps = ["forest", "settlement"], Phases = daytime, Weight = 4, Crawls = true },
            new() { Id = "luna_moth", Seasons = summer, Maps = ["forest", "marsh"], Phases = evening, Weight = 4 },
            new() { Id = "cloud_moth", Seasons = all, Maps = ["skyholm"], Weight = 12 },
            new() { Id = "orange_tip", Seasons = [Season.Spring], Maps = meadows, Phases = daytime, Weight = 12 },
            new() { Id = "peacock_butterfly", Seasons = bright, Maps = ["settlement", "forest", "ruins"], Phases = daytime, Weight = 8 },
            new() { Id = "cicada", Seasons = summer, Maps = ["forest", "ruins", "river"], Phases = daytime, Weight = 8 },
            new() { Id = "hercules_beetle", Seasons = all, Maps = ["isle"], Phases = evening, Weight = 3, Crawls = true },
            new() { Id = "walking_leaf", Seasons = [Season.Fall], Maps = ["forest", "settlement"], Phases = daytime, Weight = 5, Crawls = true },
            new() { Id = "emperor_dragonfly", Seasons = summer, Maps = ["river", "marsh"], Phases = daytime, Weight = 3 },
            new() { Id = "lantern_bug", Seasons = [Season.Fall], Maps = ["forest", "marsh"], Phases = evening, Weight = 8 },
            // One of the Aurel's own, still walking their streets on a spring that has not run down.
            new() { Id = "brass_scarab", Seasons = all, Maps = ["ruins"], Phases = evening, Weight = 3, Crawls = true },
            new() { Id = "ember_beetle", Seasons = all, Maps = ["volcano"], Weight = 8, Crawls = true },
            new() { Id = "cinder_moth", Seasons = all, Maps = ["volcano"], Phases = evening, Weight = 8 },
            new() { Id = "burnet_moth", Seasons = [Season.Spring, Season.Summer], Maps = ["headland"], Phases = daytime, Weight = 12 },
            new() { Id = "tiger_beetle", Seasons = bright, Maps = ["headland"], Phases = daytime, Weight = 10, Crawls = true },
            new() { Id = "jade_skimmer", Seasons = all, Maps = ["hollow"], Phases = daytime, Weight = 10 },
            new() { Id = "glasswing", Seasons = all, Maps = ["hollow"], Phases = [DayPhase.Afternoon, DayPhase.Evening], Weight = 5 },
            new() { Id = "frost_beetle", Seasons = all, Maps = ["frostpeak"], Weight = 8, Crawls = true },
            new() { Id = "cave_weta", Seasons = all, Maps = ["seacave"], Weight = 10, Crawls = true },
            new() { Id = "gear_dragonfly", Seasons = all, Maps = ["skyholm"], Phases = daytime, Weight = 6 },
        ];
        Critters = [.. Critters, .. WildlifeCritters(), .. WorldCritters()];
        int firefly = Critters.ToList().FindIndex(critter => critter.Id == "firefly");
        Critters = [.. Critters.Take(firefly), .. HourCritters(), .. Critters.Skip(firefly)];
        Birds = [.. Birds, .. WildlifeBirds(), .. HourBirds(), .. WorldBirds()];
        Tidelings = [.. Tidelings, .. WildlifeTidelings()];

        foreach ((string id, string name, int price) in WildlifeInsects().Concat(HourInsects()).Concat(WorldInsects()))
        {
            Add(id, name, ItemKind.Bug, price);
        }

        Offerings =
        [
            new() { Id = "verdant", Name = "Offering of Seeds", Boon = "Crops sometimes grow two days in one.", Needs = Cost(("parsnip", 5), ("cauliflower", 2), ("daffodil", 3)) },
            new() { Id = "sun", Name = "Offering of Sun", Boon = "Everyone's stomach holds 120 more.", Needs = Cost(("tomato", 5), ("blueberry", 5), ("monarch", 1)) },
            new() { Id = "plenty", Name = "Offering of Plenty", Boon = "Everything sells for a tenth more.", Needs = Cost(("pumpkin", 3), ("apple", 5), ("honey", 2)) },
            new() { Id = "delver", Name = "Offering of Stone", Boon = "Ore veins give one more.", Needs = Cost(("copper_bar", 3), ("iron_bar", 3), ("gold_bar", 1), ("amethyst", 1)) },
            new() { Id = "tides", Name = "Offering of Water", Boon = "Fish put up less of a fight.", Needs = Cost(("carp", 2), ("trout", 2), ("catfish", 1), ("sardine", 3)) },
            new() { Id = "heart", Name = "Offering of the Wild", Boon = "Everyone has 30 more health.", Needs = Cost(("wild_mushroom", 5), ("glowcap", 2), ("edelweiss", 2), ("ladybug", 1), ("firefly", 1)) },
        ];

        Perks =
        [
            new() { Id = "grower", Skill = SkillKind.Farming, Name = "Grower", Description = "Harvests double more often." },
            new() { Id = "rancher", Skill = SkillKind.Farming, Name = "Rancher", Description = "Animals sometimes give two." },
            new() { Id = "gatherer", Skill = SkillKind.Foraging, Name = "Gatherer", Description = "Wild finds double more often." },
            new() { Id = "lumberjack", Skill = SkillKind.Foraging, Name = "Lumberjack", Description = "Every tree gives 5 more wood." },
            new() { Id = "miner", Skill = SkillKind.Mining, Name = "Miner", Description = "Ore veins give one more." },
            new() { Id = "prospector", Skill = SkillKind.Mining, Name = "Prospector", Description = "Gems turn up twice as often." },
            new() { Id = "trawler", Skill = SkillKind.Fishing, Name = "Trawler", Description = "Sometimes two fish on one line." },
            new() { Id = "patient", Skill = SkillKind.Fishing, Name = "Patient", Description = "Fish bite twice as soon." },
            new() { Id = "fighter", Skill = SkillKind.Combat, Name = "Fighter", Description = "Weapons hit harder." },
            new() { Id = "guardian", Skill = SkillKind.Combat, Name = "Guardian", Description = "30 more health." },
            new() { Id = "seedsaver", Skill = SkillKind.Farming, Level = 10, Name = "Seed Saver", Description = "Harvests sometimes give a seed back." },
            new() { Id = "orchardist", Skill = SkillKind.Farming, Level = 10, Name = "Orchardist", Description = "Fruit trees sometimes give one more." },
            new() { Id = "botanist", Skill = SkillKind.Foraging, Level = 10, Name = "Botanist", Description = "Wild food restores twice as much." },
            new() { Id = "forester", Skill = SkillKind.Foraging, Level = 10, Name = "Forester", Description = "Trees always give sap, and oaks and pines (snowy ones too) a seed." },
            new() { Id = "demolitionist", Skill = SkillKind.Mining, Level = 10, Name = "Demolitionist", Description = "Your bombs reach a tile further." },
            new() { Id = "gemologist", Skill = SkillKind.Mining, Level = 10, Name = "Gemologist", Description = "Gems and relics you sell fetch a fifth more." },
            new() { Id = "fishmonger", Skill = SkillKind.Fishing, Level = 10, Name = "Fishmonger", Description = "Fish you sell fetch a quarter more." },
            new() { Id = "salvager", Skill = SkillKind.Fishing, Level = 10, Name = "Salvager", Description = "Sunken chests come up twice as often." },
            new() { Id = "lifedrinker", Skill = SkillKind.Combat, Level = 10, Name = "Lifedrinker", Description = "Each monster you fell restores 5 health." },
            new() { Id = "scavenger", Skill = SkillKind.Combat, Level = 10, Name = "Scavenger", Description = "Monsters sometimes drop twice as much." },
            new() { Id = "chef", Skill = SkillKind.Cooking, Level = 5, Name = "Chef", Description = "Meals you eat restore a quarter more." },
            new() { Id = "caterer", Skill = SkillKind.Cooking, Level = 5, Name = "Caterer", Description = "Food you sell fetches 20% more." },
            new() { Id = "gourmet", Skill = SkillKind.Cooking, Level = 10, Name = "Gourmet", Description = "The last effect of every meal comes a strength stronger." },
            new() { Id = "thrifty", Skill = SkillKind.Cooking, Level = 10, Name = "Thrifty", Description = "Cooking sometimes uses up nothing." },
        ];

        Add("garlic_bread", "Garlic Bread", ItemKind.Food, 220, 360, 45, BuffKind.Might);
        Add("carrot_cake", "Carrot Cake", ItemKind.Food, 260, 480, 50, BuffKind.Speed);
        Add("borscht", "Borscht", ItemKind.Food, 380, 560, 70, BuffKind.Might);
        Add("kale_soup", "Kale Soup", ItemKind.Food, 270, 520, 60, BuffKind.Miner);
        Add("grilled_char", "Grilled Char", ItemKind.Food, 220, 440, 55, BuffKind.Angler);

        Add("lobster_dinner", "Lobster Dinner", ItemKind.Food, 280, 640, 70, BuffKind.Might);
        Add("mussel_soup", "Mussel Soup", ItemKind.Food, 200, 440, 50, BuffKind.Angler);
        Add("oyster_stew", "Oyster Stew", ItemKind.Food, 200, 480, 55, BuffKind.Miner);
        Add("maple_candy", "Maple Candy", ItemKind.Food, 160, 280, 25, BuffKind.Speed);
        Add("snow_pea_stir_fry", "Snow Pea Stir-Fry", ItemKind.Food, 260, 440, 50, BuffKind.Speed);
        Add("loach_fry", "Crispy Loach", ItemKind.Food, 190, 440, 50, BuffKind.Miner);
        Add("tench_pie", "Tench Pie", ItemKind.Food, 440, 600, 70, BuffKind.Angler);
        Add("herbed_chub", "Herbed Chub", ItemKind.Food, 180, 400, 45, BuffKind.Angler);
        Add("sprout_gratin", "Sprout Gratin", ItemKind.Food, 520, 600, 65, BuffKind.Might);
        Add("hazel_trout", "Hazelnut Trout", ItemKind.Food, 380, 520, 55, BuffKind.Angler);
        Add("catfish_gumbo", "Catfish Gumbo", ItemKind.Food, 520, 600, 65, BuffKind.Might);
        Add("salmon_bake", "Salmon and Leek Bake", ItemKind.Food, 420, 560, 60, BuffKind.Angler);
        Add("pickled_mackerel", "Pickled Mackerel", ItemKind.Food, 300, 360, 40, BuffKind.Speed);
        Add("flounder_fillets", "Flounder Fillets", ItemKind.Food, 400, 480, 50, BuffKind.Angler);
        Add("glazed_eel", "Glazed Eel", ItemKind.Food, 480, 560, 60, BuffKind.Might);
        Add("octopus_salad", "Octopus Salad", ItemKind.Food, 620, 640, 70, BuffKind.Angler);
        Add("glowcap_soup", "Glowcap Soup", ItemKind.Food, 560, 600, 65, BuffKind.Miner);
        Add("glowcap_risotto", "Glowcap Risotto", ItemKind.Food, 700, 680, 75, BuffKind.Miner);
        Add("myrtle_posset", "Myrtle Posset", ItemKind.Food, 540, 520, 60, BuffKind.Speed);
        Add("cauliflower_gratin", "Cauliflower Gratin", ItemKind.Food, 900, 680, 75, BuffKind.Might);
        Add("plum_crumble", "Plum Crumble", ItemKind.Food, 520, 560, 60, BuffKind.Speed);
        Add("jewel_salad", "Jewel Salad", ItemKind.Food, 600, 600, 65, BuffKind.Speed);
        Add("olive_focaccia", "Olive Focaccia", ItemKind.Food, 420, 520, 55, BuffKind.Miner);
        Add("honeyed_porridge", "Honeyed Porridge", ItemKind.Food, 480, 560, 60, BuffKind.Might);
        Add("goat_custard", "Goat Milk Custard", ItemKind.Food, 760, 640, 70, BuffKind.Speed);
        Add("yak_toastie", "Yak Cheese Toastie", ItemKind.Food, 1000, 720, 80, BuffKind.Might);
        Add("grape_plate", "Grape and Cheese Plate", ItemKind.Food, 700, 600, 65, BuffKind.Speed);
        Add("cream_soup", "Cream of Leek Soup", ItemKind.Food, 760, 640, 70, BuffKind.Miner);
        Add("saffron_buns", "Saffron Buns", ItemKind.Food, 360, 520, 55, BuffKind.Miner);
        Add("stuffed_artichoke", "Stuffed Artichoke", ItemKind.Food, 450, 600, 70, BuffKind.Might);

        Fish =
        [
            new() { Id = "sunfish", Waters = ["settlement", "river"], Seasons = [Season.Spring, Season.Summer], Length = 18, Difficulty = 20, Weight = 20 },
            new() { Id = "carp", Waters = ["settlement", "river", "forest", "highlands", "marsh"], Seasons = all, Length = 50, Difficulty = 25, Weight = 20 },
            new() { Id = "trout", Waters = ["river", "forest"], Seasons = [Season.Summer], Length = 35, Difficulty = 40 },
            new() { Id = "salmon", Waters = ["river"], Seasons = fall, Length = 70, Difficulty = 50 },
            new() { Id = "catfish", Waters = ["river", "forest"], Seasons = warm, Length = 80, Difficulty = 70, Weight = 5 },
            new() { Id = "bass", Waters = ["river"], Seasons = warm, Length = 40, Difficulty = 45 },
            new() { Id = "eel", Waters = ["river", "ruins", "marsh"], Seasons = [Season.Spring, Season.Fall], Length = 75, Difficulty = 60, Weight = 6 },
            new() { Id = "icefish", Waters = ["settlement", "river", "forest"], Seasons = [Season.Winter], Length = 25, Difficulty = 45 },
            new() { Id = "cave_fish", Waters = ["mine"], Seasons = all, Length = 22, Difficulty = 65 },
            new() { Id = "legend_fish", Waters = ["ruins"], Seasons = all, Length = 150, Difficulty = 90, Weight = 2, Legendary = true },
            new() { Id = "pike", Waters = ["river", "forest"], Seasons = [Season.Fall, Season.Winter], Length = 85, Difficulty = 60, Weight = 7 },
            new() { Id = "perch", Waters = ["settlement", "forest", "highlands"], Seasons = all, Length = 25, Difficulty = 30, Weight = 12 },
            new() { Id = "glowfish", Waters = ["mine"], Seasons = all, Length = 20, Difficulty = 75, Weight = 5 },
            new() { Id = "sardine", Waters = ["coast"], Seasons = all, Length = 15, Difficulty = 30, Weight = 20 },
            new() { Id = "mackerel", Waters = ["coast"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 35, Difficulty = 40, Weight = 14 },
            new() { Id = "tuna", Waters = ["coast"], Seasons = [Season.Summer, Season.Winter], Length = 130, Difficulty = 70, Weight = 7 },
            new() { Id = "pufferfish", Waters = ["coast"], Seasons = summer, Length = 30, Difficulty = 80, Weight = 4 },
            new() { Id = "octopus", Waters = ["coast"], Seasons = [Season.Fall, Season.Winter], Length = 60, Difficulty = 80, Weight = 4 },
            new() { Id = "snapper", Waters = ["coast"], Seasons = [Season.Spring, Season.Summer, Season.Fall], Length = 55, Difficulty = 50, Weight = 10 },
            new() { Id = "char", Waters = ["highlands"], Seasons = [Season.Spring, Season.Fall, Season.Winter], Length = 40, Difficulty = 55, Weight = 14 },
            new() { Id = "golden_trout", Waters = ["highlands"], Seasons = [Season.Spring, Season.Summer], Length = 38, Difficulty = 80, Weight = 5 },
            new() { Id = "sturgeon", Waters = ["highlands"], Seasons = [Season.Summer, Season.Winter], Length = 160, Difficulty = 85, Weight = 4 },
            new() { Id = "mudfish", Waters = ["marsh"], Seasons = all, Length = 45, Difficulty = 35, Weight = 20 },
            new() { Id = "koi", Waters = ["marsh"], Seasons = warm, Length = 55, Difficulty = 65, Weight = 8 },
            new() { Id = "snakehead", Waters = ["marsh"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 65, Difficulty = 80, Weight = 6 },
            new() { Id = "bluegill", Waters = ["settlement", "river", "forest"], Seasons = [Season.Spring, Season.Summer], Length = 20, Difficulty = 24, Weight = 12 },
            new() { Id = "walleye", Waters = ["river", "highlands"], Seasons = [Season.Fall, Season.Winter], Length = 55, Difficulty = 58, Weight = 8 },
            new() { Id = "flounder", Waters = ["coast"], Seasons = all, Length = 40, Difficulty = 46, Weight = 10 },
            new() { Id = "grayling", Waters = ["highlands", "frostpeak"], Seasons = [Season.Spring, Season.Summer, Season.Fall], Length = 36, Difficulty = 52, Weight = 9 },
            new() { Id = "sand_darter", Waters = ["dunes"], Seasons = all, Length = 8, Difficulty = 40, Weight = 20 },
            new() { Id = "oasis_perch", Waters = ["dunes"], Seasons = warm, Length = 24, Difficulty = 62, Weight = 10 },
            new() { Id = "dune_eel", Waters = ["dunes"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 90, Difficulty = 82, Weight = 6 },
            new() { Id = "clownfish", Waters = ["isle"], Seasons = all, Length = 10, Difficulty = 38, Weight = 20 },
            new() { Id = "parrotfish", Waters = ["isle"], Seasons = [Season.Spring, Season.Summer], Length = 45, Difficulty = 58, Weight = 12 },
            new() { Id = "marlin", Waters = ["isle"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 240, Difficulty = 88, Weight = 6 },
            new() { Id = "smelt", Waters = ["frostpeak"], Seasons = all, Length = 14, Difficulty = 40, Weight = 20 },
            new() { Id = "burbot", Waters = ["frostpeak"], Seasons = [Season.Spring, Season.Fall, Season.Winter], Length = 60, Difficulty = 62, Weight = 10 },
            new() { Id = "lake_trout", Waters = ["frostpeak"], Seasons = [Season.Spring, Season.Summer, Season.Winter], Length = 75, Difficulty = 84, Weight = 6 },
            new() { Id = "blenny", Waters = ["headland"], Seasons = all, Length = 12, Difficulty = 28, Weight = 22 },
            new() { Id = "wrasse", Waters = ["headland"], Seasons = [Season.Spring, Season.Summer, Season.Fall], Length = 32, Difficulty = 46, Weight = 14 },
            new() { Id = "cod", Waters = ["headland"], Seasons = [Season.Fall, Season.Winter, Season.Spring], Length = 90, Difficulty = 62, Weight = 10 },
            new() { Id = "conger", Waters = ["headland"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 180, Difficulty = 84, Weight = 5 },
            new() { Id = "steam_loach", Waters = ["hollow"], Seasons = all, Length = 16, Difficulty = 30, Weight = 22 },
            new() { Id = "copper_koi", Waters = ["hollow"], Seasons = [Season.Spring, Season.Fall, Season.Winter], Length = 50, Difficulty = 56, Weight = 12 },
            new() { Id = "hollow_catfish", Waters = ["hollow"], Seasons = [Season.Summer, Season.Fall, Season.Winter], Length = 110, Difficulty = 82, Weight = 5 },
            new() { Id = "ore_loach", Waters = ["mine"], Seasons = all, Length = 14, Difficulty = 40, Weight = 18 },
            new() { Id = "moat_chub", Waters = ["ruins"], Seasons = [Season.Spring, Season.Summer, Season.Fall], Length = 30, Difficulty = 34, Weight = 16 },
            new() { Id = "gloom_tench", Waters = ["ruins"], Seasons = [Season.Fall, Season.Winter, Season.Spring], Length = 48, Difficulty = 68, Weight = 6 },
            new() { Id = "ironjaw", Waters = ["river"], Seasons = [Season.Winter], Length = 190, Difficulty = 95, Weight = 1, Legendary = true },
            new() { Id = "emperor_koi", Waters = ["marsh"], Seasons = summer, Length = 100, Difficulty = 92, Weight = 1, Legendary = true },
            new() { Id = "tidewarden", Waters = ["coast"], Seasons = fall, Length = 260, Difficulty = 96, Weight = 1, Legendary = true },
            new() { Id = "cloud_minnow", Waters = ["skyholm"], Seasons = all, Length = 14, Difficulty = 28, Weight = 22 },
            new() { Id = "glass_carp", Waters = ["skyholm"], Seasons = all, Length = 55, Difficulty = 58, Weight = 11 },
            new() { Id = "sky_ray", Waters = ["skyholm"], Seasons = all, Length = 150, Difficulty = 84, Weight = 4 },
            new() { Id = "gearfin", Waters = ["vault"], Seasons = all, Length = 24, Difficulty = 44, Weight = 18 },
            new() { Id = "lamp_eel", Waters = ["vault"], Seasons = all, Length = 90, Difficulty = 66, Weight = 9 },
            new() { Id = "brass_coelacanth", Waters = ["vault"], Seasons = all, Length = 180, Difficulty = 92, Weight = 1, Legendary = true },
            new() { Id = "cutlass_fish", Waters = ["corsair"], Seasons = all, Length = 70, Difficulty = 55, Weight = 20 },
            new() { Id = "armored_gar", Waters = ["mangrove"], Seasons = warm, Length = 110, Difficulty = 62, Weight = 14 },
            new() { Id = "magma_eel", Waters = ["cinder"], Seasons = all, Length = 120, Difficulty = 75, Weight = 10 },
            new() { Id = "rime_cod", Waters = ["glacier"], Seasons = all, Length = 90, Difficulty = 60, Weight = 20 },
            new() { Id = "deep_squid", Waters = ["sea"], Seasons = all, Length = 100, Difficulty = 70, Weight = 14 },
            new() { Id = "old_boot", Waters = ["corsair", "mangrove", "cinder", "glacier", "sea", "settlement", "river", "forest", "ruins", "mine", "coast", "highlands", "marsh", "dunes", "isle", "frostpeak", "headland", "hollow", "vault", "skyholm"], Seasons = all, Length = 30, Difficulty = 5, Weight = 3 },
        ];

        Fish = [.. Fish.Take(Fish.Count - 1), .. FlavorFish(), .. WaterFish(), Fish[^1]];
        GoodsContent(items, machines);
        HomeContent(items);

        Add("wreck_grouper", "Wreck Grouper", ItemKind.Fish, 150, 60, 8);
        Add("mudskipper", "Mudskipper", ItemKind.Fish, 90, 48, 6);
        Add("cinder_carp", "Cinder Carp", ItemKind.Fish, 170, 60, 8);
        Add("floe_sprat", "Floe Sprat", ItemKind.Fish, 100, 48, 6);
        Add("lanternfish", "Lanternfish", ItemKind.Fish, 200, 80, 10);
        Add("lode_minnow", "Lode Minnow", ItemKind.Fish, 60, 40, 5);
        Add("frost_dace", "Frost Dace", ItemKind.Fish, 80, 48, 6);
        Add("ore_loach", "Ore Loach", ItemKind.Fish, 50, 40, 5);
        Add("cutlass_fish", "Cutlass Fish", ItemKind.Fish, 140, 60, 8);
        Add("armored_gar", "Armored Gar", ItemKind.Fish, 170, 60, 8);
        Add("magma_eel", "Magma Eel", ItemKind.Fish, 230, 80, 10);
        Add("rime_cod", "Rime Cod", ItemKind.Fish, 190, 60, 8);
        Add("deep_squid", "Deep Squid", ItemKind.Fish, 260, 80, 10);
        Add("moat_chub", "Moat Chub", ItemKind.Fish, 60, 48, 6);
        Add("gloom_tench", "Gloom Tench", ItemKind.Fish, 210, 80, 10);
        Add("ironjaw", "Old Ironjaw", ItemKind.Fish, 800, 160, 20);
        Add("gearfin", "Gearfin", ItemKind.Fish, 130, 60, 8);
        Add("lamp_eel", "Lamp Eel", ItemKind.Fish, 260, 100, 12);
        Add("brass_coelacanth", "Brass Coelacanth", ItemKind.Fish, 900, 160, 20);
        Add("emperor_koi", "Emperor Koi", ItemKind.Fish, 850, 160, 20);
        Add("tidewarden", "Tidewarden", ItemKind.Fish, 1000, 160, 20);
        Add("cattail", "Cattail", ItemKind.Forage, 20, 40, 4);
        Add("lotus", "Lotus", ItemKind.Forage, 110);
        Add("bog_myrtle", "Bog Myrtle", ItemKind.Forage, 55, 40, 8);
        Add("toad_skin", "Toad Skin", ItemKind.Resource, 45);
        Add("mudfish", "Mudfish", ItemKind.Fish, 55, 40, 5);
        Add("koi", "Koi", ItemKind.Fish, 170, 60, 8);
        Add("snakehead", "Snakehead", ItemKind.Fish, 190, 80, 10);

        Add("cactus_fruit", "Cactus Fruit", ItemKind.Forage, 45, 80, 8);
        Add("desert_rose", "Desert Rose", ItemKind.Forage, 130);
        Add("chitin", "Chitin", ItemKind.Resource, 55);
        Add("serpent_scale", "Serpent Scale", ItemKind.Resource, 90);
        Add("sand_darter", "Sand Darter", ItemKind.Fish, 70, 40, 5);
        Add("oasis_perch", "Oasis Perch", ItemKind.Fish, 150, 60, 8);
        Add("dune_eel", "Dune Eel", ItemKind.Fish, 240, 80, 10);
        Add("cactus_salad", "Cactus Salad", ItemKind.Food, 240, 440, 50, BuffKind.Speed);
        Add("sunfruit_tart", "Sunfruit Tart", ItemKind.Food, 800, 760, 90, BuffKind.Might);

        Add("pineapple", "Pineapple", ItemKind.Forage, 110, 160, 15);
        Add("banana", "Banana", ItemKind.Forage, 50, 120, 10);
        Add("black_pearl", "Black Pearl", ItemKind.Forage, 450);
        Add("tiki_charm", "Tiki Charm", ItemKind.Resource, 90);
        Add("clownfish", "Clownfish", ItemKind.Fish, 80, 40, 5);
        Add("parrotfish", "Parrotfish", ItemKind.Fish, 160, 60, 8);
        Add("marlin", "Blue Marlin", ItemKind.Fish, 350, 100, 12);
        Add("banana_bread", "Banana Bread", ItemKind.Food, 320, 520, 55);
        Add("pineapple_smoothie", "Pineapple Smoothie", ItemKind.Food, 400, 480, 50, BuffKind.Speed);
        Add("pineapple_rice", "Pineapple Rice", ItemKind.Food, 360, 640, 75, BuffKind.Might);

        // What Frostpeak yields, and what is made of it.
        Add("frost_ore", "Frostite", ItemKind.Resource, 45);
        Add("frostberry", "Frostberry", ItemKind.Forage, 55, 100, 10);
        Add("pine_nut", "Pine Nuts", ItemKind.Forage, 60, 100, 8);
        Add("ice_bloom", "Ice Bloom", ItemKind.Forage, 150);
        Add("wolf_pelt", "Wolf Pelt", ItemKind.Resource, 65);
        Add("yeti_fur", "Yeti Fur", ItemKind.Resource, 110);
        Add("smelt", "Ice Smelt", ItemKind.Fish, 75, 40, 5);
        Add("burbot", "Burbot", ItemKind.Fish, 175, 60, 8);
        Add("lake_trout", "Lake Trout", ItemKind.Fish, 300, 80, 10);
        Add("frostberry_pie", "Frostberry Pie", ItemKind.Food, 320, 560, 60, BuffKind.Speed);
        Add("smelt_fry", "Smelt Fry", ItemKind.Food, 280, 520, 60, BuffKind.Angler);
        Add("burbot_chowder", "Burbot Chowder", ItemKind.Food, 420, 640, 75, BuffKind.Miner);
        Add("winter_tonic", "Ice Bloom Tonic", ItemKind.Food, 270, 480, 75);
        Add("fur_boots", "Fur Boots", ItemKind.Boots, 350);
        Add("ice_lantern", "Ice Lantern", ItemKind.Placeable, 60);
        Add("ice_sculpture", "Ice Sculpture", ItemKind.Placeable, 150);

        // What the sunken reef yields, what is made of it and what it takes to get there.
        Add("diving_helmet", "Diving Helmet", ItemKind.Tool);
        Add("kelp", "Sea Kelp", ItemKind.Forage, 15, 32, 3);
        Add("sea_urchin", "Sea Urchin", ItemKind.Forage, 70, 80, 8);
        Add("starfish", "Starfish", ItemKind.Forage, 55);
        Add("glow_jelly", "Glow Jelly", ItemKind.Resource, 40);
        Add("shark_tooth", "Shark Tooth", ItemKind.Resource, 90);
        Add("kelp_broth", "Kelp Broth", ItemKind.Food, 140, 360, 40);
        Add("urchin_roll", "Urchin Roll", ItemKind.Food, 320, 560, 60, BuffKind.Might);
        Add("pearl_ring", "Pearl Ring", ItemKind.Ring, 520);
        Add("flippers", "Diving Flippers", ItemKind.Boots, 250);
        Add("jelly_lamp", "Jelly Lamp", ItemKind.Placeable, 60);
        Add("sea_glass_lamp", "Sea Glass Lamp", ItemKind.Placeable, 120);
        Add("ships_wheel", "Ship's Wheel", ItemKind.Placeable, 80);

        // What the volcano yields, and what is made of it. The opal comes after the collection, which it is no part of.
        Add("obsidian", "Obsidian", ItemKind.Resource, 70);
        Add("sulfur", "Sulfur", ItemKind.Resource, 40);
        Add("salamander_hide", "Salamander Hide", ItemKind.Resource, 90);
        Add("fire_opal", "Fire Opal", ItemKind.Gem, 600);
        Add("obsidian_blade", "Obsidian Blade", ItemKind.Tool);
        Add("fire_opal_ring", "Fire Opal Ring", ItemKind.Ring, 750);
        Add("salamander_boots", "Salamander Boots", ItemKind.Boots, 600);
        Add("lava_lamp", "Lava Lamp", ItemKind.Placeable, 90);
        Add("obsidian_obelisk", "Obsidian Obelisk", ItemKind.Placeable, 400);

        // What the headland yields, and what is made of it. Lamp oil and the ship's biscuit fetch nothing, so that the beacon cannot be turned into money.
        Add("samphire", "Samphire", ItemKind.Forage, 45, 80, 8);
        Add("sea_thrift", "Sea Thrift", ItemKind.Forage, 85);
        Add("limpet", "Limpet", ItemKind.Forage, 40, 60, 5);
        Add("gannet_egg", "Gannet Egg", ItemKind.Forage, 110, 140, 12);
        Add("sea_salt", "Sea Salt", ItemKind.Resource, 20);
        Add("barnacle", "Barnacle Cluster", ItemKind.Resource, 35);
        Add("petrel_feather", "Petrel Feather", ItemKind.Resource, 50);
        Add("lodestone", "Lodestone", ItemKind.Resource, 70);
        Add("seekers_needle", "Seeker's Needle", ItemKind.Special, 120, supply: true);
        Add("moonstone", "Moonstone", ItemKind.Gem, 520);
        Add("blenny", "Tide Pool Blenny", ItemKind.Fish, 55, 40, 5);
        Add("wrasse", "Ballan Wrasse", ItemKind.Fish, 100, 60, 8);
        Add("cod", "Cod", ItemKind.Fish, 160, 80, 10);
        Add("conger", "Conger Eel", ItemKind.Fish, 300, 100, 12);
        Add("lamp_oil", "Lamp Oil", ItemKind.Resource);
        Add("ship_biscuit", "Ship's Biscuit", ItemKind.Food, 0, 280, 20);
        Add("samphire_salad", "Samphire Salad", ItemKind.Food, 260, 440, 50, BuffKind.Speed);
        Add("cod_stew", "Cod Stew", ItemKind.Food, 380, 600, 70, BuffKind.Angler);
        Add("oilskin_hat", "Oilskin Hat", ItemKind.Hat);
        Add("keeper_cap", "Keeper's Cap", ItemKind.Hat);
        Add("sea_boots", "Sea Boots", ItemKind.Boots, 420);
        Add("buccaneer_coat", "Buccaneer's Coat", ItemKind.Armor, 900);
        Add("crocskin_vest", "Crocskin Vest", ItemKind.Armor, 1000);
        Add("cinder_plate", "Cinder Plate", ItemKind.Armor, 2400);
        Add("frost_mail", "Frost Mail", ItemKind.Armor, 2800);
        Add("mythril_hauberk", "Mythril Hauberk", ItemKind.Armor, 5000);
        Add("drakescale_plate", "Drakescale Plate", ItemKind.Armor, 6500);
        Add("captain_tricorn", "Captain's Tricorn", ItemKind.Hat);
        Add("croc_hat", "Crocskin Hat", ItemKind.Hat);
        Add("ember_hood", "Ember Hood", ItemKind.Hat);
        Add("snow_hood", "Snow Hood", ItemKind.Hat);
        Add("quartermaster_cap", "Quartermaster's Cap", ItemKind.Hat);
        Add("surgeon_cap", "Surgeon's Cap", ItemKind.Hat);
        Add("privateer_bicorne", "Privateer's Bicorne", ItemKind.Hat);
        Add("reed_hat", "Reed Hat", ItemKind.Hat);
        Add("bog_hood", "Bog Hood", ItemKind.Hat);
        Add("hide_cap", "Hide Trader's Cap", ItemKind.Hat);
        Add("vent_mask", "Vent Warden's Mask", ItemKind.Hat);
        Add("kiln_cap", "Kiln Cap", ItemKind.Hat);
        Add("ash_veil", "Ash Veil", ItemKind.Hat);
        Add("trapper_hat", "Trapper's Hat", ItemKind.Hat);
        Add("fisher_beanie", "Ice Fisher's Beanie", ItemKind.Hat);
        Add("snow_circlet", "Snow Circlet", ItemKind.Hat);
        Add("harbor_lamp", "Harbor Lamp", ItemKind.Placeable, 80);
        Add("buoy", "Painted Buoy", ItemKind.Placeable, 40);
        Add("anchor", "Old Anchor", ItemKind.Placeable, 70);

        foreach ((string id, string name, ItemKind kind, int price, int fill, int health, BuffKind buff) in NewcomerItems().Concat(LatecomerItems()))
        {
            Add(id, name, kind, price, fill, health, buff);
        }

        // What the steaming hollow yields. Nothing made of it sells for more than it took, so that the pools and the steam cooker cannot be turned into money.
        Add("steam_fern", "Steam Fern", ItemKind.Forage, 55, 88, 9);
        Add("yuzu", "Hollow Yuzu", ItemKind.Forage, 70, 72, 8);
        Add("onsen_cress", "Onsen Cress", ItemKind.Forage, 30, 64, 6);
        Add("mineral_salts", "Mineral Salts", ItemKind.Resource, 25);
        Add("steam_loach", "Steam Loach", ItemKind.Fish, 55, 40, 5);
        Add("copper_koi", "Copper Koi", ItemKind.Fish, 120, 60, 8);
        Add("hollow_catfish", "Hollow Catfish", ItemKind.Fish, 280, 100, 12);
        Add("onsen_egg", "Onsen Egg", ItemKind.Food, 75, 220, 22);
        Add("steamed_bun", "Steamed Bun", ItemKind.Food, 100, 340, 35);
        Add("yuzu_tea", "Yuzu Honey Tea", ItemKind.Food, 200, 360, 45, BuffKind.Speed);
        Add("bath_towel", "Bath Towel", ItemKind.Hat);
        Add("bamboo_hat", "Bamboo Hat", ItemKind.Hat);
        Add("steam_cooker", "Steam Vent Cooker", ItemKind.Placeable, 150);
        Add("bath_tub", "Wooden Bath Tub", ItemKind.Placeable, 80);
        Add("bamboo_screen", "Bamboo Screen", ItemKind.Placeable, 18);
        Add("wooden_bucket", "Wooden Bucket", ItemKind.Placeable, 6);

        // What the warden's arena hands out, which fetches nothing so that no bout can be turned into money.
        Add("champion_standard", "Champion's Standard", ItemKind.Placeable);
        Add("gladius", "Warden's Gladius", ItemKind.Tool);

        Add("goat_milk", "Goat Milk", ItemKind.AnimalGood, 190, 140, 15);
        Add("truffle", "Truffle", ItemKind.AnimalGood, 420, 120, 15);
        Add("angora", "Angora Wool", ItemKind.AnimalGood, 300);
        Add("goat_cheese", "Goat Cheese", ItemKind.Artisan, 360, 280, 30);
        Add("angora_cloth", "Angora Cloth", ItemKind.Artisan, 560);
        Add("truffle_oil", "Truffle Oil", ItemKind.Artisan, 700, 80, 10);
        Add("coffee_cup", "Cup of Coffee", ItemKind.Food, 190, 160, 0, BuffKind.Speed);
        Add("pale_ale", "Pale Ale", ItemKind.Artisan, 130, 120, 0);
        Add("rice_pudding", "Rice Pudding", ItemKind.Food, 330, 520, 55, BuffKind.Miner);
        Add("truffle_pasta", "Truffle Pasta", ItemKind.Food, 620, 720, 80, BuffKind.Might);
        Add("cheese_salad", "Goat Cheese Salad", ItemKind.Food, 500, 600, 70, BuffKind.Speed);
        Add("quail_egg", "Quail Egg", ItemKind.AnimalGood, 60, 60, 6);
        Add("fleece", "Alpaca Fleece", ItemKind.AnimalGood, 480);
        Add("alpaca_cloth", "Alpaca Cloth", ItemKind.Artisan, 820);
        Add("deviled_eggs", "Deviled Quail Eggs", ItemKind.Food, 380, 520, 60, BuffKind.Speed);
        Add("nest_noodles", "Quail Nest Noodles", ItemKind.Food, 340, 600, 65, BuffKind.Angler);
        Add("goose_egg", "Goose Egg", ItemKind.AnimalGood, 220, 180, 18);
        Add("yak_milk", "Yak Milk", ItemKind.AnimalGood, 360, 220, 24);
        Add("goose_mayonnaise", "Goose Mayonnaise", ItemKind.Artisan, 460, 180, 18);
        Add("yak_cheese", "Yak Cheese", ItemKind.Artisan, 660, 380, 42);
        Add("frittata", "Goose Egg Frittata", ItemKind.Food, 500, 680, 75, BuffKind.Might);
        Add("butter_tea", "Yak Butter Tea", ItemKind.Food, 540, 480, 50, BuffKind.Miner);
        Add("turkey_egg", "Turkey Egg", ItemKind.AnimalGood, 260, 200, 20);
        Add("maple_custard", "Maple Custard", ItemKind.Food, 640, 720, 80, BuffKind.Speed);
        Add("cheese_souffle", "Cheese Souffle", ItemKind.Food, 690, 800, 90, BuffKind.Might);
        Add("tapestry", "Woven Tapestry", ItemKind.Placeable, 200);
        Add("compost_bin", "Compost Bin", ItemKind.Placeable, 30);
        Add("mushroom_log", "Mushroom Log", ItemKind.Placeable, 30);
        Add("oil_press", "Oil Press", ItemKind.Placeable, 50);
        Add("worm_bin", "Worm Bin", ItemKind.Placeable, 30);
        Add("bird_house", "Bird House", ItemKind.Placeable, 30);
        Add("gem_nursery", "Gem Nursery", ItemKind.Placeable, 80);

        // Neither takes anything: the worms breed bait every night, and the birds leave something behind in their own time.
        machines.AddRange(
        [
            new() { Machine = "worm_bin", Output = "bait", Count = 4, Days = 1 },
            new() { Machine = "bird_house", Output = "feather", Count = 3, Weight = 6, Days = 2 },
            new() { Machine = "bird_house", Output = "acorn", Count = 3, Weight = 2, Days = 2 },
            new() { Machine = "bird_house", Output = "pinecone", Count = 3, Weight = 2, Days = 2 },
        ]);

        machines.AddRange(
        [
            new() { Machine = "cheese_press", Input = "goat_milk", Output = "goat_cheese", Days = 1 },
            new() { Machine = "loom", Input = "angora", Output = "angora_cloth", Days = 2 },
            new() { Machine = "oil_press", Input = "truffle", Output = "truffle_oil", Days = 2 },
            new() { Machine = "oil_press", Input = "olive", InputCount = 2, Output = "olive_oil", Days = 2 },
            new() { Machine = "mayo_maker", Input = "quail_egg", Output = "mayonnaise", Days = 1 },
            new() { Machine = "loom", Input = "fleece", Output = "alpaca_cloth", Days = 2 },
            new() { Machine = "mayo_maker", Input = "goose_egg", Output = "goose_mayonnaise", Days = 1 },
            new() { Machine = "cheese_press", Input = "yak_milk", Output = "yak_cheese", Days = 1 },
            new() { Machine = "mayo_maker", Input = "turkey_egg", Output = "mayonnaise", Count = 3, Days = 1 },
            new() { Machine = "keg", Input = "coffee", InputCount = 5, Output = "coffee_cup", Days = 1 },
            new() { Machine = "keg", Input = "hops", Output = "pale_ale", Days = 2 },
            new() { Machine = "keg", Input = "tea", InputCount = 2, Output = "green_tea", Days = 1 },
            new() { Machine = "compost_bin", Input = "fiber", InputCount = 10, Output = "fertilizer", Count = 3, Days = 2 },
            new() { Machine = "mushroom_log", Output = "wild_mushroom", Count = 2, Weight = 5, Days = 3 },
            new() { Machine = "mushroom_log", Output = "glowcap", Weight = 1, Days = 3 },
            new() { Machine = "recycling_machine", Input = "old_boot", Output = "fiber", Count = 6, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "old_boot", Output = "linen_bolt", Weight = 1, Days = 1 },
            new() { Machine = "recycling_machine", Input = "tin_can", Output = "copper_ore", Count = 2, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "tin_can", Output = "iron_ore", Weight = 2, Days = 1 },
            new() { Machine = "recycling_machine", Input = "driftwood", Output = "wood", Count = 8, Weight = 3, Days = 1 },
            new() { Machine = "recycling_machine", Input = "driftwood", Output = "coal", Count = 2, Weight = 1, Days = 1 },
        ]);

        // A drying rack asks more of the weather than other machines do, and less of the farmer to build.
        Add("drying_rack", "Drying Rack", ItemKind.Placeable, 40);
        Add("raisins", "Raisins", ItemKind.Artisan, 170, 120, 10);
        Add("dried_fruit", "Dried Fruit", ItemKind.Artisan, 300, 180, 15);
        Add("dried_mushrooms", "Dried Mushrooms", ItemKind.Artisan, 220, 120, 10);
        Add("trail_mix", "Trail Mix", ItemKind.Food, 560, 560, 50, BuffKind.Speed);
        machines.AddRange(
        [
            new() { Machine = "drying_rack", Input = "grape", Output = "raisins", Days = 2 },
            new() { Machine = "drying_rack", Input = "wild_mushroom", InputCount = 3, Output = "dried_mushrooms", Days = 2 },
            new() { Machine = "drying_rack", Input = "glowcap", InputCount = 2, Output = "dried_mushrooms", Days = 2 },
        ]);

        foreach (string fruit in (string[])["apple", "cherry", "peach", "orange", "apricot", "plum", "pear", "fig"])
        {
            machines.Add(new MachineRecipe { Machine = "drying_rack", Input = fruit, InputCount = 2, Output = "dried_fruit", Days = 2 });
        }

        // A gem nursery grows a copy of the gem set in it, over and over; the finer the stone, the longer it takes.
        foreach ((string gem, int days) in (ReadOnlySpan<(string, int)>)[("topaz", 3), ("amethyst", 3), ("star_shard", 3), ("emerald", 4), ("ruby", 4), ("moonstone", 5), ("fire_opal", 5), ("diamond", 6)])
        {
            machines.Add(new MachineRecipe { Machine = "gem_nursery", Input = gem, Output = gem, Days = days });
        }

        Add("sunflower_honey", "Sunflower Honey", ItemKind.Artisan, 125, 140, 12);
        Add("tulip_honey", "Tulip Honey", ItemKind.Artisan, 120, 140, 12);
        Add("lavender_honey", "Lavender Honey", ItemKind.Artisan, 160, 180, 18);
        Add("blossom_honey", "Blossom Honey", ItemKind.Artisan, 140, 160, 15);
        Add("mulch", "Mulch", ItemKind.Special, 3, supply: true);
        Add("bone_meal", "Bone Meal", ItemKind.Special, 8, supply: true);
        Add("acorn", "Acorn", ItemKind.Special, 4, supply: true);
        Add("pinecone", "Pinecone", ItemKind.Special, 4, supply: true);

        Add("message_bottle", "Message in a Bottle", ItemKind.Special, supply: true);
        Add("spinner", "Spinner", ItemKind.Tackle, 150);
        Add("cork_bobber", "Cork Bobber", ItemKind.Tackle, 200);
        Add("treasure_hook", "Treasure Hook", ItemKind.Tackle, 300);
        Add("battery", "Battery", ItemKind.Resource, 150);
        Add("lightning_rod", "Lightning Rod", ItemKind.Placeable, 60);
        Add("windcatcher", "Windcatcher", ItemKind.Placeable, 60);
        Add("great_sprinkler", "Great Sprinkler", ItemKind.Placeable, 120);
        Add("auto_petter", "Auto Petter", ItemKind.Placeable, 150);
        Add("farm_stand", "Farm Stand", ItemKind.Placeable, 60);
        machines.Add(new MachineRecipe { Machine = "lightning_rod", Output = "battery", Days = 1 });

        // Its days are counted in wind rather than nights.
        machines.Add(new MachineRecipe { Machine = "windcatcher", Output = "battery", Days = 3 });

        // Every flower a vase takes will press as well, and each new one goes into the settlement's flower book.
        foreach (string bloom in Blooms.Keys)
        {
            machines.Add(new MachineRecipe { Machine = "flower_press", Input = bloom, Output = "pressed_flower", Days = 1 });
        }

        // The mill grinds three of a grain at a time, and what it makes is for baking.
        Add("mill", "Mill", ItemKind.Placeable, 50);

        foreach ((string grain, string ground, string name, int price) in (ReadOnlySpan<(string, string, string, int)>)[("wheat", "flour", "Flour", 55), ("corn", "cornmeal", "Cornmeal", 105), ("rice", "rice_flour", "Rice Flour", 85), ("oats", "rolled_oats", "Rolled Oats", 60), ("rye", "rye_flour", "Rye Flour", 100)])
        {
            Add(ground, name, ItemKind.Artisan, price);
            machines.Add(new MachineRecipe { Machine = "mill", Input = grain, InputCount = 3, Output = ground, Count = 3, Days = 1 });
        }

        Add("oat_cookies", "Oat Cookies", ItemKind.Food, 260, 400, 40, BuffKind.Speed);
        Add("cornbread", "Cornbread", ItemKind.Food, 340, 520, 55, BuffKind.Miner);
        Add("rye_bread", "Rye Bread", ItemKind.Food, 270, 480, 55, BuffKind.Might);
        Add("poppy_cake", "Poppy Seed Cake", ItemKind.Food, 250, 440, 45, BuffKind.Angler);
        Add("rice_cakes", "Honey Rice Cakes", ItemKind.Food, 240, 440, 40, BuffKind.Speed);
        Add("yam_pie", "Yam Pie", ItemKind.Food, 330, 560, 60, BuffKind.Might);
        Add("cucumber_sandwich", "Cucumber Sandwich", ItemKind.Food, 190, 320, 35);
        Add("leek_tart", "Leek Tart", ItemKind.Food, 400, 560, 60);
        Add("zucchini_bread", "Zucchini Bread", ItemKind.Food, 270, 440, 45);
        Add("lavender_shortbread", "Lavender Shortbread", ItemKind.Food, 230, 400, 40, BuffKind.Speed);
        Add("pansy_salad", "Pansy Salad", ItemKind.Food, 380, 480, 55, BuffKind.Angler);
        Add("sunflower_loaf", "Sunflower Loaf", ItemKind.Food, 290, 480, 50, BuffKind.Miner);
        Add("turnip_stew", "Turnip Stew", ItemKind.Food, 420, 600, 70, BuffKind.Miner);
        Add("lettuce_wrap", "Lettuce Wraps", ItemKind.Food, 260, 360, 40, BuffKind.Speed);
        Add("asparagus_soup", "Asparagus Soup", ItemKind.Food, 320, 480, 55, BuffKind.Angler);
        Add("raspberry_fool", "Raspberry Fool", ItemKind.Food, 310, 440, 45);
        Add("broccoli_bake", "Broccoli Bake", ItemKind.Food, 470, 600, 70, BuffKind.Might);
        Add("strawberry_shortcake", "Strawberry Shortcake", ItemKind.Food, 320, 480, 50, BuffKind.Speed);
        Add("radish_slaw", "Radish Slaw", ItemKind.Food, 210, 320, 35);
        Add("glazed_roots", "Glazed Winter Roots", ItemKind.Food, 380, 520, 60, BuffKind.Miner);
        Add("cabbage_rolls", "Cabbage Rolls", ItemKind.Food, 360, 600, 65, BuffKind.Might);

        Add("spear", "Spear", ItemKind.Tool);
        Add("war_hammer", "War Hammer", ItemKind.Tool);
        Add("fish_pond", "Fish Pond", ItemKind.Placeable, 40);
        Add("caviar", "Caviar", ItemKind.Artisan, 650, 240, 30);
        Add("sushi", "Sushi", ItemKind.Food, 420, 600, 70, BuffKind.Might);
        Add("caviar_toast", "Caviar Toast", ItemKind.Food, 850, 800, 100, BuffKind.Angler);
        Add("jam_roll", "Jam Roll", ItemKind.Food, 370, 440, 45, BuffKind.Speed);
        Add("apricot_turnover", "Apricot Turnover", ItemKind.Food, 350, 400, 40, BuffKind.Miner);
        Add("cloudberry_crepes", "Cloudberry Crepes", ItemKind.Food, 350, 440, 45, BuffKind.Speed);
        Add("honey_cake", "Lavender Honey Cake", ItemKind.Food, 350, 480, 45);
        Add("coconut_macaroon", "Coconut Macaroon", ItemKind.Food, 130, 240, 20, BuffKind.Speed);
        Add("coconut_curry", "Coconut Curry", ItemKind.Food, 260, 480, 55, BuffKind.Might);
        Add("potato_salad", "Potato Salad", ItemKind.Food, 640, 680, 75, BuffKind.Might);
        Add("egg_sandwich", "Egg Sandwich", ItemKind.Food, 720, 720, 80, BuffKind.Speed);
        Add("ploughmans_plate", "Ploughman's Plate", ItemKind.Food, 860, 800, 95, BuffKind.Miner);
        Add("truffle_fries", "Truffle Fries", ItemKind.Food, 1050, 720, 80, BuffKind.Angler);
        Add("garlic_snails", "Garlic Snails", ItemKind.Food, 500, 520, 60, BuffKind.Miner);
        Add("mushroom_broth", "Dried Mushroom Broth", ItemKind.Food, 450, 600, 70, BuffKind.Might);
        Add("roe_rolls", "Roe Rolls", ItemKind.Food, 200, 360, 40, BuffKind.Angler);
        Add("salmon_toast", "Smoked Salmon Toast", ItemKind.Food, 660, 680, 80, BuffKind.Angler);
        machines.Add(new MachineRecipe { Machine = "preserves_jar", Input = "roe_sturgeon", Output = "caviar", Days = 2 });

        (string Id, string Name)[] hats =
        [
            ("carpenters_cap", "Carpenter's Cap"), ("straw_hat", "Straw Hat"), ("forge_goggles", "Forge Goggles"), ("warden_hood", "Warden's Hood"), ("fishing_hat", "Fishing Hat"),
            ("flower_crown", "Flower Crown"), ("cook_toque", "Cook's Toque"), ("scholar_hat", "Scholar's Hat"), ("rancher_hat", "Rancher's Hat"), ("propeller_cap", "Propeller Cap"),
            ("ear_band", "Dog Ear Band"), ("lamp_helmet", "Lamp Helmet"), ("crown", "Valley Crown"), ("horned_helm", "Horned Helm"), ("pirate_hat", "Pirate Hat"),
            ("bunny_ears", "Bunny Ears"), ("witch_hat", "Witch Hat"), ("party_hat", "Party Hat"), ("top_hat", "Top Hat"), ("bandana", "Bandana"), ("slime_cap", "Slime Cap"), ("bat_hood", "Bat Hood"), ("skull_mask", "Skull Mask"), ("frog_hat", "Frog Hat"), ("sun_veil", "Sun Veil"), ("silk_turban", "Silk Turban"), ("barrow_crown", "Barrow Crown"), ("stargazer_hat", "Stargazer's Hat"), ("minstrel_cap", "Minstrel's Cap"), ("singed_cap", "Singed Cap"), ("champion_helm", "Champion's Helm"), ("maitre_cap", "Maitre d's Cap"), ("feathered_cap", "Feathered Cap"),
            ("beret", "Beret"), ("sprout_cap", "Sprout Cap"), ("earmuffs", "Earmuffs"), ("nightcap", "Nightcap"),
            ("blossom_wreath", "Blossom Wreath"), ("sunflower_wreath", "Sunflower Wreath"), ("rosehip_wreath", "Rosehip Wreath"), ("holly_wreath", "Holly Wreath"),
            ("brass_goggles", "Brass Goggles"), ("sentry_helm", "Sentry Helm"), ("cloud_hood", "Cloud Hood"), ("vane_cap", "Vane Cap"),
        ];

        // A hat is for wearing: it fetches nothing, so one given for a deed is never sold by mistake.
        foreach ((string id, string name) in hats)
        {
            Add(id, name, ItemKind.Hat);
        }

        items.AddRange(WaterItems());

        foreach (FishInfo fish in Fish.Where(fish => fish.Id != "old_boot"))
        {
            ItemInfo caught = items.First(item => item.Id == fish.Id);
            Add("roe_" + fish.Id, caught.Name + " Roe", ItemKind.Artisan, (caught.Price / 2) + 20, 80, 8);
            machines.Add(new MachineRecipe { Machine = "fish_pond", Input = fish.Id, Output = "roe_" + fish.Id, Days = fish.Difficulty >= 60 ? 3 : 2 });
        }

        foreach (FishInfo fish in Fish.Where(fish => fish.Id != "old_boot"))
        {
            ItemInfo source = items.First(item => item.Id == fish.Id);
            Add("smoked_" + fish.Id, "Smoked " + source.Name, ItemKind.Artisan, source.Price * 2, source.Fill + 80, source.Health + 10);
            machines.Add(new MachineRecipe { Machine = "fish_smoker", Input = fish.Id, Output = "smoked_" + fish.Id, Days = 1 });
        }

        foreach (CropInfo crop in Crops.Values.Where(crop => crop.HasSeed))
        {
            machines.Add(new MachineRecipe { Machine = "seed_maker", Input = crop.Id, Output = crop.Id + "_seeds", Count = crop.SeedPrice > crop.Price ? 1 : 2, Days = 1 });
        }

        foreach ((string shellfish, int weight) in (ReadOnlySpan<(string, int)>)[("crayfish", 6), ("mussel", 6), ("snail", 4), ("oyster", 3), ("lobster", 1)])
        {
            machines.Add(new MachineRecipe { Machine = "crab_pot", Input = "bait", Output = shellfish, Weight = weight, Days = 1 });
        }

        foreach ((string part, int weight) in (ReadOnlySpan<(string, int)>)[("brass_cog", 5), ("coil_spring", 3), ("pressure_valve", 1), ("piston_rod", 1)])
        {
            machines.Add(new MachineRecipe { Machine = "salvage_sorter", Input = "scrap_brass", InputCount = 3, Output = part, Weight = weight, Days = 1 });
        }

        machines.Add(new MachineRecipe { Machine = "aether_condenser", Input = "crystal", InputCount = 2, Output = "aether_cell", Days = 4 });
        machines.Add(new MachineRecipe { Machine = "steam_cooker", Input = "egg", Output = "onsen_egg", Days = 1 });
        machines.Add(new MachineRecipe { Machine = "steam_cooker", Input = "flour", InputCount = 2, Output = "steamed_bun", Days = 1 });
        machines.AddRange(DelveMachines());
        machines.AddRange(HarvestMachines());
        Machines = machines;

        Slimes =
        [
            new() { Id = "green", Name = "Meadow Slime", Product = "slime_gel", Count = 2, Days = 1, Wild = "slime", Underground = false, Hint = "Wild above ground: the forest, the river and, while there is no warden, the farm of an evening." },
            new() { Id = "blue", Name = "Cave Slime", Product = "dew_jelly", Days = 2, Wild = "slime", Underground = true, Hint = "The slimes of the mine's upper floors are not quite what they seem." },
            new() { Id = "ember", Name = "Ember Slime", Product = "ember_jelly", Days = 2, Wild = "ember", Hint = "Glowing far down the mine, below the tenth floor." },
            new() { Id = "magma", Name = "Magma Slime", Product = "magma_jelly", Days = 3, Wild = "magma_slime", Hint = "At home on the slopes of the volcano." },
            new() { Id = "amber", Name = "Amber Slime", Product = "amber_jelly", Days = 2, Parents = ["green", "ember"], Chance = 50, Hint = "Something leafy and something fiery, left together overnight." },
            new() { Id = "violet", Name = "Violet Slime", Product = "violet_jelly", Days = 2, Parents = ["blue", "ember"], Chance = 50, Hint = "A cold cave dweller that has taken to a warm friend." },
            new() { Id = "pearl", Name = "Pearl Slime", Product = "pearl_jelly", Days = 3, Parents = ["magma", "blue"], Chance = 30, Hint = "Where the volcano's own meets the cave's, the steam makes something shine." },
            new() { Id = "prism", Name = "Prism Slime", Product = "prism_jelly", Days = 3, Parents = ["amber", "violet"], Chance = 20, Hint = "Rarest of all: two young of sunset colors, brought together." },
        ];

        // A jar is never sold, so that catching cannot pay by itself. What the tavern's supper earns: its own pie, and keepsakes that fetch nothing.
        Add("hearth_pie", "Hearth Pie", ItemKind.Food, 320, 680, 80, BuffKind.Might);
        Add("supper_board", "Supper Board", ItemKind.Placeable);
        Add("supper_candelabra", "Tavern Candelabra", ItemKind.Placeable);

        Add("slime_jar", "Slime Jar", ItemKind.Special, supply: true);

        foreach (SlimeInfo slime in Slimes)
        {
            Add("jar_" + slime.Id, "Jarred " + slime.Name, ItemKind.Special, supply: true);
        }

        Add("dew_jelly", "Dew Jelly", ItemKind.Resource, 60);
        Add("ember_jelly", "Ember Jelly", ItemKind.Resource, 90);
        Add("magma_jelly", "Magma Jelly", ItemKind.Resource, 180);
        Add("amber_jelly", "Amber Jelly", ItemKind.Resource, 110);
        Add("violet_jelly", "Violet Jelly", ItemKind.Resource, 130);
        Add("pearl_jelly", "Pearl Jelly", ItemKind.Resource, 270);
        Add("prism_jelly", "Prism Jelly", ItemKind.Resource, 420);
        Add("jelly_pudding", "Jelly Pudding", ItemKind.Food, 150, 440, 45);
        Add("gel_boots", "Gel Soles", ItemKind.Boots, 150);
        Add("jelly_lantern", "Jelly Lantern", ItemKind.Placeable, 60);
        Add("firefly_jar", "Firefly Jar", ItemKind.Placeable, 60);
        Add("coral_lamp", "Coral Lamp", ItemKind.Placeable, 80);
        Add("tiki_torch", "Tiki Torch", ItemKind.Placeable, 40);
        Add("wisp_lantern", "Wisp Lantern", ItemKind.Placeable, 60);
        Add("starfish_mobile", "Starfish Mobile", ItemKind.Placeable, 40);
        Add("slime_statue", "Slime Statue", ItemKind.Placeable, 40);
        Add("prism_lamp", "Prism Lamp", ItemKind.Placeable, 100);

        Recipes =
        [
            new() { Output = "easel", Ingredients = Cost(("wood", 20), ("linen_bolt", 2)), Teacher = "teasel" },
            new() { Output = "canvas", Ingredients = Cost(("linen_bolt", 1), ("wood", 2)), Teacher = "teasel" },
            new() { Output = "slime_jar", Ingredients = Cost(("stone", 5), ("sap", 3), ("copper_ore", 3)), Teacher = "odile" },
            new() { Output = "hearth_pie", Ingredients = Cost(("wheat", 2), ("wild_mushroom", 2), ("egg", 1)), Teacher = "juniper", Renown = 60 },
            new() { Output = "jelly_pudding", Ingredients = Cost(("dew_jelly", 1), ("milk", 1)), Teacher = "juniper" },
            new() { Output = "gel_boots", Ingredients = Cost(("amber_jelly", 2), ("violet_jelly", 2), ("cloth", 1)), Teacher = "odile" },
            new() { Output = "jelly_lantern", Ingredients = Cost(("ember_jelly", 2), ("iron_bar", 1)), Teacher = "odile", Home = 1 },
            new() { Output = "slime_statue", Ingredients = Cost(("slime_gel", 20), ("stone", 20)), Teacher = "odile" },
            new() { Output = "prism_lamp", Ingredients = Cost(("prism_jelly", 2), ("gold_bar", 1)), Teacher = "odile", Home = 2 },
            new() { Output = "firefly_jar", Ingredients = Cost(("firefly", 3), ("copper_bar", 1), ("wood", 5)), Teacher = "elowen" },
            new() { Output = "coral_lamp", Ingredients = Cost(("coral", 2), ("copper_bar", 1)), Teacher = "finn" },
            new() { Output = "tiki_torch", Ingredients = Cost(("tiki_charm", 1), ("wood", 8), ("sap", 3)), Teacher = "rowan" },
            new() { Output = "wisp_lantern", Ingredients = Cost(("wisp_dust", 2), ("iron_bar", 1)), Teacher = "cassius", Home = 1 },
            new() { Output = "starfish_mobile", Ingredients = Cost(("starfish", 3), ("fiber", 8), ("wood", 4)), Teacher = "halvard" },
            new() { Output = "chest", Ingredients = Cost(("wood", 30)), Teacher = "rowan" },
            new() { Output = "mill", Ingredients = Cost(("wood", 30), ("stone", 20), ("copper_bar", 1)), Teacher = "tamsin" },
            new() { Output = "oat_cookies", Ingredients = Cost(("rolled_oats", 1), ("honey", 1), ("egg", 1)), Teacher = "marigold" },
            new() { Output = "cornbread", Ingredients = Cost(("cornmeal", 1), ("egg", 1), ("milk", 1)), Teacher = "hazel" },
            new() { Output = "rye_bread", Ingredients = Cost(("rye_flour", 2)), Teacher = "orrin" },
            new() { Output = "poppy_cake", Ingredients = Cost(("flour", 1), ("poppy", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "rice_cakes", Ingredients = Cost(("rice_flour", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "yam_pie", Ingredients = Cost(("yam", 1), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "cucumber_sandwich", Ingredients = Cost(("cucumber", 2), ("bread", 1)), Teacher = "juniper" },
            new() { Output = "strawberry_shortcake", Ingredients = Cost(("strawberry", 2), ("flour", 1), ("milk", 1)), Teacher = "marigold" },
            new() { Output = "radish_slaw", Ingredients = Cost(("radish", 2), ("carrot", 1)), Teacher = "marigold" },
            new() { Output = "leek_tart", Ingredients = Cost(("leek", 2), ("flour", 1), ("egg", 1)), Teacher = "elowen" },
            new() { Output = "zucchini_bread", Ingredients = Cost(("zucchini", 2), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "lavender_shortbread", Ingredients = Cost(("lavender", 2), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "pansy_salad", Ingredients = Cost(("pansy", 2), ("lettuce", 1)), Teacher = "marigold" },
            new() { Output = "sunflower_loaf", Ingredients = Cost(("sunflower", 1), ("flour", 2)), Teacher = "hazel" },
            new() { Output = "turnip_stew", Ingredients = Cost(("turnip", 2), ("potato", 1), ("milk", 1)), Teacher = "orrin" },
            new() { Output = "glazed_roots", Ingredients = Cost(("winterroot", 2), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "cabbage_rolls", Ingredients = Cost(("frost_cabbage", 1), ("rice", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "snow_pea_stir_fry", Ingredients = Cost(("snow_pea", 3), ("rice", 1)), Teacher = "marigold" },
            new() { Output = "loach_fry", Ingredients = Cost(("ore_loach", 2), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "tench_pie", Ingredients = Cost(("gloom_tench", 1), ("potato", 1), ("flour", 1)), Teacher = "finn" },
            new() { Output = "herbed_chub", Ingredients = Cost(("moat_chub", 1), ("mint_herb", 2)), Teacher = "finn" },
            new() { Output = "sprout_gratin", Ingredients = Cost(("brussels_sprout", 2), ("cheese", 1), ("bread", 1)), Teacher = "hazel" },
            new() { Output = "hazel_trout", Ingredients = Cost(("trout", 1), ("hazelnut", 2)), Teacher = "finn" },
            new() { Output = "catfish_gumbo", Ingredients = Cost(("catfish", 1), ("pepper", 1), ("rice", 1)), Teacher = "juniper" },
            new() { Output = "salmon_bake", Ingredients = Cost(("salmon", 1), ("leek", 1), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "pickled_mackerel", Ingredients = Cost(("mackerel", 1), ("onion", 1), ("garlic", 1)), Teacher = "finn" },
            new() { Output = "flounder_fillets", Ingredients = Cost(("flounder", 1), ("flour", 1), ("lemon", 1)), Teacher = "finn" },
            new() { Output = "glazed_eel", Ingredients = Cost(("eel", 1), ("honey", 1), ("rice", 1)), Teacher = "hazel" },
            new() { Output = "octopus_salad", Ingredients = Cost(("octopus", 1), ("lettuce", 1), ("lemon", 1)), Teacher = "hazel" },
            new() { Output = "glowcap_soup", Ingredients = Cost(("glowcap", 2), ("milk", 1)), Teacher = "marigold" },
            new() { Output = "glowcap_risotto", Ingredients = Cost(("glowcap", 1), ("rice", 1), ("cheese", 1)), Teacher = "hazel" },
            new() { Output = "myrtle_posset", Ingredients = Cost(("bog_myrtle", 2), ("milk", 1), ("honey", 1)), Teacher = "marigold" },
            new() { Output = "cauliflower_gratin", Ingredients = Cost(("cauliflower", 1), ("cheese", 1), ("milk", 1)), Teacher = "hazel" },
            new() { Output = "plum_crumble", Ingredients = Cost(("plum", 2), ("flour", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "jewel_salad", Ingredients = Cost(("orange", 2), ("pomegranate", 1), ("mint_herb", 1)), Teacher = "marigold" },
            new() { Output = "olive_focaccia", Ingredients = Cost(("olive", 2), ("flour", 1)), Teacher = "hazel" },
            new() { Output = "honeyed_porridge", Ingredients = Cost(("oats", 2), ("milk", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "goat_custard", Ingredients = Cost(("duck_egg", 2), ("goat_milk", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "yak_toastie", Ingredients = Cost(("yak_cheese", 1), ("bread", 1)), Teacher = "hazel" },
            new() { Output = "grape_plate", Ingredients = Cost(("grape", 2), ("cheese", 1), ("bread", 1)), Teacher = "marigold" },
            new() { Output = "cream_soup", Ingredients = Cost(("large_milk", 1), ("potato", 2), ("leek", 1)), Teacher = "hazel" },
            new() { Output = "saffron_buns", Count = 2, Ingredients = Cost(("saffron", 1), ("flour", 2), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "stuffed_artichoke", Ingredients = Cost(("artichoke", 2), ("bread", 1), ("cheese", 1)), Teacher = "hazel" },
            new() { Output = "lettuce_wrap", Ingredients = Cost(("lettuce", 2), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "asparagus_soup", Ingredients = Cost(("asparagus", 2), ("milk", 1)), Teacher = "marigold" },
            new() { Output = "raspberry_fool", Ingredients = Cost(("raspberry", 2), ("milk", 1)), Teacher = "hazel" },
            new() { Output = "broccoli_bake", Ingredients = Cost(("broccoli", 2), ("cheese", 1), ("flour", 1)), Teacher = "elowen" },
            new() { Output = "gem_nursery", Ingredients = Cost(("stone", 40), ("copper_bar", 2), ("iron_bar", 2), ("gold_bar", 1)), Teacher = "cassius", Home = 2 },
            new() { Output = "fish_pond", Ingredients = Cost(("stone", 30), ("wood", 20)), Teacher = "finn" },
            new() { Output = "compost_bin", Ingredients = Cost(("wood", 20), ("stone", 5)), Teacher = "marigold" },
            new() { Output = "mushroom_log", Ingredients = Cost(("wood", 30), ("sap", 10)), Teacher = "elowen" },
            new() { Output = "worm_bin", Ingredients = Cost(("wood", 20), ("fiber", 15)), Teacher = "finn" },
            new() { Output = "bird_house", Ingredients = Cost(("wood", 25), ("fiber", 5)), Teacher = "rowan" },
            new() { Output = "oil_press", Ingredients = Cost(("wood", 30), ("stone", 10), ("iron_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "mulch", Count = 3, Ingredients = Cost(("wood", 4), ("fiber", 6)), Teacher = "marigold" },
            new() { Output = "waystone", Ingredients = Cost(("stone", 30), ("iron_bar", 2), ("amethyst", 1)), Teacher = "cassius", Home = 1 },
            new() { Output = "bone_meal", Count = 2, Ingredients = Cost(("bone", 1), ("fiber", 4)), Teacher = "marigold" },
            new() { Output = "lightning_rod", Ingredients = Cost(("iron_bar", 2), ("copper_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "windcatcher", Ingredients = Cost(("copper_bar", 2), ("iron_bar", 1), ("cloth", 1), ("wood", 20)), Teacher = "tamsin", Home = 1 },
            new() { Output = "great_sprinkler", Ingredients = Cost(("battery", 1), ("iron_bar", 2), ("gold_bar", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "auto_petter", Ingredients = Cost(("battery", 3), ("iron_bar", 2), ("cloth", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "farm_stand", Ingredients = Cost(("wood", 40), ("fiber", 12)), Teacher = "marigold" },
            new() { Output = "rice_pudding", Ingredients = Cost(("rice", 2), ("milk", 1)), Teacher = "juniper" },
            new() { Output = "truffle_pasta", Ingredients = Cost(("truffle", 1), ("wheat", 2)), Teacher = "hazel" },
            new() { Output = "cheese_salad", Ingredients = Cost(("goat_cheese", 1), ("salad", 1)), Teacher = "hazel" },
            new() { Output = "deviled_eggs", Ingredients = Cost(("quail_egg", 3), ("mayonnaise", 1)), Teacher = "hazel" },
            new() { Output = "nest_noodles", Ingredients = Cost(("quail_egg", 2), ("wheat", 2), ("wild_mushroom", 1)), Teacher = "juniper" },
            new() { Output = "frittata", Ingredients = Cost(("goose_egg", 1), ("onion", 1), ("potato", 1)), Teacher = "hazel" },
            new() { Output = "butter_tea", Ingredients = Cost(("yak_milk", 1), ("tea", 2)), Teacher = "orrin" },
            new() { Output = "maple_custard", Ingredients = Cost(("turkey_egg", 1), ("milk", 1), ("maple_syrup", 1)), Teacher = "hazel" },
            new() { Output = "cheese_souffle", Ingredients = Cost(("turkey_egg", 1), ("cheese", 1), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "tapestry", Ingredients = Cost(("alpaca_cloth", 1), ("wood", 10)), Teacher = "samira" },
            new() { Output = "sushi", Ingredients = Cost(("tuna", 1), ("wheat", 1), ("seaweed", 1)), Teacher = "finn" },
            new() { Output = "caviar_toast", Ingredients = Cost(("caviar", 1), ("bread", 1)), Teacher = "juniper" },
            new() { Output = "jam_roll", Ingredients = Cost(("jam_strawberry", 1), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "apricot_turnover", Ingredients = Cost(("jam_apricot", 1), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "cloudberry_crepes", Ingredients = Cost(("cloudberry_jam", 1), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "honey_cake", Ingredients = Cost(("lavender_honey", 1), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "coconut_macaroon", Count = 2, Ingredients = Cost(("coconut", 3), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "coconut_curry", Ingredients = Cost(("coconut", 3), ("rice", 1), ("pepper", 1)), Teacher = "samira" },
            new() { Output = "potato_salad", Ingredients = Cost(("potato", 2), ("onion", 1), ("duck_mayonnaise", 1)), Teacher = "hazel" },
            new() { Output = "egg_sandwich", Ingredients = Cost(("egg", 2), ("bread", 1), ("goose_mayonnaise", 1)), Teacher = "hazel" },
            new() { Output = "ploughmans_plate", Ingredients = Cost(("bread", 1), ("aged_cheese", 1), ("pickles_onion", 1)), Teacher = "juniper" },
            new() { Output = "truffle_fries", Ingredients = Cost(("potato", 2), ("truffle_oil", 1)), Teacher = "hazel" },
            new() { Output = "garlic_snails", Ingredients = Cost(("snail", 3), ("garlic", 1), ("olive_oil", 1)), Teacher = "elowen" },
            new() { Output = "mushroom_broth", Ingredients = Cost(("dried_mushrooms", 1), ("onion", 1), ("carrot", 1)), Teacher = "elowen" },
            new() { Output = "roe_rolls", Ingredients = Cost(("roe_salmon", 1), ("rice", 1), ("seaweed", 1)), Teacher = "finn" },
            new() { Output = "salmon_toast", Ingredients = Cost(("smoked_salmon", 1), ("bread", 1), ("goat_cheese", 1)), Teacher = "finn" },
            new() { Output = "fence", Count = 4, Ingredients = Cost(("wood", 8)), Teacher = "rowan" },
            new() { Output = "path_stone", Count = 4, Ingredients = Cost(("stone", 4)), Teacher = "orrin" },
            new() { Output = "torch", Count = 2, Ingredients = Cost(("wood", 2), ("sap", 2)), Teacher = "rowan" },
            new() { Output = "workbench", Ingredients = Cost(("wood", 25), ("stone", 5)) },
            new() { Output = "hoe", Ingredients = Cost(("wood", 8), ("stone", 4)), Teacher = "marigold" },
            new() { Output = "watering_can", Ingredients = Cost(("wood", 6), ("stone", 6)), Teacher = "marigold" },
            new() { Output = "rod", Ingredients = Cost(("wood", 8), ("fiber", 6)), Teacher = "finn" },
            new() { Output = "sword", Ingredients = Cost(("wood", 5), ("stone", 10)), Teacher = "rowan" },
            new() { Output = "rowboat", Ingredients = Cost(("wood", 40), ("fiber", 15)), Teacher = "rowan" },
            new() { Output = "game_table", Ingredients = Cost(("wood", 30), ("fiber", 6)), Teacher = "rowan" },
            new() { Output = "campfire", Ingredients = Cost(("wood", 10), ("stone", 8)) },
            new() { Output = "berry_compote", Ingredients = Cost(("blackberry", 3)) },
            new() { Output = "mint_tea", Ingredients = Cost(("mint_herb", 2)) },
            new() { Output = "forager_plate", Ingredients = Cost(("wild_mushroom", 2), ("blackberry", 2)) },
            new() { Output = "mushroom_skewers", Ingredients = Cost(("wild_mushroom", 3)) },
            new() { Output = "bread", Ingredients = Cost(("wheat", 2)), Teacher = "marigold" },
            new() { Output = "salad", Ingredients = Cost(("parsnip", 1), ("mint_herb", 1)), Teacher = "marigold" },
            new() { Output = "bench", Ingredients = Cost(("wood", 20)), Teacher = "rowan" },
            new() { Output = "log_stool", Ingredients = Cost(("wood", 8)), Teacher = "rowan" },
            new() { Output = "posy_jar", Ingredients = Cost(("stone", 4), ("fiber", 2)), Teacher = "marigold" },
            new() { Output = "flower_basket", Ingredients = Cost(("wood", 6), ("fiber", 10)), Teacher = "marigold" },
            new() { Output = "glazed_vase", Ingredients = Cost(("clay", 3), ("coal", 1)), Teacher = "elowen" },
            new() { Output = "bubble_wand", Ingredients = Cost(("wood", 3), ("sap", 3)), Teacher = "yarrow" },
            new() { Output = "bark_boat", Ingredients = Cost(("wood", 2), ("fiber", 2)), Teacher = "finn" },
            new() { Output = "cairn", Ingredients = Cost(("stone", 3)), Teacher = "orrin" },
            new() { Output = "rocking_chair", Ingredients = Cost(("wood", 18), ("fiber", 6)), Teacher = "rowan" },
            new() { Output = "garden_swing", Ingredients = Cost(("wood", 30), ("fiber", 12)), Teacher = "rowan" },
            new() { Output = "hammock", Ingredients = Cost(("wood", 16), ("fiber", 40)), Teacher = "finn" },
            new() { Output = "deck_chair", Ingredients = Cost(("linen_bolt", 2), ("wood", 6)), Teacher = "teasel" },
            new() { Output = "flower_pot", Ingredients = Cost(("stone", 6), ("daffodil", 1)), Teacher = "marigold" },
            new() { Output = "sprinkler", Ingredients = Cost(("copper_bar", 1), ("iron_bar", 1)), Teacher = "marigold", Home = 1 },
            new() { Output = "scarecrow", Ingredients = Cost(("wood", 30), ("fiber", 15), ("coal", 1)), Teacher = "marigold" },
            new() { Output = "furnace", Ingredients = Cost(("stone", 25), ("copper_ore", 10)), Teacher = "bram" },
            new() { Output = "copper_bar", Ingredients = Cost(("copper_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "iron_bar", Ingredients = Cost(("iron_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "gold_bar", Ingredients = Cost(("gold_ore", 5), ("coal", 1)), Teacher = "bram" },
            new() { Output = "brick", Count = 6, Ingredients = Cost(("clay", 6), ("coal", 1)), Teacher = "bram" },
            new() { Output = "steel_bar", Ingredients = Cost(("iron_bar", 2), ("coal", 4), ("sea_salt", 2)), Teacher = "bram", Home = 1 },
            new() { Output = "steel_plate", Count = 2, Ingredients = Cost(("steel_bar", 3), ("coal", 3)), Teacher = "bram", Home = 2 },
            new() { Output = "frost_bar", Ingredients = Cost(("frost_ore", 5), ("steel_bar", 1), ("coal", 3)), Teacher = "bram", Home = 2 },
            new() { Output = "mythril_bar", Ingredients = Cost(("mythril_ore", 6), ("coal", 6), ("cinder_core", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "ember_ring", Ingredients = Cost(("steel_plate", 1), ("fire_opal", 1), ("cinder_core", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "frost_ring", Ingredients = Cost(("frost_plate", 1), ("diamond", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "abyss_ring", Ingredients = Cost(("mythril_plate", 1), ("sentinel_eye", 1), ("rime_shard", 2)), Teacher = "bram", Home = 3 },
            new() { Output = "mythril_plate", Count = 2, Ingredients = Cost(("mythril_bar", 3), ("frost_plate", 1), ("coal", 4)), Teacher = "bram", Home = 3 },
            new() { Output = "frost_plate", Count = 2, Ingredients = Cost(("frost_bar", 3), ("steel_plate", 1), ("coal", 3)), Teacher = "bram", Home = 3 },
            new() { Output = "bait", Count = 5, Ingredients = Cost(("slime_gel", 1), ("fiber", 2)), Teacher = "finn" },
            new() { Output = "health_potion", Ingredients = Cost(("mint_herb", 2), ("slime_gel", 2)), Teacher = "elowen" },
            new() { Output = "vigor_tonic", Ingredients = Cost(("mint_herb", 1), ("blackberry", 3)), Teacher = "elowen" },
            new() { Output = "mushroom_soup", Ingredients = Cost(("wild_mushroom", 3)), Teacher = "juniper" },
            new() { Output = "watercress_soup", Ingredients = Cost(("watercress", 2), ("milk", 1)), Teacher = "elowen" },
            new() { Output = "chestnut_dumplings", Ingredients = Cost(("water_chestnut", 2), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "fish_stew", Ingredients = Cost(("carp", 1), ("potato", 1)), Teacher = "juniper" },
            new() { Output = "berry_tart", Ingredients = Cost(("blackberry", 4), ("wheat", 2)), Teacher = "juniper" },
            new() { Output = "pumpkin_pie", Ingredients = Cost(("pumpkin", 1), ("wheat", 3)), Teacher = "juniper" },
            new() { Output = "omelet", Ingredients = Cost(("egg", 2), ("milk", 1)), Teacher = "hazel" },
            new() { Output = "cheesecake", Ingredients = Cost(("cheese", 1), ("large_egg", 1), ("wheat", 2)), Teacher = "hazel" },
            new() { Output = "hay", Count = 3, Ingredients = Cost(("fiber", 5)), Teacher = "hazel" },
            new() { Output = "sweet_mash", Ingredients = Cost(("hay", 3), ("wheat", 3), ("apple", 1)), Teacher = "hazel" },
            new() { Output = "fertilizer", Count = 5, Ingredients = Cost(("fiber", 5), ("slime_gel", 2)), Teacher = "marigold" },
            new() { Output = "pancakes", Ingredients = Cost(("egg", 1), ("wheat", 2), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "pizza", Ingredients = Cost(("cheese", 1), ("tomato", 1), ("wheat", 2)), Teacher = "juniper" },
            new() { Output = "lemonade", Ingredients = Cost(("lemon", 2), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "lemon_tart", Ingredients = Cost(("lemon", 1), ("wheat", 2), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "poached_pear", Ingredients = Cost(("pear", 2), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "fig_tart", Ingredients = Cost(("fig", 2), ("flour", 1), ("goat_cheese", 1)), Teacher = "hazel" },
            new() { Output = "nettle_soup", Ingredients = Cost(("nettle", 3), ("potato", 1)), Teacher = "elowen" },
            new() { Output = "elderflower_cordial", Ingredients = Cost(("elderflower", 3), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "rosehip_syrup", Ingredients = Cost(("rosehip", 4)), Teacher = "marigold" },
            new() { Output = "spruce_tea", Ingredients = Cost(("spruce_tips", 3)), Teacher = "hazel" },
            new() { Output = "bruschetta", Ingredients = Cost(("olive_oil", 1), ("tomato", 1), ("bread", 1)), Teacher = "juniper" },
            new() { Output = "ratatouille", Ingredients = Cost(("eggplant", 1), ("tomato", 1), ("pepper", 1), ("onion", 1)), Teacher = "juniper" },
            new() { Output = "mushroom_risotto", Ingredients = Cost(("rice", 1), ("wild_mushroom", 2), ("goat_cheese", 1)), Teacher = "juniper" },
            new() { Output = "seafood_paella", Ingredients = Cost(("rice", 1), ("mussel", 2), ("crayfish", 1), ("pepper", 1)), Teacher = "finn" },
            new() { Output = "blueberry_muffin", Count = 2, Ingredients = Cost(("blueberry", 2), ("wheat", 1), ("egg", 1)), Teacher = "marigold" },
            new() { Output = "beet_salad", Ingredients = Cost(("beet", 2), ("goat_cheese", 1), ("hazelnut", 1)), Teacher = "hazel" },
            new() { Output = "melon_sorbet", Ingredients = Cost(("melon", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "fruit_salad", Ingredients = Cost(("apple", 1), ("peach", 1), ("cherry", 1)), Teacher = "juniper" },
            new() { Output = "lotus_dumplings", Ingredients = Cost(("lotus", 1), ("flour", 1)), Teacher = "juniper" },
            new() { Output = "cloudberry_cream", Ingredients = Cost(("cloudberry", 3), ("milk", 1)), Teacher = "hazel" },
            new() { Output = "cattail_fritters", Ingredients = Cost(("cattail", 3), ("flour", 1)), Teacher = "elowen" },
            new() { Output = "cress_sandwich", Ingredients = Cost(("onsen_cress", 2), ("bread", 1)), Teacher = "yarrow" },
            new() { Output = "clifftop_omelet", Ingredients = Cost(("gannet_egg", 2), ("samphire", 1)), Teacher = "halvard" },
            new() { Output = "hot_pot", Ingredients = Cost(("steam_loach", 1), ("onsen_cress", 1), ("steam_fern", 1)), Teacher = "yarrow" },
            new() { Output = "cranberry_sauce", Ingredients = Cost(("cranberry", 3)), Teacher = "juniper" },
            new() { Output = "stuffed_pepper", Ingredients = Cost(("pepper", 2), ("cheese", 1)), Teacher = "juniper" },
            new() { Output = "chowder", Ingredients = Cost(("sardine", 2), ("milk", 1), ("potato", 1)), Teacher = "finn" },
            new() { Output = "fish_taco", Ingredients = Cost(("tuna", 1), ("pepper", 1), ("corn", 1)), Teacher = "finn" },
            new() { Output = "keg", Ingredients = Cost(("wood", 30), ("copper_bar", 1), ("sap", 4)), Teacher = "tamsin" },
            new() { Output = "preserves_jar", Ingredients = Cost(("wood", 40), ("stone", 8), ("coal", 3)), Teacher = "tamsin" },
            new() { Output = "drying_rack", Ingredients = Cost(("wood", 25), ("fiber", 15)), Teacher = "juniper" },
            new() { Output = "trail_mix", Ingredients = Cost(("raisins", 1), ("dried_fruit", 1), ("rolled_oats", 1)), Teacher = "juniper" },
            new() { Output = "mayo_maker", Ingredients = Cost(("wood", 15), ("stone", 15), ("copper_bar", 1)), Teacher = "tamsin" },
            new() { Output = "cheese_press", Ingredients = Cost(("wood", 35), ("stone", 10), ("copper_bar", 2)), Teacher = "tamsin" },
            new() { Output = "loom", Ingredients = Cost(("wood", 40), ("fiber", 30), ("iron_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "recycling_machine", Ingredients = Cost(("wood", 20), ("stone", 20), ("iron_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "bee_house", Ingredients = Cost(("wood", 30), ("sap", 8), ("iron_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "seed_maker", Ingredients = Cost(("wood", 25), ("iron_bar", 1), ("coal", 2)), Teacher = "tamsin", Home = 1 },
            new() { Output = "kiln", Ingredients = Cost(("stone", 40), ("copper_bar", 1)), Teacher = "tamsin" },
            new() { Output = "slab", Count = 4, Ingredients = Cost(("granite", 8)), Teacher = "orrin", Home = 1 },
            new() { Output = "rope", Count = 5, Ingredients = Cost(("fiber", 15)), Teacher = "rowan" },
            new() { Output = "sawmill", Ingredients = Cost(("wood", 40), ("stone", 20), ("copper_bar", 2)), Teacher = "rowan" },
            new() { Output = "tapper", Ingredients = Cost(("wood", 20), ("copper_bar", 2)), Teacher = "tamsin" },
            new() { Output = "fish_smoker", Ingredients = Cost(("wood", 20), ("stone", 20), ("iron_bar", 1)), Teacher = "finn", Home = 1 },
            new() { Output = "crab_pot", Ingredients = Cost(("wood", 25), ("copper_bar", 1)), Teacher = "finn" },
            new() { Output = "bomb", Count = 3, Ingredients = Cost(("coal", 2), ("copper_ore", 3), ("sap", 1)), Teacher = "bram" },
            new() { Output = "firework", Count = 3, Ingredients = Cost(("coal", 2), ("copper_ore", 2), ("fiber", 4)), Teacher = "bram" },
            new() { Output = "paper_lantern", Count = 2, Ingredients = Cost(("fiber", 6), ("sap", 2), ("coal", 1)), Teacher = "halvard" },
            new() { Output = "lantern_line", Ingredients = Cost(("paper_lantern", 3), ("fiber", 6)), Teacher = "teasel" },
            new() { Output = "kite", Ingredients = Cost(("wood", 4), ("fiber", 15)), Teacher = "ione" },
            new() { Output = "ruby_ring", Ingredients = Cost(("ruby", 1), ("iron_bar", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "topaz_ring", Ingredients = Cost(("topaz", 1), ("copper_bar", 1)), Teacher = "bram" },
            new() { Output = "amethyst_ring", Ingredients = Cost(("amethyst", 1), ("copper_bar", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "emerald_ring", Ingredients = Cost(("emerald", 1), ("iron_bar", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "diamond_ring", Ingredients = Cost(("diamond", 1), ("gold_bar", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "signpost", Ingredients = Cost(("wood", 10)), Teacher = "rowan" },
            new() { Output = "bird_feeder", Ingredients = Cost(("wood", 10), ("fiber", 5)), Teacher = "marigold" },
            new() { Output = "gravel_path", Count = 6, Ingredients = Cost(("stone", 3)), Teacher = "orrin" },
            new() { Output = "plank_path", Count = 4, Ingredients = Cost(("wood", 4)), Teacher = "rowan" },
            new() { Output = "brick_path", Count = 4, Ingredients = Cost(("stone", 6), ("coal", 1)), Teacher = "orrin" },
            new() { Output = "mossy_path", Count = 4, Ingredients = Cost(("stone", 4), ("fiber", 4)), Teacher = "elowen" },
            new() { Output = "picnic_blanket", Ingredients = Cost(("fiber", 12)), Teacher = "juniper" },
            new() { Output = "hedge", Count = 4, Ingredients = Cost(("fiber", 8), ("sap", 2)), Teacher = "marigold" },
            new() { Output = "flowering_hedge", Count = 2, Ingredients = Cost(("hedge", 2), ("tulip", 1)), Teacher = "marigold" },
            new() { Output = "topiary", Ingredients = Cost(("hedge", 3), ("sap", 2)), Teacher = "marigold" },
            new() { Output = "stone_wall", Count = 4, Ingredients = Cost(("stone", 8)), Teacher = "rowan" },
            new() { Output = "iron_fence", Count = 4, Ingredients = Cost(("iron_bar", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "stone_lantern", Ingredients = Cost(("stone", 12), ("coal", 1)), Teacher = "rowan" },
            new() { Output = "garden_arch", Ingredients = Cost(("wood", 15), ("fiber", 10)), Teacher = "marigold" },
            new() { Output = "jack_o_lantern", Ingredients = Cost(("pumpkin", 1), ("coal", 1)), Teacher = "marigold" },
            new() { Output = "flower_press", Ingredients = Cost(("wood", 10), ("stone", 5), ("fiber", 5)), Teacher = "elowen" },
            new() { Output = "pressed_frame", Ingredients = Cost(("pressed_flower", 2), ("wood", 5)), Teacher = "elowen" },
            new() { Output = "sundial", Ingredients = Cost(("stone", 15), ("iron_bar", 1)), Teacher = "ione", Home = 1 },
            new() { Output = "moon_dial", Ingredients = Cost(("stone", 10), ("iron_bar", 1), ("star_shard", 2)), Teacher = "ione", Home = 1 },
            new() { Output = "string_lights", Count = 4, Ingredients = Cost(("copper_bar", 1), ("fiber", 4)), Teacher = "tamsin" },
            new() { Output = "potters_wheel", Ingredients = Cost(("wood", 20), ("stone", 10), ("iron_bar", 1)), Teacher = "elowen", Home = 1 },
            new() { Output = "garden_urn", Ingredients = Cost(("clay_pot", 3), ("stone", 4)), Teacher = "elowen" },
            new() { Output = "feathered_cap", Ingredients = Cost(("feather", 12), ("fiber", 10)), Teacher = "teasel" },
            new() { Output = "pedestal", Ingredients = Cost(("stone", 20), ("wood", 5)), Teacher = "rowan" },
            new() { Output = "terrarium", Ingredients = Cost(("wood", 10), ("fiber", 10), ("copper_bar", 1)), Teacher = "elowen" },
            new() { Output = "race_post", Ingredients = Cost(("wood", 20), ("fiber", 10)), Teacher = "rowan" },
            new() { Output = "bird_bath", Ingredients = Cost(("stone", 25)), Teacher = "rowan" },
            new() { Output = "flower_bed", Ingredients = Cost(("fiber", 5), ("daffodil", 2)), Teacher = "marigold" },
            new() { Output = "hay_bale", Ingredients = Cost(("hay", 5)), Teacher = "hazel" },
            new() { Output = "pinwheel", Ingredients = Cost(("wood", 5), ("fiber", 6)), Teacher = "rowan" },
            new() { Output = "gnome", Ingredients = Cost(("stone", 10), ("copper_bar", 1)), Teacher = "juniper" },
            new() { Output = "lamp_post", Ingredients = Cost(("wood", 10), ("iron_bar", 1), ("ember_shard", 1)), Teacher = "bram", Home = 1 },
            new() { Output = "lobster_dinner", Ingredients = Cost(("lobster", 1), ("potato", 1)), Teacher = "juniper" },
            new() { Output = "mussel_soup", Ingredients = Cost(("mussel", 2), ("milk", 1)), Teacher = "juniper" },
            new() { Output = "oyster_stew", Ingredients = Cost(("oyster", 2), ("wheat", 1)), Teacher = "juniper" },
            new() { Output = "maple_candy", Ingredients = Cost(("maple_syrup", 1)), Teacher = "juniper" },
            new() { Output = "garlic_bread", Ingredients = Cost(("garlic", 1), ("wheat", 2)), Teacher = "juniper" },
            new() { Output = "carrot_cake", Ingredients = Cost(("carrot", 2), ("egg", 1), ("wheat", 1)), Teacher = "hazel" },
            new() { Output = "borscht", Ingredients = Cost(("beet", 2), ("onion", 1)), Teacher = "wren" },
            new() { Output = "kale_soup", Ingredients = Cost(("kale", 1), ("potato", 1), ("garlic", 1)), Teacher = "orrin" },
            new() { Output = "grilled_char", Ingredients = Cost(("char", 1), ("mint_herb", 1)), Teacher = "orrin" },
            new() { Output = "arrow", Count = 10, Ingredients = Cost(("wood", 2), ("stone", 1)), Teacher = "sable" },
            new() { Output = "harvest_golem", Ingredients = Cost(("stone", 50), ("chitin", 5), ("gold_bar", 1)), Teacher = "orrin", Home = 2 },
            new() { Output = "cask", Ingredients = Cost(("wood", 40), ("iron_bar", 1), ("sap", 6)), Teacher = "tamsin", Home = 1 },
            new() { Output = "homing_charm", Count = 2, Ingredients = Cost(("fiber", 8), ("sap", 4), ("copper_bar", 1)), Teacher = "elowen" },
            new() { Output = "leather_boots", Ingredients = Cost(("boar_hide", 4), ("fiber", 10)), Teacher = "sable" },
            new() { Output = "springheel_boots", Ingredients = Cost(("toad_skin", 5), ("cloth", 1)), Teacher = "elowen" },
            new() { Output = "ember_boots", Ingredients = Cost(("ember_shard", 6), ("iron_bar", 3)), Teacher = "bram", Home = 1 },
            new() { Output = "buccaneer_coat", Ingredients = Cost(("cloth", 2), ("ancient_coin", 12), ("iron_bar", 3), ("captains_spyglass", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "crocskin_vest", Ingredients = Cost(("croc_hide", 14), ("boar_hide", 4), ("iron_bar", 3), ("croc_crown", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "cinder_plate", Ingredients = Cost(("steel_plate", 3), ("obsidian", 8), ("cinder_core", 3), ("titan_heart", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "frost_mail", Ingredients = Cost(("frost_plate", 3), ("yeti_fur", 8), ("rime_crown", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "mythril_hauberk", Ingredients = Cost(("mythril_plate", 3), ("frost_plate", 1), ("warden_sigil", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "drakescale_plate", Ingredients = Cost(("mythril_plate", 2), ("obsidian", 8), ("salamander_hide", 4), ("drake_fang", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "hoarfang_boots", Ingredients = Cost(("frost_plate", 1), ("wolf_pelt", 10), ("yeti_fur", 4), ("hoarfang_pelt", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "leviathan_ring", Ingredients = Cost(("mythril_plate", 1), ("pearl", 3), ("leviathan_tooth", 1)), Teacher = "bram", Home = 3 },
            new() { Output = "wyrmscale_boots", Ingredients = Cost(("wyrm_scale", 1), ("golem_core", 1), ("gold_bar", 2)), Teacher = "bram", Home = 2 },
            new() { Output = "cactus_salad", Ingredients = Cost(("cactus_fruit", 2), ("mint_herb", 1)), Teacher = "juniper" },
            new() { Output = "sunfruit_tart", Ingredients = Cost(("sunfruit", 1), ("wheat", 2), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "banana_bread", Ingredients = Cost(("banana", 2), ("wheat", 2), ("egg", 1)), Teacher = "hazel" },
            new() { Output = "pineapple_smoothie", Ingredients = Cost(("pineapple", 1), ("banana", 1), ("milk", 1)), Teacher = "juniper" },
            new() { Output = "pineapple_rice", Ingredients = Cost(("pineapple", 1), ("rice", 2), ("pepper", 1)), Teacher = "samira" },
            new() { Output = "star_lamp", Ingredients = Cost(("star_shard", 2), ("iron_bar", 1), ("wood", 10)), Teacher = "ione", Home = 1 },
            new() { Output = "star_ring", Ingredients = Cost(("star_shard", 3), ("gold_bar", 1)), Teacher = "ione", Home = 2 },
            new() { Output = "whale_vane", Ingredients = Cost(("cloud_amber", 2), ("copper_bar", 1), ("wood", 6)), Teacher = "ione" },
            new() { Output = "hand_drum", Ingredients = Cost(("wood", 15), ("boar_hide", 2)), Teacher = "lark" },
            new() { Output = "wind_chime", Ingredients = Cost(("copper_bar", 1), ("shell", 3)), Teacher = "lark" },
            new() { Output = "cauldron", Ingredients = Cost(("iron_bar", 2), ("stone", 20)), Teacher = "odile", Home = 1 },
            new() { Output = "dye_vat", Ingredients = Cost(("wood", 20), ("stone", 10), ("copper_bar", 2)), Teacher = "teasel" },
            new() { Output = "woven_rug", Ingredients = Cost(("linen_bolt", 4)), Teacher = "teasel" },
            new() { Output = "flag_garland", Ingredients = Cost(("linen_bolt", 2), ("fiber", 5)), Teacher = "teasel" },
            new() { Output = "pennant", Ingredients = Cost(("linen_bolt", 2), ("wood", 6)), Teacher = "teasel" },
            new() { Output = "dress_form", Ingredients = Cost(("cloth", 1), ("linen_bolt", 2), ("wood", 10)), Teacher = "teasel" },
            new() { Output = "earmuffs", Ingredients = Cost(("cloth", 1), ("wool", 1)), Teacher = "teasel" },
            new() { Output = "nightcap", Ingredients = Cost(("linen_bolt", 2), ("fiber", 5)), Teacher = "teasel" },
            new() { Output = "sprout_cap", Ingredients = Cost(("fiber", 20), ("mint_herb", 2)), Teacher = "elowen" },
            new() { Output = "bug_hotel", Ingredients = Cost(("wood", 25), ("fiber", 10), ("clay", 3)), Teacher = "elowen" },
            new() { Output = "blossom_wreath", Ingredients = Cost(("daffodil", 2), ("fiber", 3)), Teacher = "marigold" },
            new() { Output = "sunflower_wreath", Ingredients = Cost(("sunflower", 1), ("fiber", 3)), Teacher = "marigold" },
            new() { Output = "rosehip_wreath", Ingredients = Cost(("rosehip", 2), ("fiber", 3)), Teacher = "marigold" },
            new() { Output = "holly_wreath", Ingredients = Cost(("holly", 2), ("fiber", 3)), Teacher = "marigold" },
            new() { Output = "sun_hat", Ingredients = Cost(("linen_bolt", 3), ("fiber", 5)), Teacher = "teasel" },
            new() { Output = "knit_cap", Ingredients = Cost(("cloth", 1), ("fiber", 5)), Teacher = "teasel" },
            new() { Output = "flat_cap", Ingredients = Cost(("cloth", 1), ("fiber", 3)), Teacher = "teasel" },
            new() { Output = "sailor_cap", Ingredients = Cost(("linen_bolt", 2), ("fiber", 3)), Teacher = "teasel" },
            new() { Output = "pith_helmet", Ingredients = Cost(("linen_bolt", 2), ("wood", 4)), Teacher = "teasel" },
            new() { Output = "fez", Ingredients = Cost(("cloth", 1), ("fiber", 2)), Teacher = "teasel" },
            new() { Output = "bowler_hat", Ingredients = Cost(("cloth", 2), ("fiber", 3)), Teacher = "teasel" },
            new() { Output = "boater", Ingredients = Cost(("fiber", 6), ("linen_bolt", 1)), Teacher = "teasel" },
            new() { Output = "sou_wester", Ingredients = Cost(("linen_bolt", 2), ("sap", 2)), Teacher = "teasel" },
            new() { Output = "bonnet", Ingredients = Cost(("linen_bolt", 1), ("fiber", 3), ("pressed_flower", 1)), Teacher = "teasel" },
            new() { Output = "bucket_hat", Ingredients = Cost(("cloth", 1), ("fiber", 4)), Teacher = "teasel" },
            new() { Output = "cowboy_hat", Ingredients = Cost(("linen_bolt", 2), ("hay", 4)), Teacher = "teasel" },
            new() { Output = "khopesh", Ingredients = Cost(("king_seal", 1), ("gold_bar", 2), ("spirit_ash", 3)), Teacher = "cassius", Home = 2 },
            new() { Output = "scarab_ring", Ingredients = Cost(("scarab_shell", 10), ("gold_bar", 1)), Teacher = "cassius", Home = 2 },
            new() { Output = "linen_boots", Ingredients = Cost(("linen_wrap", 6), ("spirit_ash", 2)), Teacher = "elowen" },
            new() { Output = "sun_veil", Ingredients = Cost(("serpent_scale", 5), ("cloth", 1)), Teacher = "tamsin" },
            new() { Output = "frostberry_pie", Ingredients = Cost(("frostberry", 3), ("wheat", 2)), Teacher = "juniper" },
            new() { Output = "smelt_fry", Ingredients = Cost(("smelt", 2), ("pine_nut", 1)), Teacher = "finn" },
            new() { Output = "burbot_chowder", Ingredients = Cost(("burbot", 1), ("milk", 1), ("pine_nut", 1)), Teacher = "juniper" },
            new() { Output = "winter_tonic", Ingredients = Cost(("ice_bloom", 1), ("frostberry", 2)), Teacher = "elowen" },
            new() { Output = "fur_boots", Ingredients = Cost(("yeti_fur", 5), ("wolf_pelt", 4), ("cloth", 1)), Teacher = "sable" },
            new() { Output = "ice_lantern", Ingredients = Cost(("frost_ore", 4), ("sap", 4)), Teacher = "orrin" },
            new() { Output = "ice_sculpture", Ingredients = Cost(("frost_ore", 12)), Teacher = "orrin" },
            new() { Output = "diving_helmet", Ingredients = Cost(("copper_bar", 5), ("iron_bar", 2), ("cloth", 1), ("sap", 10)), Teacher = "finn", Home = 1 },
            new() { Output = "kelp_broth", Ingredients = Cost(("kelp", 3), ("mint_herb", 1)), Teacher = "juniper" },
            new() { Output = "urchin_roll", Ingredients = Cost(("sea_urchin", 2), ("rice", 1), ("kelp", 1)), Teacher = "juniper" },
            new() { Output = "pearl_ring", Ingredients = Cost(("pearl", 2), ("gold_bar", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "flippers", Ingredients = Cost(("shark_tooth", 4), ("glow_jelly", 4)), Teacher = "finn" },
            new() { Output = "jelly_lamp", Ingredients = Cost(("glow_jelly", 4), ("copper_bar", 1)), Teacher = "tamsin" },
            new() { Output = "sea_glass_lamp", Ingredients = Cost(("sea_glass", 4), ("copper_bar", 1)), Teacher = "finn" },
            new() { Output = "ships_wheel", Ingredients = Cost(("wood", 20), ("shark_tooth", 2), ("iron_bar", 1)), Teacher = "rowan", Home = 1 },
            new() { Output = "obsidian_blade", Ingredients = Cost(("obsidian", 15), ("fire_opal", 1), ("gold_bar", 3)), Teacher = "bram", Home = 2 },
            new() { Output = "fire_opal_ring", Ingredients = Cost(("fire_opal", 2), ("gold_bar", 1)), Teacher = "bram", Home = 2 },
            new() { Output = "salamander_boots", Ingredients = Cost(("salamander_hide", 6), ("sulfur", 5), ("iron_bar", 2)), Teacher = "sable", Home = 1 },
            new() { Output = "lava_lamp", Ingredients = Cost(("obsidian", 3), ("sulfur", 3), ("iron_bar", 1)), Teacher = "tamsin", Home = 1 },
            new() { Output = "obsidian_obelisk", Ingredients = Cost(("obsidian", 20), ("stone", 20)), Teacher = "orrin" },
            new() { Output = "lamp_oil", Count = 2, Ingredients = Cost(("blenny", 3), ("sea_salt", 1)), Teacher = "halvard" },
            new() { Output = "samphire_salad", Ingredients = Cost(("samphire", 3), ("sea_salt", 1)), Teacher = "juniper" },
            new() { Output = "cod_stew", Ingredients = Cost(("cod", 1), ("limpet", 2), ("potato", 1)), Teacher = "juniper" },
            new() { Output = "oilskin_hat", Ingredients = Cost(("cloth", 1), ("lamp_oil", 3), ("fiber", 5)), Teacher = "halvard" },
            new() { Output = "sea_boots", Ingredients = Cost(("barnacle", 8), ("petrel_feather", 6), ("cloth", 1)), Teacher = "halvard" },
            new() { Output = "harbor_lamp", Ingredients = Cost(("lodestone", 2), ("iron_bar", 1), ("lamp_oil", 1)), Teacher = "halvard", Home = 1 },
            new() { Output = "seekers_needle", Ingredients = Cost(("lodestone", 1), ("copper_bar", 2)), Teacher = "halvard" },
            new() { Output = "buoy", Ingredients = Cost(("wood", 20), ("fiber", 6), ("barnacle", 2)), Teacher = "halvard" },
            new() { Output = "anchor", Ingredients = Cost(("iron_bar", 3), ("barnacle", 4)), Teacher = "halvard", Home = 1 },
            new() { Output = "wooden_bucket", Ingredients = Cost(("wood", 4), ("fiber", 6)), Teacher = "yarrow" },
            new() { Output = "bamboo_screen", Count = 2, Ingredients = Cost(("wood", 12), ("fiber", 14)), Teacher = "yarrow" },
            new() { Output = "bath_tub", Ingredients = Cost(("wood", 30), ("copper_bar", 1), ("mineral_salts", 3)), Teacher = "yarrow" },
            new() { Output = "bamboo_hat", Ingredients = Cost(("fiber", 24), ("sap", 2)), Teacher = "yarrow" },
            new() { Output = "steam_cooker", Ingredients = Cost(("iron_bar", 2), ("stone", 25), ("mineral_salts", 4)), Teacher = "yarrow", Home = 1 },
            new() { Output = "yuzu_tea", Ingredients = Cost(("yuzu", 2), ("honey", 1)), Teacher = "yarrow" },
            new() { Output = "brass_bar", Ingredients = Cost(("scrap_brass", 4), ("coal", 1)), Teacher = "bram" },
            new() { Output = "clockwork_sprinkler", Ingredients = Cost(("brass_bar", 2), ("brass_cog", 4), ("coil_spring", 2)), Teacher = "tamsin", Home = 2 },
            new() { Output = "gear_lamp", Ingredients = Cost(("brass_bar", 1), ("brass_cog", 2)), Teacher = "tamsin", Home = 2 },
            new() { Output = "clockwork_bird", Ingredients = Cost(("brass_cog", 2), ("coil_spring", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "aviator_cap", Ingredients = Cost(("brass_bar", 1), ("brass_cog", 1), ("fiber", 12)), Teacher = "tamsin", Home = 2 },
            new() { Output = "piston_boots", Ingredients = Cost(("piston_rod", 2), ("coil_spring", 4), ("boar_hide", 2)), Teacher = "bram", Home = 2 },
            new() { Output = "brass_orrery", Ingredients = Cost(("brass_bar", 3), ("logic_drum", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "salvage_sorter", Ingredients = Cost(("brass_bar", 2), ("brass_cog", 2), ("wood", 20)), Teacher = "tamsin", Home = 2 },
            new() { Output = "aether_condenser", Ingredients = Cost(("brass_bar", 3), ("copper_bar", 3), ("coil_spring", 4)), Teacher = "tamsin", Home = 2 },
            new() { Output = "sky_sorbet", Ingredients = Cost(("sky_melon", 1), ("honey", 1)), Teacher = "juniper" },
            new() { Output = "ember_stew", Ingredients = Cost(("ember_chili", 2), ("potato", 1), ("tomato", 1)), Teacher = "juniper" },
            new() { Output = "silver_bake", Ingredients = Cost(("silver_bean", 3), ("cheese", 1)), Teacher = "juniper" },
            new() { Output = "gourd_soup", Ingredients = Cost(("gear_gourd", 1), ("milk", 1)), Teacher = "marigold" },
            new() { Output = "glimmer_tart", Ingredients = Cost(("glimmerberry", 3), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "steam_fountain", Ingredients = Cost(("brass_bar", 2), ("pressure_valve", 2), ("stone", 20)), Teacher = "orrin", Home = 2 },
            new() { Output = "storm_bell", Ingredients = Cost(("brass_bar", 2), ("skystone", 3), ("wood", 10)), Teacher = "tamsin", Home = 2 },
            new() { Output = "cloud_globe", Ingredients = Cost(("skystone", 2), ("brass_cog", 2), ("crystal", 1)), Teacher = "tamsin", Home = 2 },
            new() { Output = "skyberry_tart", Ingredients = Cost(("skyberry", 3), ("flour", 1), ("egg", 1)), Teacher = "juniper" },
            new() { Output = "cloud_broth", Ingredients = Cost(("cloud_cap", 2), ("onion", 1), ("milk", 1)), Teacher = "juniper" },
        ];

        Enemies = new EnemyInfo[]
        {
            new() { Id = "slime", Name = "Slime", Health = 24, Damage = 6, Speed = 1.4f, Drops = Loot(("slime_gel", 0.8f), ("sap", 0.2f)) },
            new() { Id = "bat", Name = "Cave Bat", Health = 18, Damage = 7, Speed = 2.8f, Drops = Loot(("bat_wing", 0.5f), ("coal", 0.2f)) },
            new() { Id = "boar", Name = "Wild Boar", Health = 45, Damage = 11, Speed = 2.2f, Move = EnemyMove.Charge, Drops = Loot(("boar_hide", 0.7f), ("wild_mushroom", 0.3f)) },
            new() { Id = "skeleton", Name = "Skeleton", Health = 60, Damage = 14, Speed = 1.8f, Drops = Loot(("bone", 0.7f), ("iron_ore", 0.3f)) },
            new() { Id = "wisp", Name = "Wisp", Health = 40, Damage = 13, Speed = 2.5f, Drops = Loot(("wisp_dust", 0.7f), ("crystal", 0.2f)) },
            new() { Id = "sporeling", Name = "Sporeling", Health = 30, Damage = 8, Speed = 1.2f, Move = EnemyMove.Spit, Shot = "spore", Drops = Loot(("wild_mushroom", 0.7f), ("fiber", 0.4f)) },
            new() { Id = "crab", Name = "Shore Crab", Health = 36, Damage = 9, Speed = 1.6f, Drops = Loot(("shell", 0.7f), ("coral", 0.25f)) },
            new() { Id = "spider", Name = "Cave Spider", Health = 48, Damage = 12, Speed = 2.6f, Move = EnemyMove.Pounce, Drops = Loot(("fiber", 0.7f), ("coal", 0.3f), ("amethyst", 0.05f)) },
            new() { Id = "ghost", Name = "Hollow Ghost", Health = 70, Damage = 16, Speed = 1.6f, Drops = Loot(("wisp_dust", 0.6f), ("ancient_coin", 0.2f), ("ruby", 0.05f)) },
            new() { Id = "mimic", Name = "Mimic", Health = 70, Damage = 14, Speed = 2.1f, Drops = Loot(("iron_bar", 0.6f), ("topaz", 0.5f), ("amethyst", 0.5f), ("gold_bar", 0.3f)) },
            new() { Id = "golem", Name = "Ruin Golem", Health = 360, Damage = 22, Speed = 1.1f, Move = EnemyMove.Slam, Drops = Loot(("golem_core", 1f), ("crystal", 1f), ("gold_bar", 1f)) },
            new() { Id = "ember", Name = "Ember Slime", Health = 80, Damage = 18, Speed = 1.8f, Drops = Loot(("ember_shard", 0.5f), ("coal", 0.4f), ("slime_gel", 0.4f)) },
            new() { Id = "shade", Name = "Deep Shade", Health = 100, Damage = 20, Speed = 2.3f, Drops = Loot(("ember_shard", 0.25f), ("wisp_dust", 0.5f), ("diamond", 0.03f)) },
            new() { Id = "ram", Name = "Mountain Ram", Health = 95, Damage = 15, Speed = 2.4f, Move = EnemyMove.Charge, Drops = Loot(("wool", 0.3f), ("geode", 0.3f)) },
            new() { Id = "hawk", Name = "Crag Hawk", Health = 55, Damage = 12, Speed = 3f, Drops = Loot(("geode", 0.15f), ("cloudberry", 0.4f)) },
            new() { Id = "toad", Name = "Bog Toad", Health = 75, Damage = 13, Speed = 1.7f, Move = EnemyMove.Spit, Shot = "bog", Drops = Loot(("toad_skin", 0.7f), ("cattail", 0.3f)) },
            new() { Id = "mosquito", Name = "Marsh Mosquito", Health = 32, Damage = 10, Speed = 3.1f, Drops = Loot(("sap", 0.4f), ("bog_myrtle", 0.2f)) },
            new() { Id = "scorpion", Name = "Scorpion", Health = 110, Damage = 17, Speed = 2f, Drops = Loot(("chitin", 0.7f), ("geode", 0.2f)) },
            new() { Id = "serpent", Name = "Sand Serpent", Health = 85, Damage = 16, Speed = 2.8f, Drops = Loot(("serpent_scale", 0.7f), ("gold_ore", 0.25f)) },
            new() { Id = "monkey", Name = "Cheeky Monkey", Health = 105, Damage = 16, Speed = 3f, Drops = Loot(("tiki_charm", 0.5f), ("banana", 0.6f)) },
            new() { Id = "frost_wolf", Name = "Frost Wolf", Health = 105, Damage = 18, Speed = 3f, Move = EnemyMove.Pounce, Drops = Loot(("wolf_pelt", 0.6f), ("bone", 0.2f)) },
            new() { Id = "yeti", Name = "Yeti", Health = 220, Damage = 23, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "snow", Drops = Loot(("yeti_fur", 0.7f), ("frost_ore", 0.4f)) },
            new() { Id = "jellyfish", Name = "Jellyfish", Health = 50, Damage = 14, Speed = 1.2f, Drops = Loot(("glow_jelly", 0.7f)) },
            new() { Id = "moray", Name = "Moray Eel", Health = 90, Damage = 17, Speed = 2.2f, Drops = Loot(("sea_urchin", 0.4f), ("pearl", 0.05f)) },
            new() { Id = "shark", Name = "Reef Shark", Health = 200, Damage = 24, Speed = 2.7f, Move = EnemyMove.Charge, Drops = Loot(("shark_tooth", 0.8f)) },
            new() { Id = "magma_slime", Name = "Magma Slime", Health = 130, Damage = 21, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "ember", Drops = Loot(("sulfur", 0.5f), ("ember_shard", 0.3f), ("coal", 0.4f), ("cinder_core", 0.12f)) },
            new() { Id = "cinder_bat", Name = "Cinder Bat", Health = 80, Damage = 19, Speed = 3.1f, Drops = Loot(("sulfur", 0.5f), ("bat_wing", 0.4f)) },
            new() { Id = "salamander", Name = "Lava Salamander", Health = 180, Damage = 25, Speed = 2.3f, Move = EnemyMove.Spit, Shot = "ember", Drops = Loot(("salamander_hide", 0.8f), ("obsidian", 0.4f), ("fire_opal", 0.03f), ("cinder_core", 0.3f)) },
            new() { Id = "petrel", Name = "Storm Petrel", Health = 60, Damage = 14, Speed = 3.2f, Drops = Loot(("petrel_feather", 0.7f), ("gannet_egg", 0.15f)) },
            new() { Id = "buccaneer", Name = "Buccaneer", Health = 140, Damage = 22, Speed = 2f, Move = EnemyMove.Charge, Drops = Loot(("bone", 0.5f), ("ancient_coin", 0.2f), ("sea_salt", 0.3f), ("iron_ore", 0.3f)) },
            new() { Id = "bog_croc", Name = "Bog Croc", Health = 210, Damage = 26, Speed = 2.2f, Move = EnemyMove.Pounce, Drops = Loot(("croc_hide", 0.7f), ("toad_skin", 0.2f)) },
            new() { Id = "corsair_captain", Name = "Captain Blacktide", Health = 520, Damage = 30, Speed = 2f, Move = EnemyMove.Charge, Drops = Loot(("ancient_coin", 1f), ("gold_bar", 1f), ("sea_salt", 0.5f)) },
            new() { Id = "croc_king", Name = "Croc King", Health = 700, Damage = 34, Speed = 1.8f, Move = EnemyMove.Pounce, Drops = Loot(("croc_hide", 1f), ("toad_skin", 0.6f)) },
            new() { Id = "cinder_titan", Name = "Cinder Titan", Health = 900, Damage = 38, Speed = 1.2f, Element = "heat", Move = EnemyMove.Slam, Drops = Loot(("cinder_core", 1f), ("obsidian", 1f), ("fire_opal", 0.5f)) },
            new() { Id = "rime_tyrant", Name = "Rime Tyrant", Health = 1000, Damage = 40, Speed = 1.4f, Element = "cold", Move = EnemyMove.Spit, Shot = "snow", Volley = 3, Drops = Loot(("rime_shard", 1f), ("frost_ore", 1f)) },
            new() { Id = "ember_colossus", Name = "Ember Colossus", Health = 1100, Damage = 42, Speed = 1f, Element = "heat", Move = EnemyMove.Slam, Drops = Loot(("cinder_core", 1f), ("mythril_ore", 1f), ("diamond", 0.6f)) },
            new() { Id = "rime_sentinel", Name = "Rime Sentinel", Health = 1300, Damage = 46, Speed = 1.1f, Element = "cold", Move = EnemyMove.Spit, Shot = "snow", Volley = 2, Drops = Loot(("rime_shard", 1f), ("mythril_ore", 1f)) },
            new() { Id = "abyss_warden", Name = "Abyss Warden", Health = 1600, Damage = 52, Speed = 1.8f, Element = "dark", Move = EnemyMove.Spit, Shot = "ember", Volley = 3, Drops = Loot(("mythril_ore", 1f), ("diamond", 1f)) },
            new() { Id = "hoarfang", Name = "Hoarfang", Health = 800, Damage = 36, Speed = 2.6f, Element = "cold", Move = EnemyMove.Pounce, Drops = Loot(("wolf_pelt", 1f), ("frost_ore", 1f), ("bone", 0.6f)) },
            new() { Id = "caldera_drake", Name = "Caldera Drake", Health = 1000, Damage = 40, Speed = 2.1f, Element = "heat", Move = EnemyMove.Charge, Drops = Loot(("cinder_core", 1f), ("obsidian", 1f), ("fire_opal", 0.8f)) },
            new() { Id = "leviathan", Name = "Leviathan", Health = 1500, Damage = 46, Speed = 1.5f, Move = EnemyMove.Slam, Drops = Loot(("kraken_ink", 1f), ("pearl", 1f), ("diamond", 0.6f)) },
            new() { Id = "kraken", Name = "Kraken", Health = 900, Damage = 40, Speed = 1.6f, Move = EnemyMove.Slam, Drops = Loot(("kraken_ink", 1f), ("pearl", 0.8f), ("ship_in_bottle", 0.3f)) },
            new() { Id = "ghost_ship", Name = "Ghost Ship", Health = 420, Damage = 32, Speed = 2.6f, Move = EnemyMove.Charge, Drops = Loot(("ghost_lantern", 0.8f), ("ancient_coin", 0.6f), ("ship_in_bottle", 0.1f)) },
            new() { Id = "sea_serpent", Name = "Sea Serpent", Health = 160, Damage = 26, Speed = 2.2f, Move = EnemyMove.Charge, Drops = Loot(("sea_salt", 0.5f), ("pearl", 0.15f)) },
            new() { Id = "raider", Name = "Raider", Health = 120, Damage = 20, Speed = 2f, Move = EnemyMove.Spit, Shot = "ember", Drops = Loot(("ancient_coin", 0.4f), ("rope", 0.3f)) },
            new() { Id = "rime_wraith", Name = "Rime Wraith", Health = 170, Damage = 28, Speed = 2.3f, Move = EnemyMove.Spit, Shot = "snow", Drops = Loot(("rime_shard", 0.5f), ("wisp_dust", 0.4f)) },
            new() { Id = "drowned", Name = "Drowned Sailor", Health = 150, Damage = 21, Speed = 1.4f, Drops = Loot(("barnacle", 0.7f), ("sea_salt", 0.4f), ("lamp_oil", 0.1f)) },
            new() { Id = "wrackling", Name = "Wrackling", Health = 125, Damage = 18, Speed = 1.7f, Drops = Loot(("sea_salt", 0.6f), ("barnacle", 0.4f), ("moonstone", 0.03f)) },
            new() { Id = "vapor_wisp", Name = "Vapor Wisp", Health = 55, Damage = 13, Speed = 2.8f, Drops = Loot(("mineral_salts", 0.6f), ("sulfur", 0.2f)) },
            new() { Id = "gustling", Name = "Gustling", Health = 70, Damage = 14, Speed = 2.9f, Drops = Loot(("drift_down", 0.5f), ("skystone", 0.2f)) },
            new() { Id = "weathercock", Name = "Weathercock", Health = 130, Damage = 22, Speed = 2.2f, Drops = Loot(("brass_cog", 0.5f), ("skystone", 0.45f), ("coil_spring", 0.2f)) },
            new() { Id = "tuskhog", Name = "Hollow Tuskhog", Health = 160, Damage = 22, Speed = 1.9f, Move = EnemyMove.Charge, Drops = Loot(("boar_hide", 0.6f), ("sulfur", 0.35f), ("yuzu", 0.15f)) },
            new() { Id = "mummy", Name = "Barrow Mummy", Health = 130, Damage = 20, Speed = 1.3f, Drops = Loot(("linen_wrap", 0.7f), ("ancient_coin", 0.08f)) },
            new() { Id = "scarab_swarm", Name = "Scarab Swarm", Health = 40, Damage = 11, Speed = 3.2f, Drops = Loot(("scarab_shell", 0.6f)) },
            new() { Id = "urn_spirit", Name = "Urn Spirit", Health = 90, Damage = 18, Speed = 2.4f, Drops = Loot(("spirit_ash", 0.7f), ("topaz", 0.05f)) },
            new() { Id = "barrow_king", Name = "Barrow King", Health = 900, Damage = 30, Speed = 1.4f, Move = EnemyMove.Call, Calls = "scarab_swarm", Drops = Loot(("king_seal", 1f), ("spirit_ash", 1f), ("gold_bar", 1f)) },
            new() { Id = "spirit", Name = "Pumpkin Spirit", Health = 20, Damage = 5, Speed = 2f, Drops = Loot(("pumpkin_candy", 1f)) },
            new() { Id = "wyrm", Name = "Cave Wyrm", Health = 650, Damage = 28, Speed = 1.5f, Move = EnemyMove.Spit, Shot = "ember", Volley = 3, Drops = Loot(("wyrm_scale", 1f), ("diamond", 1f), ("ember_shard", 1f)) },

            // The warden's own beasts, met only on her sand, where nothing drops.
            new() { Id = "pit_hound", Name = "Pit Hound", Health = 50, Damage = 11, Speed = 3f, Move = EnemyMove.Pounce, Drops = Loot() },
            new() { Id = "gladiator", Name = "Hollow Gladiator", Health = 130, Damage = 18, Speed = 1.9f, Drops = Loot() },
            new() { Id = "pit_brute", Name = "Pit Brute", Health = 220, Damage = 18, Speed = 1.7f, Move = EnemyMove.Charge, Drops = Loot() },
            new() { Id = "iron_champion", Name = "Iron Champion", Health = 420, Damage = 22, Speed = 1.9f, Move = EnemyMove.Slam, Drops = Loot() },
            // The automatons the Aurel left to tend the Undervault, which still take every visitor for a fault to be mended.
            new() { Id = "cog_beetle", Name = "Cog Beetle", Health = 34, Damage = 9, Speed = 2.7f, Drops = Loot(("scrap_brass", 0.7f), ("brass_cog", 0.2f)) },
            new() { Id = "brass_sentry", Name = "Brass Sentry", Health = 95, Damage = 15, Speed = 1.7f, Move = EnemyMove.Charge, Drops = Loot(("scrap_brass", 0.8f), ("coil_spring", 0.35f), ("piston_rod", 0.1f)) },
            new() { Id = "boiler_sprite", Name = "Boiler Sprite", Health = 70, Damage = 14, Speed = 1.4f, Move = EnemyMove.Spit, Shot = "steam", Drops = Loot(("scrap_brass", 0.5f), ("pressure_valve", 0.3f)) },
            new() { Id = "brass_colossus", Name = "Brass Colossus", Health = 850, Damage = 28, Speed = 1.3f, Move = EnemyMove.Slam, Drops = Loot(("aurel_heart", 1f), ("aether_cell", 1f), ("logic_drum", 1f)) },
        }.ToDictionary(enemy => enemy.Id);

        Projects =
        [
            new() { Id = "home_1", Name = "Cabin", Description = "Turns your tent into a wooden cabin, which can hold a spouse.", Gold = 500, Materials = Cost(("wood", 60), ("stone", 20)) },
            new() { Id = "home_2", Name = "Farmhouse", Description = "A roomy farmhouse with a fireplace.", Gold = 3000, Materials = Cost(("wood", 60), ("plank", 80), ("stone", 40), ("brick", 50)), Requires = "home_1" },
            new() { Id = "well", Name = "Village Well", Description = "Clean water in the square. A village needs one.", Task = "rowan_well", Gold = 600, Materials = Cost(("stone", 60), ("wood", 20)), Site = (27, 26, 2, 2) },
            new() { Id = "tavern", Name = "Tavern", Description = "A place to gather in the evenings and hold festivals.", Task = "rowan_tavern", Gold = 2000, Materials = Cost(("wood", 80), ("plank", 70), ("stone", 40), ("brick", 40)), Requires = "well", Site = (41, 29, 7, 4) },
            new() { Id = "home_3", Name = "Manor", Description = "The finest home in the valley.", Gold = 12000, Materials = Cost(("plank", 150), ("brick", 100), ("beam", 50), ("slab", 40), ("gold_bar", 6), ("steel_plate", 4)), Requires = "home_2" },
            new() { Id = "coop", Name = "Coop", Description = "Room for six birds and rabbits.", Task = "hazel_coop", Gold = 800, Materials = Cost(("wood", 80), ("stone", 40)), Needs = "hazel", Site = (51, 39, 4, 3), Yard = 3 },
            new() { Id = "barn", Name = "Barn", Description = "Room for six larger beasts, from cows to yaks.", Task = "hazel_barn", Gold = 2500, Materials = Cost(("wood", 70), ("plank", 80), ("stone", 40), ("brick", 30)), Requires = "coop", Needs = "hazel", Site = (56, 39, 5, 3), Yard = 3 },
            new() { Id = "market", Name = "Market Square", Description = "Stalls that raise the price of everything you sell, and call for one crop each week.", Task = "rowan_market", Gold = 4000, Materials = Cost(("plank", 100), ("brick", 80), ("rope", 16), ("iron_bar", 8)), Requires = "tavern", Site = (35, 28, 6, 2) },
            new() { Id = "greenhouse", Name = "Greenhouse", Description = "Grows crops of any season, out of reach of the weather.", Task = "marigold_glass", Gold = 3000, Materials = Cost(("wood", 60), ("plank", 70), ("stone", 50), ("brick", 40)), Needs = "marigold", Site = (2, 28, 5, 3) },
            new() { Id = "stable", Name = "Stable", Description = "A horse for everyone: whistle for it outdoors to ride.", Task = "hazel_stable", Gold = 4000, Materials = Cost(("plank", 40), ("beam", 20), ("hardwood", 10), ("rope", 20), ("iron_bar", 8)), Needs = "hazel", Site = (2, 36, 4, 3), Yard = 2 },
            new() { Id = "hutch", Name = "Slime Hutch", Description = "A damp little house and pen for eight slimes, caught alive with a slime jar.", Task = "hazel_hutch", Gold = 1500, Materials = Cost(("wood", 50), ("plank", 30), ("stone", 80), ("slime_gel", 10)), Needs = "hazel", Site = (34, 31, 5, 3), Yard = 4, Wings = 2 },
            new() { Id = "workshop", Name = "Tinker's Workshop", Description = "Benches and a crane, where the great works of the Aurel can be built anew.", Task = "tamsin_workshop", Gold = 1200, Materials = Cost(("plank", 50), ("brick", 40), ("stone", 20), ("copper_bar", 3), ("iron_bar", 4)), Needs = "tamsin", Site = (57, 18, 5, 3) },
        ];

        Recruits =
        [
            new() { Villager = "pell", Intro = "Letters, parcels, gossip: I carry them all, and I am quick on my feet. A roof to come home to would be lovely.", After = ["rowan"], Task = "rowan_word", Tent = Cost(("wood", 10), ("fiber", 5)), Supplies = Cost(("blackberry", 4)) },
            new() { Villager = "rowan", Intro = "Carpenter, bridge mender, keeper of one very good pencil. Give me a tent and a bench and I will build you a town.", Tent = Cost(("wood", 12), ("stone", 4)), Supplies = Cost(("wood", 20), ("blackberry", 4)) },
            new() { Villager = "marigold", Intro = "Seeds, soil and sunshine are my whole trade. Find me a patch of ground and I will bring the parsnips.", Tent = Cost(("wood", 10), ("fiber", 8)), Supplies = Cost(("fiber", 10), ("blackberry", 4)), Brings = Cost(("parsnip_seeds", 12)) },
            new() { Villager = "bram", Intro = "I hammer iron and I do not talk much. Put up a forge and a tent beside it, and I will mend what you break.", After = ["rowan"], Task = "rowan_forge", Tent = Cost(("wood", 20), ("stone", 8)), TentGold = 50, Supplies = Cost(("stone", 30), ("blackberry", 6)) },
            new() { Villager = "sable", Intro = "I have watched many borders. Give me a tent near the forest edge and nothing will bother your fields again.", After = ["bram"], Task = "bram_arms", Tent = Cost(("wood", 20), ("fiber", 10)), TentGold = 50, Supplies = Cost(("wood", 20), ("blackberry", 6)) },
            new() { Villager = "finn", Intro = "Fish are patient and so am I. A tent near the water, a bridge to cross, and supper is on me.", After = ["pell"], Task = "pell_letter", Tent = Cost(("wood", 20), ("fiber", 10)), TentGold = 50, Supplies = Cost(("fiber", 15), ("blackberry", 6)) },
            new() { Villager = "elowen", Intro = "Mint for the nerves, nettle for the blood. I would like a small place at the edge of the green.", After = ["marigold"], Task = "marigold_herbs", Tent = Cost(("wood", 20), ("fiber", 12)), TentGold = 50, Supplies = Cost(("fiber", 20), ("bread", 3)) },
            new() { Villager = "hazel", Intro = "Hens, cows and one very opinionated goat. All we need is a fence and a bit of hay.", After = ["marigold"], Task = "marigold_pasture", Tent = Cost(("wood", 25), ("fiber", 10)), TentGold = 50, Supplies = Cost(("wood", 25), ("fiber", 15), ("bread", 3)) },
            new() { Villager = "juniper", Intro = "Good food is the best welcome there is. Build me a hearth and I will keep it burning for everyone.", After = ["hazel"], Task = "hazel_larder", Tent = Cost(("wood", 20), ("plank", 25), ("brick", 15)), TentGold = 150, Supplies = Cost(("wood", 30), ("stone", 20), ("bread", 4)) },
            new() { Villager = "cassius", Intro = "I study ruins, tablets and old coins. A quiet tent and a lamp will do me very well.", After = ["elowen"], Task = "elowen_scrolls", Tent = Cost(("wood", 20), ("plank", 25), ("stone", 15)), TentGold = 150, Supplies = Cost(("stone", 40), ("bread", 4)) },
            new() { Villager = "tamsin", Intro = "Cogs, springs and things that were not meant to be opened. Give me a bench and a tent and I will make it hum.", After = ["bram"], Task = "bram_gears", Tent = Cost(("wood", 20), ("plank", 20), ("brick", 15)), TentGold = 150, Supplies = Cost(("copper_bar", 2), ("blackberry", 8)) },
            new() { Villager = "wren", Intro = "Every stray deserves a bed, and so does their keeper. I will bring the pets if you bring the tent.", After = ["hazel"], Task = "hazel_kennel", Tent = Cost(("wood", 20), ("plank", 20), ("rope", 8)), TentGold = 150, Supplies = Cost(("wood", 30), ("fiber", 20), ("bread", 4)) },
            new() { Villager = "orrin", Intro = "Stone has a grain, like wood, if you listen. Give me a quarry and a roof and I will cut you a village.", After = ["bram"], Task = "bram_ore", Tent = Cost(("stone", 15), ("plank", 15), ("brick", 25)), TentGold = 150, Supplies = Cost(("iron_bar", 1), ("blackberry", 8)) },
            new() { Villager = "samira", Intro = "Spices, coffee and long roads. Clear the way and my wagons will visit your settlement every week.", After = ["finn"], Task = "finn_roads", Tent = Cost(("plank", 30), ("rope", 15), ("hardwood", 10)), TentGold = 150, Supplies = Cost(("fiber", 30), ("blackberry", 8)) },
            new() { Villager = "ione", Intro = "The sky keeps a calendar older than ours. I would like a tent under it, far from the lamps.", After = ["cassius"], Task = "cassius_stars", Tent = Cost(("plank", 30), ("beam", 15), ("steel_bar", 2)), TentGold = 300, Supplies = Cost(("iron_bar", 2), ("bread", 5)) },
            new() { Villager = "lark", Intro = "I know a song for every season and a few for no season at all. A hearth with an audience will do nicely.", After = ["juniper"], Task = "juniper_songs", Tent = Cost(("plank", 30), ("hardwood", 12)), TentGold = 300, Supplies = Cost(("wood", 50), ("bread", 5)) },
            new() { Villager = "odile", Intro = "Flasks, tinctures and the occasional small explosion. A tent with a draught, if you please, for the fumes.", After = ["elowen"], Task = "elowen_cauldron", Tent = Cost(("plank", 30), ("hardwood", 10), ("rope", 10)), TentGold = 300, Supplies = Cost(("fiber", 40), ("bread", 5)) },
            new() { Villager = "teasel", Intro = "Every hem straight, every button counted. Bring me cloth and a tent and the whole village will be dressed.", After = ["tamsin"], Task = "tamsin_loom", Tent = Cost(("plank", 30), ("rope", 15), ("hardwood", 8)), TentGold = 300, Supplies = Cost(("cloth", 2), ("blackberry", 10)) },
            new() { Villager = "halvard", Intro = "I keep a light for those at sea. A tent by the shore and plenty of lamp oil, and no ship will be lost.", After = ["finn"], Task = "finn_light", Tent = Cost(("brick", 30), ("granite", 20)), TentGold = 300, Supplies = Cost(("stone", 50), ("blackberry", 10)) },
            new() { Villager = "yarrow", Intro = "Hot water mends most things. Find me a spring and a roof and I will run the baths.", After = ["orrin"], Task = "orrin_springs", Tent = Cost(("plank", 20), ("granite", 25)), TentGold = 300, Supplies = Cost(("stone", 60), ("blackberry", 10)) },
        ];

        Missions =
        [
            new() { Title = "Read the message board", Counter = "board_read", Target = 1 },
            new() { Title = "Gather wood", Counter = "wood", Target = 20 },
            new() { Title = "Break stone", Counter = "stone", Target = 15 },
            new() { Title = "Gather fiber", Counter = "fiber", Target = 10 },
            new() { Title = "Put up a home", Counter = "tents", Target = 1 },
            new() { Title = "Gather berries", Counter = "berries", Target = 6 },
            new() { Title = "Recruit a neighbor", Counter = "recruited", Target = 1 },
            new() { Title = "Welcome Marigold", Counter = "here_marigold", Target = 1 },
            new() { Title = "Make a hoe", Counter = "crafted_hoe", Target = 1 },
            new() { Title = "Make a watering can", Counter = "crafted_watering_can", Target = 1 },
            new() { Title = "Plant parsnips", Counter = "planted", Target = 6 },
            new() { Title = "Harvest parsnips", Counter = "harvest", Target = 6 },
            new() { Title = "Welcome three neighbors", Counter = "residents", Target = 3 },
            new() { Title = "Build a thriving settlement", Counter = "residents", Target = 8 },
            new() { Title = "Better homes", Counter = "upgrades", Target = 1 },
            new() { Title = "Feed the town", Counter = "fed", Target = 30 },
            new() { Title = "Raise the tavern", Counter = "built_tavern", Target = 1 },
            new() { Title = "Welcome twelve neighbors", Counter = "residents", Target = 12 },
            new() { Title = "Open the market", Counter = "built_market", Target = 1 },
            new() { Title = "Five finer homes", Counter = "upgrades", Target = 5 },
            new() { Title = "A home for everyone", Counter = "residents", Target = 24 },
        ];

        Upgrades =
        [
            new() { Level = 1, Name = "Cottage", Materials = Cost(("wood", 50), ("stone", 20)), Gold = 300, Meal = 40 },
            new() { Level = 2, Name = "House", Materials = Cost(("wood", 40), ("plank", 70), ("stone", 20), ("brick", 60)), Gold = 1200, Meal = 90 },
            new() { Level = 3, Name = "Villa", Materials = Cost(("plank", 100), ("brick", 60), ("beam", 40), ("slab", 30)), Gold = 4000, Meal = 180 },
        ];

        Tasks =
        [
            new() { Id = "rowan_word", Villager = "rowan", Title = "Word for the post rider", Needs = Cost(("fiber", 10)) },
            new() { Id = "rowan_forge", Villager = "rowan", Title = "Stone for a forge", Needs = Cost(("stone", 20)) },
            new() { Id = "rowan_bridge", Villager = "rowan", Title = "Timber for the bridge", Needs = Cost(("wood", 20), ("fiber", 10)) },
            new() { Id = "rowan_log", Villager = "rowan", Title = "Wedges for the fallen log", Needs = Cost(("wood", 30), ("stone", 10)), After = ["rowan_bridge"] },
            new() { Id = "rowan_well", Villager = "rowan", Title = "Stone for a well", Needs = Cost(("stone", 30), ("wood", 20)) },
            new() { Id = "rowan_tavern", Villager = "rowan", Title = "Beams for a tavern", Needs = Cost(("plank", 30), ("stone", 30)), After = ["rowan_well"] },
            new() { Id = "rowan_market", Villager = "rowan", Title = "Stalls for a market", Needs = Cost(("iron_bar", 4), ("plank", 40)), After = ["rowan_tavern"], Home = 1 },
            new() { Id = "rowan_stair", Villager = "rowan", Title = "Timber for the sea stair", Needs = Cost(("beam", 10), ("plank", 30), ("iron_bar", 3)), After = ["rowan_log"], Home = 1 },
            new() { Id = "marigold_pasture", Villager = "marigold", Title = "Seed for a pasture", Needs = Cost(("parsnip", 6), ("fiber", 10)) },
            new() { Id = "marigold_herbs", Villager = "marigold", Title = "Herbs for a healer", Needs = Cost(("fiber", 15), ("parsnip", 6)) },
            new() { Id = "marigold_glass", Villager = "marigold", Title = "Glass for a greenhouse", Needs = Cost(("stone", 30), ("copper_bar", 2)), After = ["marigold_pasture"] },
            new() { Id = "pell_letter", Villager = "pell", Title = "Supplies for a letter press", Needs = Cost(("fiber", 10), ("stone", 5)) },
            new() { Id = "bram_rockslide", Villager = "bram", Title = "Tools for the rockslide", Needs = Cost(("wood", 30), ("stone", 20)) },
            new() { Id = "bram_arms", Villager = "bram", Title = "Metal for a warden's kit", Needs = Cost(("stone", 30), ("copper_bar", 2)), After = ["bram_rockslide"] },
            new() { Id = "bram_gears", Villager = "bram", Title = "Copper for gears", Needs = Cost(("copper_bar", 4)), After = ["bram_rockslide"] },
            new() { Id = "bram_ore", Villager = "bram", Title = "Coal for the ore carts", Needs = Cost(("coal", 10)), After = ["bram_arms"] },
            new() { Id = "bram_ice", Villager = "bram", Title = "Fuel to thaw the icefall", Needs = Cost(("steel_bar", 2), ("coal", 20)), After = ["bram_ore"], Home = 1 },
            new() { Id = "hazel_coop", Villager = "hazel", Title = "Boards for a coop", Needs = Cost(("fiber", 20), ("wood", 20)) },
            new() { Id = "hazel_barn", Villager = "hazel", Title = "Boards for a barn", Needs = Cost(("plank", 30), ("stone", 20)), After = ["hazel_coop"] },
            new() { Id = "hazel_stable", Villager = "hazel", Title = "Boards for a stable", Needs = Cost(("beam", 8), ("iron_bar", 3)), After = ["hazel_barn"] },
            new() { Id = "hazel_hutch", Villager = "hazel", Title = "Gel for a slime hutch", Needs = Cost(("slime_gel", 10), ("fiber", 20)), After = ["hazel_coop"] },
            new() { Id = "hazel_larder", Villager = "hazel", Title = "Bread for the larder", Needs = Cost(("bread", 4)) },
            new() { Id = "hazel_kennel", Villager = "hazel", Title = "Hay for a kennel", Needs = Cost(("wood", 30), ("hay", 10)) },
            new() { Id = "elowen_boardwalk", Villager = "elowen", Title = "Planks for the boardwalk", Needs = Cost(("wood", 40), ("fiber", 20)) },
            new() { Id = "elowen_scrolls", Villager = "elowen", Title = "Herbs for the old scrolls", Needs = Cost(("mint_herb", 5), ("wild_mushroom", 3)) },
            new() { Id = "elowen_cauldron", Villager = "elowen", Title = "Herbs for the cauldron", Needs = Cost(("mint_herb", 8), ("glowcap", 3), ("granite", 8)), After = ["elowen_scrolls"], Home = 1 },
            new() { Id = "tamsin_hatch", Villager = "tamsin", Title = "Parts for the brass hatch", Needs = Cost(("copper_bar", 2), ("coal", 10)) },
            new() { Id = "tamsin_workshop", Villager = "tamsin", Title = "Parts for a workshop", Needs = Cost(("plank", 20), ("copper_bar", 3), ("iron_bar", 2)), After = ["tamsin_hatch"] },
            new() { Id = "tamsin_loom", Villager = "tamsin", Title = "Parts for a loom", Needs = Cost(("rope", 10), ("hardwood", 4), ("copper_bar", 1), ("fiber", 30)) },
            new() { Id = "finn_causeway", Villager = "finn", Title = "Timber for the causeway", Needs = Cost(("plank", 20), ("rope", 8)) },
            new() { Id = "finn_boat", Villager = "finn", Title = "Cloth for the boat", Needs = Cost(("linen_bolt", 4), ("beam", 6)), After = ["finn_causeway"] },
            new() { Id = "finn_roads", Villager = "finn", Title = "Stone for the roads", Needs = Cost(("rope", 10), ("hardwood", 10)) },
            new() { Id = "finn_light", Villager = "finn", Title = "Fuel for the harbor light", Needs = Cost(("coal", 10), ("granite", 10)) },
            new() { Id = "orrin_rockfall", Villager = "orrin", Title = "Coal for the rockfall", Needs = Cost(("coal", 10), ("brick", 20)) },
            new() { Id = "orrin_road", Villager = "orrin", Title = "Iron for the caravan road", Needs = Cost(("iron_bar", 3), ("granite", 15)), After = ["orrin_rockfall"] },
            new() { Id = "orrin_crater", Villager = "orrin", Title = "Iron for the crater path", Needs = Cost(("steel_bar", 2), ("coal", 20)), After = ["orrin_road"] },
            new() { Id = "orrin_hollow", Villager = "orrin", Title = "Iron for the hollow", Needs = Cost(("iron_bar", 2), ("granite", 15)), After = ["orrin_rockfall"] },
            new() { Id = "orrin_springs", Villager = "orrin", Title = "Stone for the springs", Needs = Cost(("granite", 15), ("wood", 20)) },
            new() { Id = "cassius_barrow", Villager = "cassius", Title = "Stones for the barrow door", Needs = Cost(("geode", 3)) },
            new() { Id = "cassius_thorns", Villager = "cassius", Title = "Tools for the thorns", Needs = Cost(("iron_bar", 2), ("wood", 20)) },
            new() { Id = "cassius_stars", Villager = "cassius", Title = "Glass for the stars", Needs = Cost(("crystal", 1), ("geode", 2), ("steel_bar", 2)) },
            new() { Id = "juniper_songs", Villager = "juniper", Title = "Timber for a stage", Needs = Cost(("plank", 20), ("hardwood", 6), ("copper_bar", 1)) },
            new() { Id = "rowan_cottage", Villager = "rowan", Title = "Fixings for a cottage", Needs = Cost(("wood", 30)), Raises = 1 },
            new() { Id = "rowan_house", Villager = "rowan", Title = "Fixings for a house", Needs = Cost(("omelet", 4), ("plank", 15)), Raises = 2, Home = 1 },
            new() { Id = "rowan_villa", Villager = "rowan", Title = "Fixings for a villa", Needs = Cost(("iron_bar", 4), ("beam", 10)), Raises = 3, Home = 2 },
            new() { Id = "marigold_cottage", Villager = "marigold", Title = "Fixings for a cottage", Needs = Cost(("parsnip", 12)), Raises = 1 },
            new() { Id = "marigold_house", Villager = "marigold", Title = "Fixings for a house", Needs = Cost(("strawberry", 8), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "marigold_villa", Villager = "marigold", Title = "Fixings for a villa", Needs = Cost(("melon", 5), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "bram_cottage", Villager = "bram", Title = "Fixings for a cottage", Needs = Cost(("copper_bar", 5)), Raises = 1 },
            new() { Id = "bram_house", Villager = "bram", Title = "Fixings for a house", Needs = Cost(("iron_bar", 5), ("brick", 15)), Raises = 2, Home = 1 },
            new() { Id = "bram_villa", Villager = "bram", Title = "Fixings for a villa", Needs = Cost(("gold_bar", 2), ("slab", 8)), Raises = 3, Home = 2 },
            new() { Id = "sable_cottage", Villager = "sable", Title = "Fixings for a cottage", Needs = Cost(("blackberry", 8)), Raises = 1 },
            new() { Id = "sable_house", Villager = "sable", Title = "Fixings for a house", Needs = Cost(("bone", 6), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "sable_villa", Villager = "sable", Title = "Fixings for a villa", Needs = Cost(("boar_hide", 3), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "finn_cottage", Villager = "finn", Title = "Fixings for a cottage", Needs = Cost(("trout", 3)), Raises = 1 },
            new() { Id = "finn_house", Villager = "finn", Title = "Fixings for a house", Needs = Cost(("tuna", 2), ("rope", 8)), Raises = 2, Home = 1 },
            new() { Id = "finn_villa", Villager = "finn", Title = "Fixings for a villa", Needs = Cost(("catfish", 2), ("beam", 8)), Raises = 3, Home = 2 },
            new() { Id = "elowen_cottage", Villager = "elowen", Title = "Fixings for a cottage", Needs = Cost(("watercress", 6)), Raises = 1 },
            new() { Id = "elowen_house", Villager = "elowen", Title = "Fixings for a house", Needs = Cost(("honey", 3), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "elowen_villa", Villager = "elowen", Title = "Fixings for a villa", Needs = Cost(("glowcap", 3), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "juniper_cottage", Villager = "juniper", Title = "Fixings for a cottage", Needs = Cost(("tomato", 6)), Raises = 1 },
            new() { Id = "juniper_house", Villager = "juniper", Title = "Fixings for a house", Needs = Cost(("cheese", 3), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "juniper_villa", Villager = "juniper", Title = "Fixings for a villa", Needs = Cost(("pumpkin_pie", 2), ("slab", 8)), Raises = 3, Home = 2 },
            new() { Id = "cassius_cottage", Villager = "cassius", Title = "Fixings for a cottage", Needs = Cost(("geode", 3)), Raises = 1 },
            new() { Id = "cassius_house", Villager = "cassius", Title = "Fixings for a house", Needs = Cost(("fossil", 2), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "cassius_villa", Villager = "cassius", Title = "Fixings for a villa", Needs = Cost(("crystal", 2), ("slab", 8)), Raises = 3, Home = 2 },
            new() { Id = "hazel_cottage", Villager = "hazel", Title = "Fixings for a cottage", Needs = Cost(("egg", 6)), Raises = 1 },
            new() { Id = "hazel_house", Villager = "hazel", Title = "Fixings for a house", Needs = Cost(("milk", 4), ("plank", 12)), Raises = 2, Home = 1 },
            new() { Id = "hazel_villa", Villager = "hazel", Title = "Fixings for a villa", Needs = Cost(("large_milk", 3), ("beam", 8)), Raises = 3, Home = 2 },
            new() { Id = "tamsin_cottage", Villager = "tamsin", Title = "Fixings for a cottage", Needs = Cost(("copper_bar", 4)), Raises = 1 },
            new() { Id = "tamsin_house", Villager = "tamsin", Title = "Fixings for a house", Needs = Cost(("brass_cog", 3), ("plank", 12)), Raises = 2, Home = 1 },
            new() { Id = "tamsin_villa", Villager = "tamsin", Title = "Fixings for a villa", Needs = Cost(("aether_cell", 1), ("slab", 6)), Raises = 3, Home = 2 },
            new() { Id = "wren_cottage", Villager = "wren", Title = "Fixings for a cottage", Needs = Cost(("egg", 6)), Raises = 1 },
            new() { Id = "wren_house", Villager = "wren", Title = "Fixings for a house", Needs = Cost(("milk", 4), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "wren_villa", Villager = "wren", Title = "Fixings for a villa", Needs = Cost(("honey_cake", 2), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "orrin_cottage", Villager = "orrin", Title = "Fixings for a cottage", Needs = Cost(("stone", 60)), Raises = 1 },
            new() { Id = "orrin_house", Villager = "orrin", Title = "Fixings for a house", Needs = Cost(("iron_bar", 4), ("brick", 15)), Raises = 2, Home = 1 },
            new() { Id = "orrin_villa", Villager = "orrin", Title = "Fixings for a villa", Needs = Cost(("gold_bar", 2), ("slab", 10)), Raises = 3, Home = 2 },
            new() { Id = "samira_cottage", Villager = "samira", Title = "Fixings for a cottage", Needs = Cost(("cactus_fruit", 4)), Raises = 1 },
            new() { Id = "samira_house", Villager = "samira", Title = "Fixings for a house", Needs = Cost(("saffron", 2), ("rope", 10)), Raises = 2, Home = 1 },
            new() { Id = "samira_villa", Villager = "samira", Title = "Fixings for a villa", Needs = Cost(("black_pearl", 1), ("beam", 8)), Raises = 3, Home = 2 },
            new() { Id = "ione_cottage", Villager = "ione", Title = "Fixings for a cottage", Needs = Cost(("lavender", 4)), Raises = 1 },
            new() { Id = "ione_house", Villager = "ione", Title = "Fixings for a house", Needs = Cost(("firefly", 3), ("plank", 12)), Raises = 2, Home = 1 },
            new() { Id = "ione_villa", Villager = "ione", Title = "Fixings for a villa", Needs = Cost(("star_shard", 2), ("slab", 6)), Raises = 3, Home = 2 },
            new() { Id = "lark_cottage", Villager = "lark", Title = "Fixings for a cottage", Needs = Cost(("honey", 3)), Raises = 1 },
            new() { Id = "lark_house", Villager = "lark", Title = "Fixings for a house", Needs = Cost(("cherry", 5), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "lark_villa", Villager = "lark", Title = "Fixings for a villa", Needs = Cost(("maple_candy", 2), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "odile_cottage", Villager = "odile", Title = "Fixings for a cottage", Needs = Cost(("slime_gel", 6)), Raises = 1 },
            new() { Id = "odile_house", Villager = "odile", Title = "Fixings for a house", Needs = Cost(("bat_wing", 3), ("brick", 10)), Raises = 2, Home = 1 },
            new() { Id = "odile_villa", Villager = "odile", Title = "Fixings for a villa", Needs = Cost(("wisp_dust", 2), ("slab", 6)), Raises = 3, Home = 2 },
            new() { Id = "teasel_cottage", Villager = "teasel", Title = "Fixings for a cottage", Needs = Cost(("wool", 5)), Raises = 1 },
            new() { Id = "teasel_house", Villager = "teasel", Title = "Fixings for a house", Needs = Cost(("cloth", 3), ("rope", 10)), Raises = 2, Home = 1 },
            new() { Id = "teasel_villa", Villager = "teasel", Title = "Fixings for a villa", Needs = Cost(("dye_crimson", 1), ("beam", 6)), Raises = 3, Home = 2 },
            new() { Id = "halvard_cottage", Villager = "halvard", Title = "Fixings for a cottage", Needs = Cost(("cod", 4)), Raises = 1 },
            new() { Id = "halvard_house", Villager = "halvard", Title = "Fixings for a house", Needs = Cost(("sea_salt", 3), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "halvard_villa", Villager = "halvard", Title = "Fixings for a villa", Needs = Cost(("moonstone", 1), ("slab", 8)), Raises = 3, Home = 2 },
            new() { Id = "yarrow_cottage", Villager = "yarrow", Title = "Fixings for a cottage", Needs = Cost(("mint_herb", 4)), Raises = 1 },
            new() { Id = "yarrow_house", Villager = "yarrow", Title = "Fixings for a house", Needs = Cost(("steamed_bun", 2), ("brick", 12)), Raises = 2, Home = 1 },
            new() { Id = "yarrow_villa", Villager = "yarrow", Title = "Fixings for a villa", Needs = Cost(("onsen_egg", 2), ("slab", 10)), Raises = 3, Home = 2 },
            new() { Id = "pell_cottage", Villager = "pell", Title = "Fixings for a cottage", Needs = Cost(("blackberry", 5)), Raises = 1 },
            new() { Id = "pell_house", Villager = "pell", Title = "Fixings for a house", Needs = Cost(("cherry", 4), ("plank", 10)), Raises = 2, Home = 1 },
            new() { Id = "pell_villa", Villager = "pell", Title = "Fixings for a villa", Needs = Cost(("coffee_cup", 2), ("beam", 6)), Raises = 3, Home = 2 },
        ];

        Voyages =
        [
            new() { Id = "cities", Name = "the Drowned Cities", Draw = "Aurel parts and curios, with fair gold", LeastGold = 900, MostGold = 1800, Cargo = Cost(("aether_cell", 1), ("logic_drum", 1), ("brass_bar", 3), ("vigor_tonic", 2)) },
            new() { Id = "isles", Name = "the Spice Isles", Draw = "seed that grows nowhere else, with a little gold", LeastGold = 400, MostGold = 800, Cargo = Cost(("sky_melon_seeds", 5), ("ember_chili_seeds", 5), ("silver_bean_seeds", 5)) },
            new() { Id = "forges", Name = "the Mountain Forges", Draw = "metals and gems, with fair gold", LeastGold = 600, MostGold = 1100, Cargo = Cost(("gold_bar", 3), ("iron_bar", 6), ("brass_bar", 4), ("diamond", 1), ("geode", 4)) },
            new() { Id = "markets", Name = "the Far Markets", Draw = "the most gold and nothing else", LeastGold = 1800, MostGold = 2600, Cargo = Cost() },
        ];

        Studies =
        [
            new() { Id = "filament", Name = "The Ever-Lamp", Floor = 1, Note = "A glass bulb still glows in its bracket, with no oil and no wick. You sketch the wire inside it." },
            new() { Id = "flywheel", Name = "The Great Flywheel", Floor = 2, Note = "A wheel taller than a farmer, still turning by a hair's breadth. You copy down how its weight is hung." },
            new() { Id = "crucible", Name = "The Tilting Crucible", Floor = 3, Note = "A crucible on a counterweight that pours itself. You draw the channels the metal ran in." },
            new() { Id = "bellows", Name = "The Tireless Bellows", Floor = 4, Note = "Two lungs of riveted leather, pumping water that drained away long ago. You trace the valves." },
            new() { Id = "hearth", Name = "The Banked Hearth", Floor = 5, Note = "A boiler still warm to the touch after all these ages. You note how the pipes are lagged." },
            new() { Id = "escapement", Name = "The Patient Escapement", Floor = 6, Note = "Teeth let go of one another one at a time, very exactly. You count them twice." },
            new() { Id = "envelope", Name = "The Folded Sky-Bag", Floor = 7, Note = "Yards of silvered cloth on a frame, made to hold something lighter than air. You copy the seams." },
            new() { Id = "helm", Name = "The Sky Helm", Floor = 8, Note = "A ship's wheel with dials for height as well as heading. You sketch the linkages beneath it." },
            new() { Id = "orrery", Name = "The Brass Orrery", Floor = 9, Note = "The sun, the moon and every wanderer on their arms, still keeping time. You chart the sky they steer by." },
        ];

        Works =
        [
            new() { Id = "lamps", Name = "Aether Lamps", Villager = "tamsin", Studies = ["filament"], Gold = 1200, Days = 1, Materials = Cost(("brass_cog", 6), ("brass_bar", 3), ("copper_bar", 5), ("beam", 10)), Boon = "Tall lamps light the roads, and each part of the day gives back half your health instead of a third.", Thanks = "Every one of them lit at the first try. Well, at the fourth. Come and see the roads tonight!" },
            new() { Id = "drill", Name = "Steam Drill", Villager = "bram", Studies = ["flywheel"], Gold = 1800, Days = 2, Materials = Cost(("brass_cog", 8), ("coil_spring", 6), ("iron_bar", 5), ("steel_bar", 8)), Boon = "Clears the rockfall on the third floor of the Undervault, and every ore vein gives one more.", Thanks = "She bites like nothing I ever forged. The way below the third floor is clear." },
            new() { Id = "foundry", Name = "Steam Foundry", Villager = "bram", Studies = ["crucible"], Gold = 2000, Days = 2, Materials = Cost(("brass_bar", 6), ("coil_spring", 4), ("brick", 100), ("slab", 30), ("steel_bar", 4)), Boon = "Every smelting of bars gives one bar more.", Thanks = "The crucible pours itself, and not a drop wasted. I have been doing this wrong for thirty years." },
            new() { Id = "pump", Name = "Steam Pump", Villager = "finn", Studies = ["bellows"], Gold = 3000, Days = 2, Materials = Cost(("pressure_valve", 4), ("piston_rod", 2), ("brass_bar", 5), ("beam", 25), ("steel_plate", 3)), Boon = "Waters every tilled bed on the farm each morning, and drains the sixth floor of the Undervault.", Thanks = "I know water, and this thing knows it better. Your beds will never go thirsty, and the low floors are dry." },
            new() { Id = "boiler", Name = "Boiler House", Villager = "orrin", Studies = ["hearth"], Gold = 4000, Days = 3, Materials = Cost(("pressure_valve", 5), ("piston_rod", 3), ("brass_bar", 5), ("brick", 150), ("slab", 40), ("steel_plate", 4)), Boon = "Warm pipes run under the fields: out of doors, no crop rests for the season, and any seed may be sown.", Thanks = "Stone I have laid all my life, but never stone that was warm underfoot. Plant what you like." },
            new() { Id = "tower", Name = "Clockwork Tower", Villager = "cassius", Studies = ["escapement"], Gold = 5000, Days = 3, Materials = Cost(("brass_cog", 20), ("coil_spring", 10), ("piston_rod", 4), ("beam", 40), ("steel_plate", 6), ("frost_bar", 6)), Boon = "Every machine on the farm finishes a day sooner, though never in less than one.", Thanks = "It strikes true. The Aurel measured time far more finely than we do, and now so may we." },
            new() { Id = "lift", Name = "Deep Lift", Villager = "bram", Studies = [], Gold = 12000, Days = 3, Materials = Cost(("beam", 60), ("steel_plate", 12), ("mythril_bar", 8), ("coal", 80)), Boon = "A cage down the mine to any fifth floor already reached.", Thanks = "She runs on a cable of my own twisting. Press the lever and mind your hat on the way down." },
            new() { Id = "harbor", Name = "Harbor Office", Villager = "halvard", Studies = [], Gold = 8000, Days = 3, Materials = Cost(("beam", 80), ("rope", 100), ("steel_plate", 10), ("frost_plate", 6)), Boon = "Refits the ships and sends them out on trade runs with a crew.", Thanks = "A proper office, with a proper lamp. Now the ships can be sent out and a log kept. That is all, and it is a lot." },
            new() { Id = "airship", Name = "The Skylark", Villager = "rowan", Studies = ["envelope", "helm", "orrery"], Gold = 10000, Days = 4, Materials = Cost(("aurel_heart", 1), ("aether_cell", 4), ("logic_drum", 3), ("cloth", 6), ("wood", 200), ("beam", 60), ("rope", 40), ("frost_bar", 8), ("frost_plate", 4)), Boon = "The settlement's own airship, which flies home every seventh morning with gold and goods in her hold.", Thanks = "I have built a great many roofs and never one that floated. Look up, neighbor. She is ours, and her lift balloon will carry you up to the floating isles of Skyholm from the mast." },
        ];

        Vehicles =
        [
            new() { Id = "velocipede", Name = "Clockwork Velocipede", Villager = "bram", Requires = "foundry", Gold = 2500, Days = 1, Speed = 11f, Fuel = 0, Materials = Cost(("brass_bar", 4), ("coil_spring", 4), ("brass_cog", 6), ("steel_bar", 4)), Boon = "Two wheels and a spring drive: faster than any horse, and it eats no coal.", Thanks = "Sprung the wheels twice over so your teeth stay in. Mind the corners." },
            new() { Id = "tractor", Name = "Steam Tractor", Villager = "tamsin", Requires = "pump", Gold = 5000, Days = 2, Speed = 5f, Fuel = 40, Materials = Cost(("brass_bar", 6), ("piston_rod", 3), ("brass_cog", 8), ("wood", 60), ("steel_plate", 3)), Boon = "Works three rows at once as you drive: picks what is ripe and waters what is dry, and with a hoe, seeds or fertilizer in hand it tills, sows or feeds.", Thanks = "She drinks coal and leaves furrows straighter than any I could. Keep your toes clear of the tines." },
            new() { Id = "strider", Name = "Brass Strider", Villager = "bram", Requires = "drill", Gold = 6000, Days = 2, Speed = 4.5f, Fuel = 30, Materials = Cost(("brass_bar", 8), ("piston_rod", 4), ("pressure_valve", 4), ("iron_bar", 8), ("steel_plate", 4)), Boon = "A walking engine that breaks rock and ore as it goes, takes half the hurt of any blow and can be walked into the dungeons. Trees fall to it while you hold an axe.", Thanks = "I built it to stand where I would not. Walk it gently indoors. There is no walking it gently indoors." },
            new() { Id = "gyrocopter", Name = "Gyrocopter", Villager = "rowan", Requires = "airship", Gold = 12000, Days = 3, Speed = 10f, Fuel = 30, Materials = Cost(("aether_cell", 3), ("logic_drum", 2), ("cloth", 4), ("brass_bar", 6), ("frost_plate", 3)), Boon = "Flies over water, walls and woods alike, out of reach of anything on the ground. Set it down on open ground to get off.", Thanks = "The little sister of the Skylark. Do not look down, and if you do, do not wave." },
        ];

        Obstacles =
        [
            new() { Id = "bridge", Name = "Broken Bridge", Area = "river", Helper = "rowan", Task = "rowan_bridge", Materials = Cost(("wood", 50), ("stone", 15)) },
            new() { Id = "rockslide", Name = "Rockslide", Area = "mine1", Helper = "bram", Task = "bram_rockslide", Gold = 150, Materials = Cost(("stone", 40), ("wood", 20)) },
            new() { Id = "log", Name = "Ancient Fallen Log", Area = "forest", Helper = "rowan", Task = "rowan_log", Materials = Cost(("copper_bar", 3), ("wood", 20)) },
            new() { Id = "causeway", Name = "Washed-out Causeway", Area = "coast", Helper = "finn", Task = "finn_causeway", Gold = 300, Materials = Cost(("wood", 30), ("plank", 60), ("stone", 30), ("copper_bar", 2), ("rope", 16)) },
            new() { Id = "rockfall", Name = "Mountain Rockfall", Area = "highlands", Helper = "orrin", Task = "orrin_rockfall", Gold = 500, Materials = Cost(("stone", 60), ("plank", 40), ("brick", 60), ("iron_bar", 5)), After = "causeway" },
            new() { Id = "boardwalk", Name = "Sunken Boardwalk", Area = "marsh", Helper = "elowen", Task = "elowen_boardwalk", Gold = 200, Materials = Cost(("wood", 60), ("fiber", 30)) },
            new() { Id = "dunegate", Name = "Buried Caravan Road", Area = "dunes", Helper = "orrin", Task = "orrin_road", Gold = 1500, Materials = Cost(("brick", 60), ("granite", 50), ("slab", 12), ("iron_bar", 8)), After = "rockfall" },
            new() { Id = "skiff", Name = "Holed Sailboat", Area = "isle", Helper = "finn", Task = "finn_boat", Gold = 2000, Materials = Cost(("plank", 40), ("beam", 20), ("hardwood", 20), ("rope", 24), ("iron_bar", 5), ("cloth", 2)), After = "seastair" },
            new() { Id = "craterpath", Name = "Choked Crater Path", Area = "volcano", Helper = "orrin", Task = "orrin_crater", Gold = 3000, Materials = Cost(("slab", 40), ("steel_bar", 6), ("bomb", 8)), After = "skiff" },
            new() { Id = "seastair", Name = "Washed-out Sea Stair", Area = "headland", Helper = "rowan", Task = "rowan_stair", Gold = 1800, Materials = Cost(("plank", 60), ("beam", 20), ("slab", 20), ("hardwood", 20), ("iron_bar", 6)), After = "rockfall" },
            new() { Id = "hollowfall", Name = "Steaming Rockfall", Area = "hollow", Helper = "orrin", Task = "orrin_hollow", Gold = 900, Materials = Cost(("granite", 50), ("beam", 12), ("plank", 40), ("iron_bar", 6)), After = "dunegate" },
            new() { Id = "vaultdoor", Name = "Seized Brass Hatch", Area = "vault1", Helper = "tamsin", Task = "tamsin_hatch", Gold = 300, Materials = Cost(("copper_bar", 4), ("stone", 40)), After = "log" },
            new() { Id = "icefall", Name = "Frozen Icefall", Area = "frostpeak", Helper = "bram", Task = "bram_ice", Gold = 2500, Materials = Cost(("coal", 40), ("beam", 30), ("steel_bar", 6), ("gold_bar", 2)), After = "seastair" },
            new() { Id = "barrowdoor", Name = "Sealed Barrow Door", Area = "barrow1", Helper = "cassius", Task = "cassius_barrow", Gold = 1200, Materials = Cost(("amethyst", 2), ("topaz", 2), ("ancient_coin", 1)), After = "dunegate" },
            new() { Id = "sloop", Name = "Sloop on the Slip", Area = "corsair", Helper = "finn", Gold = 3000, Materials = Cost(("plank", 120), ("beam", 40), ("hardwood", 30), ("rope", 50), ("iron_bar", 10), ("slab", 10), ("cloth", 8)), After = "skiff" },
            new() { Id = "brigantine", Name = "Brigantine on the Slip", Area = "mangrove", Helper = "finn", Gold = 6000, Materials = Cost(("plank", 150), ("beam", 80), ("hardwood", 40), ("rope", 80), ("steel_bar", 10), ("steel_plate", 6), ("cloth", 16)), After = "sloop" },
            new() { Id = "galleon", Name = "Galleon on the Slip", Area = "cinder", Helper = "halvard", Gold = 12000, Materials = Cost(("plank", 200), ("beam", 120), ("rope", 100), ("steel_plate", 12), ("frost_bar", 10), ("frost_plate", 6), ("croc_hide", 20), ("cloth", 30)), After = "brigantine" },
            new() { Id = "icebreaker", Name = "Icebreaker on the Slip", Area = "glacier", Helper = "rowan", Gold = 25000, Materials = Cost(("beam", 100), ("rope", 60), ("steel_plate", 16), ("frost_plate", 8), ("mythril_bar", 12), ("mythril_plate", 10), ("cinder_core", 6)), After = "galleon" },
            new() { Id = "shaft20", Name = "Collapsed Deep Shaft", Area = "mine20", Helper = "bram", Gold = 8000, Materials = Cost(("beam", 40), ("steel_plate", 8), ("frost_bar", 8), ("coal", 60)), After = "icefall" },
            new() { Id = "shaft30", Name = "Frozen Pressure Hatch", Area = "mine30", Helper = "orrin", Gold = 15000, Materials = Cost(("mythril_bar", 10), ("mythril_plate", 6), ("frost_plate", 6), ("rime_shard", 10)), After = "shaft20" },
            new() { Id = "shaft40", Name = "Sealed Abyssal Door", Area = "mine40", Helper = "tamsin", Gold = 30000, Materials = Cost(("mythril_plate", 14), ("frost_plate", 10), ("steel_plate", 20), ("rime_shard", 20), ("cinder_core", 10), ("croc_hide", 20)), After = "shaft30" },
            new() { Id = "bramble", Name = "Thorn Ward", Area = "ruins", Helper = "cassius", Task = "cassius_thorns", Gold = 1000, Materials = Cost(("crystal", 5), ("gold_bar", 2)) },
        ];

        // Boots, legends, the cask, the way home and some placeables.
        Add("leather_boots", "Leather Boots", ItemKind.Boots, 150);
        Add("springheel_boots", "Springheel Boots", ItemKind.Boots, 300);
        Add("ember_boots", "Ember Boots", ItemKind.Boots, 500);
        Add("wyrmscale_boots", "Wyrmscale Boots", ItemKind.Boots, 2000);
        Add("hoarfang_boots", "Hoarfang Boots", ItemKind.Boots, 1500);
        Add("cask", "Cask", ItemKind.Placeable, 80);
        Add("homing_charm", "Homing Charm", ItemKind.Special, 20, supply: true);
        Add("fountain", "Fountain", ItemKind.Placeable);
        Add("weathervane", "Weathervane", ItemKind.Placeable);
        Add("whale_vane", "Whale Weathervane", ItemKind.Placeable, 90);
        Add("pinwheel", "Pinwheel", ItemKind.Placeable, 20);
        Add("founder_statue", "Founder's Statue", ItemKind.Placeable);

        // A helper that does the picking, and the leaves it wants.
        Add("harvest_golem", "Harvest Golem", ItemKind.Placeable, 200);

        // What the second festival of each season hands out.
        Add("painted_egg", "Painted Egg", ItemKind.Forage, 20, 40, 4);
        Add("pumpkin_candy", "Pumpkin Candy", ItemKind.Food, 30, 240, 10, BuffKind.Speed);
        Add("jack_o_lantern", "Jack-o'-Lantern", ItemKind.Placeable, 30);
        Add("flower_press", "Flower Press", ItemKind.Placeable, 20);
        Add("pressed_flower", "Pressed Flower", ItemKind.Artisan, 80);
        Add("pressed_frame", "Pressed Flower Frame", ItemKind.Placeable, 60);
        Add("snowman", "Snowman", ItemKind.Placeable);

        // What Lantern Night is made of: lanterns to float and hang, rockets for the evening show and a kite for a breezy day. All fetch less than their makings.
        Add("paper_lantern", "Paper Lantern", ItemKind.Special, 6, supply: true);
        Add("lantern_line", "Lantern Line", ItemKind.Placeable, 10);
        Add("firework", "Firework", ItemKind.Special, 8, supply: true);
        Add("kite", "Kite", ItemKind.Special, 12, supply: true);
        Add("star_lantern", "Star Lantern", ItemKind.Placeable, 100, award: true);
        Add("lantern_hat", "Lantern Bearer's Hat", ItemKind.Hat);

        // What the Aurel left in the Undervault, and what a tinker makes of it.
        foreach ((string id, string name, int price) in (ReadOnlySpan<(string, string, int)>)[("scrap_brass", "Scrap Brass", 12), ("brass_bar", "Brass Bar", 90), ("brass_cog", "Brass Cog", 30), ("coil_spring", "Coil Spring", 35), ("pressure_valve", "Pressure Valve", 70), ("piston_rod", "Piston Rod", 80), ("aether_cell", "Aether Cell", 150), ("logic_drum", "Thinking Drum", 180), ("aurel_heart", "Aurel Heart", 600)])
        {
            Add(id, name, ItemKind.Resource, price);
        }

        Add("clockwork_sprinkler", "Clockwork Sprinkler", ItemKind.Placeable, 200);
        Add("gear_lamp", "Gear Lamp", ItemKind.Placeable, 90);
        Add("brass_orrery", "Brass Orrery", ItemKind.Placeable, 500);
        Add("steam_fountain", "Steam Fountain", ItemKind.Placeable, 350);
        Add("clockwork_bird", "Clockwork Bird", ItemKind.Placeable, 80);
        Add("aviator_cap", "Aviator's Cap", ItemKind.Hat);
        Add("piston_boots", "Piston Boots", ItemKind.Boots, 340);

        // What the Sunken Barrow yields, and what is made of it.
        Add("linen_wrap", "Old Linen", ItemKind.Resource, 30);
        Add("scarab_shell", "Scarab Shell", ItemKind.Resource, 25);
        Add("spirit_ash", "Spirit Ash", ItemKind.Resource, 45);
        Add("king_seal", "King's Seal", ItemKind.Resource, 500);
        Add("khopesh", "Khopesh", ItemKind.Tool);
        Add("scarab_ring", "Scarab Ring", ItemKind.Ring, 400);
        Add("linen_boots", "Linen Boots", ItemKind.Boots, 200);

        // What is made of the stars that fall, and the glass for watching them.
        Add("star_lamp", "Star Lamp", ItemKind.Placeable, 60);
        Add("star_ring", "Star Ring", ItemKind.Ring, 400);
        Add("telescope", "Telescope", ItemKind.Placeable, 100);
        Add("moon_dial", "Lunar Dial", ItemKind.Placeable, 120);

        // The minstrel's instruments and the things that make a little music of their own.
        Add("lute", "Lute on a Stand", ItemKind.Placeable, 90);
        Add("harp", "Harp", ItemKind.Placeable, 250);
        Add("music_box", "Music Box", ItemKind.Placeable, 120);
        Add("music_stand", "Music Stand", ItemKind.Placeable, 20);
        Add("hand_drum", "Hand Drum", ItemKind.Placeable, 20);
        Add("wind_chime", "Wind Chime", ItemKind.Placeable, 20);

        // The alchemist's cauldron and what comes out of it. A brew fetches nothing, so that no mix can be turned into money.
        Add("cauldron", "Cauldron", ItemKind.Placeable, 60);
        Add("wellspring_cordial", "Wellspring Cordial", ItemKind.Brew);
        Add("quicksilver_tonic", "Quicksilver Tonic", ItemKind.Brew);
        Add("stoneskin_brew", "Stoneskin Brew", ItemKind.Brew);
        Add("lure_philtre", "Lure Philtre", ItemKind.Brew);
        Add("gillwater", "Gillwater", ItemKind.Brew);
        Add("fortune_draught", "Fortune Draught", ItemKind.Brew);
        Add("coldfire_tonic", "Coldfire Tonic", ItemKind.Brew);
        Add("ogre_brew", "Ogre's Brew", ItemKind.Brew);
        Add("murky_draught", "Murky Draught", ItemKind.Brew, fill: 40, supply: true);

        // The tailor's dyes, which fetch well under the plants they were made from, and the cloth and woven things that take their colour.
        Dyes =
        [
            new() { Id = "red", Name = "Poppy Red", Color = "d8483c", Price = 40, Hint = "Red flowers, berries and fruit.", Sources = Cost(("poppy", 2), ("cranberry", 3), ("tomato", 3), ("rosehip", 3)) },
            new() { Id = "yellow", Name = "Sunflower Yellow", Color = "f2d03c", Price = 40, Hint = "Golden blooms and wild spring flowers.", Sources = Cost(("sunflower", 2), ("daffodil", 3), ("corn", 3), ("saffron", 1)) },
            new() { Id = "blue", Name = "Cornflower Blue", Color = "4a88d8", Price = 40, Hint = "Blue blooms and dark berries.", Sources = Cost(("aster", 2), ("blueberry", 3), ("bog_myrtle", 3)) },
            new() { Id = "green", Name = "Fern Green", Color = "56ac48", Price = 40, Hint = "Leafy crops and herbs.", Sources = Cost(("kale", 2), ("mint_herb", 3), ("cucumber", 3), ("nettle", 4)) },
            new() { Id = "purple", Name = "Heather Purple", Color = "9456c4", Price = 40, Hint = "Violet flowers, and crops that grow dark.", Sources = Cost(("pansy", 2), ("lavender", 2), ("eggplant", 2), ("grape", 3)) },
            new() { Id = "orange", Name = "Ochre Orange", Color = "ee8a2c", Price = 40, Hint = "Orange roots and squashes.", Sources = Cost(("carrot", 3), ("pumpkin", 1), ("tulip", 2)) },
            new() { Id = "crimson", Name = "Flame Crimson", Color = "b8203c", Price = 110, Rare = true, Hint = "Only a flower bred from two others burns this deep.", Sources = Cost(("flame_tulip", 1)) },
            new() { Id = "indigo", Name = "Dusk Indigo", Color = "3c3c9c", Price = 190, Rare = true, Hint = "Only a flower bred from two others holds the dusk.", Sources = Cost(("dusk_sunflower", 1)) },
            new() { Id = "gold", Name = "Starlight Gold", Color = "e8b82c", Price = 130, Rare = true, Hint = "Only a flower bred from two others shines like this.", Sources = Cost(("star_poppy", 1)) },
            new() { Id = "silver", Name = "Moonlit Silver", Color = "bcc8e0", Price = 150, Rare = true, Hint = "Only a flower bred from two others keeps the moon's own light.", Sources = Cost(("moon_aster", 1)) },
        ];

        Add("dye_vat", "Dye Vat", ItemKind.Placeable, 80);
        Add("linen_bolt", "Bolt of Linen", ItemKind.Artisan, 25);
        Add("woven_rug", "Woven Rug", ItemKind.Placeable, 25);
        Add("flag_garland", "Flag Garland", ItemKind.Placeable, 20);
        Add("pennant", "Pennant", ItemKind.Placeable, 20);
        Add("dress_form", "Dress Form", ItemKind.Placeable, 60);
        Add("tailor_cap", "Tailor's Cap", ItemKind.Hat);
        Add("courier_cap", "Courier's Cap", ItemKind.Hat);
        Add("sun_hat", "Linen Sun Hat", ItemKind.Hat);
        Add("knit_cap", "Woolly Cap", ItemKind.Hat);
        Add("flat_cap", "Tweed Flat Cap", ItemKind.Hat);
        Add("sailor_cap", "Sailor's Cap", ItemKind.Hat);
        Add("pith_helmet", "Pith Helmet", ItemKind.Hat);
        Add("fez", "Red Fez", ItemKind.Hat);
        Add("bowler_hat", "Bowler Hat", ItemKind.Hat);
        Add("cowboy_hat", "Drover's Hat", ItemKind.Hat);
        Add("boater", "Straw Boater", ItemKind.Hat);
        Add("sou_wester", "Sou'wester", ItemKind.Hat);
        Add("bonnet", "Spring Bonnet", ItemKind.Hat);
        Add("bucket_hat", "Bucket Hat", ItemKind.Hat);

        Add("salt_cod", "Salt Cod", ItemKind.Food, 300, 480, 50, BuffKind.Angler);
        Add("sailcloth", "Sailcloth", ItemKind.Resource, 110);
        Add("pickled_limes", "Pickled Limes", ItemKind.Food, 440, 440, 45, BuffKind.Speed);
        Add("honey_linctus", "Honey Linctus", ItemKind.Food, 240, 120, 75);
        Add("fever_tea", "Fever Tea", ItemKind.Food, 270, 280, 70);
        Add("captains_grog", "Captain's Grog", ItemKind.Food, 330, 320, 20, BuffKind.Might);
        Add("plum_duff", "Plum Duff", ItemKind.Food, 380, 560, 60, BuffKind.Might);
        Add("sea_chart", "Sea Chart", ItemKind.Resource, 480);
        Add("bog_tea", "Bog Tea", ItemKind.Food, 220, 320, 35, BuffKind.Speed);
        Add("reed_basket", "Reed Basket", ItemKind.Resource, 150);
        Add("marsh_cordial", "Marsh Cordial", ItemKind.Food, 450, 520, 60, BuffKind.Speed);
        Add("healing_tea", "Healing Tea", ItemKind.Food, 220, 240, 80);
        Add("moss_poultice", "Moss Poultice", ItemKind.Resource, 160);
        Add("lotus_balm", "Lotus Balm", ItemKind.Resource, 380);
        Add("tanned_leather", "Tanned Leather", ItemKind.Resource, 110);
        Add("coconut_rice", "Coconut Rice", ItemKind.Food, 110, 560, 60, BuffKind.Might);
        Add("crocskin_satchel", "Crocskin Satchel", ItemKind.Resource, 380);
        Add("ash_peppers", "Ash Roasted Peppers", ItemKind.Food, 340, 520, 55, BuffKind.Might);
        Add("hotground_hash", "Hotground Hash", ItemKind.Food, 520, 640, 70, BuffKind.Miner);
        Add("fired_mug", "Fired Mug", ItemKind.Resource, 50);
        Add("blown_glass", "Blown Glass", ItemKind.Resource, 260);
        Add("ember_glass", "Ember Glass", ItemKind.Resource, 560);
        Add("spiced_cider", "Spiced Cider", ItemKind.Food, 480, 480, 50, BuffKind.Speed);
        Add("cinder_chili", "Cinder Chili", ItemKind.Food, 600, 680, 75, BuffKind.Might);
        Add("hearth_blanket", "Hearth Blanket", ItemKind.Resource, 580);
        Add("pine_nut_brittle", "Pine Nut Brittle", ItemKind.Food, 320, 400, 40, BuffKind.Speed);
        Add("fur_mittens", "Fur Mittens", ItemKind.Resource, 260);
        Add("trapper_stew", "Trapper's Stew", ItemKind.Food, 520, 640, 70, BuffKind.Might);
        Add("pickled_smelt", "Pickled Smelt", ItemKind.Food, 340, 480, 50, BuffKind.Angler);
        Add("ice_hole_stew", "Ice Hole Stew", ItemKind.Food, 540, 680, 75, BuffKind.Angler);
        Add("winter_broth", "Winter Broth", ItemKind.Food, 300, 440, 60, BuffKind.Miner);
        Add("frostberry_cordial", "Frostberry Cordial", ItemKind.Food, 290, 360, 55, BuffKind.Might);
        Add("snowdrift_elixir", "Snowdrift Elixir", ItemKind.Food, 460, 400, 100);
        items.AddRange(KitchenItems());
        items.AddRange(HungerItems());
        items.AddRange(CookbookItems());
        items.AddRange(DelveItems());
        items.AddRange(HarvestItems());
        items.AddRange(SeasonDayItems());
        items.AddRange(GleaningItems());
        items.AddRange(SecretItems());
        items.AddRange(DungeonItems());
        items.AddRange(ObstacleItems());
        items.AddRange(ArmsItems());

        foreach (DyeInfo dye in Dyes)
        {
            Add(dye.Item, dye.Name + " Dye", ItemKind.Artisan, dye.Price);

            foreach ((string source, int count) in dye.Sources)
            {
                machines.Add(new MachineRecipe { Machine = "dye_vat", Input = source, InputCount = count, Output = dye.Item, Days = 1 });
            }
        }

        machines.Add(new MachineRecipe { Machine = "loom", Input = "fiber", InputCount = 10, Output = "linen_bolt", Days = 1 });

        // A cask makes the same drink or cheese worth twice as much, for those who can wait a week.
        foreach (string young in items.Where(item => item.Id.StartsWith("wine_", StringComparison.Ordinal) || item.Id is "cheese" or "goat_cheese" or "yak_cheese" or "ale" or "pale_ale").Select(item => item.Id).ToList())
        {
            ItemInfo source = items.First(item => item.Id == young);
            Add("aged_" + young, "Aged " + source.Name, ItemKind.Artisan, source.Price * 2, source.Fill + 80, source.Health + 10);
            machines.Add(new MachineRecipe { Machine = "cask", Input = young, Output = "aged_" + young, Days = 7 });
        }

        Paintings = Views.SelectMany(view => view.Moods.Select(mood => new PaintingInfo { Id = view.Painting(mood), View = view, Mood = mood })).ToDictionary(painting => painting.Id);

        foreach (PaintingInfo painting in Paintings.Values)
        {
            int price = painting.Mood switch { PaintingMood.Rainbow or PaintingMood.Aurora => 220, PaintingMood.Dusk or PaintingMood.Rain => 150, _ => 100 };
            Add(painting.Id, painting.Name, ItemKind.Painting, price);
        }

        SeasonMeals(items);
        Items = items.ToDictionary(item => item.Id);
        HashSet<string> poured = ["milk", "large_milk", "goat_milk", "yak_milk", "ale", "pale_ale", "coffee_cup", "green_tea", "lemonade", "pineapple_smoothie", "yuzu_tea", "butter_tea", "health_potion", "vigor_tonic", "winter_tonic", "honey_linctus", "fever_tea", "captains_grog", "bog_tea", "marsh_cordial", "healing_tea", "spiced_cider", "frostberry_cordial", "snowdrift_elixir", "honey_mead"];
        Drinks = items.Where(item => item.Kind == ItemKind.Brew || item.Id.StartsWith("wine_", StringComparison.Ordinal) || item.Id.StartsWith("juice_", StringComparison.Ordinal)).Select(item => item.Id).Concat(poured).Concat(["rye_kvass", "mango_lassi", "dragon_tea", "moon_milk"]).Concat(HungerDrinks()).Concat(HarvestDrinks()).Concat(SeasonDayDrinks()).ToHashSet();

        Villagers = Dressed([.. BuildVillagers(), .. IslanderVillagers(), .. NewcomerVillagers(), .. LatecomerVillagers(), .. TownsfolkVillagers()]);
        Errands =
        [
            new() { Villager = "rowan", Title = "A Proper Frame", Hat = "carpenters_cap", Ask = "I want to frame one house in this valley the old way. Bring me timber, stone and a little copper for the pins?", Thanks = "Would you look at that joint. Here, a carpenter should not go bareheaded.", Needs = Cost(("wood", 100), ("stone", 50), ("copper_bar", 2)) },
            new() { Villager = "marigold", Title = "First Seed Fair", Hat = "straw_hat", Ask = "I am putting together a seed fair table. Could you spare some of the spring's best?", Thanks = "They are perfect! Take this, or you will burn out there.", Needs = Cost(("parsnip", 5), ("potato", 5), ("daffodil", 3)) },
            new() { Villager = "bram", Title = "Cold Forge", Hat = "forge_goggles", Ask = "Forge ate the last of my stock. Iron and coal, and I will owe you.", Thanks = "Good. My spare pair. Sparks do not care how clever you are.", Needs = Cost(("iron_bar", 3), ("coal", 10)) },
            new() { Villager = "sable", Title = "The Night Watch", Hat = "warden_hood", Ask = "The palisade has gaps. I need iron, stakes and something that goes bang.", Thanks = "That will hold. Wear this on the late walk home.", Needs = Cost(("iron_bar", 2), ("wood", 40), ("bomb", 3)) },
            new() { Villager = "finn", Title = "Supper for the Dock", Hat = "fishing_hat", Ask = "Promised the dock a fish supper and the fish had other plans. Help a fisher save face?", Thanks = "You saved my good name, what there is of it. My lucky hat. Mostly lucky.", Needs = Cost(("carp", 3), ("perch", 3)) },
            new() { Villager = "elowen", Title = "The Green Remedy", Hat = "flower_crown", Ask = "A tonic I am brewing wants what the woods give freely, if you know where to look.", Thanks = "The woods like you. I wove this while it steeped.", Needs = Cost(("wild_mushroom", 3), ("mint_herb", 3), ("glowcap", 1)) },
            new() { Villager = "juniper", Title = "A Full Table", Hat = "cook_toque", Ask = "A whole party is coming and my larder is empty. Bread and greens, whenever you have a moment!", Thanks = "Nobody left hungry! You have earned a place in my kitchen.", Needs = Cost(("bread", 5), ("salad", 2)) },
            new() { Villager = "cassius", Title = "A Footnote in Stone", Hat = "scholar_hat", Ask = "My account of the ruins lacks evidence. An amethyst and an old coin would settle two arguments.", Thanks = "Splendid. I shall cite you. Also, have my second best hat.", Needs = Cost(("amethyst", 1), ("ancient_coin", 1)) },
            new() { Villager = "hazel", Title = "Lean Pickings", Hat = "rancher_hat", Ask = "The herd is eating me out of house and home. Wheat and hay would see us through.", Thanks = "Fat and happy, the lot of them. You look like you ride, so here.", Needs = Cost(("wheat", 10), ("hay", 10)) },
            new() { Villager = "tamsin", Title = "Perpetual Something", Hat = "propeller_cap", Ask = "I am THIS close to a machine that does... something. Metal and sap, please!", Thanks = "It spins! I built a smaller one for your head. Do not stand in a strong wind.", Needs = Cost(("iron_bar", 2), ("gold_bar", 1), ("sap", 15)) },
            new() { Villager = "wren", Title = "A Better Kennel", Hat = "ear_band", Ask = "Rain gets into the kennel. Boards and bedding would make some very good dogs very happy.", Thanks = "Listen to those tails thump. Now you can be part of the pack.", Needs = Cost(("wood", 60), ("fiber", 30)) },
            new() { Villager = "orrin", Title = "The Old Quarry", Hat = "lamp_helmet", Ask = "I mean to reopen a seam. Dressed stone for the props, and a geode so I can read the rock.", Thanks = "She is sound. Take my old lamp, and never trust a dark ceiling.", Needs = Cost(("stone", 100), ("geode", 2)) },
            new() { Villager = "samira", Title = "Packed for the Road", Hat = "silk_turban", Ask = "My old road kit is more moth than kit. Cloth for the awnings, cactus fruit for the water skins and chitin to patch the saddlebags?", Thanks = "Look at that. I could leave tomorrow, and I find I'm not in a hurry. Here, the sun shows no mercy to a bare head.", Needs = Cost(("cloth", 1), ("cactus_fruit", 8), ("chitin", 4)) },
            new() { Villager = "ione", Title = "A New Lens", Hat = "stargazer_hat", Ask = "My great glass cracked on the road, and the sky does not wait. Crystal for the lens, copper for the tube and a piece of a star to set it true?", Thanks = "Oh, that is sharp. I can count the rings on things. Take my spare hat, so you remember to look up.", Needs = Cost(("crystal", 2), ("copper_bar", 4), ("star_shard", 2)) },
            new() { Villager = "lark", Title = "A New Set of Strings", Hat = "minstrel_cap", Ask = "Three strings gone and the fourth is thinking about it. Wool to wind them, copper to draw them and sap to hold the bridge. Would you?", Thanks = "Listen to that. Listen! Here, my second cap. Wear it and people will expect a song, so be warned.", Needs = Cost(("wool", 2), ("copper_bar", 3), ("sap", 10)) },
            new() { Villager = "odile", Title = "A Steadier Flame", Hat = "singed_cap", Ask = "My burner has one temperature, which is 'oh no'. Copper for a new throat, a crystal to see the flame through and some wisp dust to coax it blue?", Thanks = "Look. LOOK. It is holding. I have not smelled hair once. Have my spare cap, it has seen things.", Needs = Cost(("copper_bar", 3), ("crystal", 1), ("wisp_dust", 3)) },
            new() { Villager = "teasel", Title = "Six Dresses for a Wedding", Hat = "tailor_cap", Ask = "A wedding party has ordered six dresses, and I am out of thread, cloth and any good sense. Cloth to cut, linen to line it and a few poppies to make the ribbon blush?", Thanks = "Oh, that will hang beautifully. Here, my second cap. A tailor should never go out with a bare head and an uneven hem.", Needs = Cost(("cloth", 2), ("linen_bolt", 6), ("poppy", 3)) },
            new() { Villager = "halvard", Title = "Wicks and Brass", Hat = "keeper_cap", Ask = "The old lamp wants new wicks and a good deal of polish. Copper bars for the fittings, fiber for the wicks and sea salt to scour the glass. Would you see to it?", Thanks = "Look at that glass. You could shave in it. Here, my second cap. It has been through a few storms and kept its shape.", Needs = Cost(("copper_bar", 2), ("fiber", 20), ("sea_salt", 3)) },
            new() { Villager = "yarrow", Title = "A Boiler and Clean Linen", Hat = "bath_towel", Ask = "The boiler eats wood by the cartload and the linen cupboard is bare as a bone. Wood for the fire, fiber to weave new towels and a few mineral salts for the water. Could you?", Thanks = "Hot water and clean linen: the whole of my trade, and you have just handed it to me. Take this towel. Everyone should own one good towel.", Needs = Cost(("wood", 40), ("fiber", 20), ("mineral_salts", 3)) },
            new() { Villager = "pell", Title = "A Satchel That Keeps the Rain Out", Hat = "courier_cap", Ask = "My satchel has been rained on for six winters and the letters inside have started to run. Linen to line it, fiber to stitch it and a copper buckle to hold the flap down against any weather. Could you?", Thanks = "Dry letters! Do you know how rare that is on a bad day? Take this cap. It has carried a hundred thousand letters, and I would like it to see a hundred thousand more.", Needs = Cost(("linen_bolt", 2), ("fiber", 20), ("copper_bar", 1)) },
        ];
        Junk = [.. Junk, .. FlavorJunk()];
        RainbowFinds = [.. RainbowFinds, .. FlavorRainbowFinds()];
        ShipGifts = [.. ShipGifts, .. FlavorShipGifts()];
        Machines = [.. Machines, .. FlavorMachines()];
        Machines = [.. Machines, .. HomeMachines(Machines)];
        WeatherLines = [.. WeatherLines, .. FlavorWeatherLines(), .. HungerWeatherLines(), .. HourWeatherLines()];
        LanternLines = [.. LanternLines, .. FlavorLanternLines(), .. HungerLanternLines(), .. HourLanternLines()];
        HeldLines = [.. HeldLines, .. FlavorHeldLines(), .. HungerHeldLines(), .. HourHeldLines()];
        HungerLines = HungerTalk();
        Activities = Reworded([.. Pastimes(), .. TogetherActivities(), .. HourPastimes(), .. HourTogether()]);
        HourLines = HourTalk();
        DoingLines = DoingTalk();
        CompanionLines = CompanionTalk();
        Banter = PairTalk();
        Habits = [.. Tastes(), .. TownsfolkTastes()];
        DishRequests = HungerRequests();
        Bottles = [.. Bottles.Take(Bottles.Count - 1), .. FlavorBottles(), Bottles[^1]];
        Pages = FlavorPages();
        Bottles = [.. Bottles.Take(Bottles.Count - 1), .. MoreBottles(), Bottles[^1]];
        Bottles = [.. Bottles.Take(Bottles.Count - 1), .. HungerBottles(), .. HourBottles(), .. HarvestBottles(), Bottles[^1]];
        Pages = [.. Pages.Take(9), .. MorePages(), .. Pages.Skip(9)];
        Pages = [.. Pages.Take(9), .. HungerPages(), .. Pages.Skip(9)];
        Pages = [.. Pages.Take(Pages.Count - 1), .. HourPages(), .. HarvestPages(), Pages[^1]];
        Hunts = [.. Hunts, .. MoreHunts()];
        Bounties = [.. Bounties, .. MoreBounties()];
        Curios = [.. Curios, .. MoreCurios().Select(curio => curio.Id)];
        Hiders = [.. Hiders, .. FlavorHiders()];
        Anglers = [.. Anglers, .. FlavorAnglers()];
        SupperGuests = Costumed([.. SupperGuests, .. FlavorSupperGuests(), .. TravellerGuests()]);
        Visitors = Told(Costumed([.. Visitors, .. Wayfarers()]));
        Arrangements = [.. Arrangements, .. FlavorArrangements()];
        Daydreams = [.. Daydreams, .. FlavorDaydreams()];
        Achievements =
        [
            Goal("sketches", "Open Air", "Paint 5 different views between you", "views_painted", 5, 500),
            Goal("landscapes", "Landscape Painter", "Paint every view", "views_painted", Views.Count, 2500),
            Goal("gallery", "A Whole Gallery", "Paint 40 different pictures between you", "pictures_painted", 40, 3000),
            Goal("dyes", "True Colors", "Make every color of dye", "dyes_found", Dyes.Count, 3000),
            Goal("commissions", "Well Stitched", "Fill 5 commissions for the sewing circle", "commissions", 5, 2000),
            Goal("brewed", "Bubbling Over", "Bottle 20 brews that work between you", "brewed", 20, 800),
            Goal("brews", "Great Work", "Discover every brew", "brews_found", Brews.Count, 3000),
            Goal("harvest", "Green Thumb", "Harvest 50 crops", "harvest", 50, 300),
            Goal("hybrids", "Crop Breeder", "Raise every cross-bred crop", "hybrids", Crops.Values.Count(crop => crop.IsHybrid), 3000),
            Goal("harvest_big", "Breadbasket", "Harvest 500 crops", "harvest", 500, 2000),
            Goal("fish", "Angler", "Catch 25 fish", "fish", 25, 300),
            Goal("fish_big", "Old Salt", "Catch 150 fish", "fish", 150, 1500),
            Goal("forage", "Wanderer", "Gather 60 wild things", "forage", 60, 400),
            Goal("berries", "Briar Picker", "Gather 60 blackberries", "berries", 60, 400),
            Goal("berries_big", "Jam Season", "Gather 300 blackberries", "berries", 300, 1500),
            Goal("compote", "Simple Fare", "Stew 10 berry compotes at the campfire", "crafted_berry_compote", 10, 300),
            Goal("slain", "Defender", "Fell 50 monsters", "slain", 50, 500),
            Goal("slain_big", "Champion", "Fell 300 monsters", "slain", 300, 2500),
            Goal("crowned", "Crown Taker", "Bring down 10 champion monsters", "champions", 10, 1500),
            Goal("births", "New Arrivals", "Raise 8 young ones on the farm", "births", 8, 1500),
            Goal("depth", "Spelunker", "Reach mine floor 10", "depth", 10, 800),
            Goal("depth_big", "Into the Deep", "Reach mine floor 20", "depth", 20, 2500),
            Goal("depth_abyss", "Deep Delver", "Reach mine floor 50", "depth", 50, 5000),
            Goal("hulls", "Ship's Captain", "Raise all four hulls at the coast", "hulls", 4, 3000),
            Goal("islands", "Island Hopper", "Set foot on all four far islands", "islands", 4, 3000),
            Goal("docks", "Sea Dog", "Reach the dock of every far island from the open sea", "docks", 4, 2500),
            Goal("outposts", "Outpost Builder", "Raise the hall of every far island's outpost", "outposts", 4, 3000),
            Goal("islanders", "Island Neighbors", "Have every islander move in", "islanders", 12, 4000),
            Goal("bosses", "Boss Hunter", "Fell seven of the great beasts of the islands and the deep", "bosses", 7, 8000),
            Goal("mythril_tools", "Mythril Smith", "Upgrade all six tools to mythril", "mythril_tools", 6, 6000),
            Goal("runs", "Shipping Magnate", "Bring ten trade runs home", "runs", 10, 3000),
            Goal("kraken", "Kraken Slayer", "Fell the kraken of the open sea", "slain_kraken", 1, 5000),
            Goal("ghost_ship", "Ghost Hunter", "Sink a ghost ship", "slain_ghost_ship", 1, 3000),
            Goal("admiral", "Admiral", "Refit the ships to their finest", "ship_level", 4, 6000),
            Goal("bounties", "Bounty Hunter", "Claim 10 weekly bounties", "bounties", 10, 3000),
            Goal("wyrm", "Wyrmslayer", "Fell a cave wyrm", "slain_wyrm", 1, 2000),
            Goal("yeti", "Snowbound", "Fell 10 yetis", "slain_yeti", 10, 2000),
            Goal("pearls", "Pearl Diver", "Bring up 10 sea pearls between you", "pearls", 10, 2000),
            Goal("shark", "Shark Wrangler", "Fell 10 reef sharks", "slain_shark", 10, 2000),
            Goal("lava", "Lava Walker", "Quench 100 tiles of lava between you", "quenched", 100, 1500),
            Goal("arena", "Into the Ring", "Win wave 5 in the warden's arena", "arena_best", 5, 500),
            Goal("arena_big", "Pride of the Pit", "Win wave 12 in the warden's arena", "arena_best", 12, 2000),
            Goal("salamander", "Fire Tamer", "Fell 10 lava salamanders", "slain_salamander", 10, 2000),
            Goal("barrow_king", "Kingbreaker", "Lay the Barrow King to rest", "slain_barrow_king", 1, 2000),
            Goal("undervault", "Heart of the Works", "Still the Brass Colossus at the heart of the Undervault", "slain_brass_colossus", 1, 2500),
            Goal("studies", "Draftsman", "Sketch all nine machines of the Aurel", "studies", 9, 1500),
            Goal("flights", "Skyfarer", "See the airship home eight times", "flights", 8, 3000),
            Goal("updrafts", "Windborne", "Ride forty updrafts on Skyholm", "updrafts", 40, 1200),
            Goal("great_works", "City of Brass", "Build all nine great works", "great_works", 9, 5000),
            Goal("vehicles", "Full Steam", "Have all four steam vehicles built", "vehicles", 4, 4000),
            Goal("balloons", "Cloud Fisher", "Catch 20 weather balloons from the gyrocopter", "balloons", 20, 2000),
            Goal("artisan", "Artisan", "Collect 50 goods from machines", "artisan", 50, 800),
            Goal("dishes", "Home Cooking", "Cook 25 different dishes between you", "dishes", 25, 600),
            Goal("cookbook", "The Fernhollow Cookbook", "Cook 70 different dishes between you", "dishes", 70, 2500),
            Goal("treats", "Soft Touch", "Hand 40 favorite foods to pets and farm animals", "treats", 40, 500),
            Goal("animals", "Farmhand", "Collect 40 animal goods", "animal_goods", 40, 600),
            Goal("fruit", "Orchardist", "Pick 40 fruit", "fruit", 40, 600),
            Goal("sold", "Merchant", "Sell 1000 items", "sold", 1000, 3000),
            Goal("giant", "Colossus", "Grow and fell a giant crop", "giant", 1, 1000),
            Goal("geodes", "Rockhound", "Crack 15 geodes", "geodes", 15, 800),
            Goal("pets", "Best Friends", "Pet your pets 30 times", "pet_days", 30, 800),
            Goal("cup", "Champion Angler", "Win the Anglers' Cup", "cups", 1, 1500),
            Goal("bottles", "Message Received", "Read every message in a bottle", "bottles", Bottles.Count, 3000),
            Goal("bugs", "Naturalist", "Net 60 insects", "bugs", 60, 800),
            Goal("birds", "Bird Watcher", "Watch every kind of bird at a feeder", "bird_kinds", Birds.Count, 2500),
            Goal("bird_visits", "Early Bird", "Watch 60 visitors to feeders", "birds_watched", 60, 600),
            Goal("guide", "Field Guide", "Net every kind of insect", "insect_kinds", Critters.Count, 3000),
            Goal("shrine", "Devoted", "Complete every offering at the shrine", "offerings", 6, 5000),
            Goal("errands", "Trusted Friend", "Run 15 errands for neighbors", "errands", 15, 3000),
            Goal("treasure", "Treasure Hunter", "Haul up 10 sunken chests", "treasures", 10, 1000),
            Goal("confidant", "Confidant", "Hear 12 things neighbors only tell friends", "scenes", 12, 1500),
            Goal("founders", "Keeper of the Story", "Find every page of the founders' journal", "pages", Pages.Count, 3000),
            Goal("fish_kinds", "Master Angler", "Catch every kind of fish", "fish_kinds", Fish.Count - 1, 5000),
            Goal("hoards", "X Marks the Spot", "Unearth 5 buried treasures", "hoards", 5, 2500),
            Goal("recruits", "Open Door", "Welcome ten neighbors to the settlement", "recruited", 10, 2000),
            Goal("homes", "Hearth and Home", "Raise five neighbors' homes above their tents", "upgrades", 5, 2500),
            Goal("hosting", "Open Table", "Feed your neighbors 100 meals from the message board", "fed", 100, 2500),
            Goal("meals", "A Full Table", "Cook 100 servings between you", "meals", 100, 2500),
            Goal("stall", "Open for Business", "Sell 100 goods from a farm stand", "stand_sales", 100, 1500),
            Goal("panned", "Gold in the Shallows", "Wash 25 pans at glinting spots in the water", "panned", 25, 1000),
            Goal("skips", "Ripple Maker", "Skip a stone seven times across the water", "best_skips", 7, 500),
            Goal("dash", "Fleet of Foot", "Win 10 gold medals at starting posts between you", "golds", 10, 1500),
            Goal("slimes", "Jelly Keeper", "Raise 4 colors of slime", "slime_kinds", 4, 800),
            Goal("slimes_all", "Full Spectrum", "Raise every color of slime", "slime_kinds", Slimes.Count, 3000),
            Goal("books", "Well Read", "Find every lost book of the library", "books", Books.Count, 3000),
            Goal("potter", "Muddy Hands", "Take 30 pieces from potter's wheels and kilns between you", "fired", 30, 1200),
            Goal("snowmen", "Frosty Company", "Build 10 snowmen between you", "snowmen", 10, 500),
            Goal("castles", "King of the Beach", "Build 10 sandcastles between you", "castles", 10, 500),
            Goal("wreaths", "Garland Day", "Set flower wreaths on neighbors 20 times between you", "wreaths", 20, 600),
            Goal("angels", "Heavenly Host", "Make snow or sand angels on 10 days between you", "angels", 10, 500),
            Goal("supper", "Soup's On", "Feed 25 diners at the tavern's supper", "supper_served", 25, 600),
            Goal("supper_flawless", "Not an Empty Plate", "Get through a supper with everyone fed, and none with a dish they dislike", "supper_flawless", 1, 500),
            Goal("rosettes", "Best in Show", "Win 3 gold rosettes at the Valley Show", "show_golds", 3, 2000),
            Goal("gems", "Gem Setter", "Have Bram set gems 8 times between you", "enchants", 8, 1500),
            Goal("keepsakes", "Finder's Honor", "Bring back 10 lost keepsakes between you", "keepsakes", 10, 2000),
            Goal("wishes", "Wishful Thinking", "Make 20 wishes at the well between you", "wishes", 20, 800),
            Goal("company", "Good Company", "Spend a good while out with 5 different neighbors", "companions", 5, 1500),
            Goal("seeker", "Ready or Not", "Find 12 neighbors at hide and seek", "hiders_found", 12, 1000),
            Goal("beacon", "Keeper of the Flame", "Light the headland's beacon on 14 nights", "beacons", 14, 1500),
            Goal("headland_fish", "Cliff Angler", "Land 25 fish at Gannet Head", "headland_fish", 25, 1200),
            Goal("soaks", "Thoroughly Steeped", "Soak long enough to feel it on 14 days between you", "soaks", 14, 1200),
            Goal("hollow_fish", "Hot Water Angler", "Land 20 fish in the Steaming Hollow", "hollow_fish", 20, 1000),
            Goal("expeditions", "Trade Winds", "Welcome home 10 trade runs", "expeditions", 10, 3000),
            Goal("cleared", "Exterminator", "Clear 5 infested mine floors", "cleared_floors", 5, 2500),
            Goal("festivals", "Life of the Party", "Take part in festivals 12 times", "festivals", 12, 2000),
            Goal("lanterns", "Lights on the Water", "Float 25 paper lanterns between you", "lanterns", 25, 800),
            Goal("fireworks", "The Sky Alight", "Light up the sky with a Lantern Night show", "firework_shows", 1, 1500),
            Goal("kites", "Fair Winds", "Fly a kite on 10 breezy days between you", "kites", 10, 1200),
            Goal("bands", "Full Band", "Sound three different instruments together 5 times between you", "bands", 5, 800),
            Goal("roasts", "Round the Fire", "Toast 25 treats over a fire between you", "roasts", 25, 600),
            Goal("drifted", "Out on the Water", "Gather 30 things afloat between you", "drifted", 30, 700),
            Goal("mown", "Make Hay", "Cut 100 tufts of tall grass between you", "mown", 100, 500),
            Goal("tabletop", "Four of a Kind", "Win 10 table games against neighbors between you", "table_wins", 10, 600),
            Goal("umbrellas", "Room for Two", "Hold your umbrella over a neighbor caught without one, 10 times between you", "shared_umbrellas", 10, 600),
            Goal("clouds", "Head in the Clouds", "Make out every shape in the clouds", "cloud_shapes", Daydreams.Count(shape => !shape.Stars), 800),
            Goal("stars", "Star Chart", "Find every figure of stars, season by season", "constellations", Daydreams.Count(shape => shape.Stars), 1500),
            Goal("pressed", "Between the Pages", "Press every kind of flower", "pressed_kinds", Blooms.Count, 2000),
            Goal("mastery", "Old Hand", "Raise a skill to level 10", "masteries", 1, 2000),
            Goal("rainbows", "Over the Rainbow", "Reach the end of the rainbow 5 times between you", "rainbows", 5, 1000),
            Goal("rings", "Light on Your Feet", "Dance in fairy rings 10 times between you", "rings", 10, 600),
            Goal("rockpools", "Rock Pooler", "Find every creature of the tide pools", "tide_kinds", Tidelings.Count, 1500),
            Goal("hermits", "Moving Day", "Find new shells for 10 hermit crabs between you", "hermits", 10, 800),
            Goal("whales", "Whale Song", "Be answered by the sky whales 5 times between you", "whales", 5, 800),
            Goal("arrangements", "Florist", "Make every named arrangement", "arrangements", Arrangements.Count, 1500),
            Goal("parcels", "Special Delivery", "Send 20 presents by post between you", "parcels", 20, 600),
            Goal("cairns", "Balancing Act", "Balance a cairn as high as it will go", "cairns", 1, 500),
            Goal("voyages", "Full Sail", "Send a bark boat its farthest, in a gale", "voyages", 1, 300),
        ];

        Projects = [.. Projects, .. TownProjects()];
        TownEvents = [.. TownScenes().Select(scene => scene.Event)];
        Recruits = [.. Recruits, .. IslanderRecruits(), .. NewcomerRecruits(), .. LatecomerRecruits(), .. TownsfolkRecruits()];
        Upgrades = [.. Upgrades, .. IslanderUpgrades()];
        Tasks = [.. Tasks, .. IslanderTasks(), .. NewcomerTasks(), .. LatecomerTasks(), .. TownsfolkTasks()];
        Errands = [.. Errands, .. IslanderErrands(), .. NewcomerErrands(), .. LatecomerErrands(), .. TownsfolkErrands()];
        Companions = [.. Companions, .. IslanderCompanions(), .. NewcomerCompanions(), .. LatecomerCompanions(), .. TownsfolkCompanions()];
        Keepsakes = [.. Keepsakes, .. IslanderKeepsakes(), .. NewcomerKeepsakes(), .. LatecomerKeepsakes(), .. TownsfolkKeepsakes()];
        Chores = [.. Chores, .. IslanderChores(), .. NewcomerChores(), .. LatecomerChores(), .. Duties(), .. TownsfolkChores()];
        Kindnesses = [.. Kindnesses, .. IslanderKindnesses(), .. NewcomerKindnesses(), .. LatecomerKindnesses(), .. MoreKindnesses(), .. TownsfolkKindnesses()];
        Chats = [.. Chats, .. IslanderChats(), .. NewcomerChats(), .. LatecomerChats(), .. TownsfolkChats(), .. MoreChats(), .. HungerChats(), .. HourChats(), .. HarvestChats()];
        Recipes = [.. Recipes, .. IslanderRecipes(), .. NewcomerRecipes(), .. LatecomerRecipes(), .. TownsfolkRecipes()];
        Recipes = [.. Recipes, .. KitchenRecipes(), .. HungerRecipes(), .. CookbookRecipes()];
        Achievements = [.. Achievements, .. DepthAchievements()];
        Perks = [.. Perks, .. DepthPerks()];
        Achievements = [.. Achievements, .. DepthAchievements2()];
        Perks = [.. Perks, .. DepthPerks2()];
        Achievements = [.. Achievements, .. HungerAchievements()];
        Perks = [.. Perks, .. HungerPerks()];
        Achievements = [.. Achievements, .. HourAchievements()];
        Perks = [.. Perks, .. HourPerks()];
        Enemies = Enemies.Concat(WildBeasts().Select(beast => KeyValuePair.Create(beast.Id, beast))).ToDictionary();
        Populations = [.. Populations, .. WildBeastPopulations()];
        Happenings = [.. Happenings, .. WildBeastHappenings(), .. MoreHappenings(), .. HungerHappenings(), .. HourHappenings(), .. RoadsideHappenings(), .. WorldHappenings()];
        Rumors = [.. Rumors, .. MoreRumors(), .. HungerRumors(), .. HourRumors(), .. HarvestRumors()];
        Delves = [.. Delves, .. WildBeastDelves()];
        Hunts = [.. Hunts, .. WildBeastHunts()];
        Enemies = Enemies.Concat(RosterBeasts().Select(beast => KeyValuePair.Create(beast.Id, beast))).ToDictionary();
        Hunts = [.. Hunts, .. RosterHunts()];
        Delves = [.. Delves, .. RosterDelves()];
        MineTiers = MineRosters();
        Missions = [.. Missions.Take(Missions.Count - 1), .. CalendarMissions(), .. HungerMissions(), .. HourMissions(), Missions[^1]];
        AskVariants = AskAlternates().Concat(AnselAskVariants()).Concat(LindenAskVariants()).Concat(DaceAskVariants()).Concat(RueAskVariants()).Concat(TownsfolkAskVariants()).ToDictionary();
        stories = ExtendStories(AllStories());
        Plays = [.. AllPlays(), .. ArcPlays(), .. FolkPlays(), .. StoryPlays(), .. ArmsPlays(), .. TownEventPlays()];
        Folk = BuildFolk();
        Tales = BuildStory();
        plays = Plays.ToDictionary(play => play.Id);
        Arcs = BuildArcs();
        Chronicle = BuildChronicle();
        Roles = BuildRoles();
        CrewProjects = BuildCrewProjects();
        Inscriptions = BuildInscriptions();
        FloorEvents = [.. BuildFloorEvents(), .. WorldFloorEvents()];
        Puzzles = BuildPuzzles();
        Obstacles = [.. Obstacles.Select(obstacle => obstacle with { Ways = ObstacleWays(obstacle.Id) })];
        Inscriptions = [.. Inscriptions, .. PuzzleClues()];
        MiniBosses = BuildMiniBosses();
        Gear = BuildGear();
        Enemies = Enemies.Concat(EliteBeasts().Select(beast => KeyValuePair.Create(beast.Id, beast))).ToDictionary();
        Enemies = Enemies.Concat(DungeonBeasts().Select(beast => KeyValuePair.Create(beast.Id, beast))).ToDictionary();
        MiniBosses = [.. MiniBosses, .. DungeonMasters()];
        MineTiers = [.. MineTiers, .. DungeonRosters()];
        Depths = DungeonDepths();
        Delves = [.. Delves, .. DungeonDelves()];
        Recipes = [.. Recipes, .. GearRecipes(), .. DelveRecipes()];
        Chats = [.. Chats, .. ArcChats()];
        Recipes = [.. Recipes, .. HarvestRecipes(), .. WaterRecipes(), .. GleaningRecipes(), .. SeasonDayRecipes()];
        Achievements = [.. Achievements, .. HarvestAchievements()];
        Perks = [.. Perks, .. HarvestPerks()];
        Missions = [.. Missions.Take(Missions.Count - 1), .. HarvestMissions(), .. TownMissions(), Missions[^1] with { Target = Villagers.Count(villager => villager.Island is null) }];
        Gleanings = BuildGleanings();
        Gatherings = [.. Gatherings, .. SeasonGatherings(), .. WorldGatherings()];
        Activities = [.. Activities, .. SeasonPrep(), .. WorldPrep(), .. VillagerHobbies(), .. TownPastimes()];
        Secrets = [.. Secrets, .. WorldSecrets()];
        Chronicle = [.. Chronicle, .. SecretPages(), .. WaterLegends()];
        Encounters = BuildEncounters();
        Episodes = BuildEpisodes();
        Challenges = BuildChallenges();
        Chronicle = [.. Chronicle, .. EncounterPages(), .. EpisodePages(), .. PuzzlePages(), .. ChallengePages(), .. TownsfolkPages(), .. LibraryPages()];
        Caravan = [.. Caravan, .. HarvestCaravan()];
        Villagers = [.. Villagers.Select(villager => villager.Id == "marigold" ? villager with { Stock = [.. villager.Stock, .. HarvestSeeds()] } : villager)];
        Achievements = [.. Achievements, .. StoryGoals(), .. DeepGoals(), .. AlmanacGoals()];
        GoodsLate();
        Enemies = Enemies.Concat(ArmsBeasts().Select(beast => KeyValuePair.Create(beast.Id, beast))).ToDictionary();
        ArmsLate();
        Recipes = [.. Levelled([.. Recipes, .. GoodsRecipes()])];
        HomeLate();
    }

    /// <inheritdoc />
    public IReadOnlyList<SlimeInfo> Slimes { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, ItemInfo> Items { get; }

    /// <inheritdoc />
    public float ClockPace { get; } = 0.8f;

    /// <inheritdoc />
    public int ClockCap { get; } = 1380;

    /// <inheritdoc />
    public int Postage { get; } = 25;

    /// <inheritdoc />
    public int Freight { get; } = 20;

    /// <inheritdoc />
    public IReadOnlyList<string> Wreaths { get; } = ["blossom_wreath", "sunflower_wreath", "rosehip_wreath", "holly_wreath"];

    /// <inheritdoc />
    public int CairnHeight { get; } = 8;

    /// <inheritdoc />
    public int ShowRockets { get; } = 4;

    /// <inheritdoc />
    public IReadOnlySet<string> Drinks { get; }

    /// <inheritdoc />
    public IReadOnlyList<PetInfo> Pets { get; } =
    [
        new() { Kind = "dog", Name = "Bracken", Price = 1500, Knack = "guards you", HeelX = -1.2f, PorchX = -0.5f, Haunts = ["home", "farm", "home"], Presents = ["geode", "ancient_coin", "bone", "clay_idol", "wild_mushroom"], Treats = ["bone", "egg"] },
        new() { Kind = "cat", Name = "Soot", Price = 1000, Knack = "leaves fish on the doorstep", HeelX = 1.2f, PorchX = 1.5f, Haunts = ["home", "well", "home"], Presents = ["sardine", "carp", "perch", "shell", "mint_herb"], Treats = ["sardine", "perch"] },
        new() { Kind = "rabbit", Name = "Thistle", Price = 800, Knack = "noses out wild food on your walks", HeelX = -2.1f, HeelY = 0.9f, PorchX = -0.5f, PorchY = 2.6f, Haunts = ["home", "farm", "home"], Presents = ["daffodil", "mint_herb", "blackberry", "hazelnut"], Treats = ["carrot", "parsnip"] },
        new() { Kind = "parrot", Name = "Mango", Price = 2000, Knack = "wins over the neighbors", HeelX = 2.1f, HeelY = -0.8f, PorchX = 1.5f, PorchY = 2.6f, Haunts = ["home", "plaza", "home"], Presents = ["hazelnut", "coconut", "banana", "blackberry"], Treats = ["sunflower", "strawberry"] },
        new() { Kind = "turtle", Name = "Pebble", Price = 1200, Knack = "calms the fish on your line", HeelX = 0, HeelY = 1.1f, PorchX = 0.5f, PorchY = 3.5f, Haunts = ["home", "pond", "home"], Presents = ["shell", "snail", "mussel", "crayfish"], Treats = ["lettuce", "melon"] },
        new() { Kind = "hedgehog", Name = "Conker", Price = 900, Knack = "blunts monsters' blows", HeelX = 2.1f, HeelY = 0.9f, PorchX = 2.5f, PorchY = 2.6f, Haunts = ["home", "farm", "home"], Presents = ["acorn", "pinecone", "snail", "blackberry", "wild_mushroom"], Treats = ["snail", "blackberry"] },
        new() { Kind = "cogowl", Name = "Tick", Title = "wind-up owl", Builder = "tamsin", Price = 1500, Materials = new Dictionary<string, int> { ["brass_bar"] = 3, ["brass_cog"] = 10, ["coil_spring"] = 6 }, Knack = "lights your way and draws in what lies about", HeelX = -1, HeelY = -0.9f, PorchX = -1.5f, Presents = ["scrap_brass", "brass_cog", "coil_spring", "aurel_coin"], Treats = ["coal", "sap"] },
    ];

    /// <inheritdoc />
    public IReadOnlyList<AnglerInfo> Anglers { get; } =
    [
        new() { Villager = "finn", Points = [380, 460, 520, 420] },
        new() { Villager = "orrin", Points = [290, 330, 300, 340] },
        new() { Villager = "sable", Points = [250, 300, 270, 230] },
        new() { Villager = "wren", Points = [200, 240, 260, 180] },
        new() { Villager = "bram", Points = [180, 200, 230, 210] },
        new() { Villager = "juniper", Points = [160, 220, 190, 150] },
        new() { Villager = "rowan", Points = [150, 170, 200, 160] },
        new() { Villager = "hazel", Points = [120, 160, 140, 130] },
        new() { Villager = "marigold", Points = [140, 110, 130, 100] },
        new() { Villager = "cassius", Points = [60, 80, 70, 90] },
    ];

    /// <inheritdoc />
    public IReadOnlyList<BottleInfo> Bottles { get; } =
    [
        new() { Text = "To whoever fishes this out: we came into the valley with one tent and a sack of seed. It was enough. I hope it still is." },
        new() { Text = "My last tin of bait. I have given up. The carp have won, and I wish you better luck against them.", Gift = "bait", Count = 10 },
        new() { Text = "A field looks lonely without a scarecrow at the end of the rows. Mine has a hat, and a name, and opinions about the weather." },
        new() { Text = "Fish bite sooner in a morning mist. Do not tell Finn I told you. Finn thinks it is a secret of the trade." },
        new() { Text = "I found this in the old ruins and could not say whose face is on it. Perhaps you can.", Gift = "ancient_coin" },
        new() { Text = "The Moonfin lives only in the water of the old ruins. I had it on my line for the length of a song. I still hum the song." },
        new() { Text = "Mulch your beds. Damp earth under mulch is as often as not damp still the next morning, and your back will thank you.", Gift = "mulch", Count = 10 },
        new() { Text = "When a rainbow stands over the valley, cast. The fish forget to fight, and the wild turns generous." },
        new() { Text = "From a castaway on a very small rock: the isle's tide sometimes leaves a black pearl in the sand. I left mine behind for the next soul.", Gift = "black_pearl" },
        new() { Text = "The old road over the highlands was good road. Someone ought to clear it and walk it again, for those of us who laid it." },
        new() { Text = "I buried something and my knees will not take me back to it. The map is yours. Dig kindly.", Gift = "treasure_map" },
        new() { Text = "Seven hops! I threw one more for luck and it went straight to the bottom. Here is a pocketful of good flat ones.", Gift = "stone", Count = 5 },
        new() { Text = "Cut the tall grass slowly and look before you bundle it. I have found four leaves where there should be three. Take my spare.", Gift = "four_leaf_clover" },
        new() { Text = "When the great golem rears up, do not stand your ground to admire it. Watch the ring it draws, and be somewhere else.", Gift = "health_potion" },
        new() { Text = "A magpie came to my feeder and paid for its supper with this. I have been buying better nuts ever since.", Gift = "topaz" },
        new() { Text = "After rain, look for a ring of toadstools. Dance in it, and take a friend if you have one. I ate most of what I got.", Gift = "wild_mushroom", Count = 3 },
        new() { Text = "Lay a blanket and set a dish on it for two. Food shared with company goes half as far again, and so does an afternoon.", Gift = "berry_tart" },
        new() { Text = "If you have read all of ours, write one of your own and give it to the water. Someone will be glad of it.", Gift = "diamond" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<PetalInfo> Petals { get; } =
    [
        new() { Id = "kinship", Deed = "Become a close friend of a neighbor" },
        new() { Id = "mastery", Deed = "Raise a skill to level 10" },
        new() { Id = "errands", Deed = "Run 6 errands" },
        new() { Id = "angler", Deed = "Land 20 kinds of fish between you" },
        new() { Id = "wyrm", Deed = "See a cave wyrm slain" },
        new() { Id = "barrow", Deed = "See the king of the barrow laid to rest" },
        new() { Id = "museum", Deed = "Complete the collection" },
        new() { Id = "shrine", Deed = "Make every offering at the shrine" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<HiderInfo> Hiders { get; } =
    [
        new() { Villager = "finn", Invite = "Psst! Fancy hide and seek?", Start = "Count slow. I'm a big fish to fit anywhere!", Found = "Ha! You reeled me in.", Unfound = "The one that got away!", Presents = ["shell", "sea_glass"] },
        new() { Villager = "marigold", Invite = "Ooh, play hide and seek with me?", Start = "No peeking! Not even a little!", Found = "Eek! You found me!", Unfound = "I stayed hidden! I won!", Presents = ["daffodil", "blackberry"] },
        new() { Villager = "elowen", Invite = "Can you find what hides in plain sight?", Start = "Close your eyes. The leaves will mind me.", Found = "The bushes told on me, did they?", Unfound = "Nobody sees the quiet ones.", Presents = ["mint_herb", "elderflower"] },
        new() { Villager = "tamsin", Invite = "Hide and seek? I have a theory to test!", Start = "Starting the experiment. Count!", Found = "Data point! You're very good.", Unfound = "Theory proven: undetectable!", Presents = ["hazelnut", "bread"] },
        new() { Villager = "wren", Invite = "The dogs want hide and seek. So do I.", Start = "Count! And no sniffing me out.", Found = "Good nose! Good, good nose.", Unfound = "Not even the dogs found me.", Presents = ["blackberry", "hazelnut"] },
        new() { Villager = "lark", Invite = "A round of hide and seek, to a tune?", Start = "Count in time, and I shall vanish!", Found = "Alas! Discovered mid-verse.", Unfound = "A ballad of the unfound!", Presents = ["rosehip", "daffodil"] },
        new() { Villager = "samira", Invite = "Care to wager you can't find me?", Start = "I have hidden from worse than you. Count!", Found = "Sharp eyes. The wager is yours.", Unfound = "Too slow! I keep the wager.", Presents = ["coconut", "honey"] },
    ];

    /// <inheritdoc />
    public IReadOnlyList<CompanionInfo> Companions { get; } =
    [
        new() { Villager = "rowan", Knack = CompanionKnack.Timber, Help = "Rowan reads the grain: every tree you fell gives more wood.", Joins = "Lead on. I'll bring the good saw.", Leaves = "Back to the bench for me." },
        new() { Villager = "marigold", Knack = CompanionKnack.Water, Help = "Marigold waters any thirsty crop she passes.", Joins = "Ooh, an outing! I'll bring the little can.", Leaves = "Tell the sprouts I said goodnight." },
        new() { Villager = "bram", Knack = CompanionKnack.Guard, Help = "Bram swings the hammer at anything that comes close.", Joins = "Fine. Someone has to keep you in one piece.", Leaves = "Forge is getting cold." },
        new() { Villager = "sable", Knack = CompanionKnack.Guard, Help = "Sable keeps watch and cuts down what comes close.", Joins = "Stay where I can see you.", Leaves = "You did fine. Get home safe." },
        new() { Villager = "finn", Knack = CompanionKnack.Angler, Help = "Finn knows where they lie: fish bite sooner.", Joins = "Is there water where we're going? There's always water.", Leaves = "Off to dream about the big one." },
        new() { Villager = "elowen", Knack = CompanionKnack.Forage, Help = "Elowen gathers the wild things you walk past into your pack.", Joins = "The valley has something for us today.", Leaves = "My kettle is calling." },
        new() { Villager = "juniper", Knack = CompanionKnack.Cook, Help = "Juniper brought a basket, and feeds you when you flag.", Joins = "Let me just pack a few things. All right, a lot of things.", Leaves = "The inn won't run itself, love." },
        new() { Villager = "cassius", Knack = CompanionKnack.Study, Help = "Cassius explains everything, and what you practice sticks better.", Joins = "Field work! I have missed field work.", Leaves = "I must write this down before it fades." },
        new() { Villager = "hazel", Knack = CompanionKnack.Water, Help = "Hazel waters any thirsty crop she passes.", Joins = "Chores go quicker with two. Snort.", Leaves = "Evening feed won't wait." },
        new() { Villager = "tamsin", Knack = CompanionKnack.Tinker, Help = "Tamsin empties finished machines into your pack as you pass.", Joins = "Yes! I want to hear how everything is running.", Leaves = "I just had an idea. Bye!" },
        new() { Villager = "wren", Knack = CompanionKnack.Forage, Help = "Wren has sharp eyes, and gathers wild things into your pack.", Joins = "A long walk. Good. I need one.", Leaves = "The dogs will want their supper." },
        new() { Villager = "orrin", Knack = CompanionKnack.Stone, Help = "Orrin shows you where to strike: rocks give up more.", Joins = "Slow and steady. Mind you keep up with slow.", Leaves = "These old knees say that will do." },
        new() { Villager = "samira", Knack = CompanionKnack.Guard, Help = "Samira has guarded caravans, and sees off what comes close.", Joins = "A road and good company. What more is there?", Leaves = "Until the next road." },
        new() { Villager = "ione", Knack = CompanionKnack.Study, Help = "Ione teaches you to notice, and what you practice sticks better.", Joins = "Out in the open air? Well. For you.", Leaves = "The first stars are mine." },
        new() { Villager = "lark", Knack = CompanionKnack.Lull, Help = "Lark hums as you walk, and a monster that comes close nods off.", Joins = "A walking song, then!", Leaves = "The next verse is waiting for me." },
        new() { Villager = "odile", Knack = CompanionKnack.Distill, Help = "Odile tops up whatever you drink, so a brew taken along the way lasts until the day ends.", Joins = "A field trial! Wait, my spare flasks.", Leaves = "I left something on a low flame. Probably." },
        new() { Villager = "pell", Knack = CompanionKnack.Forage, Help = "Pell knows every verge of the valley, and gathers wild things from the road into your pack.", Joins = "A walk with no parcels in it. How strange.", Leaves = "The post will not sort itself." },
        new() { Villager = "teasel", Knack = CompanionKnack.Forage, Help = "Teasel has an eye for anything that might take a dye, and gathers wild things into your pack.", Joins = "Out of doors? In these shoes? ...Give me a moment to change them.", Leaves = "My thread is tangled. It is always tangled." },
        new() { Villager = "halvard", Knack = CompanionKnack.Lantern, Help = "Halvard walks with his lantern lit: monsters hurt you a fifth less in the evening and underground.", Joins = "Let me fetch the lantern. Somewhere it is always wanted.", Leaves = "Tonight's lamp will not trim itself." },
        new() { Villager = "yarrow", Knack = CompanionKnack.Kettle, Help = "Yarrow carries a kettle of barley tea and pours you a cup when you are hungry or hurt: up to twice a day.", Joins = "Fresh air! Let me fill the flask first.", Leaves = "The boiler will not stoke itself. Mind how you go." },
    ];

    /// <inheritdoc />
    public IReadOnlyList<SupperRankInfo> SupperRanks { get; } =
    [
        new() { Name = "Roadside Table", Renown = 0, Covers = 6, Dishes = 3, TipJar = 120 },
        new() { Name = "Local Favorite", Renown = 20, Covers = 8, Dishes = 3, TipJar = 200, Gift = "supper_board" },
        new() { Name = "Valley Table", Renown = 60, Covers = 10, Dishes = 4, TipJar = 300, Hat = "maitre_cap" },
        new() { Name = "Famous Hearth", Renown = 140, Covers = 12, Dishes = 5, TipJar = 420, Gift = "supper_candelabra" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<SupperGuestInfo> SupperGuests { get; } =
    [
        new() { Name = "A peddler", Sprite = "char_pedlar", Look = new() { Body = BodyType.Masculine, Skin = 3, Hair = 8, HairColor = 5, Eyes = 1, Beard = 1, Outfit = 4, OutfitChoices = new("11"), OutfitColor = 18, OutfitColor2 = 0, OutfitColor3 = 21 } },
        new() { Name = "A pilgrim", Sprite = "char_pilgrim", Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 14, HairColor = 1, Eyes = 4, Outfit = 7, OutfitColor = 2, OutfitColor2 = 0, OutfitColor3 = 3 } },
        new() { Name = "A bargee", Sprite = "char_bargee", Look = new() { Body = BodyType.Masculine, Skin = 5, Hair = 1, HairColor = 1, Eyes = 3, Outfit = 0, OutfitChoices = new("1"), OutfitColor = 12, OutfitColor2 = 3, OutfitColor3 = 3 } },
        new() { Name = "A courier", Sprite = "char_courier", Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 3, HairColor = 9, Eyes = 1, Outfit = 10, OutfitColor = 5, OutfitColor2 = 0, OutfitColor3 = 21 } },
    ];

    /// <inheritdoc />
    public IReadOnlySet<string> NotSupper { get; } = new HashSet<string> { "health_potion", "vigor_tonic", "winter_tonic", "honey_linctus", "snowdrift_elixir" };

    /// <inheritdoc />
    public IReadOnlyList<IReadOnlyList<string>> DriftFinds { get; } =
    [
        ["watercress"],
        ["water_lily"],
        ["water_chestnut"],
        ["sea_glass"],
    ];

    /// <inheritdoc />
    public IReadOnlyList<IReadOnlyList<string>> ForageFinds { get; } =
    [
        ["daffodil", "mint_herb", "wild_mushroom", "nettle"],
        ["blackberry", "mint_herb", "shell", "elderflower"],
        ["wild_mushroom", "blackberry", "glowcap", "hazelnut", "rosehip"],
        ["snow_flower", "glowcap", "holly", "spruce_tips"],
    ];

    /// <inheritdoc />
    public IReadOnlyList<DyeInfo> Dyes { get; }

    /// <inheritdoc />
    public IReadOnlySet<string> Dyeable { get; private set; } = new HashSet<string> { "woven_rug", "flag_garland", "pennant", "dress_form", "clay_pot", "garden_urn", "chest", "armchair", "rocking_chair", "deck_chair", "flower_basket", "glazed_vase" };

    /// <inheritdoc />
    public IReadOnlyList<BrewInfo> Brews { get; } =
    [
        new() { Id = "wellspring_cordial", Effect = BrewKind.Wellspring, Ingredients = ["wild_mushroom", "mint_herb"], Description = "A little health comes back to you each time the day moves on.", Teacher = "odile", Hearts = 2, Riddle = "Something that comes up in the dark and something that cools the tongue. Tiredness cannot stand the pair." },
        new() { Id = "quicksilver_tonic", Effect = BrewKind.Quicksilver, Ingredients = ["coffee", "bat_wing"], Description = "Your feet hardly touch the ground.", Teacher = "odile", Hearts = 3, Riddle = "What keeps a farmer awake, shaken up with something that never flies in a straight line." },
        new() { Id = "stoneskin_brew", Effect = BrewKind.Stoneskin, Ingredients = ["bone", "boar_hide"], Description = "Blows hurt you 30% less.", Teacher = "odile", Hearts = 3, Riddle = "What holds a body up and what keeps the weather off it, both off something that meant you harm." },
        new() { Id = "lure_philtre", Effect = BrewKind.Lure, Ingredients = ["slime_gel", "shell"], Description = "Fish bite twice as soon.", Teacher = "odile", Hearts = 4, Riddle = "Fish are fools for a thing that wobbles. Give it the empty house of somebody from the water." },
        new() { Id = "gillwater", Effect = BrewKind.Gills, Ingredients = ["toad_skin", "seaweed"], Description = "You swim almost as fast as you walk under the sea.", Teacher = "odile", Hearts = 4, Riddle = "One who breathes through their coat, and a green thing that went under the sea and did not mind." },
        new() { Id = "fortune_draught", Effect = BrewKind.Fortune, Ingredients = ["glowcap", "topaz", "blackberry"], Description = "Luck is with you: monsters, ore veins and wild finds often give extra.", Teacher = "odile", Hearts = 5, Riddle = "Three: a light that grows, a yellow stone, and the sweetest thing a thorn guards." },
        new() { Id = "coldfire_tonic", Effect = BrewKind.Coldfire, Ingredients = ["snow_flower", "wisp_dust"], Description = "Quenching lava takes next to no effort.", Teacher = "odile", Hearts = 6, Riddle = "A bloom that opens in the cold, and what is left of a light that gives no heat." },
        new() { Id = "ogre_brew", Effect = BrewKind.Ogre, Ingredients = ["garlic", "boar_hide", "ruby"], Description = "Your blows and arrows land much harder.", Teacher = "odile", Hearts = 8, Riddle = "Three: breath that clears a room, the coat off something that charges, and a red stone." },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, BloomInfo> Blooms { get; } = new BloomInfo[]
    {
        new() { Id = "tulip", Season = Season.Spring },
        new() { Id = "daffodil", Season = Season.Spring },
        new() { Id = "flame_tulip", Season = Season.Spring },
        new() { Id = "poppy", Season = Season.Summer },
        new() { Id = "sunflower", Season = Season.Summer },
        new() { Id = "lavender", Season = Season.Summer },
        new() { Id = "elderflower", Season = Season.Summer },
        new() { Id = "lotus", Season = Season.Summer },
        new() { Id = "water_lily", Season = Season.Summer },
        new() { Id = "star_poppy", Season = Season.Summer },
        new() { Id = "dusk_sunflower", Season = Season.Summer },
        new() { Id = "aster", Season = Season.Fall },
        new() { Id = "saffron", Season = Season.Fall },
        new() { Id = "moon_aster", Season = Season.Fall },
        new() { Id = "pansy", Season = Season.Winter },
        new() { Id = "snow_flower", Season = Season.Winter },
        new() { Id = "holly", Season = Season.Winter },
        new() { Id = "ice_bloom", Season = Season.Winter },
        new() { Id = "edelweiss" },
        new() { Id = "desert_rose" },
        new() { Id = "sea_thrift" },
        new() { Id = "cattail" },
    }.ToDictionary(bloom => bloom.Id);

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Vases { get; } = new Dictionary<string, int> { ["posy_jar"] = 3, ["glazed_vase"] = 4, ["flower_basket"] = 5 };

    /// <inheritdoc />
    public IReadOnlyList<ArrangementInfo> Arrangements { get; } =
    [
        new() { Id = "growers_pride", Name = "Grower's Pride", Hint = "Three different blooms that no seed packet ever held.", Reward = 400, Among = ["flame_tulip", "dusk_sunflower", "star_poppy", "moon_aster"], Kinds = 3 },
        new() { Id = "far_places", Name = "Far Places", Hint = "One from the high rocks, one from the sand and one from the sea's edge.", Reward = 300, Stems = ["edelweiss", "desert_rose", "sea_thrift"] },
        new() { Id = "winter_light", Name = "Winter Light", Hint = "Three things that do not mind the cold: white, red and blue.", Reward = 300, Stems = ["snow_flower", "holly", "ice_bloom"] },
        new() { Id = "waters_edge", Name = "Water's Edge", Hint = "What floats, what rises from the mud and what stands about beside them.", Reward = 250, Stems = ["lotus", "water_lily", "cattail"] },
        new() { Id = "four_seasons", Name = "Four Seasons", Hint = "A whole year in one vessel. It takes more room than a jar has.", Reward = 250, Seasons = 4 },
        new() { Id = "sunrise", Name = "Sunrise", Hint = "Yellow trumpet, tall gold face and a tulip on fire.", Reward = 200, Stems = ["daffodil", "sunflower", "flame_tulip"] },
        new() { Id = "twilight", Name = "Twilight", Hint = "Purples for the end of the day, one of them bred under the moon.", Reward = 200, Stems = ["lavender", "pansy", "moon_aster"] },
        new() { Id = "harvest_home", Name = "Harvest Home", Hint = "What still blooms while the pumpkins come in, with a spice among it.", Reward = 150, Stems = ["aster", "saffron", "pansy"] },
        new() { Id = "armful", Name = "A Great Armful", Hint = "Five, and no two alike.", Reward = 150, Kinds = 5 },
        new() { Id = "high_summer", Name = "High Summer", Hint = "Gold, red and purple off the summer beds.", Reward = 100, Stems = ["sunflower", "poppy", "lavender"] },
        new() { Id = "spring_morning", Name = "Spring Morning", Hint = "Two flowers of the first season and one red one sown beside them.", Reward = 100, Stems = ["tulip", "daffodil", "poppy"] },
        new() { Id = "one_good_thing", Name = "One Good Thing", Hint = "Fill a vessel to the brim and never change your mind.", Reward = 50, FilledWithOne = true },
        new() { Id = "mixed_posy", Name = "Mixed Posy", Hint = "Any three that differ.", Reward = 50, Kinds = 3 },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Looks { get; } = new Dictionary<string, int> { ["gnome"] = 4, ["flower_pot"] = 4, ["flower_bed"] = 4, ["scarecrow"] = 3, ["hay_bale"] = 3, ["pinwheel"] = 4, ["lamp_post"] = 3, ["bird_bath"] = 3, ["jack_o_lantern"] = 4, ["stone_lantern"] = 3, ["garden_arch"] = 4, ["pressed_frame"] = 4, ["red_rug"] = 4, ["silk_rug"] = 3, ["topiary"] = 4, ["potted_fern"] = 4, ["buoy"] = 3, ["gear_lamp"] = 3, ["clockwork_bird"] = 3, ["brass_orrery"] = 3, ["steam_fountain"] = 3, ["cloud_globe"] = 3, ["sundial"] = 3, ["ice_sculpture"] = 3, ["bamboo_screen"] = 3, ["lava_lamp"] = 3, ["grandfather_clock"] = 3, ["globe"] = 3, ["banner"] = 3, ["ships_wheel"] = 3, ["carved_screen"] = 3, ["bookshelf"] = 3, ["floor_lamp"] = 3, ["dining_table"] = 3, ["tapestry"] = 3, ["windsock"] = 3, ["balloon_bunch"] = 3, ["wooden_bucket"] = 3, ["garden_urn"] = 4, ["bath_tub"] = 4, ["telescope"] = 3, ["anchor"] = 4, ["brass_lamp"] = 4, ["pedestal"] = 4, ["slime_statue"] = 4, ["sea_glass_lamp"] = 4, ["ice_lantern"] = 4, ["jelly_lamp"] = 4, ["star_lamp"] = 4, ["harbor_lamp"] = 4, ["star_lantern"] = 4, ["prism_lamp"] = 4 };

    /// <inheritdoc />
    public IReadOnlyList<HeldLine> HeldLines { get; } =
    [
        new("bloom", "Those are lovely. Are they going in water? Say they are going in water."),
        new("bloom", "Somebody has been in the flower beds, and I approve."),
        new("bloom", "You smell like a whole meadow just now."),
        new("fish", "That one is still looking at me."),
        new("fish", "Fresh off the line? I can tell. The whole valley can tell."),
        new("fish", "Do not wave it about. Somebody's cat is watching."),
        new("bug", "Is that alive? It is looking very alive."),
        new("bug", "Count its legs for me. I never can while they move."),
        new("gem", "Oh, that catches the light. Where did you dig that up?"),
        new("gem", "Put that somewhere safe before a magpie has ideas."),
        new("food", "Something smells good, and it is in your hand."),
        new("food", "Is that for eating or for carrying around looking pleased?"),
        new("rod", "Off to the water? Bring back a story, even if you bring back no fish."),
        new("rod", "A rod over the shoulder. That is a good day spoken for."),
        new("hat", "That hat suits you. I did not expect to think so."),
        new("hat", "Now there is a hat with opinions."),
        new("painting", "Did you paint that? Hold it still, I am looking."),
        new("painting", "A picture under your arm. Somebody has been standing very still."),
    ];

    /// <inheritdoc />
    public IReadOnlyList<EnchantInfo> Enchants { get; private set; } =
    [
        new() { Id = "furrow", Name = "Rich Furrow", Tool = "hoe", Gem = "emerald", Count = 1, Gold = 600, Description = "Tilled soil sometimes comes up already fertilized." },
        new() { Id = "light_hoe", Name = "Light Hoe", Tool = "hoe", Gem = "topaz", Count = 2, Gold = 400, Description = "Hoeing costs no fullness." },
        new() { Id = "wellspring", Name = "Wellspring", Tool = "watering_can", Gem = "topaz", Count = 2, Gold = 500, Description = "Watering costs no fullness." },
        new() { Id = "heartwood", Name = "Heartwood", Tool = "axe", Gem = "ruby", Count = 1, Gold = 800, Description = "Felled trees give half as much wood again." },
        new() { Id = "light_axe", Name = "Light Axe", Tool = "axe", Gem = "amethyst", Count = 2, Gold = 500, Description = "Chopping costs no fullness." },
        new() { Id = "gleam", Name = "Gleam", Tool = "pickaxe", Gem = "ruby", Count = 2, Gold = 1200, Description = "Every rock and vein gives one more." },
        new() { Id = "light_pick", Name = "Light Pick", Tool = "pickaxe", Gem = "amethyst", Count = 2, Gold = 500, Description = "Mining costs no fullness." },
        new() { Id = "keen", Name = "Keen Edge", Tool = "weapon", Gem = "diamond", Count = 1, Gold = 1500, Description = "Blows and arrows hit a fifth harder." },
        new() { Id = "vigor", Name = "Vigor", Tool = "weapon", Gem = "ruby", Count = 2, Gold = 1000, Description = "Each foe you fell with your own hand gives back 5 health." },
        new() { Id = "lure", Name = "Siren Stone", Tool = "rod", Gem = "emerald", Count = 2, Gold = 800, Description = "Fish bite sooner." },
        new() { Id = "twin", Name = "Twin Hook", Tool = "rod", Gem = "diamond", Count = 1, Gold = 1500, Description = "Now and then two fish come up on one line." },
    ];

    /// <inheritdoc />
    public IReadOnlyList<KeepsakeInfo> Keepsakes { get; } =
    [
        new() { Villager = "rowan", Name = "carpenter's pencil", Thanks = "My pencil! I was ready to start measuring in charcoal. Nobody wants that." },
        new() { Villager = "marigold", Name = "seed pouch", Thanks = "The first seeds I ever saved are in there. Thank you, truly." },
        new() { Villager = "bram", Name = "little black notebook", Thanks = "You did not read it. Tell me you did not read it. ...Thank you." },
        new() { Villager = "sable", Name = "braided wristband", Thanks = "It was a gift from someone on that last caravan. I owe you." },
        new() { Villager = "finn", Name = "grandmother's lure", Thanks = "Gran's lure! The Moonfin would never forgive me." },
        new() { Villager = "elowen", Name = "pressed flower", Thanks = "My teacher pressed this. How gently you carried it." },
        new() { Villager = "juniper", Name = "recipe card", Thanks = "Oh, my mother's own writing! Sit down, you're getting fed." },
        new() { Villager = "cassius", Name = "reading spectacles", Thanks = "I have been reading with my nose touching the page. Marvelous." },
        new() { Villager = "hazel", Name = "lucky cowbell", Thanks = "Clank! There she is. The herd's been asking." },
        new() { Villager = "tamsin", Name = "lucky cog", Thanks = "The first thing I ever took apart! It never went back. You're brilliant." },
        new() { Villager = "wren", Name = "dog whistle", Thanks = "Three days of shouting. You've saved my voice." },
        new() { Villager = "orrin", Name = "first chisel", Thanks = "Forty years this has been in my hand. Mostly." },
        new() { Villager = "samira", Name = "brass compass", Thanks = "It has pointed me home across every dune. And now it has you to thank." },
        new() { Villager = "ione", Name = "folded star chart", Thanks = "A whole year of nights is on this. You have given them back." },
        new() { Villager = "lark", Name = "tortoiseshell plectrum", Thanks = "My plectrum! I have been strumming with a button. You have saved every ear in the valley." },
        new() { Villager = "odile", Name = "glass stirring rod", Thanks = "My rod! I have been stirring with a spoon, and the spoon is now a different color. Thank you." },
        new() { Villager = "teasel", Name = "silver thimble", Thanks = "My thimble! I have been pushing needles with a chess piece. A bishop, as it happens. Thank you." },
        new() { Villager = "halvard", Name = "brass lamp key", Thanks = "The lamp key! Thirty years it never left my pocket, and the one week it did... Thank you. Truly." },
        new() { Villager = "yarrow", Name = "wooden bath ladle", Thanks = "My ladle! Twenty years of steam have polished it and not one other ladle will do. You have no idea how my shoulders have missed it. Thank you." },
        new() { Villager = "pell", Name = "brass postal whistle", Thanks = "My whistle! Every dog on the route knows it, and I was beginning to be bitten by strangers. Thank you." },
    ];

    /// <inheritdoc />
    public IReadOnlyList<ChoreInfo> Chores { get; } =
    [
        new() { Villager = "rowan", Kind = ChoreKind.Fetch, Deed = "stacked offcuts from the workshop", Finds = ["wood"], Count = 8 },
        new() { Villager = "marigold", Kind = ChoreKind.Water, Deed = "went round with the little can", Count = 10 },
        new() { Villager = "bram", Kind = ChoreKind.Fetch, Deed = "swept up behind the forge", Finds = ["coal"], Count = 3 },
        new() { Villager = "sable", Kind = ChoreKind.Fetch, Deed = "fletched arrows at the table", Finds = ["arrow"], Count = 8 },
        new() { Villager = "finn", Kind = ChoreKind.Fetch, Deed = "was up early with a hand line", Finds = ["carp", "perch", "sunfish"] },
        new() { Villager = "elowen", Kind = ChoreKind.Fetch, Deed = "picked what grows by the door", Finds = ["mint_herb", "wild_mushroom", "daffodil"], Count = 2 },
        new() { Villager = "juniper", Kind = ChoreKind.Fetch, Deed = "baked something, mostly alone", Finds = ["bread"] },
        new() { Villager = "cassius", Kind = ChoreKind.Fetch, Deed = "turned something up while \"researching\"", Finds = ["amethyst", "topaz", "ancient_coin"], Chance = 25 },
        new() { Villager = "hazel", Kind = ChoreKind.Tend, Deed = "said good morning to every animal by name" },
        new() { Villager = "tamsin", Kind = ChoreKind.Fetch, Deed = "took something apart and saved the good bit", Finds = ["copper_bar"], Chance = 50 },
        new() { Villager = "wren", Kind = ChoreKind.Tend, Deed = "did the morning round of the animals" },
        new() { Villager = "orrin", Kind = ChoreKind.Fetch, Deed = "sorted good stones from the rubble", Finds = ["stone"], Count = 10 },
        new() { Villager = "samira", Kind = ChoreKind.Fetch, Deed = "traded buttons at a very good rate", Money = 60 },
        new() { Villager = "ione", Kind = ChoreKind.Fetch, Deed = "found something that fell in the night", Finds = ["star_shard"], Chance = 15 },
        new() { Villager = "lark", Kind = ChoreKind.Tend, Deed = "sang the animals their own morning song" },
        new() { Villager = "odile", Kind = ChoreKind.Fetch, Deed = "scraped something useful off the bottom of the flasks", Finds = ["slime_gel", "bat_wing"], Count = 2 },
        new() { Villager = "teasel", Kind = ChoreKind.Fetch, Deed = "hemmed a handkerchief and counted every stitch aloud", Finds = ["linen_bolt"], Count = 2 },
        new() { Villager = "halvard", Kind = ChoreKind.Fetch, Deed = "combed the tideline at first light", Finds = ["sea_salt", "limpet", "samphire"], Count = 2 },
        new() { Villager = "yarrow", Kind = ChoreKind.Fetch, Deed = "skimmed the pools and swept the stones dry", Finds = ["mineral_salts", "yuzu", "steam_fern"], Count = 2 },
        new() { Villager = "pell", Kind = ChoreKind.Fetch, Deed = "walked the post round before breakfast and came back with what the road had dropped", Finds = ["shell", "sea_glass"], Count = 1 },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, int> Fuels { get; } = new Dictionary<string, int> { ["lamp_oil"] = 1, ["coal"] = 2, ["sap"] = 10 };

    /// <inheritdoc />
    public IReadOnlyList<RegionInfo> Regions { get; } =
    [
        new() { Map = "overworld", Area = "settlement", X = 140, Y = 174, Width = 64, Height = 48, Left = 32, Top = 24, Right = 32, Bottom = 24 },
        new() { Map = "overworld", Area = "forest", X = 26, Y = 178, Width = 48, Height = 40, Left = 24, Top = 20, Right = 24, Bottom = 20 },
        new() { Map = "overworld", Area = "ruins", X = 266, Y = 182, Width = 40, Height = 32, Left = 20, Top = 16, Right = 20, Bottom = 16 },
        new() { Map = "overworld", Area = "river", X = 148, Y = 272, Width = 48, Height = 32, Left = 24, Top = 16, Right = 24, Bottom = 16 },
        new() { Map = "overworld", Area = "coast", X = 360, Y = 267, Width = 48, Height = 32, Left = 24, Top = 16, Right = 24, Bottom = 16 },
        new() { Map = "overworld", Area = "highlands", X = 29, Y = 97, Width = 44, Height = 34, Left = 22, Top = 17, Right = 22, Bottom = 17 },
        new() { Map = "overworld", Area = "frostpeak", X = 29, Y = 19, Width = 44, Height = 34, Left = 22, Top = 17, Right = 22, Bottom = 17 },
        new() { Map = "overworld", Area = "hollow", X = 126, Y = 91, Width = 42, Height = 32, Left = 21, Top = 16, Right = 21, Bottom = 16 },
        new() { Map = "overworld", Area = "marsh", X = 39, Y = 265, Width = 44, Height = 34, Left = 22, Top = 17, Right = 22, Bottom = 17 },
        new() { Map = "overworld", Area = "dunes", X = 345, Y = 342, Width = 44, Height = 34, Left = 22, Top = 17, Right = 22, Bottom = 17 },
        new() { Map = "overworld", Area = "headland", X = 360, Y = 187, Width = 48, Height = 36, Left = 24, Top = 18, Right = 24, Bottom = 18 },
        new() { Map = "isles", Area = "isle", X = 25, Y = 20, Width = 46, Height = 36, Left = 23, Top = 18, Right = 23, Bottom = 18 },
        new() { Map = "isles", Area = "volcano", X = 126, Y = 22, Width = 44, Height = 34, Left = 22, Top = 17, Right = 22, Bottom = 17 },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, BiomeInfo> Biomes { get; } = new Dictionary<string, BiomeInfo>
    {
        ["settlement"] = new() { Name = "Oak woodland", Tree = "tree_oak" },
        ["river"] = new() { Name = "Oak woodland", Tree = "tree_oak" },
        ["forest"] = new() { Name = "Pinewood", Tree = "tree_pine" },
        ["ruins"] = new() { Name = "Pinewood", Tree = "tree_pine" },
        ["highlands"] = new() { Name = "Fir uplands", Tree = "tree_fir" },
        ["frostpeak"] = new() { Name = "Snowfield", Tree = "tree_snow", Underwood = ["rock"] },
        ["marsh"] = new() { Name = "Willow fen", Tree = "tree_willow", Underwood = ["reeds", "reeds", "stump"] },
        ["coast"] = new() { Name = "Palm shore", Tree = "tree_palm", Underwood = ["rock"] },
        ["isle"] = new() { Name = "Palm shore", Tree = "tree_palm" },
        ["dunes"] = new() { Name = "Desert", Tree = "tree_palm", Wall = "cactus" },
    };

    /// <inheritdoc />
    public IReadOnlyList<WeatherLine> WeatherLines { get; } =
    [
        new(Weather.Rain, "Wet one today. Good for the fields, at least."),
        new(Weather.Rain, "Mind the puddles. They are deeper than they look."),
        new(Weather.Rain, "Nothing smells like the valley after rain."),
        new(Weather.Storm, "That thunder rattled my teacups. Stay near a roof."),
        new(Weather.Storm, "A proper storm. Best watched from indoors, I think."),
        new(Weather.Snow, "Snow! The whole valley sounds hushed."),
        new(Weather.Snow, "Cold enough to see my breath. Keep your hands warm."),
    ];

    /// <inheritdoc />
    public IReadOnlyList<string> LanternLines { get; } =
    [
        "Mind the wax. Make a wish, then let go.",
        "Mine drifts like it has somewhere to be.",
        "Look how they gather, all in a row.",
        "One for everyone who is not here tonight.",
        "I wished for a quiet harvest. Do not tell the harvest.",
        "The river has never looked so crowded, or so kind.",
        "Hold it by the corners. Now let the water take it.",
        "Every lantern a wish. Every wish a little lie, but a good one.",
        "I have not floated one of these since I was small.",
        "Is it mine? That one, with the crooked fold? It is mine.",
        "Hush. The first rockets are only warming up.",
        "Watch the sky. Someone is bound to light one.",
    ];

    /// <inheritdoc />
    public IReadOnlyList<string> Junk { get; } = ["old_boot", "tin_can", "driftwood"];

    /// <inheritdoc />
    public IReadOnlyList<string> RainbowFinds { get; } = ["topaz", "amethyst", "emerald", "ruby", "bouquet"];

    /// <inheritdoc />
    public IReadOnlyDictionary<Season, IReadOnlyList<string>> RingFavors { get; } = new Dictionary<Season, IReadOnlyList<string>>
    {
        [Season.Spring] = ["wild_mushroom", "nettle", "daffodil", "four_leaf_clover"],
        [Season.Summer] = ["wild_mushroom", "elderflower", "blackberry", "four_leaf_clover"],
        [Season.Fall] = ["wild_mushroom", "hazelnut", "rosehip", "four_leaf_clover"],
    };

    /// <inheritdoc />
    public IReadOnlyList<Present> ShipGifts { get; } = [new("ship_biscuit", 3), new("bait", 15), new("lamp_oil", 2)];

    /// <inheritdoc />
    public IReadOnlyList<KindnessInfo> Kindnesses { get; } =
    [
        new() { Villager = "rowan", Title = "Spare lumber", Words = "Offcuts, I call them. Do not look too closely at the size of them.", Kind = KindnessKind.Gift, Item = "wood", Count = 40 },
        new() { Villager = "marigold", Title = "Water my beds", Words = "Every bed has had a drink. Go and put your feet up.", Kind = KindnessKind.Water },
        new() { Villager = "bram", Title = "Bars off the anvil", Words = "Had the forge hot anyway. Take them before they find another use.", Kind = KindnessKind.Gift, Item = "iron_bar", Count = 3 },
        new() { Villager = "sable", Title = "A warden's drill", Words = "Feet apart, weight low. There. You will hit harder for the rest of the day.", Kind = KindnessKind.Drill },
        new() { Villager = "finn", Title = "A tin of bait", Words = "Dug at dawn. They are still very surprised about it.", Kind = KindnessKind.Gift, Item = "bait", Count = 25 },
        new() { Villager = "elowen", Title = "A restoring brew", Words = "Drink all of it, even the part that moves. Better?", Kind = KindnessKind.Heal },
        new() { Villager = "juniper", Title = "A packed lunch", Words = "Nobody leaves my kitchen on an empty stomach. Nobody.", Kind = KindnessKind.Gift, Item = "pizza", Count = 2 },
        new() { Villager = "cassius", Title = "Curious stones", Words = "I was going to catalog these. I was going to for a year.", Kind = KindnessKind.Gift, Item = "geode", Count = 3 },
        new() { Villager = "hazel", Title = "A cart of hay", Words = "Backed it right up to the door for you. The herd says thank you.", Kind = KindnessKind.Hay, Count = 20 },
        new() { Villager = "tamsin", Title = "A tune-up", Words = "A drop of oil here, a good thump there. They will all finish a day sooner.", Kind = KindnessKind.Hurry },
        new() { Villager = "wren", Title = "Brush the herd", Words = "Every last one brushed and scratched behind the ears. Even the shy one.", Kind = KindnessKind.Groom },
        new() { Villager = "orrin", Title = "Quarry leavings", Words = "Good stone, badly shaped. You will not mind.", Kind = KindnessKind.Gift, Item = "stone", Count = 60 },
        new() { Villager = "samira", Title = "A trader's welcome", Words = "Where I come from, a friend never leaves without coffee.", Kind = KindnessKind.Gift, Item = "coffee_cup", Count = 3 },
        new() { Villager = "ione", Title = "A piece of sky", Words = "I picked these up on a night you slept through. Do not tell me you were busy.", Kind = KindnessKind.Gift, Item = "star_shard", Count = 2 },
        new() { Villager = "lark", Title = "An encore", Words = "Again! A good song is not worn out by one playing. Take them all from the top.", Kind = KindnessKind.Encore },
        new() { Villager = "odile", Title = "Bottles for the road", Words = "A fresh batch. I have tried it on myself, so you needn't wonder about the color.", Kind = KindnessKind.Gift, Item = "wellspring_cordial", Count = 2 },
        new() { Villager = "teasel", Title = "Offcuts from the bench", Words = "Do not tell the linen I called them offcuts. It is very sensitive and I need it on my side.", Kind = KindnessKind.Gift, Item = "linen_bolt", Count = 6 },
        new() { Villager = "halvard", Title = "A lamp trimmed for you", Words = "I have set the wick and the oil for you. It will burn tonight whether you are there to see it or not. Mind the dark on the way home.", Kind = KindnessKind.Beacon },
        new() { Villager = "yarrow", Title = "A bath drawn for you", Words = "Do not argue. I have run the water and warmed the towel, so you may as well be glowing. Sit a minute, then go back out there.", Kind = KindnessKind.Towel },
        new() { Villager = "pell", Title = "A quick run", Words = "Left your errands on the doorstep and ran the rest myself. The day is a little longer now, isn't it?", Kind = KindnessKind.Hurry },
    ];

    /// <inheritdoc />
    public IReadOnlyList<RouteInfo> Routes { get; } =
    [
        new() { Id = "river_barges", Name = "the river barges", Destination = "the mill towns", Text = "Smoked fish and syrup, down to the mill towns.", Days = 2, Needs = new Dictionary<string, int> { ["smoked_carp"] = 5, ["maple_syrup"] = 3 }, Pay = 1000, Finds = ["brass_lamp", "ancient_coin", "coffee_cup"] },
        new() { Id = "market_round", Name = "the market round", Destination = "the village stalls", Text = "A cartload of potatoes for the village stalls.", Days = 2, Needs = new Dictionary<string, int> { ["potato"] = 20 }, Pay = 2600, Finds = ["silk_rug", "bone_meal", "vigor_tonic"] },
        new() { Id = "salt_road", Name = "the salt road", Destination = "the salt traders", Text = "Honey and cheese keep well, and the salt traders miss both.", Days = 3, Needs = new Dictionary<string, int> { ["honey"] = 4, ["cheese"] = 3 }, Pay = 1700, Finds = ["silk_rug", "desert_rose", "carved_screen"] },
        new() { Id = "far_cities", Name = "the far cities", Destination = "the far cities", Text = "Fine goods for people who pay for fine goods.", Days = 5, Needs = new Dictionary<string, int> { ["cloth"] = 3, ["truffle_oil"] = 1, ["wine_grape"] = 3 }, Pay = 4800, Finds = ["carved_screen", "diamond", "brass_lamp"] },
    ];

    /// <inheritdoc />
    public IReadOnlyList<StyleInfo> Floors { get; } =
    [
        new() { Id = "wood_floor", Name = "Oak boards" },
        new() { Id = "floor_walnut", Name = "Walnut boards" },
        new() { Id = "floor_birch", Name = "Birch parquet" },
        new() { Id = "floor_check", Name = "Checkered tiles" },
        new() { Id = "floor_terracotta", Name = "Terracotta tiles" },
        new() { Id = "floor_slate", Name = "Slate flagstones" },
        new() { Id = "floor_marble", Name = "Marble squares" },
        new() { Id = "floor_delft", Name = "Blue delft tiles" },
        new() { Id = "floor_sandstone", Name = "Sandstone squares" },
        new() { Id = "floor_jade", Name = "Jade tiles" },
        new() { Id = "floor_cedar", Name = "Cedar boards" },
        new() { Id = "floor_ebony", Name = "Ebony boards" },
        new() { Id = "floor_bamboo", Name = "Bamboo strips" },
        new() { Id = "floor_herringbone", Name = "Herringbone" },
        new() { Id = "floor_cobble", Name = "Cobblestones" },
        new() { Id = "floor_redcheck", Name = "Red checkered tiles" },
        new() { Id = "floor_greencheck", Name = "Green checkered tiles" },
        new() { Id = "floor_mosaic", Name = "Blue mosaic" },
        new() { Id = "floor_basalt", Name = "Basalt squares" },
        new() { Id = "floor_rosewood", Name = "Rosewood boards" },
        new() { Id = "floor_mossy", Name = "Mossy flagstones" },
        new() { Id = "floor_sunburst", Name = "Gold sunburst tiles" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<StyleInfo> Walls { get; } =
    [
        new() { Id = "wall", Name = "Timber boards" },
        new() { Id = "wall_plaster", Name = "Whitewashed plaster" },
        new() { Id = "wall_stripes", Name = "Blue stripes" },
        new() { Id = "wall_roses", Name = "Rose paper" },
        new() { Id = "wall_panels", Name = "Green paneling" },
        new() { Id = "wall_brick", Name = "Red brick" },
        new() { Id = "wall_sage", Name = "Sage stripes" },
        new() { Id = "wall_lattice", Name = "Cream lattice" },
        new() { Id = "wall_scallop", Name = "Teal scales" },
        new() { Id = "wall_buttercup", Name = "Buttercup stripes" },
        new() { Id = "wall_navy", Name = "Navy stripes" },
        new() { Id = "wall_pink", Name = "Pink stripes" },
        new() { Id = "wall_mint", Name = "Mint stripes" },
        new() { Id = "wall_harlequin", Name = "Harlequin diamonds" },
        new() { Id = "wall_dots", Name = "Polka dots" },
        new() { Id = "wall_wainscot", Name = "Oak wainscot" },
        new() { Id = "wall_stone", Name = "Cut stone" },
        new() { Id = "wall_bamboo", Name = "Bamboo slats" },
        new() { Id = "wall_damask", Name = "Plum damask" },
        new() { Id = "wall_starry", Name = "Starry night" },
        new() { Id = "wall_chevron", Name = "Chevrons" },
        new() { Id = "wall_whitebrick", Name = "Whitewashed brick" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<StyleInfo> Paints { get; } =
    [
        new() { Id = "paint_0", Name = "Russet, as built" },
        new() { Id = "paint_1", Name = "Harbor blue" },
        new() { Id = "paint_2", Name = "Moss green" },
        new() { Id = "paint_3", Name = "Plum" },
        new() { Id = "paint_4", Name = "Sunflower gold" },
        new() { Id = "paint_5", Name = "Rose" },
        new() { Id = "paint_6", Name = "Lagoon teal" },
        new() { Id = "paint_7", Name = "Charcoal" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<ViewInfo> Views { get; } =
    [
        new() { Id = "settlement", Name = "The Farm", Short = "Farm", Hint = "Set an easel up at home, out among the fields.", Admirers = ["marigold", "hazel", "pell", "linden", "garrick"] },
        new() { Id = "forest", Name = "The Deep Woods", Short = "Woodland", Hint = "Somewhere the trees close in to the west.", Admirers = ["elowen", "rowan", "thessaly"] },
        new() { Id = "river", Name = "The River Bend", Short = "River", Hint = "Follow the water south of the farm.", Admirers = ["finn", "lark", "dace", "calla"] },
        new() { Id = "ruins", Name = "The Old Stones", Short = "Ruins", Hint = "Where somebody built long ago.", Admirers = ["cassius", "rue", "pilar"] },
        new() { Id = "coast", Name = "The Shore", Short = "Shore", Hint = "Past the end of the river, where the sand starts.", Admirers = ["finn", "halvard", "mags", "tobias", "nerys"] },
        new() { Id = "highlands", Name = "The High Meadows", Short = "Highland", Hint = "Up where the grass is thin and the air is too.", Admirers = ["orrin", "bram", "ansel", "osric"] },
        new() { Id = "marsh", Name = "The Marsh", Short = "Marsh", Hint = "Where the ground will not make up its mind.", Admirers = ["odile", "brindle", "fenna", "mercy"] },
        new() { Id = "dunes", Name = "The Dunes", Short = "Dune", Hint = "Far off, where it never snows.", Admirers = ["samira"] },
        new() { Id = "isle", Name = "Gull Isle", Short = "Gull Isle", Hint = "Across the water from the shore.", Admirers = ["tamsin", "ottoline"] },
        new() { Id = "frostpeak", Name = "Frostpeak", Short = "Frostpeak", Hint = "Above the high meadows, where winter stays.", Admirers = ["sable", "ione", "brisa", "ivar", "hilde"] },
        new() { Id = "headland", Name = "Gannet Head", Short = "Headland", Hint = "Where a lamp looks out to sea.", Admirers = ["halvard", "ione", "isolde"] },
        new() { Id = "hollow", Name = "The Steaming Hollow", Short = "Hollow", Hint = "Where the ground breathes warm.", Admirers = ["yarrow", "soot", "varga", "pyra"] },
        new() { Id = "home", Name = "By the Hearth", Short = "Hearth", Hint = "Some views are under your own roof.", Indoors = true, Admirers = ["juniper", "wren", "wynn"] },
        new() { Id = "greenhouse", Name = "Under Glass", Short = "Glasshouse", Hint = "Where things grow whatever the weather.", Indoors = true, Admirers = ["teasel", "marigold"] },
    ];

    /// <inheritdoc />
    public IReadOnlyDictionary<string, PaintingInfo> Paintings { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, CropInfo> Crops { get; }

    /// <inheritdoc />
    public IReadOnlyList<RecipeInfo> Recipes { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<VillagerInfo> Villagers { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<FishInfo> Fish { get; private set; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, EnemyInfo> Enemies { get; }

    /// <inheritdoc />
    public IReadOnlyList<ProjectInfo> Projects { get; }

    /// <inheritdoc />
    public IReadOnlyList<RecruitInfo> Recruits { get; }

    /// <inheritdoc />
    public IReadOnlyList<MissionInfo> Missions { get; }

    /// <inheritdoc />
    public IReadOnlyList<UpgradeInfo> Upgrades { get; }

    /// <inheritdoc />
    public IReadOnlyList<TaskInfo> Tasks { get; private set; }


    /// <inheritdoc />
    public IReadOnlyList<ObstacleInfo> Obstacles { get; }

    /// <inheritdoc />
    public IReadOnlyList<WorkInfo> Works { get; }

    /// <inheritdoc />
    public IReadOnlyList<StudyInfo> Studies { get; }

    /// <inheritdoc />
    public IReadOnlyList<VehicleInfo> Vehicles { get; }

    /// <inheritdoc />
    public IReadOnlyList<PaintInfo> Coats { get; } =
    [
        new() { Name = "Bay" },
        new() { Id = "black", Name = "Black" },
        new() { Id = "dapple", Name = "Dapple gray" },
        new() { Id = "palomino", Name = "Palomino" },
        new() { Id = "piebald", Name = "Piebald" },
        new() { Id = "chestnut", Name = "Chestnut" },
        new() { Id = "white", Name = "White" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<PaintInfo> Liveries { get; } =
    [
        new() { Name = "Works finish" },
        new() { Id = "red", Name = "Red", Dye = "red" },
        new() { Id = "blue", Name = "Blue", Dye = "blue" },
        new() { Id = "purple", Name = "Purple", Dye = "purple" },
        new() { Id = "yellow", Name = "Yellow", Dye = "yellow" },
        new() { Id = "green", Name = "Green", Dye = "green" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<VoyageInfo> Voyages { get; }

    /// <inheritdoc />
    public IReadOnlyList<MineTier> MineTiers { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, AnimalInfo> Animals { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<MachineRecipe> Machines { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, FruitInfo> Fruits { get; private set; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> Roasts { get; }

    /// <inheritdoc />
    public IReadOnlyList<string> Collectibles { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<string> Curios { get; } = ["aurel_coin", "glass_eye", "tuning_fork", "windup_dancer", "star_plate"];

    /// <inheritdoc />
    public IReadOnlyList<AchievementInfo> Achievements { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<CritterInfo> Critters { get; }

    /// <inheritdoc />
    public IReadOnlyList<DaydreamInfo> Daydreams { get; } =
    [
        new() { Id = "rabbit", Name = "Rabbit", Line = "That cloud is a rabbit, mid hop." },
        new() { Id = "teapot", Name = "Teapot", Line = "A teapot sails by, pouring out nothing at all." },
        new() { Id = "whale", Name = "Whale", Line = "A great white whale is swimming over the valley." },
        new() { Id = "parsnip", Name = "Parsnip", Line = "Is that a parsnip? It is definitely a parsnip." },
        new() { Id = "cat", Name = "Cat", Line = "A cloud cat curls its tail and takes its time." },
        new() { Id = "ship", Name = "Ship", Line = "A ship with full sails is making for the mountains." },
        new() { Id = "heart", Name = "Heart", Line = "Two puffs have leaned together into a heart." },
        new() { Id = "fish", Name = "Fish", Line = "The one that got away is up there, looking smug." },
        new() { Id = "mushroom", Name = "Mushroom", Line = "A fat little mushroom has sprouted in the blue." },
        new() { Id = "duck", Name = "Duck", Line = "A duck paddles past without so much as a quack." },
        new() { Id = "snail", Name = "Snail", Line = "A snail of a cloud, in no hurry to be anywhere." },
        new() { Id = "acorn", Name = "Acorn", Line = "An acorn hangs up there with its cap on." },
        new() { Id = "boot", Name = "Boot", Line = "Somebody has lost a boot, and it is drifting east." },
        new() { Id = "dragon", Name = "Dragon", Line = "A small and friendly dragon is puffing smaller clouds." },
        new() { Id = "watering_can", Name = "The Watering Can", Season = Season.Spring, Line = "There is the Watering Can, tipped over the spring fields." },
        new() { Id = "great_hen", Name = "The Great Hen", Season = Season.Spring, Line = "The Great Hen is settling down for the night." },
        new() { Id = "little_boat", Name = "The Little Boat", Season = Season.Summer, Line = "The Little Boat rides high on a warm evening." },
        new() { Id = "anglers_hook", Name = "The Angler's Hook", Season = Season.Summer, Line = "The Angler's Hook hangs low, waiting for a bite." },
        new() { Id = "lantern", Name = "The Lantern", Season = Season.Fall, Line = "The Lantern is lit again, as it is every fall." },
        new() { Id = "sleeping_fox", Name = "The Sleeping Fox", Season = Season.Fall, Line = "The Sleeping Fox lies curled above the orchard." },
        new() { Id = "long_bow", Name = "The Long Bow", Season = Season.Winter, Line = "The Long Bow stands sharp in the cold air." },
        new() { Id = "winter_crown", Name = "The Winter Crown", Season = Season.Winter, Line = "The Winter Crown glitters right overhead." },
        new() { Id = "sprout", Name = "The Sprout", Season = Season.Spring, Line = "The Sprout has put up two leaves in the eastern sky." },
        new() { Id = "firefly", Name = "The Firefly", Season = Season.Summer, Line = "The Firefly blinks among the summer stars." },
        new() { Id = "hedgehog", Name = "The Hedgehog", Season = Season.Fall, Line = "The Hedgehog is bristling over the western hills." },
        new() { Id = "snow_hare", Name = "The Snow Hare", Season = Season.Winter, Line = "The Snow Hare is leaping clean over the frost." },
    ];

    /// <inheritdoc />
    public IReadOnlyList<TideInfo> Tidelings { get; } =
    [
        new() { Id = "periwinkle", Name = "Periwinkle", Sight = "A periwinkle inches up the side of the pool, in no hurry at all.", Weight = 10 },
        new() { Id = "anemone", Name = "Beadlet Anemone", Sight = "A red anemone spreads its arms and waits for dinner.", Weight = 9 },
        new() { Id = "hermit", Name = "Hermit Crab", Sight = "A hermit crab peeps out of a shell that looks a size too small. It could do with a better one.", Weight = 10 },
        new() { Id = "cushion", Name = "Cushion Star", Sight = "A plump little star clings to a stone and pretends to be one.", Weight = 8 },
        new() { Id = "velvet", Name = "Velvet Crab", Sight = "A small crab raises both claws at you, ready to take on all comers.", Seasons = [Season.Spring, Season.Summer, Season.Fall], Weight = 8 },
        new() { Id = "prawn", Name = "Glass Prawn", Sight = "A prawn you can see right through flicks backwards under a ledge.", Seasons = [Season.Spring, Season.Summer], Weight = 6 },
        new() { Id = "seaslug", Name = "Sea Slug", Sight = "A frilled slug in the brightest colors you have ever seen glides over the weed.", Seasons = [Season.Spring, Season.Summer], Weight = 4 },
        new() { Id = "brittle", Name = "Brittle Star", Sight = "Five thin arms feel their way out from under a pebble.", Seasons = [Season.Fall, Season.Winter], Weight = 6 },
        new() { Id = "seahorse", Name = "Seahorse", Sight = "A seahorse holds on to a frond by its tail and looks at you sideways.", Seasons = [Season.Summer, Season.Fall], Weight = 2 },
        new() { Id = "octopus", Name = "Little Octopus", Sight = "A little octopus turns the color of the rock, thinks better of it and waves.", Seasons = [Season.Fall, Season.Winter], Weight = 2 },
    ];

    /// <inheritdoc />
    public IReadOnlyList<BirdInfo> Birds { get; } =
    [
        new() { Id = "sparrow", Name = "Sparrow", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["settlement", "forest", "river", "highlands", "marsh", "coast"], Diet = ["birdseed", "wheat", "oats", "corn"], Hint = "Any seed will do for the commonest of them.", Phases = [DayPhase.Morning, DayPhase.Afternoon, DayPhase.Evening], Weight = 30 },
        new() { Id = "robin", Name = "Robin", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["settlement", "forest", "river"], Diet = ["birdseed", "blackberry", "blueberry"], Hint = "It likes a splash with its berries.", Bath = true, Weight = 20 },
        new() { Id = "chickadee", Name = "Chickadee", Seasons = [Season.Winter, Season.Spring], Maps = ["settlement", "forest", "highlands"], Diet = ["birdseed", "sunflower", "pine_nut"], Hint = "A small cheerful bird of the cold months.", Weight = 20 },
        new() { Id = "goldfinch", Name = "Goldfinch", Seasons = [Season.Summer, Season.Fall], Maps = ["settlement", "forest", "highlands"], Diet = ["sunflower", "birdseed"], Hint = "Yellow as the flower it comes for.", Weight = 15 },
        new() { Id = "cardinal", Name = "Cardinal", Seasons = [Season.Fall, Season.Winter], Maps = ["settlement", "forest"], Diet = ["sunflower", "corn"], Hint = "A bright red flash against the snow.", Weight = 12 },
        new() { Id = "blue_jay", Name = "Blue Jay", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["settlement", "forest", "highlands"], Diet = ["corn", "wheat", "hazelnut"], Hint = "Loud, and fond of the bigger grains and nuts.", Weight = 10 },
        new() { Id = "bluebird", Name = "Bluebird", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "forest", "highlands"], Diet = ["blueberry", "birdseed"], Hint = "Shy, and only where there is water to bathe in.", Bath = true, Weight = 8 },
        new() { Id = "hummingbird", Name = "Hummingbird", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "forest", "river"], Diet = ["honey"], Hint = "Something sweet, by daylight.", Weight = 6 },
        new() { Id = "oriole", Name = "Oriole", Seasons = [Season.Summer], Maps = ["settlement", "forest"], Diet = ["blueberry", "melon", "grape"], Hint = "A summer visitor with a taste for soft fruit.", Weight = 6 },
        new() { Id = "waxwing", Name = "Waxwing", Seasons = [Season.Fall, Season.Winter], Maps = ["settlement", "forest", "highlands"], Diet = ["cranberry", "blueberry", "holly"], Hint = "Comes for berries once the cold sets in.", Weight = 6 },
        new() { Id = "woodpecker", Name = "Woodpecker", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["forest", "river", "ruins"], Diet = ["birdseed", "hazelnut", "sap"], Hint = "Only where the trees stand thick.", Weight = 10 },
        new() { Id = "snow_bunting", Name = "Snow Bunting", Seasons = [Season.Winter], Maps = ["highlands", "frostpeak"], Diet = ["birdseed", "pine_nut", "oats"], Hint = "White on white, high where the snow lies.", Weight = 15 },
        new() { Id = "gull", Name = "Gull", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["coast", "isle"], Diet = ["shell", "seaweed", "birdseed"], Hint = "It keeps to the shore and eats what the tide leaves.", Weight = 20 },
        new() { Id = "parrot", Name = "Parrot", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["isle"], Diet = ["banana", "pineapple"], Hint = "A loud one, from somewhere warm and far.", Weight = 20 },
        new() { Id = "roadrunner", Name = "Roadrunner", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["dunes"], Diet = ["cactus_fruit", "birdseed"], Hint = "It never lands for long, out in the sand.", Weight = 15 },
        new() { Id = "owl", Name = "Barn Owl", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["settlement", "forest"], Diet = ["egg"], Hint = "Only in the evening, and for something from the henhouse.", Phases = [DayPhase.Evening], Weight = 4 },
        new() { Id = "crow", Name = "Crow", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["settlement", "highlands", "ruins"], Diet = ["corn", "potato", "oats"], Hint = "Black and clever, and after whatever the field grows.", Weight = 14 },
        new() { Id = "magpie", Name = "Magpie", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["settlement", "forest", "river"], Diet = ["hazelnut", "apple", "wheat"], Hint = "It cannot leave a shiny thing alone, but it has to eat too.", Weight = 6, Trinkets = ["copper_bar", "topaz", "amethyst", "ancient_coin"] },
        new() { Id = "kingfisher", Name = "Kingfisher", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["river", "marsh", "settlement"], Diet = ["sunfish", "perch", "bluegill"], Hint = "A blue dart near the water, with a taste for little fish.", Weight = 6 },
        new() { Id = "sky_swift", Name = "Sky Swift", Seasons = [Season.Spring, Season.Summer, Season.Fall, Season.Winter], Maps = ["skyholm"], Diet = ["skyberry", "birdseed"], Hint = "It never lands lower than the clouds.", Weight = 14 },
        new() { Id = "nuthatch", Name = "Nuthatch", Seasons = [Season.Fall, Season.Winter, Season.Spring], Maps = ["settlement", "forest", "highlands"], Diet = ["hazelnut", "pine_nut", "birdseed"], Hint = "It comes down the trunk head first, after nuts in the colder months.", Weight = 12 },
        new() { Id = "swallow", Name = "Swallow", Seasons = [Season.Spring, Season.Summer], Maps = ["settlement", "river", "coast"], Diet = ["bait"], Hint = "Quick on the wing, and after anything that wriggles.", Weight = 10 },
        new() { Id = "heron", Name = "Heron", Seasons = [Season.Spring, Season.Summer, Season.Fall], Maps = ["river", "marsh"], Diet = ["carp", "catfish", "crayfish"], Hint = "Tall and patient at the water's edge, waiting for a big fish.", Weight = 8 },
        new() { Id = "hoopoe", Name = "Hoopoe", Seasons = [Season.Summer], Maps = ["dunes", "ruins", "isle"], Diet = ["bait"], Hint = "A summer bird of warm stony places, with a crown it can raise.", Weight = 8 },
        new() { Id = "puffin", Name = "Puffin", Seasons = [Season.Spring, Season.Summer], Maps = ["coast", "isle"], Diet = ["sardine", "mackerel"], Hint = "A round sea bird that wants its fish from the sea.", Weight = 10 },
    ];

    /// <inheritdoc />
    public IReadOnlyList<OfferingInfo> Offerings { get; }

    /// <inheritdoc />
    public IReadOnlyList<PerkInfo> Perks { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<ErrandInfo> Errands { get; }

    /// <inheritdoc />
    public IReadOnlyList<ChatInfo> Chats { get; } =
    [
        new() { Villager = "rowan", Opening = "Sit down a moment. I measured this place twice and it still surprises me.", Closing = "Mind the sawdust on your way out. It follows people." },
        new() { Villager = "marigold", Opening = "Oh, good, a visitor! The soil is in a mood today, but it likes you.", Closing = "Come back when the beds need watching. I could use the company." },
        new() { Villager = "pell", Opening = "Hold still, I have been running since dawn. There. Now, where was I?", Closing = "Letters wait for no one. Off I go!" },
        new() { Villager = "bram", Opening = "Hmph. The forge is warm, at least. Stand clear of the sparks.", Closing = "That will do. Do not tell anyone I smiled." },
        new() { Villager = "sable", Opening = "The forest is quiet tonight. Too quiet, which is the best kind.", Closing = "Stay near the lamps, all of you. I will be about." },
        new() { Villager = "finn", Opening = "The river was generous today. I always say thank you, you know. Out loud.", Closing = "The fish will not wait, and neither should you." },
        new() { Villager = "elowen", Opening = "Smell that? Nettle and rain. The garden is very pleased with itself.", Closing = "Drink something warm tonight. Doctor's orders." },
        new() { Villager = "hazel", Opening = "The cows have opinions about the weather. I have started taking notes.", Closing = "Mind the goat on your way out. It watches." },
        new() { Villager = "juniper", Opening = "Come in, come in. Is that a hungry face? I know a hungry face.", Closing = "There is always a bowl at my table. Always." },
        new() { Villager = "cassius", Opening = "Fascinating. Simply fascinating. Where were we? Ah, yes: you.", Closing = "Do write it all down. I shall want to cite you." },
        new() { Villager = "tamsin", Opening = "Hold this. No, the other end. Good. Do not let go.", Closing = "If it ticks, do not worry. If it stops, do." },
        new() { Villager = "wren", Opening = "The little ones were all asking after you. Mostly the one with one ear.", Closing = "Bring treats next time. For them, I mean. Mostly." },
        new() { Villager = "orrin", Opening = "A good wall is patient. So am I, up to a point.", Closing = "Well, that is that. Solid as stone." },
        new() { Villager = "samira", Opening = "Sit, sit. Coffee? It is not a question, it is a custom.", Closing = "A friend never leaves empty-handed. Take a handful of something." },
        new() { Villager = "ione", Opening = "The sky is clear tonight. I have been counting, and I think there are more.", Closing = "Look up sometime. It is free." },
        new() { Villager = "lark", Opening = "I wrote a verse about this very moment. It rhymes, mostly.", Closing = "Hum it on your way home. Then it is yours too." },
        new() { Villager = "odile", Opening = "Do not touch that. Or that. That one is fine, actually. Probably.", Closing = "If anything glows, do mention it." },
        new() { Villager = "teasel", Opening = "Seven stitches an inch, and not one less. That is how you know it is honest work.", Closing = "Straighten that collar. There. Now you are a person." },
        new() { Villager = "halvard", Opening = "The lamp is lit. It is always lit. That is rather the point.", Closing = "Mind the dark on the way home. And the stairs." },
        new() { Villager = "yarrow", Opening = "Ahh. Do you hear that? That is the sound of a hot spring minding its own business.", Closing = "Come back when you are tired. Which is soon, by the look of you." },
    ];

    /// <inheritdoc />
    public FolkCatalog Folk { get; }

    /// <inheritdoc />
    public IReadOnlyList<BondInfo> Bonds { get; } =
    [
        new() { Name = "Stranger", Color = "a8b4c4", Regard = 0 },
        new() { Name = "Acquaintance", Color = "7cc8e8", Regard = 0 },
        new() { Name = "Friend", Color = "7cd88c", Regard = 500 },
        new() { Name = "Good friend", Color = "f0d060", Regard = 1000 },
        new() { Name = "Close friend", Color = "f09850", Regard = 1500 },
        new() { Name = "Confidant", Color = "f07ca8", Regard = 2000 },
    ];

    private readonly Dictionary<string, PlayInfo> plays;

    /// <inheritdoc />
    public IReadOnlyList<PlayInfo> Plays { get; }

    /// <inheritdoc />
    public IReadOnlyList<string> Pages { get; } =
    [
        "Day the first. Eight of us, two carts and a goat. The river is clean and the soil is black. We have agreed to call it Fernhollow, over the goat's objections.",
        "The first roof is up, and a poor one. Digging for its posts we struck a brass pipe as thick as the goat, warm to the touch. We covered it over and sang about something else.",
        "We have found an old shrine in the forest, older than any of us have names for. We left it bread. In the morning the beans had doubled.",
        "The bridge is finished. The carpenter wept and says it was sawdust.",
        "The stone folk of the eastern ruins had a guardian, and it still walks. We have grown thorns across the way and agreed never to be curious.",
        "There is a boardwalk laid through the marsh now. Mind the toads. Mind them very much.",
        "The mine goes deeper than we meant it to. Something large turns over down there at night, below the fifteenth ladder.",
        "A white fish as long as an oar lives in the ruin pools. Three of us have seen it. None of us has been believed.",
        "The rockfall took the way to the highlands. Old Ness says the hot spring up there cured her knees. Her knees disagree.",
        "A hard winter. The mill failed, and none of us knew how the old people had kept theirs turning. Two families have gone back down the road and taken the goat.",
        "There are three of us left. We are too few to hold the paths, and the paths are closing over.",
        "I am the last, and I am going in spring. Whoever reads this: the soil is good, the river is clean, and what ticks under the forest has never done us harm. Please stay.",
    ];

    /// <inheritdoc />
    public IReadOnlyList<HuntInfo> Hunts { get; } =
    [
        new() { Enemy = "slime", Goal = 40, Gift = "slime_cap" },
        new() { Enemy = "boar", Goal = 20, Gift = "topaz_ring" },
        new() { Enemy = "bat", Goal = 25, Gift = "bat_hood" },
        new() { Enemy = "crab", Goal = 25, Gift = "emerald_ring" },
        new() { Enemy = "skeleton", Goal = 20, Gift = "skull_mask" },
        new() { Enemy = "ghost", Goal = 20, Gift = "ruby" },
        new() { Enemy = "wisp", Goal = 25, Gift = "amethyst_ring" },
        new() { Enemy = "ram", Goal = 20, Gift = "diamond" },
        new() { Enemy = "toad", Goal = 20, Gift = "frog_hat" },
        new() { Enemy = "scorpion", Goal = 20, Gift = "ruby_ring" },
        new() { Enemy = "serpent", Goal = 20, Gift = "diamond_ring" },
        new() { Enemy = "monkey", Goal = 20, Gift = "black_pearl" },
        new() { Enemy = "mummy", Goal = 20, Gift = "gold_bar" },
        new() { Enemy = "scarab_swarm", Goal = 40, Gift = "geode" },
        new() { Enemy = "urn_spirit", Goal = 20, Gift = "amethyst" },
        new() { Enemy = "frost_wolf", Goal = 30, Gift = "gold_bar" },
        new() { Enemy = "yeti", Goal = 15, Gift = "diamond" },
        new() { Enemy = "jellyfish", Goal = 25, Gift = "amethyst_ring" },
        new() { Enemy = "moray", Goal = 15, Gift = "gold_bar" },
        new() { Enemy = "shark", Goal = 10, Gift = "diamond" },
        new() { Enemy = "magma_slime", Goal = 25, Gift = "fire_opal" },
        new() { Enemy = "cinder_bat", Goal = 25, Gift = "ruby" },
        new() { Enemy = "salamander", Goal = 15, Gift = "diamond" },
        new() { Enemy = "petrel", Goal = 25, Gift = "topaz_ring" },
        new() { Enemy = "drowned", Goal = 20, Gift = "gold_bar" },
        new() { Enemy = "wrackling", Goal = 15, Gift = "diamond" },
        new() { Enemy = "vapor_wisp", Goal = 25, Gift = "topaz_ring" },
        new() { Enemy = "tuskhog", Goal = 15, Gift = "gold_bar" },
        new() { Enemy = "cog_beetle", Goal = 30, Gift = "brass_goggles" },
        new() { Enemy = "brass_sentry", Goal = 20, Gift = "sentry_helm" },
        new() { Enemy = "boiler_sprite", Goal = 20, Gift = "aether_cell" },
        new() { Enemy = "gustling", Goal = 25, Gift = "cloud_hood" },
        new() { Enemy = "weathercock", Goal = 15, Gift = "vane_cap" },
    ];

    /// <inheritdoc />
    public IReadOnlyList<ShopItem> Caravan { get; private set; } =
    [
        new() { Item = "sunfruit_seeds", Price = 200 },
        new() { Item = "vigor_tonic", Price = 130 },
        new() { Item = "health_potion", Price = 160 },
        new() { Item = "bomb", Price = 60 },
        new() { Item = "arrow", Price = 40, Count = 10 },
        new() { Item = "bone_meal", Price = 70 },
    ];

    /// <inheritdoc />
    public RegionInfo? Region(string area)
        => Regions.FirstOrDefault(region => region.Area == area);

    /// <inheritdoc />
    public Cell Spot(string area, int x, int y)
        => Region(area) is { } region ? new Cell(region.X + x, region.Y + y) : new Cell(x, y);

    /// <inheritdoc />
    public string MapOf(string area)
        => Region(area)?.Map ?? area;

    /// <inheritdoc />
    public VillagerInfo? Villager(string id)
        => Villagers.FirstOrDefault(villager => villager.Id == id);

    /// <inheritdoc />
    public PlayInfo? Play(string id)
        => plays.GetValueOrDefault(id);

    /// <inheritdoc />
    public TaskInfo? Task(string id)
        => Tasks.FirstOrDefault(task => task.Id == id);

    private Dictionary<string, int> Cost(params (string Item, int Count)[] costs)
        => costs.ToDictionary(cost => cost.Item, cost => cost.Count);

    private Dictionary<string, float> Loot(params (string Item, float Chance)[] drops)
        => drops.ToDictionary(drop => drop.Item, drop => drop.Chance);

    private AchievementInfo Goal(string id, string name, string description, string total, int goal, int reward)
        => new() { Id = id, Name = name, Description = description, Total = total, Goal = goal, Reward = reward };

    private ShopItem Sells(string item, int price, int tier = 0, int count = 1)
        => new() { Item = item, Price = price, Tier = tier, Count = count };

    private IReadOnlyList<VillagerInfo> BuildVillagers()
        =>
        [
            new()
            {
                Id = "rowan", Name = "Rowan", Role = "Carpenter",
                Look = new() { Body = BodyType.Masculine, Skin = 3, Hair = 2, HairColor = 3, Eyes = 1, Beard = 3, Outfit = 0, OutfitChoices = new("1"), OutfitColor = 5, OutfitColor2 = 13, OutfitColor3 = 20 },
                Umbrella = "4f8f4a", WinterHat = "carpenters_cap",
                Personality = "Warm, practical, slow-spoken, loves a bad pun, proud of honest joinery. Shy about feelings and fiddles with a pencil when nervous.",
                Backstory = "Left a big city workshop after it started stamping out furniture by steam press. Wants to build one town properly before getting old.",
                Story = "I used to work at a big city workshop, until the steam presses came. I want to build one town properly before I get old.",
                Offers = "Home upgrades, settlement projects, the broken bridge, the fallen log and, one day, a ship that sails the sky.",
                Craft = "Wood", Lesson = "useful things out of wood",
                Loved = ["pumpkin_pie", "iron_bar", "berry_tart"], Liked = ["berry_compote", "wood", "bread", "sap", "salad", "ale", "omelet", "apple", "potato_salad", "skystone"], Disliked = ["slime_gel", "old_boot", "tin_can", "bat_wing"],
                Stock = [Sells("wood", 10), Sells("stone", 20), Sells("fence", 12), Sells("red_rug", 100), Sells("armchair", 150), Sells("floor_lamp", 180), Sells("dining_table", 220), Sells("bookshelf", 260)],
                Room = new() { Floor = "floor_birch", Rug = "green" },
                Furniture = ["workbench", "rocking_chair", "log_stool", "wooden_bucket", "bench", "crate"],
                Lines = ["Measure twice, cut once. Then measure again, because I never trust myself.", "Your place has character. I have been sketching what it could be.", "Good timber out here. I could live in a place like this.", "If you hear hammering at dawn, that is me. Sorry in advance.", "My mother kept daffodils in a jug by the saw bench. I still look for them.", "A ship of the sky is only a boat that has made a bold choice.", "Every board has a grain and an opinion. I only ever argue with the second.", "I would tell you a joke about nails, but I have not hit on one yet.", "Pencil behind the ear, pencil in the pocket, pencil in the hand. Somehow I am still looking for a pencil.", "A door that closes softly is the best compliment a carpenter ever gets. Nobody says it, but you can hear it.", "A crooked fence tells you who built it. A straight one tells you who they wanted you to think built it.", "I carved my initials in a beam once. Then I planed them off. The beam seemed relieved.", "A joint should hold without glue, out of pure agreement. Glue is for people who give up."],
                Bloom = "daffodil",
                SeasonLines =
                [
                    new(Season.Spring, "Spring wood is wet wood. I wait, and the daffodils keep me company."),
                    new(Season.Summer, "Summer, so the doors all stick. I will plane them when it cools."),
                    new(Season.Fall, "Fall is the honest season. Dry timber, clear air, pie."),
                    new(Season.Winter, "Winter is for whittling. I have made eleven spoons and need none."),
                    new(Season.Summer, "Summer shade under a freshly raised roof is the best pay I know, and I get it for nothing."),
                    new(Season.Winter, "Winter, and the workshop stove is lit. A cat would live here, if I had one."),
                    new(Season.Spring, "Spring, and the sap is up in every plank I own. They creak like sleepers turning over."),
                    new(Season.Fall, "Fall is for roof repairs. Leaves down, tiles up, and a long ladder I do not entirely trust."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "sawing and sanding at the workshop"),
                    new(DayPhase.Afternoon, "plaza", "measuring up the benches on the plaza"),
                    new(DayPhase.Afternoon, "forest_edge", "choosing timber at the forest edge"),
                    new(DayPhase.Evening, "tavern", "sketching plans over a cider"),
                    new(DayPhase.Evening, "home", "whittling by the window"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The sawdust is still settling, so mind where you stand."),
                    new(DayPhase.Afternoon, "Afternoon already? The planks and I have been getting along."),
                    new(DayPhase.Evening, "Evening, friend. Tools down, cider up. That is my rule."),
                    new(DayPhase.Morning, "Morning. First cut of the day is always the shyest."),
                    new(DayPhase.Afternoon, "Afternoon. The shavings have drifted up to my ankles. I call that progress."),
                    new(DayPhase.Evening, "Evening. The light through the workshop door is the best varnish there is."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 6,
                Presents = [new("wood", 50), new("bench", 2), new("lamp_post", 2)],
                PostThanks = "the parcel was packed so well I nearly kept the box. What was inside is even better. I am not saying I did a little dance in the sawdust, but the sawdust knows.",
            },
            new()
            {
                Id = "marigold", Name = "Marigold", Role = "Seed Merchant",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 12, HairChoices = new("1"), HairColor = 9, HairAccent = 16, Eyes = 3, Outfit = 11, OutfitColor = 7, OutfitColor2 = 9, OutfitColor3 = 18 },
                Umbrella = "e6b23a", WinterHat = "knit_cap", SummerHat = "straw_hat",
                Cunning = 60,
                Personality = "Bright, chatty, fiercely optimistic, talks to plants and expects an answer, competitive about vegetables.",
                Backstory = "Youngest of nine from an orchard family, traveling with a cart of seeds to find soil of her own.",
                Story = "I am the youngest of nine from an orchard family. I packed a cart full of seeds to find soil of my own.",
                Offers = "Seeds, farming know-how, bouquets, sprinklers and scarecrows.",
                Craft = "Garden", Lesson = "good things from the garden and the larder",
                Loved = ["cauliflower", "strawberry", "pumpkin", "melon"], Liked = ["mint_tea", "berry_compote", "pressed_flower", "daffodil", "parsnip", "blueberry", "salad", "cherry", "ladybug", "jam_strawberry", "honey", "sunflower", "carrot", "tulip", "sunflower_honey", "tulip_honey", "pineapple", "lemonade", "cucumber", "poppy", "pansy", "flame_tulip", "dusk_sunflower", "oat_cookies", "snow_pea", "saffron", "lettuce", "asparagus", "raspberry_fool", "pear", "blossom_honey", "apricot_turnover"], Disliked = ["stone", "coal", "bone"],
                Stock = [Sells("parsnip_seeds", 20), Sells("potato_seeds", 45), Sells("cauliflower_seeds", 80), Sells("strawberry_seeds", 100), Sells("tomato_seeds", 60), Sells("blueberry_seeds", 90), Sells("wheat_seeds", 15), Sells("corn_seeds", 100), Sells("pumpkin_seeds", 100), Sells("winterroot_seeds", 40), Sells("radish_seeds", 30), Sells("garlic_seeds", 40), Sells("carrot_seeds", 25), Sells("sunflower_seeds", 110), Sells("onion_seeds", 40), Sells("beet_seeds", 55), Sells("kale_seeds", 60), Sells("leek_seeds", 50), Sells("zucchini_seeds", 70), Sells("turnip_seeds", 30), Sells("melon_seeds", 90), Sells("pepper_seeds", 50), Sells("eggplant_seeds", 45), Sells("cranberry_seeds", 120), Sells("grape_seeds", 90), Sells("frost_cabbage_seeds", 70), Sells("fertilizer", 20), Sells("birdseed", 8), Sells("cherry_sapling", 800), Sells("peach_sapling", 1100), Sells("orange_sapling", 900, 2), Sells("apple_sapling", 900), Sells("apricot_sapling", 850), Sells("plum_sapling", 900), Sells("pomegranate_sapling", 1400, 2), Sells("pear_sapling", 950), Sells("fig_sapling", 1100), Sells("lemon_sapling", 1000, 2), Sells("olive_sapling", 950, 2), Sells("tea_sapling", 900), Sells("bouquet", 200), Sells("net", 150), Sells("potted_fern", 90), Sells("coffee_seeds", 150), Sells("hops_seeds", 80), Sells("tulip_seeds", 30), Sells("rice_seeds", 35), Sells("lavender_seeds", 90), Sells("mulch", 15), Sells("bone_meal", 60), Sells("oats_seeds", 20), Sells("cucumber_seeds", 55), Sells("yam_seeds", 65), Sells("rye_seeds", 35), Sells("poppy_seeds", 40), Sells("aster_seeds", 50), Sells("pansy_seeds", 45), Sells("snow_pea_seeds", 80), Sells("saffron_seeds", 80), Sells("artichoke_seeds", 90), Sells("lettuce_seeds", 35), Sells("asparagus_seeds", 90), Sells("raspberry_seeds", 110), Sells("broccoli_seeds", 70), Sells("brussels_sprout_seeds", 75), Sells("gear_gourd_seeds", 90), Sells("glimmerberry_seeds", 120), .. FarmSeeds(), Sells("umbrella", 350)],
                Room = new() { Wall = "wall_roses", Rug = "green" },
                Furniture = ["seed_maker", "potted_fern", "garden_urn", "flower_pot", "compost_bin", "barrel"],
                Lines = ["Did you water them today? They can tell, you know.", "I named your seedlings. I hope that is all right.", "Rain is just the sky doing my chores for me.", "One day this whole valley will smell like strawberries.", "If you ever stand tulips in a jar, I will find an excuse to come and stare.", "The carrots are sulking because I praised the radishes first. I am working on an apology.", "Tell your tomatoes something nice today. Even a little thing, like 'you are very red'.", "I do not have a favorite vegetable. That is a lie. It is the turnip, and it knows.", "Every seed is a very small promise with a very big appetite.", "The beans are climbing again. They never ask which way, and they are never wrong.", "Compost is just yesterday's dinner planning a comeback. I respect the ambition.", "If a seedling leans, it is only listening harder. Give it a minute, then give it water."],
                Bloom = "tulip",
                SeasonLines =
                [
                    new(Season.Spring, "Spring! Everything is up and I have not slept."),
                    new(Season.Summer, "Summer beds drink like a full house of thirsty guests. Water early."),
                    new(Season.Fall, "Fall. Count your pumpkins, then count them again, then brag."),
                    new(Season.Winter, "Winter is seed catalog season. I read them like novels."),
                    new(Season.Spring, "Spring means new seed packets, and I have opened nine already. They were calling."),
                    new(Season.Fall, "Fall, and the beds go quiet, but the pumpkins are loud about it. Look how smug they are."),
                    new(Season.Summer, "Summer! Every row is gossiping at once. I cannot keep up, and I will not stop trying."),
                    new(Season.Winter, "Winter, and the seed jars are lined up like a very small, very patient choir."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "farm", "talking encouragingly to the crops"),
                    new(DayPhase.Morning, "work", "sorting seed packets"),
                    new(DayPhase.Afternoon, "market", "selling seeds at the market"),
                    new(DayPhase.Evening, "well", "swapping gossip at the well"),
                    new(DayPhase.Evening, "home", "potting seedlings on the sill"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Good morning! The sprouts say hello. I told them you would come."),
                    new(DayPhase.Afternoon, "Afternoon! I have been telling the seeds what they will grow up to be. Some of them are showing off already."),
                    new(DayPhase.Evening, "Evening! Everything is tucked in except me. Sit a moment."),
                    new(DayPhase.Morning, "Good morning! The dew is still on everything, and so far nothing has wilted at me."),
                    new(DayPhase.Afternoon, "Afternoon! The sun is hard on the lettuces. I have been apologizing to them in the shade."),
                    new(DayPhase.Evening, "Evening! Everything is tucked in. Even the weeds look like they are having a lovely time."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 8,
                Presents = [new("fertilizer", 10), new("peach_sapling", 1), new("sprinkler", 3)],
                PostThanks = "it came! It came and it is perfect! I showed it to the seedlings and they are very jealous. You are officially my favorite postmark.",
            },
            new()
            {
                Id = "bram", Name = "Bram", Role = "Blacksmith",
                Look = new() { Body = BodyType.Masculine, Skin = 7, Hair = 0, HairColor = 0, Eyes = 0, Beard = 4, Outfit = 9, OutfitColor = 20, OutfitColor2 = 0, OutfitColor3 = 3 },
                WinterHat = "flat_cap",
                Personality = "Gruff, blunt, secretly tender, writes poetry he hides, respects hard work more than charm.",
                Backstory = "Forged weapons for a war he stopped believing in. Now he only makes tools, and means to keep it that way.",
                Story = "I forged weapons once, for a war I stopped believing in. Tools are all I make now, and I mean to keep it that way.",
                Offers = "Tool upgrades, smelting, and clearing the rockslide to the mine.",
                Craft = "Metal", Lesson = "tools and fittings out of metal and fire",
                Loved = ["gold_bar", "crystal", "fish_stew"], Liked = ["mushroom_skewers", "forager_plate", "copper_bar", "iron_bar", "coal", "bread", "ale", "amethyst", "topaz", "geode", "onion", "pale_ale", "obsidian", "ploughmans_plate", "brass_bar"], Disliked = ["daffodil", "salad"],
                Stock = [Sells("coal", 40), Sells("copper_ore", 25), Sells("iron_ore", 60, 3), Sells("gold_pan", 200), Sells("torch", 15), Sells("bomb", 60), Sells("firework", 50), Sells("war_hammer", 1500)],
                Room = new() { Wall = "wall_brick", Floor = "floor_slate", Rug = "ochre" },
                Furniture = ["furnace", "anvil", "wooden_bucket", "barrel", "kiln", "crate"],
                Lines = ["Hm. You again. Good.", "A dull tool is an insult to the arm that swings it.", "The forge is hot. State your business.", "Stone does not lie. People could learn from stone.", "Poppies. Do not make anything of it. They are a good red.", "Those old cogs were cast, not forged. I hate how good they are.", "Do not ask what I was writing. It was a list. Of iron.", "Good steel rings. Bad steel thuds. People are mostly the same, and I would sooner hear the ring.", "I do not do small talk. I do a nod, and a longer nod for friends.", "A hammer has one idea, and it is a good one.", "Iron is honest. It rusts where it is neglected, and nowhere else.", "I once made a gate so well it never needed a latch. People thought that was an accident. I let them.", "Quench slowly. Anger is the only thing I know that cools too fast to be useful."],
                Bloom = "poppy",
                SeasonLines =
                [
                    new(Season.Spring, "Spring mud gets into everything. The forge dries it out."),
                    new(Season.Summer, "Too hot to work iron. I work it anyway."),
                    new(Season.Fall, "Fall air draws the fire well. Good month."),
                    new(Season.Winter, "Winter. The one season the whole town wants to visit a forge."),
                    new(Season.Summer, "Summer. The forge and the sun are fighting over me. I let them."),
                    new(Season.Winter, "Winter, and the forge door stays open. Do not mention it. Everyone has begun to drift in with a cup."),
                    new(Season.Spring, "Spring. The thaw gets into the hinges. I will be hearing about it from every door in the valley."),
                    new(Season.Fall, "Fall. Good weather for the forge. Cold outside, hot inside, and nobody makes small talk."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "hammering at the forge"),
                    new(DayPhase.Afternoon, "work", "working iron at the forge"),
                    new(DayPhase.Afternoon, "mine_entrance", "picking over ore by the mine entrance"),
                    new(DayPhase.Evening, "tavern", "cooling off with an ale"),
                    new(DayPhase.Evening, "home", "scribbling a poem nobody will see"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The forge is warming and so am I. Slowly."),
                    new(DayPhase.Afternoon, "Afternoon. Iron is honest work. Say what you need."),
                    new(DayPhase.Evening, "Evening. The fire is low and so is my temper. Pleasant, then."),
                    new(DayPhase.Morning, "Morning. Bellows first, words after."),
                    new(DayPhase.Afternoon, "Afternoon. Half a day of iron. The other half is worse."),
                    new(DayPhase.Evening, "Evening. Fire banked. Do not mistake that for rest. It is thinking."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 3,
                Presents = [new("coal", 10), new("bomb", 5), new("gold_bar", 2)],
                PostThanks = "it arrived. It is good. Very good. I may have written four lines about it. You will not be shown them.",
            },
            new()
            {
                Id = "sable", Name = "Sable", Role = "Warden",
                Look = new() { Body = BodyType.Feminine, Skin = 3, Hair = 10, HairChoices = new("3"), HairColor = 1, Eyes = 3, Outfit = 5, OutfitColor = 21, OutfitColor2 = 3, OutfitColor3 = 4 },
                Umbrella = "6a5a8c", WinterHat = "warden_hood",
                Cunning = 85,
                Personality = "Dry, watchful, fearless, loyal once trusted, terrible at small talk, soft spot for animals.",
                Backstory = "A former caravan guard who lost a caravan and has not forgiven herself.",
                Story = "I used to guard caravans. I lost one, and I have not forgiven myself. Keeping this place safe helps.",
                Offers = "Weapons, remedies, safety at night and the wave bouts in the arena by the forest road.",
                Craft = "Trail", Lesson = "things for the trail and the hunt",
                ArrivalCondition = "Ancient fallen log cleared.",
                Loved = ["boar_hide", "pumpkin_pie", "golem_core"], Liked = ["mushroom_skewers", "forager_plate", "berry_compote", "bread", "health_potion", "bone", "blackberry", "cheese", "emerald", "silver_ring", "borscht", "deviled_eggs", "charred_carp"], Disliked = ["daffodil", "berry_tart"],
                Stock = [Sells("sword", 150), Sells("bow", 600), Sells("arrow", 40, count: 10), Sells("health_potion", 150), Sells("bread", 60), Sells("spear", 900)],
                Room = new() { Floor = "floor_walnut" },
                Furniture = ["tapestry", "chest", "champion_standard", "armchair", "brass_lamp", "barrel"],
                Lines = ["Keep your sword where you can reach it.", "Forest was quiet last night. I do not like quiet.", "You fight like someone who has only fought slimes.", "I checked the perimeter. Twice.", "Edelweiss only grows where it is hard to stand. I respect that. I would keep some, if offered.", "I walk the fence line so nobody else has to think about it. That is the job.", "That bell by the gate is a bad idea. It also works, which is worse.", "A dog at your heel is worth three sentries. Do not tell the sentries.", "Do not mistake quiet for safe. Quiet is only the pause before the report.", "I count the gates twice a day. Nobody has ever thanked me. That is how I know it worked.", "Stand where the ground is high and the light is behind you. The rest is manners.", "A good guard is boring. If you ever find me interesting, something has gone wrong."],
                Bloom = "edelweiss",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. Things wake up hungry. Stay on the path."),
                    new(Season.Summer, "Long days mean short watches. I do not complain."),
                    new(Season.Fall, "Fall fog hides too much. I walk the line twice."),
                    new(Season.Winter, "Winter ground keeps tracks, when it keeps anything. I read them every morning."),
                    new(Season.Spring, "Spring tracks are everywhere, and all of them are in a hurry. I follow the slow ones."),
                    new(Season.Fall, "Fall brings the big animals down to the edge. I let them have the path and take the ridge."),
                    new(Season.Summer, "Summer. Long light, short nights. I patrol more, and sleep exactly as little."),
                    new(Season.Winter, "Winter. Snow keeps every footprint. I read the fence line like a letter."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "forest_edge", "walking the perimeter"),
                    new(DayPhase.Afternoon, "ruins_gate", "watching the ruins gate"),
                    new(DayPhase.Afternoon, "plaza", "keeping an eye on the plaza"),
                    new(DayPhase.Evening, "board", "reading the board for trouble"),
                    new(DayPhase.Evening, "home", "oiling a bowstring"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Nothing came through the night. That is the best report there is."),
                    new(DayPhase.Afternoon, "Afternoon. Quiet watch so far. I intend to keep it so."),
                    new(DayPhase.Evening, "Evening. Lamps lit, gate watched. Walk safe."),
                    new(DayPhase.Morning, "Morning. Nothing came in overnight. I made sure of it."),
                    new(DayPhase.Afternoon, "Afternoon. The road is quiet. I am not fooled."),
                    new(DayPhase.Evening, "Evening. Lamps are lit. I will still check the gate. Do not wait up."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 21,
                Presents = [new("health_potion", 3), new("bomb", 5), new("ruby_ring", 1)],
                PostThanks = "got your parcel. Checked it for traps out of habit. There were none, only something I badly wanted. Thank you. Mean it.",
            },
            new()
            {
                Id = "finn", Name = "Finn", Role = "Fisher",
                Look = new() { Body = BodyType.Masculine, Skin = 2, Hair = 4, HairColor = 4, Eyes = 4, Outfit = 2, OutfitChoices = new("3"), OutfitColor = 7, OutfitColor2 = 12, OutfitColor3 = 13 },
                WinterHat = "sou_wester", SummerHat = "fishing_hat",
                Cunning = 55,
                Personality = "Easygoing, daydreaming, tells enormous fish stories, kind, hates conflict, hums constantly.",
                Backstory = "Chasing the Moonfin, the fish his grandmother swore she saw in the ruins' black pool.",
                Story = "My grandmother swore she saw the Moonfin in the black pool at the ruins. I am going to see it too.",
                Offers = "Bait, fishing lore that makes every catch easier, and a sailboat to Gull Isle once it is mended.",
                Craft = "Angling", Lesson = "things for the water and the day's catch",
                ArrivalCondition = "Broken bridge mended.",
                Loved = ["legend_fish", "catfish", "mushroom_soup"], Liked = ["mushroom_skewers", "mint_tea", "sea_glass", "carp", "trout", "salmon", "bass", "shell", "tuna", "coconut", "old_compass", "cricket", "dragonfly", "koi", "water_strider", "clownfish", "parrotfish", "marlin", "salmon_toast", "gearfin", "lamp_eel"], Disliked = ["iron_bar", "bone"],
                Stock = [Sells("spinner", 600), Sells("cork_bobber", 800), Sells("treasure_hook", 1500), Sells("bait", 5), Sells("fish_stew", 300, 3), Sells("crab_pot", 250), Sells("aquarium", 600)],
                Room = new() { Wall = "wall_stripes", Rug = "blue" },
                Furniture = ["aquarium", "anchor", "barrel", "buoy", "fish_smoker", "crate"],
                Lines = ["The river has been talking all week. Mostly about carp.", "I once caught a trout so big it caught me back.", "No rush. The fish are not in one.", "Patience is just napping with a purpose.", "A water lily in a jar is a whole pond you can keep on a table. Imagine.", "Old pumps that ran water uphill. The fish must have been livid.", "I hum while I fish. The fish like a tune. They do not like my tune, but they come to look.", "A fish told me a secret once. I have forgotten it. That is the secret.", "Wet boots are a sign of a good day. Wet socks, a sign of an adventurous one.", "There is a pike under the bridge older than the bridge. We have an arrangement.", "The best bait is a good story. The fish do not care, but I feel better.", "I fell in once, on purpose, to see what the fish saw. It was mostly my boots.", "A cork bobbing is the oldest kind of conversation. Short sentences, long pauses."],
                Bloom = "water_lily",
                SeasonLines =
                [
                    new(Season.Spring, "Spring runoff. The fish are giddy, and so am I."),
                    new(Season.Summer, "Summer is for fishing lying down."),
                    new(Season.Fall, "Fall fish are fat and suspicious. Like me."),
                    new(Season.Winter, "Winter fishing is mostly stamping your feet. Still counts."),
                    new(Season.Summer, "Summer, and the river goes the color of tea with honey in it. Cast, sit, forget."),
                    new(Season.Winter, "Winter, and the pond wears a lid. I tap it and listen. It says nothing, which is polite."),
                    new(Season.Spring, "Spring, and the river runs fast and clever. The fish are all pretending not to be home."),
                    new(Season.Fall, "Fall. The water goes clear and thoughtful, and so, a little, do I."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "pond", "fishing the pond at first light"),
                    new(DayPhase.Afternoon, "river_path", "trying his luck along the river"),
                    new(DayPhase.Afternoon, "pond", "dozing over a fishing line"),
                    new(DayPhase.Evening, "pond", "making one last cast"),
                    new(DayPhase.Evening, "home", "mending a net"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! The water and I have been talking since first light. Perfect for a lie about fish."),
                    new(DayPhase.Afternoon, "Afternoon. The fish are napping, which means I should be too."),
                    new(DayPhase.Evening, "Evening. Last cast of the day, and it is always the big one. Always in my head."),
                    new(DayPhase.Morning, "Morning. The mist is off the water and the fish are being coy."),
                    new(DayPhase.Afternoon, "Afternoon. The sun makes the river wink. I wink back, and nothing bites."),
                    new(DayPhase.Evening, "Evening. Best hour on the water. The fish forget they are afraid."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 5,
                Presents = [new("bait", 20), new("crab_pot", 2), new("fish_smoker", 1)],
                PostThanks = "your parcel floated up to my door, well, the postman did. It is as fine as anything I ever pulled from the river, and I once pulled out a whole piano.",
            },
            new()
            {
                Id = "elowen", Name = "Elowen", Role = "Herbalist",
                Look = new() { Body = BodyType.Feminine, Skin = 0, Hair = 11, HairColor = 11, Eyes = 3, Outfit = 7, OutfitColor = 0, OutfitColor2 = 13, OutfitColor3 = 18 },
                Umbrella = "3c9c8c", WinterHat = "holly_wreath",
                Personality = "Serene, mischievous, precise about plants, vague about herself, listens more than she speaks.",
                Backstory = "Raised by a hermit healer, she is searching for the glowcap grove her teacher spoke of while dying.",
                Story = "A hermit healer raised me. The last thing my teacher spoke of was a grove of glowcaps, and I am still looking for it.",
                Offers = "Potions, healing and foraging wisdom.",
                Craft = "Forest", Lesson = "tonics and remedies from the woods",
                ArrivalCondition = "Ancient fallen log cleared.",
                Loved = ["glowcap", "snow_flower", "wisp_dust"], Liked = ["mushroom_skewers", "mint_tea", "forager_plate", "pressed_flower", "watercress", "nettle", "elderflower", "nettle_soup", "mint_herb", "wild_mushroom", "daffodil", "blackberry", "honey", "hazelnut", "star_shard", "coral", "edelweiss", "tea_set", "garlic", "firefly", "lotus", "bog_myrtle", "damselfly", "lavender", "lavender_honey", "green_tea", "poppy", "aster", "star_poppy", "moon_aster", "leek", "leek_tart", "mushroom_broth"], Disliked = ["boar_hide", "coal", "bat_wing"],
                Stock = [Sells("health_potion", 120), Sells("vigor_tonic", 120), Sells("mint_herb", 70)],
                Room = new() { Wall = "wall_panels", Rug = "green" },
                Furniture = ["mushroom_log", "potted_fern", "clay_pot", "rocking_chair", "flower_pot", "garden_urn"],
                Lines = ["You smell of mine dust. Chew some mint.", "The forest gives to those who do not grab.", "I was just listening to the moss.", "Rest is also medicine. I prescribe it.", "Elderflower in a vase keeps a room honest. Try it, and then ask me over.", "Whatever is wrong with you, a walk will help. If not, a walk will at least take you away from it.", "I have not told anyone where I find the good chamomile. I have not told the chamomile either.", "The mushrooms hold their meetings after rain. I never interrupt.", "You are very loud on the path. I mean it kindly. The birds have all moved to a better address.", "Do not name a plant too quickly. It will hold you to the name.", "Every weed is a medicine that has not been introduced to the right person.", "I walk slowly so the forest has time to decide whether to tell me things."],
                Bloom = "elderflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring tonics are bitter. That is how you know they work."),
                    new(Season.Summer, "The herbs are loud in summer. I pick at dawn while they are sleepy."),
                    new(Season.Fall, "Fall is for drying bunches from every beam I own."),
                    new(Season.Winter, "Under the snow, roots are busy. So am I."),
                    new(Season.Spring, "Spring nettles are the best of the year. Pick them young, wear gloves, and apologize to them after."),
                    new(Season.Fall, "Fall is root season. They come up with the earth still on, like children after a day outside."),
                    new(Season.Summer, "Summer, and every leaf is shouting. I stand in the middle and let it."),
                    new(Season.Winter, "Winter, and the forest keeps its secrets under snow. I do not ask. I only bring a lantern."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "forest_edge", "gathering herbs at the forest edge"),
                    new(DayPhase.Morning, "work", "hanging bundles to dry at her door"),
                    new(DayPhase.Afternoon, "work", "grinding a tonic"),
                    new(DayPhase.Evening, "well", "watching the dusk from the well"),
                    new(DayPhase.Evening, "home", "brewing tea and saying little"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The dew is still on the sage. It is best before anyone steps in it."),
                    new(DayPhase.Afternoon, "Afternoon. Everything is open now: flowers, leaves, secrets."),
                    new(DayPhase.Evening, "Evening. The night-bloomers are waking. Listen. You can almost hear them."),
                    new(DayPhase.Morning, "Morning. The dew is full of small remedies, if you stoop for them."),
                    new(DayPhase.Afternoon, "Afternoon. The shade has changed sides. I have gone with it."),
                    new(DayPhase.Evening, "Evening. The moths have arrived. I am told that is their way of saying hello."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 22,
                Presents = [new("vigor_tonic", 3), new("glowcap", 3), new("amethyst_ring", 1)],
                PostThanks = "what a lovely thing to find on the step. I did not tell anyone I wanted it, which makes me wonder how you listen.",
            },
            new()
            {
                Id = "juniper", Name = "Juniper", Role = "Innkeeper",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 17, HairColor = 8, Eyes = 3, Outfit = 17, OutfitColor = 10, OutfitColor2 = 0, OutfitColor3 = 17 },
                Umbrella = "d8584c",
                Cunning = 75,
                Personality = "Boisterous, generous, nosy, remembers everyone's order and everyone's gossip, cries at festivals.",
                Backstory = "Ran a roadside inn until the road moved. She has been looking for a crowd ever since.",
                Story = "I ran a roadside inn until the road moved. I have been looking for a crowd ever since.",
                Offers = "Hot meals, recipes and festivals.",
                Craft = "Baking", Lesson = "good things from the oven",
                ArrivalCondition = "Four neighbors here and the village well built.",
                Loved = ["pumpkin_pie", "legend_fish", "cauliflower"], Liked = ["berry_compote", "water_chestnut", "blackberry", "tomato", "wild_mushroom", "eel", "wheat", "cheese", "wine_grape", "pizza", "garlic_bread", "cloudberry_jam", "rice_pudding", "truffle_pasta", "pineapple", "banana_bread", "pineapple_smoothie", "nest_noodles", "lemon", "olive_oil", "flour", "yam_pie", "poppy_cake", "cucumber_sandwich", "saffron", "artichoke", "saffron_buns", "goose_egg", "goose_mayonnaise", "frittata", "cheese_souffle", "turkey_egg", "jam_roll", "ember_chili", "sky_melon", "cloud_cap", "lime_pie", "dragonfruit_pavlova"], Disliked = ["slime_gel", "old_boot", "tin_can", "sap"],
                Stock = [Sells("mushroom_soup", 220), Sells("berry_tart", 260), Sells("lantern_pendant", 2500), Sells("easel", 400), Sells("canvas", 60), Sells("piano", 1500), Sells("party_hat", 300), Sells("marshmallow", 30)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_terracotta" },
                Furniture = ["cask", "keg", "rocking_chair", "preserves_jar", "barrel", "cask"],
                Lines = ["Sit! Eat! Tell me everything.", "I heard something about you. All good. Mostly.", "A town is not a town until someone burns a pie in it.", "You look thin. That is an emergency.", "Lavender on a table and people stay for a second cup. Ask any innkeeper.", "I know everyone's order in this valley, and I know who lies about theirs.", "Sit by the stove. There is room. There is always room. I will move a stool, a cat, a duke.", "If you cannot say what is wrong, I can tell by what you do not eat.", "A pot should never be quiet for long. It gets lonely, and it will boil over to say so.", "There is nothing a bowl of soup cannot begin to fix, and nothing it cannot finish if you stay for seconds.", "I cried at the pie. It was a good pie. I will be having a second helping of both.", "A table with an empty chair is a table making a promise. I keep mine."],
                Bloom = "lavender",
                SeasonLines =
                [
                    new(Season.Spring, "Spring cleaning! Nobody is safe from my broom."),
                    new(Season.Summer, "Summer evenings, doors open, everybody talking at once. Bliss."),
                    new(Season.Fall, "Fall means soup, and soup means gossip."),
                    new(Season.Winter, "Winter is why inns exist. Come in and thaw."),
                    new(Season.Summer, "Summer, and everything wants to be a salad. I allow it, but I put an egg on top."),
                    new(Season.Winter, "Winter, and the whole inn smells of cloves and wet wool. Best smell there is."),
                    new(Season.Spring, "Spring greens! Everything on the plate is brand new and slightly smug about it."),
                    new(Season.Fall, "Fall, and the larder fills up like a happy heart. I could burst. I will bake first."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "airing the inn and starting the bread"),
                    new(DayPhase.Afternoon, "market", "choosing provisions at the market"),
                    new(DayPhase.Afternoon, "work", "stirring the supper pot"),
                    new(DayPhase.Evening, "tavern", "running the supper room"),
                    new(DayPhase.Evening, "home", "counting the tips"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning, dear! The bread is rising and so is my curiosity. What is your news?"),
                    new(DayPhase.Afternoon, "Afternoon! Someone told me something about you. No, I will not say who."),
                    new(DayPhase.Evening, "Evening! Pull up a chair, the stove is on and the gossip is hot."),
                    new(DayPhase.Morning, "Morning, love! Porridge is on. Do not argue, it is already in the bowl."),
                    new(DayPhase.Afternoon, "Afternoon! You look like someone who has skipped lunch. Sit. Do not tell me otherwise."),
                    new(DayPhase.Evening, "Evening! Stew is thick and there is plenty. There is always plenty."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 19,
                Presents = [new("bread", 5), new("pizza", 3), new("cheesecake", 2)],
                PostThanks = "I opened it at the bar and cried on the spot, and now the whole tavern knows your taste is excellent. Your next cider is on the house, in spirit.",
            },
            new()
            {
                Id = "cassius", Name = "Cassius", Role = "Scholar",
                Look = new() { Body = BodyType.Masculine, Skin = 1, Hair = 6, HairColor = 0, Eyes = 7, Outfit = 3, OutfitChoices = new("21"), OutfitColor = 13, OutfitColor2 = 13, OutfitColor3 = 3 },
                Umbrella = "3f5fa8", WinterHat = "beret", SummerHat = "scholar_hat",
                Cunning = 95,
                Personality = "Eloquent, absent-minded, vain about his handwriting, genuinely awed by small wonders, lonely.",
                Backstory = "Expelled from an academy for insisting the valley's ruins are still awake.",
                Story = "An academy expelled me for insisting these ruins are still awake. Nobody has proved me wrong yet.",
                Offers = "Lore of the ruins and the Aurel who built in brass, the thorn ward, growth blessings and a collection of gems and relics to add to.",
                Craft = "Relic", Lesson = "curious things out of old stone and relics",
                ArrivalCondition = "Mine floor 5 reached.",
                Loved = ["crystal", "golem_core", "legend_fish"], Liked = ["gold_bar", "vigor_tonic", "glowcap", "salad", "fossil", "rune_tablet", "diamond", "geode", "star_shard", "stag_beetle", "coffee_cup", "tiki_charm", "atlas_moth", "green_tea", "fire_opal", "garlic_snails", "aurel_coin", "glass_eye", "tuning_fork", "star_plate"], Disliked = ["fiber", "old_boot", "tin_can", "boar_hide"],
                Stock = [Sells("crystal", 400, 4), Sells("vigor_tonic", 140), Sells("lantern_pendant", 2000), Sells("globe", 500)],
                Room = new() { Wall = "wall_panels", Floor = "floor_walnut", Rug = "ochre" },
                Furniture = ["bookshelf", "grandfather_clock", "globe", "armchair", "brass_lamp", "bookshelf"],
                Lines = ["Extraordinary! A completely ordinary pebble. Look at it.", "The ruins hummed in B flat last night. Troubling.", "I have been rude to the academy in a very long letter.", "Do you ever feel the ground is remembering something?", "I read of an aster that blooms silver where its parents never could. I should dearly like to see one standing in water.", "The Aurel left no books. I begin to suspect they wrote in gears.", "I have drafted a monograph on the valley's gates. It is eleven pages on one hinge.", "A good question is worth three answers. A bad question is worth a letter to the academy.", "I lost my spectacles for a whole hour yesterday. They were on my head, enjoying the view.", "Handwriting is the soul on a leash. Mine is on a very fine leash.", "I find that the older a mystery is, the more politely it refuses to be solved.", "A footnote is the polite way to admit one has no idea. I have forty-one.", "I read aloud to the ruins on Thursdays. They are very attentive, and make no corrections."],
                Bloom = "moon_aster",
                SeasonLines =
                [
                    new(Season.Spring, "Spring. The academy would call this pollen a nuisance. It is data."),
                    new(Season.Summer, "In summer the ink dries before the thought is finished. Maddening."),
                    new(Season.Fall, "Autumn! The one season that writes its own footnotes."),
                    new(Season.Winter, "Winter nights are long enough for a proper letter. Three, in fact."),
                    new(Season.Spring, "Spring thaw has uncovered a flagstone I swear was not there. I am thrilled and slightly offended."),
                    new(Season.Summer, "Summer, and the ruins bake. The stone gives off a scent like old books warmed through. I linger."),
                    new(Season.Fall, "Fall, and the leaves fall in a pattern I have not yet decoded. It is certainly a pattern."),
                    new(Season.Winter, "Winter. The ink freezes, the thoughts do not. I wear gloves with the fingers cut off and an air of tragedy."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "copying notes in his best handwriting"),
                    new(DayPhase.Afternoon, "ruins_gate", "sketching the ruins gate"),
                    new(DayPhase.Afternoon, "plaza", "lecturing a patient bench"),
                    new(DayPhase.Evening, "tavern", "debating anyone who will listen"),
                    new(DayPhase.Evening, "home", "reading by lamplight"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Good morning. My handwriting is at its best early. Observe."),
                    new(DayPhase.Afternoon, "Good afternoon. I have been staring at a pebble, which is not as dull as it sounds."),
                    new(DayPhase.Evening, "Good evening. Lamplight makes every page look like treasure."),
                    new(DayPhase.Morning, "Good morning! I have been awake for hours and have, I believe, discovered nothing. Splendid."),
                    new(DayPhase.Afternoon, "Good afternoon. I was about to write something profound. It has gone. Do sit with me."),
                    new(DayPhase.Evening, "Good evening. The stones are cooling and so are my theories. A lovely hour."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 24,
                Presents = [new("amethyst", 2), new("topaz_ring", 1), new("diamond", 1)],
                PostThanks = "a parcel, and what a marvel within! I have cataloged it, admired it, and written this reply twice to get the capital letters right.",
            },
            new()
            {
                Id = "hazel", Name = "Hazel", Role = "Rancher",
                Look = new() { Body = BodyType.Feminine, Skin = 4, Hair = 16, HairColor = 3, Eyes = 1, Outfit = 1, OutfitColor = 12, OutfitColor2 = 0, OutfitColor3 = 18 },
                Umbrella = "b86a3a", WinterHat = "earmuffs", SummerHat = "rancher_hat",
                Personality = "Sunny, stubborn, early riser, names every animal, plain-spoken, laughs with a snort and is embarrassed by it.",
                Backstory = "Sold the family dairy to pay a brother's debts and kept only the milking stool. Means to start again.",
                Story = "I sold the family dairy to pay my brother's debts and kept only the milking stool. I mean to start again.",
                Offers = "Coops, barns, farm animals, hay and farmhouse cooking.",
                Craft = "Cooking", Lesson = "hearty farmhouse meals",
                Loved = ["cheesecake", "large_milk", "apple"], Liked = ["berry_compote", "egg", "milk", "cheese", "omelet", "mayonnaise", "wheat", "kale", "carrot", "goat_cheese", "goat_milk", "banana", "quail_egg", "fleece", "oats", "cornbread", "zucchini", "zucchini_bread", "artichoke", "stuffed_artichoke", "goose_egg", "yak_milk", "yak_cheese", "frittata", "lettuce", "broccoli", "broccoli_bake", "turkey_egg", "maple_custard", "egg_sandwich"], Disliked = ["bat_wing", "slime_gel", "bone"],
                Stock = [Sells("hay", 10), Sells("milk", 600), Sells("egg", 200), Sells("hay_bale", 60)],
                Room = new() { Rug = "ochre" },
                Furniture = ["cheese_press", "hay_bale", "wooden_bucket", "mayo_maker", "rocking_chair", "hay_bale"],
                Lines = ["I was up before the hens. They sulk about it.", "A cow remembers who was kind to her. So do I.", "Smell that? No, the grass. Mostly the grass.", "On a fine day outside winter, they feed themselves. Any other day, you bring the hay.", "A sunflower indoors! Silly, huge, takes up the whole table. I love it.", "The goat has learned to open the gate. I have learned to be surprised each time.", "Milk first, breakfast second. That is not a rule. It is a cow.", "I laughed so hard at the hens I snorted. Do not tell anyone. Everyone knows.", "Name them and they behave better. I have no evidence. I name them anyway.", "The hens have a pecking order. I have a pecking order. The goat has neither and does as she likes.", "A cow's breath on a cold morning is the warmest thing there is. Do not tell the stove.", "If a calf trusts you, it will lean on you. Lean back. That is the whole contract."],
                Bloom = "sunflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring chicks. I am not crying, it is feathers."),
                    new(Season.Summer, "Summer, and the cows find the one shady spot and hold a meeting in it."),
                    new(Season.Fall, "Fall hay smells better than any perfume. Fight me."),
                    new(Season.Winter, "Winter mornings I warm my hands on a goat. The goat permits it."),
                    new(Season.Spring, "Spring, and the pasture is green enough to eat. The cows are trying."),
                    new(Season.Fall, "Fall, and the barn smells of hay, apples and wet dog. I am afraid I like it."),
                    new(Season.Summer, "Summer, and the animals are slow and sunny. I am slow and sunburned."),
                    new(Season.Winter, "Winter. Hay, warm water, and a lot of talking to the cow. She is a good listener."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "ranch", "feeding the animals at the ranch"),
                    new(DayPhase.Afternoon, "ranch", "milking and mucking out"),
                    new(DayPhase.Afternoon, "market", "selling eggs at the market"),
                    new(DayPhase.Evening, "ranch", "doing the evening feed"),
                    new(DayPhase.Evening, "home", "putting her boots up"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! Up with the hens, as ever. Well, before the hens."),
                    new(DayPhase.Afternoon, "Afternoon. The herd is chewing and I am leaning on a rail. Best part of the job."),
                    new(DayPhase.Evening, "Evening. Last feed done. My boots and I are about to be useless."),
                    new(DayPhase.Morning, "Morning! Milking done, eggs in, and I have already been bitten once. Standard."),
                    new(DayPhase.Afternoon, "Afternoon! The animals are snoozing and I am pretending not to. Come sit."),
                    new(DayPhase.Evening, "Evening! Everyone is fed and fussed over. Even the goat looks agreeable."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 17,
                Presents = [new("hay", 20), new("cheese", 3), new("hay_bale", 4)],
                PostThanks = "it got here and I snorted out loud, right in front of the chickens. Happiest snort all week. Thank you!",
            },
            new()
            {
                Id = "tamsin", Name = "Tamsin", Role = "Tinker",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 5, HairChoices = new("1"), HairColor = 14, HairAccent = 7, Eyes = 7, Outfit = 12, OutfitColor = 7, OutfitColor2 = 3, OutfitColor3 = 3 },
                Umbrella = "e8883c", WinterHat = "aviator_cap", SummerHat = "propeller_cap",
                Cunning = 85,
                Personality = "Quick, curious, talks with both hands, forgets to eat, cheerful about explosions, fiercely protective of inventions.",
                Backstory = "Thrown out of three steam guilds for improving things that were not broken. The valley has no guild, and something old and brass underneath it.",
                Story = "Three steam guilds threw me out for improving things that were not broken. This valley has no guild. It is wonderful.",
                Offers = "Kegs, jars, presses, looms and bee houses that turn harvests into fine goods, and new machines built from the old makers' designs.",
                Craft = "Machine", Lesson = "machines that do the work for you",
                Loved = ["old_compass", "cloth", "iron_bar"], Liked = ["copper_bar", "honey", "topaz", "ale", "fossil", "star_shard", "coal", "angora_cloth", "truffle_oil", "alpaca_cloth", "cheese_souffle", "truffle_fries", "brass_cog", "coil_spring", "aether_cell", "logic_drum", "windup_dancer"], Disliked = ["fiber", "old_boot", "tin_can", "seaweed"],
                Stock = [Sells("copper_bar", 150), Sells("coal", 45), Sells("preserves_jar", 900), Sells("keg", 1200, 3), Sells("grandfather_clock", 900)],
                Room = new() { Wall = "wall_brick", Floor = "floor_check", Rug = "teal" },
                Furniture = ["workbench", "jelly_lamp", "recycling_machine", "lava_lamp", "music_box", "crate"],
                Lines = ["Do not touch the lever. Any of the levers.", "Fermentation is just machinery that is very small.", "I slept! On a chair, but I slept.", "Everything is a prototype if you are brave enough.", "Have you seen a starburst poppy? It looks like my last experiment, only on purpose.", "Brass that old and not a speck of green on it. The Aurel knew something, and I want it.", "If it makes a noise, it is working. If it makes a different noise, it is working differently.", "I wrote notes on the back of my hand and then washed my hands. Lesson learned. Lessons, plural.", "Ask me how a thing works and be prepared to sit down. Preferably on something that is not a prototype.", "That clanking is normal. The silence after it is not.", "If I take it apart and it still works, I have learned nothing. If it does not, I have learned everything.", "Springs are only energy with a plan. Gears are only springs with friends.", "Do not worry about the smoke. Worry when it stops. That means it has finished thinking."],
                Bloom = "star_poppy",
                SeasonLines =
                [
                    new(Season.Spring, "Spring damp is terrible for contraptions. Wonderful for ideas."),
                    new(Season.Summer, "Everything overheats in summer. Including me."),
                    new(Season.Fall, "Fall, when every keg in the valley wants attention at once."),
                    new(Season.Winter, "Cold metal sticks to your fingers. I keep relearning this."),
                    new(Season.Summer, "Summer, and there is not a breath of wind. I stand and whistle at the sky, in case it is a matter of manners."),
                    new(Season.Winter, "Winter. I wear three pairs of gloves and still lose every screw."),
                    new(Season.Spring, "Spring! The workshop smells of oil and thaw. Everything is expanding and some of it is on purpose."),
                    new(Season.Fall, "Fall. The wind whistles in the vents like it wants to be hired."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "taking a clock apart"),
                    new(DayPhase.Afternoon, "market", "hunting for spare parts at the market"),
                    new(DayPhase.Afternoon, "well", "testing a pump at the well"),
                    new(DayPhase.Evening, "plaza", "showing off an invention"),
                    new(DayPhase.Evening, "home", "tinkering and forgetting to eat"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! I may have forgotten breakfast. Again. Do you have a biscuit?"),
                    new(DayPhase.Afternoon, "Afternoon! Only one small explosion so far. That counts as a quiet day."),
                    new(DayPhase.Evening, "Evening! Is it evening? I have been so busy. Oh, good, it is."),
                    new(DayPhase.Morning, "Morning! I stayed up to finish something. It is not finished. It is very close to finished."),
                    new(DayPhase.Afternoon, "Afternoon! I have a theory. It involves a pulley. Do not stand under it."),
                    new(DayPhase.Evening, "Evening! The gadget is ticking nicely. I would say it is happy, but I would be projecting."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 26,
                Presents = [new("keg", 1), new("tapper", 2), new("seed_maker", 2)],
                PostThanks = "PARCEL! I took the wrapping apart to see how you folded it, then saw what was inside and forgot all about folding. Brilliant. Just brilliant.",
            },
            new()
            {
                Id = "wren", Name = "Wren", Role = "Kennel Keeper",
                Look = new() { Body = BodyType.Feminine, Skin = 3, Hair = 13, HairColor = 2, Eyes = 3, Outfit = 10, OutfitColor = 21, OutfitColor2 = 0, OutfitColor3 = 20 },
                WinterHat = "ear_band",
                Cunning = 60,
                Personality = "Calm, frank, better with animals than people, keeps treats in every pocket, laughs suddenly and loudly.",
                Backstory = "Trained messenger dogs for the post until the post stopped using them, and brought the last litter along.",
                Story = "I trained messenger dogs for the post, until the post stopped using them. I brought the last litter with me.",
                Offers = "Dogs, cats, rabbits, a parrot, a turtle and a hedgehog for the farm, and everything they need.",
                Craft = "Hearth", Lesson = "a dish from the old country",
                ArrivalCondition = "5 animal goods collected.",
                Loved = ["borscht", "large_egg", "edelweiss", "cheese_pierogi"], Liked = ["forager_plate", "egg", "milk", "bone", "bread", "carrot_cake", "maple_syrup", "quail_egg", "lemon_tart", "goose_egg", "yak_milk", "raspberry", "asparagus_soup", "turkey_egg", "honey_cake", "drift_down", "potato_dumplings", "rye_kvass"], Disliked = ["coal", "pufferfish"],
                Stock = [Sells("hay", 12), Sells("toy_ball", 40), Sells("signpost", 30), Sells("hay_bale", 55), Sells("health_potion", 140)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_birch", Rug = "ochre" },
                Furniture = ["chest", "hay_bale", "wooden_bucket", "armchair", "potted_fern", "log_stool"],
                Lines = ["Sit. Not you. Well, you can too.", "A dog knows who is lonely. Pay attention to where it lies down.", "The cat says you are acceptable. High praise.", "Pet them every day. They count.", "Pansies have little faces. Anything with a little face is welcome in my house.", "Dogs do not lie. It is the most restful thing about them.", "The puppy chewed my boot. I thanked him. He was so proud that I am buying new boots.", "If an animal does not like you, it is not personal. It is data.", "I trust any person who gets down to a dog's level. I do not need to know anything else.", "A good day is one where nobody got bitten, and nobody was thought a fool for hoping.", "I do not talk to the animals. I only sit nearby until they decide I am furniture.", "Every dog I have known has taught me one thing, and the thing is always patience."],
                Bloom = "pansy",
                SeasonLines =
                [
                    new(Season.Spring, "Spring is shedding season. There is fur in my tea."),
                    new(Season.Summer, "Hot days, shady floors. The dogs have the right idea."),
                    new(Season.Fall, "Fall makes every animal hungry and a bit philosophical."),
                    new(Season.Winter, "In winter they all pile on the bed, and I sleep on the edge. Happily."),
                    new(Season.Spring, "Spring, and every litter in the valley arrives at once. I stop sleeping on principle."),
                    new(Season.Summer, "Summer, and the pond belongs to the dogs. Everyone else may watch from the grass."),
                    new(Season.Fall, "Fall. The dogs love the leaves and I love the dogs loving the leaves."),
                    new(Season.Winter, "Winter, and the kennel smells of straw and warm fur. I do not own a better perfume."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "ranch", "walking the dogs at the ranch"),
                    new(DayPhase.Afternoon, "farm", "exercising the dogs along the farm path"),
                    new(DayPhase.Afternoon, "forest_edge", "letting the dogs run at the forest edge"),
                    new(DayPhase.Evening, "pond", "sitting by the pond with a sleepy dog"),
                    new(DayPhase.Evening, "home", "brushing a drowsy dog"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The dogs have been up for hours. I envy them."),
                    new(DayPhase.Afternoon, "Afternoon. Everyone is fed and brushed. Stay and watch them be adorable."),
                    new(DayPhase.Evening, "Evening. They settle fast after dusk. I wish I did."),
                    new(DayPhase.Morning, "Morning. The dogs are already up. I was told, loudly."),
                    new(DayPhase.Afternoon, "Afternoon. Everything is napping. I am considering it, too."),
                    new(DayPhase.Evening, "Evening. Last walk, last biscuit, last scratch behind the ears. The routine is the point."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 11,
                Presents = [new("hay", 15), new("health_potion", 3), new("carrot_cake", 3)],
                PostThanks = "it came. I laughed so suddenly the dogs barked. That is high praise from both of us.",
            },
            new()
            {
                Id = "orrin", Name = "Orrin", Role = "Stonemason",
                Look = new() { Body = BodyType.Masculine, Skin = 5, Hair = 1, HairColor = 10, Eyes = 3, Beard = 2, Outfit = 14, OutfitChoices = new("1"), OutfitColor = 18, OutfitColor2 = 0, OutfitColor3 = 3 },
                WinterHat = "knit_cap", SummerHat = "lamp_helmet",
                Personality = "Old, wry, unhurried, taps every stone he passes, full of mountain sayings he may be inventing.",
                Backstory = "Built the pass road over the highlands forty years ago, and watched the rockfall close it. He wants to walk it once more.",
                Story = "I built the pass road over the highlands forty years ago, and watched the rockfall close it. I would like to walk it once more.",
                Offers = "The way up to the highlands, digging out the caravan road to the desert, geode cracking and hearty mountain cooking.",
                Craft = "Highland", Lesson = "sturdy things out of stone and iron",
                ArrivalCondition = "Mine floor 8 reached.",
                Loved = ["grilled_char", "emerald", "gold_bar"], Liked = ["mushroom_skewers", "forager_plate", "stone", "iron_bar", "kale_soup", "ale", "onion", "edelweiss", "cloudberry_jam", "rye_bread", "yam", "obsidian", "turnip", "turnip_stew", "yak_cheese", "butter_tea", "ice_pear_compote"], Disliked = ["daffodil", "jam_strawberry", "bat_wing"],
                Stock = [Sells("stone", 18), Sells("geode", 180), Sells("iron_ore", 55), Sells("path_stone", 6), Sells("gravel_path", 6), Sells("stone_wall", 12), Sells("bomb", 55), Sells("banner", 150)],
                Room = new() { Wall = "wall_brick", Floor = "floor_slate", Rug = "teal" },
                Furniture = ["kiln", "garden_urn", "sundial", "clay_pot", "stone_lantern", "crate"],
                Lines = ["Stone remembers every boot. Mind yours.", "Weather coming. My knee has opinions.", "Hand me a geode and twenty-five coins, and we shall see what the mountain hid.", "Forty years ago I laid that road. Badly, in places.", "Snow flowers in a jar. My wife used to do that. Said the mountain could come indoors for once.", "The old makers dug straighter than I ever did. Annoying of them.", "As my father said, or possibly I did: a wall is a conversation between stones.", "The mountain is patient. It is also, I admit, slow to forgive.", "I knocked on that boulder and it knocked back. Wind, probably.", "Young people hurry. Stone is not impressed. Neither am I, but I am more polite about it.", "Every cliff face tells a story. Most of them are about falling, and the better ones about not.", "I have never trusted a rock that was not at least a little bit rude.", "A good miner is mostly a good listener with a hammer."],
                Bloom = "snow_flower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring frost splits stone. Saves me the trouble."),
                    new(Season.Summer, "Summer stone is warm enough to nap on. I have tested this."),
                    new(Season.Fall, "Fall is for laying walls before the ground turns hard."),
                    new(Season.Winter, "Winter. The mountain sleeps, and snores in rockfalls."),
                    new(Season.Spring, "Spring melt finds every crack I ever missed. A fine teacher."),
                    new(Season.Fall, "Fall. A cold chisel and a warm sleeve. I have never wanted anything else."),
                    new(Season.Summer, "Summer. The stone is warm to the touch. It feels like holding a hand that has done a lot of work."),
                    new(Season.Winter, "Winter. The mountain sleeps and I keep the lamp lit so it knows somebody is minding it."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "mine_entrance", "tapping the stone at the mine entrance"),
                    new(DayPhase.Afternoon, "work", "dressing stone in his yard"),
                    new(DayPhase.Afternoon, "plaza", "tapping the paving on the plaza"),
                    new(DayPhase.Evening, "tavern", "grumbling cheerfully about roads"),
                    new(DayPhase.Evening, "home", "dozing in his chair"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Stone is coldest at first light. So am I, until the tea."),
                    new(DayPhase.Afternoon, "Afternoon. The rocks and I are both properly awake at last. A good time to be old."),
                    new(DayPhase.Evening, "Evening. A day's work, a rock well placed. That is plenty."),
                    new(DayPhase.Morning, "Morning. The mountain is awake. I can hear it stretching."),
                    new(DayPhase.Afternoon, "Afternoon. My back says rest. My pick says one more swing. I am a diplomat."),
                    new(DayPhase.Evening, "Evening. The tunnel will keep. So will I, with a hot cup and a good chair."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 16,
                Presents = [new("geode", 3), new("bomb", 5), new("emerald", 2)],
                PostThanks = "as we say on the mountain, a gift that walks to your door has good legs. We may not say that. We do now.",
            },
            new()
            {
                Id = "samira", Name = "Samira", Role = "Caravan Master",
                Look = new() { Body = BodyType.Feminine, Skin = 6, Hair = 15, HairColor = 0, Eyes = 1, Outfit = 16, OutfitColor = 10, OutfitColor2 = 17, OutfitColor3 = 18 },
                Umbrella = "a83c6a", SummerHat = "silk_turban",
                Personality = "Sharp, warm, well traveled, teases the people she likes, keeps exact accounts, haggles for sport and misses the open road.",
                Backstory = "Led caravans across the dunes for twenty years until the sand buried the road. With it open again she has halted here, and is not sure for how long.",
                Story = "I led caravans across the dunes for twenty years, until the sand buried the road. Now I have halted here. For how long, I could not say.",
                Offers = "Desert coffee, roses, coconuts and cloth, and caravans sent out to trade far places.",
                Craft = "Desert", Lesson = "dishes and cloth from far countries",
                ArrivalCondition = "Buried caravan road cleared.",
                Loved = ["desert_rose", "sunfruit", "coffee_cup", "black_pearl", "saffron", "saffron_pilaf"], Liked = ["cactus_fruit", "cactus_salad", "coconut", "coffee", "cloth", "fig", "fig_tart", "maple_syrup", "honey", "silver_ring", "ancient_coin", "old_compass", "sunfruit_tart", "banana", "pineapple_rice", "blue_morpho", "alpaca_cloth", "olive", "green_tea", "rice_cakes", "coconut_curry", "mango_lassi"], Disliked = ["old_boot", "tin_can", "slime_gel", "seaweed"],
                Stock = [Sells("coffee_cup", 320), Sells("coconut", 140), Sells("desert_rose", 280), Sells("cloth", 750)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_terracotta", Rug = "plum" },
                Furniture = ["carved_screen", "chest", "brass_lamp", "clay_pot", "crate", "barrel"],
                Lines = ["I counted your rows from the road. Professionally. You're welcome.", "The wind's from the south. Somewhere down there a camel is complaining.", "Never buy the first price. Except mine. Mine is lovely.", "Sit still long enough and you start naming the hills. Dreadful habit.", "A desert rose standing on a table. That would be home, two weeks' ride from here.", "I once sold sand to a man standing in a desert. He thanked me. He wanted the good sand.", "A bargain is a conversation with a ribbon on it.", "You are doing well. Do not let it go to your head. Let it go to your purse.", "Somewhere on the road a wheel is squeaking and nobody has the courage to say so. I miss it.", "Every road leads somewhere. The good ones lead somewhere with tea.", "Always carry a little of the last place with you. It makes the next one feel less like a stranger.", "A fair price is one both people complain about. Then they shake hands and smile, which is the point."],
                Bloom = "desert_rose",
                SeasonLines =
                [
                    new(Season.Spring, "Spring roads are all mud. Wagons hate mud. I hate wagons in mud."),
                    new(Season.Summer, "This you call summer? Adorable."),
                    new(Season.Fall, "Fall is when every market pays properly. Sell now."),
                    new(Season.Winter, "Cold nights I knew from the desert. Cold days are just rude."),
                    new(Season.Summer, "Summer. The desert taught me to rest at noon, and nobody here will let me."),
                    new(Season.Winter, "Winter trade is slow. I spend it reading old receipts and feeling smug."),
                    new(Season.Spring, "Spring. The caravan routes wake up and I feel it in my feet, like an old song."),
                    new(Season.Fall, "Fall is the buying season. Everyone is stocking up and pretending they are not nervous."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "market", "setting out the caravan stalls"),
                    new(DayPhase.Afternoon, "work", "keeping the accounts"),
                    new(DayPhase.Afternoon, "market", "haggling for sport"),
                    new(DayPhase.Evening, "river_path", "looking down the road"),
                    new(DayPhase.Evening, "plaza", "telling road stories"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! Early buyers get the early prices. Which are the same. But you feel better."),
                    new(DayPhase.Afternoon, "Afternoon! The road is quiet, which means someone is about to need something."),
                    new(DayPhase.Evening, "Evening. Lamplight makes my wares look twice as costly. Nice trick."),
                    new(DayPhase.Morning, "Morning. The stall is up, the tea is hot and the scales are honest. Mostly."),
                    new(DayPhase.Afternoon, "Afternoon. The heat is a good excuse for a long chat. Sit, and do not touch the saffron."),
                    new(DayPhase.Evening, "Evening. The lanterns are lit. Haggling is gentler by lamplight, I find."),
                ],
                BirthSeason = Season.Summer,
                BirthDay = 12,
                Presents = [new("coffee_cup", 3), new("sunfruit_seeds", 6), new("diamond", 1)],
                PostThanks = "I have opened parcels in a dozen ports and seldom one so well judged. I have entered it in my accounts under debts, and I pay those.",
            },
            new()
            {
                Id = "ione", Name = "Ione", Role = "Astronomer",
                Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 9, HairChoices = new("2"), HairColor = 12, HairAccent = 0, Eyes = 4, Outfit = 15, OutfitChoices = new("1"), OutfitColor = 13, OutfitColor2 = 0, OutfitColor3 = 3 },
                Umbrella = "5a4aa8", WinterHat = "stargazer_hat",
                Cunning = 92,
                Personality = "Quiet, exact, wakes at noon, dryly funny, speaks of stars as neighbors with habits, forgets which day it is but never which phase the moon is in.",
                Backstory = "Read the sky for a city court until its lamps drowned the stars, and left a sister, Calla, behind there. A letter from Cassius said the valley's nights are still dark, and that was enough.",
                Story = "I read the sky for a city court until its lamps drowned the stars. Cassius wrote that your nights are still dark, and that was enough.",
                Offers = "Word of what the sky will bring tomorrow, star shards, telescopes and lamps and rings made from fallen stars.",
                Craft = "Starlight", Lesson = "things that watch the sky",
                ArrivalCondition = "Grown into a village.",
                Loved = ["star_shard", "cloud_amber", "rune_tablet", "green_tea", "tea_set"], Liked = ["crystal", "coffee_cup", "lavender", "lavender_honey", "glowcap", "snow_flower", "firefly", "atlas_moth", "star_ring", "pansy", "moon_aster", "coconut_macaroon", "moon_milk"], Disliked = ["old_boot", "tin_can", "slime_gel", "coal"],
                Stock = [Sells("star_shard", 450), Sells("star_lamp", 900), Sells("telescope", 1200), Sells("kite", 90)],
                Room = new() { Wall = "wall_stripes", Floor = "floor_walnut", Rug = "blue" },
                Furniture = ["telescope", "bookshelf", "globe", "star_lamp", "armchair", "brass_lamp"],
                Lines = ["I keep strange hours. Either you are on time or I am off it. One of those.", "Look up tonight. Nobody does, and it's free.", "The moon keeps worse hours than I do. Plan your arguments accordingly.", "I charted a new smudge. It was on the lens.", "An ice bloom looks like something that fell and decided to stay. I would watch one for hours.", "I have named three stars after people in this valley. One of them is faint. I will not say whose.", "A clear sky is only a very patient audience.", "I owe the moon an apology. I intend to deliver it in person, at an hour that suits her.", "The calendar says one thing and the sky another. I side with the sky, and I am late for everything.", "There is a star I cannot see from here. I think of it sometimes, the way you think of someone who owes you a letter.", "Daylight is only a very bright curtain. I do not mind it, but I do not trust it.", "I measure time in orbits. It makes lateness feel cosmic."],
                Bloom = "ice_bloom",
                SeasonLines =
                [
                    new(Season.Spring, "Spring skies are restless. Clouds with no manners."),
                    new(Season.Summer, "Short nights in summer. I ration them."),
                    new(Season.Fall, "Fall air is clear as a lens. Stay up with me."),
                    new(Season.Winter, "Winter has the best stars and the worst toes."),
                    new(Season.Spring, "Spring haze blurs the far stars. I forgive it. It does the same to my handwriting."),
                    new(Season.Winter, "Winter, and the cold gets into the telescope. I breathe on the brass to keep it company."),
                    new(Season.Fall, "Fall nights are clear and cold, and the sky puts on its good clothes. I dress accordingly."),
                    new(Season.Summer, "Summer. The nights are short and crowded. I have to squint to make room for the stars."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "home", "sleeping in"),
                    new(DayPhase.Afternoon, "work", "charting the day's sky"),
                    new(DayPhase.Afternoon, "well", "squinting at the sun"),
                    new(DayPhase.Evening, "mine_entrance", "stargazing from the north rise"),
                    new(DayPhase.Evening, "home", "logging the night's charts"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning? Hm. Is it? Do not tell the stars, they will think I am being conventional."),
                    new(DayPhase.Afternoon, "Good afternoon. The sun is up, and so am I. Do not make a fuss."),
                    new(DayPhase.Evening, "Evening at last. Come, the sky is about to start."),
                    new(DayPhase.Morning, "Morning. I have not slept. This is a good time of day to say so."),
                    new(DayPhase.Afternoon, "Afternoon. I have just woken up. Please speak slowly and do not ask the date."),
                    new(DayPhase.Evening, "Evening. The first star is out. Do say hello, it likes the attention."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 9,
                Presents = [new("star_shard", 2), new("star_lamp", 1), new("star_ring", 1)],
                PostThanks = "your parcel arrived at dawn, which is my bedtime, and I stayed up to look at it. The stars can wait an hour.",
            },
            new()
            {
                Id = "lark", Name = "Lark", Role = "Minstrel",
                Look = new() { Body = BodyType.Masculine, Skin = 8, Hair = 17, HairColor = 0, Eyes = 3, Outfit = 4, OutfitColor = 15, OutfitColor2 = 0, OutfitColor3 = 13 },
                WinterHat = "minstrel_cap",
                Cunning = 55,
                Personality = "Bright and theatrical, quick to rhyme and quicker to apologize for it, remembers every tune and no names, goes quiet and plain when a song is really meant.",
                Backstory = "Played inns and weddings down every road for nine years and never stayed past the last verse. Heard that this valley still sings at its festivals, and came to see whether a song can have a home.",
                Story = "Nine years I played inns and weddings and never stayed past the last verse. I heard this valley still sings. Maybe a song can have a home.",
                Offers = "Songs that carry you home, quicken your step, water the fields, lull monsters, call the animals and bring rain, as well as instruments, music boxes and wind chimes.",
                Craft = "Music", Lesson = "things that make music",
                ArrivalCondition = "Tavern built.",
                Loved = ["maple_candy", "peach", "lavender_honey"], Liked = ["honey", "cherry", "apple", "rosehip", "elderflower_cordial", "poached_pear", "blossom_honey", "lemonade", "green_tea", "berry_tart", "cricket", "shell", "tulip", "firefly", "maple_syrup", "wool", "maple_custard", "cloudberry_crepes", "skyberry_tart"], Disliked = ["coal", "old_boot", "tin_can", "slime_gel"],
                Stock = [Sells("music_stand", 150), Sells("lute", 600), Sells("music_box", 900), Sells("harp", 1800)],
                Room = new() { Wall = "wall_roses", Floor = "floor_birch", Rug = "plum" },
                Furniture = ["piano", "harp", "music_stand", "hand_drum", "lute", "armchair"],
                Lines = ["There's a song in that watering can. A short one. Mostly drips.", "There is a tune in that gate hinge. A short one. Mostly squeak.", "I've been trying to rhyme Fernhollow all week. Swallow is the best I have, and it is not very good.", "Hum with me. Nobody's listening. Well, the hens.", "Asters! Little stars on stems. Put some in a jar and I will write it a song.", "I tried writing an ode to the well. It ran dry after two verses.", "Every door in this valley has its own squeak, and I have learned them all. That is how I know who is home.", "If you hear me humming, do not hum back. I am working. If you hum back, I will have to work with you.", "A song is only a conversation that has agreed on a tune.", "Every morning is a first verse. I hope I get to the chorus before the hens interrupt.", "I have a tune for rain, a tune for wind and a tune for when the pie is late. The last is the saddest.", "A silence is just a very long rest. I have written seven songs about it, and all of them are very quiet."],
                Bloom = "aster",
                SeasonLines =
                [
                    new(Season.Spring, "Spring songs write themselves. Badly, but by themselves."),
                    new(Season.Summer, "Summer is all choruses. Everybody knows the words."),
                    new(Season.Fall, "Fall wants a slow tune in a low key."),
                    new(Season.Winter, "Winter is for rounds by the fire. You take the second part."),
                    new(Season.Spring, "Spring is for love songs and lost sheep. I write them in the same notebook, and it confuses everyone."),
                    new(Season.Fall, "I have never found a rhyme for harvest, so I sing it very fast."),
                    new(Season.Summer, "Summer! The crickets are the best band in the valley and they work for free."),
                    new(Season.Winter, "Winter, and the snow muffles everything but the songs. I take that as a compliment."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "plaza", "practicing scales on the plaza"),
                    new(DayPhase.Afternoon, "market", "busking at the market"),
                    new(DayPhase.Afternoon, "pond", "composing by the pond"),
                    new(DayPhase.Evening, "tavern", "playing for the supper crowd"),
                    new(DayPhase.Evening, "home", "humming a half-finished tune"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Good morning, you! Tum-ti-tum. No, it's gone. Good morning anyway."),
                    new(DayPhase.Afternoon, "Afternoon! I have a verse about it, but it only rhymes with brown."),
                    new(DayPhase.Evening, "Evening! A song for the dusk, if you can wait while I find the first line."),
                    new(DayPhase.Morning, "Good morning! I woke up with a melody. It has gone. Do you have it?"),
                    new(DayPhase.Afternoon, "Afternoon! I am rehearsing. Pretend to be a very small audience."),
                    new(DayPhase.Evening, "Evening! The lanterns are lit and the world has the right amount of hush."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 18,
                Presents = [new("maple_candy", 3), new("wind_chime", 1), new("harp", 1)],
                PostThanks = "a parcel, a parcel, so bright on my sill, I rhymed it at breakfast and rhyme of it still. Sorry. I love it. Plainly: I love it.",
            },
            new()
            {
                Id = "odile", Name = "Odile", Role = "Alchemist",
                Look = new() { Body = BodyType.Feminine, Skin = 2, Hair = 13, HairColor = 15, Eyes = 3, Outfit = 6, OutfitColor = 9, OutfitColor2 = 3, OutfitColor3 = 3 },
                Umbrella = "7a3e8e", WinterHat = "singed_cap",
                Cunning = 90,
                Personality = "Eager, exact and cheerfully reckless, eyebrows forever singed, counts everything in drops and heartbeats, calls no result a failure, only a result, and cannot abide waiting for a pot to boil.",
                Backstory = "Studied at a great apothecary's until a third small fire ended it, then wrote to Elowen for years about the valley's odd growths. Came to find out what happens when they are boiled together.",
                Story = "I studied at a great apothecary's until a third small fire ended that. Elowen's letters about your odd growths did the rest.",
                Offers = "The cauldron, in which two or three things from field, wood and monster become brews with strange gifts, and clues to the mixes nobody has found yet.",
                Craft = "Slime", Lesson = "odd things out of slime and jelly",
                ArrivalCondition = "Mine floor 6 reached.",
                Loved = ["wisp_dust", "toad_skin", "ruby", "prism_jelly"], Liked = ["water_lily", "slime_gel", "dew_jelly", "ember_jelly", "magma_jelly", "amber_jelly", "violet_jelly", "pearl_jelly", "bat_wing", "bone", "glowcap", "amethyst", "topaz", "emerald", "sulfur", "glow_jelly", "coffee_cup", "lotus", "geode"], Disliked = ["bread", "salad", "old_boot", "tin_can"],
                Stock = [Sells("cauldron", 700), Sells("slime_jar", 120), Sells("slime_gel", 40), Sells("bat_wing", 70), Sells("bone", 80)],
                Room = new() { Wall = "wall_panels", Floor = "floor_slate", Rug = "plum" },
                Furniture = ["cauldron", "bookshelf", "lava_lamp", "cask", "mushroom_log", "potted_fern"],
                Lines = ["Don't be alarmed, that color is intentional.", "Three hundred and eleven drops. I lost count at three hundred and twelve.", "Never taste anything of mine that is still moving.", "Two ordinary things in one pot can be something else entirely. Try it!", "A dusk sunflower turns colors no dye of mine can manage. Stand one in a vase where I can scowl at it.", "My eyebrows are a rumor. Do not go looking for them.", "Add it slowly, stir it gently and stand very far away. That is the entire method.", "The pot is not stalling. It is being thoughtful. I will not rush it.", "If it fizzes, I note it. If it screams, I note it louder.", "I have only ever blown up the same room twice. By my standards, that is discipline.", "If a mixture turns green, it is thinking. If it turns purple, it has made up its mind.", "Label everything. I have learned this the hard way, and the hard way has learned it back."],
                Bloom = "dusk_sunflower",
                SeasonLines =
                [
                    new(Season.Spring, "Spring water has a different boiling temper. I am charting it."),
                    new(Season.Summer, "In summer my mixtures ferment before I ask them to."),
                    new(Season.Fall, "Fall fungi! Everything interesting is on the ground."),
                    new(Season.Winter, "Winter windows stay shut, so the singeing lingers. Apologies."),
                    new(Season.Summer, "Summer heat helps with distilling and hurts with everything else. I keep a wet cloth on my head and a dry one on my notes."),
                    new(Season.Winter, "Winter, and the flasks run cold. I breathe on them like a hen until the stuff inside agrees to move."),
                    new(Season.Spring, "Spring. Every herb is out of bed at once and I have run out of jars."),
                    new(Season.Fall, "Fall. Root, berry, fungus and bark: the pot has never been so well fed."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "river_path", "collecting river clay and reeds"),
                    new(DayPhase.Afternoon, "work", "boiling something that should not be boiled"),
                    new(DayPhase.Afternoon, "forest_edge", "scraping moss off an old log"),
                    new(DayPhase.Evening, "well", "washing flasks at the well"),
                    new(DayPhase.Evening, "home", "labeling results in tiny writing"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! Nothing has exploded yet. That is a data point."),
                    new(DayPhase.Afternoon, "Afternoon! Three results so far. None of them failures, only results."),
                    new(DayPhase.Evening, "Evening! The last flask is bubbling. Stand back a little. A little more."),
                    new(DayPhase.Morning, "Morning! Something bubbled all night. It looks pleased. Do not look at it directly."),
                    new(DayPhase.Afternoon, "Afternoon! A small experiment is underway. A very small one. Probably."),
                    new(DayPhase.Evening, "Evening! The shelves are tidy, the windows are open and the smell is mostly gone."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 13,
                Presents = [new("wellspring_cordial", 2), new("fortune_draught", 2), new("diamond", 1)],
                PostThanks = "result of opening your parcel: heart rate up by eleven beats, smile lasting well over a minute. An excellent result. Please repeat the experiment.",
            },
            new()
            {
                Id = "teasel", Name = "Teasel", Role = "Tailor",
                Look = new() { Body = BodyType.Masculine, Skin = 1, Hair = 7, HairColor = 13, Eyes = 1, Outfit = 8, OutfitChoices = new("1"), OutfitColor = 14, OutfitColor2 = 3, OutfitColor3 = 3 },
                Umbrella = "e87ca4", WinterHat = "tailor_cap",
                Personality = "Fussy, soft-spoken and secretly very kind, a tape round his neck and pins in his sleeve, measures everyone with a glance, apologizes to cloth before he cuts it, hums while he threads a needle and cannot let anyone walk past in gray by accident.",
                Backstory = "Cut and sewed for a grand city house until it began buying everything ready-made from a mill. Heard from Tamsin that a valley had looms and not a single tailor, and came to see who was wearing all that cloth.",
                Story = "I sewed for a grand city house until it took to buying everything ready-made. Tamsin said there were looms here and not one tailor.",
                Offers = "Dyes pressed from flowers, crops and wild plants, a dye vat, bolts of linen, woven rugs, flag garlands, pennants and dress forms, hats, and a sewing circle that takes a commission every week.",
                Craft = "Tailoring", Lesson = "clothes and things of cloth",
                ArrivalCondition = "3 lengths of cloth woven.",
                Loved = ["dye_crimson", "alpaca_cloth", "angora_cloth"], Liked = ["cloth", "wool", "fleece", "angora", "linen_bolt", "dye_indigo", "dye_gold", "dye_silver", "poppy", "aster", "pansy", "tulip", "green_tea", "carrot_cake"], Disliked = ["slime_gel", "old_boot", "tin_can", "coal"],
                Stock = [Sells("dye_vat", 700), Sells("linen_bolt", 90), Sells("woven_rug", 160), Sells("flag_garland", 140), Sells("pennant", 150), Sells("dress_form", 380)],
                Room = new() { Wall = "wall_roses", Floor = "floor_check", Rug = "teal" },
                Furniture = ["loom", "dress_form", "dye_vat", "armchair", "dress_form", "potted_fern"],
                Lines = ["Hold still. No, do not hold still on my account. I am only looking.", "That hem has been bothering me since Tuesday. Not yours. Somebody's.", "Gray is not a color. It is a shrug.", "I apologize to every length of cloth before I cut it. It is the least I can do.", "Saffron, standing in water, with all that purple and that red thread. Forgive me, I need a moment.", "Pins in the sleeve, tape round the neck, thimble on the thumb. I am armed against any hem.", "A button is a tiny decision. Choose it as carefully as you would choose a friend.", "I am not judging your coat. I am merely noticing it very thoroughly.", "Stripes must be argued with. Plaid must be reasoned with. Plain cloth only asks for kindness.", "A hem is a quiet promise. Nobody sees it, and everyone depends on it.", "Good thread is stronger than it looks. I have met people like that, and I try to dress them accordingly.", "I measure twice and apologize once. It is a fair ratio, I think."],
                Bloom = "saffron",
                SeasonLines =
                [
                    new(Season.Spring, "Spring linens. Pale, crisp, and ruined by noon."),
                    new(Season.Summer, "In summer I recommend hats, loudly, to the unhatted."),
                    new(Season.Fall, "Fall is the only season that dresses properly."),
                    new(Season.Winter, "Winter. Scarves. Finally, people listen."),
                    new(Season.Spring, "Spring is when everyone decides they own nothing to wear. I am happy to disagree."),
                    new(Season.Winter, "Winter wool, a good lining, and nobody will ever see how well it is sewn. That is what a lining is for."),
                    new(Season.Summer, "Summer. Linen, light and loose. I am delighted, and also slightly crumpled."),
                    new(Season.Fall, "Fall. Wool comes out, and so do my favorite buttons. Do stand up straight, thank you."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "cutting cloth"),
                    new(DayPhase.Afternoon, "market", "matching thread at the market"),
                    new(DayPhase.Afternoon, "plaza", "measuring passers-by with a glance"),
                    new(DayPhase.Evening, "well", "taking the air with a tape round his neck"),
                    new(DayPhase.Evening, "home", "sewing by lamplight"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Your collar has been bothering me since you walked up."),
                    new(DayPhase.Afternoon, "Afternoon. The light is excellent for judging a seam. Hold still."),
                    new(DayPhase.Evening, "Evening. In this light even gray looks forgivable. Almost."),
                    new(DayPhase.Morning, "Morning. The cloth is laid out and the light is good. A promising start."),
                    new(DayPhase.Afternoon, "Afternoon. Two pins on the floor and three in my sleeve. Do mind the floor."),
                    new(DayPhase.Evening, "Evening. Everything is pressed and folded. I could weep, and I may."),
                ],
                BirthSeason = Season.Fall,
                BirthDay = 2,
                Presents = [new("linen_bolt", 10), new("dye_indigo", 2), new("flag_garland", 2)],
                PostThanks = "such neat string on it! I measured the string. Then I saw what it held and had to sit down among the pins, which I do not recommend.",
            },
            new()
            {
                Id = "halvard", Name = "Halvard", Role = "Lighthouse Keeper",
                Look = new() { Body = BodyType.Masculine, Skin = 3, Hair = 2, HairColor = 12, Eyes = 4, Beard = 4, Outfit = 13, OutfitColor = 13, OutfitColor2 = 5, OutfitColor3 = 21 },
                Umbrella = "e8c83c", WinterHat = "keeper_cap",
                Personality = "Gruff, weathered and unhurried, speaks in short sentences with the sea in them, keeps time by the tides, trims every wick himself, is quietly proud of ships he has never met and a good deal gentler with strangers than he lets on.",
                Backstory = "Kept a northern light for thirty years until it was made to run itself and nobody needed him to stay up. Heard that a cliff above the valley's coast still had a tower and a dead lamp, and came to see it burn again.",
                Story = "I kept a northern light for thirty years, until they made it run itself. Then I heard of your tower and its dead lamp.",
                Offers = "Lamp oil, the keeping of the beacon on Gannet Head and the looking glass above it, sea boots and oilskin hats, and buoys, anchors, harbor lamps and starfish mobiles for a shore.",
                Craft = "Harbor", Lesson = "things for the harbor and the sea",
                ArrivalCondition = "Sea stair mended.",
                Loved = ["cod_stew", "moonstone", "lodestone", "lime_ceviche"], Liked = ["cod", "wrasse", "blenny", "samphire_salad", "samphire", "limpet", "gannet_egg", "sea_salt", "coal", "coffee_cup", "pearl", "shell", "smoked_cod", "snow_pea_stir_fry", "grouper_curry"], Disliked = ["slime_gel", "old_boot", "tin_can", "sap"],
                Stock = [Sells("lamp_oil", 30), Sells("sea_salt", 40), Sells("buoy", 80), Sells("anchor", 140), Sells("harbor_lamp", 220), Sells("paper_lantern", 40)],
                Room = new() { Wall = "wall_stripes", Floor = "floor_birch", Rug = "blue" },
                Furniture = ["ships_wheel", "harbor_lamp", "anchor", "buoy", "rocking_chair", "barrel"],
                Lines = ["Fog weather, says the left knee. The knee is not always right.", "A lamp that is not lit is only a very expensive lump of brass.", "Somewhere out there is a ship that is glad of the light and will never know whose.", "Two hundred and eleven steps. Do not ask me why I know.", "Sea thrift in a tin cup on the sill. That was all the garden a light ever had.", "Glass wants cleaning. Wick wants trimming. Sea wants nothing, and takes everything.", "I know the sound of every step on those stairs. Yours is new. I like it.", "Tide tables never lie. People do, but gently, and about the weather.", "A ship out there is steering by me. I try not to think of it. I fail, and I trim the wick.", "The sea has one trick and does it very well. The trick is being large.", "A light is only a promise made of fire. I keep it, or I do not sleep.", "I like a fog. It makes everyone equally lost, which is democratic."],
                Bloom = "sea_thrift",
                SeasonLines =
                [
                    new(Season.Spring, "Spring gales. The lamp earns its keep."),
                    new(Season.Summer, "Summer seas lie flat and pretend. I do not believe them."),
                    new(Season.Fall, "Fall brings the fog in by the armful."),
                    new(Season.Winter, "In winter the glass frosts inside. You scrape, or ships guess."),
                    new(Season.Spring, "Spring, and the gulls come back with their opinions. I let them stand on the rail."),
                    new(Season.Winter, "Winter is the long watch. Hot tea, cold glass, one steady beam."),
                    new(Season.Summer, "Summer. The sea lies flat and pretends it has never hurt anyone."),
                    new(Season.Fall, "Fall. The gales start leaning on the lamp-room glass. I lean back."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "pond", "reading the weather in the water"),
                    new(DayPhase.Afternoon, "plaza", "trading short sentences"),
                    new(DayPhase.Afternoon, "river_path", "walking the river path"),
                    new(DayPhase.Evening, "work", "trimming wicks"),
                    new(DayPhase.Evening, "home", "listening to the wind"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. Tide is turning. So is my tea."),
                    new(DayPhase.Afternoon, "Afternoon. Wind is backing round. Ships will be glad of it."),
                    new(DayPhase.Evening, "Evening. Wick is trimmed. Lamp is ready. Let the dark come."),
                    new(DayPhase.Morning, "Morning. Lamp out, glass wiped, kettle on. The order matters."),
                    new(DayPhase.Afternoon, "Afternoon. Gulls overhead. They are not subtle about lunch."),
                    new(DayPhase.Evening, "Evening. Light is lit. Somebody out there just breathed easier."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 20,
                Presents = [new("lamp_oil", 5), new("harbor_lamp", 1), new("moonstone", 1)],
                PostThanks = "parcel came on the morning tide. Good thing inside. Kept it by the lamp. That is all, and it is a lot.",
            },
            new()
            {
                Id = "yarrow", Name = "Yarrow", Role = "Bathhouse Keeper",
                Look = new() { Body = BodyType.Feminine, Skin = 1, Hair = 8, HairColor = 6, Eyes = 3, Outfit = 12, OutfitChoices = new("01"), OutfitColor = 11, OutfitColor2 = 10, OutfitColor3 = 19 },
                Umbrella = "6ab4d8", SummerHat = "bath_towel",
                Personality = "Soft-spoken, unhurried and warm as the water, always in the middle of folding a towel, believes most troubles dissolve in a hot soak and a sit-down, quietly stubborn about people resting, and a little shy about being thanked.",
                Backstory = "Kept a grand city bathhouse until every home had its own tub and the doors stayed shut. Heard of a hollow in the highlands where the ground steams and the water runs hot and for free, and came to keep it for anyone who wants an hour of quiet.",
                Story = "I kept a grand city bathhouse until every home had its own tub. Up in the hollow the water runs hot for free, so anyone can have an hour of quiet.",
                Offers = "The keeping of the Steaming Hollow's pools and bathhouse, steam vent cookers for onsen eggs and buns, wooden tubs, bamboo screens and buckets, bamboo hats and yuzu tea.",
                Craft = "Bathhouse", Lesson = "things for the bath and the steaming pot",
                ArrivalCondition = "Steaming rockfall cleared.",
                Loved = ["onsen_egg", "yuzu", "steam_fern"], Liked = ["steamed_bun", "yuzu_tea", "onsen_cress", "mineral_salts", "sulfur", "steam_loach", "copper_koi", "green_tea", "tea_set", "honey", "egg", "mint_herb", "snow_pea", "snow_pea_stir_fry", "roe_rolls", "dragon_tea", "lavender_soap"], Disliked = ["slime_gel", "old_boot", "tin_can", "coal"],
                Stock = [Sells("wooden_bucket", 20), Sells("bamboo_screen", 50), Sells("bath_tub", 200), Sells("steam_cooker", 420), Sells("mineral_salts", 50), Sells("onsen_egg", 120), Sells("steamed_bun", 150)],
                Room = new() { Wall = "wall_plaster", Floor = "floor_check", Rug = "teal" },
                Furniture = ["bamboo_screen", "bath_tub", "wooden_bucket", "potted_fern", "wooden_bucket", "bamboo_screen"],
                Lines = ["Shoulders down. There. That is where they live.", "The water is ready when you are. It is always ready when you are.", "A hot egg and a cold sky. That is all the philosophy I have ever needed.", "Mind the east pool. It is hotter than it looks, and so is the gossip.", "A lotus on the bathhouse step makes people lower their voices. A kind thing to have in a vase.", "Towels should be warm. Everything should be warm, but towels especially.", "Nobody has ever left a hot bath wishing they had been angrier.", "Thank you for coming by. Do not thank me back, I will get shy.", "A pot of tea after a soak is half the benefit, and I will not hear otherwise.", "Steam is only the water saying a long goodbye to the fire.", "Warm stone under your back and cold air on your face. That is the whole of a good day.", "I have not hurried in eleven years. I highly recommend it."],
                Bloom = "lotus",
                SeasonLines =
                [
                    new(Season.Spring, "Spring on warm water. Rain or not, I could watch it all morning."),
                    new(Season.Summer, "Even in summer, a warm soak. Trust me."),
                    new(Season.Fall, "Fall leaves land on the pools. I fish them out, slowly."),
                    new(Season.Winter, "Winter is our season. Steam, towels, no hurry."),
                    new(Season.Spring, "Spring melt comes down warm from the springs and cold from the hills. The pools sort it out between them."),
                    new(Season.Fall, "Fall, and the steam hangs over the water like a held breath. I fold towels quietly so as not to startle it."),
                    new(Season.Spring, "Spring. The steam hangs in the cool air like a held breath."),
                    new(Season.Summer, "Summer. The pools are quiet and the shade is very good. I am not complaining. I am drifting."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "work", "heating the bath water"),
                    new(DayPhase.Afternoon, "plaza", "folding towels on a plaza bench"),
                    new(DayPhase.Afternoon, "well", "drawing fresh water at the well"),
                    new(DayPhase.Evening, "pond", "resting her feet by the pond"),
                    new(DayPhase.Evening, "home", "soaking her own feet"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning. The first water of the day is always the softest."),
                    new(DayPhase.Afternoon, "Afternoon. Warm enough to rest, quiet enough to hear yourself think."),
                    new(DayPhase.Evening, "Evening. The steam is lovely this time of day. Sit. Breathe."),
                    new(DayPhase.Morning, "Morning. The water is warm and the towels are warmer. Come, as you are."),
                    new(DayPhase.Afternoon, "Afternoon. The pools are empty, and so, for a moment, is my mind. Wonderful."),
                    new(DayPhase.Evening, "Evening. Lanterns on the water. If you stay quiet you can hear the steam sigh."),
                ],
                BirthSeason = Season.Winter,
                BirthDay = 12,
                Presents = [new("onsen_egg", 6), new("mineral_salts", 8), new("bath_tub", 1)],
                PostThanks = "your parcel waited on a warm towel until I had a quiet moment. It was worth sitting down for. Come and soak whenever you like.",
            },
            new()
            {
                Id = "pell", Name = "Pell", Role = "Courier",
                Look = new() { Body = BodyType.Masculine, Skin = 5, Hair = 6, HairColor = 3, Eyes = 5, Outfit = 4, OutfitColor = 12, OutfitColor2 = 0, OutfitColor3 = 3 },
                WinterHat = "courier_cap", SummerHat = "courier_cap",
                Cunning = 50,
                Personality = "Brisk, cheerful and always a little out of breath, remembers every address and nobody's birthday but their own, talks in tidy postscripts, privately reads the postcards and pretends not to.",
                Backstory = "Carried the post between three cities until the pneumatic tubes were laid and the couriers were let go. Heard that a valley with no tubes and no road still needs someone to carry what matters, and walked in with a satchel on the first morning.",
                Story = "I carried the post between three cities until the tubes were laid. A valley with no tubes still needs someone to carry what matters, so I walked in with my satchel.",
                Offers = "Every letter that comes to you, presents posted to neighbors and cargo sent to other farmers with the morning post.",
                Craft = "Post", Lesson = "things for the road and the post",
                Loved = ["coffee_cup", "lemonade", "apricot_turnover", "travel_biscuits"], Liked = ["mint_tea", "green_tea", "honey", "cherry", "apple", "pear", "carrot", "salad", "tulip", "daffodil", "poppy", "courier_pasty"], Disliked = ["slime_gel", "old_boot", "tin_can"],
                Room = new() { Wall = "wall_plaster", Floor = "floor_walnut", Rug = "plum" },
                Furniture = ["barrel", "bookshelf", "potted_fern", "brass_lamp", "armchair", "wooden_bucket"],
                Lines = ["Letters first, then lunch. Lunch has never once complained.", "If it has an address, I will find it. If it hasn't, I will find that too.", "Mind the step. I have delivered to your step, and it is loose.", "A parcel in the morning, a reply by evening. That is the whole of civilization, really.", "Hand me what you want sent and tell me who it is for. I will do the rest.", "If a letter is late, it is not the letter's fault. It is the road. I have words with the road.", "P.S. I read nothing. P.P.S. Nothing interesting, anyway.", "Every envelope has a weight, and half of it is the writing. I always know which ones are love letters.", "I have walked this valley so often my boots know the way without me. I let them lead and think about lunch.", "Every door has a mood. The blue one sticks, the green one sulks, the red one is perfectly fine.", "I have delivered a letter to a man who was already reading it over my shoulder. We both pretended.", "A good delivery is one where nobody notices the delivering. I am a ghost with a satchel."],
                Bloom = "poppy",
                SeasonLines =
                [
                    new(Season.Spring, "Spring post is all seeds and apologies. Light, mostly."),
                    new(Season.Summer, "Summer is postcards. Everyone has been somewhere, and wants me to know."),
                    new(Season.Fall, "Fall post is heavy. Everyone is putting something by."),
                    new(Season.Winter, "Winter letters are thick and slow. I carry them next to my chest, for the warmth."),
                    new(Season.Spring, "Spring brings more letters from far away. People thaw, and then they write."),
                    new(Season.Summer, "Summer roads are dust and sunshine, and I whistle at every crossing."),
                    new(Season.Fall, "Fall. Leaves on every step and every letter sent late. I count it a team effort."),
                    new(Season.Winter, "Winter. Cold hands, warm letters. I stop at every stove on the route, for medical reasons."),
                ],
                Routine =
                [
                    new(DayPhase.Morning, "post", "sorting the morning post"),
                    new(DayPhase.Afternoon, "plaza", "calling out names on the plaza"),
                    new(DayPhase.Afternoon, "market", "checking the market for parcels"),
                    new(DayPhase.Evening, "post", "stamping the last of the day's letters"),
                    new(DayPhase.Evening, "home", "mending the satchel"),
                ],
                Greetings =
                [
                    new(DayPhase.Morning, "Morning! The post is sorted and the day is fresh. Anything for me to carry?"),
                    new(DayPhase.Afternoon, "Afternoon. I am between doorsteps, so you have my whole attention for a minute."),
                    new(DayPhase.Evening, "Evening. The last bag is stamped. If you have something to send, you caught me just in time."),
                    new(DayPhase.Morning, "Morning! The bag is full and so is my head. Both are heavy."),
                    new(DayPhase.Afternoon, "Afternoon! Half the route done and one letter left. It is addressed to a hen. I am serious."),
                    new(DayPhase.Evening, "Evening! Boots off, bag down. Do not ask me for anything until I have had tea."),
                ],
                BirthSeason = Season.Spring,
                BirthDay = 4,
                Presents = [new("coffee_cup", 3), new("lemonade", 4), new("flat_cap", 1)],
                PostThanks = "your parcel found me before I could find it, which has never happened. I shall not say how long I stood there holding it.",
            },
        ];
}

/// <summary>What can be said of an item, put together from the content.</summary>
internal static class CatalogExtensions
{
    extension(ICatalog catalog)
    {
        /// <summary>Gets where a recipe is made: bars at a furnace, food at a campfire and everything else at a workbench.</summary>
        /// <param name="recipe">The recipe.</param>
        /// <returns>The item of the station, which for a campfire stands for a fireplace as well.</returns>
        public string StationOf(RecipeInfo recipe)
            => recipe.Station is { } named ? named : recipe.Output.EndsWith("_bar", StringComparison.Ordinal) || recipe.Output is "brick" or "steel_plate" or "frost_plate" or "mythril_plate" ? "furnace" : catalog.Items[recipe.Output].Kind == ItemKind.Food ? "campfire" : "workbench";

        /// <summary>Describes an item for someone looking it over: its name, then what it is good for and what it is worth.</summary>
        /// <param name="item">The item.</param>
        /// <returns>The lines, the name first.</returns>
        public string Describe(string item)
        {
            ItemInfo info = catalog.Items[item];
            List<string> lines = [info.Name];
            string Turns(IReadOnlyList<Season> seasons) => seasons.Count == 4 ? "all year" : "in " + string.Join(" and ", seasons.Select(season => season.ToString().ToLowerInvariant()));

            if (info.Kind == ItemKind.Seed && item.EndsWith("_seeds", StringComparison.Ordinal) && catalog.Crops.TryGetValue(item[..^"_seeds".Length], out CropInfo? crop))
            {
                lines.Add($"Grows {Turns(crop.Seasons)}");
                lines.Add($"Ready in {crop.Days} days{(crop.Regrow > 0 ? $", again every {crop.Regrow} {(crop.Regrow == 1 ? "day" : "days")}" : "")}");
            }

            if (info.Kind == ItemKind.Sapling && catalog.Fruits.TryGetValue(item[..item.LastIndexOf('_')], out FruitInfo? fruit))
            {
                lines.Add($"Fruits {Turns(fruit.Seasons)}");
                lines.Add($"Grown in {fruit.Days} days");
            }

            if (catalog.Fish.FirstOrDefault(fish => fish.Id == item) is { } caught && item != "old_boot")
            {
                lines.Add($"Bites {Turns(caught.Seasons)}");
            }

            if (info.Fill > 0 || info.Health > 0)
            {
                lines.Add(string.Join(", ", new[] { info.Fill > 0 ? $"+{info.Fill} fill" : "", info.Health > 0 ? $"+{info.Health} health" : "" }.Where(part => part.Length > 0)));
            }

            if (info.Tier > 0)
            {
                lines.Add($"Day's meal, tier {new string('I', info.Tier)}");
            }

            lines.AddRange(catalog.Armed(item));

            foreach (MealBuff meal in info.Buffs)
            {
                lines.Add(meal.Telling);
            }

            if (item == "canvas")
            {
                lines.Add("For painting at an easel");
            }

            if (info.Kind == ItemKind.Painting)
            {
                lines.Add("Hang it indoors, or give it away");
            }

            if (info.Price > 0 && !info.IsAward && info.Kind != ItemKind.Tool)
            {
                lines.Add($"Base value {info.Price:N0}g");
            }

            return string.Join('\n', lines);
        }
    }
}
