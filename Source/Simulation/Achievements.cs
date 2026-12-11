namespace Markwardt.TownSim;

/// <summary>The settlement's milestones.</summary>
internal interface IAchievements
{
    /// <summary>Rewards every milestone newly reached.</summary>
    /// <param name="context">The game.</param>
    void Check(ISimContext context);
}

/// <inheritdoc />
internal sealed class Achievements : IAchievements
{
    /// <inheritdoc />
    public void Check(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (AchievementInfo goal in context.Catalog.Achievements)
        {
            if (world.Total(goal.Total) >= goal.Goal && world.Achievements.Add(goal.Id))
            {
                world.Money += goal.Reward;
                context.Announce($"Achievement: {goal.Name}! {goal.Description}. ({goal.Reward}g)");
            }
        }
    }
}
