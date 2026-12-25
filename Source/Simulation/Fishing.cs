namespace Markwardt.TownSim;

/// <summary>Casting, bites and landing; the reeling itself is played on the angler's own screen.</summary>
internal interface IFishing
{
    /// <summary>Casts at water ahead of the player.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="water">The tile aimed at.</param>
    /// <returns>False when there is no water there.</returns>
    bool Cast(ISimContext context, PlayerState player, Cell water);

    /// <summary>Advances a line in the water.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    /// <param name="seconds">The time passed.</param>
    void Update(ISimContext context, PlayerState player, float seconds);

    /// <summary>Ends the reeling on the angler's word, as far as it could be true.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    /// <param name="landed">Whether the angler says the fish was landed.</param>
    /// <param name="lifted">Whether the angler says a chest was won as well.</param>
    void Report(ISimContext context, PlayerState player, bool landed, bool lifted);

    /// <summary>Ends the reeling.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The angler.</param>
    /// <param name="landed">Whether the fish was landed.</param>
    /// <param name="lifted">Whether a chest that came up with the bite was won as well.</param>
    void Finish(ISimContext context, PlayerState player, bool landed, bool lifted = false);
}

/// <inheritdoc />
internal sealed class Fishing(ISkills skills, IFestivals festivals, IPages pages, IBottles bottles, ILibrary library, IShoals shoals) : IFishing
{
    private readonly float reelSeconds = 120;

    // The reel is played on the angler's screen, where no catch takes under three seconds; lag only makes a result later.
    private readonly float quickestCatch = 1.5f;
    private readonly float quickestChest = 2.5f;

    /// <inheritdoc />
    public bool Cast(ISimContext context, PlayerState player, Cell water)
    {
        MapState map = context.State.Maps[player.Map];

        if (map.GroundAt(water) != Ground.Water)
        {
            return false;
        }

        player.Bobber = water;
        player.Activity = PlayerActivity.Casting;
        player.Hooked = null;
        player.Moving = false;
        player.ActivitySeconds = 1.5f + (context.Random.NextSingle() * 4);

        if (player.BaitLeft > 0 || player.Inventory.CountOf("bait") > 0 || Baits(context).Any(bait => player.Inventory.CountOf(bait) > 0))
        {
            player.ActivitySeconds /= 2;
        }

        // Out over deep water the fish are less wary.
        if (player.Afloat)
        {
            player.ActivitySeconds *= 0.65f;
        }

        if (player.Perks.Contains("patient"))
        {
            player.ActivitySeconds /= 2;
        }

        if (player.Perks.Contains("firstlight") && context.State.Minutes < 480)
        {
            player.ActivitySeconds /= 2;
        }

        if (context.Bonus(player, GearEffect.BiteSpeed) is > 0 and int hastened)
        {
            player.ActivitySeconds *= (100 - Math.Min(70, hastened)) / 100f;
        }

        if (context.Catalog.Lore(context.State.World, BookEffect.Bite) is > 0 and int sooner)
        {
            player.ActivitySeconds *= (100 - sooner) / 100f;
        }

        if (player.Tackle == "spinner")
        {
            player.ActivitySeconds *= 0.7f;
        }

        if (player.Enchanted("lure"))
        {
            player.ActivitySeconds *= 0.7f;
        }

        if (context.Accompanied(player, CompanionKnack.Angler))
        {
            player.ActivitySeconds *= 0.6f;
        }

        if (context.State.Overhead == SkyEvent.Fog)
        {
            player.ActivitySeconds *= 0.6f;
        }

        if (context.State.Phase == DayPhase.Evening && context.State.World.Moon == MoonPhase.Full)
        {
            player.ActivitySeconds *= 0.8f;
        }

        if (player.ActiveBrew(context.State.Minutes) == BrewKind.Lure)
        {
            player.ActivitySeconds /= 2;
        }

        if (context.State.World.Guided)
        {
            player.ActivitySeconds *= 0.8f;
        }

        // Where the water bubbles the fish are waiting.
        if (shoals.Stirring(context, map.Id, water))
        {
            player.ActivitySeconds *= 0.35f;
            context.Toast(player.Id, "The water is alive here.");
        }

        context.Sound("splash", map.Id, water.X, water.Y);
        return true;
    }

