namespace Markwardt.TownSim;

/// <summary>The rooms built onto the home, the furniture sets it is dressed with, and the chests that keep one kind of thing.</summary>
internal static class Homestead
{
    extension(ISimContext context)
    {
        /// <summary>Works out which furniture sets stand complete enough in the home to give their bonus, and notes the first time each does.</summary>
        public void Furnish()
        {
            WorldFacts world = context.State.World;

            if (context.State.MapOf("home") is not { } home)
            {
                return;
            }

            HashSet<string> placed = [.. home.Objects.Values.Where(found => found.Kind == ObjectKind.Placed).Select(found => found.Item)];
            world.Standing = [.. placed.Where(piece => context.Catalog.FurnitureSets.Any(set => set.Pieces.Contains(piece)))];
            HashSet<string> now = [.. context.Catalog.FurnitureSets.Where(set => set.Pieces.Count(placed.Contains) >= set.Needed).Select(set => set.Id)];

            if (now.SetEquals(world.Furnished))
            {
                return;
            }

            foreach (string added in now.Where(set => !world.Furnished.Contains(set)))
            {
                if (world.Matched.Add(added))
                {
                    world.Count("sets_done");
                }

                context.Toast(null, $"{context.Catalog.FurnitureSets.First(set => set.Id == added).Name} furnishings: {context.Catalog.FurnitureSets.First(set => set.Id == added).Telling}");
            }

            world.Furnished = now;
        }

        /// <summary>Builds the next level of a room onto the home from the gold in the purse and the materials carried.</summary>
        /// <param name="player">Who builds.</param>
        /// <param name="id">The room's level, such as <c>cellar_1</c>.</param>
        public void Build(PlayerState player, string id)
        {
            WorldFacts world = context.State.World;

            if (player.Map != "home" || context.Catalog.Rooms.FirstOrDefault(known => known.Id == id) is not { } room || context.State.MapOf("home") is not { } home)
            {
                return;
            }

            if (room.Level != world.Rooms.GetValueOrDefault(room.Room) + 1)
            {
                context.Refuse(player, room.Level == 1 ? "Build the first level first." : "Already built.");
                return;
            }

            if (world.HomeTier < room.Tier)
            {
                context.Refuse(player, "The house is too small.");
                return;
            }

            if (world.Money < room.Gold || !player.Inventory.Covers(room.Materials))
            {
                context.Refuse(player, "Not enough to build it.");
                return;
            }

            player.Inventory.Pay(room.Materials);
            world.Money -= room.Gold;
            world.Rooms[room.Room] = room.Level;
            world.Count("rooms");

            if (home.Objects.Values.FirstOrDefault(found => found.Item == room.Fixture) is { } existing)
            {
                existing.Contents = existing.Contents is null ? null : [.. existing.Contents, .. Enumerable.Repeat<ItemStack?>(null, Math.Max(0, context.Places(room.Fixture, room.Level) - existing.Contents.Count))];
            }
            else
            {
                Cell spot = home.OpenNear(new Cell(2 + (context.Catalog.Rooms.Select(known => known.Room).Distinct().ToList().IndexOf(room.Room) * 2), 2));
                home.Objects[home.Index(spot)] = new MapObject { Kind = ObjectKind.Placed, Item = room.Fixture, Age = world.Day };
            }

            context.Touch(home);
            context.Sound("build", "home", player.X, player.Y);
            context.Toast(player.Id, $"{room.Name} built.");
        }

        /// <summary>Uses a fixture of a room: opens its store, gathers what the planter grew, or tells what the nook gives.</summary>
        /// <param name="player">Who touched it.</param>
        /// <param name="map">The map it stands on.</param>
        /// <param name="target">Where it stands.</param>
        /// <param name="found">The fixture.</param>
        public void Use(PlayerState player, MapState map, Cell target, MapObject found)
        {
            WorldFacts world = context.State.World;
            string room = context.Catalog.Rooms.First(known => known.Fixture == found.Item).Room;
            int level = world.Rooms.GetValueOrDefault(room, 1);

            switch (found.Item)
            {
                case "cellar_hatch" or "attic_trunk":
                    found.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, context.Places(found.Item, level))];
                    context.Touch(map, target);
                    context.Show(player, new SimEvent { Kind = SimEventKind.OpenChest, Player = player.Id, Map = player.Map, X = target.X, Y = target.Y });
                    break;
                case "sun_planter":
                    int days = Math.Min(3, world.Day - found.Age);
                    int yield = days * level * 2;

