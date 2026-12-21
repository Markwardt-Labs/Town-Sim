namespace Markwardt.TownSim;

/// <summary>Experimental brewing: what goes into a cauldron, what comes out of it and what drinking that does.</summary>
internal interface IAlchemy
{
    /// <summary>Gets why a thing may not go into a cauldron.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="item">The item.</param>
    /// <returns>The reason, or null when it may go in.</returns>
    string? Refusal(ICatalog catalog, string item);

    /// <summary>Gets what a mix makes.</summary>
    /// <param name="catalog">The content.</param>
    /// <param name="ingredients">What goes in, in any order.</param>
    /// <returns>The brew, or null when it only makes murk.</returns>
    BrewInfo? Match(ICatalog catalog, IReadOnlyCollection<string> ingredients);

    /// <summary>Gets the name a mix is remembered under, whatever order it went in.</summary>
    /// <param name="ingredients">What goes in.</param>
    /// <returns>The name.</returns>
    string Mix(IEnumerable<string> ingredients);

    /// <summary>Puts a mix from a player's pack into a cauldron.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="cell">The cauldron's tile.</param>
    /// <param name="ingredients">The items, with commas between, as asked for over the network.</param>
    void Brew(ISimContext context, PlayerState player, Cell cell, string ingredients);

    /// <summary>Bottles what a cauldron has made, or opens an empty one to be filled.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The cauldron's tile.</param>
    /// <param name="cauldron">The cauldron.</param>
    void Tend(ISimContext context, PlayerState player, MapState map, Cell cell, MapObject cauldron);

    /// <summary>Starts the effect of a brew that has been drunk; anything else has none.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The drinker.</param>
    /// <param name="item">What was drunk.</param>
    void Drink(ISimContext context, PlayerState player, string item);

    /// <summary>Boils the cauldrons along and gives drinkers what trickles back to them.</summary>
    /// <param name="context">The game.</param>
    void Update(ISimContext context);
}

/// <inheritdoc />
internal sealed class Alchemy : IAlchemy
{
    private readonly string murk = "murky_draught";

    private readonly string[] gems = ["amethyst", "topaz", "emerald", "ruby"];

    // What monsters leave behind, which is as good in a pot as anything that grows.
    private readonly string[] remains = ["slime_gel", "bat_wing", "bone", "wisp_dust", "boar_hide", "toad_skin", "chitin", "serpent_scale", "tiki_charm", "wolf_pelt", "yeti_fur", "shark_tooth", "petrel_feather", "barnacle", "glow_jelly", "salamander_hide", "sulfur", "ember_shard", "scarab_shell", "linen_wrap", "spirit_ash", "dew_jelly", "ember_jelly", "magma_jelly", "amber_jelly", "violet_jelly", "pearl_jelly", "prism_jelly"];

    private readonly int precious = 250;

    // Parts of the day a mix boils for.
    private readonly int boil = 1;

    private readonly int sip = 15;

    private readonly int spans = 3;

    /// <inheritdoc />
    public string? Refusal(ICatalog catalog, string item)
    {
        if (!catalog.Items.TryGetValue(item, out ItemInfo? info))
        {
            return "There is no such thing.";
        }

        if (gems.Contains(item))
        {
            return null;
        }

        if (info.Kind is not (ItemKind.Forage or ItemKind.Produce) && !remains.Contains(item))
        {
            return info.Kind == ItemKind.Gem ? $"{info.Name} is too precious for the pot." : "Only wild finds, crops, fruit, monster remains and lesser gems go in the pot.";
        }

        return info.Price > precious ? $"{info.Name} is too precious for the pot." : null;
    }

    /// <inheritdoc />
    public BrewInfo? Match(ICatalog catalog, IReadOnlyCollection<string> ingredients)
        => catalog.Brews.FirstOrDefault(brew => brew.Ingredients.Count == ingredients.Count && brew.Ingredients.All(ingredients.Contains));

    /// <inheritdoc />
    public string Mix(IEnumerable<string> ingredients)
        => string.Join('+', ingredients.Order(StringComparer.Ordinal));