    /// <inheritdoc />
    public void Update(ISimContext context, PlayerState player, float seconds)
    {
        player.ActivitySeconds -= seconds;

        if (player.ActivitySeconds > 0)
        {
            return;
        }

        if (player.Activity == PlayerActivity.Reeling)
        {
            Finish(context, player, false);
            return;
        }

        // The bait goes with the bite, so a cast reeled back in costs nothing.
        if (player.BaitLeft > 0)
        {
            player.BaitLeft--;
        }
        else if (player.Inventory.CountOf("bait") > 0)
        {
            player.Inventory.Remove("bait");
            player.BaitLeft = context.Catalog.RodOf(player.Held).Capacity - 1;
        }

        if (context.Chance(player, GearEffect.BaitSave))
        {
            player.BaitLeft++;
        }

        FishInfo fish = Choose(context, player, context.State.AreaOf(player));

        if (fish.Bait is { } taken)
        {
            context.State.World.Count("baits_used");

            if (!(player.Perks.Contains("legendlure") && context.Random.Next(2) == 0))
            {
                player.Inventory.Remove(taken);
            }
        }

        player.Hooked = fish.Id;
        player.Activity = PlayerActivity.Reeling;
        player.ActivitySeconds = reelSeconds;

        // A better rod, and Finn's advice, make the fight easier.
        int ease = context.Catalog.RodOf(player.Held).Ease;
        int calm = player.Hunger == Hunger.Starving ? -6 : player.Potency(BuffKind.Angler) is > 0 and int steady ? 15 + (15 * (steady - 1) / 4) : 0;
        int tides = context.State.World.Boons.Contains("tides") ? 10 : 0;
        int steadied = player.Tackle == "cork_bobber" ? 12 : 0;
        int bright = context.State.Overhead == SkyEvent.Rainbow ? 8 : 0;
        int guided = context.State.World.Guided ? 6 : 0;
        int turtle = context.State.Pets.Any(pet => pet.Kind == "turtle" && pet.Follows == player.Id && pet.Affection >= 60) ? 10 : 0;
        int difficulty = Math.Max(5, fish.Difficulty - turtle - ease - (context.State.Villagers["finn"].Arrived ? 8 : 0) - (player.Level(SkillKind.Fishing) * 3) - calm - tides - steadied - bright - guided - (player.Perks.Contains("oldsalt") ? 8 : 0) - context.Bonus(player, GearEffect.CatchEase));
        // Now and then the line snags something that sank long ago, to be won while reeling.
        int odds = ((player.Tackle == "treasure_hook" ? 30 : 10) + context.Catalog.Lore(context.State.World, BookEffect.Chests) + player.Luck()) * (player.Perks.Contains("salvager") ? 2 : 1) * (shoals.Stirring(context, player.Map, player.Bobber) ? 2 : 1);
        player.Snagged = fish.Id != "old_boot" && context.Random.Next(100) < odds;
        context.Sound("bite", player.Map, player.X, player.Y);
        context.Events.Add(new SimEvent { Kind = SimEventKind.FishBite, Player = player.Id, Text = fish.Id, Value = difficulty, Chest = player.Snagged });
    }

    /// <inheritdoc />
    public void Report(ISimContext context, PlayerState player, bool landed, bool lifted)
    {
        float fought = reelSeconds - player.ActivitySeconds;
        Finish(context, player, landed && fought >= quickestCatch, lifted && fought >= quickestChest);
    }

    /// <inheritdoc />
    public void Finish(ISimContext context, PlayerState player, bool landed, bool lifted = false)
    {
        if (player.Activity != PlayerActivity.Reeling || player.Hooked is not { } fish)
        {
            return;
        }

        bool chest = lifted && player.Snagged && fish != "old_boot";
        player.Activity = PlayerActivity.Idle;
        player.Hooked = null;
        player.Snagged = false;

        if (!landed)
        {
            context.Toast(player.Id, "It got away.");
            context.Sound("splash", player.Map, player.Bobber.X, player.Bobber.Y);
            context.Effect("splash", player.Map, player.Bobber.X + 0.5f, player.Bobber.Y + 0.5f);
            return;
        }

        bool legend = context.Catalog.Fish.First(known => known.Id == fish).Legendary;
        bool pair = fish != "old_boot" && !legend
            && ((player.Perks.Contains("trawler") && context.Random.Next(4) == 0) || (player.Enchanted("twin") && context.Random.Next(8) == 0) || (player.Perks.Contains("fullcreel") && context.Random.Next(8) == 0) || context.Chance(player, GearEffect.TwinCatch));
        // The water gives up more than boots; a junk bite can be any of the rubbish down there.
        string caught = fish == "old_boot" ? context.Catalog.Junk[context.Random.Next(context.Catalog.Junk.Count)] : fish;
        context.Give(player, caught, pair ? 2 : 1);
        shoals.Take(context, player.Map, player.Bobber);
        player.Do(PlayerAct.Catching, 0.9f);
        int length = fish == "old_boot" ? 0 : Measure(context, fish);
        context.Toast(player.Id, length == 0 ? $"You caught: {context.Catalog.Items[caught].Name}!" : $"You caught: {context.Catalog.Items[caught].Name}, {length} cm!");
        context.Sound("catch", player.Map, player.X, player.Y);

        if (fish != "old_boot")
        {
            context.State.World.Count("fish", pair ? 2 : 1);
            context.Deed(player, "net");
            context.State.World.Count("caught_" + fish, pair ? 2 : 1);

            if (HourWindow.At(context.State.Minutes) is HourWindow.Dawn)
            {
                context.State.World.Count("dawn_catch", pair ? 2 : 1);
            }
            else if (HourWindow.At(context.State.Minutes) is HourWindow.Night)
            {
                context.State.World.Count("night_catch", pair ? 2 : 1);
            }

            if (context.State.AreaOf(player) == "headland")
            {
                context.State.World.Count("headland_fish", pair ? 2 : 1);
            }

            if (context.State.AreaOf(player) == "hollow")
            {
                context.State.World.Count("hollow_fish", pair ? 2 : 1);
            }

            if (context.State.World.Fish.Add(fish))
            {
                context.State.World.Count("fish_kinds");
            }

            Record(context, player, fish, length);

            if (context.State.World.Fought.Add(context.Catalog.Fish.First(known => known.Id == fish).Behavior.ToString()))
            {
                context.State.World.Count("fights_met");
            }

            skills.Practice(context, player, SkillKind.Fishing, (context.Catalog.Fish.First(known => known.Id == fish).Difficulty / 3) + 3);
            festivals.Caught(context, player, fish, pair ? 2 : 1);
            bottles.Find(context, player);
            library.Seek(context, player, "angler");
            library.Seek(context, player, "line_and_lure");
        }

        if (chest)
        {
            library.Seek(context, player, "wrecks");
            Salvage(context, player);
        }

        if (legend)
        {
            context.Announce($"{player.Name} landed the legendary {context.Catalog.Items[fish].Name}!");

            if (context.Catalog.Chronicle.FirstOrDefault(page => page.Id == "legend_" + fish) is { } story && context.State.World.Lore.Add(story.Id))
            {
                context.State.World.Count("legends");
                context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Legend Learned" });
                context.Toast(player.Id, story.Title);
            }
        }
    }

