namespace Markwardt.TownSim;

/// <summary>What a farmer does with a weapon in hand, and what is done to them in return.</summary>
internal partial interface ICombat
{
    /// <summary>Gets how much stronger a farmer's own level, meals, ring and perks make every blow.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <returns>The strength added to a weapon's own.</returns>
    int Strength(ISimContext context, PlayerState player);

    /// <summary>Swings a weapon as its class says, whether at once, after a windup or in several strikes.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="weapon">The weapon.</param>
    void Wield(ISimContext context, PlayerState player, WeaponInfo weapon);

    /// <summary>Begins or ends the holding of the button: a charge for the weapon's special, or a shield raised.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="begin">True when the button goes down, false when it is let go.</param>
    void Hold(ISimContext context, PlayerState player, bool begin);

    /// <summary>Rolls the farmer a short way the way they are walking or facing, through blows.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="x">The way across, or 0.</param>
    /// <param name="y">The way down, or 0.</param>
    void Roll(ISimContext context, PlayerState player, float x, float y);

    /// <summary>Leaves a status on an enemy, if the chance comes up and it does not shrug it off.</summary>
    /// <param name="context">The game.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="status">The status.</param>
    /// <param name="chance">The chance in percent.</param>
    /// <param name="owner">Whose deed the harm it does counts for, or null.</param>
    /// <returns>Whether it took hold.</returns>
    bool Afflict(ISimContext context, EnemyState enemy, string status, int chance, PlayerState? owner);

    /// <summary>Leaves a status on a farmer, shortened by whatever they have eaten against it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="status">The status.</param>
    /// <param name="chance">The chance in percent.</param>
    /// <returns>Whether it took hold.</returns>
    bool Afflict(ISimContext context, PlayerState player, string status, int chance);

    /// <summary>Smears a coating on the weapons a farmer carries for the next blows.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="coating">The coating.</param>
    void Smear(ISimContext context, PlayerState player, CoatingInfo coating);

    /// <summary>Hurts everything near an explosion that leaves a status.</summary>
    /// <param name="context">The game.</param>
    /// <param name="owner">Who set it off, or null if they have left.</param>
    /// <param name="map">The map.</param>
    /// <param name="x">The middle, in tiles.</param>
    /// <param name="y">The middle, in tiles.</param>
    /// <param name="radius">The reach, in tiles.</param>
    /// <param name="status">The status every foe in it is left with.</param>
    void Blast(ISimContext context, PlayerState? owner, string map, float x, float y, float radius, string status);

    /// <summary>Gives a farmer who has just been helped up a moment under a shield.</summary>
    /// <param name="context">The game.</param>
    /// <param name="rescuer">Who helped, or null for a friend.</param>
    /// <param name="fallen">Who was helped.</param>
    void Revived(ISimContext context, PlayerState? rescuer, PlayerState fallen);

    /// <summary>Counts what mastery of a class of weapon adds of one effect.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="weaponClass">The class.</param>
    /// <param name="effect">The effect.</param>
    /// <returns>The amount.</returns>
    int Mastered(ISimContext context, PlayerState player, string weaponClass, string effect);

    /// <summary>Tells whether the farmer and a friend, or two farmers, struck the same foe close together, and if so lets the second blow carry a bonus.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer who has just struck.</param>
    /// <param name="enemy">The foe.</param>
    /// <returns>The extra harm done, or 0.</returns>
    int Combo(ISimContext context, PlayerState player, EnemyState enemy);

    /// <summary>Lets a companion strike a foe their own way, with the class of weapon they carry.</summary>
    /// <param name="context">The game.</param>
    /// <param name="leader">The farmer they are out with.</param>
    /// <param name="friend">The companion.</param>
    /// <param name="foe">The foe.</param>
    /// <param name="weaponClass">The class of their weapon.</param>
    /// <param name="hearts">How fond of the farmer they are.</param>
    void Aid(ISimContext context, PlayerState leader, VillagerState friend, EnemyState foe, string weaponClass, int hearts);
}

