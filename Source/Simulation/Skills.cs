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

    /// <summary>Takes one of the two perks a skill offers at a level, or an honor, once the skill is that far along.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="perk">The perk's identifier.</param>
    void Choose(ISimContext context, PlayerState player, string perk);

    /// <summary>Sets a farmer's greatest health and fullness to what their skills, perks and the shrine give.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Refit(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Skills : ISkills
{
    /// <inheritdoc />
    public void Practice(ISimContext context, PlayerState player, SkillKind skill, int points)
    {
        // A studious friend makes it stick.
        if (points > 0 && context.Accompanied(player, CompanionKnack.Study))
        {
            points += Math.Max(1, points / 4);
        }

        if (points > 0 && context.Bonus(player, GearEffect.Studious) is > 0 and int studied)
        {
            points += ((points * studied) + 99) / 100;
        }

        if (points > 0)
        {
            points += ((points * context.Catalog.Lore(context.State.World, BookEffect.Practice, skill)) + 99) / 100;
        }

        int before = player.Level(skill);
        player.Practice[skill] = player.Practice.GetValueOrDefault(skill) + Math.Max(0, points);
        int level = player.Level(skill);

        if (level == before)
        {
            return;
        }

        Refit(context, player);

        if (before < 10 && level == 10)
        {
            context.State.World.Count("masteries");
        }

        context.Toast(player.Id, $"{skill} is now level {level}!");
        context.Effect("levelup", player.Map, player.X, player.Y - 1.9f);
        context.Sound("level", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public bool Lucky(ISimContext context, PlayerState player, SkillKind skill, int percent)
    {
        int chance = (player.Level(skill) * percent) + (player.Ring == "diamond_ring" ? 10 : 0) + (player.Role.Length > 0 && context.Catalog.Roles.FirstOrDefault(role => role.Id == player.Role)?.Skill == skill ? 5 : 0);
        return chance > 0 && context.Random.Next(100) < chance;
    }

    /// <inheritdoc />
    public void Choose(ISimContext context, PlayerState player, string perk)
    {
        if (context.Catalog.Perks.FirstOrDefault(known => known.Id == perk) is not { } info || player.Level(info.Skill) < info.Level
            || (info.Honor is { } honor ? player.Perks.Contains(perk) || !context.State.World.Achievements.Contains(honor) : context.Catalog.Perks.Any(other => other.Honor is null && other.Skill == info.Skill && other.Level == info.Level && player.Perks.Contains(other.Id))))
        {
            return;
        }

        player.Perks.Add(perk);
        Refit(context, player);
        context.Toast(player.Id, $"{info.Name}: {info.Description}");
        context.Sound("level", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Refit(ISimContext context, PlayerState player)
    {
        HashSet<string> boons = context.State.World.Boons;
        WorldFacts world = context.State.World;
        player.Stride = (context.Catalog.Lore(world, BookEffect.Stride) + context.Bonus(player, GearEffect.Stride)) / 10f;
        int health = 100 + context.Catalog.Lore(world, BookEffect.Health) + (player.Level(SkillKind.Combat) * 5) + (player.Perks.Contains("guardian") ? 30 : 0) + context.Bonus(player, GearEffect.Vitality) + (boons.Contains("heart") ? 30 : 0) + (player.Petals.Count * 5);
        int fullness = 1000 + context.Catalog.Lore(world, BookEffect.Larder) + (boons.Contains("sun") ? 120 : 0) + (player.Petals.Count * 50);

        // What is gained is there to use at once, though not by someone who is down.
        if (player.Activity != PlayerActivity.Downed)
        {
            player.Health = Math.Max(0, player.Health + health - player.MaxHealth);
        }

        player.MaxHealth = health;
        player.Fullness = Math.Max(0, player.Fullness + fullness - player.MaxFullness);
        player.MaxFullness = fullness;
    }
}
