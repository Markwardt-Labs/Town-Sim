namespace Markwardt.TownSim;

/// <summary>The settlement's milestones and the wardens' monster tallies.</summary>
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

                if (goal.Gift is not null)
                {
                    world.Letters.Add(new Letter { Id = world.NextId++, From = "The valley", Text = $"For {goal.Name}, with the valley's thanks.", Gift = goal.Gift, Day = world.Day });
                }
            }
        }

        foreach (HuntInfo hunt in context.Catalog.Hunts)
        {
            if (world.Total("slain_" + hunt.Enemy) >= hunt.Goal && world.Hunted.Add(hunt.Enemy))
            {
                string enemy = context.Catalog.Enemies[hunt.Enemy].Name.ToLowerInvariant();
                string article = "aeiou".Contains(enemy[0]) ? "an" : "a";
                world.Letters.Add(new Letter { Id = world.NextId++, From = "The valley wardens", Text = $"{char.ToUpperInvariant(article[0])}{article[1..]} {enemy} has troubled the valley and been seen off {hunt.Goal} times over. With our thanks, something for your trouble.", Gift = hunt.Gift, Day = world.Day });
                context.Toast(null, "The wardens have sent something. Ask the courier for it.");
            }
        }
    }
}
