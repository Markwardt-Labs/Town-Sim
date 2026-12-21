namespace Markwardt.TownSim;

/// <summary>The eight neighbors who come once the town has grown, each with what is said, asked and made of them, gathered into the lists the rest of the catalog reads.</summary>
internal sealed partial class Catalog
{
    private List<TownsfolkPack>? townsfolk;

    private IReadOnlyDictionary<string, IReadOnlyList<string>> TownsfolkWardrobes
        => Townsfolk().ToDictionary(pack => pack.Villager.Id, pack => (IReadOnlyList<string>)pack.Wardrobe);

    /// <inheritdoc />
    public IReadOnlyList<string>? ArrivalNeeds(string villager)
        => Townsfolk().FirstOrDefault(pack => pack.Villager.Id == villager)?.Arrival.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    private List<TownsfolkPack> Townsfolk()
        => townsfolk ??= [PilarPack(), ThessalyPack(), MercyPack(), GarrickPack(), NerysPack(), OsricPack(), WynnPack(), CallaPack()];

    private List<VillagerInfo> TownsfolkVillagers()
        => [.. Townsfolk().Select(pack => pack.Villager)];

    private List<HabitInfo> TownsfolkTastes()
        => [.. Townsfolk().Select(pack => pack.Taste)];

    private List<RecruitInfo> TownsfolkRecruits()
        => [.. Townsfolk().Select(pack => pack.Recruit)];

    private List<TaskInfo> TownsfolkTasks()
        => [.. Townsfolk().SelectMany(pack => pack.Tasks)];

    private List<ErrandInfo> TownsfolkErrands()
        => [.. Townsfolk().Select(pack => pack.Errand)];

    private List<CompanionInfo> TownsfolkCompanions()
        => [.. Townsfolk().Select(pack => pack.Companion)];

    private List<KeepsakeInfo> TownsfolkKeepsakes()
        => [.. Townsfolk().Select(pack => pack.Keepsake)];

    private List<ChoreInfo> TownsfolkChores()
        => [.. Townsfolk().SelectMany(pack => pack.Chores)];

    private List<KindnessInfo> TownsfolkKindnesses()
        => [.. Townsfolk().SelectMany(pack => pack.Kindnesses)];

    private List<ChatInfo> TownsfolkChats()
        => [.. Townsfolk().SelectMany(pack => pack.Chats)];

    private List<RecipeInfo> TownsfolkRecipes()
        => [];

    private List<PlayInfo> TownsfolkPlays()
        => [.. Townsfolk().SelectMany(pack => pack.Plays)];

    private List<ArcStory> TownsfolkStories()
        => [.. Townsfolk().Select(pack => pack.Story)];

    private IEnumerable<(string Villager, ArcChapter[] Chapters)> TownsfolkActs()
        => Townsfolk().Select(pack => (pack.Villager.Id, pack.Acts));

    private IEnumerable<(string Villager, string[] Lines)> TownsfolkVoices()
        => Townsfolk().Select(pack => (pack.Villager.Id, pack.Voice));

    private List<LoreInfo> TownsfolkPages()
        => [.. Townsfolk().Select(pack => pack.Lore)];

    private List<TieInfo> TownsfolkTies()
        => [.. Townsfolk().SelectMany(pack => pack.Ties)];

    private List<PairBanter> TownsfolkBanter()
        => [.. Townsfolk().SelectMany(pack => pack.Banter)];

    private sealed record TownsfolkPack
    {
        public required VillagerInfo Villager { get; init; }

        public required string[] Wardrobe { get; init; }

        public required HabitInfo Taste { get; init; }

        public required string Arrival { get; init; }

        public required RecruitInfo Recruit { get; init; }

        public required TaskInfo[] Tasks { get; init; }

        public required ErrandInfo Errand { get; init; }

        public required CompanionInfo Companion { get; init; }

        public required KeepsakeInfo Keepsake { get; init; }

        public required ChoreInfo[] Chores { get; init; }

        public required KindnessInfo[] Kindnesses { get; init; }

        public required ChatInfo[] Chats { get; init; }

        public required PlayInfo[] Plays { get; init; }

        public required ArcStory Story { get; init; }

        public required ArcChapter[] Acts { get; init; }

        public required string[] Voice { get; init; }

        public required LoreInfo Lore { get; init; }

        public required TieInfo[] Ties { get; init; }

        public required PairBanter[] Banter { get; init; }
    }
}
