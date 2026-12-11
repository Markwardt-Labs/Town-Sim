namespace Markwardt.TownSim;

/// <summary>A scripted player who fights the way an ordinary one does: walks up, swings a few times a second now and then missing, and when careful eats and backs away when hurt.</summary>
/// <param name="player">The player it plays.</param>
/// <param name="random">Its chance, for how often it swings and misses.</param>
/// <param name="careful">Whether it eats when low on health and runs when it has nothing left to eat.</param>
internal sealed class FightBot(PlayerState player, Random random, bool careful)
{
    private float cooldown;

    private float fled;

    private int food = 4;

    private int last = player.Health;

    /// <summary>Gets the player it plays.</summary>
    public PlayerState Player { get; } = player;

    /// <summary>Gets the health lost so far, before any eaten food.</summary>
    public float Taken { get; private set; }

    /// <summary>Gets a value indicating whether it was knocked down at any point.</summary>
    public bool Fell { get; private set; }

    /// <summary>Settles its tally at the end of a fight.</summary>
    public void Finish()
    {
        Taken += Math.Max(0, last - Player.Health);
        Fell |= Player.Activity == PlayerActivity.Downed;
    }

    /// <summary>Decides what to do for the next moment and does it.</summary>
    /// <param name="game">The game.</param>
    /// <param name="seconds">The length of the moment.</param>
    public void Act(TestGame game, float seconds)
    {
        Taken += Math.Max(0, last - Player.Health);
        last = Player.Health;

        if (Player.Activity == PlayerActivity.Downed)
        {
            Fell = true;
            return;
        }

        cooldown -= seconds;
        fled -= seconds;
        EnemyState? target = game.State.Enemies.Where(enemy => enemy.Map == Player.Map).OrderBy(Distance).FirstOrDefault();

        if (target is null)
        {
            game.Walk(Player, 0, 0);
            return;
        }

        if (careful && Player.Activity == PlayerActivity.Idle && Player.Health < Player.MaxHealth * 0.4f && food > 0 && cooldown <= 0)
        {
            food--;
            Player.Health = Math.Min(Player.MaxHealth, Player.Health + 60);
            cooldown = 0.5f;
            last = Player.Health;
            return;
        }

        if (careful && Player.Health < Player.MaxHealth * 0.3f && food == 0)
        {
            fled = 3;
        }

        float dx = target.X - Player.X;
        float dy = target.Y - Player.Y;
        float length = MathF.Max(0.01f, MathF.Sqrt((dx * dx) + (dy * dy)));

        if (fled > 0)
        {
            game.Walk(Player, -dx / length, -dy / length);
            return;
        }

        if (length > 1.45f)
        {
            game.Walk(Player, dx / length, dy / length);
            return;
        }

        game.Walk(Player, 0, 0);

        if (Player.Activity != PlayerActivity.Idle || cooldown > 0)
        {
            return;
        }

        bool miss = random.NextDouble() < 0.2;
        game.Send(Player, CommandKind.Use, new Cell((int)MathF.Floor(miss ? Player.X + 3 : target.X), (int)MathF.Floor(miss ? Player.Y - 3 : target.Y)));
        cooldown = 0.42f + (float)(random.NextDouble() * 0.4);
    }

    private float Distance(EnemyState enemy)
        => MathF.Sqrt(((enemy.X - Player.X) * (enemy.X - Player.X)) + ((enemy.Y - Player.Y) * (enemy.Y - Player.Y)));
}
