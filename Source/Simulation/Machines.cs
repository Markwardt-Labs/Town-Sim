namespace Markwardt.TownSim;

/// <summary>The machines that turn what the farm grows into finer goods over some days.</summary>
internal interface IMachines
{
    /// <summary>Gets whether a placed thing is a machine.</summary>
    /// <param name="context">The game.</param>
    /// <param name="item">The placed item.</param>
    /// <returns>True when it makes something.</returns>
    bool IsMachine(ISimContext context, string item);

    /// <summary>Gets whether a machine holds something it would lose by being taken up.</summary>
    /// <param name="context">The game.</param>
    /// <param name="machine">The placed machine.</param>
    /// <returns>True when something put in is still inside.</returns>
    bool IsBusy(ISimContext context, MapObject machine);

    /// <summary>Takes what a machine made, or puts the held item in it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map.</param>
    /// <param name="target">The machine's tile.</param>
    /// <param name="machine">The machine.</param>
    void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject machine);

    /// <summary>Lets a day pass for every machine.</summary>
    /// <param name="context">The game.</param>
    /// <param name="ended">The weather of the day just over, which is what a drying rack goes by.</param>
    void NewDay(ISimContext context, Weather ended = Weather.Sunny);

    /// <summary>Empties the tappers left with no tree when one beside them is felled.</summary>
    /// <param name="context">The game.</param>
    /// <param name="map">The map.</param>
    /// <param name="tree">Where the tree stood.</param>
    void Felled(ISimContext context, MapState map, Cell tree);
}

/// <inheritdoc />
internal sealed class Machines(ILibrary library) : IMachines
{
    /// <inheritdoc />
    public bool IsMachine(ISimContext context, string item)
        => context.Catalog.Machines.Any(recipe => recipe.Machine == item);

    /// <inheritdoc />
    public bool IsBusy(ISimContext context, MapObject machine)
        => machine.Making is not null && !Keeps(machine.Item) && context.Catalog.Machines.Any(recipe => recipe.Machine == machine.Item && recipe.Input is not null);

    /// <inheritdoc />
    public void Tend(ISimContext context, PlayerState player, MapState map, Cell target, MapObject machine)
    {
        string name = context.Catalog.Items[machine.Item].Name.ToLowerInvariant();
        Unhitch(map, target, machine);

        if (machine.Making is { } making)
        {
            if (machine.Age > 0)
            {
                if (Line(context, player, map, target, machine))
                {
                    return;
                }

                string next = machine.Item == "gem_nursery" ? $" for the next {context.Catalog.Items[making].Name.ToLowerInvariant()}" : "";
                string fair = machine.Item == "drying_rack" ? "dry " : machine.Item == "windcatcher" ? "windy " : "";
                context.Toast(player.Id, $"The {name} needs {machine.Age} more {fair}{(machine.Age == 1 ? "day" : "days")}{next}.");
                return;
            }

            if (!player.Inventory.HasRoom(context.Catalog.Items[making]))
            {
                context.Toast(player.Id, "Your pack is full.");
                return;
            }

            // The tinker's manual and a cellarman each coax out one more now and then, though never of what a pond or nursery keeps.
            int yielded = machine.Yield + (!Keeps(machine.Item) && context.Fortune(BookEffect.Yield) ? 1 : 0)
                + (!Keeps(machine.Item) && player.Perks.Contains("cellarman") && context.Random.Next(8) == 0 ? 1 : 0)
                + (!Keeps(machine.Item) && context.Chance(player, GearEffect.ArtisanLuck) ? 1 : 0);
            context.Give(player, making, yielded);
            context.State.World.Count("artisan", yielded);

            if (context.Catalog.Pots.Contains(machine.Item))
            {
                context.State.World.Count("pot_hauls", yielded);
            }
            else if (machine.Item == "smokehouse")
            {
                context.State.World.Count("smoked_goods", yielded);
            }

            if (making is "cloth" or "angora_cloth" or "alpaca_cloth" or "linen_bolt")
            {
                context.State.World.Count("woven", yielded);
            }

            if (making == "honey" || making.EndsWith("_honey", StringComparison.Ordinal))
            {
                context.State.World.Count("honeyed", yielded);
            }

            if (making is "clay_pot" or "tea_set" or "terracotta_tile")
            {
                context.State.World.Count("fired", yielded);
            }

            // The first of each colour goes into the settlement's dye book, which unlocks it for every outfit.
            if (context.Catalog.Dyes.FirstOrDefault(known => known.Item == making) is { } dye && context.State.World.Dyes.Add(dye.Id))
            {
                context.State.World.Count("dyes_found");
                context.Announce($"{player.Name} has made a new color: {dye.Name}!");
            }

            library.Seek(context, player, "manual");
            library.Seek(context, player, machine.Item is "spice_rack" or "smokehouse" or "smoke_shed" ? "spice_notes" : "larder_notes");
            context.Sound("pick", map.Id, target.X, target.Y);

            // A fish stays in its pond and goes on spawning, as a gem stays in its nursery and goes on growing.
            if (Keeps(machine.Item))
            {
                Load(context, machine, context.Catalog.Machines.First(known => known.Machine == machine.Item && known.Output == making));
            }
            else
            {
                machine.Making = null;

                if (machine.Queue is { Count: > 0 } lined && context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input == lined[0]) is { } following)
                {
                    lined.RemoveAt(0);
                    Load(context, machine, Pick(context, following));
                }
                else
                {
                    Restart(context, map, target, machine, false);
                }
            }

            context.Touch(map, target);
            return;
        }

