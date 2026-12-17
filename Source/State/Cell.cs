namespace Markwardt.TownSim;

/// <summary>A tile position.</summary>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
internal readonly record struct Cell(int X, int Y);

/// <summary>When the floor traps spring, which the host and every screen work out alike from the trap clock, a count of real seconds.</summary>
internal static class CellExtensions
{
    extension(Cell cell)
    {
        /// <summary>Gets what a trap on this tile is doing; neighbors spring one after another, and each shows a long warning before it springs.</summary>
        /// <param name="seconds">The trap clock, in seconds.</param>
        /// <returns>The phase.</returns>
        public TrapPhase TrapPhaseAt(float seconds)
        {
            float turn = (seconds + ((cell.X + cell.Y) % 4 * 1.5f)) % 6;
            return turn < 2.5f ? TrapPhase.Resting : turn < 4.5f ? TrapPhase.Warning : TrapPhase.Sprung;
        }

        /// <summary>Finds the tile a farmer standing here can use something on when the pointer is at another: the pointed tile when it is the farmer's own or next to it, else the neighbor, diagonal ones included, that lies the way the pointer does.</summary>
        /// <param name="pointed">The tile under the pointer.</param>
        /// <returns>The tile.</returns>
        public Cell Reaching(Cell pointed)
        {
            int dx = pointed.X - cell.X;
            int dy = pointed.Y - cell.Y;
            int far = Math.Max(Math.Abs(dx), Math.Abs(dy));

            return far <= 1 ? pointed : new Cell(cell.X + (int)MathF.Round((float)dx / far), cell.Y + (int)MathF.Round((float)dy / far));
        }
    }
}
