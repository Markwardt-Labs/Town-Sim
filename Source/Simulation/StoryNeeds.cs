namespace Markwardt.TownSim;

/// <summary>Questions about whether a farmer, a speaker and the settlement stand as a piece of authored story content asks, on top of the conditions of the folk content.</summary>
internal static class StoryNeeds
{
    extension(ISimContext context)
    {
        /// <summary>Tells whether every condition of a list holds for a farmer and the villager speaking.</summary>
        /// <param name="player">The farmer, or null when the question is only about the settlement.</param>
        /// <param name="speaker">The villager speaking, or null when none is.</param>
        /// <param name="needs">The conditions.</param>
        /// <returns>True when all of them hold, which a list with none does.</returns>
        public bool Holds(PlayerState? player, VillagerState? speaker, IReadOnlyList<string> needs)
            => needs.All(need => context.Holds(player, speaker, need));

        /// <summary>Tells whether a condition holds: those of the settlement ("project:", "work:", "villager:", "season:", "area:", "total:", "tie:"), and "fact:" or "nofact:" for a choice made in a story, "weather:", "phase:", "festival" (or "festival:" and the name with underscores), "year:", "tier:", "home:", "residents:", "money:", "day:", "hearts:" a villager and the least hearts, "worn:" warm, cold or combat, "helmet", "armor", "hat", "held:" an item, "meal" (or "meal:" a word in the dish's name), "buff:", "mealtier:", "map:" and "at:" for where the farmer stands, "skill:" a kind and a level, "pets:", "role:", "travel", "hungry", "hurt", and for the speaker "mood:", "partner", "following" and "tied:" a kind of tie.</summary>
        /// <param name="player">The farmer, or null when the question is only about the settlement.</param>
        /// <param name="speaker">The villager speaking, or null when none is.</param>
        /// <param name="need">The condition.</param>
        /// <returns>True when it holds; a condition that needs a farmer or a speaker who is not there does not.</returns>
        public bool Holds(PlayerState? player, VillagerState? speaker, string need)
        {
            string[] parts = need.Split(':');
            WorldFacts world = context.State.World;
            System.Globalization.CultureInfo culture = System.Globalization.CultureInfo.InvariantCulture;

            bool Same(string value)
                => string.Equals(value, parts.ElementAtOrDefault(1), StringComparison.OrdinalIgnoreCase);

            int Number(int at)
                => int.Parse(parts[at], culture);

            return parts[0] switch
            {
                "fact" => world.Total("fact_" + parts[1]) > 0,
                "rep" => context.Catalog.StandingLevel(world, parts[1]) >= Number(2),
                "unlock" => context.Catalog.Unlocked(world, parts[1]),
                "event" => world.Total("tev_on_" + parts[1]) > 0 && (parts.Length == 2 || world.Total("tev_day") >= Number(2)),
                "variant" => world.Total("tev_variant") == Number(1) && world.Totals.Keys.Any(key => key.StartsWith("tev_on_", StringComparison.Ordinal) && world.Totals[key] > 0),
                "after" => world.Total("tev_" + parts[1]) > 0,
                "nofact" => world.Total("fact_" + parts[1]) == 0,
                "weather" => Same(world.Weather.ToString()),
                "phase" => Same(context.State.Phase.ToString()),
                "festival" => parts.Length == 1 ? world.Holiday is not null : world.Holiday is { } holiday && string.Equals(holiday.Replace(' ', '_'), parts[1], StringComparison.OrdinalIgnoreCase),
                "dayofseason" => world.DayOfSeason == Number(1),
                "year" => world.Year >= Number(1),
                "tier" => world.Tier >= Number(1),
                "home" => world.HomeTier >= Number(1),
                "residents" => context.State.Villagers.Values.Count(villager => villager.Arrived) >= Number(1),
                "money" => world.Money >= Number(1),
                "day" => world.Day >= Number(1),
                "hearts" => player is not null && (player.Relationships.GetValueOrDefault(parts[1])?.Hearts ?? 0) >= Number(2),
                "worn" => player is not null && Same(player.Worn.ToString()),
                "helmet" => player?.HelmetOn == true,
                "armor" => player?.Armor is not null,
                "hat" => player?.Hat is not null,
                "held" => player?.Held == parts[1],
                "meal" => player is { Meal.Length: > 0 } && player.Buffs.Count > 0 && (parts.Length == 1 || player.Meal.Contains(parts[1], StringComparison.OrdinalIgnoreCase)),
                "buff" => player is not null && Enum.TryParse(parts[1], true, out BuffKind buff) && player.Buffs.ContainsKey(buff),
                "mealtier" => player is not null && player.MealTier >= Number(1),
                "map" => player is not null && (player.Map == parts[1] || player.Map.StartsWith(parts[1] + "_", StringComparison.Ordinal)),
                "at" => player is not null && context.State.AreaOf(player) is { } area && (area == parts[1] || area.StartsWith(parts[1] + "_", StringComparison.Ordinal)),
                "skill" => player is not null && Enum.TryParse(parts[1], true, out SkillKind skill) && player.Level(skill) >= Number(2),
                "pets" => player is not null && context.State.Pets.Count(pet => pet.Follows == player.Id) >= Number(1),
                "role" => player is not null && Same(player.Role),
                "travel" => player is { Boarding.Length: > 0 } || player?.Afloat == true,
                "hungry" => player is not null && player.Hunger != Hunger.Fed,
                "hurt" => player is not null && player.Health * 2 < player.MaxHealth,
                "mood" => speaker is not null && Same(speaker.Mood),
                "sick" => speaker is not null && context.Ill(speaker.Id),
                "danger" => player is not null && context.State.Enemies.Any(enemy => enemy.Map == player.Map && MathF.Abs(enemy.X - player.X) < 8 && MathF.Abs(enemy.Y - player.Y) < 8),
                "partner" => speaker is not null && player is not null && speaker.Partner == player.Id,
                "following" => speaker is not null && player is not null && speaker.Following == player.Id,
                "tied" => speaker is not null && context.State.Folk.Ties.Any(tie => (tie.A == speaker.Id || tie.B == speaker.Id) && tie.Kind.ToString().Equals(parts[1], StringComparison.OrdinalIgnoreCase) && context.Lives(tie.A == speaker.Id ? tie.B : tie.A)),
                _ => context.Holds(need),
            };
        }

