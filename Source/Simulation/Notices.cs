namespace Markwardt.TownSim;

/// <summary>The notices villagers pin on the board: which are up, how far a farmer has got with them, and what filling one pays.</summary>
internal static class Notices
{
    extension(ISimContext context)
    {
        /// <summary>Lists the notices a farmer can see on the board: those they have taken up, and the ones of the week from villagers who live in the settlement and whose conditions hold, apart from those already filled.</summary>
        /// <param name="player">The farmer.</param>
        /// <returns>The notices, in the order they are written.</returns>
        public IReadOnlyList<NoticeInfo> Pinned(PlayerState player)
            => [.. context.Catalog.Tales.Notices.Where(notice => !player.Arcs.ContainsKey("notice_done_" + notice.Id) && context.Lives(notice.Villager)
                && (player.Arcs.ContainsKey("notice_" + notice.Id) || (context.Holds(player, null, notice.Requires) && notice.Week(context.State.World.Day))))];

        /// <summary>Tells how much of a notice a farmer has done: what they carry of what it wants, or what has been done since they took it up.</summary>
        /// <param name="player">The farmer.</param>
        /// <param name="notice">The notice.</param>
        /// <returns>The amount done and the amount wanted, counted in items or in deeds.</returns>
        public (int Done, int Wanted) Progress(PlayerState player, NoticeInfo notice)
        {
            if (notice.Total is not null)
            {
                return (player.Arcs.TryGetValue("notice_" + notice.Id, out int baseline) ? Math.Clamp(context.State.World.Total(notice.Total) - (baseline - 1), 0, notice.Amount) : 0, notice.Amount);
            }

            return (notice.Needs.Sum(need => Math.Min(need.Value, player.Inventory.CountOf(need.Key))), notice.Needs.Values.Sum());
        }

        /// <summary>Carries out what a farmer asks of the board: "take:" and a notice's identifier to take up one that counts a deed, or "hand:" and its identifier to fill it.</summary>
        /// <param name="player">The farmer, who is at the board.</param>
        /// <param name="what">What is asked.</param>
        public void Notice(PlayerState player, string what)
        {
            string[] parts = what.Split(':', 2);

            if (parts.Length != 2 || context.Pinned(player).FirstOrDefault(known => known.Id == parts[1]) is not { } notice)
            {
                return;
            }

            WorldFacts world = context.State.World;

            if (parts[0] == "take" && notice.Total is not null && !player.Arcs.ContainsKey("notice_" + notice.Id))
            {
                player.Arcs["notice_" + notice.Id] = world.Total(notice.Total) + 1;
                return;
            }

            (int done, int wanted) = context.Progress(player, notice);

            if (parts[0] != "hand" || done < wanted || (notice.Total is not null && !player.Arcs.ContainsKey("notice_" + notice.Id)))
            {
                return;
            }

            foreach ((string item, int count) in notice.Needs)
            {
                player.Inventory.Remove(item, count);
            }

            player.Arcs["notice_done_" + notice.Id] = 1;
            player.Arcs.Remove("notice_" + notice.Id);
            world.Money += notice.Gold;

            if (notice.Reward is { } reward)
            {
                context.Prize(player, context.Catalog.Villager(notice.Villager)!.Name, reward, notice.Count);
            }

            Relationship bond = player.Relationship(notice.Villager);
            bond.Points = Math.Clamp(bond.Points + notice.Warmth, 0, 2500);
            world.Letters.Add(new Letter { Id = world.NextId++, From = context.Catalog.Villager(notice.Villager)!.Name, Text = notice.Thanks, Day = world.Day, To = player.Id });
            world.Count("notices");
            world.Count("notices_" + notice.Kind.ToString().ToLowerInvariant());
        }
    }

    extension(NoticeInfo notice)
    {
        /// <summary>Tells whether it is among the notices pinned in a given week: each stays up for one week in three, which comes round again.</summary>
        /// <param name="day">The day of the game.</param>
        /// <returns>True when it is up that week.</returns>
        public bool Week(int day)
            => (notice.Id.Sum(letter => letter) + (day / 7)) % 3 == 0;
    }
}
