namespace Markwardt.TownSim;

/// <summary>The monsters of mine floors 1 to 19 by band of floors, and what each theme of floor brings besides.</summary>
internal sealed partial class Catalog
{
    private List<MineTier> MineRosters()
        =>
        [
            new() { FromFloor = 1, ToFloor = 2, Kinds = Mix(("slime", 2), ("bat", 2), ("sand_skipper", 2)) },
            new() { FromFloor = 3, ToFloor = 5, Kinds = Mix(("bat", 2), ("slime", 2), ("skeleton", 2), ("stag_beetle", 1)) },
            new() { FromFloor = 6, ToFloor = 7, Kinds = Mix(("bat", 2), ("skeleton", 2), ("slime", 2), ("spider", 2), ("reed_piper", 1)) },
            new() { FromFloor = 8, ToFloor = 9, Kinds = Mix(("skeleton", 2), ("bat", 2), ("wisp", 2), ("spider", 2), ("dune_jackal", 1)) },
            new() { FromFloor = 10, ToFloor = 10, Kinds = Mix(("skeleton", 2), ("wisp", 2), ("spider", 2), ("ghost", 2), ("cliff_lynx", 1)) },
            new() { FromFloor = 11, ToFloor = 12, Kinds = Mix(("skeleton", 2), ("ember", 2), ("spider", 2), ("ghost", 2), ("steam_newt", 1)) },
            new() { FromFloor = 13, ToFloor = 16, Kinds = Mix(("ember", 2), ("shade", 2), ("spider", 2), ("ghost", 2), ("ram", 1)) },
            new() { FromFloor = 17, ToFloor = 19, Kinds = Mix(("ember", 2), ("shade", 2), ("spider", 2), ("ghost", 2), ("ram", 1), ("icicle_stag", 1)) },
            new() { FromFloor = 2, ToFloor = 9, Theme = "grotto", Kinds = Mix(("mosquito", 2)) },
            new() { FromFloor = 10, ToFloor = 19, Theme = "grotto", Kinds = Mix(("reed_piper", 2)) },
            new() { FromFloor = 3, ToFloor = 12, Theme = "fossil", Kinds = Mix(("dune_jackal", 2)) },
            new() { FromFloor = 13, ToFloor = 19, Theme = "fossil", Kinds = Mix(("mummy", 1)) },
            new() { FromFloor = 3, ToFloor = 19, Theme = "infested", Kinds = Mix(("scarab_swarm", 2)) },
            new() { FromFloor = 3, ToFloor = 19, Theme = "flooded", Kinds = Mix(("crab", 2)) },
            new() { FromFloor = 10, ToFloor = 19, Theme = "flooded", Kinds = Mix(("spine_urchin", 1), ("lantern_eel", 1)) },
            new() { FromFloor = 4, ToFloor = 9, Theme = "clockwork", Kinds = Mix(("boiler_sprite", 1)) },
            new() { FromFloor = 10, ToFloor = 19, Theme = "clockwork", Kinds = Mix(("brass_sentry", 1)) },
            new() { FromFloor = 6, ToFloor = 19, Theme = "crystal", Kinds = Mix(("wisp", 2)) },
            new() { FromFloor = 10, ToFloor = 19, Theme = "crystal", Kinds = Mix(("urn_spirit", 1)) },
        ];

    private Dictionary<string, int> Mix(params (string Kind, int Weight)[] kinds)
        => kinds.ToDictionary(kind => kind.Kind, kind => kind.Weight);
}
