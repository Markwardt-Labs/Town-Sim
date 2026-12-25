namespace Markwardt.TownSim;

/// <summary>The real rules of the game, wired as the container wires them.</summary>
internal sealed class TestServices
{
    /// <summary>Builds the object graph.</summary>
    public TestServices()
    {
        Planner = new DayPlanner(new Venues(Pathfinder));
        Generator = new(Catalog, new MapStitcher(Catalog, new MapGrower(Catalog)));
        Library = new Library(Skills);
        Pastimes = new Pastimes(Social);
        Machines = new Machines(Library);
        Wards = new Wards(Catalog);
        Combat = new Combat(Library, Movement, Skills, new EnemyMoves(Movement), Wards);
        Quarry = new Quarry(Skills, Library);
        Bombs = new Bombs(Quarry, Combat, Pastimes);
        Merchant = new Merchant(Pastimes);
        Cinema = new Cinema(Movement, Pathfinder, Skills);
        Settlement = new Settlement(Generator, Cinema);
        Economy = new Economy(Skills);
        Ranch = new Ranch(Movement, Skills, Library, Generator);
        Orchard = new Orchard(Skills);
        LanternNight = new LanternNight(Social);
        Festivals = new Festivals(Social, Combat, new AnglersCup(Social), LanternNight);
        Museum = new Museum(Social);
        Pages = new Pages();
        Painter = new CharacterPainter();
        Bottles = new Bottles();
        Lighthouse = new Lighthouse(Bottles);
        Bathhouse = new Bathhouse();
        Shoals = new Shoals(Skills);
        Fishing = new Fishing(Skills, Festivals, Pages, Bottles, Library, Shoals);
        Giants = new GiantCrops(Skills);
        Pets = new Pets(Movement, Combat, Generator, Social, Catalog, Settlement);
        Critters = new Critters(Skills);
        Archery = new Archery(Combat);
        Shrine = new Shrine(Skills);
        Errands = new Errands(Social, Cinema);
        Family = new Family();
        Hoards = new Hoards();
        Keepsakes = new Keepsakes(Pathfinder);
        Dash = new Dash();
        Show = new Show();
        Displays = new Displays();
        Alchemy = new Alchemy();
        Eating = new Eating(Library, Alchemy);
        Picnics = new Picnics(Eating, Social);
        Seating = new Seating(new Daydreams(Social), Picnics);
        Weaving = new Weaving();
        Volcano = new Volcano(Combat);
        Hutch = new Hutch(Movement, Skills, Combat);
        Arena = new Arena(Combat, Skills);
        Stand = new FarmStand(Merchant);
        Companions = new Companions(Movement, Combat, Machines, Skills);
        Provisions = new Provisions();
        Supper = new Supper(Social, Economy, Stand, Companions, Provisions);
        Birds = new Birds(Skills);
        Recital = new Recital(Social);
        Roasting = new Roasting(Social, Skills);
        Florist = new Florist(Social);
        Tabletop = new Tabletop(Social);
        Boating = new Boating(Movement);
        Wonders = new Wonders(Pathfinder);
        Landing = new Landing();
        Puzzles = new Puzzles(Landing);
        Challenges = new Challenges(Combat, Landing, Settlement);
        FloorEvents = new FloorEvents(Combat, Landing, Wards, Puzzles);
        Secrets = new Secrets(Landing);
        Troubles = new FarmTroubles();
        Encounters = new Encounters(Combat, Landing, Skills);
        Episodes = new Episodes(Combat, Landing);
        TownLife = new TownLife(Combat, new Spots(new VillagerChores()));
        Happenings = new Happenings(Combat, Landing, FloorEvents, Secrets, Encounters, Episodes, Puzzles, Challenges, TownLife);
        Easels = new Easels(Social);
        HideAndSeek = new HideAndSeek(Social);
        Post = new Post(Social);
        Inventions = new Inventions(Settlement, Social);
        Balloons = new Balloons();
        Skyward = new Skyward();
        Exposure = new Exposure(Movement, Wards, Eating);
        Sea = new Sea(Combat);
        Residents = new Residents();
        Civics = new Civics(Skills);
        Coop = new Coop(Eating, Social);
        Fleet = new Fleet(Settlement);
        Islands = new Islands(Generator, Combat, Settlement, Fleet, Sea);
        TidePools = new TidePools(Pathfinder, Skills);
        Actions = new Actions(Generator, Combat, Fishing, Settlement, Social, Skills, Ranch, Machines, Orchard, Festivals, Quarry, Bombs, Giants, Pets, Critters, Archery, Family, Pages, Hoards, Bottles, Keepsakes, Dash, Volcano, Displays, Alchemy, Hutch, Library, Arena, Pastimes, Birds, Supper, Weaving, Lighthouse, LanternNight, Bathhouse, Seating, Shoals, Errands, Eating, Picnics, Recital, Roasting, Tabletop, Boating, Wonders, Florist, Easels, HideAndSeek, Inventions, Skyward, TidePools, Happenings, Islands, Residents, Civics);
        Motors = new Motors(Movement, Actions, Combat);
        Travel = new Travel(Actions, Combat);
        Passages = new Passages();
        Waystones = new Waystones(Actions);
        Outstanding = new Outstanding(Errands, Settlement);
        Gossip = new Gossip();
        Bonds = new Bonds(Gossip);
        Timetable = new Timetable(Cinema, Gossip) { Enforced = false };
        Villagers = new VillagerLife(Pathfinder, Actions, Planner, new Spots(new VillagerChores()), Outstanding);
        Sewing = new SewingCircle(Social, Provisions);
        Expeditions = new Expeditions();
        Neighbors = new Neighbors();
        Sunpetals = new Sunpetals(Skills);
        Farmhands = new Farmhands();
        Crosses = new CrossBreeding();
        Sky = new Sky(Wonders);
        Songs = new Songs(Actions);
        Diving = new Diving(Combat);
        Days = new DayCycle(Settlement, Combat, Villagers, Actions, Ranch, Machines, Orchard, Festivals, Giants, Merchant, Pets, Family, Sewing, Farmhands, Expeditions, Sky, Companions, Crosses, Keepsakes, Diving, Volcano, Show, Hutch, Arena, Pastimes, Supper, Lighthouse, Wonders, Florist, HideAndSeek, Post, Inventions, Balloons, TidePools, Happenings, Islands, Troubles, Timetable, Bonds) { Pace = 0 };
        Director = new DirectorActions(Settlement, Combat, Festivals, Merchant, Provisions, Landing, Happenings, Bonds);
        Upgrade = new WorldUpgrade();
        Scripted = new ScriptedStoryteller(Director, Errands, Bonds);
        Digest = new WorldDigest(Settlement, Errands, Wards, Bonds, Timetable);
        Wire = new Wire(Json);
        Simulations = new ISimulation.Factory(Catalog, Generator, Movement, Actions, Combat, Fishing, Settlement, Social, Economy, Villagers, Days, Ranch, Museum, Festivals, Upgrade, Bombs, Achievements, Pets, Critters, Archery, Shrine, Skills, Errands, Sewing, Expeditions, Waystones, Neighbors, Sunpetals, Sky, Companions, Stand, Songs, Keepsakes, Diving, Dash, Volcano, Displays, Alchemy, Hutch, Arena, Supper, Birds, Weaving, Bathhouse, Seating, Shoals, Recital, Roasting, Tabletop, Boating, Wonders, Easels, HideAndSeek, Post, Pastimes, Inventions, Skyward, Motors, Balloons, Islands, Exposure, Fleet, Residents, Timetable, Bonds, Coop, Travel, Passages);
    }

