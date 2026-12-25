namespace Markwardt.TownSim;

/// <summary>Tests that no request a machine could send, however hostile, breaks the host's game.</summary>
internal sealed class CommandFuzzTests(Node testScene) : TestClass(testScene)
{
    private readonly float[] numbers = [0, 0.5f, 1, -1, 7.3f, 31.5f, 100, -100, 5000f, -5000f, 1e30f, -1e30f, float.NaN, float.PositiveInfinity, float.NegativeInfinity];
    private readonly int[] counts = [0, 1, -1, 2, 5, 11, 12, 35, 36, 37, 100, -100, int.MaxValue, int.MinValue, int.MaxValue - 1];

    /// <summary>Many random and hostile requests leave the game sound.</summary>
    [Test]
    public void HostileCommandsDoNoHarm()
    {
        TestGame game = Late();
        Random random = new(1234);
        List<string> texts = Texts(game);
        string[] ids = ["ada", "bo", "cy", "ghost", "", "ADA", "Ada", "bo ", "\0"];
        string[] maps = [.. game.State.Maps.Keys, "mine1", "mine7", "barrow1", "nowhere"];
        List<string> failures = [];
        int kinds = Enum.GetValues<CommandKind>().Length;
        HashSet<string> seen = [];
        Dictionary<CommandKind, int> changed = [];

        for (int turn = 0; turn < 1200; turn++)
        {
            PlayerState[] players = [.. game.State.Players.Values];
            string id = random.Next(5) == 0 ? ids[random.Next(ids.Length)] : players[random.Next(players.Length)].Id;
            PlayerState someone = players[random.Next(players.Length)];

            if (turn % 9 == 0)
            {
                Scatter(game, someone, random, maps);
            }

            Cell near = new((int)someone.X + random.Next(-3, 4), (int)someone.Y + random.Next(-3, 4));
            bool wild = random.Next(4) == 0;
            PlayerCommand command = new()
            {
                Kind = random.Next(30) == 0 ? (CommandKind)random.Next(-3, kinds + 4) : (CommandKind)random.Next(kinds),
                X = wild ? numbers[random.Next(numbers.Length)] : near.X + 0.5f,
                Y = wild ? numbers[random.Next(numbers.Length)] : near.Y + 0.5f,
                Number = random.Next(3) == 0 ? counts[random.Next(counts.Length)] : random.Next(-2, 14),
                Other = random.Next(3) == 0 ? counts[random.Next(counts.Length)] : random.Next(-2, 14),
                Text = Pick(texts, random),
                Target = Pick(texts, random),
            };

            string before = game.Services.Json.Fingerprint(game.State);
            command = random.Next(5) < 2 ? Guided(game, random, someone, command, texts) : command;
            try
            {
                if (random.Next(2) == 0 && game.State.Players.TryGetValue(id, out PlayerState? asking))
                {
                    string? screen = command.Kind switch
                    {
                        CommandKind.Buy => command.Target,
                        CommandKind.Sell => "marigold",
                        CommandKind.Upgrade or CommandKind.Enchant => "bram",
                        CommandKind.BuyAnimal => "hazel",
                        CommandKind.AdoptPet => "wren",
                        CommandKind.Donate => "cassius",
                        CommandKind.Supper => "juniper",
                        CommandKind.Expedition => "samira",
                        CommandKind.Crew => "board",
                        CommandKind.Commission => "workshop",
                        CommandKind.Steer or CommandKind.Ascend => "airship",
                        CommandKind.Sail or CommandKind.Refit or CommandKind.Dispatch or CommandKind.Claim => "chart",
                        CommandKind.Deposit => "site",
                        CommandKind.Ride or CommandKind.Wait or CommandKind.Deliver => "river_dock",
                        CommandKind.Errand => command.Text,
                        CommandKind.ReadMail => "pell",
                        CommandKind.Sleep => "bed",
                        _ => null,
                    };

                    if (screen is not null)
                    {
                        game.Context.Visit(asking, screen);
                    }
                }

                game.Simulation.Apply(id, command);

                if (before != game.Services.Json.Fingerprint(game.State))
                {
                    changed[command.Kind] = changed.GetValueOrDefault(command.Kind) + 1;
                }


                if (turn % 3 == 0)
                {
                    game.Simulation.Step(0.1f);
                }

                if (turn % 700 == 699)
                {
                    game.State.Tell(1559);
                    game.Simulation.Step(0.5f);
                }
            }
            catch (Exception failure)
            {
                string key = failure.GetType().Name + failure.StackTrace?.Split('\n').FirstOrDefault();

                if (seen.Add(key))
                {
                    failures.Add($"turn {turn} {command.Kind} N{command.Number} O{command.Other} T'{Short(command.Text)}' G'{Short(command.Target)}' X{command.X} Y{command.Y} by '{id}': {failure}");
                }

                continue;
            }

            foreach (string broken in Broken(game))
            {
                if (seen.Add(broken))
                {
                    failures.Add($"turn {turn} {command.Kind} N{command.Number} O{command.Other} T'{Short(command.Text)}' G'{Short(command.Target)}' X{command.X} Y{command.Y} by '{id}': {broken}");
                }
            }
        }

        changed.Keys.ShouldBeSubsetOf(Enum.GetValues<CommandKind>());
        changed.GetValueOrDefault(CommandKind.Craft).ShouldBeGreaterThan(0, "the fuzz must really craft");
        changed.GetValueOrDefault(CommandKind.Buy).ShouldBeGreaterThan(0, "the fuzz must really buy");
        changed.GetValueOrDefault(CommandKind.Deposit).ShouldBeGreaterThan(0, "the fuzz must really build");
        changed.GetValueOrDefault(CommandKind.Sell).ShouldBeGreaterThan(0, "the fuzz must really sell");
        changed.GetValueOrDefault(CommandKind.ChestPut).ShouldBeGreaterThan(0, "the fuzz must really use chests");
        failures.ShouldBeEmpty(string.Join("\n", failures.Take(12)));
    }

