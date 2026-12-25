namespace Markwardt.TownSim;

/// <summary>The hidden places of the wild country: laying them out, and what happens when a farmer who meets their condition tries one.</summary>
internal interface ISecrets
{
    /// <summary>Lays out each secret that is still to be found where its area is open, and has not already been laid.</summary>
    /// <param name="context">The game.</param>
    void NewDay(ISimContext context);

    /// <summary>Tries a secret's fixture.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who tries it.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The tile.</param>
    /// <param name="fixture">The fixture.</param>
    void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture);

    /// <summary>Tells whether a secret's condition is met for a farmer right now.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The farmer.</param>
    /// <param name="secret">The secret.</param>
    /// <returns>True when it opens.</returns>
    bool Opens(ISimContext context, PlayerState player, SecretInfo secret);
}

/// <inheritdoc />
internal sealed class Secrets(ILanding landing) : ISecrets
{
    /// <inheritdoc />
    public void NewDay(ISimContext context)
    {
        WorldFacts world = context.State.World;

        foreach (SecretInfo secret in context.Catalog.Secrets.Where(found => !world.Lore.Contains("secret_" + found.Id) && (found.After is null || world.Lore.Contains("secret_" + found.After))))
        {
            if (context.State.Zones().FirstOrDefault(zone => zone.Id == secret.Area) is not { } place || place.Map.Objects.Values.Any(found => found.Kind == ObjectKind.Fixture && found.Text == secret.Id))
            {
                continue;
            }

            landing.Place(context, place, 1, () => new MapObject { Kind = ObjectKind.Fixture, Item = "secret_" + secret.Kind.ToString().ToLowerInvariant(), Health = 1, Text = secret.Id });
        }
    }

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, MapState map, Cell target, MapObject fixture)
    {
        WorldFacts world = context.State.World;

        if (context.Catalog.Secrets.FirstOrDefault(found => found.Id == fixture.Text) is not { } secret)
        {
            return;
        }

        string page = "secret_" + secret.Id;

        if (world.Lore.Contains(page))
        {
            context.Toast(player.Id, secret.Name);
            return;
        }

        if (!Opens(context, player, secret))
        {
            context.Read(player, Called(secret.Kind), secret.Shut);
            return;
        }

        if (secret.Gives is { } offered)
        {
            player.Inventory.Remove(offered);
        }

        world.Lore.Add(page);
        world.Count("secrets");
        context.Sound("found", map.Id, target.X, target.Y);
        world.Count("secrets_" + secret.Kind.ToString().ToLowerInvariant());
        fixture.Health = 0;
        world.Money += secret.Money;

        if (secret.Item is { } item)
        {
            context.Give(player, item, secret.Count);
        }

        context.Effect("glitter", map.Id, target.X + 0.5f, target.Y - 0.5f);
        context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Secret Found" });
        context.Toast(player.Id, secret.Name);
        context.Announce($"{player.Name} found {secret.Name}.");
        context.Touch(map);
    }

    /// <inheritdoc />
    public bool Opens(ISimContext context, PlayerState player, SecretInfo secret)
        => (secret.Seasons.Count == 0 || secret.Seasons.Contains(context.State.World.Season))
            && (secret.Hours.Count == 0 || secret.Hours.Any(window => window.Holds(context.State.Minutes)))
            && (secret.Moons.Count == 0 || secret.Moons.Contains(context.State.World.Moon))
            && (secret.After is null || context.State.World.Lore.Contains("secret_" + secret.After))
            && (secret.Weathers.Count == 0 || secret.Weathers.Contains(context.State.World.Weather))
            && (secret.Ward == BuffKind.None || player.Potency(secret.Ward) > 0)
            && (secret.Gives is null || player.Held == secret.Gives);

    // What a hidden thing is called until it is found, since its own name would give it away.
    private string Called(SecretKind kind)
        => kind switch
        {
            SecretKind.Cave => "Cave",
            SecretKind.Hoard => "Cairn",
            SecretKind.Riddle => "Chest",
            SecretKind.Hermit => "Door",
            SecretKind.Ring => "Stone Ring",
            SecretKind.Lookout => "Stone",
            _ => kind.ToString(),
        };
}