    /// <summary>Gets the rumors going round the villagers.</summary>
    public Gossip Gossip { get; }

    /// <summary>Gets what the villagers are to one another.</summary>
    public Bonds Bonds { get; }

    /// <summary>Gets the hours of shops and the occasions of the day.</summary>
    public Timetable Timetable { get; }

    /// <summary>Gets what players do for one another.</summary>
    public Coop Coop { get; }

    /// <summary>Gets the ferries and caravans.</summary>
    public Travel Travel { get; }

    /// <summary>Gets what the seasons do to the ground.</summary>
    public Passages Passages { get; }

    /// <summary>Gets what villagers have outstanding with players.</summary>
    public Outstanding Outstanding { get; }

    /// <summary>Gets the hidden places of the wild country.</summary>
    public Secrets Secrets { get; }

    /// <summary>Gets what goes wrong in the fields.</summary>
    public FarmTroubles Troubles { get; }

    /// <summary>Gets the optional challenge areas.</summary>
    public Challenges Challenges { get; }

    /// <summary>Gets the puzzles of the dungeons and the wild.</summary>
    public Puzzles Puzzles { get; }

    /// <summary>Gets the rooms of the dungeon floors.</summary>
    public FloorEvents FloorEvents { get; }

    /// <summary>Gets where what turns up out of doors is put.</summary>
    public Landing Landing { get; }

    /// <summary>Gets the wayfarers of the open country.</summary>
    public Encounters Encounters { get; }