    /// <summary>Moving things between the pack and a chest, in whatever order and with whatever slots, never makes or loses an item.</summary>
    [Test]
    public void MovesBetweenPackAndChestKeepEveryItem()
    {
        TestGame game = Late();
        PlayerState player = game.Player;
        game.Stand(player, TestAt.Of("settlement", 20, 20));
        MapState farm = game.Farm;
        Cell spot = TestAt.Of("settlement", 21, 20);
        MapObject chest = new() { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
        farm.Objects[farm.Index(spot)] = chest;
        Random random = new(77);
        Dictionary<string, int> before = Totals(player, chest);

        for (int turn = 0; turn < 3000; turn++)
        {
            CommandKind kind = (CommandKind)new[] { (int)CommandKind.Swap, (int)CommandKind.Sort, (int)CommandKind.ChestPut, (int)CommandKind.ChestTake, (int)CommandKind.ChestStack }[random.Next(5)];
            game.Simulation.Apply(player.Id, new PlayerCommand { Kind = kind, X = spot.X + 0.5f, Y = spot.Y + 0.5f, Number = kind == CommandKind.Sort ? random.Next(2) : random.Next(-1, 38), Other = random.Next(-1, 38) });
        }

        Totals(player, chest).ShouldBe(before);
    }

    private Dictionary<string, int> Totals(PlayerState player, MapObject chest)
        => player.Inventory.Concat(chest.Contents!).OfType<ItemStack>().GroupBy(stack => stack.Item).OrderBy(group => group.Key, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Sum(stack => stack.Count));

    private TestGame Late()
    {
        TestGame game = new(21, "Ada", "Bo", "Cy");
        game.World.Money = 500000;
        game.World.Tier = 4;
        game.World.HomeTier = 3;
        game.World.Day = 120;

        foreach (ProjectInfo project in game.Services.Catalog.Projects)
        {
            game.World.Projects.Add(project.Id);
        }

        foreach (VillagerInfo villager in game.Services.Catalog.Villagers)
        {
            game.Arrive(villager.Id);
        }

        string[] items = [.. game.Services.Catalog.Items.Keys];
        Random random = new(6);

        foreach (PlayerState player in game.State.Players.Values)
        {
            for (int slot = 0; slot < 36; slot++)
            {
                string item = items[random.Next(items.Length)];
                player.Inventory[slot] = new ItemStack { Item = item, Count = game.Services.Catalog.Items[item].Stacks ? random.Next(1, 40) : 1 };
            }
        }

        game.Context.Events.Clear();
        return game;
    }

    private List<string> Texts(TestGame game)
    {
        HashSet<string> found = ["", " ", "null", "../..", "%s{0}", "<b>x</b>", new string('x', 20000), "\u2028\u0007", "everything"];

        foreach (PropertyInfo property in typeof(ICatalog).GetProperties())
        {
            if (property.GetValue(game.Services.Catalog) is not System.Collections.IEnumerable entries)
            {
                continue;
            }

            foreach (object? entry in entries)
            {
                if (entry is string text)
                {
                    found.Add(text);
                }
                else if (entry is KeyValuePair<string, ItemInfo> or KeyValuePair<string, CropInfo> or KeyValuePair<string, EnemyInfo> or KeyValuePair<string, AnimalInfo> or KeyValuePair<string, FruitInfo> or KeyValuePair<string, int>)
                {
                    found.Add((string)entry.GetType().GetProperty("Key")!.GetValue(entry)!);
                }
                else if (entry?.GetType().GetProperty("Id")?.GetValue(entry) is string id)
                {
                    found.Add(id);
                }
            }
        }

        return [.. found];
    }

    private PlayerCommand Guided(TestGame game, Random random, PlayerState player, PlayerCommand command, List<string> texts)
    {
        ICatalog catalog = game.Services.Catalog;
        VillagerInfo[] sellers = [.. catalog.Villagers.Where(info => info.Stock.Count > 0)];

        switch (random.Next(8))
        {
            case 0:
                RecipeInfo recipe = catalog.Recipes[random.Next(catalog.Recipes.Count)];

                foreach ((string ingredient, int count) in recipe.Ingredients)
                {
                    game.Context.Give(player, ingredient, count * 6);
                }

                return command with { Kind = CommandKind.Craft, Text = recipe.Output };
            case 1:
                VillagerInfo seller = sellers[random.Next(sellers.Length)];
                player.Inventory[random.Next(36)] = null;
                return command with { Kind = CommandKind.Buy, Target = seller.Id, Text = seller.Stock[random.Next(seller.Stock.Count)].Item };
            case 2:
                ProjectInfo project = catalog.Projects[random.Next(catalog.Projects.Count)];
                game.World.Projects.Remove(project.Id);
                game.World.Sites[project.Id] = new SiteState();
                return command with { Kind = CommandKind.Deposit, Text = project.Id, Target = project.Materials.Count == 0 ? "gold" : project.Materials.Keys.ElementAt(random.Next(project.Materials.Count)) };
            case 3:
                return command with { Kind = CommandKind.Sell };
            case 4:
                VillagerState villager = game.State.Villagers.Values.ElementAt(random.Next(game.State.Villagers.Count));
                villager.Map = player.Map;
                villager.X = player.X + 1;
                villager.Y = player.Y;
                villager.Arrived = true;
                return command with { Kind = CommandKind.Interact, X = villager.X, Y = villager.Y };
            case 5:
                return command with { Kind = CommandKind.Reply, Text = player.Conversation is { Choices.Count: > 0 } talk ? talk.Choices[random.Next(talk.Choices.Count)] : texts[random.Next(texts.Count)] };
            case 6:
                MapState here = game.State.Maps[player.Map];
                Cell side = new((int)MathF.Floor(player.X) + 1, (int)MathF.Floor(player.Y));

                if (here.Contains(side) && here.ObjectAt(side) is null)
                {
                    here.Objects[here.Index(side)] = new MapObject { Kind = ObjectKind.Placed, Item = "chest", Health = 1, Contents = [.. Enumerable.Repeat<ItemStack?>(null, 36)] };
                }

                return command with { Kind = (CommandKind)random.Next(2) switch { 0 => CommandKind.ChestPut, _ => CommandKind.ChestTake }, X = side.X + 0.5f, Y = side.Y + 0.5f };
            default:
                return command with { Kind = random.Next(2) == 0 ? CommandKind.Use : CommandKind.Interact };
        }
    }

    private string Pick(List<string> texts, Random random)
        => random.Next(6) == 0 ? "" : texts[random.Next(texts.Count)];

    private string Short(string text)
        => text.Length > 30 ? text[..30] : text;

    private void Scatter(TestGame game, PlayerState player, Random random, string[] maps)
    {
        string map = maps[random.Next(maps.Length)];

        if (!game.State.Maps.TryGetValue(map, out MapState? target))
        {
            return;
        }

        if (player.Activity == PlayerActivity.Downed && random.Next(2) == 0)
        {
            return;
        }

        player.Conversation = null;
        player.Activity = random.Next(6) switch { 0 => PlayerActivity.Sleeping, 1 => PlayerActivity.Casting, 2 => PlayerActivity.Downed, _ => PlayerActivity.Idle };
        player.ActivitySeconds = 2;
        player.Map = map;
        Cell cell = new(random.Next(1, Math.Max(2, target.Width - 1)), random.Next(1, Math.Max(2, target.Height - 1)));
        player.X = cell.X + 0.5f;
        player.Y = cell.Y + 0.6f;
        player.Hooked = null;
        player.Health = Math.Max(player.Health, 1);
        game.State.Enemies.RemoveAll(enemy => enemy.Map == map && random.Next(2) == 0);
    }

    private IEnumerable<string> Broken(TestGame game)
    {
        GameState state = game.State;
        ICatalog catalog = game.Services.Catalog;

        if (state.World.Money < 0)
        {
            yield return "negative money " + state.World.Money;
        }

        foreach (PlayerState player in state.Players.Values)
        {
            if (player.Inventory.Count != 36)
            {
                yield return $"{player.Id} pack of {player.Inventory.Count}";
            }

            foreach (string problem in Stacks(player.Inventory, catalog, player.Id + " pack"))
            {
                yield return problem;
            }

            if (!float.IsFinite(player.X) || !float.IsFinite(player.Y))
            {
                yield return $"{player.Id} at {player.X},{player.Y}";
            }
            else if (!state.Maps.TryGetValue(player.Map, out MapState? map))
            {
                yield return $"{player.Id} on missing map '{player.Map}'";
            }
            else if (player.X < 0 || player.Y < 0 || player.X > map.Width || player.Y > map.Height)
            {
                yield return $"{player.Id} off {player.Map} at {player.X},{player.Y}";
            }

            if (player.Selected is < 0 or >= 12)
            {
                yield return $"{player.Id} holds slot {player.Selected}";
            }

            if (player.Health < 0 || player.Health > player.MaxHealth || player.Fullness > player.MaxFullness)
            {
                yield return $"{player.Id} health {player.Health}/{player.MaxHealth} fullness {player.Fullness}/{player.MaxFullness}";
            }

            foreach ((string name, string? worn) in (IEnumerable<(string, string?)>)[("ring", player.Ring), ("hat", player.Hat), ("boots", player.Boots), ("armor", player.Armor), ("tackle", player.Tackle)])
            {
                if (worn is not null && !catalog.Items.ContainsKey(worn))
                {
                    yield return $"{player.Id} wears unknown {name} '{worn}'";
                }
            }

            if (!Appearances.Valid(player.Attires) || !Appearances.Valid(player.Appearance) || player.Appearance.Child)
            {
                yield return $"{player.Id} looks like {player.Appearance.Code}";
            }

            foreach ((string villager, Relationship relationship) in player.Relationships)
            {
                if (relationship.Points < 0)
                {
                    yield return $"{player.Id} points {relationship.Points} with {villager}";
                }
            }
        }

        foreach (MapState map in state.Maps.Values)
        {
            foreach ((int index, MapObject found) in map.Objects)
            {
                if (index < 0 || index >= map.Width * map.Height)
                {
                    yield return $"{map.Id} object at index {index}";
                }

                if (found.Contents is not null)
                {
                    foreach (string problem in Stacks(found.Contents, catalog, $"{map.Id} {found.Item} contents"))
                    {
                        yield return problem;
                    }
                }
            }
        }

        foreach (DropState drop in state.Drops)
        {
            if (drop.Count < 1 || !catalog.Items.ContainsKey(drop.Item) || !float.IsFinite(drop.X) || !float.IsFinite(drop.Y))
            {
                yield return $"drop {drop.Item} x{drop.Count} at {drop.X},{drop.Y}";
            }
        }

        foreach (VillagerState villager in state.Villagers.Values)
        {
            if (!float.IsFinite(villager.X) || !float.IsFinite(villager.Y) || !state.Maps.ContainsKey(villager.Map))
            {
                yield return $"villager {villager.Id} at {villager.Map} {villager.X},{villager.Y}";
            }
        }

        foreach (KeyValuePair<string, int> total in state.World.Totals.Where(total => total.Value < 0))
        {
            yield return $"total {total.Key} is {total.Value}";
        }
    }

    private IEnumerable<string> Stacks(List<ItemStack?> stacks, ICatalog catalog, string where)
    {
        foreach (ItemStack? stack in stacks)
        {
            if (stack is null)
            {
                continue;
            }

            if (!catalog.Items.TryGetValue(stack.Item, out ItemInfo? info))
            {
                yield return $"{where} holds unknown '{stack.Item}'";
            }
            else if (stack.Count < 1 || (!info.Stacks && stack.Count > 1))
            {
                yield return $"{where} holds {stack.Item} x{stack.Count}";
            }
        }
    }
}
