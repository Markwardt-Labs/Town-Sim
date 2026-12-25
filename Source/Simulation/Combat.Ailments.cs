namespace Markwardt.TownSim;

internal sealed partial class Combat
{
    /// <inheritdoc />
    public bool Afflict(ISimContext context, EnemyState enemy, string status, int chance, PlayerState? owner)
    {
        if (!context.Catalog.Statuses.TryGetValue(status, out StatusInfo? info))
        {
            return false;
        }

        AffinityInfo? affinity = context.Catalog.AffinityOf(enemy.Kind);

        if (affinity?.Resists.Contains(status) == true || (chance < 100 && context.Random.Next(100) >= chance))
        {
            return false;
        }

        bool weak = affinity?.Weak.Contains(status) == true;
        bool heavy = context.Catalog.Enemies[enemy.Kind].IsHeavy;
        Lay(enemy.Ailments, info, info.Seconds * (weak ? 1.5f : 1f), weak ? 2 : 1, owner?.Id ?? "");
        context.Effect("status_" + status, enemy.Map, enemy.X, enemy.Y - 0.9f);

        if (info.Stun > 0)
        {
            if (heavy)
            {
                enemy.Rest += 1;
            }
            else
            {
                enemy.Hurt = MathF.Max(enemy.Hurt, info.Stun);
                moves.Break(enemy);
            }
        }

        return true;
    }

    /// <inheritdoc />
    public bool Afflict(ISimContext context, PlayerState player, string status, int chance)
    {
        if (!context.Catalog.Statuses.TryGetValue(status, out StatusInfo? info) || player.Flying || (chance < 100 && context.Random.Next(100) >= chance))
        {
            return false;
        }

        int ward = info.Ward == BuffKind.None ? 0 : player.Potency(info.Ward);

        if (ward >= 3 && info.Ward is BuffKind.Warmth or BuffKind.Coolness)
        {
            return false;
        }

        Lay(player.Ailments, info, info.Seconds * (100 - (25 * ward)) / 100, 1, "");
        context.Effect("status_" + status, player.Map, player.X, player.Y - 1.6f);

        if (info.Stun > 0)
        {
            player.Stunned = Math.Max(player.Stunned, info.Stun);
            player.Moving = false;
            player.Activity = player.Activity == PlayerActivity.Swinging ? PlayerActivity.Idle : player.Activity;
            player.Charge = 0;
            player.Guarding = false;
            player.Pending.Clear();
        }

        return true;
    }