        /// <summary>Fills in the places a writer left in a line for what the farmer is doing: "{player}", "{meal}", "{held}", "{hat}", "{pet}", "{kin}" (the neighbor the speaker is closest to), "{season}" and "{place}" (where the farmer stands).</summary>
        /// <param name="text">The line.</param>
        /// <param name="player">The farmer.</param>
        /// <param name="speaker">The villager speaking, or null.</param>
        /// <returns>The line as it is said.</returns>
        public string Fill(string text, PlayerState? player, VillagerState? speaker)
        {
            if (!text.Contains('{', StringComparison.Ordinal))
            {
                return text;
            }

            string Named(string? item)
                => item is not null && context.Catalog.Items.TryGetValue(item, out ItemInfo? known) ? known.Name.ToLowerInvariant() : "something";

            WorldFacts world = context.State.World;
            string? kin = speaker is null ? null : context.Kin(speaker.Id);

            return System.Text.RegularExpressions.Regex.Replace(text, @"\{total:([a-z_]+)\}", found => world.Total(found.Groups[1].Value).ToString(System.Globalization.CultureInfo.InvariantCulture))
                .Replace("{remedy}", speaker is null ? "something warm" : Named(context.Remedy(speaker.Id)), StringComparison.Ordinal)
                .Replace("{year}", world.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal)
                .Replace("{player}", player?.Name ?? "friend", StringComparison.Ordinal)
                .Replace("{meal}", Named(player?.Meal), StringComparison.Ordinal)
                .Replace("{held}", Named(player?.Held), StringComparison.Ordinal)
                .Replace("{hat}", Named(player?.Hat), StringComparison.Ordinal)
                .Replace("{pet}", player is null ? "that pet" : context.State.Pets.FirstOrDefault(pet => pet.Follows == player.Id)?.Name ?? "that pet", StringComparison.Ordinal)
                .Replace("{kin}", kin is null ? "a neighbor" : context.Catalog.Villager(kin)?.Name ?? "a neighbor", StringComparison.Ordinal)
                .Replace("{season}", context.State.World.Season.ToString().ToLowerInvariant(), StringComparison.Ordinal)
                .Replace("{place}", player?.Map.Replace('_', ' ') ?? "here", StringComparison.Ordinal);
        }

        /// <summary>Finds the villager a speaker has a tie of a kind with, the warmest first, who lives in the settlement.</summary>
        /// <param name="speaker">The villager speaking.</param>
        /// <param name="kind">The kind of tie, or null for any.</param>
        /// <returns>The other villager's identifier, or null when there is none.</returns>
        public string? Kin(string speaker, TieKind? kind = null)
            => context.State.Folk.Ties.Where(tie => (tie.A == speaker || tie.B == speaker) && (kind is null || tie.Kind == kind) && context.Lives(tie.A == speaker ? tie.B : tie.A))
                .OrderByDescending(tie => tie.Strength).Select(tie => tie.A == speaker ? tie.B : tie.A).FirstOrDefault();
    }
}