    /// <summary>Gets the events that run over several mornings.</summary>
    public Episodes Episodes { get; }

    /// <summary>Gets what turns up on random days.</summary>
    public Happenings Happenings { get; }

    public TownLife TownLife { get; }

    /// <summary>Gets hide and seek.</summary>
    public HideAndSeek HideAndSeek { get; }

    /// <summary>Gets the post.</summary>
    public Post Post { get; }

    /// <summary>Gets what can be come by.</summary>
    public Provisions Provisions { get; }

    /// <summary>Gets sitting down.</summary>
    public Seating Seating { get; }

    /// <summary>Gets eating.</summary>
    public Eating Eating { get; }

    /// <summary>Gets the music made on instruments.</summary>
    public Recital Recital { get; }

    /// <summary>Gets the arranging of flowers.</summary>
    public Florist Florist { get; }

    /// <summary>Gets the painting at easels.</summary>
    public Easels Easels { get; }

    /// <summary>Gets the toasting over fires.</summary>
    public Roasting Roasting { get; }

    /// <summary>Gets the table games.</summary>
    public Tabletop Tabletop { get; }

    /// <summary>Gets the rowing.</summary>
    public Boating Boating { get; }

    /// <summary>Gets the rules of the tide pools.</summary>
    public TidePools TidePools { get; }

    /// <summary>Gets the rules of passing sights.</summary>
    public Wonders Wonders { get; }

    /// <summary>Gets the picnics.</summary>
    public Picnics Picnics { get; }

    /// <summary>Gets the character painter.</summary>
    public CharacterPainter Painter { get; }

    /// <summary>Gets the birds at feeders.</summary>
    public Birds Birds { get; }

    /// <summary>Gets the tavern's supper service.</summary>
    public Supper Supper { get; }

    /// <summary>Gets the warden's arena.</summary>
    public Arena Arena { get; }

    /// <summary>Gets the air and the reef.</summary>
    public Diving Diving { get; }

    /// <summary>Gets the slimes' keeping.</summary>
    public Hutch Hutch { get; }

    /// <summary>Gets the lava and the volcano.</summary>
    public Volcano Volcano { get; }

    /// <summary>Gets the runs against the clock.</summary>
    public Dash Dash { get; }

    /// <summary>Gets the play with snow and sand.</summary>
    public Pastimes Pastimes { get; }

    /// <summary>Gets the lost books.</summary>
    public Library Library { get; }

    /// <summary>Gets the Valley Show.</summary>
    public Show Show { get; }

    /// <summary>Gets the dyeing of woven decorations and outfits.</summary>
    public Weaving Weaving { get; }

    /// <summary>Gets the steaming hollow's bathing pools.</summary>
    public Bathhouse Bathhouse { get; }

    /// <summary>Gets the cauldrons and their brews.</summary>
    public Alchemy Alchemy { get; }

    /// <summary>Gets the signposts and pedestals.</summary>
    public Displays Displays { get; }

    /// <summary>Gets the content.</summary>
    public Catalog Catalog { get; } = new();

    /// <summary>Gets the messages in bottles.</summary>
    public Bottles Bottles { get; }

    /// <summary>Gets the headland's lighthouse.</summary>
    public Lighthouse Lighthouse { get; }

    /// <summary>Gets the rules of Lantern Night.</summary>
    public LanternNight LanternNight { get; }

    /// <summary>Gets the lost keepsakes.</summary>
    public Keepsakes Keepsakes { get; }

    /// <summary>Gets the farm stand.</summary>
    public FarmStand Stand { get; }

    /// <summary>Gets the friends who come along.</summary>
    public Companions Companions { get; }

    /// <summary>Gets what happens overhead.</summary>
    public Sky Sky { get; }

    /// <summary>Gets the harvest golems.</summary>
    public Farmhands Farmhands { get; }

    /// <summary>Gets the cross-breeding of flowers.</summary>
    public CrossBreeding Crosses { get; }

    /// <summary>Gets the sewing circle.</summary>
    public SewingCircle Sewing { get; }

    /// <summary>Gets the trade runs.</summary>
    public Expeditions Expeditions { get; }

    /// <summary>Gets the favors of friends.</summary>
    public Neighbors Neighbors { get; }

    /// <summary>Gets the sunpetals.</summary>
    public Sunpetals Sunpetals { get; }

    /// <summary>Gets the buried treasures.</summary>
    public Hoards Hoards { get; }

    /// <summary>Gets the waystones.</summary>
    public Waystones Waystones { get; }

    /// <summary>Gets the map builder.</summary>
    public MapGenerator Generator { get; }

