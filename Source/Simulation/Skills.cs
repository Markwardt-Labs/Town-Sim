namespace Markwardt.TownSim;

/// <summary>What the players get better at by doing it.</summary>
internal interface ISkills
{
    /// <summary>Adds practice to a skill, telling the player when it reaches a new level.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="skill">The skill.</param>
    /// <param name="points">The practice.</param>
    void Practice(ISimContext context, PlayerState player, SkillKind skill, int points);

    /// <summary>Takes a chance that grows with the level of a skill.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="skill">The skill.</param>
    /// <param name="percent">The chance each level adds.</param>
    /// <returns>True when luck was with them.</returns>
    bool Lucky(ISimContext context, PlayerState player, SkillKind skill, int percent);
}

/// <inheritdoc />
internal sealed class Skills : ISkills
{
    /// <inheritdoc />
    public void Practice(ISimContext context, PlayerState player, SkillKind skill, int points)
    {
        int before = player.Level(skill);
        player.Practice[skill] = player.Practice.GetValueOrDefault(skill) + Math.Max(0, points);
        int level = player.Level(skill);

        if (level == before)
        {
            return;
        }

        if (skill == SkillKind.Combat)
        {
            int health = 100 + (level * 5);
            player.Health += health - player.MaxHealth;
            player.MaxHealth = health;
        }

        context.Toast(player.Id, $"{skill} is now level {level}!");
        context.Sound("level", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public bool Lucky(ISimContext context, PlayerState player, SkillKind skill, int percent)
    {
        int chance = (player.Level(skill) * percent) + (player.Ring == "diamond_ring" ? 10 : 0);
        return chance > 0 && context.Random.Next(100) < chance;
    }
}
