namespace Markwardt.TownSim;

/// <summary>What farm animals do when petted, in the character of their kind and by how fond of the farmer they are.</summary>
internal sealed partial class Catalog
{
    /// <inheritdoc />
    public IReadOnlyList<PetBark> AnimalBarks { get; private set; } = [];

    // Each kind has five lines: a stranger's, one for rain, one for a little trust, one for fondness and one for devotion.
    private List<PetBark> AnimalBarkList()
    {
        (string Kind, string[] Lines)[] kinds =
        [
            ("chicken", ["{name} eyes you sideways and decides to allow it.", "{name} fluffs up against the drip and scolds the sky.", "{name} scratches the dirt near your boots, as if to show you how.", "{name} settles on your foot and goes still.", "{name} follows you the length of the yard, muttering."]),
            ("duck", ["{name} gives a flat look and a single quack.", "{name} is delighted by the rain and says so, loudly.", "{name} waddles in a circle around you, inspecting.", "{name} tucks a bill into your sleeve.", "{name} leads a line of ducklings straight to you."]),
            ("cow", ["{name} chews, slowly, and watches you with great calm.", "{name} stands in the rain with her eyes closed, content.", "{name} lowers her head to be scratched between the horns.", "{name} leans her whole side against you.", "{name} lows softly the moment you come in."]),
            ("sheep", ["{name} backs off a pace and then forgets why.", "{name} shakes out her wool and sprays you.", "{name} nudges your hand with a damp nose.", "{name} leans in until you are holding her up.", "{name} bleats once, quietly, only for you."]),
            ("rabbit", ["{name} freezes, nose working, then relaxes by degrees.", "{name} huddles in the straw and thumps once at the weather.", "{name} lets you stroke between the ears.", "{name} hops onto your knee and flops over.", "{name} binkies across the hutch the moment you appear."]),
            ("goat", ["{name} looks you over and tries to eat your sleeve.", "{name} stands on the highest thing in reach, out of the rain, and sulks.", "{name} butts your hand for another scratch.", "{name} climbs onto the feed bin to be level with you.", "{name} follows at your heels and bleats at everyone else."]),
            ("pig", ["{name} snuffles at your boots with great seriousness.", "{name} wallows in the mud and is utterly at peace.", "{name} grunts and rolls over for a belly rub.", "{name} trots to the fence the moment you come near.", "{name} leans on you with a long, happy snort."]),
            ("quail", ["{name} darts under a bowl and peers out.", "{name} huddles in the dry corner, clucking low.", "{name} pecks near your fingers, bold now.", "{name} runs up your arm and sits on your shoulder.", "{name} chirrs a small song that is plainly yours."]),
            ("alpaca", ["{name} hums and holds her head very high.", "{name} stands in the wet with an air of great dignity.", "{name} sniffs your hair, interested.", "{name} lays her neck across your shoulder.", "{name} hums the long low note she keeps for you."]),
            ("goose", ["{name} hisses, then loses interest.", "{name} honks at the clouds and takes it personally.", "{name} lets you near the wing without a nip.", "{name} walks beside you like a guard.", "{name} lays her neck along your arm and honks softly."]),
            ("yak", ["{name} breathes a warm cloud at you and says nothing.", "{name} stands in the rain, snow collecting in his coat, unbothered.", "{name} lowers his great head to be scratched.", "{name} leans, and you have a wall of warm wool at your side.", "{name} rumbles from deep in his chest."]),
            ("turkey", ["{name} puffs up and drags a wing, warning you off.", "{name} huddles in the doorway and gobbles under its breath.", "{name} struts a slow circle around you.", "{name} fans out and shows you everything.", "{name} follows you around the coop, gobbling sweet nothings."]),
            ("guinea_fowl", ["{name} shrieks once for no reason and goes back to pecking.", "{name} watches the rain with sharp alarm.", "{name} paces your boots, keeping watch.", "{name} lets you close and does not shriek.", "{name} sounds the alarm at every stranger and none at you."]),
            ("peacock", ["{name} turns to show you his better side.", "{name} folds his tail against the wet with a pained expression.", "{name} shakes out a few feathers, as if by chance.", "{name} spreads the fan for you alone.", "{name} lays a feather at your feet and struts off."]),
            ("silk_moth", ["{name} clings to the sill and trembles.", "{name} rests, wings folded, while the rain taps on.", "{name} walks onto a finger and stays.", "{name} flutters in a slow ring around your hand.", "{name} settles on your collar for the whole of the day."]),
            ("highland_cow", ["{name} peers through her fringe and chews.", "{name} stands in the rain, her coat beading, unhurried.", "{name} tips her horns aside to be scratched.", "{name} blows a warm breath onto your hand.", "{name} follows the fence line beside you, lowing."]),
            ("water_buffalo", ["{name} lifts his head from the water and regards you.", "{name} sinks to the nose in the puddle with a sigh.", "{name} lets you wipe the mud from his brow.", "{name} sloshes over to lean on you.", "{name} rumbles contentedly the whole time you stand there."]),
            ("llama", ["{name} looks down her nose at you, then away.", "{name} ignores the rain with great dignity.", "{name} sniffs your pocket, interested.", "{name} hums and tucks in beside you.", "{name} spits at the dog and then nuzzles you."]),
        ];

        return [.. kinds.SelectMany(kind => kind.Lines.Select((line, index) => new PetBark
        {
            Kind = kind.Kind,
            Affection = new[] { 0, 0, 40, 80, 120 }[index],
            Needs = index == 1 ? ["weather:rain"] : [],
            Text = line,
        }))];
    }
}