    /// <inheritdoc />
    public void Brew(ISimContext context, PlayerState player, Cell cell, string ingredients)
    {
        MapState map = context.State.Maps[player.Map];

        if (player.Activity != PlayerActivity.Idle || player.Conversation is not null
            || MathF.Abs(cell.X + 0.5f - player.X) > 3 || MathF.Abs(cell.Y + 0.5f - player.Y) > 3
            || map.ObjectAt(cell) is not { Kind: ObjectKind.Placed, Item: "cauldron" } cauldron)
        {
            return;
        }

        if (cauldron.Making is not null)
        {
            context.Toast(player.Id, "Something is in the cauldron already.");
            return;
        }

        string[] parts = ingredients.Split(',', 4);

        if (parts.Length is < 2 or > 3 || parts.Distinct().Count() != parts.Length)
        {
            context.Toast(player.Id, "A brew takes two or three different things.");
            return;
        }

        if (parts.Select(part => Refusal(context.Catalog, part)).FirstOrDefault(reason => reason is not null) is { } refusal)
        {
            context.Toast(player.Id, refusal);
            return;
        }

        if (parts.Any(part => player.Inventory.CountOf(part) == 0))
        {
            context.Toast(player.Id, "You no longer carry all of that.");
            return;
        }

        // Gems come back out of a mix that fails, so something has to be at stake besides them.
        if (parts.All(gems.Contains))
        {
            context.Toast(player.Id, "Stones will not brew on their own. Add something that grew or something that bit you.");
            return;
        }

        BrewInfo? brew = Match(context.Catalog, parts);

        foreach (string part in parts.Where(part => brew is not null || !gems.Contains(part)))
        {
            player.Inventory.Remove(part);
        }

        if (brew is null)
        {
            context.State.World.Murk.Add(Mix(parts));
        }

        cauldron.Making = brew?.Id ?? murk;
        cauldron.Yield = 1;
        cauldron.Age = boil;
        context.Touch(map, cell);
        context.Sound("splash", map.Id, cell.X, cell.Y);
        context.Effect("steam", map.Id, cell.X + 0.5f, cell.Y);
        context.Toast(player.Id, brew is null && parts.Any(gems.Contains)
            ? "The pot turns a doubtful brown. You fish your gems back out unharmed."
            : "The cauldron begins to bubble.");
    }

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player, MapState map, Cell cell, MapObject cauldron)
    {
        if (cauldron.Making is not { } made)
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.OpenCauldron, Player = player.Id, Map = map.Id, X = cell.X, Y = cell.Y });
            return;
        }

        if (cauldron.Age > 0)
        {
            context.Toast(player.Id, "The cauldron is still bubbling. It will be ready once the day moves on.");
            return;
        }

        ItemInfo item = context.Catalog.Items[made];

        if (!player.Inventory.HasRoom(item))
        {
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        context.Give(player, made, cauldron.Yield);
        cauldron.Making = null;
        context.Touch(map, cell);
        context.Sound("pick", map.Id, cell.X, cell.Y);

        if (made == murk)
        {
            context.Toast(player.Id, "You bottle a murky draught. Well, now you know.");
            return;
        }

        context.State.World.Count("brewed");

        if (context.State.World.Brews.Add(made))
        {
            context.State.World.Count("brews_found");
            context.Announce($"{player.Name} has discovered a new brew: {item.Name}!");
        }
    }

    /// <inheritdoc />
    public void Drink(ISimContext context, PlayerState player, string item)
    {
        if (context.Catalog.Brews.FirstOrDefault(brew => brew.Id == item) is not { } drunk)
        {
            return;
        }

        float now = context.State.Minutes;
        BrewKind before = player.ActiveBrew(now);
        DayPhase phase = context.State.Phase;

        // Only one brew holds at a time, so the drinker is told what they have washed away.
        if (before != BrewKind.None && before != drunk.Effect && context.Catalog.Brews.FirstOrDefault(brew => brew.Effect == before) is { } washed)
        {
            context.Toast(player.Id, $"The {context.Catalog.Items[washed.Id].Name.ToLowerInvariant()} wears off as the new one takes hold.");
        }

        player.Brew = drunk.Effect;
        player.BrewUntil = context.Accompanied(player, CompanionKnack.Distill) || player.Role == "brewer" ? 1560 : phase.BoostEnds;
        player.BrewSip = (int)now;

        // Nothing but sleep follows the evening, so the cordial's dose is given then and there.
        if (drunk.Effect == BrewKind.Wellspring && phase == DayPhase.Evening)
        {
            player.Health = Math.Min(player.MaxHealth, player.Health + sip);
        }

        context.Toast(player.Id, drunk.Description);
    }

    /// <inheritdoc />
    public void Update(ISimContext context)
    {
        WorldFacts world = context.State.World;
        int span = (world.Day * spans) + (int)context.State.Phase;

        if (span != world.BrewSpan)
        {
            // Whatever was left on the fire overnight is done by morning.
            bool overnight = span / spans != world.BrewSpan / spans;
            world.BrewSpan = span;
            Boil(context, overnight);
        }

        foreach (PlayerState player in context.Active.Where(player => player.Brew == BrewKind.Wellspring))
        {
            int part = context.State.Phase.Begins;

            if (player.BrewSip < part && context.State.Minutes < player.BrewUntil)
            {
                player.BrewSip = part;
                player.Health = Math.Min(player.MaxHealth, player.Health + sip);
            }
        }
    }

    private void Boil(ISimContext context, bool overnight)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject cauldron) in map.Objects.Where(pair => pair.Value is { Kind: ObjectKind.Placed, Item: "cauldron", Making: not null, Age: > 0 }))
            {
                Cell cell = map.CellAt(index);
                cauldron.Age = overnight ? 0 : cauldron.Age - 1;
                context.Touch(map, cell);
                context.Effect("steam", map.Id, cell.X + 0.5f, cell.Y);
            }
        }
    }
}
