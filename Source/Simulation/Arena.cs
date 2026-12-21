namespace Markwardt.TownSim;

/// <summary>The warden's arena: waves of monsters that fill a pot, which is only safe once it is taken.</summary>
internal interface IArena
{
    /// <summary>Strikes the gong, which starts a bout or calls the next wave.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who struck it.</param>
    void Ring(ISimContext context, PlayerState player);

    /// <summary>Takes the pot out of the strongbox and ends the bout, which only works between waves.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who opened it.</param>
    void Claim(ISimContext context, PlayerState player);

    /// <summary>Moves a bout on: its readying, a wave won, or nobody left standing.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);

    /// <summary>Gets a farmer out of the arena to the foot of its gate, on their feet and at no charge.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void CarryOut(ISimContext context, PlayerState player);

    /// <summary>Sees a farmer who has stopped playing out of the arena, ending the bout when nobody is left in it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    void Withdraw(ISimContext context, PlayerState player);

    /// <summary>Calls the bout off as the day ends, paying whatever it had won.</summary>
    /// <param name="context">The game.</param>
    void Close(ISimContext context);

    /// <summary>Settles a bout that a saved game was left in the middle of.</summary>
    /// <param name="context">The game.</param>
    void Restore(ISimContext context);
}

/// <inheritdoc />
internal sealed class Arena(ICombat combat, ISkills skills) : IArena
{
    private readonly int purse = 1500;
    private readonly float readying = 5;
    private readonly int water = 15;

    private readonly string[][] bands =
    [
        ["slime", "bat", "slime", "boar", "pit_hound"],
        ["boar", "skeleton", "spider", "pit_hound", "toad", "gladiator"],
        ["scorpion", "frost_wolf", "ghost", "gladiator", "ember", "pit_hound"],
        ["ember", "shade", "salamander", "yeti", "mummy", "gladiator"],
    ];

    /// <inheritdoc />
    public void Ring(ISimContext context, PlayerState player)
    {
        ArenaState bout = context.State.Arena;

        if (bout.Running && bout.Fighting)
        {
            context.Toast(player.Id, "See off what is on the sand first.");
            return;
        }

        if (bout.Running)
        {
            bout.Countdown = bout.Countdown > 0 ? MathF.Min(bout.Countdown, 1) : 1;
            context.Sound("gong", player.Map, player.X, player.Y);
            context.Toast(null, $"{player.Name} calls the next wave!");
            return;
        }

        bout.Format = Formats(context).Any(known => known.Id == bout.Format) ? bout.Format : "waves";
        bout.Running = true;
        bout.Fighting = false;
        bout.Wave = 0;
        bout.Pot = 0;
        bout.Champion = 0;
        bout.Countdown = readying;
        context.Sound("gong", player.Map, player.X, player.Y);
        context.Toast(null, $"{player.Name} struck the gong. Wave 1 in {readying:0} seconds!");
        context.Toast(null, "Each wave won fills the pot: take it at the strongbox between waves, and strike the gong when you are ready for the next. If nobody is left standing mid-wave, it is lost.");

        if (Room(context) == 0)
        {
            context.Toast(null, "Sable's purse is spent for today. This bout is for the record alone.");
        }
    }

    /// <inheritdoc />
    public void Claim(ISimContext context, PlayerState player)
    {
        ArenaState bout = context.State.Arena;

        if (!bout.Running)
        {
            ArenaFormat next = Cycle(context);
            bout.Format = next.Id;
            context.Toast(player.Id, $"Sable's strongbox. {Room(context)}g left in today's purse. Format: {next.Name}{(next.Waves > 0 ? $", {next.Waves} waves" : "")}.");
            return;
        }

        if (bout.Fighting)
        {
            context.Toast(player.Id, "The strongbox stays shut while foes are standing.");
            return;
        }

        context.Sound("coin", player.Map, player.X, player.Y);
        context.Toast(null, bout.Pot > 0 ? $"{player.Name} took the pot: {bout.Pot}g after wave {bout.Wave}." : $"{player.Name} called the bout off.");
        Pay(context);
        Finish(context, false);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        ArenaState bout = context.State.Arena;

        if (!bout.Running)
        {
            return;
        }

        List<PlayerState> standing = [.. Fighters(context).Where(player => player.Activity != PlayerActivity.Downed)];

        if (standing.Count == 0)
        {
            Break(context);
        }
        else if (!bout.Fighting)
        {
            if (bout.Countdown <= 0)
            {
                return;
            }

            bout.Countdown -= seconds;

            if (bout.Countdown <= 0)
            {
                Send(context, Fighters(context).Count);
            }
        }
        else if (!context.State.Enemies.Any(enemy => enemy.Map == "arena"))
        {
            Win(context, standing);
        }
    }

