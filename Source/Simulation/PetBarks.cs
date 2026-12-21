namespace Markwardt.TownSim;

/// <summary>What a pet does when a farmer pets it, in the character of its kind.</summary>
internal static class PetBarks
{
    extension(ISimContext context)
    {
        /// <summary>Finds what a pet does at being petted, going round what fits its kind, how fond it is and the day, so the same is not done twice running.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="pet">The pet.</param>
        /// <returns>The words, or null when nothing is written for it.</returns>
        public string? Bark(PlayerState player, PetState pet)
        {
            List<PetBark> fitting = [.. context.Catalog.Tales.Barks.Where(bark => bark.Kind == pet.Kind && pet.Affection >= bark.Affection && context.Holds(player, null, bark.Needs))];

            if (fitting.Count == 0)
            {
                return null;
            }

            string turns = "bark_" + pet.Id;
            context.State.World.Count(turns);

            return fitting[(context.State.World.Total(turns) + pet.Id) % fitting.Count].Text.Replace("{name}", pet.Name, StringComparison.Ordinal);
        }
    }
}
