namespace Markwardt.TownSim;

/// <summary>What the settlement remembers of the festivals it has held, and the letters villagers send with the seasons, for the story to speak of.</summary>
internal static class FestivalResults
{
    extension(ISimContext context)
    {
        /// <summary>Notes that a festival was held, and whether anyone took part, as facts and counts the story can ask about ("fest_" and the festival's name in lower case with underscores, then "_played").</summary>
        /// <param name="holiday">The festival that ended, or null when it was not a festival day.</param>
        /// <param name="played">Whether any farmer took part.</param>
        public void Remember(string? holiday, bool played)
        {
            if (holiday is null)
            {
                return;
            }

            string slug = holiday.ToLowerInvariant().Replace(' ', '_');
            WorldFacts world = context.State.World;
            world.Totals["fact_fest_" + slug] = 1;
            world.Count("fest_" + slug);

            if (played)
            {
                world.Totals["fact_fest_" + slug + "_played"] = 1;
                world.Count("fest_" + slug + "_played");
            }
        }

        /// <summary>Posts the letters villagers write on this day of the season, once for each year, to those who live in the settlement and whose conditions hold.</summary>
        public void PostSeasonLetters()
        {
            WorldFacts world = context.State.World;

            foreach (LetterInfo info in context.Catalog.Tales.Letters.Where(letter => letter.Season == world.Season && letter.Day == world.DayOfSeason))
            {
                string sent = $"letter_{info.Id}";

                if (world.Total(sent) >= world.Year || !context.Lives(info.From) || !context.Holds(null, context.State.Villagers[info.From], info.Needs))
                {
                    continue;
                }

                world.Totals[sent] = world.Year;
                VillagerState writer = context.State.Villagers[info.From];
                world.Letters.Add(new Letter
                {
                    Id = world.NextId++,
                    From = context.Catalog.Villager(info.From)!.Name,
                    Text = context.Fill(info.Text, null, writer),
                    Gift = info.Gift,
                    Day = world.Day,
                });
            }
        }
    }
}
