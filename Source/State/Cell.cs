namespace Markwardt.TownSim;

/// <summary>A tile position.</summary>
/// <param name="X">The column.</param>
/// <param name="Y">The row.</param>
internal readonly record struct Cell(int X, int Y);

/// <summary>When the floor traps spring, which the host and every screen work out alike from the clock.</summary>
internal static class CellExtensions
{
    extension(Cell cell)
    {
        /// <summary>Gets what a trap on this tile is doing; neighbors spring one after another.</summary>
        /// <param name="minutes">The minute of the day.</param>
        /// <returns>The phase.</returns>
        public TrapPhase TrapPhaseAt(float minutes)
        {
            float turn = (minutes + ((cell.X + cell.Y) % 4)) % 4;
            return turn < 1.4f ? TrapPhase.Sprung : turn < 3 ? TrapPhase.Resting : TrapPhase.Warning;
        }
    }
}