    /// <inheritdoc />
    public void CarryOut(ISimContext context, PlayerState player)
    {
        MapState forest = context.State.MapOf("forest")!;
        Cell gate = forest.ArenaGate;

        if (player.Activity == PlayerActivity.Downed)
        {
            StandUp(player);
            context.Toast(player.Id, "Sable's lads carried you out. No harm done, and no fee.");
        }

        player.Map = forest.Id;
        player.X = gate.X + 0.5f;
        player.Y = gate.Y + 0.6f;
        player.Moving = false;
    }

    /// <inheritdoc />
    public void Withdraw(ISimContext context, PlayerState player)
    {
        if (player.Map != "arena")
        {
            return;
        }

        CarryOut(context, player);

        if (context.State.Arena.Running && !Fighters(context).Any(other => other.Activity != PlayerActivity.Downed))
        {
            Break(context);
        }
    }

    /// <inheritdoc />
    public void Close(ISimContext context)
    {
        ArenaState bout = context.State.Arena;

        if (!bout.Running)
        {
            return;
        }

        if (bout.Pot > 0)
        {
            context.Toast(null, $"Sable calls the bout at day's end and pays out the pot: {bout.Pot}g.");
        }

        Pay(context);
        Finish(context, false);
    }

    /// <inheritdoc />
    public void Restore(ISimContext context)
    {
        if (context.State.Arena.Running)
        {
            Break(context);
        }

        foreach (PlayerState player in context.State.Players.Values.Where(player => player.Map == "arena").ToList())
        {
            CarryOut(context, player);
        }

        context.State.Enemies.RemoveAll(enemy => enemy.Map == "arena");
    }

    private List<PlayerState> Fighters(ISimContext context)
        => [.. context.Active.Where(player => player.Map == "arena")];

    private int Room(ISimContext context)
    {
        ArenaState bout = context.State.Arena;
        return Math.Max(0, purse - (bout.PaidDay == context.State.World.Day ? bout.Paid : 0));
    }

    private void StandUp(PlayerState player)
    {
        player.Activity = PlayerActivity.Idle;
        player.Health = player.MaxHealth / 2;
        player.Invulnerable = 3;
    }

    private void Pay(ISimContext context)
    {
        ArenaState bout = context.State.Arena;

        if (bout.PaidDay != context.State.World.Day)
        {
            bout.PaidDay = context.State.World.Day;
            bout.Paid = 0;
        }

        // Never past the day's purse, whatever the pot says.
        int paid = Math.Clamp(bout.Pot, 0, Room(context));
        bout.Paid += paid;
        context.State.World.Money += paid;
        bout.Pot = 0;
    }

    // A bout nobody is left to carry on: between waves nothing was at risk, but mid-wave the pot goes with it.
    private void Break(ISimContext context)
    {
        ArenaState bout = context.State.Arena;
        bool lost = bout.Fighting;

        if (lost)
        {
            context.Toast(null, bout.Pot > 0 ? $"Nobody is left standing in wave {bout.Wave}. The pot of {bout.Pot}g is lost." : $"Nobody is left standing in wave {bout.Wave}. The bout is over.");
            bout.Pot = 0;
        }
        else
        {
            if (bout.Pot > 0)
            {
                context.Toast(null, $"The sand is empty, so Sable sends the pot after you: {bout.Pot}g.");
            }

            Pay(context);
        }

        Finish(context, lost);
    }

    private void Finish(ISimContext context, bool lost)
    {
        ArenaState bout = context.State.Arena;
        context.State.Enemies.RemoveAll(enemy => enemy.Map == "arena");
        Still(context);
        (bout.Running, bout.Fighting, bout.Wave, bout.Countdown, bout.Pot, bout.Champion) = (false, false, 0, 0, 0, 0);

        foreach (PlayerState player in Fighters(context).Where(player => player.Activity == PlayerActivity.Downed))
        {
            if (lost)
            {
                CarryOut(context, player);
            }
            else
            {
                StandUp(player);
            }
        }
    }

