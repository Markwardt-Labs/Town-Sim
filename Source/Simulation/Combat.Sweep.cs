namespace Markwardt.TownSim;

internal sealed partial class Combat
{
    // Every blow of a weapon lands here: the foes in reach and in the line of the swing are hurt, thrown back, staggered and left with what the blow carries.
    private bool Sweep(ISimContext context, PlayerState player, int power, float reach, float spread, Blow blow)
    {
        bool hit = false;
        bool drawn = false;
        (float faceX, float faceY) = player.Facing switch { Direction.Left => (-1f, 0f), Direction.Right => (1f, 0f), Direction.Up => (0f, -1f), _ => (0f, 1f) };

        if (blow.Slash)
        {
            context.Effect("slash", player.Map, player.X + (faceX * 0.8f), player.Y - 0.5f + (faceY * 0.8f));
        }

        // The very area that is about to be looked at, so that what is drawn is what is hit.
        context.Effect("reach", player.Map, player.X, player.Y, new SweepArea(player.Facing, reach, spread).Packed);

        foreach (EnemyState enemy in context.State.Enemies.Where(enemy => enemy.Map == player.Map).ToList())
        {
            float dx = enemy.X - player.X;
            float dy = enemy.Y - player.Y;
            float distance = MathF.Sqrt((dx * dx) + (dy * dy));

            if (distance > reach || (distance > 0.7f && (dx * faceX) + (dy * faceY) < distance * spread) || Walled(context, player, enemy, distance))
            {
                continue;
            }

            hit = true;
            bool heavy = context.Catalog.Enemies[enemy.Kind].IsHeavy;
            float push = (heavy ? 2.5f : 7) * blow.Knock;
            int dealt = Soak(enemy, Plated(context, enemy, Pulled(context, player, enemy, power), blow.Pierce) + Combo(context, player, enemy));
            Rouse(enemy);
            enemy.Health -= dealt;
            enemy.Hurt = heavy ? 0.25f : MathF.Max(0.25f, blow.Stagger);
            enemy.PushX = distance > 0 ? dx / distance * push : faceX * push;
            enemy.PushY = distance > 0 ? dy / distance * push : faceY * push;

            if (blow.Break && heavy)
            {
                enemy.Act = EnemyAct.Dazed;
                enemy.ActSeconds = 1.2f;
            }

            // Nothing is drawn in to a spot it could not stand on.
            if (blow.Pull && !drawn && !heavy && Footing(context, enemy, player.X + (faceX * 1.1f), player.Y + (faceY * 1.1f)))
            {
                drawn = true;
                enemy.X = player.X + (faceX * 1.1f);
                enemy.Y = player.Y + (faceY * 1.1f);
                enemy.PushX = 0;
                enemy.PushY = 0;
            }

            Mark(context, enemy, dealt);

            if (blow.Status is { } status && enemy.Health > 0)
            {
                Afflict(context, enemy, status, blow.Chance, player);
            }

            if (enemy.Health <= 0)
            {
                Defeat(context, player, enemy);

                if (player.Enchanted("vigor"))
                {
                    player.Health = Math.Min(player.MaxHealth, player.Health + 5);
                }
            }
        }

        return hit;
    }

    // Water beasts keep to water; everything else needs open ground.
    private bool Footing(ISimContext context, EnemyState enemy, float x, float y)
    {
        MapState map = context.State.Maps[enemy.Map];
        Cell cell = new((int)MathF.Floor(x), (int)MathF.Floor(y));
        return enemy.Kind is "sea_serpent" or "raider" ? map.GroundAt(cell) == Ground.Water : !map.IsBlocked(cell);
    }
}
