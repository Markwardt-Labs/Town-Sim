namespace Markwardt.TownSim;

/// <summary>The volume of the hair: fluffed out at the sides, or tufted on top.</summary>
internal sealed class VolumePieces
{
    /// <summary>Gets the drawings by name.</summary>
    public IReadOnlyDictionary<string, HairPatch> All { get; } = new Dictionary<string, HairPatch>
    {
        ["Volume fluffy"] = new()
        {
            Front =
            [
                "................",
                "................",
                "...L........d...",
                "..Lm........md..",
                "..Lm........md..",
                "..mm........md..",
                "...d........d...",
            ],
            Side =
            [
                "................",
                "................",
                "................",
                "..Lm............",
                "..Lm............",
                "..mm............",
                "...d............",
            ],
            Back =
            [
                "................",
                "................",
                "...L........d...",
                "..Lm........md..",
                "..Lm........md..",
                "..mm........md..",
                "..mm........md..",
                "...d........d...",
            ],
        },
        ["Volume tufted"] = new()
        {
            Front =
            [
                "......L....m....",
                ".....LL..mmL....",
            ],
            Side =
            [
                ".....L....m.....",
                "....LL..mmL.....",
            ],
            Back =
            [
                "......L....m....",
                ".....LL..mmL....",
            ],
        },
    };
}
