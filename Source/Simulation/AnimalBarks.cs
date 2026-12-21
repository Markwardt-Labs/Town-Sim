namespace Markwardt.TownSim;

/// <summary>What a farm animal does when a farmer pets it, in the character of its kind.</summary>
internal static class AnimalBarks
{
    extension(ISimContext context)
    {
        /// <summary>Finds what an animal does at being petted, going round what fits its kind, how fond it is and the day, so the same is not done twice running.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="animal">The animal.</param>
        /// <returns>The words, or null when nothing is written for it.</returns>
        public string? Bark(PlayerState player, AnimalState animal)
        {
            List<PetBark> fitting = [.. context.Catalog.AnimalBarks.Where(bark => bark.Kind == animal.Kind && animal.Affection >= bark.Affection && context.Holds(player, null, bark.Needs))];

            if (fitting.Count == 0)
            {
                return null;
            }

            string turns = "animal_bark_" + animal.Id;
            context.State.World.Count(turns);

            return fitting[(context.State.World.Total(turns) + animal.Id) % fitting.Count].Text.Replace("{name}", animal.Name, StringComparison.Ordinal);
        }
    }
}
