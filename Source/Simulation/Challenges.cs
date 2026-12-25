namespace Markwardt.TownSim;

/// <summary>The optional challenge areas: laying their entrances, opening one by a way in, sending out its guardians and paying out when they are down.</summary>
internal interface IChallenges
{
    /// <summary>Lays each entrance still to be emptied where its area is open, and sends the guardians of the open ones out again.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Tries an entrance.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who tries it.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="fixture">The entrance.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);
}

/// <inheritdoc />
internal sealed class Challenges(ICombat combat, ILanding landing, ISettlement settlement) : IChallenges
{
    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (ChallengeInfo challenge in context.Catalog.Challenges.Where(found => !world.Lore.Contains("chal_" + found.Id)))
        {
            if (context.State.ZoneOf(challenge.Area) is not { } zone || context.Catalog.Obstacles.Any(obstacle => obstacle.Area == challenge.Area && !world.Cleared.Contains(obstacle.Id)))
            {
                continue;
            }

            MapObject? laid = zone.Map.Objects.Values.FirstOrDefault(found => found.Kind == ObjectKind.Fixture && found.Text == challenge.Id);

            if (laid is null)
            {
                landing.Place(context, zone, 1, () => new MapObject { Kind = ObjectKind.Fixture, Item = challenge.Look, Health = 1, Text = challenge.Id });
            }
            else if (laid.Age > 0 && !Guarded(context, zone.Map, challenge))
            {
                Send(context, zone, challenge);
            }
        }
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Challenges.FirstOrDefault(found => found.Id == fixture.Text) is not { } challenge || context.State.ZoneOf(challenge.Area) is not { } zone)
        {
            return;
        }

        if (fixture.Age == 0)
        {
            if (challenge.Ways.FirstOrDefault(way => way.Open(context, player) && Spend(context, player, way)) is not { } opened)
            {
                context.Read(player, challenge.Name, challenge.Shut);
                return;
            }

            fixture.Age = 1;
            Send(context, zone, challenge);
            context.Sound("build", map.Id, target.X, target.Y);
            context.Toast(player.Id, $"{player.Name} {opened.Text}.");
            context.Touch(map);
            return;
        }

        if (Guarded(context, map, challenge))
        {
            context.Refuse(player, $"{challenge.Name} is still guarded.");
            return;
        }

        fixture.Health = 0;
        world.Lore.Add("chal_" + challenge.Id);
        world.Count("challenges");
        world.Money += challenge.Money;

        if (challenge.Item is { } item)
        {
            context.Give(player, item, challenge.Count);
        }

        for (int chest = 0; chest < challenge.Chests; chest++)
        {
            Cell spot = map.OpenNear(new Cell(target.X + context.Random.Next(-2, 3), target.Y + context.Random.Next(-2, 3)));
            map.Objects[map.Index(spot)] = new MapObject { Kind = ObjectKind.Treasure, Item = "chest", Health = 1, Age = 1 };
        }

        context.Effect("glitter", map.Id, target.X + 0.5f, target.Y - 0.5f);
        context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Challenge Cleared" });
        context.Announce($"{player.Name} cleared {challenge.Name}.");
        context.Touch(map);
    }

    private bool Spend(ISimContext context, PlayerState player, ObstacleWay way)
        => settlement.Pay(context, player, way.Materials, way.Gold);

    private bool Guarded(ISimContext context, MapState map, ChallengeInfo challenge)
        => context.State.Enemies.Any(enemy => enemy.Map == map.Id && enemy.Champion && challenge.Guards.Any(guard => guard.Kind == enemy.Kind));

    private void Send(ISimContext context, Zone zone, ChallengeInfo challenge)
    {
        foreach (HappeningBeast guard in challenge.Guards)
        {
            if (combat.Scatter(context, guard.Kind, zone.Map, guard.Count, zone.Id) > 0)
            {
                combat.Promote(context.State.Enemies[^1]);
            }
        }
    }
}
