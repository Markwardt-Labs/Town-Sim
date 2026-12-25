namespace Markwardt.TownSim;

/// <summary>The drawings of one hairstyle. Each is rows of sixteen columns whose first row is two above the top of the skull (or more, by <see cref="Lift" />), written in letters: L, m and d for lit, base and shaded hair, h for a bright strand, a and A for a tie in the top's colour, and a dot for nothing.</summary>
internal sealed record HairArt
{
    /// <summary>Gets the hair over the head seen from the front.</summary>
    public IReadOnlyList<string> Front { get; init; } = [];

    /// <summary>Gets the hair seen in profile, facing right, which shows the character's right side.</summary>
    public IReadOnlyList<string> Side { get; init; } = [];

    /// <summary>Gets the hair of a style that differs from side to side as it is seen in profile facing left, which shows the character's left side, drawn facing right as the picture is before it is turned around; empty when that side is <see cref="Side" /> turned around.</summary>
    public IReadOnlyList<string> OtherSide { get; init; } = [];

    /// <summary>Gets the hair seen from behind.</summary>
    public IReadOnlyList<string> Back { get; init; } = [];

    /// <summary>Gets the hair that shows behind the neck and shoulders seen from the front.</summary>
    public IReadOnlyList<string> Behind { get; init; } = [];

    /// <summary>Gets how many rows higher than usual every drawing starts, for a style that stands tall, such as a beehive.</summary>
    public int Lift { get; init; }

    /// <summary>Gives the same style worn the other way round: the front and back drawings reversed and the two profiles swapped, so that a parting or a braid falls on the other side.</summary>
    /// <returns>The mirrored drawings.</returns>
    public HairArt Mirrored()
        => OtherSide.Count == 0
            ? this with { Front = Reverse(Front), Back = Reverse(Back), Behind = Reverse(Behind) }
            : this with { Front = Reverse(Front), Back = Reverse(Back), Behind = Reverse(Behind), Side = OtherSide, OtherSide = Side };

    /// <summary>Gives the same style with a patch laid over it.</summary>
    /// <param name="patch">The changes.</param>
    /// <returns>The patched drawings; a profile that differs from side to side when either the style or the patch has two.</returns>
    public HairArt Patched(HairPatch patch)
    {
        IReadOnlyList<string> otherBase = OtherSide.Count > 0 ? OtherSide : Side;
        IReadOnlyList<string> otherPatch = patch.OtherSide.Count > 0 ? patch.OtherSide : patch.Side;
        bool sided = OtherSide.Count > 0 || patch.OtherSide.Count > 0;

        return this with
        {
            Front = Lay(Front, patch.Front, patch),
            Side = Lay(Side, patch.Side, patch),
            OtherSide = sided ? Lay(otherBase, otherPatch, patch) : [],
            Back = Lay(Back, patch.Back, patch),
            Behind = Lay(Behind, patch.Behind, patch),
        };
    }

    private IReadOnlyList<string> Lay(IReadOnlyList<string> under, IReadOnlyList<string> over, HairPatch patch)
    {
        string[] rows = new string[Math.Max(under.Count, over.Count == 0 ? 0 : over.Count + Lift)];

        for (int j = 0; j < rows.Length; j++)
        {
            string below = j < under.Count ? under[j].PadRight(16, '.') : new string('.', 16);
            string above = j >= Lift && j - Lift < over.Count ? over[j - Lift].PadRight(16, '.') : new string('.', 16);
            char[] row = new char[16];

            for (int i = 0; i < 16; i++)
            {
                row[i] = above[i] switch
                {
                    '.' => below[i],
                    'x' => '.',
                    '1' or '2' or '3' or '4' or '5' or '6' => "LmdhsSz".Contains(below[i]) ? Recolored(above[i]) : below[i],
                    _ => above[i],
                };
            }

            rows[j] = new string(row);
        }

        return patch.Tip == '\0' || rows.Length == 0 ? rows : Tipped(rows, patch);
    }

    private char Recolored(char digit)
        => digit switch { '1' => 's', '2' => 'S', '3' => 'z', '4' => 'a', '5' => 'B', _ => 'A' };

    private string[] Tipped(string[] rows, HairPatch patch)
    {
        char[][] grid = [.. rows.Select(row => row.ToCharArray())];
        int from = patch.TipFrom + Lift;
        int[] ends = [.. Enumerable.Range(0, 16).Select(i => Enumerable.Range(0, grid.Length).LastOrDefault(j => j >= from && "Lmdh".Contains(grid[j][i]), -1))];

        // Strands take the colour a row further up in runs of two or three columns, so that the ends do not read as a band.
        string deeper = "0110110011100110";

        for (int i = 0; i < 16; i++)
        {
            int lowest = ends[i];

            // Only the lowest ends of hair that hangs together are ends: where a tail or a braid hangs past the nape, the nape takes no colour.
            for (int near = i - 1; near >= 0 && ends[near] >= 0; near--)
            {
                lowest = Math.Max(lowest, ends[near]);
            }

            for (int near = i + 1; near < 16 && ends[near] >= 0; near++)
            {
                lowest = Math.Max(lowest, ends[near]);
            }

            if (ends[i] < 0 || ends[i] < lowest - 1)
            {
                continue;
            }

            int depth = patch.TipRows + (deeper[i] - '0');

            for (int j = Math.Max(from, ends[i] - depth + 1); j <= ends[i]; j++)
            {
                if ("Lmdh".Contains(grid[j][i]))
                {
                    grid[j][i] = Dyed(patch.Tip, grid[j][i]);
                }
            }
        }

        return [.. grid.Select(row => new string(row))];
    }

    private char Dyed(char digit, char hair)
        => (digit is '1' or '2' or '3', hair) switch
        {
            (true, 'L' or 'h') => 'S',
            (true, 'd') => 'z',
            (true, _) => 's',
            (false, 'L' or 'h') => 'B',
            (false, 'd') => 'A',
            _ => 'a',
        };

    private IReadOnlyList<string> Reverse(IReadOnlyList<string> rows)
        => [.. rows.Select(row => new string([.. row.PadRight(16, '.').Reverse()]))];
}