    /// <summary>Gets walking.</summary>
    public Movement Movement { get; } = new();

    /// <summary>Gets way finding.</summary>
    public Pathfinder Pathfinder { get; } = new();

    /// <summary>Gets the stirring waters.</summary>
    public Shoals Shoals { get; }

    /// <summary>Gets fishing.</summary>
    public Fishing Fishing { get; }

    /// <summary>Gets rock breaking.</summary>
    public Quarry Quarry { get; }

    /// <summary>Gets the bombs.</summary>
    public Bombs Bombs { get; }

    /// <summary>Gets the milestones.</summary>
    public Achievements Achievements { get; } = new();

    /// <summary>Gets the pets.</summary>
    public Pets Pets { get; }

    /// <summary>Gets the giant crops.</summary>
    public GiantCrops Giants { get; }

    /// <summary>Gets the travelling merchant.</summary>
    public Merchant Merchant { get; }

    /// <summary>Gets the insects.</summary>
    public Critters Critters { get; }

    /// <summary>Gets the bow.</summary>
    public Archery Archery { get; }

    /// <summary>Gets the forest shrine.</summary>
    public Shrine Shrine { get; }

    /// <summary>Gets the villagers' errands.</summary>
    public Errands Errands { get; }

    /// <summary>Gets the scenes the villagers play out.</summary>
    public Cinema Cinema { get; }

    /// <summary>Gets practice.</summary>
    public Skills Skills { get; } = new();

    /// <summary>Gets the machines.</summary>
    public Machines Machines { get; }

    /// <summary>Gets the farm animals' rules.</summary>
    public Ranch Ranch { get; }

    /// <summary>Gets the fruit trees' rules.</summary>
    public Orchard Orchard { get; }

    /// <summary>Gets the festivals.</summary>
    public Festivals Festivals { get; }

    /// <summary>Gets the collection.</summary>
    public Museum Museum { get; }

    /// <summary>Gets what brings old saves up to date.</summary>
    public WorldUpgrade Upgrade { get; }

    /// <summary>Gets friendship.</summary>
    public Social Social { get; } = new();

    /// <summary>Gets trade.</summary>
    public Economy Economy { get; }

    /// <summary>Gets the writing of state.</summary>
    public GameJson Json { get; } = new();

    /// <summary>Gets fighting.</summary>
    public Combat Combat { get; }

    /// <summary>Gets the inventions.</summary>
    public Inventions Inventions { get; }

    /// <summary>Gets progression.</summary>
    public Settlement Settlement { get; }

    /// <summary>Gets what has to do with the sky.</summary>
    public Skyward Skyward { get; }

    /// <summary>Gets the dangerous islands ships sail to.</summary>
    public Islands Islands { get; }

    /// <summary>Gets the people of the islands' outposts.</summary>
    public Residents Residents { get; }

    /// <summary>Gets the buildings the town raises.</summary>
    public Civics Civics { get; }

    /// <summary>Gets what the sea holds each day.</summary>
    public Sea Sea { get; }

    /// <summary>Gets the ships and their bounties.</summary>
    public Fleet Fleet { get; }

    /// <summary>Gets the far places' hazards.</summary>
    public Exposure Exposure { get; }

    /// <summary>Gets what holds the far places' hazards off.</summary>
    public Wards Wards { get; }

    /// <summary>Gets the founders' pages.</summary>
    public Pages Pages { get; }

    /// <summary>Gets the children.</summary>
    public Family Family { get; }

    /// <summary>Gets tools and interaction.</summary>
    public Actions Actions { get; }

    /// <summary>Gets the boarding and work of the horse and the steam vehicles.</summary>
    public Motors Motors { get; }

    /// <summary>Gets the weather balloons.</summary>
    public Balloons Balloons { get; }

    /// <summary>Gets the songs players play.</summary>
    public Songs Songs { get; }

    /// <summary>Gets how the villagers' days are put together.</summary>
    public DayPlanner Planner { get; }

    /// <summary>Gets the villagers' days.</summary>
    public VillagerLife Villagers { get; }

    /// <summary>Gets the day rollover.</summary>
    public DayCycle Days { get; }

    /// <summary>Gets what the storyteller may change.</summary>
    public DirectorActions Director { get; }

    /// <summary>Gets the authored storyteller.</summary>
    public ScriptedStoryteller Scripted { get; }

    /// <summary>Gets the description given to the AI.</summary>
    public WorldDigest Digest { get; }

    /// <summary>Gets message packing.</summary>
    public Wire Wire { get; }

    /// <summary>Gets what makes simulations.</summary>
    public ISimulation.IFactory Simulations { get; }
}
