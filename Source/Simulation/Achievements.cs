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
    private readonly Dictionary<string, string> slain = [];

    /// <inheritdoc />
    public void Check(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (AchievementInfo goal in context.Catalog.Achievements)
        {
            if (world.Total(goal.Total) >= goal.Goal && world.Achievements.Add(goal.Id))
            {
                world.Money += goal.Reward;
                world.Count("achievement_gold", goal.Reward);
                context.Announce($"Achievement: {goal.Name}! {goal.Description}. ({goal.Reward}g)");

                if (goal.Gift is not null)
                {
                    world.Letters.Add(new Letter { Id = world.NextId++, From = "The valley", Text = $"For {goal.Name}, with the valley's thanks.", Gift = goal.Gift, Day = world.Day });
                }
            }
        }

        foreach (HuntInfo hunt in context.Catalog.Hunts)
        {
            if (world.Total(Slain(hunt.Enemy)) >= hunt.Goal && world.Hunted.Add(hunt.Enemy))
            {
                string enemy = context.Catalog.Enemies[hunt.Enemy].Name.ToLowerInvariant();
                string article = "aeiou".Contains(enemy[0]) ? "an" : "a";
                world.Letters.Add(new Letter { Id = world.NextId++, From = "The valley wardens", Text = $"{char.ToUpperInvariant(article[0])}{article[1..]} {enemy} has troubled the valley and been seen off {hunt.Goal} times over. With our thanks, something for your trouble.", Gift = hunt.Gift, Day = world.Day });
                context.Toast(null, "The wardens have sent something. Ask the courier for it.");
            }
        }
    }

    private string Slain(string enemy)
    {
        if (!slain.TryGetValue(enemy, out string? key))
        {
            slain[enemy] = key = "slain_" + enemy;
        }

        return key;
    }
}
