namespace Markwardt.TownSim;

/// <summary>Watches a player's body for what is worth a sound: a rumbling stomach, a meal taking hold, a low heartbeat.</summary>
internal interface IVitalCues
{
    /// <summary>Looks at the player for this frame.</summary>
    /// <param name="self">The player.</param>
    /// <param name="minutes">The minute of the day.</param>
    /// <param name="delta">The seconds passed.</param>
    /// <returns>The name of the sound to play now, or null.</returns>
    string? Watch(PlayerState self, float minutes, float delta);
}

/// <inheritdoc />
internal sealed class VitalCues : IVitalCues
{
    private readonly Dictionary<BuffKind, int> known = [];
    private Hunger hunger;
    private bool seen;
    private float rumble;
    private float beat;

    /// <inheritdoc />
    public string? Watch(PlayerState self, float minutes, float delta)
    {
        string? cue = null;

        // What was already so when the player was first seen makes no sound.
        if (!seen)
        {
            seen = true;
            hunger = self.Hunger;
            Remember(self);
            return null;
        }

        Hunger now = self.Hunger;
        rumble = MathF.Max(0, rumble - delta);
        beat = MathF.Max(0, beat - delta);

        if (now != hunger)
        {
            cue = now == Hunger.Starving ? "debuff" : now == Hunger.Hungry ? "rumble" : null;
            rumble = now == Hunger.Starving ? 45 : 75;
            hunger = now;
        }
        else if (now != Hunger.Fed && rumble <= 0)
        {
            cue = "rumble";
            rumble = now == Hunger.Starving ? 45 : 75;
        }

        if (cue is null && Started(self))
        {
            cue = "buff";
        }

        Remember(self);

        if (cue is null && self.Health > 0 && self.Health * 4 <= self.MaxHealth && beat <= 0 && self.Activity != PlayerActivity.Downed)
        {
            cue = "heartbeat";
            beat = 1.2f;
        }

        return cue;
    }

    private bool Started(PlayerState self)
    {
        foreach ((BuffKind kind, ActiveBuff buff) in self.Buffs)
        {
            if (!known.TryGetValue(kind, out int before) || before != buff.Potency)
            {
                return true;
            }
        }

        return false;
    }

    private void Remember(PlayerState self)
    {
        known.Clear();

        foreach ((BuffKind kind, ActiveBuff buff) in self.Buffs)
        {
            known[kind] = buff.Potency;
        }
    }
}
