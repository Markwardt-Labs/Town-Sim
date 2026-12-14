namespace Markwardt.TownSim;

/// <summary>A game of Acorns and Berries: four in a row in an upright frame, the acorns against the berries.</summary>
internal sealed record MatchState
{
    /// <summary>Gets how many columns the frame has.</summary>
    public static int Columns => 7;

    /// <summary>Gets how many rows the frame has.</summary>
    public static int Rows => 6;

    /// <summary>Gets the farmer who opened the game, who plays the acorns.</summary>
    public required string Player { get; init; }

    /// <summary>Gets the map the game is played on.</summary>
    public required string Map { get; init; }

    /// <summary>Gets or sets the other farmer, who plays the berries, or null.</summary>
    public string? Rival { get; set; }

    /// <summary>Gets or sets the neighbor playing the berries, "house" for the table's own game, or null.</summary>
    public string? Neighbor { get; set; }

    /// <summary>Gets the table the game is played at, or null for a game got up with a neighbor where they stand.</summary>
    public Cell? Table { get; init; }

    /// <summary>Gets or sets the pieces, row by row from the top: 0 empty, 1 acorn, 2 berry.</summary>
    public int[] Board { get; set; } = new int[42];

    /// <summary>Gets or sets whose move it is, 1 or 2.</summary>
    public int Turn { get; set; } = 1;

    /// <summary>Gets or sets who opened this round, 1 or 2.</summary>
    public int Opener { get; set; } = 1;

    /// <summary>Gets or sets how many rounds have been started.</summary>
    public int Round { get; set; } = 1;

    /// <summary>Gets or sets where the last piece came to rest, or -1.</summary>
    public int Last { get; set; } = -1;

    /// <summary>Gets or sets how the round came out: 0 still going, 1 or 2 the winner, 3 a draw.</summary>
    public int Result { get; set; }

    /// <summary>Gets or sets how long the computer's side is still thinking, in seconds.</summary>
    public float Thinking { get; set; }

    /// <summary>Gets a value indicating whether there is somebody to play against.</summary>
    [JsonIgnore]
    public bool Matched => Rival is not null || Neighbor is not null;

    /// <summary>Gets a value indicating whether a farmer takes part.</summary>
    /// <param name="player">The farmer.</param>
    /// <returns>Whether they are one of the two sides.</returns>
    public bool Holds(string player)
        => Player == player || Rival == player;

    /// <summary>Gets the side a farmer plays.</summary>
    /// <param name="player">The farmer.</param>
    /// <returns>1 or 2, or 0 for somebody not playing.</returns>
    public int SideOf(string player)
        => Player == player ? 1 : Rival == player ? 2 : 0;

    /// <summary>Gets where a piece dropped down a column would come to rest.</summary>
    /// <param name="column">The column, from the left.</param>
    /// <returns>The place on the board, or -1 when the column is full or there is no such column.</returns>
    public int Landing(int column)
    {
        if (column < 0 || column >= Columns)
        {
            return -1;
        }

        for (int row = Rows - 1; row >= 0; row--)
        {
            if (Board[(row * Columns) + column] == 0)
            {
                return (row * Columns) + column;
            }
        }

        return -1;
    }

    /// <summary>Gets the run of four or more through a place, if a side's piece there would make one.</summary>
    /// <param name="place">The place on the board.</param>
    /// <param name="side">The side whose piece is, or would be, there.</param>
    /// <returns>The places of the run, or nothing.</returns>
    public IReadOnlyList<int> Run(int place, int side)
    {
        int column = place % Columns;
        int row = place / Columns;

        foreach ((int across, int down) in (ReadOnlySpan<(int, int)>)[(1, 0), (0, 1), (1, 1), (1, -1)])
        {
            List<int> run = [place];

            foreach (int way in (ReadOnlySpan<int>)[1, -1])
            {
                for (int step = 1; ; step++)
                {
                    int x = column + (across * step * way);
                    int y = row + (down * step * way);

                    if (x < 0 || x >= Columns || y < 0 || y >= Rows || Board[(y * Columns) + x] != side)
                    {
                        break;
                    }

                    run.Add((y * Columns) + x);
                }
            }

            if (run.Count >= 4)
            {
                return run;
            }
        }

        return [];
    }
}

/// <summary>What can be told about a table game as read from a file or a host.</summary>
internal static class MatchStateExtensions
{
    extension(MatchState match)
    {
        /// <summary>Gets a value indicating whether the board has all its places.</summary>
        public bool IsWhole => match.Board.Length == 42;
    }
}
