namespace Markwardt.TownSim;

/// <summary>Deeds that two farmers do side by side, which pay both of them, and a farmer on their own a little.</summary>
internal static class Duos
{
    extension(ISimContext context)
    {
        /// <summary>Notes a farmer's deed, and pays a pair when another farmer has just done the same close by, or the farmer alone when they are the only one playing and a neighbor lives here.</summary>
        /// <param name="player">Who did it.</param>
        /// <param name="kind">The kind of deed, as a duo's identifier.</param>
        public void Deed(PlayerState player, string kind)
        {
            if (context.Catalog.Duos.FirstOrDefault(known => known.Id == kind) is not { } duo)
            {
                return;
            }

            GameState state = context.State;
            WorldFacts world = state.World;
            float now = (world.Day * 1440f) + state.Minutes;
            state.Deeds.RemoveAll(mark => now - mark.At > 90 || mark.At > now);

            DeedMark? partner = state.Deeds.FirstOrDefault(mark => mark.Kind == kind && mark.Player != player.Id && mark.Map == player.Map && now - mark.At <= duo.Window
                && MathF.Abs(mark.X - player.X) <= duo.Reach && MathF.Abs(mark.Y - player.Y) <= duo.Reach && state.Players.TryGetValue(mark.Player, out PlayerState? mate) && mate.Connected);

            if (partner is not null && state.Players.TryGetValue(partner.Player, out PlayerState? other))
            {
                state.Deeds.Remove(partner);

                if (context.Today(kind, 6))
                {
                    context.State.World.Count("duos");
                    context.State.World.Count("duo_" + duo.Id);
                    context.Pay(player, duo, duo.Count, duo.Money);
                    context.Pay(other, duo, duo.Count, 0);
                    context.Announce($"{player.Name} and {other.Name} {duo.Done}.");
                }

                return;
            }

            if (state.Players.Values.Count(found => found.Connected) <= 1)
            {
                // Alone, there is nobody to have been beside until a neighbor lives here.
                if (state.Villagers.Values.Any(villager => villager.Arrived) && context.Today(kind, 2))
                {
                    context.State.World.Count("duos");
                    context.State.World.Count("duo_" + duo.Id);
                    context.Pay(player, duo, 1, duo.Money / 4);
                }

                return;
            }

            state.Deeds.RemoveAll(mark => mark.Kind == kind && mark.Player == player.Id);
            state.Deeds.Add(new DeedMark { Player = player.Id, Kind = kind, At = now, Map = player.Map, X = player.X, Y = player.Y });
        }

        private bool Today(string kind, int most)
        {
            int day = context.State.World.Day;
            (int Day, int Count) known = context.State.DeedDays.GetValueOrDefault(kind);
            int count = known.Day == day ? known.Count : 0;

            if (count >= most)
            {
                return false;
            }

            context.State.DeedDays[kind] = (day, count + 1);
            return true;
        }

        private void Pay(PlayerState player, DuoInfo duo, int count, int money)
        {
            context.Give(player, duo.Item, count);
            context.State.World.Money += money;
            context.Toast(player.Id, $"{duo.Name}: {count} {context.Catalog.Items[duo.Item].Name.InSentence.Counted(count)}{(money > 0 ? $", {money}g" : "")}");
        }
    }
}
