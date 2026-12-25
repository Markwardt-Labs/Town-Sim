namespace Markwardt.TownSim;

/// <summary>What each player wears: the combat attire when they are in a fight or, once they have been in one, chose it, otherwise warm or cold by the weather where they stand.</summary>
internal sealed partial class Simulation
{
    private readonly Dictionary<string, int> hurts = [];
    private readonly float fightReach = 7f;
    private readonly float fightHold = 6f;

    // A fight is on while an awake enemy is near or a blow was just taken near one, and it stays on for a few seconds after, so the attire never flickers between two blows.
    private void Dress(IReadOnlyList<PlayerState> players, float seconds)
    {
        foreach (PlayerState player in players)
        {
            bool near = player.Activity != PlayerActivity.Downed && context.State.Enemies.Any(enemy => enemy.Map == player.Map && enemy.Health > 0 && enemy.Dozing <= 0 && MathF.Abs(enemy.X - player.X) < fightReach && MathF.Abs(enemy.Y - player.Y) < fightReach && ((enemy.X - player.X) * (enemy.X - player.X)) + ((enemy.Y - player.Y) * (enemy.Y - player.Y)) < fightReach * fightReach);
            bool hurt = hurts.TryGetValue(player.Id, out int before) && player.Health < before && context.State.Enemies.Any(enemy => enemy.Map == player.Map && MathF.Abs(enemy.X - player.X) < fightReach * 2 && MathF.Abs(enemy.Y - player.Y) < fightReach * 2);
            hurts[player.Id] = player.Health;

            if (near || hurt)
            {
                player.FightSeconds = fightHold;
            }
            else if (player.FightSeconds > 0)
            {
                player.FightSeconds = MathF.Max(0, player.FightSeconds - seconds);
            }

            AttireKind wanted = player.Fighting || player.Armed ? AttireKind.Combat : context.State.Climate(player);

            // An attire starts, the first time it is worn, from the warm one as it is by now: with its hair and in the first colour of its outfit.
            if (wanted == AttireKind.Cold && !player.ColdKnown)
            {
                player.ColdKnown = true;
                player.Attires = player.Attires.WithDefaults(wanted);
            }
            else if (wanted == AttireKind.Combat && !player.CombatKnown)
            {
                player.CombatKnown = true;
                player.Attires = player.Attires.WithDefaults(wanted);
            }

            if (player.Worn != wanted)
            {
                player.Worn = wanted;
            }
        }
    }

    // The combat attire goes on and off by choice once there has been a fight, but not during one.
    private void Arm(PlayerState actor)
    {
        if (!actor.CombatKnown)
        {
            return;
        }

        if (actor.Fighting)
        {
            context.Refuse(actor, "Not in a fight.");
            return;
        }

        actor.Armed = !actor.Armed;
        Dress([actor], 0);
    }
}
