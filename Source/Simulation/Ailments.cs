namespace Markwardt.TownSim;

/// <summary>The days a villager is ill in bed, and the errand of bringing them what would set them right, and the days one is away on the ferry and writes home with a souvenir.</summary>
internal static class Ailments
{
    private static string[] Remedies { get; } = ["mushroom_soup", "mint_tea", "health_potion", "propolis_salve", "honey", "moss_poultice"];

    extension(ISimContext context)
    {
        /// <summary>Tells whether a villager is ill in bed today.</summary>
        /// <param name="villager">The villager.</param>
        /// <returns>True when they are.</returns>
        public bool Ill(string villager)
            => context.State.World.Total("sick_" + villager) > 0;

        /// <summary>Finds what would set an ill villager right, which is the same for the whole of an illness.</summary>
        /// <param name="villager">The villager.</param>
        /// <returns>The item.</returns>
        public string Remedy(string villager)
            => Remedies[(villager.Sum(letter => letter) + context.State.World.Total("sick_" + villager)) % Remedies.Length];

        /// <summary>Sees to the ill and the away at the start of a day: those who have been ill three days are well, a few fall ill, and one now and then goes off on the ferry or comes back from it.</summary>
        public void Tend()
        {
            WorldFacts world = context.State.World;
            DayDice dice = new(world.Seed, world.Day);
            bool quiet = world.Festival.Length > 0 || world.Day < 10;
            List<VillagerState> neighbors = [.. context.State.Villagers.Values.Where(villager => villager.Arrived && villager.Following is null)];

            foreach (VillagerState villager in neighbors)
            {
                int onset = world.Total("sick_" + villager.Id);

                if (onset > 0 && world.Day - onset >= 3)
                {
                    world.Totals["sick_" + villager.Id] = 0;
                    onset = 0;
                }

                if (onset == 0 && !quiet && neighbors.Count(other => context.Ill(other.Id)) < 2 && dice.Chance(world.Weather is Weather.Rain or Weather.Storm or Weather.Snow || world.Season == Season.Winter ? 4 : 1.5, "sick", villager.Id))
                {
                    world.Totals["sick_" + villager.Id] = world.Day;
                    world.Count("sick_days");
                    onset = world.Day;
                }

                if (onset > 0)
                {
                    context.State.Reschedule(villager, 360, 1380, [new ScheduleEntry { Start = 360, End = 1380, Place = "home", Activity = "in bed with a cold", Id = "sick_bed" }]);
                    villager.Aimed = null;
                }
            }

            context.SendOff(neighbors, dice, quiet);
        }

        /// <summary>Lets a villager who is ill be handed a remedy: it sets them right, and they remember the kindness.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="villager">The villager.</param>
        /// <param name="item">What is handed over.</param>
        /// <returns>True when it was what they needed.</returns>
        public bool Mend(PlayerState player, string villager, string item)
        {
            if (!context.Ill(villager) || item != context.Remedy(villager))
            {
                return false;
            }

            WorldFacts world = context.State.World;
            VillagerState state = context.State.Villagers[villager];
            world.Totals["sick_" + villager] = 0;
            world.Totals["fact_get_well_" + villager] = 1;
            world.Count("get_wells");
            Relationship bond = player.Relationship(villager);
            bond.Points = Math.Clamp(bond.Points + 60, 0, 2500);
            state.Remember($"Day {world.Day}: {player.Name} brought me {context.Catalog.Items[item].Name.ToLowerInvariant()} when I was ill.");
            state.Say(context.Voice(villager, player, VoiceKind.Like, false) ?? "That is just what I needed.");
            context.Effect("heart", state.Map, state.X, state.Y - 1.4f);
            return true;
        }

        private void SendOff(List<VillagerState> neighbors, DayDice dice, bool quiet)
        {
            WorldFacts world = context.State.World;

            foreach (VillagerState gone in neighbors.Where(villager => world.Total("away_" + villager.Id) == world.Day - 1 && world.Total("away_" + villager.Id) > 0))
            {
                SouvenirInfo trip = context.Catalog.Tales.Souvenirs[(gone.Id.Sum(letter => letter) + world.Day) % context.Catalog.Tales.Souvenirs.Count];
                world.Totals["away_" + gone.Id] = -1;
                world.Letters.Add(new Letter { Id = world.NextId++, From = context.Catalog.Villager(gone.Id)!.Name, Text = trip.Text, Gift = trip.Item, Day = world.Day });
                world.Count("souvenirs");
            }

            if (quiet || world.Season == Season.Winter || context.Catalog.Tales.Souvenirs.Count == 0 || neighbors.Any(villager => world.Total("away_" + villager.Id) == world.Day) || !dice.Chance(8, "ferry"))
            {
                return;
            }

            List<VillagerState> free = [.. neighbors.Where(villager => !context.Ill(villager.Id))];

            if (dice.Pick([.. free.Select(villager => (villager, 1.0))], "ferry", "who") is not { } leaving)
            {
                return;
            }

            world.Totals["away_" + leaving.Id] = world.Day;
            context.State.Reschedule(leaving, 450, 1380, [new ScheduleEntry { Start = 450, End = 1380, Place = "home", Activity = "away on the ferry, back tomorrow", Id = "ferry_away" }]);
            leaving.Aimed = null;
        }
    }

}
