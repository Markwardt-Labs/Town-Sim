namespace Markwardt.TownSim;

/// <summary>What eating or drinking something does for a farmer, whether from their own pack or from a picnic.</summary>
internal interface IEating
{
    /// <summary>Tells whether there is any point in a farmer having something.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="food">What would be eaten.</param>
    /// <returns>False when they are full and it would do nothing else for them.</returns>
    bool Wants(ISimContext context, PlayerState player, ItemInfo food);

    /// <summary>Gives a farmer the good of something eaten; where it came from is for the caller to take it out of.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="food">What is eaten.</param>
    /// <param name="generosity">How much of its usual energy and health it gives, in percent.</param>
    void Swallow(ISimContext context, PlayerState player, ItemInfo food, int generosity = 100);
}

/// <inheritdoc />
internal sealed class Eating(ILibrary library, IAlchemy alchemy) : IEating
{
    /// <inheritdoc />
    public bool Wants(ISimContext context, PlayerState player, ItemInfo food)
        // A brew that only works its effect is worth drinking on a full stomach.
        => food.Buff != BuffKind.None || (food.Kind == ItemKind.Brew && food.Energy <= 0) || player.Energy < player.MaxEnergy || player.Health < player.MaxHealth;

    /// <inheritdoc />
    public void Swallow(ISimContext context, PlayerState player, ItemInfo food, int generosity = 100)
    {
        int percent = player.Relish(food, context.State.World) * generosity / 100;
        int tired = player.Energy;
        player.Energy = Math.Min(player.MaxEnergy, player.Energy + (food.Energy * percent / 100));
        player.Health = Math.Min(player.MaxHealth, player.Health + (food.Health * percent / 100));

        if (player.Energy > tired)
        {
            context.Effect("mend", player.Map, player.X, player.Y - 1.6f, player.Energy - tired);
        }

        if (food.Kind == ItemKind.Food)
        {
            library.Seek(context, player, "cookery");
        }

        context.Sound("eat", player.Map, player.X, player.Y);
        player.Do(PlayerAct.Eating, 2.05f, food.Id);
        alchemy.Drink(context, player, food.Id);

        if (food.Buff == BuffKind.None)
        {
            return;
        }

        // More of the boost already running never cuts it short, as one wished for lasts all day.
        float lasts = player.Perks.Contains("gourmet") ? 1560 : context.State.Phase.BoostEnds;
        player.BuffUntil = player.ActiveBuff(context.State.Minutes) == food.Buff ? MathF.Max(player.BuffUntil, lasts) : lasts;
        player.Buff = food.Buff;
        string effect = food.Buff switch
        {
            BuffKind.Speed => "You feel light on your feet.",
            BuffKind.Might => "You feel strong.",
            BuffKind.Angler => "The fish seem less wily.",
            _ => "Your eyes catch every glint of ore.",
        };
        context.Toast(player.Id, effect);
    }
}
