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
    }
}