    // A spit still in the air when the sand is cleared must not down anyone afterwards.
    private void Still(ISimContext context)
        => context.State.Shots.RemoveAll(shot => shot.Map == "arena");

    // Every fifth wave brings a champion with a few followers; the rest are a crowd that grows and hardens.
    private void Send(ISimContext context, int fighters)
    {
        ArenaState bout = context.State.Arena;
        MapState sand = context.State.Maps["arena"];
        bout.Wave++;
        bout.Fighting = true;
        bout.Countdown = 0;
        ArenaFormat format = Current(context);
        bool championed = format.Bosses.Count > 0 || bout.Wave % 5 == 0;
        int others = Math.Max(0, fighters - 1);
        int crowd = format.Bosses.Count > 0 ? others : championed ? Math.Min((bout.Wave / 5) + 1, 5) + others : Math.Min(2 + ((bout.Wave + 1) / 2), 8) + (others * 2);
        int toughness = 100 + (8 * (bout.Wave - 1));
        string[] band = bands[Math.Min((bout.Wave - 1) / 5, bands.Length - 1)];
        int gate = context.Random.Next(6);

        for (int index = 0; index < Math.Min(crowd, 20); index++)
        {
            // The hounds are kept back until the farmers have found their feet.
            string kind = band[context.Random.Next(bout.Wave < 3 ? band.Length - 1 : band.Length)];
            Loose(context, sand, kind, gate++, toughness * (1 + (3 * fighters)) / 4);
        }

        if (championed)
        {
            string champion = format.Bosses.Count > 0 ? format.Bosses[Math.Min(bout.Wave, format.Bosses.Count) - 1] : bout.Wave % 10 == 0 ? "iron_champion" : "pit_brute";
            EnemyState great = Loose(context, sand, champion, gate, toughness * (1 + (3 * fighters)) / 4);
            bout.Champion = great.Id;
            bout.ChampionHealth = great.Health;
            context.Announce($"Wave {bout.Wave}: the {context.Catalog.Enemies[champion].Name} steps onto the sand!");
        }
        else
        {
            context.Toast(null, $"Wave {bout.Wave}!");
        }

        context.Sound("gong", sand.Id, sand.Width / 2f, 4);
    }

    // Out of the next gate that nobody is standing near.
    private EnemyState Loose(ISimContext context, MapState sand, string kind, int gate, int health)
    {
        List<Cell> gates = [.. Enumerable.Range(0, 6).Select(index => sand.Places["gate_" + ((gate + index) % 6)])];
        Cell from = gates.Where(cell => !Fighters(context).Any(player => MathF.Abs(player.X - cell.X) + MathF.Abs(player.Y - cell.Y) < 5)).DefaultIfEmpty(gates[0]).First();
        Cell spot = sand.OpenNear(new Cell(from.X + context.Random.Next(-1, 2), from.Y + context.Random.Next(-1, 2)));
        combat.Spawn(context, kind, sand, spot);
        EnemyState foe = context.State.Enemies[^1];
        foe.Health = context.Catalog.Enemies[kind].Health * health / 100;
        foe.Vigor = foe.Health;
        foe.Fierce = 4 * (context.State.Arena.Wave - 1);

        switch (Current(context).Modifier)
        {
            case "swift":
                foe.Enraged = true;
                break;
            case "frail":
                foe.Health /= 2;
                foe.Vigor = foe.Health;
                foe.Fierce += 60;
                break;
            case "armored":
                foe.Plate = 30;
                break;
        }

        context.Effect("chip", sand.Id, foe.X, foe.Y - 0.5f);
        return foe;
    }

