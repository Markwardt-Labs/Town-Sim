namespace Markwardt.TownSim;

/// <summary>The crew's roles and shared projects.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<RoleInfo> Roles { get; }

    /// <inheritdoc />
    public IReadOnlyList<CrewProjectInfo> CrewProjects { get; private set; }

    private IReadOnlyList<RoleInfo> BuildRoles()
        =>
    [
        new() { Id = "angler", Name = "Angler", Skill = SkillKind.Fishing, Gain = "5% more luck fishing.", Lends = "Each catch gives bait to the players nearby." },
        new() { Id = "miner", Name = "Miner", Skill = SkillKind.Mining, Gain = "5% more luck mining.", Lends = "Opens the ore seams of shared projects." },
        new() { Id = "cook", Name = "Cook", Skill = SkillKind.Cooking, Gain = "5% more luck cooking.", Lends = "Lays a dish out as a spread for the players nearby." },
        new() { Id = "farmer", Name = "Farmer", Skill = SkillKind.Farming, Gain = "5% more luck farming.", Lends = "Brings the harvest to shared projects." },
        new() { Id = "forager", Name = "Forager", Skill = SkillKind.Foraging, Gain = "5% more luck foraging.", Lends = "Brings wood, fiber and wild finds to shared projects." },
        new() { Id = "guardian", Name = "Guardian", Skill = SkillKind.Combat, Gain = "5% more luck fighting.", Lends = "Lends the ward of the day's meal to the players nearby, and lifts a fallen player higher." },
        new() { Id = "builder", Name = "Builder", Gain = "A quarter more progress for what is brought to shared projects.", Lends = "Raises the frames of shared projects." },
        new() { Id = "brewer", Name = "Brewer", Gain = "A brew drunk lasts the rest of the day.", Lends = "Brings drinks and oil to shared projects." },
    ];

    private IReadOnlyList<CrewProjectInfo> BuildCrewProjects()
        =>
    [
        new()
        {
            Id = "lighthouse_relight", Name = "Relight the Lighthouse", Text = "The lamp room needs a floor, fittings and oil.",
            Requires = "cleared:seastair",
            Steps =
            [
                new() { Id = "floor", Name = "Lay the lamp room floor", Role = "builder", Needs = Cost(("plank", 20), ("rope", 6)), Fee = 150 },
                new() { Id = "fittings", Name = "Cast the lamp fittings", Role = "miner", Needs = Cost(("copper_bar", 4), ("coal", 6)), Fee = 150 },
                new() { Id = "oil", Name = "Fill the reservoir", Role = "brewer", Needs = Cost(("lamp_oil", 6)), Fee = 100 },
            ],
            Gold = 600, Gives = Cost(("lamp_oil", 3)), Effect = "beacon",
        },
        new()
        {
            Id = "ferry_repair", Name = "Repair the Ferry", Text = "The ferry's hull and rigging are worn through.",
            Requires = "cleared:bridge",
            Steps =
            [
                new() { Id = "hull", Name = "Plank the hull", Role = "builder", Needs = Cost(("plank", 30), ("iron_bar", 3)), Fee = 200 },
                new() { Id = "rigging", Name = "Splice the rigging", Needs = Cost(("rope", 12), ("fiber", 20)) },
                new() { Id = "keel", Name = "Cut the keel timber", Role = "forager", Needs = Cost(("hardwood", 8)), Fee = 150 },
            ],
            Gold = 400, Gives = Cost(("rope", 4)), Effect = "fare",
        },
        new()
        {
            Id = "town_feast", Name = "Feast for the Town", Text = "A long table for everyone who lives here.", Days = 3, Again = 14,
            Requires = "villager:juniper",
            Steps =
            [
                new() { Id = "harvest", Name = "Bring in the harvest", Role = "farmer", Needs = Cost(("potato", 8), ("parsnip", 8)), Fee = 100 },
                new() { Id = "catch", Name = "Bring in the catch", Role = "angler", Needs = Cost(("trout", 3), ("carp", 3)), Fee = 100 },
                new() { Id = "finish", Name = "Cook and serve the feast", Role = "cook", Needs = Cost(("bread", 6), ("omelet", 4)), Fee = 250 },
            ],
            Gold = 300, Gives = Cost(("pizza", 2)), Effect = "feast",
        },
        new()
        {
            Id = "festival_stage", Name = "Festival Preparations", Text = "A stage, lanterns and a barrel for the next festival.", Days = 4, Again = 14,
            Requires = "villager:lark",
            Steps =
            [
                new() { Id = "stage", Name = "Raise the stage", Role = "builder", Needs = Cost(("plank", 15), ("wood", 20)), Fee = 150 },
                new() { Id = "garlands", Name = "Gather garlands", Role = "forager", Needs = Cost(("fiber", 20), ("wild_mushroom", 4)), Fee = 100 },
                new() { Id = "barrel", Name = "Tap the barrel", Role = "brewer", Needs = Cost(("honey", 3), ("cheese", 2)), Fee = 100 },
            ],
            Gold = 200, Gives = Cost(("honey", 2)), Effect = "pot",
        },
        new()
        {
            Id = "flood_wall", Name = "Sandbag the Bank", Text = "A wall of sandbags along the river before the flood comes.", Days = 3, Again = 100,
            Requires = "fact:flood_plan_wall",
            Steps =
            [
                new() { Id = "bags", Name = "Fill the sandbags", Role = "farmer", Needs = Cost(("fiber", 30), ("hay", 20)), Fee = 100 },
                new() { Id = "stakes", Name = "Cut the stakes", Role = "forager", Needs = Cost(("wood", 30)), Fee = 100 },
                new() { Id = "line", Name = "Lay the line", Role = "builder", Needs = Cost(("plank", 10), ("rope", 6)), Fee = 150 },
            ],
            Gold = 200, Gives = Cost(("rope", 2)), Effect = "fact:flood_walled",
        },
        new()
        {
            Id = "forge_job", Name = "The Great Forge Job", Text = "A bar order that wants an ore seam opened, a frame and a hearty meal.",
            Requires = "villager:bram",
            Steps =
            [
                new() { Id = "seam", Name = "Open the ore seam", Role = "miner", Needs = Cost(("iron_ore", 15), ("coal", 8)), Fee = 250 },
                new() { Id = "frame", Name = "Frame the new hearth", Role = "builder", Needs = Cost(("brick", 12), ("stone", 20)), Fee = 200 },
                new() { Id = "meal", Name = "Feed the smiths", Needs = Cost(("bread", 4)) },
            ],
            Gold = 500, Gives = Cost(("iron_bar", 3)),
        },
        new()
        {
            Id = "expedition_party", Name = "Expedition Party", Text = "Provisions and gear for a party going deep.", Days = 5, Again = 10,
            Requires = "depth:5",
            Steps =
            [
                new() { Id = "rations", Name = "Pack the rations", Role = "cook", Needs = Cost(("bread", 6), ("cheese", 2)), Fee = 150 },
                new() { Id = "torches", Name = "Fuel the lamps", Role = "brewer", Needs = Cost(("lamp_oil", 4), ("coal", 6)), Fee = 100 },
                new() { Id = "escort", Name = "Bring the escort's trophies", Role = "guardian", Needs = Cost(("bone", 6), ("slime_gel", 4)), Fee = 200 },
            ],
            Gold = 700, Gives = Cost(("ancient_coin", 1)),
        },
        new()
        {
            Id = "deep_survey", Name = "Survey of the Deep", Text = "A survey party that needs a mine floor reached and its ore and trophies brought up.", Days = 6, Again = 14,
            Requires = "depth:8",
            Steps =
            [
                new() { Id = "survey", Name = "Hold the stair of floor 8", Role = "guardian", Depth = 8, Needs = Cost(("bone", 8), ("boar_hide", 3)), Fee = 250 },
                new() { Id = "ore", Name = "Bring up gold ore", Role = "miner", Depth = 8, Needs = Cost(("gold_ore", 6)), Fee = 250 },
                new() { Id = "meal", Name = "Feed the survey", Role = "cook", Needs = Cost(("omelet", 4), ("pizza", 2)), Fee = 200 },
            ],
            Gold = 1200, Gives = Cost(("gold_ore", 2)),
        },
        new()
        {
            Id = "community_garden", Name = "The Community Garden", Text = "Beds, timber and a first planting for everyone's use.",
            Requires = "villager:marigold",
            Steps =
            [
                new() { Id = "beds", Name = "Dig and sow the beds", Role = "farmer", Needs = Cost(("parsnip", 12)), Fee = 100 },
                new() { Id = "fence", Name = "Fence the garden", Role = "builder", Needs = Cost(("wood", 30), ("plank", 10)), Fee = 150 },
                new() { Id = "hedge", Name = "Plant the hedge", Role = "forager", Needs = Cost(("fiber", 20), ("sap", 4)), Fee = 100 },
            ],
            Gold = 250, Gives = Cost(("parsnip_seeds", 10)),
        },
        new()
        {
            Id = "gate_watch", Name = "The Gate Watch", Text = "A watch post at the road gate, held by those who can hold it.",
            Requires = "villager:sable",
            Steps =
            [
                new() { Id = "post", Name = "Raise the watch post", Role = "builder", Needs = Cost(("plank", 20), ("stone", 30)), Fee = 200 },
                new() { Id = "hold", Name = "Hold the gate against the raid", Role = "guardian", Needs = Cost(("bone", 6), ("boar_hide", 3)), Fee = 250 },
                new() { Id = "lamps", Name = "Hang the watch lamps", Needs = Cost(("lamp_oil", 4)) },
            ],
            Gold = 450, Gives = Cost(("boar_hide", 2)),
        },
    ];
}
