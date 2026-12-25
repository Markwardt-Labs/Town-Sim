namespace Markwardt.TownSim;

/// <summary>Friends who come out with a farmer for the day and lend a hand.</summary>
internal interface ICompanions
{
    /// <summary>Asks a villager who is being talked to to come along, or sends the one already along home.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer asking.</param>
    /// <param name="villager">The villager.</param>
    void Ask(ISimContext context, PlayerState player, string villager);

    /// <summary>Gives the companion who is out with a farmer an order: 0 follow and fight, 1 attack at range, 2 hold fire, 3 stay.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="order">The order.</param>
    void Order(ISimContext context, PlayerState player, int order);

    /// <summary>Tells whether a companion is out with a fallen farmer and can still help them up, so that being alone does not end the fall at once.</summary>
    /// <param name="context">The game.</param>
    /// <returns>Whether help may come.</returns>
    bool Waiting(ISimContext context);

    /// <summary>Sends every companion home as the day ends.</summary>
    /// <param name="context">The game.</param>
    void Dismiss(ISimContext context);

    /// <summary>Sends one companion home, as when they are needed elsewhere.</summary>
    /// <param name="context">The game.</param>
    /// <param name="villager">The villager, who may or may not be out with a farmer.</param>
    void Recall(ISimContext context, VillagerState villager);

    /// <summary>Sends home those whose farmer has left the game, which is done even while the world holds still.</summary>
    /// <param name="context">The game.</param>
    void Forsake(ISimContext context);

