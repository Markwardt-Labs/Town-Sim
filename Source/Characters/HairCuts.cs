namespace Markwardt.TownSim;

/// <summary>The drawings of the hairstyles added after the first twenty-three: some made from an earlier hairstyle with drawings laid over it, some drawn whole.</summary>
internal sealed class HairCuts
{
    private readonly HairPieces pieces;

    /// <summary>Makes the drawings.</summary>
    /// <param name="classic">The first hairstyles' drawings, which the new ones are made from.</param>
    /// <param name="drawings">The drawings that change a hairstyle.</param>
    public HairCuts(IReadOnlyList<HairArt> classic, HairPieces drawings)
    {
        pieces = drawings;
        HairArt undercut = Undercut();
        All =
        [
            Made(classic[9], "Fringe straight"),
            undercut,
            Made(classic[6], "Cut pompadour"),
            Made(classic[6], "Cut quiff"),
            Made(undercut, "Ties top bun"),
            Made(classic[11], "Cut dreads"),
            Made(classic[5], "Sides shaved", "Volume tufted"),
            Made(classic[4], "Length wavy shoulder", "Fringe choppy"),
            Made(classic[4], "Length straight chin", "Fringe wispy"),
            Made(classic[11], "Cut layers"),
            Made(classic[11], "Fringe straight", "Cut hime"),
            Made(classic[12], "Cut curls"),
            Made(classic[6], "Cut twist"),
            Made(classic[7], "Cut bouffant"),
            Made(classic[2], "Cut mullet"),
            Made(classic[17], "Length wavy chin"),
            Made(classic[11], "Braids pair"),
            Made(classic[11], "Braids fishtail right"),
            Made(classic[11], "Ties low bun"),
            FlatTop(),
            Tonsure(),
            Elder(),
            Made(classic[12], "Volume fluffy", "Volume tufted", "Fringe wispy"),
        ];
    }

    /// <summary>Gets the drawings, in the wardrobe's order from the twenty-fourth hairstyle on.</summary>
    public IReadOnlyList<HairArt> All { get; }

    private HairArt Made(HairArt from, params string[] names)
        => names.Aggregate(from, (art, name) => art.Patched(pieces.Find(name, "")));

    private HairArt Undercut()
        => new()
        {
            Front =
            [
                "................",
                "......LLLmm.....",
                ".....LhhLLmmm...",
                "...LLhLLmmmmd...",
                "...Lmmmmmmmmd...",
                "...dd.mmmm.dd...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                ".....LLLmm......",
                "....LhhLmmm.....",
                "...LLmmmmmmm....",
                "...Lmmmmmmmd....",
                "...dmmmmmmd.....",
                "...ddd..........",
                "...ddd..........",
                "....dd..........",
            ],
            Back =
            [
                "................",
                "......LLLm......",
                ".....LhhLLmm....",
                "...LLmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "...dddddddddd...",
                "...dddddddddd...",
                "....dddddddd....",
                ".....dddddd.....",
            ],
        };

    private HairArt FlatTop()
        => new()
        {
            Front =
            [
                "................",
                "...LLLLLLLLmd...",
                "...LhhLLLmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mm.mmmm.md...",
                "...mm......md...",
            ],
            Side =
            [
                "................",
                "...LLLLLLLmd....",
                "...LhhLLLmmd....",
                "...Lmmmmmmmm....",
                "...Lmmmmmmmd....",
                "...mmmmm........",
                "...mmmd.........",
                "...dmd..........",
                "....dd..........",
            ],
            Back =
            [
                "................",
                "...LLLLLLLLmd...",
                "...LhhLLLmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dddddd.....",
            ],
        };

    private HairArt Tonsure()
        => new()
        {
            Front =
            [
                "................",
                "................",
                "................",
                "...Lh......md...",
                "...mm......mm...",
                "...dm......md...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                "................",
                "................",
                "...Lh...........",
                "...Lmm..........",
                "...mhmm.........",
                "...mmmd.........",
                "...mmd..........",
                "...ddd..........",
                "....dd..........",
            ],
            Back =
            [
                "................",
                "................",
                "................",
                "...Lm......md...",
                "...Lmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...dmmmmmmmdd...",
                "...mmmmmmmmdd...",
                "....dmdmmdmd....",
                ".....dddddd.....",
            ],
        };

    private HairArt Elder()
        => new()
        {
            Front =
            [
                "................",
                "................",
                ".....LhmmmL.....",
                "...Lm......md...",
                "...mm......mm...",
                "...dm......md...",
                "...d........d...",
            ],
            Side =
            [
                "................",
                "................",
                ".....LmmmL......",
                "...Lm...........",
                "...mm...........",
                "...dmm..........",
                "...ddd..........",
                "...dd...........",
            ],
            Back =
            [
                "................",
                "................",
                ".....LmmmmL.....",
                "...Lm.mmmm.md...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmmd...",
                "...mmmmmmmmdd...",
                "...dmmmmmmmdd...",
                "...mmdmmmmdd....",
                "....dmdmmdmd....",
                ".....dddddd.....",
            ],
        };
}
