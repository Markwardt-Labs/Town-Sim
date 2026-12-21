namespace Markwardt.TownSim;

/// <summary>What players do for one another: the roles they take, the shared projects they work at together, and the meals and wards they share.</summary>
internal interface ICoop
{
    /// <summary>Does what a player asked at the message board: take a role, begin a shared project, bring something to a step or have a neighbor cover a role's step for the day.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="command">The request, whose text is the verb with its identifiers after colons.</param>
    void Apply(ISimContext context, PlayerState player, PlayerCommand command);

    /// <summary>Lays a dish out as a spread, which feeds every player near the cook who can still be fed, each under the day's meal rule.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The cook.</param>
    /// <param name="slot">The inventory slot of the dish.</param>
    /// <returns>True when the dish was laid out, which includes the cook's own share; false when the player is not a cook or nobody near could be fed, and the dish is theirs to eat as usual.</returns>
    bool Spread(ISimContext context, PlayerState player, int slot);

    /// <summary>Shares a landed fish with the players near an angler, as bait.</summary>
    /// <param name="context">The game.</param>
    /// <param name="angler">The angler.</param>
    void Caught(ISimContext context, PlayerState angler);

    /// <summary>Lends the wards of every guardian's meal to the players near them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Ends the projects that ran out of time, as a new day dawns.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Sets a player who has joined or come back down safely: a moment in which a blow cannot land if foes are close.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    void Welcome(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Coop(IEating eating, ISocial social) : ICoop
{
    private readonly float reach = 8;
    private readonly float table = 6;
    private readonly float wary = 7;
    private float lent;

    /// <inheritdoc />
    public void Apply(ISimContext context, PlayerState player, PlayerCommand command)
    {
        string[] parts = command.Text.Split(':');

        switch (parts[0])
        {
            case "role" when parts.Length == 2:
                Choose(context, player, parts[1]);
                break;
            case "start" when parts.Length == 2:
                Begin(context, player, parts[1]);
                break;
            case "give" when parts.Length == 3:
                Bring(context, player, parts[1], parts[2], command.Target, command.Number);
                break;
            case "hire" when parts.Length == 3:
                Hire(context, player, parts[1], parts[2]);
                break;
        }
    }

    /// <inheritdoc />
    public bool Spread(ISimContext context, PlayerState player, int slot)
    {
        if (player.Role != "cook" || player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping || slot < 0 || slot >= player.Inventory.Count
            || player.Inventory[slot] is not { } stack || context.Catalog.Items[stack.Item] is not { Kind: ItemKind.Food } food)
        {
            return false;
        }

        List<PlayerState> fed = [.. context.Active.Where(other => other.Map == player.Map && other.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
            && MathF.Max(MathF.Abs(other.X - player.X), MathF.Abs(other.Y - player.Y)) <= table && eating.Wants(context, other, food))];

        if (!fed.Any(guest => guest != player))
        {
            return false;
        }

        stack.Count--;

        if (stack.Count <= 0)
        {
            player.Inventory[slot] = null;
        }

        foreach (PlayerState guest in fed)
        {
            eating.Swallow(context, guest, food);

            if (guest != player)
            {
                context.Effect("heart", guest.Map, guest.X, guest.Y - 1.4f);
            }
        }

        player.Do(PlayerAct.Eating, 1f, food.Id);
        context.State.World.Count("spreads");
        context.Toast(null, $"{player.Name} laid a spread of {food.Name.ToLowerInvariant()}: {fed.Count} fed.");
        return true;
    }

    /// <inheritdoc />
    public void Caught(ISimContext context, PlayerState angler)
    {
        if (angler.Role != "angler")
        {
            return;
        }

        foreach (PlayerState near in context.Active.Where(other => other != angler && other.Map == angler.Map && other.Activity is not (PlayerActivity.Downed or PlayerActivity.Sleeping)
            && MathF.Max(MathF.Abs(other.X - angler.X), MathF.Abs(other.Y - angler.Y)) <= reach))
        {
            context.Give(near, "bait", 2);
            context.Toast(near.Id, $"{angler.Name} shared the catch: 2 bait.");
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        lent += seconds;

        if (lent < 0.5f)
        {
            return;
        }

        lent = 0;
        List<PlayerState> guardians = [.. context.Active.Where(player => player.Role == "guardian" && player.Activity != PlayerActivity.Downed)];

        foreach (PlayerState player in context.Active)
        {
            player.Lent.Clear();

            foreach (PlayerState guardian in guardians.Where(guardian => guardian != player && guardian.Map == player.Map
                && MathF.Max(MathF.Abs(guardian.X - player.X), MathF.Abs(guardian.Y - player.Y)) <= reach))
            {
                foreach (BuffKind ward in (BuffKind[])[BuffKind.Warmth, BuffKind.Coolness, BuffKind.Sight])
                {
                    int strength = guardian.Buffs.TryGetValue(ward, out ActiveBuff? held) ? Math.Max(1, held.Potency - 1) : 0;

                    if (strength > player.Lent.GetValueOrDefault(ward))
                    {
                        player.Lent[ward] = strength;
                    }
                }
            }
        }
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (CrewState crew in world.Crew.Values.Where(crew => crew.Finished == 0 && crew.Deadline > 0 && world.Day > crew.Deadline).ToList())
        {
            world.Crew.Remove(crew.Id);
            world.Count("crew_lapsed");

            if (context.Catalog.CrewProjects.FirstOrDefault(known => known.Id == crew.Id) is { } info)
            {
                context.Announce($"{info.Name} ran out of time.");
            }
        }
    }

    /// <inheritdoc />
    public void Welcome(ISimContext context, PlayerState player)
    {
        if (context.State.Enemies.Any(enemy => enemy.Map == player.Map && MathF.Abs(enemy.X - player.X) + MathF.Abs(enemy.Y - player.Y) <= wary))
        {
            player.Invulnerable = Math.Max(player.Invulnerable, 4);
        }
    }

    private void Choose(ISimContext context, PlayerState player, string role)
    {
        if (role.Length > 0 && context.Catalog.Roles.All(known => known.Id != role))
        {
            return;
        }

        if (role == player.Role)
        {
            return;
        }

        if (player.RoleDay == context.State.World.Day)
        {
            context.Toast(player.Id, "A role is changed once a day.");
            return;
        }

        player.Role = role;
        player.RoleDay = context.State.World.Day;
        context.Toast(null, role.Length == 0 ? $"{player.Name} gives up their role." : $"{player.Name} takes the {context.Catalog.Roles.First(known => known.Id == role).Name} role.");
    }

    private void Begin(ISimContext context, PlayerState player, string id)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.CrewProjects.FirstOrDefault(known => known.Id == id) is not { } info || !context.State.Offers(info))
        {
            return;
        }

        world.Crew[id] = new CrewState { Id = id, Began = world.Day, Deadline = info.Days > 0 ? world.Day + info.Days : 0 };
        world.Count("crew_begun");
        context.Announce(info.Days > 0 ? $"{player.Name} began {info.Name}: {info.Days} days." : $"{player.Name} began {info.Name}.");
    }

