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

    /// <summary>Has the stonemason split a geode, for a small fee.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who holds the geode.</param>
    void Crack(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Quarry(ISkills skills, ILibrary library) : IQuarry
{
    /// <inheritdoc />
    public void Break(ISimContext context, PlayerState? player, MapState map, Cell target, MapObject rock)
    {
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        float x = target.X + 0.5f;
        float y = target.Y + 0.7f;
        bool guided = player is not null && context.Accompanied(player, CompanionKnack.Stone);
        int gleam = player?.Enchanted("gleam") == true ? 1 : 0;

        // The companion's one extra comes out of the vein for ore, and out of the stone otherwise.
        Gather(context, "stone", context.Random.Next(1, 4) + (rock.Kind != ObjectKind.Ore ? (guided ? 1 : 0) + gleam : 0)
            + (context.Fortune(BookEffect.Stone) ? 1 : 0), map, x, y);
        library.Seek(context, player, rock.Kind == ObjectKind.Ore ? "surgeon" : "quarry");

        if (rock.Kind == ObjectKind.Ore)
        {
            context.Effect("glitter", map.Id, x, y - 0.3f);
            string ore = rock.Item switch { "ore_crystal" => "crystal", "ore_obsidian" => "obsidian", "ore_opal" => "fire_opal", "ore_lodestone" => "lodestone", "ore_skystone" => "skystone", "ore_moonstone" => "moonstone", "ore_sulphur" => "sulfur", "ore_saltcrust" => "mineral_salts", _ => rock.Item[4..] + "_ore" };
            int keen = player?.Keenness(context.State.Minutes) ?? 0;
            int extra = keen + (player is not null && skills.Lucky(context, player, SkillKind.Mining, 3) ? 1 : 0)
                + (player?.ActiveBrew(context.State.Minutes) == BrewKind.Fortune ? 1 : 0)
                + (player?.Perks.Contains("miner") == true ? 1 : 0) + (context.State.World.Boons.Contains("delver") ? 1 : 0)
                + (guided ? 1 : 0) + gleam + (context.State.World.Works.Contains("drill") ? 1 : 0)
                + (player?.Perks.Contains("hoardkeeper") == true && context.Random.Next(4) == 0 ? 1 : 0)
                + (player is not null && context.Random.Next(100) < context.Catalog.Worn(player, GearEffect.OreLuck) ? 1 : 0);
            if (rock.Item == "ore_cogs")
            {
                // Whole parts come out of it, so skill gets no more than one extra, and now and then a spring is still coiled inside.
                context.Drop("brass_cog", 1 + Math.Min(1, extra), map.Id, x - 0.3f, y);

                if (context.Random.Next(3) == 0)
                {
                    context.Drop("coil_spring", 1, map.Id, x, y - 0.2f);
                }
            }
            else
            {
                // A fire opal or a moonstone is too fine a thing for any amount of skill to get more than one more out of a seam.
                context.Drop(ore, rock.Item is "ore_opal" or "ore_moonstone" ? 1 + Math.Min(1, extra) : (rock.Item == "ore_crystal" ? 1 : context.Random.Next(2, 5)) + extra, map.Id, x - 0.3f, y);
            }
        }

        if (player is not null)
        {
            skills.Practice(context, player, SkillKind.Mining, rock.Kind == ObjectKind.Ore ? 8 : 4);
        }

        Glint(context, map, x, y, player?.Perks.Contains("prospector") == true);

        if (rock.Kind == ObjectKind.Rock)
        {
            context.Windfall(map, ObjectKind.Rock, x, y);
        }

        // Geodes lie in the high country, under the sea and well down the mine.
        if ((map.AreaAt(x, y) is "highlands" or "frostpeak" or "reef" or "volcano" || (map.Id.StartsWith("mine", StringComparison.Ordinal) && int.Parse(map.Id[4..]) >= 6)) && context.Random.Next(14) == 0)
        {
            context.Drop("geode", 1, map.Id, x, y + 0.2f);
        }

        if (context.Random.Next(8) == 0 || (rock.Kind == ObjectKind.Ore && context.Random.Next(3) == 0))
        {
            context.Drop("coal", 1, map.Id, x + 0.3f, y);
        }

        // An infested floor keeps its way down until the last thing on it is gone.
        bool held = map.Theme == "infested" && context.State.Enemies.Any(enemy => enemy.Map == map.Id);

        if (!held && map.Id.StartsWith("mine", StringComparison.Ordinal) && !map.Objects.Values.Any(other => other.Kind == ObjectKind.LadderDown))
        {
            int remaining = map.Objects.Values.Count(other => other.Kind is ObjectKind.Rock or ObjectKind.Ore);

            if (remaining == 0 || context.Random.Next(9) == 0)
            {
                map.Objects[map.Index(target)] = new MapObject { Kind = ObjectKind.LadderDown, Item = "ladder_down", Health = 1 };
                context.Toast(null, "A ladder down!");
            }
        }
    }

    /// <inheritdoc />
    public void Crack(ISimContext context, PlayerState player)
    {
        string[] finds = ["amethyst", "topaz", "emerald", "ruby", "diamond", "crystal", "gold_ore", "iron_ore", "copper_ore", "coal", "fossil", "ancient_coin", "rune_tablet"];
        int[] weights = [14, 14, 7, 5, 2, 8, 12, 14, 12, 8, 2, 4, 1];

        if (context.State.World.Money < 25)
        {
            context.Toast(player.Id, "Cracking a geode costs 25g.");
            return;
        }

        int roll = context.Random.Next(weights.Sum());
        int index = 0;

        while (roll >= weights[index])
        {
            roll -= weights[index];
            index++;
        }

        string find = finds[index];
        int count = (find.EndsWith("_ore", StringComparison.Ordinal) || find == "coal" ? context.Random.Next(3, 8) : 1) * (context.Fortune(BookEffect.Geodes) ? 2 : 1);
        context.State.World.Money -= 25;
        player.Inventory.Remove("geode");
        context.Give(player, find, count);
        context.State.World.Count("geodes");
        library.Seek(context, player, "geodes");
        context.Toast(player.Id, $"Inside the geode: {context.Catalog.Items[find].Name.ToLowerInvariant()}{(count > 1 ? " x" + count : "")}!");
        context.Sound("mine", player.Map, player.X, player.Y);
    }

    private void Gather(ISimContext context, string item, int count, MapState map, float x, float y)
    {
        context.State.World.Count(item, count);
        context.Drop(item, count, map.Id, x, y);
    }

    // Now and then a rock hides a gem, rarer and finer the deeper it lies, or a relic.
    private void Glint(ISimContext context, MapState map, float x, float y, bool prospecting)
    {
        int floor = map.Id.StartsWith("mine", StringComparison.Ordinal) ? int.Parse(map.Id[4..]) : 0;

        if (context.Random.Next(200) < (floor > 0 ? 12 + floor : 4) * (prospecting ? 2 : 1))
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
            string[] relics = [.. context.Catalog.Collectibles.Where(id => context.Catalog.Items[id].Kind == ItemKind.Artifact && id != "doubloon" && !context.Catalog.Curios.Contains(id))];
            context.Drop(relics[context.Random.Next(relics.Length)], 1, map.Id, x, y - 0.3f);
        }
    }
}