    // Most come out near the usual length for their kind, and now and then one far longer or shorter.
    private int Measure(ISimContext context, string fish)
    {
        float share = 0.7f + (0.3f * (context.Random.NextSingle() + context.Random.NextSingle()));
        return Math.Max(1, (int)MathF.Round(context.Catalog.Fish.First(known => known.Id == fish).Length * share));
    }

    // The first of a kind sets the mark quietly; beating one is news.
    private void Record(ISimContext context, PlayerState player, string fish, int length)
    {
        Dictionary<string, FishRecord> records = context.State.World.Records;
        bool set = records.TryGetValue(fish, out FishRecord? best);

        if (set && length <= best!.Length)
        {
            return;
        }

        records[fish] = new FishRecord { Length = length, Angler = player.Name };

        if (set)
        {
            context.Toast(null, $"{player.Name} set a new valley record: {context.Catalog.Items[fish].Name.InSentence}, {length} cm!");
        }
    }

    private void Salvage(ISimContext context, PlayerState player)
    {
        (string Item, int Count)[] hoard = [("bait", 10), ("geode", 1), ("gold_ore", 4), ("ancient_coin", 1), ("silver_ring", 1), ("amethyst", 1), ("bomb", 3), ("ruby", 1), ("diamond", 1), ("treasure_map", 1)];
        bool hatless = player.Hat != "pirate_hat" && player.Inventory.CountOf("pirate_hat") == 0;
        (string item, int count) = hatless && context.Random.Next(8) == 0 ? ("pirate_hat", 1) : hoard[context.Random.Next(hoard.Length)];
        context.Give(player, item, count);
        context.State.World.Count("treasures");
        context.Toast(player.Id, $"A sunken chest came up too: {context.Catalog.Items[item].Name}{(count > 1 ? $" x{count}" : "")}!");
        pages.Find(context, player, 50);
    }

    private IEnumerable<string> Baits(ISimContext context)
        => context.Catalog.Fish.Select(fish => fish.Bait).OfType<string>().Distinct();

    private bool Bites(ISimContext context, PlayerState player, FishInfo fish)
        => fish.Seasons.Contains(context.State.World.Season)
            && (fish.Hours.Count == 0 || fish.Hours.Any(window => window.Holds(context.State.Minutes)))
            && (fish.Weathers.Count == 0 || fish.Weathers.Contains(context.State.World.Weather))
            && (fish.Bait is null || player.Inventory.CountOf(fish.Bait) > 0)
            && (fish.After is null || context.State.World.Fish.Contains(fish.After));

    private FishInfo Choose(ISimContext context, PlayerState player, string map)
    {
        // Every floor of a dungeon shares its waters.
        string water = map.IsMine ? "mine" : map.IsVault ? "vault" : map;
        List<FishInfo> biting = [.. context.Catalog.Fish.Where(fish => fish.Waters.Contains(water) && Bites(context, player, fish))];
        int roll = context.Random.Next(biting.Sum(fish => fish.Bait is null ? fish.Weight : fish.Weight * 2));

        foreach (FishInfo fish in biting)
        {
            roll -= fish.Bait is null ? fish.Weight : fish.Weight * 2;

            if (roll < 0)
            {
                return fish;
            }
        }

        return context.Catalog.Fish.First(fish => fish.Id == "old_boot");
    }
}
