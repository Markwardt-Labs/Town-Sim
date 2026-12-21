namespace Markwardt.TownSim;

/// <summary>The fixed character of a villager.</summary>
internal sealed record VillagerInfo
{
    private Attires? dressed;

    /// <summary>Gets the identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the display name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the job in the settlement.</summary>
    public required string Role { get; init; }

    /// <summary>Gets how they look, from their build and hair to what they wear.</summary>
    public required Appearance Look { get; init; }

    /// <summary>Gets what they wear in the cold, over the shared traits of <see cref="Look" />, which is what they wear when it is warm.</summary>
    public Attire? Cold { get; init; }

    /// <summary>Gets what they wear in a fight, with the helmet they put on.</summary>
    public Attire? Combat { get; init; }

    /// <summary>Gets when they put the helmet on.</summary>
    public HelmetMode Helmet { get; init; }

    /// <summary>Gets all three of their attires.</summary>
    [JsonIgnore]
    public Attires Attires
        => dressed ??= new Attires { Warm = Look, Cold = Cold is null ? Look : Look.Wearing(Cold), Combat = Combat is null ? Look : Look.Wearing(Combat), Mode = Helmet };

    /// <summary>Gets the colour of the umbrella they carry in the rain, as a web colour, or null for one who goes without.</summary>
    public string? Umbrella { get; init; }

    /// <summary>Gets the hat they put on where snow lies, or null for none.</summary>
    public string? WinterHat { get; init; }

    /// <summary>Gets how often they think a move through at the game table, as a percentage.</summary>
    public int Cunning { get; init; } = 70;

    /// <summary>Gets the hat they put on under a summer sun, or null for none.</summary>
    public string? SummerHat { get; init; }

    /// <summary>Gets the personality, as told to the AI that voices them.</summary>
    public required string Personality { get; init; }

    /// <summary>Gets the history, as told to the AI that voices them.</summary>
    public required string Backstory { get; init; }

    /// <summary>Gets what they say of themselves, in their own words, to a close friend.</summary>
    public required string Story { get; init; }

    /// <summary>Gets what the settlement gains from them.</summary>
    public required string Offers { get; init; }

    /// <summary>Gets the kind of recipe they teach, in a word, as a notice names it ("Wood" for "Wood Recipes Learned").</summary>
    public string Craft { get; init; } = "";

    /// <summary>Gets what they teach, in a few general words that follow "how to make", as they would say it to a friend.</summary>
    public string Lesson { get; init; } = "";

    /// <summary>Gets what furnishes their home, the most telling first: a tent has room for the first few, and a house for more of them.</summary>
    public required IReadOnlyList<string> Furniture { get; init; }

    /// <summary>Gets how their home is done up.</summary>
    public RoomStyle Room { get; init; } = new();

    /// <summary>Gets what has to happen before they can move in, in a few words, as the authors' note of `Settlement.CanMoveIn`, or null when nothing does.</summary>
    public string? ArrivalCondition { get; init; }

    /// <summary>Gets the far island whose outpost they wait at until they are asked to come, or null for someone from the valley.</summary>
    public string? Island { get; init; }

    /// <summary>Gets the outpost level that has to be raised before they can be asked: they stand at the outpost a level sooner.</summary>
    public int IslandLevel { get; init; }

    /// <summary>Gets what they say to a visitor at the outpost before they have been asked to come.</summary>
    public string? Pitch { get; init; }

    /// <summary>Gets the items they love as gifts.</summary>
    public required IReadOnlyList<string> Loved { get; init; }

    /// <summary>Gets the items they like as gifts.</summary>
    public required IReadOnlyList<string> Liked { get; init; }

    /// <summary>Gets the items they dislike as gifts.</summary>
    public required IReadOnlyList<string> Disliked { get; init; }

    /// <summary>Gets what they sell.</summary>
    public IReadOnlyList<ShopItem> Stock { get; init; } = [];

    /// <summary>Gets the lines they greet with when the AI is not available.</summary>
    public required IReadOnlyList<string> Lines { get; init; }

    /// <summary>Gets what they say only in one season.</summary>
    public required IReadOnlyList<SeasonLine> SeasonLines { get; init; }

    /// <summary>Gets the flower they are fondest of seeing in a vase.</summary>
    public required string Bloom { get; init; }

    /// <summary>Gets where they spend each phase of the day when the weather is fair, one or two places for each, in the order of the day.</summary>
    public required IReadOnlyList<RoutineStop> Routine { get; init; }

    /// <summary>Gets the greetings that fit one phase of the day.</summary>
    public required IReadOnlyList<PhaseLine> Greetings { get; init; }

    /// <summary>Gets the season of the birthday.</summary>
    public required Season BirthSeason { get; init; }

    /// <summary>Gets the day of that season the birthday falls on.</summary>
    public required int BirthDay { get; init; }

    /// <summary>Gets what is handed to a friend at three, six and nine hearts, in that order.</summary>
    public required IReadOnlyList<Present> Presents { get; init; }

    /// <summary>Gets what they write when something they love comes by post, following "Dear so and so, ".</summary>
    public required string PostThanks { get; init; }

    /// <summary>Tells whether today is the birthday.</summary>
    /// <param name="world">The world, for the date.</param>
    /// <returns>Whether it is.</returns>
    public bool BornOn(WorldFacts world)
        => world.Season == BirthSeason && world.DayOfSeason == BirthDay;

    /// <summary>Tells whether the villager is glad to be given an item: one they like, or a four-leaf clover, which anybody is.</summary>
    /// <param name="item">The item.</param>
    /// <returns>Whether they are.</returns>
    public bool Welcomes(string item)
        => Liked.Contains(item) || item == "four_leaf_clover";
}
