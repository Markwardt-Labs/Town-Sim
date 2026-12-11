namespace Markwardt.TownSim;

/// <summary>Breaking rocks and ore, whether by pickaxe or by blast.</summary>
internal interface IQuarry
{
    /// <summary>Removes a broken rock or ore and gives what it held.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who broke it, or null if they have left.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="rock">What stood there.</param>
    void Break(ISimContext context, PlayerState? player, MapState map, Cell target, MapObject rock);
}

/// <inheritdoc />
internal sealed class Quarry(ISkills skills) : IQuarry
{
    /// <inheritdoc />
    public void Break(ISimContext context, PlayerState? player, MapState map, Cell target, MapObject rock)
    {
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        float x = target.X + 0.5f;
        float y = target.Y + 0.7f;
        Gather(context, "stone", context.Random.Next(1, 4), map, x, y);

        if (rock.Kind == ObjectKind.Ore)
        {
            string ore = rock.Item == "ore_crystal" ? "crystal" : rock.Item[4..] + "_ore";
            bool keen = player?.ActiveBuff(context.State.Minutes) == BuffKind.Miner;
            int extra = (keen ? 1 : 0) + (player is not null && skills.Lucky(context, player, SkillKind.Mining, 3) ? 1 : 0);
            context.Drop(ore, (rock.Item == "ore_crystal" ? 1 : context.Random.Next(2, 5)) + extra, map.Id, x - 0.3f, y);
        }

        if (player is not null)
        {
            skills.Practice(context, player, SkillKind.Mining, rock.Kind == ObjectKind.Ore ? 8 : 4);
        }

        Glint(context, map, x, y);

        if (context.Random.Next(8) == 0 || (rock.Kind == ObjectKind.Ore && context.Random.Next(3) == 0))
        {
            context.Drop("coal", 1, map.Id, x + 0.3f, y);
        }

        if (map.Id.StartsWith("mine", StringComparison.Ordinal) && !map.Objects.Values.Any(other => other.Kind == ObjectKind.LadderDown))
        {
            int remaining = map.Objects.Values.Count(other => other.Kind is ObjectKind.Rock or ObjectKind.Ore);

            if (remaining == 0 || context.Random.Next(9) == 0)
            {
                map.Objects[map.Index(target)] = new MapObject { Kind = ObjectKind.LadderDown, Item = "ladder_down", Health = 1 };
                context.Toast(null, "A ladder down!");
            }
        }
    }

    private void Gather(ISimContext context, string item, int count, MapState map, float x, float y)
    {
        context.State.World.Count(item, count);
        context.Drop(item, count, map.Id, x, y);
    }

    // Now and then a rock hides a gem, rarer and finer the deeper it lies, or a relic.
    private void Glint(ISimContext context, MapState map, float x, float y)
    {
        int floor = map.Id.StartsWith("mine", StringComparison.Ordinal) ? int.Parse(map.Id[4..]) : 0;

        if (context.Random.Next(200) < (floor > 0 ? 12 + floor : 4))
        {
            List<string> gems = ["amethyst", "topaz"];

            if (floor >= 4)
            {
                gems.Add("emerald");
            }

            if (floor >= 8)
            {
                gems.Add("ruby");
            }

            if (floor >= 10)
            {
                gems.Add("diamond");
            }

            context.Drop(gems[context.Random.Next(gems.Count)], 1, map.Id, x, y - 0.3f);
        }
        else if (context.Random.Next(100) == 0)
        {
            string[] relics = [.. context.Catalog.Collectibles.Where(id => context.Catalog.Items[id].Kind == ItemKind.Artifact)];
            context.Drop(relics[context.Random.Next(relics.Length)], 1, map.Id, x, y - 0.3f);
        }
    }
}