/// <inheritdoc />
internal sealed partial class Combat
{
    private readonly float comboWindow = 1.6f;
    private readonly float rollReach = 2.4f;
    private readonly float rollSeconds = 0.35f;
    private readonly Dictionary<int, (string Owner, float Time)> struck = [];
    private readonly HashSet<string> dodged = [];

    /// <inheritdoc />
    public int Strength(ISimContext context, PlayerState player)
    {
        int might = player.ActiveBrew(context.State.Minutes) == BrewKind.Ogre ? 12 : player.Might();
        int ring = (player.Ring == "ruby_ring" ? 5 : 0) + context.Bonus(player, GearEffect.Might);
        int perk = player.Perks.Contains("fighter") ? 6 : 0;
        return player.Level(SkillKind.Combat) + might + ring + perk;
    }

    /// <inheritdoc />
    public int Mastered(ISimContext context, PlayerState player, string weaponClass, string effect)
    {
        int level = player.MasteryOf(weaponClass);
        return context.Catalog.MasteryPerks.Where(perk => perk.Class == weaponClass && perk.Effect == effect && perk.Level <= level).Sum(perk => perk.Amount);
    }

    /// <inheritdoc />
    public void Wield(ISimContext context, PlayerState player, WeaponInfo weapon)
    {
        WeaponClassInfo kind = context.Catalog.ClassOf(weapon);
        int power = Power(context, player, weapon, kind);
        Blow blow = Fit(context, player, weapon, kind, true);
        float windup = weapon.Windup ?? kind.Windup;
        float swing = kind.Swing * (100 - Mastered(context, player, kind.Id, "speed")) / 100 * (player.Hunger == Hunger.Starving ? 1.5f : 1f);
        player.Activity = PlayerActivity.Swinging;
        player.ActivitySeconds = MathF.Max(swing, windup + 0.1f);
        // A slow weapon's trail is shown when its blow comes down, not while it is still raised.
        if (windup <= 0)
        {
            context.Effect("swing_" + kind.Trail, player.Map, player.X, player.Y - 0.5f, (int)player.Facing);
        }

        if (kind.Shape == WeaponShape.Guard)
        {
            Bash(context, player, weapon, kind, power, blow);
            return;
        }

        if (kind.Shape == WeaponShape.Bolt)
        {
            Cast(context, player, weapon, power, 1f);
            Mastery(player, kind.Id, 1);
            return;
        }

        if (windup > 0)
        {
            player.Pending.Add(new PendingBlow { Seconds = windup, Item = weapon.Item, Power = power, Left = 1 });
            return;
        }

        Strike(context, player, weapon, kind, power, blow, 0, kind.Hits);
    }

    /// <inheritdoc />
    public void Hold(ISimContext context, PlayerState player, bool begin)
    {
        if (!begin)
        {
            Let(context, player);
            return;
        }

        if (player.Stunned > 0 || context.Catalog.WeaponOf(player.Held) is not { } weapon || player.Stowed || context.Catalog.ClassOf(weapon) is not { Charge: > 0 } kind)
        {
            return;
        }

        player.Moving = false;

        if (kind.Shape == WeaponShape.Guard)
        {
            if (player.GuardBroken > 0)
            {
                context.Refuse(player, "Your guard is broken.");
                return;
            }

            if (player.Guarding)
            {
                return;
            }

            player.Guarding = true;
            player.GuardSeconds = 0;
            player.GuardLeft = weapon.Block * (100 + (Mastered(context, player, "shield", "parry") * 10)) / 100;
            context.Sound("knock", player.Map, player.X, player.Y);
            return;
        }

        player.Charge = 0.001f;
    }

    /// <inheritdoc />
    public void Roll(ISimContext context, PlayerState player, float x, float y)
    {
        if (player.RollRest > 0 || player.Rolling > 0 || player.Stunned > 0 || player.Afloat || player.Mounted || player.Flying || player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping || !context.State.Maps.TryGetValue(player.Map, out MapState? map))
        {
            return;
        }

        if (x == 0 && y == 0)
        {
            (x, y) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };
        }

