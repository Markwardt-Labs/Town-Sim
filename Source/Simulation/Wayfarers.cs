namespace Markwardt.TownSim;

/// <summary>What a wanderer at a cart does with a farmer who comes up beyond selling and the daily swap: the errand they set over several visits, and the news they bring back.</summary>
internal static class Wayfarers
{
    extension(ISimContext context)
    {
        /// <summary>Lets a wanderer deal with a farmer: an open step of their errand is handed in if the farmer holds what it wants, and otherwise a step asked, or news they have heard since the farmer last called.</summary>
        /// <param name="player">The farmer at the cart.</param>
        /// <param name="visitor">The wanderer.</param>
        /// <returns>What the wanderer says, if anything beyond their greeting, and whether a step was handed in.</returns>
        public (string? Words, bool Traded) Wayfare(PlayerState player, VisitorInfo visitor)
        {
            WorldFacts world = context.State.World;
            string chain = "trav_" + visitor.Id;
            int done = player.Arcs.GetValueOrDefault(chain);
            string met = "met_" + visitor.Id;
            bool returning = player.Arcs.GetValueOrDefault(met) > 0;
            player.Arcs[met] = 1;

            if (done < visitor.Chain.Count && context.Holds(player, null, visitor.Chain[done].Needs))
            {
                VisitorStep step = visitor.Chain[done];

                if (player.Held != step.Wants || player.Inventory.CountOf(step.Wants) < step.Count)
                {
                    return (step.Ask, false);
                }

                player.Inventory.Remove(step.Wants, step.Count);
                context.Give(player, step.Gives, step.GivesCount);
                player.Arcs[chain] = done + 1;
                world.Totals[$"fact_{chain}_{done + 1}"] = 1;
                world.Count("traveller_steps");

                if (done + 1 == visitor.Chain.Count)
                {
                    world.Totals["fact_" + chain] = 1;
                    world.Count("traveller_chains");
                }

                return (step.Words, true);
            }

            if (!returning)
            {
                return (null, false);
            }

            string told = "news_" + visitor.Id;
            int heard = player.Arcs.GetValueOrDefault(told);

            for (int index = 0; index < visitor.News.Count; index++)
            {
                if ((heard & (1 << index)) == 0 && context.Holds(player, null, visitor.News[index].Needs))
                {
                    player.Arcs[told] = heard | (1 << index);
                    return (visitor.News[index].Text, false);
                }
            }

            return (null, false);
        }
    }
}
