namespace Markwardt.TownSim;

/// <summary>The songs players have learned and what playing one does.</summary>
internal interface ISongs
{
    /// <summary>Plays a song, if the player knows it, has not played it today and there is something for it to do.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="song">The song, as asked for over the network.</param>
    void Play(ISimContext context, PlayerState player, string song);
}

/// <inheritdoc />
internal sealed class Songs(IActions actions) : ISongs
{
    private readonly float lullReach = 6;
    private readonly float heavyLull = 3;
    private readonly float earshot = 6;
    private readonly Dictionary<string, float> lengths = new() { ["homeward"] = 1.8f, ["strider"] = 1.3f, ["furrow"] = 1.6f, ["lullaby"] = 3.1f, ["herding"] = 1.7f, ["rain"] = 2.2f, ["chantey"] = 1.9f, ["polka"] = 1.4f, ["mender"] = 2.4f, ["fair"] = 2f, ["round"] = 1.8f };

    /// <inheritdoc />
    public void Play(ISimContext context, PlayerState player, string song)
    {
        if (context.Catalog.Songs.FirstOrDefault(known => known.Id == song) is not { } info || !context.State.World.Songs.Contains(info.Id)
            || player.Conversation is not null)
        {
            return;
        }

        if (player.Activity != PlayerActivity.Idle)
        {
            context.Toast(player.Id, player.Activity is PlayerActivity.Sitting or PlayerActivity.Soaking ? "Stand up first to play." : "Your hands are full just now.");
            return;
        }

        if (player.Map == "reef")
        {
            context.Toast(player.Id, "No tune carries under the sea.");
            return;
        }

        if (player.Sung.GetValueOrDefault(info.Id) == context.State.World.Day)
        {
            context.Toast(player.Id, $"You have played the {info.Name} today. It will keep until tomorrow.");
            return;
        }

        // Taken before the song, so that one that carries the player off is still heard where it was played.
        (string map, float x, float y) = (player.Map, player.X, player.Y);

        // A song with nothing to work on is kept for later.
        if (Perform(context, player, info) is { } refusal)
        {
            context.Toast(player.Id, refusal);
            return;
        }

        player.Sung[info.Id] = context.State.World.Day;
        player.Do(PlayerAct.Playing, lengths.GetValueOrDefault(info.Id, 1.5f));
        context.Toast(player.Id, $"You play the {info.Name}.");
        context.Sound("song_" + info.Id, map, x, y);

        // A tune that carries its player off is over there before it is heard here, so they are played it too.
        if (player.Map != map)
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.Sound, Player = player.Id, Text = "song_" + info.Id });
        }

        context.Effect("note", map, x, y - 1.4f);
    }

    // Does what the song does, or says why it would do nothing.
    private string? Perform(ISimContext context, PlayerState player, SongInfo song)
        => song.Kind switch
        {
            SongEffect.Homeward => Homeward(context, player),
            SongEffect.Stride => Stride(context, player),
            SongEffect.Furrow => Furrow(context, player, song.Amount),
            SongEffect.Lull => Lull(context, player, song.Amount),
            SongEffect.Herd => Herd(context, player, song.Amount),
            SongEffect.Rain => Rain(context),
            SongEffect.Clear => Clear(context),
            SongEffect.Boost => Boost(context, player, song.Buff),
            SongEffect.Mend => Mend(context, player, song.Amount),
            SongEffect.Cheer => Cheer(context, player, song.Amount),
            _ => "Nothing comes of it.",
        };

    private string? Homeward(ISimContext context, PlayerState player)
    {
        if (player.Map == "home")
        {
            return "You are home already.";
        }

        player.Mounted = false;
        actions.Travel(context, player, "home", null);
        context.Effect("note", player.Map, player.X, player.Y - 1.4f);
        return null;
    }

    private string? Stride(ISimContext context, PlayerState player)
    {
        int ends = context.State.Phase.BoostEnds;
        float now = context.State.Minutes;

        // Anything already speeding them for as long as the song would leaves it nothing to do.
        if (player.StrideUntil >= ends || (player.ActiveBuff(now) == BuffKind.Speed && player.BuffUntil >= ends) || (player.ActiveBrew(now) == BrewKind.Quicksilver && player.BrewUntil >= ends))
        {
            return "Your feet are light enough already.";
        }

        player.StrideUntil = ends;
        return null;
    }

    private string? Furrow(ISimContext context, PlayerState player, int reach)
    {
        MapState map = context.State.Maps[player.Map];
        Cell here = map.Underfoot(player.X, player.Y);
        List<Cell> dry = [.. map.Soil
            .Where(pair => pair.Value is { Crop: not null, Watered: false })
            .Select(pair => map.CellAt(pair.Key))
            .Where(cell => Math.Abs(cell.X - here.X) <= reach && Math.Abs(cell.Y - here.Y) <= reach)];

        foreach (Cell cell in dry)
        {
            map.SoilAt(cell)!.Watered = true;
            context.Touch(map, cell);
            context.Effect("splash", map.Id, cell.X + 0.5f, cell.Y + 0.5f);
        }

        return dry.Count > 0 ? null : "No thirsty crop is near enough to hear it.";
    }

    private string? Lull(ISimContext context, PlayerState player, int seconds)
    {
        List<EnemyState> near = [.. context.State.Enemies.Where(enemy => enemy.Map == player.Map
            && ((enemy.X - player.X) * (enemy.X - player.X)) + ((enemy.Y - player.Y) * (enemy.Y - player.Y)) <= lullReach * lullReach)];

        foreach (EnemyState enemy in near)
        {
            // What lies in wait is as still as it can be already, and is not to be woken into an ordinary doze.
            enemy.Dozing = enemy.Disguised ? enemy.Dozing : context.Catalog.Enemies[enemy.Kind].IsHeavy ? heavyLull : seconds;
            (enemy.PushX, enemy.PushY) = (0, 0);
            context.Effect("note", enemy.Map, enemy.X, enemy.Y - 0.8f);
        }

        return near.Count > 0 ? null : "There is nothing here to sing to sleep.";
    }

    private string? Herd(ISimContext context, PlayerState player, int fondness)
    {
        if (context.State.AreaOf(player) is not ("settlement" or "coop" or "barn"))
        {
            return "The animals are back on the farm.";
        }

        bool heard = false;

        foreach (AnimalState animal in context.State.Animals.Where(animal => !animal.Petted))
        {
            animal.Petted = true;
            animal.Affection = Math.Min(200, animal.Affection + fondness);
            context.Effect("heart", animal.Map, animal.X, animal.Y - 1);
            heard = true;
        }

        foreach (PetState pet in context.State.Pets.Where(pet => !pet.Petted && pet.Map == player.Map))
        {
            pet.Petted = true;
            pet.Affection = Math.Min(200, pet.Affection + fondness);
            context.Effect("heart", player.Map, pet.X, pet.Y - 1);
            heard = true;
        }

        return heard ? null : "Every animal here has had its fuss for today.";
    }

    private string? Rain(ISimContext context)
    {
        WorldFacts world = context.State.World;
        // The day number is one ahead of the count from nothing, so this is tomorrow's season.
        Season tomorrow = (Season)(world.Day / 28 % 4);

        if (tomorrow == Season.Winter)
        {
            return "Winter will not be talked into rain.";
        }

        if (world.Forecast is Weather.Rain or Weather.Storm)
        {
            return "Rain is on its way already.";
        }

        // A bell has had the day's answer, and a song does not overrule it.
        if (world.ForecastSung == world.Day)
        {
            return "The sky has been asked once today.";
        }

        world.Forecast = Weather.Rain;
        world.ForecastSung = world.Day;

        if (!world.SkyTomorrow.Suits(tomorrow, world.Weather, world.Forecast))
        {
            world.SkyTomorrow = SkyEvent.None;
        }

        context.Announce("A song goes up, and the clouds gather for tomorrow.");
        return null;
    }
    private string? Clear(ISimContext context)
    {
        WorldFacts world = context.State.World;

        if (world.Forecast == Weather.Sunny)
        {
            return "The sky is clear already.";
        }

        // A bell or another song has had the day's answer, and a song does not overrule it.
        if (world.ForecastSung == world.Day)
        {
            return "The sky has been asked once today.";
        }

        world.Forecast = Weather.Sunny;
        world.ForecastSung = world.Day;

        if (!world.SkyTomorrow.Suits((Season)(world.Day / 28 % 4), world.Weather, world.Forecast))
        {
            world.SkyTomorrow = SkyEvent.None;
        }

        context.Announce("A song goes up, and the clouds drift off for tomorrow.");
        return null;
    }

    private string? Boost(ISimContext context, PlayerState player, BuffKind buff)
    {
        int ends = context.State.Phase.BoostEnds;
        BuffKind active = player.ActiveBuff(context.State.Minutes);

        // One meal's boost at a time: a song neither replaces another kind nor adds to one that already lasts as long.
        if (active != BuffKind.None && (active != buff || player.BuffUntil >= ends))
        {
            return "A boost is working in you already.";
        }

        player.Buff = buff;
        player.BuffUntil = ends;
        return null;
    }

    private string? Mend(ISimContext context, PlayerState player, int health)
    {
        List<PlayerState> hurt = [.. context.State.Players.Values.Where(other => other.Map == player.Map && other.Activity != PlayerActivity.Downed && other.Health < other.MaxHealth
            && ((other.X - player.X) * (other.X - player.X)) + ((other.Y - player.Y) * (other.Y - player.Y)) <= earshot * earshot)];

        foreach (PlayerState other in hurt)
        {
            other.Health = Math.Min(other.MaxHealth, other.Health + health);
            context.Effect("mend", other.Map, other.X, other.Y - 1.6f, health);
        }

        return hurt.Count > 0 ? null : "Nobody here is hurt.";
    }

    private string? Cheer(ISimContext context, PlayerState player, int regard)
    {
        List<VillagerState> near = [.. context.State.Villagers.Values.Where(villager => villager.Arrived && villager.Map == player.Map
            && ((villager.X - player.X) * (villager.X - player.X)) + ((villager.Y - player.Y) * (villager.Y - player.Y)) <= earshot * earshot)];

        foreach (VillagerState villager in near)
        {
            Relationship bond = player.Relationship(villager.Id);
            bond.Points = Math.Clamp(bond.Points + regard, 0, 2500);
            context.Effect("heart", villager.Map, villager.X, villager.Y - 1.4f);
        }

        return near.Count > 0 ? null : "There is nobody near enough to hear it.";
    }
}
