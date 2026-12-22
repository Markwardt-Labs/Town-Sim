namespace Markwardt.TownSim;

internal sealed partial class GameMenu
{
    private void TownHall(VBoxContainer page, GameState state)
    {
        WorldFacts world = state.World;
        ICatalog catalog = services.Catalog;

        foreach (StandingInfo standing in catalog.Standings)
        {
            int level = catalog.StandingLevel(world, standing.Id);
            int points = catalog.StandingPoints(world, standing.Id);
            string next = level < standing.Thresholds.Count ? $", {standing.Thresholds[level] - points} to {standing.Levels[level]}" : "";
            Note(page, $"{standing.Name}: {(level == 0 ? "None" : standing.Levels[level - 1])}", 8, services.Ui.Heading);
            Note(page, $"{points} points{next}", 6, null, 280);

            // Only what has been reached and what the next level brings, not the whole road ahead.
            foreach (UnlockInfo unlock in catalog.Unlocks.Where(known => known.Axis == standing.Id && (known.Level <= level + 1 || catalog.Unlocked(world, known.Id))))
            {
                string name = standing.Levels[Math.Clamp(unlock.Level, 1, standing.Levels.Count) - 1];
                Note(page, $"- {name}: {unlock.Name}", 7, catalog.Unlocked(world, unlock.Id) ? services.Ui.Good : null, 280);
            }
        }

        if (world.Annals.Count > 0)
        {
            Note(page, "Chronicle", 8, services.Ui.Heading);

            foreach (AnnalEntry entry in world.Annals.AsEnumerable().Reverse().Take(60))
            {
                Note(page, $"Day {entry.Day}: {entry.Text}", 6, null, 280);
            }
        }
    }
}
