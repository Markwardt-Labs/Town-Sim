namespace Markwardt.TownSim;

/// <summary>What has to do with the sky: the lift to Skyholm, the updrafts between its islets and the storm bell.</summary>
internal interface ISkyward
{
    /// <summary>Gets a farmer ready to go from the airship's mast up to Skyholm, which takes an airship and feet on the settlement's ground.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who goes.</param>
    /// <returns>True when they may go.</returns>
    bool Lift(ISimContext context, PlayerState player);

    /// <summary>Carries a farmer who has stepped into an updraft across the gap it spans, with whoever walks with them.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who rides.</param>
    /// <param name="draft">The updraft, as a way from one tile of a map to another of the same.</param>
    void Ride(ISimContext context, PlayerState player, Warp draft);

    /// <summary>Rings a storm bell, which turns tomorrow from fair to wet or back for the price of a skystone.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who rings.</param>
    void Ring(ISimContext context, PlayerState player);
}

/// <inheritdoc />
internal sealed class Skyward : ISkyward
{
    /// <inheritdoc />
    public bool Lift(ISimContext context, PlayerState player)
    {
        if (!context.State.World.Works.Contains("airship") || context.State.AreaOf(player) != "settlement" || player.Activity != PlayerActivity.Idle)
        {
            return false;
        }

        player.Mounted = false;
        context.Sound("gust", player.Map, player.X, player.Y);
        return true;
    }

    /// <inheritdoc />
    public void Ride(ISimContext context, PlayerState player, Warp draft)
    {
        context.Effect("flurry", player.Map, player.X, player.Y - 0.5f);
        player.X = draft.To.X + 0.5f;
        player.Y = draft.To.Y + 0.6f;
        context.Sound("gust", player.Map, player.X, player.Y);
        context.Effect("flurry", player.Map, player.X, player.Y - 0.5f);
        context.State.World.Count("updrafts");

        // Nobody can walk after them over open sky.
        foreach (PetState pet in context.State.Pets.Where(pet => pet.Follows == player.Id && pet.Map == player.Map))
        {
            (pet.X, pet.Y) = (player.X, player.Y);
        }

        foreach (VillagerState villager in context.State.Villagers.Values.Where(villager => villager.Following == player.Id && villager.Map == player.Map))
        {
            (villager.X, villager.Y) = (player.X, player.Y);
        }
    }

    /// <inheritdoc />
    public void Ring(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;
        // The day number is one ahead of the count from nothing, so this is tomorrow's season.
        bool winter = (Season)(world.Day / 28 % 4) == Season.Winter;
        bool wet = world.Forecast is Weather.Rain or Weather.Storm or Weather.Snow;
        string coming = world.Forecast switch { Weather.Rain => "rain", Weather.Storm => "a storm", Weather.Snow => "snow", _ => "a clear sky" };

        if (world.ForecastSung == world.Day)
        {
            context.Read(player, context.Catalog.Items["storm_bell"].Name, $"The sky has been asked once today. Tomorrow holds {coming}.");
            return;
        }

        if (player.Held != "skystone")
        {
            context.Read(player, context.Catalog.Items["storm_bell"].Name, $"Tomorrow holds {coming}. Hold a skystone to the bell to ring for {(wet ? "a clear sky" : winter ? "snow" : "rain")}.");
            return;
        }

        player.Inventory.Remove("skystone", 1);
        world.Forecast = wet ? Weather.Sunny : winter ? Weather.Snow : Weather.Rain;
        world.ForecastSung = world.Day;

        // What the new weather has no room for will not happen after all.
        if (!world.SkyTomorrow.Suits((Season)(world.Day / 28 % 4), world.Weather, world.Forecast))
        {
            world.SkyTomorrow = SkyEvent.None;
        }

        context.Sound("bell", player.Map, player.X, player.Y);
        context.Effect("sparkle", player.Map, player.X, player.Y - 1.2f);
        context.Announce($"{player.Name} rang the storm bell: tomorrow will be {(wet ? "clear" : winter ? "snowy" : "rainy")}.");
    }
}