    private void Hire(ISimContext context, PlayerState player, string id, string stepId)
    {
        WorldFacts world = context.State.World;

        if (!world.Crew.TryGetValue(id, out CrewState? crew) || crew.Finished > 0 || context.Catalog.CrewProjects.FirstOrDefault(known => known.Id == id) is not { } info
            || info.Steps.FirstOrDefault(known => known.Id == stepId) is not { Role: not null } step || crew.IsDone(step) || crew.Hired.GetValueOrDefault(step.Id) == world.Day)
        {
            return;
        }

        if (!context.State.Villagers.Values.Any(villager => villager.Arrived))
        {
            context.Toast(player.Id, "There is no neighbor here to hire.");
            return;
        }

        if (world.Money < step.Fee)
        {
            context.Toast(player.Id, "Not enough money.");
            return;
        }

        world.Money -= step.Fee;
        crew.Hired[step.Id] = world.Day;
        context.Sound("coin", player.Map, player.X, player.Y);
        context.Toast(null, $"A neighbor covers {step.Name.ToLowerInvariant()} for the day: {step.Fee}g.");
    }

    private void Bring(ISimContext context, PlayerState player, string id, string stepId, string item, int count)
    {
        WorldFacts world = context.State.World;

        if (!world.Crew.TryGetValue(id, out CrewState? crew) || crew.Finished > 0 || context.Catalog.CrewProjects.FirstOrDefault(known => known.Id == id) is not { } info
            || info.Steps.FirstOrDefault(known => known.Id == stepId) is not { } step || !step.Needs.ContainsKey(item))
        {
            return;
        }

        if (step.Depth > world.Total("depth"))
        {
            context.Toast(player.Id, $"Mine floor {step.Depth} has not been reached.");
            return;
        }

        if (!context.State.May(player, info, step))
        {
            context.Toast(player.Id, $"Only a {context.Catalog.Roles.First(known => known.Id == step.Role).Name} can do this.");
            return;
        }

        int lacking = crew.Lacks(step, item);
        int given = Math.Min(Math.Min(lacking, player.Inventory.CountOf(item)), count <= 0 ? int.MaxValue : count);

        if (given <= 0)
        {
            return;
        }

        player.Inventory.Remove(item, given);
        int bonus = player.Role == "builder" ? Math.Min(lacking - given, (given + 3) / 4) : 0;
        Dictionary<string, int> brought = crew.Brought.TryGetValue(step.Id, out Dictionary<string, int>? found) ? found : crew.Brought[step.Id] = [];
        brought[item] = brought.GetValueOrDefault(item) + given + bonus;
        crew.Credit[player.Id] = crew.Credit.GetValueOrDefault(player.Id) + given;
        context.Sound("pick", player.Map, player.X, player.Y);
        context.Toast(player.Id, $"Brought {given} {context.Catalog.Items[item].Name.ToLowerInvariant()} to {info.Name}.");

        if (info.Steps.All(crew.IsDone))
        {
            Finish(context, crew, info);
        }
    }

    private void Finish(ISimContext context, CrewState crew, CrewProjectInfo info)
    {
        WorldFacts world = context.State.World;
        crew.Finished = world.Day;
        world.Money += info.Gold;
        world.Count("crew_done");
        context.Announce($"{info.Name} is finished: {info.Gold}g to the purse.");
        List<PlayerState> shared = [.. crew.Credit.Where(pair => pair.Value > 0).Select(pair => context.State.Players.GetValueOrDefault(pair.Key)).OfType<PlayerState>()];

        foreach (PlayerState player in shared)
        {
            foreach ((string item, int count) in info.Gives)
            {
                context.Prize(player, "the crew", item, count);
            }
        }

        switch (info.Effect)
        {
            case "beacon":
                world.Kindle();
                break;
            case "fare":
                world.Count("ferry_fare");
                break;
            case "pot":
                world.Pot += 500;
                break;
            case "feast":
                foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Arrived))
                {
                    foreach (PlayerState player in shared)
                    {
                        social.Befriend(player, villager.Id, 25);
                    }
                }

                break;
            case { } effect when effect.StartsWith("fact:", StringComparison.Ordinal):
                world.Totals["fact_" + effect[5..]] = 1;
                break;
        }
    }
}
