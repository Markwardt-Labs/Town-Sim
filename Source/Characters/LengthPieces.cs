namespace Markwardt.TownSim;

/// <summary>The lengths of hair that hangs straight or in waves, each of which takes over everything the hairstyle has below the cheek: the side locks, the back, and what hangs behind the shoulders.</summary>
internal sealed class LengthPieces
{
    private readonly int rows = 21;

    /// <summary>Gathers the lengths.</summary>
    public LengthPieces()
    {
        Dictionary<string, HairPatch> made = [];

        foreach ((string name, int end) in (ReadOnlySpan<(string, int)>)[("short", 8), ("chin", 10), ("shoulder", 12), ("chest", 15), ("waist", 19)])
        {
            made[$"Length straight {name}"] = Make(end, false);
            made[$"Length wavy {name}"] = Make(end, true);
        }

        made["Cut mullet"] = Mullet();
        All = made;
    }

    /// <summary>Gets the drawings by name.</summary>
    public IReadOnlyDictionary<string, HairPatch> All { get; }

    private HairPatch Make(int end, bool wavy)
        => new()
        {
            Front = Rows(7, end, j => wavy && j % 2 == 0 ? "...mL......dm..." : "...Lm......md...", "...dd......dd...", "...xxxxxxxxxx..."),
            Side = Rows(6, end, j => wavy && j % 2 == 0 ? "...Ldmmd........" : "...Lmmmd........", "...ddddd........", "...xxxxx........"),
            Back = Rows(5, end, j => wavy && j % 3 == 0 ? "...Lmmdmmmdmd..." : "...Lmmmmmmmmd...", "...dddddddddd...", "...xxxxxxxxxx..."),
            Behind = end >= 12 ? Rows(5, end, j => wavy && j % 2 == 0 ? "....dddddddd...." : "...dddddddddd...", "...dddddddddd...", "...xxxxxxxxxx...") : Rows(5, 12, _ => "...xxxxxxxxxx...", "...xxxxxxxxxx...", "...xxxxxxxxxx..."),
        };

    // Short at the top and sides and long from the nape, so the tail shows past both sides of the neck from the front as wide as it hangs behind.
    private HairPatch Mullet()
        => new()
        {
            Front = Make(8, false).Front,
            Side =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "...mm...........",
                "..Lmm...........",
                "..Lmmd..........",
                "..Lmmd..........",
                ".Lmmmd..........",
                ".Lmmd...........",
                ".dmd............",
                "..d.............",
            ],
            Back =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "...mmmmmmmmmd...",
                "...Lmmmmmmmmd...",
                "...Lmmmdmmmmd...",
                "..Lmmmmmmmdmmd..",
                "..Lmmdmmmmmmmd..",
                "..dmmmmmdmmdmd..",
                "...d.dd..dd.d...",
            ],
            Behind =
            [
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "................",
                "...dd......dd...",
                "...dd......dd...",
                "...dd......dd...",
                "..mddd....dddm..",
                "..mmdd....ddmm..",
                "..dmdd....ddmd..",
                "...d........d...",
            ],
        };

    private IReadOnlyList<string> Rows(int from, int end, Func<int, string> body, string last, string clear)
        => [.. Enumerable.Range(0, rows).Select(j => j < from ? "................" : j < end ? body(j) : j == end ? last : clear)];
}
