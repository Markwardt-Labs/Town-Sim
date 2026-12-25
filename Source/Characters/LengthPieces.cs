namespace Markwardt.TownSim;

/// <summary>The lengths of hair that hangs straight or in waves, each of which takes over everything the hairstyle has below the cheek: the side locks, the back, and what hangs behind the shoulders.</summary>
internal sealed class LengthPieces
{
    private readonly int rows = 21;
    private readonly string[] wavyFront = ["...Lm......md...", "..Lmm......mmd..", "..Lmm......mmd..", "...mL......dm..."];
    private readonly string[] straightBack = ["...Lmmmmmmmmd...", "...Lmmdmmmmmd...", "...Lmmdmmmdmd...", "...Lmmmmmmdmd..."];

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

    // Below its ends a length takes away the hairstyle's own hair a column wider than it hangs itself, since waves swell out that far and a shorter length would leave their tips standing beside the cheeks.
    private HairPatch Make(int end, bool wavy)
        => new()
        {
            Underlying = true,
            Front = Rows(7, end, j => wavy ? wavyFront[j % 4] : "...Lm......md...", "...dd......dd...", "..xxxxxxxxxxxx.."),
            Side = Rows(6, end, j => !wavy ? "...Lmmmd........" : Full(j) ? "..Lmmmmd........" : "...Lmmmd........", wavy ? "...dd.dd........" : "...ddddd........", "..xxxxxx........"),
            Back = Rows(5, end, j => !wavy ? straightBack[j % 4] : Full(j) ? "..Lmmdmmmmdmmd.." : j % 4 == 0 ? "...Lmdmmmmdmd..." : "...Lmmdmmdmmd...", wavy ? "...dd.ddd.ddd..." : "...dddddddddd...", "..xxxxxxxxxxxx.."),
            Behind = end >= 12 ? Rows(5, end, j => wavy && Full(j) ? "..dddddddddddd.." : "...dddddddddd...", "...dddddddddd...", "..xxxxxxxxxxxx..") : Rows(5, 12, _ => "..xxxxxxxxxxxx..", "..xxxxxxxxxxxx..", "..xxxxxxxxxxxx.."),
        };

    // Waves swell out for two rows in every four from the jaw down, on the same rows in every view.
    private bool Full(int row)
        => row >= 9 && row % 4 is 1 or 2;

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
                "...mmmd.........",
                "...Lmmd.........",
                "...Lmmd.........",
                "...Lmmmd........",
                "...Lmmd.........",
                "..Lmmmd.........",
                "..dmmd..........",
                "...dd...........",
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