    /// <inheritdoc />
    public void Blast(ISimContext context, PlayerState? owner, string map, float x, float y, float radius, string status)
    {
        Blast(context, owner, map, x, y, radius);

        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => enemy.Map == map && MathF.Sqrt(((enemy.X - x) * (enemy.X - x)) + ((enemy.Y - y) * (enemy.Y - y))) <= radius).ToList())
        {
            Afflict(context, enemy, status, 100, owner);
        }

        foreach (PlayerState player in context.Active.Where(player => player.Map == map && player.Activity != PlayerActivity.Downed && MathF.Sqrt(((player.X - x) * (player.X - x)) + ((player.Y - y) * (player.Y - y))) <= radius - 0.5f).ToList())
        {
            Afflict(context, player, status, 100);
        }
    }

    private void Lay(Dictionary<string, AilmentState> held, StatusInfo info, float seconds, int stacks, string owner)
    {
        if (held.TryGetValue(info.Id, out AilmentState? have) && have.Seconds > 0)
        {
            have.Seconds = MathF.Max(have.Seconds, seconds);
            have.Power = info.Absorb > 0 ? info.Absorb : Math.Min(info.Stacks, have.Power + stacks);
            have.Owner = owner.Length > 0 ? owner : have.Owner;
            return;
        }

        held[info.Id] = new AilmentState { Seconds = seconds, Power = info.Absorb > 0 ? info.Absorb : Math.Min(info.Stacks, stacks), Owner = owner };
    }

    // The share of what a foe or a farmer does that a weakness takes off.
    private int Weakness(PlayerState player)
        => player.Ailments.ContainsKey("weakened") ? 25 : 0;

    private int Weakness(EnemyState enemy)
        => enemy.Ailments.ContainsKey("weakened") ? 25 : 0;

    // What a chill does to a foe's pace.
    private float Tempo(EnemyState enemy)
        => enemy.Ailments.ContainsKey("chill") ? 0.65f : 1f;

    // A shield about a foe takes the harm first.
    private int Soak(EnemyState enemy, int harm)
    {
        if (!enemy.Ailments.TryGetValue("shielded", out AilmentState? shield) || shield.Seconds <= 0)
        {
            return harm;
        }

        int taken = Math.Min(shield.Power, harm);
        shield.Power -= taken;

        if (shield.Power <= 0)
        {
            enemy.Ailments.Remove("shielded");
        }

        return harm - taken;
    }

    // What a foe's blows leave on a farmer who was hurt by them.
    private void Infect(ISimContext context, PlayerState player, EnemyState foe)
    {
        if (context.Catalog.AffinityOf(foe.Kind) is { Inflicts: { } status } affinity)
        {
            Afflict(context, player, status, affinity.Chance);
        }

        if (foe.Map == "arena" && context.State.Arena.Running && context.Catalog.ArenaFormats.FirstOrDefault(known => known.Id == context.State.Arena.Format)?.Modifier is { } modifier)
        {
            switch (modifier)
            {
                case "venom":
                    Afflict(context, player, context.Random.Next(2) == 0 ? "poison" : "bleed", 60);
                    break;
                case "burning":
                    Afflict(context, player, "burn", 60);
                    break;
            }
        }
    }

    private void Cure(ISimContext context, float seconds)
    {
        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => enemy.Ailments.Count > 0).ToList())
        {
            if (!context.IsLive(enemy))
            {
                continue;
            }

            PlayerState? owner = null;
            int harm = 0;

            foreach ((string id, AilmentState state) in enemy.Ailments.ToList())
            {
                state.Seconds -= seconds;

                if (state.Seconds <= 0)
                {
                    enemy.Ailments.Remove(id);
                    continue;
                }

                if (context.Catalog.Statuses[id].Harm is > 0 and int each)
                {
                    state.Carry += each * state.Power * seconds;
                    harm += (int)state.Carry;
                    state.Carry -= (int)state.Carry;
                    owner ??= context.State.Players.GetValueOrDefault(state.Owner);
                }
            }

            harm = harm > 0 ? Soak(enemy, harm) : 0;

            if (harm > 0)
            {
                enemy.Health -= harm;
                context.Effect("damage", enemy.Map, enemy.X, enemy.Y - 1, harm);

                if (enemy.Health <= 0)
                {
                    Defeat(context, owner, enemy);
                }
            }
        }

        foreach (PlayerState player in context.Active.Where(player => player.Ailments.Count > 0))
        {
            int harm = 0;

            foreach ((string id, AilmentState state) in player.Ailments.ToList())
            {
                state.Seconds -= seconds;

                if (state.Seconds <= 0)
                {
                    player.Ailments.Remove(id);
                    continue;
                }

                if (context.Catalog.Statuses[id].Harm is > 0 and int each && player.Activity != PlayerActivity.Downed)
                {
                    state.Carry += each * state.Power * seconds * (100 - player.Warding()) / 100f;
                    harm += (int)state.Carry;
                    state.Carry -= (int)state.Carry;
                }
            }

            // Nothing wears anyone below 1, and no number is shown for what took nothing.
            harm = Math.Min(harm, player.Health - 1);

            if (harm > 0)
            {
                player.Health -= harm;
                context.Effect("harm", player.Map, player.X, player.Y - 1.6f, harm);
            }
        }
    }

    // A roll slips a blow and leaves the next of the rolling farmer's to count for more.
    private bool Evaded(ISimContext context, PlayerState player)
    {
        if (player.Rolling <= 0)
        {
            return false;
        }

        player.Riposte = MathF.Max(player.Riposte, 2);

        // A beast that stays on a rolling farmer is slipped at every moment of the roll, which shows once.
        if (dodged.Add(player.Id))
        {
            context.Effect("dodge", player.Map, player.X, player.Y - 0.7f);
        }

        return true;
    }

    // A raised shield turns a blow at the very start whole, and after that takes what it can bear; then a shield about the farmer takes what is left.
    private int Braced(ISimContext context, PlayerState player, int taken)
    {
        taken = taken * (100 + Weakness(player)) / 100;
        int met = taken;

        if (player.Guarding)
        {
            float window = 0.3f + (Mastered(context, player, "shield", "parry") / 100f);

            if (player.GuardSeconds <= window)
            {
                player.Riposte = 3;
                player.Invulnerable = 0.5f;
                context.Effect("parry", player.Map, player.X, player.Y - 0.8f);
                context.Sound("knock", player.Map, player.X, player.Y);
                Mastery(player, "shield", 3);
                return 0;
            }

            int soaked = Math.Min(taken, player.GuardLeft);
            player.GuardLeft -= soaked;
            taken -= soaked;
            context.Effect("block", player.Map, player.X, player.Y - 0.8f, soaked);
            Mastery(player, "shield", 1);

            if (player.GuardLeft <= 0)
            {
                player.Guarding = false;
                player.GuardBroken = 2;
                context.Effect("shatter", player.Map, player.X, player.Y - 0.8f);
                context.Sound("smash", player.Map, player.X, player.Y);
            }
            else if (taken <= 0)
            {
                context.Sound("knock", player.Map, player.X, player.Y);
            }
        }

        if (taken > 0 && player.Ailments.TryGetValue("shielded", out AilmentState? shield) && shield.Seconds > 0)
        {
            int kept = Math.Min(shield.Power, taken);
            shield.Power -= kept;
            taken -= kept;

            if (taken <= 0)
            {
                context.Effect("block", player.Map, player.X, player.Y - 0.8f, kept);
                context.Sound("knock", player.Map, player.X, player.Y);
            }

            if (shield.Power <= 0)
            {
                player.Ailments.Remove("shielded");
            }
        }

        // A blow taken whole is still a blow met: without a moment's grace a beast leaning on a guard would wear it away at once.
        if (met > 0 && taken <= 0)
        {
            player.Invulnerable = MathF.Max(player.Invulnerable, 0.5f);
        }

        return taken;
    }
}