                    if (yield <= 0)
                    {
                        context.Refuse(player, "Nothing has grown yet.");
                        break;
                    }

                    found.Age = world.Day;
                    context.Give(player, "mint_herb", yield);
                    context.Toast(player.Id, $"Gathered {yield} {(yield == 1 ? "herb" : "herbs")}.");
                    break;
                default:
                    context.Toast(player.Id, context.Catalog.Rooms.First(known => known.Room == room && known.Level == level).Telling);
                    break;
            }
        }

        /// <summary>Now and then folds a recipe card nobody has learned yet in with what was found.</summary>
        /// <param name="player">Who found it.</param>
        /// <param name="chance">The chance in a hundred.</param>
        public void Fold(PlayerState player, int chance)
        {
            string[] unknown = [.. context.Catalog.Cards.Where(card => !context.State.World.Taught.Contains(card.Value)).Select(card => card.Key)];

            if (unknown.Length == 0 || context.Random.Next(100) >= chance)
            {
                return;
            }

            string card = unknown[context.Random.Next(unknown.Length)];
            context.Give(player, card);
            context.Toast(player.Id, $"Folded in with it: {context.Catalog.Items[card].Name}.");
        }

        /// <summary>Learns the recipe on a card, which is used up.</summary>
        /// <param name="player">Who reads it.</param>
        /// <param name="card">The card.</param>
        public void Study(PlayerState player, string card)
        {
            string recipe = context.Catalog.Cards[card];

            if (!context.State.World.Taught.Add(recipe))
            {
                context.Refuse(player, "You know it already.");
                return;
            }

            player.Inventory.Remove(card);
            context.State.World.Count("recipes_found");
            context.Events.Add(new SimEvent { Kind = SimEventKind.Learned, Player = player.Id, Text = "Recipe Learned" });
            context.Toast(player.Id, $"{context.Catalog.Items[recipe].Name} can be cooked.");
        }

        /// <summary>Tells what grows in the beds beside a crop sign and how far along it is.</summary>
        /// <param name="player">Who reads the sign.</param>
        /// <param name="map">The map it stands on.</param>
        /// <param name="target">Where it stands.</param>
        public void Sign(PlayerState player, MapState map, Cell target)
        {
            SoilState? bed = new[] { new Cell(target.X, target.Y - 1), new Cell(target.X + 1, target.Y), new Cell(target.X, target.Y + 1), new Cell(target.X - 1, target.Y) }
                .Select(map.SoilAt).FirstOrDefault(soil => soil?.Crop is not null);

            if (bed?.Crop is not { } crop)
            {
                context.Refuse(player, "Nothing is planted beside it.");
                return;
            }

            CropInfo info = context.Catalog.Crops[crop];
            context.Read(player, context.Catalog.Items["crop_sign"].Name, bed.Ripe(info) ? $"{info.Name}: ripe." : $"{info.Name}: day {bed.Days} of {info.Days}{(bed.Watered ? "" : ", dry")}.");
        }

        /// <summary>Gets how many places a fixture's store has at a level.</summary>
        /// <param name="fixture">The fixture.</param>
        /// <param name="level">The room's level.</param>
        /// <returns>The number of places.</returns>
        public int Places(string fixture, int level)
            => fixture == "cellar_hatch" ? 48 * level : 36 * level;

        /// <summary>Marks a chest within reach with the item held, so it keeps that item or kind of item; holding nothing wipes the mark.</summary>
        /// <param name="player">Who marks it.</param>
        /// <param name="cell">Where the chest stands.</param>
        public void Label(PlayerState player, Cell cell)
        {
            if (MathF.Abs(cell.X + 0.5f - player.X) > 3 || MathF.Abs(cell.Y + 0.5f - player.Y) > 3 || context.State.Maps[player.Map].ObjectAt(cell) is not { Kind: ObjectKind.Placed } chest || !chest.Item.IsSorter)
            {
                return;
            }

            chest.Text = player.Held is { } held && context.Catalog.Items[held].Kind != ItemKind.Tool ? held : null;
            context.Touch(context.State.Maps[player.Map], cell);
            context.Toast(player.Id, chest.Text is { } label ? $"Marked for {context.Catalog.Items[label].Name.InSentence}." : "The mark is wiped off.");
        }

        /// <summary>Has a vault draw in what suits it from the chests close by, as far as it has room.</summary>
        /// <param name="player">Who asked.</param>
        /// <param name="cell">Where the vault stands.</param>
        public void Gather(PlayerState player, Cell cell)
        {
            MapState map = context.State.Maps[player.Map];

            if (MathF.Abs(cell.X + 0.5f - player.X) > 3 || MathF.Abs(cell.Y + 0.5f - player.Y) > 3 || map.ObjectAt(cell) is not { Item: "sorting_vault", Text: not null, Contents: { } store } vault)
            {
                return;
            }

            int moved = 0;

            foreach (MapObject near in map.Objects.Where(pair => pair.Value != vault && pair.Value.Kind == ObjectKind.Placed && pair.Value.Contents is not null && !pair.Value.Item.IsTank && pair.Value.Item is not ("picnic_blanket" or "farm_stand" or "harvest_golem") && !context.Catalog.Vases.ContainsKey(pair.Value.Item) && Math.Abs(map.CellAt(pair.Key).X - cell.X) <= 5 && Math.Abs(map.CellAt(pair.Key).Y - cell.Y) <= 5).Select(pair => pair.Value))
            {
                for (int slot = 0; slot < near.Contents!.Count; slot++)
                {
                    if (near.Contents[slot] is { } stack && vault.Admits(context.Catalog, stack.Item) && store.Add(context.Catalog.Items[stack.Item], stack.Count))
                    {
                        near.Contents[slot] = null;
                        moved += stack.Count;
                    }
                }
            }

            context.Touch(map);

            if (moved > 0)
            {
                context.Toast(player.Id, $"Drew in {moved}.");
            }
            else
            {
                context.Refuse(player, "Nothing to draw in.");
            }
        }
    }

    extension(MapObject chest)
    {
        /// <summary>Tells whether a chest takes an item: a labelled chest takes only what it is marked for, and a sorting chest the kind of it.</summary>
        /// <param name="catalog">The content.</param>
        /// <param name="item">The item.</param>
        /// <returns>Whether it may go in.</returns>
        public bool Admits(ICatalog catalog, string item)
            => chest.Text is not { } label || chest.Item switch
            {
                "label_chest" => item == label,
                "sorting_chest" or "sorting_vault" => catalog.Items[item].Kind == catalog.Items[label].Kind,
                _ => true,
            };
    }

    extension(ICatalog catalog)
    {
        /// <summary>Gets the dearest meal the pack and the station within reach allow a cook to make now.</summary>
        /// <param name="state">The game.</param>
        /// <param name="player">The cook.</param>
        /// <returns>The recipe, or nothing when none can be made.</returns>
        public RecipeInfo? PrepOf(GameState state, PlayerState player)
        {
            MapState map = state.Maps[player.Map];

            return catalog.Recipes
                .Where(recipe => catalog.Items[recipe.Output].Kind == ItemKind.Food && recipe.Taught(state) && recipe.KnownBy(state) && recipe.Renown <= state.World.Total("supper_renown") && player.Level(SkillKind.Cooking) >= recipe.Cooking && player.Inventory.Covers(recipe.Ingredients) && player.Inventory.HasRoomAfter(recipe.Ingredients, catalog.Items[recipe.Output]))
                .Where(recipe => map.Objects.Any(pair => (pair.Value.Item == catalog.StationOf(recipe) || (catalog.StationOf(recipe) == "campfire" && pair.Value.Item == "fireplace")) && Math.Abs(map.CellAt(pair.Key).X + 0.5f - player.X) <= 3.5f && Math.Abs(map.CellAt(pair.Key).Y + 0.5f - player.Y) <= 3.5f))
                .OrderByDescending(recipe => catalog.Items[recipe.Output].Price * recipe.Count)
                .FirstOrDefault();
        }
    }
}