        float length = MathF.Max(0.01f, MathF.Sqrt((x * x) + (y * y)));
        (player.X, player.Y) = movement.Move(map, player.X, player.Y, x / length * rollReach, y / length * rollReach);
        player.Facing = Direction.Heading(x, y);
        player.Rolling = rollSeconds;
        player.RollRest = 1.1f;
        player.Charge = 0;
        player.Guarding = false;
        player.Pending.Clear();
        player.Activity = PlayerActivity.Idle;
        player.ActivitySeconds = 0;
        player.Burn(2);
        context.Sound("swing", player.Map, player.X, player.Y);
        context.Effect("roll", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Smear(ISimContext context, PlayerState player, CoatingInfo coating)
    {
        if (coating.IsBomb || !player.Inventory.Remove(coating.Item))
        {
            return;
        }

        player.Coat = coating.Status;
        player.CoatHits = coating.Hits;
        context.Sound("pick", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Revived(ISimContext context, PlayerState? rescuer, PlayerState fallen)
    {
        fallen.Ailments.Clear();
        fallen.Ailments["shielded"] = new AilmentState { Seconds = 8, Power = 30 };
        fallen.Charge = 0;
        fallen.Guarding = false;
        fallen.Pending.Clear();

        if (rescuer is not null)
        {
            rescuer.Riposte = MathF.Max(rescuer.Riposte, 3);
        }
    }

    /// <inheritdoc />
    public int Combo(ISimContext context, PlayerState player, EnemyState enemy)
        => Join(context, player.Id, enemy, context.Active.Count(other => other.Map == player.Map) > 1 || player.Map == enemy.Map && struck.TryGetValue(enemy.Id, out (string Owner, float Time) friend) && friend.Owner.StartsWith("c:", StringComparison.Ordinal), 6 + (player.Level(SkillKind.Combat) / 2));

    /// <inheritdoc />
    public void Aid(ISimContext context, PlayerState leader, VillagerState friend, EnemyState foe, string weaponClass, int hearts)
    {
        int power = 8 + hearts + (leader.Level(SkillKind.Combat) / 2);
        string trail = context.Catalog.WeaponClasses.TryGetValue(weaponClass, out WeaponClassInfo? kind) ? kind.Trail : "arc";
        friend.Facing = Direction.Heading(foe.X - friend.X, foe.Y - friend.Y);
        context.Effect("swing_" + trail, foe.Map, friend.X, friend.Y - 0.5f, (int)friend.Facing);
        power += Join(context, "c:" + friend.Id, foe, true, 6 + hearts);

        switch (weaponClass)
        {
            case "hammer":
                Wound(context, leader, foe, power * 2);
                foe.Hurt = MathF.Max(foe.Hurt, 0.5f);
                break;
            case "dagger":
                Wound(context, leader, foe, power);

                if (foe.Health > 0)
                {
                    Wound(context, leader, foe, power);
                }

                break;
            case "whip":
                Wound(context, leader, foe, power);
                foe.PushX = (friend.X - foe.X) * 3;
                foe.PushY = (friend.Y - foe.Y) * 3;
                break;
            case "staff":
                Wound(context, leader, foe, power);

                if (foe.Health > 0)
                {
                    Afflict(context, foe, "burn", 60, leader);
                }

                break;
            case "shield":
                Wound(context, leader, foe, power);
                Afflict(context, leader, "shielded", 100);
                break;
            default:
                Wound(context, leader, foe, weaponClass == "crossbow" ? power * 3 / 2 : power);
                break;
        }
    }

    // Two who strike the same foe close together give the second blow more, whoever they are.
    private int Join(ISimContext context, string owner, EnemyState enemy, bool partnered, int bonus)
    {
        if (struck.TryGetValue(enemy.Id, out (string Owner, float Time) before) && before.Owner != owner && before.Time > 0 && partnered)
        {
            struck.Remove(enemy.Id);
            context.Effect("combo", enemy.Map, enemy.X, enemy.Y - 0.8f);
            context.Sound("fanfare", enemy.Map, enemy.X, enemy.Y);
            return bonus;
        }

        struck[enemy.Id] = (owner, comboWindow);
        return 0;
    }

    // A weapon's own strength with the farmer's added, then what practice, hunger, weakness and a turned blow do to it.
    private int Power(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind)
    {
        int power = player.Blow(player.Enchanted("keen") ? (weapon.Power + Strength(context, player)) * 6 / 5 : weapon.Power + Strength(context, player));
        power = power * (100 + Mastered(context, player, kind.Id, "power")) / 100;
        power = power * (100 - Weakness(player)) / 100;

        if (player.Riposte > 0)
        {
            power = power * (kind.Id == "dagger" ? 16 : 13) / 10;
            player.Riposte = 0;
        }

        return Math.Max(1, power);
    }

    private Blow Fit(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind, bool spend)
    {
        string? status = weapon.Status;
        int chance = weapon.Chance + Mastered(context, player, kind.Id, "status");

        if (player.CoatHits > 0 && player.Coat.Length > 0)
        {
            status = player.Coat;
            chance = 100;

            if (spend && --player.CoatHits <= 0)
            {
                player.Coat = "";
            }
        }

        return new Blow { Knock = kind.Knock, Stagger = kind.Stagger + (Mastered(context, player, kind.Id, "stagger") / 100f), Pierce = kind.Pierce, Status = status, Chance = chance, Slash = kind.Shape is WeaponShape.Arc or WeaponShape.Thrust or WeaponShape.Flurry };
    }

    private float Reach(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind)
        => (weapon.Reach ?? kind.Reach) + (Mastered(context, player, kind.Id, "reach") / 10f);

    // One strike of an ordinary swing, with the next of a flurry left to come.
    private void Strike(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind, int power, Blow blow, int step, int hits)
    {
        float reach = Reach(context, player, weapon, kind);
        float spread = weapon.Spread ?? kind.Spread;
        bool landed = Sweep(context, player, power, reach, spread, blow);

        if (landed)
        {
            Mastery(player, kind.Id, 1);
        }

        if (step + 1 < hits)
        {
            player.Pending.Add(new PendingBlow { Seconds = 0.12f, Item = weapon.Item, Power = power, Left = hits - step - 1, Gap = 0.12f });
        }
    }

    // A charged special, which every class has its own: a whirl, a cleave, a lunge, a vortex, a quake, a dance of blades, a snare, a nova or a shot.
    private void Special(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind)
    {
        int power = Power(context, player, weapon, kind);
        Blow blow = Fit(context, player, weapon, kind, true) with { Slash = false };
        float reach = Reach(context, player, weapon, kind);
        player.Activity = PlayerActivity.Swinging;
        player.ActivitySeconds = 0.6f;
        player.Burn(6);
        context.Effect("special_" + kind.Trail, player.Map, player.X, player.Y - 0.5f, (int)player.Facing);
        context.Sound("blast", player.Map, player.X, player.Y);
        int surged = (int)(power * kind.Surge);

        switch (kind.Id)
        {
            case "sword":
                Sweep(context, player, surged, reach + 0.1f, -1f, blow with { Knock = 1.5f });
                break;
            case "cleaver":
                player.Pending.Add(new PendingBlow { Seconds = 0.3f, Item = weapon.Item, Power = surged, Surge = 1, Left = 1 });
                break;
            case "spear":
                Lunge(context, player);
                Sweep(context, player, surged, reach, weapon.Spread ?? kind.Spread, blow with { Knock = 1.4f });
                break;
            case "polearm":
                Sweep(context, player, surged, reach + 0.5f, -1f, blow with { Pull = false });
                player.Pending.Add(new PendingBlow { Seconds = 0.25f, Item = weapon.Item, Power = surged, Surge = 1, Left = 1 });
                break;
            case "hammer":
                player.Pending.Add(new PendingBlow { Seconds = 0.4f, Item = weapon.Item, Power = surged, Surge = 1, Left = 1 });
                break;
            case "dagger":
                player.Pending.Add(new PendingBlow { Seconds = 0.05f, Item = weapon.Item, Power = (int)(power * kind.Surge / 3), Surge = 1, Left = 5, Gap = 0.1f });
                break;
            case "whip":
                Sweep(context, player, surged, reach + 0.4f, weapon.Spread ?? kind.Spread, blow with { Pull = true, Stagger = 1.2f });
                break;
            case "staff":
                Sweep(context, player, surged, 2.6f, -1f, blow with { Status = weapon.Status ?? "burn", Chance = 100, Knock = 1.4f });
                break;
        }

        Mastery(player, kind.Id, 2);
    }

    // The blows that were begun and come down a moment later.
    private void Fall(ISimContext context, PlayerState player, PendingBlow pending)
    {
        if (context.Catalog.WeaponOf(pending.Item) is not { } weapon)
        {
            return;
        }

        WeaponClassInfo kind = context.Catalog.ClassOf(weapon);
        Blow blow = Fit(context, player, weapon, kind, false);
        float reach = Reach(context, player, weapon, kind);

        if (pending.Surge > 0)
        {
            blow = blow with { Slash = false };

            switch (kind.Id)
            {
                case "cleaver":
                    Sweep(context, player, pending.Power, reach + 0.7f, 0.55f, blow with { Pierce = 100, Status = "bleed", Chance = 100 });
                    break;
                case "polearm":
                    Pull(context, player, 3.2f);
                    Sweep(context, player, pending.Power, reach + 0.5f, -1f, blow);
                    break;
                case "hammer":
                    Sweep(context, player, pending.Power, 2.8f, -1f, blow with { Stagger = 0.9f, Break = true, Knock = 1.8f });
                    Ring(context, player, 2.8f);
                    break;
                case "dagger":
                    Sweep(context, player, pending.Power, 1.7f, -1f, blow with { Knock = 0.3f });
                    break;
            }

            if (--pending.Left > 0)
            {
                pending.Seconds = pending.Gap;
            }

            return;
        }

        if ((weapon.Windup ?? kind.Windup) > 0)
        {
            context.Effect("swing_" + kind.Trail, player.Map, player.X, player.Y - 0.5f, (int)player.Facing);
        }

        if (kind.Shape == WeaponShape.Slam)
        {
            Sweep(context, player, pending.Power, reach, weapon.Spread ?? kind.Spread, blow with { Slash = false });
            Ring(context, player, reach);
            Mastery(player, kind.Id, 1);
            pending.Left = 0;
            return;
        }

        if (Sweep(context, player, pending.Power, reach, weapon.Spread ?? kind.Spread, blow))
        {
            Mastery(player, kind.Id, 1);
        }

        if (--pending.Left > 0)
        {
            pending.Seconds = pending.Gap;
        }
    }

    private void Ring(ISimContext context, PlayerState player, float reach)
    {
        context.Sound("blast", player.Map, player.X, player.Y);

        for (int spoke = 0; spoke < 8; spoke++)
        {
            float angle = spoke * MathF.Tau / 8;
            context.Effect("grit", player.Map, player.X + (MathF.Cos(angle) * reach * 0.8f), player.Y + (MathF.Sin(angle) * reach * 0.8f) - 0.4f);
        }
    }

    // A farmer lunges up to two tiles the way they face before the point lands.
    private void Lunge(ISimContext context, PlayerState player)
    {
        if (!context.State.Maps.TryGetValue(player.Map, out MapState? map))
        {
            return;
        }

        (float x, float y) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };
        (player.X, player.Y) = movement.Move(map, player.X, player.Y, x * 1.8f, y * 1.8f);
    }

    // Draws the nearest foes in a line ahead in to the farmer's feet.
    private void Pull(ISimContext context, PlayerState player, float reach)
    {
        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => enemy.Map == player.Map && !context.Catalog.Enemies[enemy.Kind].IsHeavy && Math.Abs(enemy.X - player.X) + Math.Abs(enemy.Y - player.Y) < reach).ToList())
        {
            float dx = player.X - enemy.X;
            float dy = player.Y - enemy.Y;
            float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));
            enemy.PushX = dx / length * 6;
            enemy.PushY = dy / length * 6;
        }
    }

    // A shield's bash, and the shots of a bow or crossbow drawn through the same swing.
    private void Bash(ISimContext context, PlayerState player, WeaponInfo weapon, WeaponClassInfo kind, int power, Blow blow)
    {
        if (kind.Shape == WeaponShape.Guard)
        {
            if (Sweep(context, player, power, Reach(context, player, weapon, kind), weapon.Spread ?? kind.Spread, blow))
            {
                Mastery(player, kind.Id, 1);
            }
        }
    }

    // A bolt of the staff flies as an arrow does, but costs no arrow.
    private void Cast(ISimContext context, PlayerState player, WeaponInfo weapon, int power, float scale)
    {
        (float dx, float dy) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };
        string kind = weapon.Status switch { "burn" => "bolt_ember", "chill" => "bolt_frost", "shock" => "bolt_spark", "poison" => "bolt_bog", _ => "bolt_plain" };
        context.State.Arrows.Add(new ArrowState
        {
            Id = context.State.World.NextId++,
            Map = player.Map,
            X = player.X,
            Y = player.Y - 0.3f,
            DriftX = dx * 11,
            DriftY = dy * 11,
            Life = 0.65f * scale,
            Power = power,
            Owner = player.Id,
            Kind = kind,
            Status = weapon.Status ?? "",
            Chance = weapon.Chance,
        });
        player.Burn(2);
        context.Sound("swing", player.Map, player.X, player.Y);
    }

    private void Mastery(PlayerState player, string weaponClass, int points)
        => player.Mastery[weaponClass] = player.Mastery.GetValueOrDefault(weaponClass) + points;

    // Lets go of the button: a shield is lowered, and a charge that filled is spent on the weapon's special.
    private void Let(ISimContext context, PlayerState player)
    {
        float charged = player.Charge;
        player.Charge = 0;

        if (player.Guarding)
        {
            player.Guarding = false;
            return;
        }

        if (charged <= 0 || player.Activity == PlayerActivity.Downed || context.Catalog.WeaponOf(player.Held) is not { } weapon)
        {
            return;
        }

        WeaponClassInfo kind = context.Catalog.ClassOf(weapon);
        float needed = kind.Charge * (100 - Mastered(context, player, kind.Id, "charge")) / 100;

        if (charged >= needed && kind.Shape != WeaponShape.Guard)
        {
            Special(context, player, weapon, kind);
        }
    }

    // Charges fill, shields run down, rolls and turned blows run out, and what was begun comes down.
    private void Tend(ISimContext context, float seconds)
    {
        foreach (int id in struck.Keys.ToList())
        {
            (string owner, float time) = struck[id];
            struck[id] = (owner, time - seconds);

            if (time - seconds <= 0)
            {
                struck.Remove(id);
            }
        }

        foreach (PlayerState player in context.Active)
        {
            player.Rolling = MathF.Max(0, player.Rolling - seconds);
            player.RollRest = MathF.Max(0, player.RollRest - seconds);
            player.Riposte = MathF.Max(0, player.Riposte - seconds);
            player.Stunned = MathF.Max(0, player.Stunned - seconds);

            if (player.Rolling <= 0)
            {
                dodged.Remove(player.Id);
            }

            player.GuardBroken = MathF.Max(0, player.GuardBroken - seconds);

            if (player.Activity is PlayerActivity.Downed or PlayerActivity.Sleeping || player.Stowed || context.Catalog.WeaponOf(player.Held) is null)
            {
                player.Charge = 0;
                player.Guarding = false;
                player.Pending.Clear();
                continue;
            }

            if (player.Charge > 0)
            {
                player.Charge += seconds;
            }

            if (player.Guarding)
            {
                player.GuardSeconds += seconds;
            }

            for (int index = player.Pending.Count - 1; index >= 0; index--)
            {
                PendingBlow pending = player.Pending[index];
                pending.Seconds -= seconds;

                if (pending.Seconds > 0)
                {
                    continue;
                }

                Fall(context, player, pending);

                if (pending.Left <= 0)
                {
                    player.Pending.RemoveAt(index);
                }
            }
        }
    }
}