    private void Win(ISimContext context, IReadOnlyList<PlayerState> standing)
    {
        ArenaState bout = context.State.Arena;
        WorldFacts world = context.State.World;
        bool championed = bout.Wave % 5 == 0;
        ArenaFormat format = Current(context);
        int prize = (20 + (20 * bout.Wave) + (championed ? 20 * bout.Wave : 0)) * format.Prize / 100;
        int gain = Math.Clamp(prize, 0, Math.Max(0, Room(context) - bout.Pot));
        bout.Pot += gain;
        bout.Fighting = false;
        bout.Champion = 0;
        bout.Countdown = 0;
        Still(context);

        if (bout.TrainedDay != world.Day)
        {
            bout.TrainedDay = world.Day;
            bout.Trained = 0;
        }

        // Counted as it is won, or losing the pot on purpose would earn practice without end.
        bool practiced = gain > 0 && bout.Trained < purse;
        bout.Trained += gain;
        context.Sound("fanfare", "arena", standing[0].X, standing[0].Y);
        string won = gain > 0 ? $"+{gain}g, the pot holds {bout.Pot}g." : bout.Pot > 0 ? $"The pot is as full as Sable's purse allows: {bout.Pot}g." : "Sable's purse is spent for today.";
        context.Toast(null, $"Wave {bout.Wave} won! {won} Strike the gong for the next wave when you are ready.");

        foreach (PlayerState player in standing)
        {
            player.Health = Math.Min(player.MaxHealth, player.Health + water);

            if (practiced)
            {
                skills.Practice(context, player, SkillKind.Combat, 4 * bout.Wave);
            }
        }

        if (bout.Wave > world.Total("arena_best"))
        {
            world.Count("arena_best", bout.Wave - world.Total("arena_best"));
            bout.Champions = string.Join(" and ", Fighters(context).Select(player => player.Name));
        }

        Honor(context);
        Record(context, standing, format);
    }

    // Each farmer who stood keeps their own best wave in each format, and the first to clear a format this week is given its prize.
    private void Record(ISimContext context, IReadOnlyList<PlayerState> standing, ArenaFormat format)
    {
        int wave = context.State.Arena.Wave;

        foreach (PlayerState player in standing)
        {
            player.Bests[format.Id] = Math.Max(player.Bests.GetValueOrDefault(format.Id), wave);

            if (format.Waves > 0 && wave >= format.Waves && format.Reward is { } reward && player.Honors.Add($"arena_{format.Id}_{(format.Weekly ? context.State.World.Day / 7 : 0)}"))
            {
                context.Give(player, reward);
            }
        }

        if (format.Waves > 0 && wave >= format.Waves)
        {
            context.State.Arena.Countdown = 0;
            context.State.Arena.Fighting = false;
            Pay(context);
            Finish(context, false);
        }
    }

    // The formats Sable offers this week: the plain waves, the standing ones, and the one weekly format that is in season.
    private List<ArenaFormat> Formats(ISimContext context)
    {
        List<ArenaFormat> weekly = [.. context.Catalog.ArenaFormats.Where(known => known.Weekly)];
        return [.. context.Catalog.ArenaFormats.Where(known => !known.Weekly), .. weekly.Count == 0 ? [] : (ArenaFormat[])[weekly[(context.State.World.Day / 7) % weekly.Count]]];
    }

    private ArenaFormat Cycle(ISimContext context)
    {
        List<ArenaFormat> offered = Formats(context);
        int index = offered.FindIndex(known => known.Id == context.State.Arena.Format);
        return offered[(index + 1) % offered.Count];
    }

    private ArenaFormat Current(ISimContext context)
        => Formats(context).FirstOrDefault(known => known.Id == context.State.Arena.Format) ?? context.Catalog.ArenaFormats[0];

    // What no money buys: a helm for the first champion beaten, a standard for the second and a blade for the third.
    private void Honor(ISimContext context)
    {
        int wave = context.State.Arena.Wave;
        List<PlayerState> fighters = Fighters(context);

        if (wave >= 5)
        {
            foreach (PlayerState player in fighters.Where(player => player.Honors.Add("champion_helm")))
            {
                context.Give(player, "champion_helm");
                context.Toast(player.Id, "Sable hands you a Champion's Helm.");
            }
        }

        if (wave >= 10 && fighters.Count > 0 && context.State.World.Total("arena_standard") == 0)
        {
            ItemInfo standard = context.Catalog.Items["champion_standard"];
            PlayerState bearer = fighters.FirstOrDefault(player => player.Inventory.HasRoom(standard)) ?? fighters[0];
            context.State.World.Count("arena_standard");
            context.Give(bearer, standard.Id);
            context.Announce($"Sable gives the settlement a Champion's Standard, which falls to {bearer.Name}.");
        }

        if (wave >= 15)
        {
            foreach (PlayerState player in fighters.Where(player => player.Honors.Add("gladius")))
            {
                context.Give(player, "gladius");
                context.Toast(player.Id, "Sable puts her own gladius in your hand.");
            }
        }
    }
}
