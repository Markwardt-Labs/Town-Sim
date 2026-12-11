namespace Markwardt.TownSim;

/// <summary>The bow and the arrows it looses.</summary>
internal interface IArchery
{
    /// <summary>Looses an arrow toward a tile, if there is one in the pack.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The archer.</param>
    /// <param name="target">The tile aimed at.</param>
    void Loose(ISimContext context, PlayerState player, Cell target);

    /// <summary>Flies the arrows on.</summary>
    /// <param name="context">The game.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, float seconds);
}

/// <inheritdoc />
internal sealed class Archery(ICombat combat) : IArchery
{
    private readonly float pace = 13;
    private readonly float reach = 0.65f;

    /// <inheritdoc />
    public void Loose(ISimContext context, PlayerState player, Cell target)
    {
        float dx = target.X + 0.5f - player.X;
        float dy = target.Y + 0.5f - (player.Y - 0.3f);
        float length = MathF.Sqrt((dx * dx) + (dy * dy));

        if (!player.Inventory.Remove("arrow"))
        {
            context.Toast(player.Id, "You are out of arrows.");
            return;
        }

        // Something right beside them says only which way, so a key or a button shoots dead straight.
        if (length < 1.7f)
        {
            (dx, dy) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };
            length = 1;
        }

        int power = 12 + player.Level(SkillKind.Combat)
            + (player.Ring == "ruby_ring" ? 5 : 0)
            + (player.ActiveBrew(context.State.Minutes) == BrewKind.Ogre ? 12 : player.ActiveBuff(context.State.Minutes) == BuffKind.Might ? 6 : 0)
            + (player.Perks.Contains("fighter") ? 6 : 0);
        power = player.Enchanted("keen") ? power * 6 / 5 : power;
        context.State.Arrows.Add(new ArrowState { Id = context.State.World.NextId++, Map = player.Map, X = player.X, Y = player.Y - 0.3f, DriftX = dx / length * pace, DriftY = dy / length * pace, Life = 0.65f, Power = power, Owner = player.Id });
        player.Activity = PlayerActivity.Swinging;
        player.ActivitySeconds = 0.45f;
        player.Swings++;
        player.Moving = false;
        context.Sound("swing", player.Map, player.X, player.Y);
    }

    /// <inheritdoc />
    public void Update(ISimContext context, float seconds)
    {
        foreach (ArrowState arrow in context.State.Arrows.ToList())
        {
            // Short hops, so a fast arrow cannot pass through anything between two moments.
            int hops = Math.Max(1, (int)MathF.Ceiling(pace * seconds / 0.4f));
            float hop = seconds / hops;
            arrow.Life -= seconds;

            for (int step = 0; step < hops; step++)
            {
                arrow.X += arrow.DriftX * hop;
                arrow.Y += arrow.DriftY * hop;

                if (Struck(context, arrow) || Stopped(context, arrow))
                {
                    arrow.Life = 0;
                    break;
                }
            }

            if (arrow.Life <= 0)
            {
                context.State.Arrows.Remove(arrow);
            }
        }
    }

    private bool Struck(ISimContext context, ArrowState arrow)
    {
        EnemyState? enemy = context.State.Enemies.FirstOrDefault(enemy => enemy.Map == arrow.Map
            && MathF.Abs(enemy.X - arrow.X) < reach && MathF.Abs(enemy.Y - 0.3f - arrow.Y) < reach);

        if (enemy is null || !context.State.Players.TryGetValue(arrow.Owner, out PlayerState? owner))
        {
            return false;
        }

        combat.Wound(context, owner, enemy, arrow.Power);

        if (enemy.Health <= 0 && owner.Activity != PlayerActivity.Downed && owner.Enchanted("vigor"))
        {
            owner.Health = Math.Min(owner.MaxHealth, owner.Health + 5);
        }

        return true;
    }

    // Water and open ground let an arrow by; walls, buildings, trees and rock do not.
    private bool Stopped(ISimContext context, ArrowState arrow)
    {
        if (!context.State.Maps.TryGetValue(arrow.Map, out MapState? map))
        {
            return true;
        }

        Cell cell = new((int)MathF.Floor(arrow.X), (int)MathF.Floor(arrow.Y));
        return map.GroundAt(cell) is Ground.Wall or Ground.CaveWall or Ground.SandWall or Ground.Void or Ground.Crag
            || map.BuildingAt(cell) is not null
            || map.ObjectAt(cell)?.Kind is ObjectKind.Tree or ObjectKind.Rock or ObjectKind.Ore or ObjectKind.Scenery or ObjectKind.Obstacle or ObjectKind.GiantCrop or ObjectKind.FruitTree;
    }
}