        MachineRecipe? recipe = context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input is not null && known.Input == player.Held);

        if (recipe is null)
        {
            Restart(context, map, target, machine, false);
            context.Touch(map, target);
            List<string> takes = [.. context.Catalog.Machines.Where(known => known.Machine == machine.Item && known.Input is not null).Select(known => context.Catalog.Items[known.Input!].Name.ToLowerInvariant()).Distinct()];
            string idle = (machine.Item, machine.Making) switch
            {
                ("tapper", _) => "The tapper needs a tree beside it.",
                ("lightning_rod", _) => "The rod is waiting for a storm.",
                ("worm_bin", _) => "The worms get to digging.",
                ("windcatcher", null) => "Its sails need the open sky.",
                ("windcatcher", _) => "The sails wait on a windy day.",
                ("bird_house", null) when map.IsIndoors => "No bird will find it indoors.",
                ("bird_house", null) => "The birds have gone south.",
                ("bird_house", _) => "A bird looks the house over.",
                ("mushroom_log", null) => "Nothing grows on the log in this cold.",
                ("mushroom_log", _) => "Something stirs under the bark.",
                (_, null) => "The bees are resting.",
                _ => "The bees get to work.",
            };
            string wanted = takes.Count switch
            {
                > 3 => Many(machine.Item),
                3 => $"{takes[0]}, {takes[1]} or {takes[2]}",
                _ => string.Join(" or ", takes),
            };
            // A cross-bred flower is a crop all the same, so being asked to hold one would only puzzle.
            if (machine.Item == "seed_maker" && player.Held is { } held && context.Catalog.Crops.TryGetValue(held, out CropInfo? crop) && crop.IsHybrid)
            {
                context.Toast(player.Id, $"{crop.Name.OpeningWithArticle} gives no seed.");
                Explain(context, player, machine, $"{crop.Name.OpeningWithArticle} gives no seed.");
                return;
            }

            context.Toast(player.Id, takes.Count == 0 ? (machine.Item == "tapper" && machine.Making is not null ? "The sap begins to drip." : idle) : $"Hold {wanted} to put in the {name}.");

            // One that has started on its own shows as much; anything else would leave nothing to see.
            if (machine.Making is null)
            {
                Explain(context, player, machine, takes.Count == 0 ? idle : machine.Item == "drying_rack" && map.IsIndoors ? "Nothing dries indoors." : $"Takes {wanted}.");
            }

            return;
        }

        // Turned away before anything goes in, since a full rack cannot be taken up and stood somewhere better.
        if (machine.Item == "drying_rack" && map.IsIndoors)
        {
            context.Toast(player.Id, "Nothing dries indoors. Stand the rack in the open.");
            Explain(context, player, machine, "Nothing dries indoors.");
            return;
        }

        if (!player.Inventory.Remove(recipe.Input!, recipe.InputCount))
        {
            string input = context.Catalog.Items[recipe.Input!].Name.ToLowerInvariant();
            context.Toast(player.Id, $"Not enough {input} for the {name}: it takes {recipe.InputCount} at a time.");
            Explain(context, player, machine, $"Takes {recipe.InputCount} {input} at a time.");
            return;
        }

        Load(context, machine, Pick(context, recipe));
        context.Touch(map, target);
        context.Sound("craft", map.Id, target.X, target.Y);

        // The first of each flower to go under the boards is noted as it goes in, since every one comes out a pressed flower.
        if (machine.Item == "flower_press" && context.State.World.Pressed.Add(recipe.Input!))
        {
            context.State.World.Count("pressed_kinds");
            context.Toast(player.Id, $"{context.Catalog.Items[recipe.Input!].Name} goes into the flower book.");
        }
    }

    // Short messages are not drawn over the world, so what a machine wants is put on a page.
    private void Explain(ISimContext context, PlayerState player, MapObject machine, string fact)
        => context.Show(player, new SimEvent { Kind = SimEventKind.OpenReading, Player = player.Id, Map = player.Map, Text = $"{context.Catalog.Items[machine.Item].Name}\n{fact}" });

    // Up to two more batches wait behind the one at work, each put in whole and taken up as the one before is collected.
    private bool Line(ISimContext context, PlayerState player, MapState map, Cell target, MapObject machine)
    {
        if (Keeps(machine.Item) || context.Catalog.Pots.Contains(machine.Item) || (machine.Item == "drying_rack" && map.IsIndoors) || context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input is not null && known.Input == player.Held) is not { } next)
        {
            return false;
        }

        machine.Queue ??= [];

        if (machine.Queue.Count >= 2)
        {
            context.Toast(player.Id, "Three batches are lined up.");
            return true;
        }

        if (!player.Inventory.Remove(next.Input!, next.InputCount))
        {
            context.Toast(player.Id, $"Not enough {context.Catalog.Items[next.Input!].Name.ToLowerInvariant()}: it takes {next.InputCount} at a time.");
            return true;
        }

        machine.Queue.Add(next.Input!);
        context.State.World.Count("queued");
        context.Touch(map, target);
        context.Sound("craft", map.Id, target.X, target.Y);
        context.Toast(player.Id, $"{machine.Queue.Count + 1} batches in the {context.Catalog.Items[machine.Item].Name.ToLowerInvariant()}.");
        return true;
    }

    /// <inheritdoc />
    public void NewDay(ISimContext context, Weather ended = Weather.Sunny)
    {
        foreach (MapState map in context.State.Maps.Values)
        {
            foreach ((int index, MapObject machine) in map.Objects.Where(pair => pair.Value.Kind == ObjectKind.Placed && IsMachine(context, pair.Value.Item)))
            {
                Unhitch(map, map.CellAt(index), machine);

                if (machine.Making is null)
                {
                    Restart(context, map, map.CellAt(index), machine, true);
                }
                else if (machine.Item == "windcatcher")
                {
                    machine.Age = Math.Max(0, machine.Age - Gathered(context, map, ended));
                }
                else if (machine.Age > 0 && (machine.Item != "drying_rack" || (ended == Weather.Sunny && !map.IsIndoors)))
                {
                    machine.Age--;
                }

                context.Touch(map, map.CellAt(index));
            }
        }
    }

    // What the sails gathered from the day just gone: nothing in a calm or under a roof, and twice as much in a gale.
    private int Gathered(ISimContext context, MapState map, Weather ended)
        => map.IsIndoors ? 0 : context.State.World.WindOn(context.State.World.Day - 1, ended) switch { Wind.Gale => 2, Wind.Breezy => 1, _ => 0 };

    // A machine that takes nothing starts over by itself: bees need winter over, a tapper needs a tree, a bird house needs the open sky too, and a rod is only struck in the night of a storm, so it never fills again by being emptied. Worms in their bin work the year round.
    private void Restart(ISimContext context, MapState map, Cell at, MapObject machine, bool dawn)
    {
        bool able = machine.Item switch
        {
            "tapper" => Tapping(map, at),
            "lightning_rod" => dawn && !map.IsIndoors && context.State.World.Weather == Weather.Storm,
            "bird_house" => !map.IsIndoors && context.State.World.Season != Season.Winter,
            "worm_bin" => true,
            "windcatcher" => !map.IsIndoors,
            _ => context.State.World.Season != Season.Winter,
        };

        if (able && context.Catalog.Machines.FirstOrDefault(known => known.Machine == machine.Item && known.Input is null) is { } recipe)
        {
            Load(context, machine, Pick(context, recipe));

            // Bees with flowers close by fill the comb twice as fast.
            if (machine.Item is "bee_house" or "apiary" && (Flowery(map, at) || Blossoming(context, map, at)))
            {
                machine.Yield *= 2;
            }

            // And a field of one flower gives the honey its own taste.
            if (machine.Item is "bee_house" or "apiary" && (Bloom(map, at) ?? (Blossoming(context, map, at) ? "blossom" : null)) is { } flower)
            {
                machine.Making = flower + "_honey";
            }
        }
    }

    private bool Tapping(MapState map, Cell at)
        => ((Cell[])[new(at.X - 1, at.Y), new(at.X + 1, at.Y), new(at.X, at.Y - 1), new(at.X, at.Y + 1)]).Any(cell => map.ObjectAt(cell)?.Kind == ObjectKind.Tree);

    // Sap comes out of the tree, so with the last one beside it gone the bucket has nothing to give.
    private void Unhitch(MapState map, Cell at, MapObject machine)
    {
        if (machine.Item == "tapper" && !Tapping(map, at))
        {
            (machine.Making, machine.Yield, machine.Age) = (null, 0, 0);
        }
    }

    /// <inheritdoc />
    public void Felled(ISimContext context, MapState map, Cell tree)
    {
        foreach (Cell cell in (ReadOnlySpan<Cell>)[new(tree.X - 1, tree.Y), new(tree.X + 1, tree.Y), new(tree.X, tree.Y - 1), new(tree.X, tree.Y + 1)])
        {
            if (map.ObjectAt(cell) is { Kind: ObjectKind.Placed, Item: "tapper" } tapper)
            {
                Unhitch(map, cell, tapper);
                context.Touch(map, cell);
            }
        }
    }

    private bool Flowery(MapState map, Cell at)
        => (from y in Enumerable.Range(at.Y - 2, 5) from x in Enumerable.Range(at.X - 2, 5) select new Cell(x, y))
            .Any(cell => map.ObjectAt(cell)?.Item is "flower_bed" or "flower_pot"
                || map.SoilAt(cell)?.Crop is "poppy" or "aster" or "pansy" or "saffron" or "flame_tulip" or "dusk_sunflower" or "star_poppy" or "moon_aster") || Bloom(map, at) is not null;

    private string? Bloom(MapState map, Cell at)
        => (from y in Enumerable.Range(at.Y - 2, 5) from x in Enumerable.Range(at.X - 2, 5) select map.SoilAt(new Cell(x, y))?.Crop)
            .FirstOrDefault(crop => crop is "sunflower" or "tulip" or "lavender");

    // A fruit tree grown and in its season feeds the bees as well as any flower bed.
    private bool Blossoming(ISimContext context, MapState map, Cell at)
        => (from y in Enumerable.Range(at.Y - 2, 5) from x in Enumerable.Range(at.X - 2, 5) select map.ObjectAt(new Cell(x, y)))
            .Any(found => found is { Kind: ObjectKind.FruitTree } && found.Item != "tea" && context.Catalog.Fruits[found.Item] is { } fruit && found.Age >= fruit.Days && fruit.Seasons.Contains(context.State.World.Season));

    // Where one input can give several things, as a pot's bait does, one is drawn by weight.
    private MachineRecipe Pick(ISimContext context, MachineRecipe first)
    {
        List<MachineRecipe> choices = [.. context.Catalog.Machines.Where(known => known.Machine == first.Machine && known.Input == first.Input)];

        if (choices.Count == 1)
        {
            return first;
        }

        int roll = context.Random.Next(choices.Sum(choice => choice.Weight));

        foreach (MachineRecipe choice in choices)
        {
            roll -= choice.Weight;

            if (roll < 0)
            {
                return choice;
            }
        }

        return first;
    }

    private string Many(string machine)
        => machine switch
        {
            "seed_maker" => "a crop",
            "kiln" => "wood, clay or the like",
            "recycling_machine" => "some junk",
            "drying_rack" => "some fruit or mushrooms",
            "cheese_press" => "some milk",
            "gem_nursery" => "a gem",
            "mill" => "a grain",
            "fish_smoker" or "fish_pond" => "a fish",
            "cask" => "a wine, ale or cheese",
            "mayo_maker" => "an egg",
            "loom" => "wool, fleece or fiber",
            "dye_vat" => "a flower, crop or wild plant",
            "flower_press" => "a flower",
            _ => "a fruit, vegetable or other ingredient",
        };

    // What is put into these stays for good, and comes back out when they are taken up.
    private bool Keeps(string machine)
        => machine is "fish_pond" or "gem_nursery";

    private void Load(ISimContext context, MapObject machine, MachineRecipe recipe)
    {
        machine.Making = recipe.Output;
        machine.Yield = recipe.Count;
        // The clockwork tower keeps every machine to a brisker time.
        machine.Age = context.State.World.Works.Contains("tower") ? Math.Max(1, recipe.Days - 1) : recipe.Days;
    }
}