    /// <summary>Keeps each companion at their farmer's side and at work, and sends home those whose farmer has gone to bed.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Companions(IMovement movement, ICombat combat, IMachines machines, ISkills skills) : ICompanions
{
    private readonly float pace = 4.8f;

    /// <inheritdoc />
    public void Ask(ISimContext context, PlayerState player, string villager)
    {
        if (player.Conversation?.Villager != villager || !context.State.Villagers.TryGetValue(villager, out VillagerState? friend) || !friend.Arrived
            || context.Catalog.Companions.FirstOrDefault(known => known.Villager == villager) is not { } info)
        {
            return;
        }

        if (friend.Following == player.Id)
        {
            Release(context, friend);
            return;
        }

        // Nobody is called away from a supper they are cooking or sitting at.
        if (friend.Following is not null || context.State.Supper.Holds(villager) || player.Relationships.GetValueOrDefault(villager) is not { Companionable: true })
        {
            return;
        }

        string name = context.Catalog.Villager(villager)!.Name;

        if (context.State.Matches.Any(match => match.Neighbor == villager))
        {
            context.Refuse(player, $"{name} is in the middle of a game.");
            return;
        }

        // Only one at a time, so asking another sends the first home.
        foreach (VillagerState other in context.State.Villagers.Values.Where(other => other.Following == player.Id).ToList())
        {
            Release(context, other);
        }

        friend.Following = player.Id;
        friend.FollowingSince = context.State.Phase.Ends;
        friend.Chore = 0;
        Say(friend, info.Joins);
        context.Toast(player.Id, $"{name} comes along. {info.Help}");
        context.Sound("talk", friend.Map, friend.X, friend.Y);
    }

    /// <inheritdoc />
    public void Order(ISimContext context, PlayerState player, int order)
    {
        if (order is < 0 or > 3)
        {
            return;
        }

        foreach (VillagerState friend in context.State.Villagers.Values.Where(other => other.Following == player.Id))
        {
            friend.Order = order;
            context.Sound("talk", friend.Map, friend.X, friend.Y);
        }
    }

    /// <inheritdoc />
    public bool Waiting(ISimContext context)
        => context.State.Villagers.Values.Any(friend => friend.Helped < 2 && friend.Following is { } id && context.Active.Any(player => player.Id == id && player.Map == friend.Map && player.Activity == PlayerActivity.Downed));

    /// <inheritdoc />
    public void Dismiss(ISimContext context)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Following is not null).ToList())
        {
            Release(context, villager, true);
        }
    }

    /// <inheritdoc />
    public void Recall(ISimContext context, VillagerState villager)
    {
        if (villager.Following is not null)
        {
            Release(context, villager);
        }
    }

    /// <inheritdoc />
    public void Forsake(ISimContext context)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Following is { } id && !context.Active.Any(player => player.Id == id)).ToList())
        {
            Release(context, villager);
        }
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Following is not null).ToList())
        {
            PlayerState? leader = context.Active.FirstOrDefault(player => player.Id == villager.Following);

            if (leader is null || leader.Activity == PlayerActivity.Sleeping || context.Catalog.Companions.FirstOrDefault(known => known.Villager == villager.Id) is not { } info)
            {
                Release(context, villager, leader?.Activity == PlayerActivity.Sleeping);
                continue;
            }

            if (context.Active.Any(player => player.Conversation?.Villager == villager.Id) || context.State.Matches.Any(match => match.Neighbor == villager.Id))
            {
                villager.Moving = false;
                continue;
            }

            // Nobody comes diving or into the ring: a friend waits on the pier or at the gate until their farmer is back.
            if (leader.Map == "reef")
            {
                MapState isles = context.State.MapOf("isle")!;
                Cell pier = isles.PlaceOf("isle", "pier");
                (villager.Map, villager.X, villager.Y, villager.Moving) = (isles.Id, pier.X + 0.5f, pier.Y + 0.6f, false);
                continue;
            }

            if (leader.Map == "arena")
            {
                MapState outdoors = context.State.MapOf("forest")!;
                Cell gate = outdoors.ArenaGate;
                (villager.Map, villager.X, villager.Y, villager.Moving) = (outdoors.Id, gate.X + 0.5f, gate.Y + 0.6f, false);
                continue;
            }

            Mend(context, villager, seconds);

            if (villager.Order != 3)
            {
                Keep(context, villager, leader, seconds);
            }

            Remark(context, villager, leader, seconds);
            villager.Chore -= seconds;

            if (villager.Chore <= 0)
            {
                villager.Chore = Work(context, villager, leader, info.Knack);
            }
        }
    }

    // A friend who sees a farmer lying hurt goes to them and helps them up, a couple of times a day, once they have been down a moment.
    private void Mend(ISimContext context, VillagerState villager, float seconds)
    {
        if (villager.Helped >= 2 || context.Active.FirstOrDefault(player => player.Map == villager.Map && player.Activity == PlayerActivity.Downed && player.ActivitySeconds <= 19 && MathF.Abs(player.X - villager.X) < 6 && MathF.Abs(player.Y - villager.Y) < 6) is not { } fallen)
        {
            return;
        }

        float dx = fallen.X - villager.X;
        float dy = fallen.Y - villager.Y;
        float length = MathF.Sqrt((dx * dx) + (dy * dy));

        if (length > 1.2f)
        {
            if (context.State.Maps.TryGetValue(villager.Map, out MapState? map))
            {
                float step = MathF.Min(length, pace * 1.3f * seconds);
                (villager.X, villager.Y) = movement.Move(map, villager.X, villager.Y, dx / length * step, dy / length * step);
                villager.Moving = true;
            }

            return;
        }

        villager.Helped++;
        fallen.Activity = PlayerActivity.Idle;
        fallen.Health = fallen.MaxHealth / 3;
        fallen.Invulnerable = 3;
        combat.Revived(context, null, fallen);
        context.Toast(null, $"{context.Catalog.Villager(villager.Id)!.Name} helped {fallen.Name} up.");
        context.Effect("heart", fallen.Map, fallen.X, fallen.Y - 1.4f);
    }

    // A friend out with a farmer now and then remarks on the road, the place or the danger, in their own words.
    private void Remark(ISimContext context, VillagerState villager, PlayerState leader, float seconds)
    {
        villager.Chat -= seconds;

        if (villager.Chat > 0)
        {
            return;
        }

        villager.Chat = 60 + context.Random.Next(80);

        if (villager.Bubble.Length == 0 && context.Voice(villager.Id, leader, VoiceKind.Companion) is { } words)
        {
            villager.Say(words);
        }
    }

    // The picture of a ranged blow: it has no owner, so it harms nothing, and it lasts just long enough to reach the foe, which is hurt at once.
    private void Show(ISimContext context, VillagerState villager, EnemyState foe, string weaponClass)
    {
        if (!context.Catalog.WeaponClasses.TryGetValue(weaponClass, out WeaponClassInfo? kind) || kind.Shape != WeaponShape.Bolt)
        {
            return;
        }

        float dx = foe.X - villager.X;
        float dy = foe.Y - villager.Y;
        float length = MathF.Max(0.1f, MathF.Sqrt((dx * dx) + (dy * dy)));
        string bolt = weaponClass switch { "staff" => "bolt_ember", "crossbow" => "bolt", _ => "arrow" };
        float flight = weaponClass == "staff" ? 11 : 13;
        context.State.Arrows.Add(new ArrowState { Id = context.State.World.NextId++, Map = villager.Map, X = villager.X, Y = villager.Y - 0.3f, DriftX = dx / length * flight, DriftY = dy / length * flight, Life = length / flight, Kind = bolt });
    }

    // They walk behind their farmer, out of the way of whatever the farmer is facing.
    private void Keep(ISimContext context, VillagerState villager, PlayerState leader, float seconds)
    {
        villager.Moving = false;

        if (!context.State.Maps.TryGetValue(leader.Map, out MapState? map))
        {
            return;
        }

        (float behindX, float behindY) = leader.Facing switch
        {
            Direction.Left => (1.3f, 0f),
            Direction.Right => (-1.3f, 0f),
            Direction.Up => (0f, 1.3f),
            _ => (0f, -1.3f),
        };

        // Nobody wades after a boat or takes to the air: while their farmer is out on the water or aloft they make for the nearest open ground.
        bool away = leader.Afloat || leader.Flying;
        (float atX, float atY) = away ? movement.Move(map, leader.X, leader.Y, 0, 0, close: true) : (leader.X, leader.Y);

        if (away)
        {
            (behindX, behindY) = (0, 0);
        }

        float dx = atX + behindX - villager.X;
        float dy = atY + behindY - villager.Y;
        float length = MathF.Sqrt((dx * dx) + (dy * dy));

        if (villager.Map != leader.Map || length > 7)
        {
            villager.Map = leader.Map;
            villager.X = atX;
            villager.Y = atY;
            return;
        }

        // Close enough is left alone, so that a farmer turning on the spot is not circled.
        float apart = MathF.Sqrt(((atX - villager.X) * (atX - villager.X)) + ((atY - villager.Y) * (atY - villager.Y)));

        if (length < 0.2f || (!leader.Moving && apart is > 0.9f and < 1.9f))
        {
            return;
        }

        float step = MathF.Min(length, (pace + leader.Hurry) * seconds);
        (float x, float y) = movement.Move(map, villager.X, villager.Y, dx / length * step, dy / length * step);
        villager.Moving = x != villager.X || y != villager.Y;
        villager.Facing = MathF.Abs(dx) > MathF.Abs(dy) ? (dx < 0 ? Direction.Left : Direction.Right) : (dy < 0 ? Direction.Up : Direction.Down);
        villager.X = x;
        villager.Y = y;
    }

    // Does one piece of their kind of help, and says how long until they look for the next.
    private float Work(ISimContext context, VillagerState villager, PlayerState leader, CompanionKnack knack)
    {
        if (!context.State.Maps.TryGetValue(villager.Map, out MapState? map))
        {
            return 1;
        }

        switch (knack)
        {
            case CompanionKnack.Guard:
                string weaponClass = context.Catalog.CompanionClasses.GetValueOrDefault(villager.Id, "sword");
                float range = villager.Order == 1 || weaponClass is "crossbow" or "staff" ? 5.5f : weaponClass is "spear" or "whip" ? 4.5f : 3.5f;

                if (villager.Order == 2)
                {
                    return 0.5f;
                }

                EnemyState? foe = context.State.Enemies
                    .Where(enemy => enemy.Map == leader.Map && !enemy.Disguised && MathF.Abs(enemy.X - (villager.Order == 3 ? villager.X : leader.X)) < range && MathF.Abs(enemy.Y - (villager.Order == 3 ? villager.Y : leader.Y)) < range && !combat.Shielded(context, leader, enemy))
                    .OrderBy(enemy => MathF.Abs(enemy.X - villager.X) + MathF.Abs(enemy.Y - villager.Y))
                    .FirstOrDefault();

                if (foe is null || leader.Activity == PlayerActivity.Downed)
                {
                    return 0.3f;
                }

                context.Effect("chip", map.Id, foe.X, foe.Y - 0.5f);
                Show(context, villager, foe, weaponClass);
                combat.Aid(context, leader, villager, foe, weaponClass, leader.Relationships.GetValueOrDefault(villager.Id)?.Hearts ?? 0);
                return (weaponClass is "hammer" ? 2.2f : weaponClass is "dagger" ? 1f : 1.4f) * (villager.Order == 1 ? 0.8f : 1f);
            case CompanionKnack.Lull:
                // The great ones do not nod off to a hummed tune.
                EnemyState? restless = context.State.Enemies
                    .Where(enemy => enemy.Map == leader.Map && enemy.Dozing <= 0 && !context.Catalog.Enemies[enemy.Kind].IsHeavy && MathF.Abs(enemy.X - leader.X) < 3.5f && MathF.Abs(enemy.Y - leader.Y) < 3.5f)
                    .OrderBy(enemy => MathF.Abs(enemy.X - leader.X) + MathF.Abs(enemy.Y - leader.Y))
                    .FirstOrDefault();

                if (restless is null || leader.Activity == PlayerActivity.Downed)
                {
                    return 0.3f;
                }

                restless.Dozing = 2.5f;
                (restless.PushX, restless.PushY) = (0, 0);
                context.Effect("note", map.Id, restless.X, restless.Y - 0.8f);
                return 6;
            case CompanionKnack.Water:
                if (Nearest(map, villager, 3 + (leader.Level(SkillKind.Farming) / 4), map.Soil.Keys.Where(index => map.Soil[index] is { Crop: not null, Watered: false })) is not { } dry)
                {
                    return 1;
                }

                map.SoilAt(dry)!.Watered = true;
                context.Touch(map, dry);
                context.Effect("splash", map.Id, dry.X + 0.5f, dry.Y + 0.5f);
                context.Sound("water", map.Id, dry.X, dry.Y);
                return 1.5f;
            case CompanionKnack.Forage:
                // The eggs of the hunt are for the farmers to find. What would not fit is left growing, rather than picked only to lie on the ground.
                if (Nearest(map, villager, 4, map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Forage && pair.Value.Item != "painted_egg" && map.GroundAt(map.CellAt(pair.Key)) != Ground.Water && leader.Inventory.HasRoom(context.Catalog.Items[pair.Value.Item])).Select(pair => pair.Key)) is not { } wild)
                {
                    return 1;
                }

                string item = map.Objects[map.Index(wild)].Item;
                map.Objects.Remove(map.Index(wild));
                context.Touch(map, wild);
                context.Give(leader, item);
                context.State.World.Count("forage");

                if (context.Random.Next(100) < leader.Level(SkillKind.Foraging) * 3)
                {
                    context.Give(leader, item);
                }

                if (item == "pearl")
                {
                    context.State.World.Count("pearls");
                }

                skills.Practice(context, leader, SkillKind.Foraging, 4);
                context.Sound("pick", map.Id, wild.X, wild.Y);
                return 2;
            case CompanionKnack.Tinker:
                IEnumerable<int> ready = map.Objects
                    .Where(pair => pair.Value is { Kind: ObjectKind.Placed, Making: { } making, Age: <= 0 } && machines.IsMachine(context, pair.Value.Item) && leader.Inventory.HasRoom(context.Catalog.Items[making]))
                    .Select(pair => pair.Key);

                if (Nearest(map, villager, 3, ready) is not { } done)
                {
                    return 1;
                }

                machines.Tend(context, leader, map, done, map.Objects[map.Index(done)]);
                return 1.5f;
            case CompanionKnack.Cook:
                Relationship fed = leader.Relationship(villager.Id);

                if (fed.Servings >= 2 || leader.Activity == PlayerActivity.Downed || leader.Hunger == Hunger.Fed)
                {
                    return 1;
                }

                fed.Servings++;
                leader.Fill(200 + (leader.Level(SkillKind.Cooking) * 5));
                Say(villager, "Sit. Eat. Then carry on.");
                context.Effect("heart", map.Id, leader.X, leader.Y - 1.4f);
                context.Sound("eat", map.Id, leader.X, leader.Y);
                context.Toast(leader.Id, $"{context.Catalog.Villager(villager.Id)!.Name} presses something warm into your hands.");
                return 5;
            case CompanionKnack.Kettle:
                Relationship poured = leader.Relationship(villager.Id);

                if (poured.Servings >= 2 || leader.Activity == PlayerActivity.Downed || (leader.Hunger == Hunger.Fed && leader.Health >= leader.MaxHealth * 2 / 5))
                {
                    return 1;
                }

                poured.Servings++;
                leader.Fill(80);
                leader.Health = Math.Min(leader.MaxHealth, leader.Health + 20 + leader.Level(SkillKind.Cooking));
                Say(villager, "Drink. It is still hot.");
                context.Effect("steam", map.Id, leader.X, leader.Y);
                context.Sound("eat", map.Id, leader.X, leader.Y);
                context.Toast(leader.Id, $"{context.Catalog.Villager(villager.Id)!.Name} pours you a cup of hot barley tea.");
                return 5;
            default:
                return 5;
        }
    }

    // The closest of some tiles, if any is within a reach of the villager.
    private Cell? Nearest(MapState map, VillagerState villager, int reach, IEnumerable<int> tiles)
        => tiles
            .Select(map.CellAt)
            .Where(cell => MathF.Abs(cell.X + 0.5f - villager.X) <= reach && MathF.Abs(cell.Y + 0.5f - villager.Y) <= reach)
            .OrderBy(cell => MathF.Abs(cell.X + 0.5f - villager.X) + MathF.Abs(cell.Y + 0.5f - villager.Y))
            .Cast<Cell?>()
            .FirstOrDefault();

    private void Say(VillagerState villager, string words)
    {
        villager.Say(words);
    }

    private void Release(ISimContext context, VillagerState villager, bool dayEnds = false)
    {
        string? id = villager.Following;
        villager.Following = null;
        villager.Order = 0;
        villager.Helped = dayEnds ? 0 : villager.Helped;
        villager.Moving = false;
        villager.Path = [];
        villager.Goal = default;

        if (id is null || !context.State.Players.TryGetValue(id, out PlayerState? player))
        {
            return;
        }

        string name = context.Catalog.Villager(villager.Id)!.Name;

        // A proper spell together counts for something, once a day: one that saw the day move on, or that lasted to its end.
        if ((dayEnds || context.State.Minutes >= villager.FollowingSince) && player.Relationships.GetValueOrDefault(villager.Id) is { WalkedToday: false } bond)
        {
            bond.WalkedToday = true;
            bond.Points = Math.Min(2500, bond.Points + 40);
            villager.Remember($"Day {context.State.World.Day}: spent a good while out with {player.Name}.");

            if (context.State.World.Total("outing_" + villager.Id) == 0)
            {
                context.State.World.Count("companions");
            }

            context.State.World.Count("outing_" + villager.Id);
        }

        if (context.Catalog.Companions.FirstOrDefault(known => known.Villager == villager.Id) is { } info)
        {
            Say(villager, info.Leaves);
        }

        context.Toast(player.Id, $"{name} heads home.");
    }
}
