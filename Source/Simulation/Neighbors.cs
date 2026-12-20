namespace Markwardt.TownSim;

/// <summary>The favors that close friends among the villagers do.</summary>
internal interface INeighbors
{
    /// <summary>Gets how many days pass before the same villager can be asked again.</summary>
    int Rest { get; }

    /// <summary>Gets the favor a player may ask of a villager today, which goes round their favors in turn.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    /// <param name="day">Today.</param>
    /// <returns>The favor, or null when they are not yet close enough or it was asked too lately.</returns>
    KindnessInfo? Open(ICatalog catalog, PlayerState player, string villager, int day);

    /// <summary>Asks the villager being talked to for their favor.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="villager">The villager.</param>
    void Ask(ISimContext context, PlayerState player, string villager);
}

/// <inheritdoc />
internal sealed class Neighbors : INeighbors
{
    private readonly int hearts = 6;

    /// <inheritdoc />
    public int Rest => 7;

    /// <inheritdoc />
    public KindnessInfo? Open(ICatalog catalog, PlayerState player, string villager, int day)
        => player.Relationships.GetValueOrDefault(villager) is { } bond && bond.Hearts >= hearts
            && (!player.Kindnesses.TryGetValue(villager, out int last) || day - last >= Rest)
            ? Next(catalog, player, villager)
            : null;

    /// <inheritdoc />
    public void Ask(ISimContext context, PlayerState player, string villager)
    {
        if (player.Conversation?.Villager != villager || Open(context.Catalog, player, villager, context.State.World.Day) is not { } kindness)
        {
            return;
        }

        string name = context.Catalog.Villager(villager)!.Name;

        // A favor with nothing to work on is kept for another day.
        if (!Do(context, player, kindness))
        {
            context.Toast(player.Id, $"{name} finds nothing that wants doing today.");
            return;
        }

        player.Kindnesses[villager] = context.State.World.Day;
        player.Favors[villager] = player.Favors.GetValueOrDefault(villager) + 1;
        context.State.World.Count("kindnesses");
        context.Toast(player.Id, $"{name}: \"{kindness.Words}\"");
        context.Sound("gift", player.Map, player.X, player.Y);
        context.Effect("heart", player.Map, player.X, player.Y - 1);
    }

    private KindnessInfo? Next(ICatalog catalog, PlayerState player, string villager)
    {
        List<KindnessInfo> favors = [.. catalog.Kindnesses.Where(kindness => kindness.Villager == villager)];

        return favors.Count == 0 ? null : favors[player.Favors.GetValueOrDefault(villager) % favors.Count];
    }

    private bool Do(ISimContext context, PlayerState player, KindnessInfo kindness)
    {
        switch (kindness.Kind)
        {
            case KindnessKind.Gift:
                context.Give(player, kindness.Item!, kindness.Count);
                return true;
            case KindnessKind.Water:
                return Water(context);
            case KindnessKind.Heal:
                if (player.Health >= player.MaxHealth && player.Energy >= player.MaxEnergy)
                {
                    return false;
                }

                player.Health = player.MaxHealth;
                player.Energy = player.MaxEnergy;
                return true;
            case KindnessKind.Hay:
                context.State.World.Count("hay", kindness.Count);
                return true;
            case KindnessKind.Hurry:
                return Hurry(context);
            case KindnessKind.Groom:
                return Groom(context);
            case KindnessKind.Encore:
                return Encore(context, player);
            case KindnessKind.Beacon:
                return context.State.World.Kindle();
            case KindnessKind.Towel:
                if (player.Soaked == context.State.World.Day)
                {
                    return false;
                }

                player.Soaked = context.State.World.Day;
                player.MellowUntil = context.State.World.GlowEnds(context.State.Phase);
                return true;
            case KindnessKind.Drill:
                BuffKind active = player.ActiveBuff(context.State.Minutes);

                if (active != BuffKind.None && (active != BuffKind.Might || player.BuffUntil >= 26 * 60))
                {
                    return false;
                }

                player.Buff = BuffKind.Might;
                player.BuffUntil = 26 * 60;
                return true;
            default:
                return false;
        }
    }

    private bool Encore(ISimContext context, PlayerState player)
    {
        List<string> played = [.. player.Sung.Where(song => song.Value == context.State.World.Day && !context.Catalog.Songs.Any(known => known.Id == song.Key && known.Kind is SongEffect.Rain or SongEffect.Clear)).Select(song => song.Key)];

        foreach (string song in played)
        {
            player.Sung.Remove(song);
        }

        return played.Count > 0;
    }

    private bool Water(ISimContext context)
    {
        bool watered = false;

        foreach ((MapState map, int index) in context.State.FarmSoil().Where(entry => !entry.Map.Soil[entry.Index].Watered).ToList())
        {
            map.Soil[index].Watered = true;
            context.Touch(map, map.CellAt(index));
            watered = true;
        }

        return watered;
    }

    private bool Hurry(ISimContext context)
    {
        bool hurried = false;

        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject machine) in map.Objects.Where(pair => pair.Value is { Making: not null, Age: > 0 }))
            {
                machine.Age--;
                context.Touch(map, map.CellAt(index));
                hurried = true;
            }
        }

        return hurried;
    }

    private bool Groom(ISimContext context)
    {
        bool groomed = false;

        foreach (AnimalState animal in context.State.Animals.Where(animal => !animal.Petted))
        {
            animal.Petted = true;
            animal.Affection = Math.Min(200, animal.Affection + 10);
            groomed = true;
        }

        foreach (PetState pet in context.State.Pets.Where(pet => !pet.Petted))
        {
            pet.Petted = true;
            pet.Affection = Math.Min(200, pet.Affection + 10);
            groomed = true;
        }

        return groomed;
    }
}
