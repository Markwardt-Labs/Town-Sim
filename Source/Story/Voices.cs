namespace Markwardt.TownSim;

/// <summary>Chooses what a villager says in their own voice from what they have been written to say, by what fits the moment.</summary>
internal static class Voices
{
    extension(ISimContext context)
    {
        /// <summary>Chooses a line of one kind that fits the farmer, the villager and the day: the more particular a line's conditions, the likelier it is, and a line rests for some days once said, so that it is heard rarely twice.</summary>
        /// <param name="villager">The villager speaking.</param>
        /// <param name="player">The farmer spoken to, or null for a line said to nobody.</param>
        /// <param name="kind">What the line is for.</param>
        /// <param name="plain">Whether lines with no conditions at all are left out, so that only a line made for the moment is heard.</param>
        /// <returns>The words, or null when none fits or all of them are resting.</returns>
        public string? Voice(string villager, PlayerState? player, VoiceKind kind, bool plain = true)
        {
            VillagerState? speaker = context.State.Villagers.GetValueOrDefault(villager);
            Dictionary<string, int> said = context.State.Folk.Said;
            int day = context.State.World.Day;

            List<VoiceLine> fitting =
            [
                .. context.Catalog.Tales.Lines(villager, kind).Where(line => (!plain || line.Needs.Count > 0 || kind != VoiceKind.Talk)
                    && day - said.GetValueOrDefault($"{villager}|{line.Text}", -1000) >= line.Rest && context.Holds(player, speaker, line.Needs)),
            ];

            if (fitting.Any(line => line.Needs.Contains("sick")))
            {
                fitting = [.. fitting.Where(line => line.Needs.Contains("sick"))];
            }

            if (fitting.Count == 0)
            {
                return null;
            }

            int pick = context.Random.Next(fitting.Sum(line => line.Weight * line.Weight));
            VoiceLine chosen = fitting.First(line => (pick -= line.Weight * line.Weight) < 0);

            if (said.Count > 1500)
            {
                said.Clear();
            }

            said[$"{villager}|{chosen.Text}"] = day;
            return context.Fill(chosen.Text, player, speaker);
        }
    }
}
