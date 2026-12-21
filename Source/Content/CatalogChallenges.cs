namespace Markwardt.TownSim;

/// <summary>The optional challenge areas: a caved-in annex off the mine mouth, a flooded cellar by the river and a high ledge above the highlands.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<ChallengeInfo> Challenges { get; private set; } = [];

    private List<LoreInfo> ChallengePages()
        => [.. Challenges.Select(challenge => Page("chal_" + challenge.Id, challenge.Name, "Found in the country", challenge.Page))];

    private List<ChallengeInfo> BuildChallenges()
        =>
        [
            new()
            {
                Id = "mine_annex", Name = "The Caved-In Mine Annex", Area = "mine", Look = "challenge_annex", Shut = "A cave-in of old timber and stone hides a side gallery of the mine.",
                Ways = [Tool("pickaxe", 2, "dug into the caved-in annex"), Friend(CompanionKnack.Stone, "shored a way into the caved-in annex with a friend"), new() { Kind = WayKind.Bridge, Text = "blasted into the caved-in annex", Materials = Cost(("bomb", 2)) }],
                Guards = [new() { Kind = "rock_borer", Count = 2, Champion = true }, new() { Kind = "lode_golem", Count = 1, Champion = true }],
                Chests = 2, Money = 400, Item = "gold_ore", Count = 6,
                Page = "A side gallery of the mine lay behind a cave-in for a generation. Its borers had made a nest of the timber, and a golem of the lode still stood guard over a pair of chests of the first miners' wages.",
            },
            new()
            {
                Id = "river_cellar", Name = "The Flooded Cellar", Area = "river", Look = "challenge_cellar", Shut = "A cellar hatch lies under the reeds, with black water standing in the dark below it.",
                Ways = [Tool("diving_helmet", 0, "went down the flooded cellar in a diving helmet"), Friend(CompanionKnack.Water, "went down the flooded cellar with a friend who knows water"), new() { Kind = WayKind.Key, Text = "opened the cellar's dry door", Materials = Cost(("gate_key", 1)) }],
                Guards = [new() { Kind = "brine_lurker", Count = 2, Champion = true }, new() { Kind = "tallow_slime", Count = 3, Champion = true }],
                Chests = 2, Money = 350, Item = "pearl", Count = 3,
                Page = "A miller's cellar by the river had flooded to the rafters, and what lived in it had grown fat on his stores. Under the black water lay his strongboxes, and a string of pearls he had been saving for a wedding.",
            },
            new()
            {
                Id = "high_ledge", Name = "The High Ledge", Area = "highlands", Look = "challenge_ledge", Shut = "A ledge shows high on a cliff, with no way up that a boot could take.",
                Ways = [Bridge("rope", 12, "hung a rope up to the high ledge"), Friend(CompanionKnack.Guard, "climbed to the high ledge behind a friend"), Tool("axe", 3, "cut handholds up to the high ledge")],
                Guards = [new() { Kind = "gloom_hound", Count = 2, Champion = true }, new() { Kind = "crystal_weaver", Count = 2, Champion = true }],
                Chests = 3, Money = 450, Item = "topaz", Count = 2,
                Page = "A ledge high on a cliff of the ridge held a hunter's last camp. Weavers had spun the cave mouth shut over three chests, and hounds of the dark kept the hunter's old place beside them.",
            },
        ];
}
