namespace Markwardt.TownSim;

/// <summary>What using the held item or interacting does to the world.</summary>
internal interface IActions
{
    /// <summary>Uses the held item on a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    void Use(ISimContext context, PlayerState player, Cell target);

    /// <summary>Interacts with whatever is at a tile.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="target">The tile.</param>
    void Interact(ISimContext context, PlayerState player, Cell target);

    /// <summary>Takes a player's answer in a talk with a wayfarer of the open country.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="said">The choice.</param>
    void Answer(ISimContext context, PlayerState player, string said);

    /// <summary>Goes in at the door of the building covering a tile, when there is one to go into.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="door">The tile of the door.</param>
    void Enter(ISimContext context, PlayerState player, Cell door);

    /// <summary>Eats from a slot.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="slot">The slot.</param>
    void Eat(ISimContext context, PlayerState player, int slot);

    /// <summary>Moves a player to another map.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="map">The map; "mine" or "barrow" is the entrance, at the deepest checkpoint.</param>
    /// <param name="cell">The tile, or null for the map's own entrance.</param>
    void Travel(ISimContext context, PlayerState player, string map, Cell? cell);

    /// <summary>Takes a player down the stair of a dungeon floor, unless something of the old works still bars it.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">The player.</param>
    /// <param name="from">The floor they stand on.</param>
    void Descend(ISimContext context, PlayerState player, string from);

    /// <summary>Gets a map, building a dungeon floor or an interior the first time it is needed.</summary>
    /// <param name="context">The game.</param>
    /// <param name="id">The map.</param>
    /// <returns>The map.</returns>
    MapState Map(ISimContext context, string id);

    /// <summary>Does a tractor's work on a tile: picks what is ripe and waters what is dry, and with a hoe, seeds or fertilizer in hand tills, sows or feeds.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who drives.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    /// <returns>Whether there was anything to do there.</returns>
    bool Farm(ISimContext context, PlayerState player, MapState map, Cell cell);

    /// <summary>Strikes what a walking engine breaks: rock, ore, stumps, bushes, weeds and urns, and trees while an axe is held.</summary>
    /// <param name="context">The game.</param>
    /// <param name="player">Who drives.</param>
    /// <param name="map">The map.</param>
    /// <param name="cell">The tile.</param>
    /// <returns>Whether anything was struck.</returns>
    bool Clear(ISimContext context, PlayerState player, MapState map, Cell cell);
}

/// <inheritdoc />
internal sealed class Actions(IMapGenerator generator, ICombat combat, IFishing fishing, ISettlement settlement, ISocial social,
    ISkills skills, IRanch ranch, IMachines machines, IOrchard orchard, IFestivals festivals, IQuarry quarry, IBombs bombs,
    IGiantCrops giants, IPets pets, ICritters critters, IArchery archery, IFamily family, IPages pages, IHoards hoards, IBottles bottles, IKeepsakes keepsakes, IDash dash, IVolcano volcano, IDisplays displays, IAlchemy alchemy, IHutch hutch, ILibrary library, IArena arena, IPastimes pastimes, IBirds birds, ISupper supper, IWeaving weaving, ILighthouse lighthouse, ILanternNight night, IBathhouse bathhouse, ISeating seating, IShoals shoals, IErrands errands, IEating eating, IPicnics picnics, IRecital recital, IRoasting roasting, ITabletop tabletop, IBoating boating, IWonders wonders, IFlorist florist, IEasels easels, IHideAndSeek hideAndSeek, IInventions inventions, ISkyward skyward, ITidePools tidePools, IHappenings happenings, IIslands islands, IResidents residents, ICivics civics) : IActions
{
    private readonly int tugsToUproot = 3;

    /// <inheritdoc />
    public void Use(ISimContext context, PlayerState player, Cell target)
    {
        if (player.Activity != PlayerActivity.Idle || player.Conversation is not null || player.Held is not { } item)
        {
            return;
        }

        if (player.Flying)
        {
            context.Toast(player.Id, "Land first.");
            return;
        }

        ItemInfo info = context.Catalog.Items[item];
        player.Mounted = false;
        Face(player, target);

        if (item == "rowboat")
        {
            if (player.Afloat)
            {
                boating.Land(context, player, target);
            }
            else
            {
                boating.Launch(context, player, target);
            }

            return;
        }

        // In a boat there is room to fish and to eat, and for little else.
        if (player.Afloat && player.Map != "sea" && !info.IsEdible && !item.StartsWith("rod", StringComparison.Ordinal))
        {
            context.Toast(player.Id, "Row ashore first.");
            return;
        }
        MapState map = context.State.Maps[player.Map];
        bool near = MathF.Abs(target.X + 0.5f - player.X) <= 1.7f && MathF.Abs(target.Y + 0.5f - player.Y) <= 1.9f;

        if (info.IsEdible)
        {
            Eat(context, player, player.Selected);
            return;
        }

        if (context.Catalog.Cards.ContainsKey(item))
        {
            context.Study(player, item);
            return;
        }

        // The helmet is not swung: having it is what lets one dive.
        if (item == "diving_helmet")
        {
            context.Toast(player.Id, "Carry this to the dive raft off Gull Isle to go under.");
            return;
        }

        // Two names have an underscore of their own; the rest add one only for a better make.
        WeaponInfo? armed = context.Catalog.WeaponOf(item);
        string tool = armed is not null ? "sword" : item.Split('_')[0] switch { "watering" => "watering_can", "war" => "war_hammer", "obsidian" => "obsidian_blade", string first => first };
        int tier = item.Length > 2 && item[^2] == '_' && char.IsDigit(item[^1]) ? item[^1] - '0' : 0;

        if (info.Kind == ItemKind.Tool && tool == "rod")
        {
            (int faceX, int faceY) = Ahead(player);
            Cell here = map.Underfoot(player.X, player.Y);

            // A cast reaches a few tiles ahead, over the bank, and nowhere else.
            Cell? water = near && map.GroundAt(target) == Ground.Water
                ? target
                : Enumerable.Range(1, 4).Select(step => new Cell(here.X + (faceX * step), here.Y + (faceY * step))).Cast<Cell?>().FirstOrDefault(cell => map.GroundAt(cell!.Value) == Ground.Water);

            if (water is { } cast)
            {
                fishing.Cast(context, player, cast);
            }

            return;
        }

        if (context.Catalog.WeaponOf(item) is { Class: "bow" or "crossbow" } ranged)
        {
            archery.Loose(context, player, target, ranged);
            return;
        }

        if (context.Catalog.Coatings.FirstOrDefault(coating => coating.Item == item && !coating.IsBomb) is { } coat)
        {
            combat.Smear(context, player, coat);
            return;
        }

        if (context.Catalog.Coatings.FirstOrDefault(coating => coating.Item == item && coating.IsBomb) is { } sphere)
        {
            bombs.Light(context, player, map, target, sphere.Item);
            return;
        }

        // The charm wants no particular tile, only a farmer in want of their own doorstep.
        if (item == "homing_charm")
        {
            GoHome(context, player);
            return;
        }

        if (item == "message_bottle")
        {
            bottles.Open(context, player);
            return;
        }

        // Reading a map wants no particular tile either.
        if (item == "treasure_map")
        {
            hoards.Read(context, player);
            return;
        }

        // Nothing is swung, sown or set down among the tables.
        if (map.Id == "tavern_room")
        {
            return;
        }

        if (item == "bubble_wand")
        {
            pastimes.Bubbles(context, player);
            return;
        }

        if (item == "bark_boat")
        {
            // Set down where aimed, or on the water just ahead.
            (int aheadX, int aheadY) = Ahead(player);
            Cell under = map.Underfoot(player.X, player.Y);
            pastimes.Sail(context, player, map, near && map.GroundAt(target) == Ground.Water ? target : new Cell(under.X + aheadX, under.Y + aheadY));
            return;
        }

        if (item == "toy_ball")
        {
            pets.Throw(context, player, map);
            return;
        }

        // A snowball is thrown at whatever is aimed at, however far.
        if (item is "snowball" or "wet_sand")
        {
            pastimes.Use(context, player, map, target, item, near);
            return;
        }

        if (item is "paper_lantern" or "firework" or "kite")
        {
            night.Use(context, player, map, target, item, near);
            return;
        }

        if (!near)
        {
            return;
        }

        if (item == "stone" && map.ObjectAt(target) is { Kind: ObjectKind.Placed, Item: "cairn" } cairn)
        {
            pastimes.Stack(context, player, map, target, cairn);
            return;
        }

        bool skipping = item == "stone" && map.GroundAt(target) == Ground.Water && map.ObjectAt(target) is null;

        bool panning = item == "gold_pan";

        // One throw, or one swill of the pan, at a time, so that each is watched through.
        if ((skipping || panning) && player.ActSeconds > 0)
        {
            return;
        }

        if (info.Kind != ItemKind.Tool)
        {
            player.Do(PlayerAct.Using, 0.4f);
        }

        if (skipping)
        {
            pastimes.Skip(context, player, map, target);
            return;
        }

        if (panning)
        {
            shoals.Pan(context, player, map, target);
            return;
        }

        // A dye is daubed on something placed that takes a colour, which leaves interacting with it to do what it always does.
        if (map.ObjectAt(target) is { Kind: ObjectKind.Placed } daubed && context.Catalog.Dyeable.Contains(daubed.Item) && context.Catalog.Dyes.Any(dye => dye.Item == item))
        {
            weaving.Colour(context, player, map, target, daubed);
            return;
        }

        switch (info.Kind)
        {
            case ItemKind.Tool:
                Swing(context, player, map, target, tool, tier, armed);
                break;
            case ItemKind.Seed:
                Plant(context, player, map, target, item[..^6]);
                break;
            case ItemKind.Placeable:
            case ItemKind.Painting:
                Place(context, player, map, target, item);
                break;
            case ItemKind.Sapling:
                orchard.Plant(context, player, map, target, item);
                break;
            case ItemKind.Special when item == "fertilizer":
                Fertilize(context, player, map, target);
                break;
            case ItemKind.Special when item == "mulch":
                Mulch(context, player, map, target);
                break;
            case ItemKind.Special when item == "bone_meal":
                Nourish(context, player, map, target);
                break;
            case ItemKind.Special when item is "acorn" or "pinecone":
                orchard.Sow(context, player, map, target, item);
                break;
            case ItemKind.Special when item == "slime_jar" || item.StartsWith("jar_", StringComparison.Ordinal):
                hutch.Use(context, player, target);
                break;
            case ItemKind.Special when item == "bomb":
                bombs.Light(context, player, map, target);
                break;
        }
    }

    /// <inheritdoc />
    public void Answer(ISimContext context, PlayerState player, string said)
        => happenings.Answer(context, player, said);

    /// <inheritdoc />
    public void Interact(ISimContext context, PlayerState player, Cell target)
    {
        if (player.Activity != PlayerActivity.Idle || player.Conversation is not null)
        {
            return;
        }

        if (player.Flying)
        {
            context.Toast(player.Id, "Land first.");
            return;
        }

        MapState map = context.State.Maps[player.Map];
        Face(player, target);

        PlayerState? fallen = context.Active.FirstOrDefault(other => other != player && other.Map == player.Map && other.Activity == PlayerActivity.Downed && MathF.Abs(other.X - player.X) < 2 && MathF.Abs(other.Y - player.Y) < 2);

        if (fallen is not null)
        {
            fallen.Activity = PlayerActivity.Idle;
            fallen.Health = player.Role == "guardian" ? fallen.MaxHealth * 3 / 4 : fallen.MaxHealth / 2;
            fallen.Invulnerable = player.Role == "guardian" ? 5 : 3;
            combat.Revived(context, player, fallen);
            context.Toast(null, $"{player.Name} helped {fallen.Name} up.");
            context.Effect("heart", fallen.Map, fallen.X, fallen.Y - 1.4f);
            return;
        }

        // From a boat only what is in the water can be reached; anything else means stepping ashore.
        if (player.Afloat && map.ObjectAt(target) is { Kind: ObjectKind.Scenery, Item: "merchant_ship" } && MathF.Abs(target.X + 0.5f - player.X) <= 3.2f && MathF.Abs(target.Y + 0.5f - player.Y) <= 3.2f)
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "sea_merchant" });
            return;
        }

        if (player.Afloat && map.ObjectAt(target) is not { Kind: ObjectKind.Forage } && !(map.ObjectAt(target)?.Item is { } potted && context.Catalog.Pots.Contains(potted)))
        {
            boating.Land(context, player, target);
            return;
        }

        // Whoever is hiding comes before whatever they hide behind.
        if (hideAndSeek.Find(context, player, target))
        {
            return;
        }

        // A seat at supper is served before whoever sits in it is talked to.
        if (supper.Serve(context, player, target))
        {
            return;
        }

        if (Greet(context, player, Neighbor(context, player, target, false)) || residents.Meet(context, player, target))
        {
            return;
        }

        if (family.Play(context, player, target) || ranch.Tend(context, player, target) || hutch.Tend(context, player, target))
        {
            return;
        }

        // A friend tagging along comes after everything on the tile, so as never to get in the way.
        VillagerState? along = Neighbor(context, player, target, true);

        if (MathF.Abs(target.X + 0.5f - player.X) > 2f || MathF.Abs(target.Y + 0.5f - player.Y) > 2.2f)
        {
            Greet(context, player, along);
            return;
        }

        if (map.SoilAt(target) is { Crop: { } crop } soil && IsRipe(context, soil))
        {
            Harvest(context, player, map, target, soil, crop);
            return;
        }

        if (bathhouse.Soak(context, player, target))
        {
            return;
        }

        if (settlement.Sign(context, player, map, target))
        {
            return;
        }

        if (map.BuildingAt(target) is not null)
        {
            Enter(context, player, target);
            return;
        }

        if (map.ObjectAt(map.BedAt(target) ?? target) is not { } found)
        {
            if (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target))
            {
                pastimes.Gather(context, player, map, target);
            }

            return;
        }

        switch (found.Kind)
        {
            case ObjectKind.Keepsake:
                keepsakes.Find(context, player, map, target);
                break;
            case ObjectKind.RainbowEnd:
                wonders.Claim(context, player, map, target);
                break;
            case ObjectKind.TidePool:
                tidePools.Peer(context, player, map, target);
                break;
            case ObjectKind.FairyRing:
                context.Read(player, "Fairy Ring", "A ring of toadstools.", "They say it is fond of dancing.");
                break;
            case ObjectKind.Forage:
                map.Objects.Remove(map.Index(target));
                context.Touch(map, target);
                bool twice = (context.State.Villagers["elowen"].Arrived && context.Random.Next(3) == 0) || skills.Lucky(context, player, SkillKind.Foraging, 4)
                    || (player.Perks.Contains("gatherer") && context.Random.Next(4) == 0)
                    || (player.Perks.Contains("wildlarder") && context.Catalog.Gleanings.Any(gleaning => gleaning.Item == found.Item) && context.Random.Next(3) == 0)
                    || (player.ActiveBrew(context.State.Minutes) == BrewKind.Fortune && context.Random.Next(100) < 30)
                    || (map.Id != "reef" && context.State.Overhead == SkyEvent.Rainbow && context.Random.Next(3) == 0)
                    || (context.Fortune(BookEffect.Forage))
                    || context.Chance(player, GearEffect.ForageLuck);
                context.Give(player, found.Item, twice ? 2 : 1);

                if (found.Item == "blackberry")
                {
                    context.State.World.Count("berries", twice ? 2 : 1);
                }

                player.Do(PlayerAct.Gathering, 0.5f, found.Item);
                library.Seek(context, player, "hedgerow");
                library.Seek(context, player, "foragers_primer");
                context.State.World.Count("forage");

                if (context.Catalog.Gleanings.Any(gleaning => gleaning.Item == found.Item))
                {
                    if (context.State.World.Total("gleaned_" + found.Item) == 0)
                    {
                        context.State.World.Count("gleaned_kinds");
                    }

                    context.State.World.Count("gleaned_" + found.Item);
                }

                skills.Practice(context, player, SkillKind.Foraging, 7);

                if (map.GroundAt(target) == Ground.Water)
                {
                    context.State.World.Count("drifted");
                }

                if (found.Item == "pearl")
                {
                    context.State.World.Count("pearls", twice ? 2 : 1);
                }

                if (found.Item == "painted_egg")
                {
                    festivals.Found(context, player);
                }

                context.Sound("pick", map.Id, target.X, target.Y);
                context.Effect(map.GroundAt(target) == Ground.Water ? "splash" : "pluck", map.Id, target.X + 0.5f, target.Y + 0.5f);
                break;
            case ObjectKind.Bed:
                Open(context, player, SimEventKind.OpenBed, target);
                break;
            case ObjectKind.Board:
                context.State.World.Count("board_read");
                Open(context, player, SimEventKind.OpenBoard, target);
                break;
            case ObjectKind.Supplies:
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenSupplies, Player = player.Id, Map = player.Map, X = target.X, Y = target.Y, Text = found.Text ?? "" });
                break;
            case ObjectKind.Figure:
                if (!pastimes.Dress(context, player, map, target, found) && !Share(context, player, target) && !Greet(context, player, along))
                {
                    pets.Tend(context, player, target);
                }

                break;
            case ObjectKind.Scenery when found.Item.StartsWith("relic_", StringComparison.Ordinal):
                inventions.Study(context, player, found.Item["relic_".Length..]);
                break;
            case ObjectKind.Scenery when found.Item == "tavern_counter":
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "juniper" });
                break;
            case ObjectKind.Scenery when found.Item == "war_gong":
                arena.Ring(context, player);
                break;
            case ObjectKind.Scenery when found.Item == "lookout_glass":
                lighthouse.Gaze(context, player);
                break;
            case ObjectKind.Scenery when found.Item == "prize_chest":
                arena.Claim(context, player);
                break;
            case ObjectKind.Tree:
                if (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target))
                {
                    Shake(context, player, map, target, found);
                }

                break;
            case ObjectKind.Bush:
                Pick(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item.IsSeat:
                // Whoever is standing about on a blanket is reached first. A dish in hand is set out on a picnic blanket; anything else sits down.
                if (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target) && !picnics.Lay(context, player, map, target, found))
                {
                    seating.Sit(context, player, map, target);
                }

                break;
            case ObjectKind.Scenery or ObjectKind.Placed when found.Item == "game_table":
                tabletop.Sit(context, player, map, target);
                break;
            case ObjectKind.Scenery when found.Item == "hay_rack":
                ranch.Store(context, player, map.Id);
                break;
            case ObjectKind.Placed when found.Item.IsInstrument:
                recital.Play(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item == "bird_feeder":
                birds.Tend(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item.IsChest:
                found.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, found.Item.ChestPlaces)];
                context.Touch(map, target);
                context.Effect("lid", map.Id, target.X, target.Y);
                Open(context, player, SimEventKind.OpenChest, target);
                break;
            case ObjectKind.FruitTree:
                orchard.Pick(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item == "harvest_golem":
                found.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, 12)];
                context.Touch(map, target);
                Open(context, player, SimEventKind.OpenChest, target);
                break;
            case ObjectKind.Placed when found.Item == "farm_stand":
                found.Contents ??= [.. Enumerable.Repeat<ItemStack?>(null, 12)];
                context.Touch(map, target);
                Open(context, player, SimEventKind.OpenChest, target);
                break;
            case ObjectKind.Placed when context.Catalog.Fixtures.Contains(found.Item):
                context.Use(player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item == "achievement_plaque":
                context.Read(player, context.Catalog.Items[found.Item].Name, $"{context.State.World.Achievements.Count} of {context.Catalog.Achievements.Count} goals met.", $"{context.State.World.Fish.Count} of {context.Catalog.Fish.Count} fish landed.", $"{context.State.World.Collection.Count} finds in the museum.");
                break;
            case ObjectKind.Placed when found.Item == "crop_sign":
                context.Sign(player, map, target);
                break;
            case ObjectKind.Placed when found.Item.IsPedestal:
                if (found.Text is null && player.Held is null)
                {
                    Restyle(context, map, target, found);
                }
                else
                {
                    displays.Show(context, player, map, target, found);
                }

                break;
            case ObjectKind.Placed when found.Item.IsTank:
                displays.Keep(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item == "scarecrow":
                if (!pastimes.Dress(context, player, map, target, found) && !Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target))
                {
                    Restyle(context, map, target, found);
                }

                break;
            // A dye held to a vase colours it, as it does anything else that takes one.
            case ObjectKind.Placed when context.Catalog.Vases.ContainsKey(found.Item) && (weaving.DyeOf(context.Catalog, player.Held) is null || !context.Catalog.Dyeable.Contains(found.Item)):
                florist.Tend(context, player, map, target, found);
                break;
            case ObjectKind.Placed when context.Catalog.Looks.ContainsKey(found.Item):
                if (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target))
                {
                    Restyle(context, map, target, found);

                    if (found.Item == "grandfather_clock")
                    {
                        context.Read(player, context.Catalog.Items[found.Item].Name, $"It is {context.State.Phase.Label.ToLowerInvariant()}. {context.State.World.CalendarNews}");
                    }

                    if (found.Item == "telescope")
                    {
                        context.Read(player, context.Catalog.Items[found.Item].Name, $"Through the glass you read the sky. Tomorrow, {context.State.World.SkyTomorrow.Omen}.", context.State.World.MoonNews);
                    }
                }

                break;
            case ObjectKind.Placed when found.Item == "easel":
                if (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target))
                {
                    easels.Start(context, player, map, target);
                }

                break;
            case ObjectKind.Placed when context.Catalog.Paintings.ContainsKey(found.Item):
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenPainting, Player = player.Id, Text = found.Item });
                break;
            case ObjectKind.Placed when found.Item == "bug_hotel":
                context.Read(player, context.Catalog.Items[found.Item].Name, context.State.Critters.Any(critter => critter.Map == map.Id) ? "Something is rustling inside, and its neighbors are out and about." : "All is quiet inside just now.");
                break;
            case ObjectKind.Placed when found.Item == "signpost":
                Open(context, player, SimEventKind.OpenSign, target);
                break;
            case ObjectKind.Placed when found.Item == "race_post":
                dash.Start(context, player, map, target);
                break;
            case ObjectKind.Placed when found.Item == "waystone":
                Open(context, player, SimEventKind.OpenWaystone, target);
                break;
            case ObjectKind.Scenery when found.Item == "lift_balloon":
                Travel(context, player, "overworld", context.State.MapOf("settlement")!.At("settlement", 59, 31));
                break;
            case ObjectKind.Scenery when found.Item == "ship_berth" || context.Catalog.Islands.Any(island => found.Item == "ship_" + island.Hull):
                context.Show(player, new SimEvent { Kind = SimEventKind.OpenChart, Player = player.Id });
                break;
            case ObjectKind.Scenery when found.Item == "camp_site":
                islands.Raise(context, player, map, target);
                break;
            case ObjectKind.Scenery when found.Item == "ship_wreck":
                Salvage(context, player, target);
                break;
            case ObjectKind.Placed when found.Item == "storm_bell":
                skyward.Ring(context, player);
                break;
            case ObjectKind.Placed when found.Item is "weathervane" or "whale_vane":
                string coming = context.State.World.Forecast switch { Weather.Rain => "rain", Weather.Storm => "a storm", Weather.Snow => "snow", _ => "a clear sky" };
                context.Read(player, context.Catalog.Items[found.Item].Name, $"The vane swings round: {coming} tomorrow. It points to {context.State.World.WindTomorrow.Omen}.");
                break;
            case ObjectKind.Placed when found.Item == "moon_dial":
                context.Read(player, context.Catalog.Items[found.Item].Name, context.State.World.MoonNews);
                break;
            case ObjectKind.Placed when found.Item == "cauldron":
                alchemy.Tend(context, player, map, target, found);
                break;
            case ObjectKind.Placed when context.Catalog.Dyeable.Contains(found.Item):
                // Whoever is standing on a rug is reached before it.
                if (!found.Item.IsWalkThrough || (!Share(context, player, target) && !Greet(context, player, along) && !pets.Tend(context, player, target)))
                {
                    weaving.Colour(context, player, map, target, found);
                }

                break;
            case ObjectKind.Placed when machines.IsMachine(context, found.Item):
                machines.Tend(context, player, map, target, found);
                break;
            case ObjectKind.Placed when found.Item is "workbench" or "joiner_bench" or "furnace" or "campfire" or "stove" or "oven":
            case ObjectKind.Scenery when found.Item == "fireplace":
                if (found.Item is "stove" or "oven" or "campfire")
                {
                    library.Seek(context, player, "cook_notes");
                }

                // Something to toast goes over a fire; otherwise the fire is where things are cooked.
                if (found.Item is not ("campfire" or "fireplace") || !roasting.Start(context, player))
                {
                    context.Show(player, new SimEvent { Kind = SimEventKind.OpenCrafting, Player = player.Id, Map = player.Map, X = target.X, Y = target.Y, Text = found.Item == "fireplace" ? "campfire" : found.Item == "joiner_bench" ? "workbench" : found.Item });
                }

                break;
            case ObjectKind.Obstacle:
                settlement.Clear(context, player, found.Item);
                break;
            case ObjectKind.LadderDown:
                Descend(context, player, map.Id);
                break;
            case ObjectKind.Treasure:
                context.Effect("looted", map.Id, target.X, target.Y);
                Loot(context, player, map, target);
                break;
            case ObjectKind.Urn:
                combat.Smash(context, player, map, target);
                break;
            case ObjectKind.Fixture:
                happenings.Fixture(context, player, map, target, found);
                break;
            default:
                // A pet or a friend standing on a path or beside a lamp is still there to be reached.
                if (!Share(context, player, target) && !Greet(context, player, along))
                {
                    pets.Tend(context, player, target);
                }

                break;
        }
    }

    /// <inheritdoc />
    public void Eat(ISimContext context, PlayerState player, int slot)
    {
        if (slot < 0 || slot >= player.Inventory.Count || player.Inventory[slot] is not { } stack || !context.Catalog.Items[stack.Item].IsEdible)
        {
            return;
        }

        ItemInfo info = context.Catalog.Items[stack.Item];

        if (!eating.Wants(context, player, info))
        {
            context.Toast(player.Id, eating.Keeps(player, info) ? "Your meal stays." : "You are already full.");
            return;
        }

        stack.Count--;

        if (stack.Count == 0)
        {
            player.Inventory[slot] = null;
        }

        eating.Swallow(context, player, info);
    }

    /// <inheritdoc />
    public void Descend(ISimContext context, PlayerState player, string from)
    {
        if (!from.IsVault)
        {
            string below = from.IsBarrow ? $"barrow{from.FloorNumber + 1}" : $"mine{from.FloorNumber + 1}";

            // The way into each deep stratum is shut until the one who knows the rock has cleared it.
            if (context.Catalog.Obstacles.FirstOrDefault(shaft => shaft.Area == below) is { } shut && !context.State.World.Cleared.Contains(shut.Id))
            {
                settlement.Clear(context, player, shut.Id);

                if (!context.State.World.Cleared.Contains(shut.Id))
                {
                    return;
                }
            }

            library.Seek(context, player, "lamp");
            Travel(context, player, below, null);
            return;
        }

        WorldFacts world = context.State.World;

        if (from.FloorNumber == 3 && !world.Works.Contains("drill"))
        {
            context.Toast(player.Id, "A fall of old masonry chokes the stair. Nothing short of a steam drill will shift it.");
        }
        else if (from.FloorNumber == 6 && !world.Works.Contains("pump"))
        {
            context.Toast(player.Id, "Black water stands to the top of the stair. A great pump could drain it.");
        }
        else
        {
            Travel(context, player, $"vault{from.FloorNumber + 1}", null);
        }
    }

    /// <inheritdoc />
    public void Travel(ISimContext context, PlayerState player, string map, Cell? cell)
    {
        player.Visiting = null;

        // A shortcut would make nothing of a course, even one that ends on the same map.
        if (player.Dash is not null)
        {
            player.Dash = null;
            context.Toast(player.Id, "The run is off.");
        }

        if (map == "mine")
        {
            int checkpoint = context.State.World.Total("depth") / 5 * 5;
            map = $"mine{Math.Max(1, checkpoint)}";
            cell = null;
        }
        else if (map == "barrow")
        {
            map = context.State.World.Total("barrow_depth") >= 5 ? "barrow5" : "barrow1";
            cell = null;
        }
        else if (map == "vault")
        {
            int reached = context.State.World.Total("vault_depth");
            map = reached >= 7 ? "vault7" : reached >= 4 ? "vault4" : "vault1";
            cell = null;
        }

        // A line in the water, a seat or a soak is left behind along with the place.
        if (player.Activity is PlayerActivity.Casting or PlayerActivity.Reeling or PlayerActivity.Sitting or PlayerActivity.Soaking)
        {
            player.Activity = PlayerActivity.Idle;
            player.Hooked = null;
            player.Seat = null;
        }

        MapState target = Map(context, map);
        Cell arrive = cell ?? target.Places["spawn"];
        string from = player.Map;
        player.Map = map;
        player.X = arrive.X + 0.5f;
        player.Y = arrive.Y + 0.6f;
        player.Moving = false;
        context.Sound("door", map, player.X, player.Y);

        // The horse waits outside, and the boat at the water. A walking engine will go down a dungeon stair.
        player.Mounted &= !target.IsIndoors || (player.Driving == "strider" && target.Id.IsUnderground);
        player.Afloat = false;

        if (map == "sea")
        {
            boating.Board(context, player);
        }

        if (map.IsBarrow)
        {
            int floor = map.FloorNumber;

            if (floor > context.State.World.Total("barrow_depth"))
            {
                context.State.World.Count("barrow_depth", floor - context.State.World.Total("barrow_depth"));
            }

            string within = context.State.Enemies.Any(enemy => enemy.Map == map && enemy.Kind == "barrow_king") ? ": the Barrow King stirs" : "";
            context.Toast(player.Id, $"Barrow floor {floor}{within}{happenings.Sight(context, context.State.Maps[map])}");
        }
        else if (map.IsVault)
        {
            int floor = map.FloorNumber;

            if (floor > context.State.World.Total("vault_depth"))
            {
                context.State.World.Count("vault_depth", floor - context.State.World.Total("vault_depth"));
            }

            string sight = context.State.Enemies.Any(enemy => enemy.Map == map && enemy.Kind == "brass_colossus") ? ": something vast is walking"
                : context.Catalog.Studies.Any(study => study.Floor == floor && !context.State.World.Studies.Contains(study.Id)) ? ": an old machine stands here, waiting to be sketched"
                : "";
            context.Toast(player.Id, $"Undervault floor {floor}{sight}{happenings.Sight(context, context.State.Maps[map])}");
        }
        else if (map.IsMine)
        {
            int floor = map.FloorNumber;

            if (floor > context.State.World.Total("depth"))
            {
                context.State.World.Count("depth", floor - context.State.World.Total("depth"));
            }

            string sight = target.Theme switch
            {
                "grotto" => ": a mushroom grotto",
                "crystal" => ": a crystal hollow",
                "fossil" => ": an old fossil bed",
                "flooded" => ": a flooded gallery",
                "clockwork" => ": the Aurel's clockwork breaks through the rock",
                "infested" when context.State.Enemies.Any(enemy => enemy.Map == map) => ": it is crawling! Clear it out",
                _ when context.Catalog.Depths.LastOrDefault(depth => floor >= depth.From) is { } stratum => $": {stratum.Name}, {stratum.Sight}",
                _ => "",
            };
            context.Toast(player.Id, $"Mine floor {floor}{sight}{happenings.Sight(context, context.State.Maps[map])}");
        }
        else if (map == "sea")
        {
            context.Toast(player.Id, "The open sea");
        }
        else if (context.Catalog.Islands.Any(island => island.Id == map))
        {
            islands.Arrived(context, player, target, from);
        }
        else if (target.AreaAt(arrive) == "volcano")
        {
            context.Toast(player.Id, "Lava bars the way. A watering can will quench it to stone until it flows back overnight.");
        }

        if (context.State.Enemies.Any(enemy => enemy.Map == map && enemy.Champion))
        {
            context.Toast(player.Id, "A champion prowls here.");
        }
    }

    /// <inheritdoc />
    public MapState Map(ISimContext context, string id)
    {
        if (context.State.Maps.TryGetValue(id, out MapState? known))
        {
            return known;
        }

        MapState made;

        if (id.IsBarrow)
        {
            made = Barrow(context, id.FloorNumber);
        }
        else if (id.IsVault)
        {
            made = Vault(context, id.FloorNumber);
        }
        else if (id.IsMine)
        {
            int floor = int.Parse(id[4..]);
            // The same world lays out the same floor on the same day, however often the game is restarted.
            made = generator.Mine(floor, unchecked((context.State.World.Seed * 7919) + (context.State.World.Day * 104729) + (floor * 1299709)));
            string[] kinds = Roster(context, floor, made.Theme);

            int monsters = Math.Min(floor < 20 ? 8 : 10, 2 + (floor / 2));

            if (made.Theme == "infested")
            {
                Infest(context, made, kinds, monsters + 5);
            }
            else
            {
                for (int count = 0; count < monsters; count++)
                {
                    combat.Scatter(context, kinds[context.Random.Next(kinds.Length)], made, 1);
                }

                if (made.Theme == "clockwork")
                {
                    combat.Scatter(context, "cog_beetle", made, 3);
                }

                // Never on a floor that has to be cleared, where one more chest to find would shut the way down.
                if (floor >= 4 && context.Random.Next(4) == 0 && Open(made).ToList() is { Count: > 0 } corners)
                {
                    combat.Ambush(context, made, corners[context.Random.Next(corners.Count)]);
                }
            }

            int looted = context.State.World.Total($"looted_{floor}");

            if (looted > 0 && context.State.World.Day - looted < 7)
            {
                foreach (int chest in made.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => pair.Key).ToList())
                {
                    made.Objects.Remove(chest);
                }
            }

            // A wyrm lairs on every fifteenth floor, and a fallen one is only replaced a week later.
            int felled = context.State.World.Total($"wyrm_day_{floor}");

            if (floor % 15 == 0 && (felled == 0 || context.State.World.Day - felled >= 7))
            {
                combat.Spawn(context, "wyrm", made, new Cell(15, 7));
            }

            // Below floor 10 everything there grows a little tougher and hits a little harder with each floor, so the depths keep their teeth.
            int depth = Math.Max(0, floor - 10);

            foreach (EnemyState native in context.State.Enemies.Where(enemy => enemy.Map == made.Id))
            {
                native.Health = native.Health * (100 + (3 * depth)) / 100;
                native.Vigor = native.Health;
                native.Fierce += 2 * depth;
            }

            if (floor >= 3)
            {
                combat.Crown(context, made);
            }

            islands.Guard(context, made);
        }
        else if (id is "coop" or "barn")
        {
            made = ranch.Shelter(context, id);
        }
        else if (id == "skyholm")
        {
            made = generator.Skyholm(context.State.World.Seed);
            combat.Scatter(context, "gustling", made, 4);
            combat.Scatter(context, "weathercock", made, 2);
        }
        else if (id == "sea")
        {
            made = islands.MakeSea(context);
        }
        else if (id is "delta" or "fjord")
        {
            made = id == "delta" ? generator.Delta(context.State.World.Seed) : generator.Fjord(context.State.World.Seed);
        }
        else if (context.Catalog.Islands.FirstOrDefault(island => island.Id == id) is { } island)
        {
            made = islands.Make(context, island);
        }
        else if (id == "greenhouse")
        {
            BuildingState building = context.State.MapOf("settlement")!.Buildings.First(known => known.Id == id);
            made = generator.Greenhouse(new Cell(building.Door.X, building.Door.Y + 1));
        }
        else if (id == "home")
        {
            Cell door = generator.DoorOf("player");
            made = generator.Interior(id, context.State.World.HomeTier, new Cell(door.X, door.Y + 1));
        }
        else
        {
            string owner = id["house_".Length..];
            Cell door = generator.DoorOf(context.State.World, owner);
            made = generator.Interior(id, context.State.Villagers[owner].HomeTier, new Cell(door.X, door.Y + 1));

            if (!made.Tent)
            {
                generator.Furnish(made, context.Catalog.Villager(owner)!.Furniture, _ => true);
            }
        }

        context.State.Maps[id] = made;

        if (id.IsUnderground)
        {
            happenings.Delve(context, made);
        }

        context.Touch(made);
        return made;
    }

    // A floor of the Undervault is laid out for the day too, and its automatons are at their rounds again.
    private MapState Vault(ISimContext context, int floor)
    {
        MapState made = generator.Vault(floor, unchecked((context.State.World.Seed * 7919) + (context.State.World.Day * 104729) + (floor * 1299709) + 9973));
        int looted = context.State.World.Total($"looted_vault_{floor}");

        if (looted > 0 && context.State.World.Day - looted < 7)
        {
            foreach (int chest in made.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => pair.Key).ToList())
            {
                made.Objects.Remove(chest);
            }
        }

        if (floor < 10)
        {
            string[] kinds = floor < 3 ? ["cog_beetle"] : floor < 4 ? ["cog_beetle", "brass_sentry"] : ["cog_beetle", "brass_sentry", "boiler_sprite"];
            Infest(context, made, kinds, Math.Min(9, 3 + (floor / 2)));
            combat.Crown(context, made);
            return made;
        }

        // The colossus is wound again a week after it is stilled.
        int felled = context.State.World.Total("colossus_day");

        if (felled == 0 || context.State.World.Day - felled >= 7)
        {
            combat.Spawn(context, "brass_colossus", made, made.Places["core"]);
            combat.Spawn(context, "cog_beetle", made, new Cell(12, 9));
            combat.Spawn(context, "cog_beetle", made, new Cell(23, 9));
        }

        return made;
    }

    // A barrow floor is laid out for the day as a mine floor is, with its own dead.
    private MapState Barrow(ISimContext context, int floor)
    {
        MapState made = generator.Barrow(floor, unchecked((context.State.World.Seed * 7919) + (context.State.World.Day * 104729) + (floor * 1299709) + 5557));
        int looted = context.State.World.Total($"looted_barrow_{floor}");

        if (looted > 0 && context.State.World.Day - looted < 7)
        {
            foreach (int chest in made.Objects.Where(pair => pair.Value.Kind == ObjectKind.Treasure).Select(pair => pair.Key).ToList())
            {
                made.Objects.Remove(chest);
            }
        }

        if (floor < 10)
        {
            string[] kinds = floor < 4 ? ["mummy", "scarab_swarm"] : ["mummy", "scarab_swarm", "urn_spirit"];
            Infest(context, made, kinds, Math.Min(9, 3 + (floor / 2)));
            combat.Crown(context, made);
            return made;
        }

        // The king rises again a week after he is laid to rest.
        int felled = context.State.World.Total("barrow_king_day");

        if (felled == 0 || context.State.World.Day - felled >= 7)
        {
            combat.Spawn(context, "barrow_king", made, made.Places["throne"]);
            combat.Spawn(context, "scarab_swarm", made, new Cell(8, 7));
            combat.Spawn(context, "scarab_swarm", made, new Cell(23, 7));
        }

        return made;
    }

    /// <inheritdoc />
    public void Enter(ISimContext context, PlayerState player, Cell door)
    {
        // The dive raft is boarded from the side, off either row of the pier.
        if (context.State.Maps[player.Map].BuildingAt(door) is not { } building || (door.Y < building.Y + building.Height - 1 && building.Id != "dive_raft"))
        {
            return;
        }

        if (civics.Visit(context, player, building))
        {
            return;
        }

        if (building.Id == "home")
        {
            Travel(context, player, "home", null);
        }
        else if (building.Id.StartsWith("house_", StringComparison.Ordinal))
        {
            string owner = building.Id["house_".Length..];

            // A villager's door is open to friends, and to anyone before the evening.
            if (context.State.Phase != DayPhase.Evening || player.Relationship(owner).Hearts >= 4)
            {
                Travel(context, player, building.Id, null);
            }
            else
            {
                context.Toast(player.Id, $"{context.Catalog.Villager(owner)!.Name}'s door is shut for the night.");
            }
        }
        else if (building.Id == "greenhouse")
        {
            Travel(context, player, "greenhouse", null);
        }
        else if (building.Id == "dive_raft")
        {
            if (player.Inventory.CountOf("diving_helmet") > 0)
            {
                context.Sound("splash", player.Map, player.X, player.Y);
                Travel(context, player, "reef", null);
                // The diver is under before the splash is heard up there, so they are played it too.
                context.Events.Add(new SimEvent { Kind = SimEventKind.Sound, Player = player.Id, Text = "splash" });
            }
            else
            {
                context.Toast(player.Id, "The water is deep here. With a diving helmet, which Finn knows how to make, you could go down.");
            }
        }
        else if (building.Id == "barrow")
        {
            if (context.State.World.Cleared.Contains("barrowdoor"))
            {
                Travel(context, player, "barrow", null);
            }
            else
            {
                context.Toast(player.Id, "The barrow's door is sealed.");
            }
        }
        else if (building.Id == "vault_gate")
        {
            if (context.State.World.Cleared.Contains("vaultdoor"))
            {
                Travel(context, player, "vault", null);
            }
            else
            {
                context.Toast(player.Id, "A great brass hatch, seized fast. Something under it is ticking.");
            }
        }
        else if (building.Id == "workshop")
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.OpenWorkshop, Player = player.Id });
        }
        else if (building.Id == "work_lift")
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenLift, Player = player.Id });
        }
        else if (building.Id == "work_harbor")
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenChart, Player = player.Id });
        }
        else if (building.Id == "work_airship")
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenVoyage, Player = player.Id });
        }
        else if (context.Catalog.Works.FirstOrDefault(work => building.Id == "work_" + work.Id) is { } standing)
        {
            context.Toast(player.Id, $"{standing.Name}. {standing.Boon}");
        }
        else if (building.Id == "arena_gate")
        {
            if (context.State.Villagers["sable"].Arrived)
            {
                Travel(context, player, "arena", null);
                Brief(context, player);
            }
            else
            {
                context.Toast(player.Id, "The gate is barred. A warden living here would know how to open it.");
            }
        }
        else if (building.Id == "bathhouse")
        {
            bathhouse.Visit(context, player);
        }
        else if (building.Id == "lighthouse")
        {
            lighthouse.Tend(context, player);
        }
        else if (building.Id == "shrine")
        {
            context.Events.Add(new SimEvent { Kind = SimEventKind.OpenShrine, Player = player.Id });
        }
        else if (building.Id == "merchant")
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "merchant" });
        }
        else if (building.Id == "visitor")
        {
            Visit(context, player, building);
        }
        else if (building.Id == "caravan")
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "caravan" });
        }
        else if (building.Id == "well")
        {
            Wish(context, player);
        }
        else if (building.Id == "hot_spring")
        {
            Bathe(context, player);
        }
        else if (building.Id is "coop" or "barn")
        {
            // Hay in hand goes straight into the store from the step; anything else goes in.
            if (player.Held == "hay")
            {
                ranch.Store(context, player, building.Id);
            }
            else
            {
                Travel(context, player, building.Id, null);
            }
        }
        else if (building.Id == "hutch")
        {
            hutch.Visit(context, player);
        }
        else if (building.Id == "tavern" && context.State.Supper.Running)
        {
            Travel(context, player, "tavern_room", null);
        }
        else if (building.Id == "tavern" && context.State.Villagers["juniper"].Arrived)
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "juniper" });
        }
    }

    // Sable says where things stand to whoever comes through the gate.
    private void Brief(ISimContext context, PlayerState player)
    {
        int best = context.State.World.Total("arena_best");
        string record = best > 0 ? $"The best so far is wave {best}, by {context.State.Arena.Champions}." : "Nobody has won a wave yet.";
        string now = context.State.Arena.Running ? "A bout is on: join in!" : "Strike the gong to begin.";
        context.Toast(player.Id, $"Sable: \"{now} {record}\"");
    }

    // A wanderer's cart: hand over what they want once a day for what they give, or look at their stock.
    private void Visit(ISimContext context, PlayerState player, BuildingState cart)
    {
        WorldFacts world = context.State.World;
        string id = cart.Sprite["visitor_".Length..];

        if (context.Catalog.Visitors.FirstOrDefault(known => known.Id == id) is not { } visitor)
        {
            context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "merchant" });
            return;
        }

        string key = "visited_" + id;
        (string? words, bool traded) = context.Wayfare(player, visitor);

        if (traded)
        {
            context.Toast(player.Id, words!);
            return;
        }

        if (world.Total(key) != world.Day && player.Held == visitor.Wants && player.Inventory.CountOf(visitor.Wants) >= visitor.WantsCount)
        {
            player.Inventory.Remove(visitor.Wants, visitor.WantsCount);
            world.Totals[key] = world.Day;
            world.Count("visitor_gifts");
            context.Give(player, visitor.Gives, visitor.GivesCount);
            context.Toast(player.Id, visitor.Thanks);
            return;
        }

        context.Toast(player.Id, words ?? visitor.Greeting);
        context.Show(player, new SimEvent { Kind = SimEventKind.OpenShop, Player = player.Id, Text = "merchant" });
    }

    // A coin in the well, once a day: mostly it brings a little luck that lasts until bed.
    private void Wish(ISimContext context, PlayerState player)
    {
        WorldFacts world = context.State.World;
        int toll = 50;

        if (player.Wished == world.Day)
        {
            context.Toast(player.Id, "One wish a day is all the well will hear.");
            return;
        }

        if (world.Money < toll)
        {
            context.Toast(player.Id, $"A wish costs {toll}g.");
            return;
        }

        world.Money -= toll;
        player.Wished = world.Day;
        world.Count("wishes");
        context.Sound("water", player.Map, player.X, player.Y);
        context.Effect("splash", player.Map, player.X, player.Y - 1.2f);
        int roll = context.Random.Next(20);

        if (roll < 12)
        {
            (BuffKind buff, string words) = (roll % 4) switch
            {
                0 => (BuffKind.Speed, "Your feet feel light."),
                1 => (BuffKind.Might, "Your arms feel strong."),
                2 => (BuffKind.Angler, "You feel the fish will be kind."),
                _ => (BuffKind.Miner, "You feel the rocks will be soft."),
            };
            player.Feed(buff, 1);
            context.Toast(player.Id, words);
        }
        else if (roll < 14)
        {
            string gem = context.Random.Next(2) == 0 ? "amethyst" : "topaz";
            context.Give(player, gem);
            context.Toast(player.Id, $"Something glints in the bucket: {context.Catalog.Items[gem].Name}.");
        }
        else
        {
            context.Toast(player.Id, "The coin sinks without a word.");
        }
    }

    // One long soak a day puts a farmer right again.
    private void Bathe(ISimContext context, PlayerState player)
    {
        if (player.Bathed == context.State.World.Day)
        {
            context.Toast(player.Id, "You have soaked long enough for one day.");
            return;
        }

        player.Bathed = context.State.World.Day;
        player.Health = player.MaxHealth;
        player.Mounted = false;
        context.Toast(player.Id, "The hot water soaks every ache away.");
        context.Sound("splash", player.Map, player.X, player.Y);
        context.Effect("heart", player.Map, player.X, player.Y - 1.4f);
    }

    // Monsters are only put where a farmer can get to them, well away from the way in, or a floor could never be cleared.
    private IEnumerable<Cell> Open(MapState map)
    {
        Cell entrance = map.Places["spawn"];
        HashSet<Cell> reached = [entrance];
        Queue<Cell> next = new([entrance]);

        while (next.TryDequeue(out Cell cell))
        {
            foreach (Cell side in (Cell[])[new(cell.X - 1, cell.Y), new(cell.X + 1, cell.Y), new(cell.X, cell.Y - 1), new(cell.X, cell.Y + 1)])
            {
                if (map.GroundAt(side) is Ground.Cave or Ground.Sandstone or Ground.Plating && !(map.ObjectAt(side) is { Kind: ObjectKind.Urn or ObjectKind.Scenery }) && reached.Add(side))
                {
                    next.Enqueue(side);
                }
            }
        }

        return reached.Where(cell => !map.IsBlocked(cell) && Math.Abs(cell.X - entrance.X) + Math.Abs(cell.Y - entrance.Y) >= 8).OrderBy(cell => map.Index(cell));
    }

    private string[] Roster(ISimContext context, int floor, string theme)
        => floor >= 20
            ? [.. context.Catalog.Depths.Last(depth => floor >= depth.From).Beasts]
            : [.. context.Catalog.MineTiers.Where(tier => floor >= tier.FromFloor && floor <= tier.ToFloor && (tier.Theme is null || tier.Theme == theme)).SelectMany(tier => tier.Kinds.SelectMany(kind => Enumerable.Repeat(kind.Key, kind.Value)))];

    private void Infest(ISimContext context, MapState map, IReadOnlyList<string> kinds, int count)
    {
        List<Cell> open = [.. Open(map)];

        for (; count > 0 && open.Count > 0; count--)
        {
            int pick = context.Random.Next(open.Count);
            combat.Spawn(context, kinds[context.Random.Next(kinds.Count)], map, open[pick]);
            open.RemoveAt(pick);
        }
    }

    private void GoHome(ISimContext context, PlayerState player)
    {
        Cell door = generator.DoorOf("player");
        Cell step = new(door.X, door.Y + 1);

        if (context.State.AreaOf(player) == "settlement" && MathF.Abs(player.X - step.X - 0.5f) < 2 && MathF.Abs(player.Y - step.Y - 0.6f) < 2)
        {
            context.Toast(player.Id, "You are already on your doorstep.");
            return;
        }

        player.Inventory.Remove("homing_charm");
        context.Effect("heart", player.Map, player.X, player.Y - 1f);
        Travel(context, player, context.State.MapOf("settlement")!.Id, step);
    }

    private (int X, int Y) Ahead(PlayerState player)
        => player.Facing switch { Direction.Left => (-1, 0), Direction.Right => (1, 0), Direction.Up => (0, -1), _ => (0, 1) };

    private void Face(PlayerState player, Cell target)
    {
        float dx = target.X + 0.5f - player.X;
        float dy = target.Y + 0.5f - (player.Y - 0.2f);

        if (MathF.Abs(dx) > 0.4f || MathF.Abs(dy) > 0.4f)
        {
            player.Facing = MathF.Abs(dx) > MathF.Abs(dy) ? (dx < 0 ? Direction.Left : Direction.Right) : (dy < 0 ? Direction.Up : Direction.Down);
        }
    }

    private void Open(ISimContext context, PlayerState player, SimEventKind kind, Cell cell)
        => context.Show(player, new SimEvent { Kind = kind, Player = player.Id, Map = player.Map, X = cell.X, Y = cell.Y });

    /// <inheritdoc />
    public bool Farm(ISimContext context, PlayerState player, MapState map, Cell cell)
    {
        string held = player.Held ?? "";
        bool sowing = held.EndsWith("_seeds", StringComparison.Ordinal) && context.Catalog.Crops.ContainsKey(held[..^6]);
        bool breaking = sowing || held == "hoe" || held.StartsWith("hoe_", StringComparison.Ordinal);
        bool worked = false;
        PlayerAct act = player.Act;
        float actSeconds = player.ActSeconds;

        if (map.ObjectAt(cell) is { Kind: ObjectKind.Weed } weed)
        {
            if (!breaking || map.AreaAt(cell) is not ("settlement" or "greenhouse"))
            {
                return false;
            }

            if (weed.Item == "tall_grass")
            {
                Tuft(context, player, map, cell);
            }
            else
            {
                Break(context, map, cell, "weed_cut");
                Cut(context, "fiber", map, cell.X + 0.5f, cell.Y + 0.7f);
            }

            return true;
        }

        if (map.SoilAt(cell) is { Crop: { } ripe } bearing && IsRipe(context, bearing) && player.Inventory.HasRoom(context.Catalog.Items[ripe]))
        {
            Harvest(context, player, map, cell, bearing, ripe);
            // The driver's hands stay on the levers.
            (player.Act, player.ActSeconds) = (act, actSeconds);
            worked = true;
        }

        if (breaking && map.SoilAt(cell) is null)
        {
            Till(context, player, map, cell, 0);
            worked |= map.SoilAt(cell) is not null;
        }

        if (map.SoilAt(cell) is not { } soil)
        {
            return worked;
        }

        if (sowing && soil.Crop is null && map.ObjectAt(cell) is null
            && (map.Id == "greenhouse" || context.State.World.Heated || context.Catalog.Crops[held[..^6]].Seasons.Contains(context.State.World.Season)))
        {
            Plant(context, player, map, cell, held[..^6]);
            worked = true;
        }

        if (held == "fertilizer" && !soil.Fertilized)
        {
            Fertilize(context, player, map, cell);
            worked = true;
        }

        if (!soil.Watered)
        {
            soil.Watered = true;
            context.Touch(map, cell);
            context.Effect("splash", map.Id, cell.X + 0.5f, cell.Y + 0.5f);
            worked = true;
        }

        return worked;
    }

    /// <inheritdoc />
    public bool Clear(ISimContext context, PlayerState player, MapState map, Cell cell)
    {
        if (map.ObjectAt(cell) is not { } found)
        {
            return false;
        }

        switch (found.Kind)
        {
            case ObjectKind.Rock or ObjectKind.Ore:
                Mine(context, player, map, cell, found, 2);
                return true;
            case ObjectKind.Stump or ObjectKind.Bush:
            case ObjectKind.Tree when player.Held is { } held && (held == "axe" || held.StartsWith("axe_", StringComparison.Ordinal)):
                Chop(context, player, map, cell, found, 2);
                return true;
            case ObjectKind.Weed when found.Item == "tall_grass":
                Tuft(context, player, map, cell);
                return true;
            case ObjectKind.Weed:
                Break(context, map, cell, "weed_cut");
                Cut(context, found.Item == "kelp" ? "kelp" : "fiber", map, cell.X + 0.5f, cell.Y + 0.7f);
                return true;
            case ObjectKind.Urn:
                combat.Smash(context, player, map, cell);
                return true;
            default:
                return false;
        }
    }

    private bool IsRipe(ISimContext context, SoilState soil)
    {
        CropInfo crop = context.Catalog.Crops[soil.Crop!];
        return soil.Ripe(crop);
    }

    private void Harvest(ISimContext context, PlayerState player, MapState map, Cell target, SoilState soil, string crop)
    {
        if (!player.Inventory.HasRoom(context.Catalog.Items[crop]))
        {
            context.Toast(player.Id, "Your pack is full.");
            return;
        }

        bool twice = skills.Lucky(context, player, SkillKind.Farming, 3) || (player.Perks.Contains("grower") && context.Random.Next(100) < 15)
            || (player.Perks.Contains("seedbank") && context.Random.Next(100) < 10) || (context.Fortune(BookEffect.Harvest)) || context.Chance(player, GearEffect.HarvestLuck);
        library.Seek(context, player, "farmers");
        library.Seek(context, player, "heirloom_ledger");
        context.Give(player, crop, twice ? 2 : 1);
        player.Do(PlayerAct.Gathering, 0.5f, crop);
        context.State.World.Count("harvest");
        context.State.World.Count("harvested_" + crop);

        if (context.Catalog.Crops[crop].Heirloom)
        {
            context.State.World.Count("heirlooms");
        }

        context.Deed(player, "harvest");

        if (context.State.World.Total("harvested_" + crop) == 1)
        {
            context.State.World.Count("crop_kinds");
        }

        skills.Practice(context, player, SkillKind.Farming, 8);

        // A cross-bred flower has no seed to save.
        if ((player.Perks.Contains("seedsaver") && context.Catalog.Crops[crop].HasSeed && context.Random.Next(100) < 20) || (context.Catalog.Crops[crop].HasSeed && context.Chance(player, GearEffect.SeedLuck) || context.Fortune(BookEffect.Seeds)))
        {
            context.Give(player, crop + "_seeds");
        }

        context.Sound("pick", map.Id, target.X, target.Y);
        context.Effect("harvest", map.Id, target.X + 0.5f, target.Y + 0.4f);

        if (context.Catalog.Crops[crop].Regrow > 0)
        {
            soil.Harvested = true;
            soil.Days = 0;
        }
        else
        {
            soil.Crop = null;
            soil.Days = 0;
            soil.Fertilized = false;
            soil.Mulched = false;
            soil.Fed = false;
        }

        context.Touch(map, target);
    }

    // An old wreck gives up a little something once a week.
    private void Salvage(ISimContext context, PlayerState player, Cell target)
    {
        target = context.State.Maps[player.Map].Anchor(target);
        string key = $"wreck_{target.X}_{target.Y}";
        int taken = context.State.World.Total(key);

        if (taken != 0 && context.State.World.Day - taken < 7)
        {
            context.Toast(player.Id, "Picked clean.");
            return;
        }

        context.State.World.Count(key, context.State.World.Day - taken);
        string[] finds = ["doubloon", "rope", "iron_bar", "pearl", "gold_bar"];
        string item = finds[context.Random.Next(finds.Length)];
        context.Give(player, item, 2);
        context.Toast(player.Id, $"Salvaged {context.Catalog.Items[item].Name}");
        context.Sound("catch", player.Map, target.X, target.Y);
    }

    private void Loot(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        // The king's own chest is marked by its age, so that no other chest left in his hall passes for it.
        bool kings = map.ObjectAt(target)?.Age == 1;
        bool stray = map.ObjectAt(target)?.Age == 2;
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        library.Seek(context, player, "rest");

        // A dungeon floor is laid out afresh each day, so its chest is only filled again a week later.
        if (context.Catalog.Islands.Any(island => island.Id == map.Id) || map.Id == "sea")
        {
            context.State.World.Count($"looted_{map.Id}", context.State.World.Day - context.State.World.Total($"looted_{map.Id}"));
            context.State.World.Count("island_chests");
        }

        if (map.Id.IsUnderground && !stray)
        {
            string looted = (map.Id.IsBarrow ? "looted_barrow_" : map.Id.IsVault ? "looted_vault_" : "looted_") + map.Id.FloorNumber;
            context.State.World.Count(looted, context.State.World.Day - context.State.World.Total(looted));
        }

        // The barrow's chests hold what was buried with its dead, and the king's is the richest.
        string[] finds = kings ? ["diamond"] : map.Id.IsVault ? (map.Id.FloorNumber > 6 ? ["aether_cell", "logic_drum"] : ["pressure_valve", "piston_rod", "brass_bar"]) : map.Id.IsBarrow ? ["gold_bar", "emerald", "ruby", "spirit_ash", "vigor_tonic"] : map.Id == "reef" && !stray ? ["pearl", "doubloon", "gold_bar"] : map.Id == "volcano" && !stray ? ["fire_opal", "diamond", "gold_bar"] : map.Id == "skyholm" && !stray ? ["skystone", "diamond", "gold_bar"] : map.Id == "sea" ? ["doubloon", "gold_bar", "pearl", "diamond"] : context.Catalog.Islands.FirstOrDefault(island => island.Id == map.Id) is { } wild ? (string[])[.. wild.Loot, "gold_bar"] : map.Id.IsMine && map.Id.FloorNumber >= 20 ? ["mythril_ore", "mythril_ore", "diamond", "gold_bar"] : ["gold_bar", "crystal", "iron_bar", "pumpkin_pie", "vigor_tonic"];
        string item = finds[context.Random.Next(finds.Length)];
        int money = kings ? context.Random.Next(600, 1000) : context.Random.Next(100, 400);
        context.State.World.Money += money;
        context.Give(player, item, 2);
        context.Fold(player, kings ? 40 : 12);

        if (item == "pearl")
        {
            context.State.World.Count("pearls", 2);
        }

        context.Toast(null, $"{player.Name} opened a chest: {money}g and {context.Catalog.Items[item].Name}!");
        context.Sound("catch", map.Id, target.X, target.Y);
        pages.Find(context, player, 100);
    }

    // The spear reaches far in a line; the hammer hits everything around, slowly and at a cost.
    private void Fight(ISimContext context, PlayerState player, string weapon, int tier, WeaponInfo? armed = null)
    {
        int might = player.ActiveBrew(context.State.Minutes) == BrewKind.Ogre ? 12 : player.Might();
        int ring = (player.Ring == "ruby_ring" ? 5 : 0) + context.Bonus(player, GearEffect.Might);
        int perk = player.Perks.Contains("fighter") ? 6 : 0;
        int skill = player.Level(SkillKind.Combat) + might + ring + perk;

        // Afloat on the open sea the blow is a broadside, which grows with every refit of the ship.
        if (player.Afloat && player.Map == "sea")
        {
            int level = context.State.World.Total("ship_level");
            context.Sound("blast", player.Map, player.X, player.Y);
            context.Effect("blast", player.Map, player.X + ((player.Facing == Direction.Left ? -1 : player.Facing == Direction.Right ? 1 : 0) * 2.5f), player.Y + ((player.Facing == Direction.Up ? -1 : player.Facing == Direction.Down ? 1 : 0) * 2.5f));
            combat.Strike(context, player, player.Blow(22 + (10 * level) + (skill / 2)), 5.5f, 0.5f);
            return;
        }

        if (armed is not null)
        {
            combat.Wield(context, player, armed);
            return;
        }

        (int power, float reach, float spread) = weapon switch
        {
            "spear" => (14 + skill, 2.9f, 0.85f),
            "war_hammer" => (30 + skill, 2.1f, -1f),
            "khopesh" => (34 + skill, 2.1f, 0f),
            "gladius" => (38 + skill, 2.2f, -0.2f),
            "obsidian_blade" => (44 + skill, 2f, 0.2f),
            _ => (8 + (tier * 7) + skill, 1.8f, 0.35f),
        };
        combat.Strike(context, player, player.Blow(player.Enchanted("keen") ? power * 6 / 5 : power), reach, spread);
    }

    private void Swing(ISimContext context, PlayerState player, MapState map, Cell target, string tool, int tier, WeaponInfo? armed = null)
    {
        SkillKind trade = tool switch { "axe" => SkillKind.Foraging, "pickaxe" => SkillKind.Mining, _ => SkillKind.Farming };
        int cost = armed is not null ? armed.Cost ?? context.Catalog.ClassOf(armed).Cost : tool is "sword" or "spear" or "khopesh" or "obsidian_blade" or "gladius" or "net" ? 0 : tool == "war_hammer" ? 4 : Math.Max(1, (tool == "watering_can" ? 2 : 3) - tier - (player.Level(trade) >= 5 ? 1 : 0));

        // The glow of a long soak takes a little of the weight out of every swing.
        if (cost > 1 && player.Mellow(context.State.Minutes))
        {
            cost--;
        }

        // A light setting takes the weight out of the tool it is in.
        if (tool switch { "hoe" => player.Enchanted("light_hoe"), "watering_can" => player.Enchanted("wellspring"), "axe" => player.Enchanted("light_axe"), "pickaxe" => player.Enchanted("light_pick"), _ => false })
        {
            cost = 0;
        }

        player.Burn(cost * 2);
        player.Activity = PlayerActivity.Swinging;
        player.ActivitySeconds = (tool == "war_hammer" ? 0.7f : 0.32f) * (player.Hunger == Hunger.Starving ? 1.5f : 1f);
        player.Swings++;
        player.Moving = false;
        MapObject? found = map.ObjectAt(target);

        if (tool == "net")
        {
            critters.Net(context, player, target);
            context.Sound("swing", map.Id, player.X, player.Y);
            return;
        }

        if (found is { Kind: ObjectKind.Urn } && tool is "sword" or "spear" or "war_hammer" or "khopesh" or "obsidian_blade" or "gladius" or "axe" or "pickaxe")
        {
            combat.Smash(context, player, map, target);
        }

        if (tool is "sword" or "spear" or "war_hammer" or "khopesh" or "obsidian_blade" or "gladius")
        {
            Fight(context, player, tool, tier, armed);
            context.Sound("swing", map.Id, player.X, player.Y);
        }

        if (found is { Kind: ObjectKind.Figure } && tool is "axe" or "pickaxe")
        {
            pastimes.Topple(context, map, target);
            return;
        }

        // A figure built over buried treasure is knocked down by the spade, its hat left lying.
        if (tool == "hoe" && found is { Kind: ObjectKind.Figure } && hoards.Marked(context, map, target))
        {
            pastimes.Topple(context, map, target);
            found = null;
        }

        if (found is { Kind: ObjectKind.Weed, Item: "tall_grass" })
        {
            Mow(context, player, map, target, tool);
            return;
        }

        if (found is { Kind: ObjectKind.Weed })
        {
            Break(context, map, target, "weed_cut");
            Cut(context, found.Item == "kelp" ? "kelp" : "fiber", map, target.X + 0.5f, target.Y + 0.7f);
            return;
        }

        switch (tool)
        {
            case "hoe" when found is null or { Kind: ObjectKind.DigSpot } && hoards.Dig(context, player, map, target):
                break;
            case "hoe" when found is { Kind: ObjectKind.DigSpot }:
                Dig(context, player, map, target);
                library.Seek(context, player, "atlas");
                break;
            case "hoe" when found is null && Dredge(context, map, target):
                break;
            case "hoe":
                Till(context, player, map, target, tier);
                break;
            case "watering_can":
                List<Cell> reached = [];

                for (int step = 0; step <= tier; step++)
                {
                    (int faceX, int faceY) = Ahead(player);
                    Cell cell = new(target.X + (faceX * step), target.Y + (faceY * step));
                    reached.Add(cell);

                    if (map.SoilAt(cell) is { } soil)
                    {
                        soil.Watered = true;
                        context.Touch(map, cell);

                        if (soil.Crop is not null)
                        {
                            library.Seek(context, player, "garden");
                        }
                    }

                    context.Effect("splash", map.Id, cell.X + 0.5f, cell.Y + 0.5f);
                }

                context.Sound("water", map.Id, target.X, target.Y);
                volcano.Quench(context, player, map, reached);
                break;
            case "axe":
                Chop(context, player, map, target, found, tier);
                break;
            case "pickaxe":
                Mine(context, player, map, target, found, tier);
                break;
        }
    }

    // Tall grass is hay once cut, and a blade takes the tufts to either side in the same sweep.
    private void Mow(ISimContext context, PlayerState player, MapState map, Cell target, string tool)
    {
        (int faceX, int faceY) = Ahead(player);
        int reach = tool is "sword" or "khopesh" or "obsidian_blade" or "gladius" ? 1 : 0;

        for (int side = -reach; side <= reach; side++)
        {
            Cell cell = new(target.X + (side * Math.Abs(faceY)), target.Y + (side * Math.Abs(faceX)));

            if (map.ObjectAt(cell) is { Kind: ObjectKind.Weed, Item: "tall_grass" })
            {
                Tuft(context, player, map, cell);
            }
        }
    }

    // One tuft of tall grass, however it came to be cut.
    private void Tuft(ISimContext context, PlayerState player, MapState map, Cell cell)
    {
        Break(context, map, cell, "weed_cut");
        context.Drop("hay", 1, map.Id, cell.X + 0.5f, cell.Y + 0.7f);
        context.State.World.Count("mown");

        if (context.State.World.Season != Season.Winter && context.Random.Next(60) == 0)
        {
            context.Drop("four_leaf_clover", 1, map.Id, cell.X + 0.5f, cell.Y + 0.7f);
            context.Toast(player.Id, "A four-leaf clover in the cuttings. Lucky you!");
        }
    }

    // Mud and wet sand along a bank give up clay now and then, and kaolin by the sea.
    private bool Dredge(ISimContext context, MapState map, Cell target)
    {
        bool bank = map.GroundAt(target) == Ground.Sand && ((Cell[])[new(target.X - 1, target.Y), new(target.X + 1, target.Y), new(target.X, target.Y - 1), new(target.X, target.Y + 1)]).Any(cell => map.GroundAt(cell) == Ground.Water);

        if (!bank && map.GroundAt(target) != Ground.Mud)
        {
            return false;
        }

        context.Sound("dig", map.Id, target.X, target.Y);

        if (context.Random.Next(3) == 0)
        {
            context.Drop(map.AreaAt(target) is "coast" or "isle" ? "kaolin" : "clay", 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        return true;
    }

    // A better hoe turns a longer furrow, as a better can waters a longer row.
    private void Till(ISimContext context, PlayerState player, MapState map, Cell target, int tier)
    {
        if (map.AreaAt(target) is not ("settlement" or "greenhouse"))
        {
            return;
        }

        (int faceX, int faceY) = Ahead(player);

        for (int step = 0; step <= tier; step++)
        {
            Cell cell = new(target.X + (faceX * step), target.Y + (faceY * step));

            if (map.ObjectAt(cell) is null && map.BuildingAt(cell) is null && map.SoilAt(cell) is null && map.GroundAt(cell) is Ground.Grass or Ground.Dirt)
            {
                map.Soil[map.Index(cell)] = new SoilState { Watered = map.AreaAt(cell) == "settlement" && context.State.World.Weather is Weather.Rain or Weather.Storm, Fertilized = player.Enchanted("furrow") && context.Random.Next(10) < 3 };
                context.Touch(map, cell);
                context.Sound("dig", map.Id, cell.X, cell.Y);
            }
        }
    }

    private void Fertilize(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.SoilAt(target) is { Fertilized: false } soil && player.Inventory.Remove("fertilizer"))
        {
            soil.Fertilized = true;
            context.Touch(map, target);
            context.Sound("dig", map.Id, target.X, target.Y);
        }
    }

    private void Mulch(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.SoilAt(target) is { Mulched: false } soil && player.Inventory.Remove("mulch"))
        {
            soil.Mulched = true;
            context.Touch(map, target);
            context.Sound("dig", map.Id, target.X, target.Y);
        }
    }

    // One meal brings a planting a day on, and only one does any good.
    private void Nourish(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        if (map.SoilAt(target) is { Crop: not null, Fed: false } soil && !IsRipe(context, soil) && player.Inventory.Remove("bone_meal"))
        {
            soil.Fed = true;
            soil.Days++;
            context.Touch(map, target);
            context.Sound("dig", map.Id, target.X, target.Y);
            context.Effect("leaf", map.Id, target.X + 0.5f, target.Y + 0.4f);
        }
    }

    // The villager at a tile and in reach, either one about their own day or one out with a farmer. A diner is only served, so that none is talked into leaving their seat to come along. Of two close together, the one standing on the tile and nearest to the farmer answers, as that is the one the prompt names.
    private VillagerState? Neighbor(ISimContext context, PlayerState player, Cell target, bool following)
        => context.State.Villagers.Values
            .Where(other => other.Arrived && other.Map == player.Map && (other.Following is not null) == following
                && context.State.Supper.Diners.All(diner => diner.Villager != other.Id)
                && MathF.Abs(other.X - target.X - 0.5f) < 0.9f && MathF.Abs(other.Y - target.Y - 0.7f) < 1.3f
                && MathF.Abs(other.X - player.X) < 2.2f && MathF.Abs(other.Y - player.Y) < 2.2f)
            .OrderByDescending(other => (int)MathF.Floor(other.X) == target.X && (int)MathF.Floor(other.Y) == target.Y)
            .ThenBy(other => MathF.Abs(other.X - player.X) + MathF.Abs(other.Y - player.Y))
            .FirstOrDefault();

    private bool Greet(ISimContext context, PlayerState player, VillagerState? villager)
    {
        if (villager is null)
        {
            return false;
        }

        // The stonemason takes a geode to split, not as a present.
        if (villager.Id == "orrin" && player.Held == "geode")
        {
            quarry.Crack(context, player);
        }
        // A wreath goes on their head before anything else is made of it, a festival dance included.
        else if (errands.Grant(context, player, villager.Id))
        {
            library.Seek(context, player, "cookery");
        }
        else if (!social.Crown(context, player, villager.Id))
        {
            // What a neighbor is waiting on is talked over rather than given away, at a festival table as much as anywhere. The Harvest Fair only looks.
            bool awaited = player.Held is { } held && errands.Awaits(context.Catalog, context.State.World, player, villager.Id, held);
            bool spared = awaited && (context.State.World.Holiday is "Potluck" or "Gift Exchange" || context.Catalog.Gathering(context.State.World.Holiday) is not null);

            if ((spared || !festivals.Join(context, player, villager.Id)) && (awaited || !Present(context, player, villager.Id)))
            {
                if (!settlement.Teach(context, player, villager.Id))
                {
                    social.Talk(context, player, villager.Id);
                }
            }
        }

        return true;
    }

    // A present given is the work that turns up the primer of courtesies.
    private bool Present(ISimContext context, PlayerState player, string villager)
    {
        bool given = social.Give(context, player, villager);

        if (given)
        {
            library.Seek(context, player, "courtesy");
        }

        return given;
    }

    // Whoever stands on an otherwise empty tile can be handed the stack held.
    private bool Share(ISimContext context, PlayerState player, Cell target)
    {
        if (player.Held is null || player.Inventory[player.Selected] is not { } stack || !context.Catalog.Items[stack.Item].Stacks
            || context.Active.FirstOrDefault(other => other != player && other.Map == player.Map && other.Activity != PlayerActivity.Downed
                && context.State.Maps[other.Map].Underfoot(other.X, other.Y) == target) is not { } friend)
        {
            return false;
        }

        ItemInfo item = context.Catalog.Items[stack.Item];

        if (!friend.Inventory.Add(item, stack.Count))
        {
            context.Toast(player.Id, $"{friend.Name}'s pack is full.");
            return true;
        }

        string given = $"{item.Name}{(stack.Count > 1 ? $" x{stack.Count}" : "")}";
        player.Inventory[player.Selected] = null;
        context.Toast(player.Id, $"You gave {friend.Name} {given}.");
        context.Toast(friend.Id, $"{player.Name} gave you {given}.");
        context.Sound("gift", player.Map, friend.X, friend.Y);
        context.Deed(player, "handoff");
        context.Deed(friend, "handoff");
        return true;
    }

    private void Dig(ISimContext context, PlayerState player, MapState map, Cell target)
    {
        context.Deed(player, "dig");
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        int roll = context.Random.Next(100);
        // Doubloons are only to be had from the sea.
        string[] relics = [.. context.Catalog.Collectibles.Where(id => context.Catalog.Items[id].Kind == ItemKind.Artifact && (id != "doubloon" || map.Id == "reef") && !context.Catalog.Curios.Contains(id))];
        string[] gems = ["amethyst", "topaz"];
        string[] ordinary = ["coal", "gold_ore", "copper_ore", "iron_ore"];
        string find = roll < 55 ? relics[context.Random.Next(relics.Length)] : roll < 75 ? gems[context.Random.Next(gems.Length)] : ordinary[context.Random.Next(ordinary.Length)];

        // Now and then what turns up is a map to something better.
        find = context.Random.Next(10) == 0 ? "treasure_map" : find;
        context.Drop(find, 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        skills.Practice(context, player, SkillKind.Foraging, 10);
        context.Toast(player.Id, $"You dug something up: {context.Catalog.Items[find].Name.ToLowerInvariant()}.");
        context.Sound("dig", map.Id, target.X, target.Y);
        pages.Find(context, player, 30);
    }

    // Oaks drop acorns and the needle trees pinecones; palms and willows have nothing to sow.
    private string? SeedOf(string tree)
        => tree switch { "tree_oak" => "acorn", "tree_pine" or "tree_fir" or "tree_snow" => "pinecone", _ => null };

    // A grown tree lets something fall the first time it is shaken in a day, or nothing but leaves.
    // A bush gives a few berries by hand once a day outside winter, and is left standing, unlike a swing of the axe.
    private void Pick(ISimContext context, PlayerState player, MapState map, Cell target, MapObject bush)
    {
        target = map.Anchor(target);
        WorldFacts world = context.State.World;
        player.Do(PlayerAct.Using, 0.4f);

        if (world.Season == Season.Winter || bush.Yield == world.Day)
        {
            return;
        }

        bush.Yield = world.Day;
        context.Touch(map, target);
        int picked = context.Random.Next(3) == 0 ? 3 : 2;
        context.Give(player, "blackberry", picked);
        world.Count("berries", picked);
        world.Count("forage");
        context.Effect("leaf", map.Id, target.X + 1, target.Y + 0.5f);
        context.Sound("pick", map.Id, target.X, target.Y);
    }

    private void Shake(ISimContext context, PlayerState player, MapState map, Cell target, MapObject tree)
    {
        context.Effect("leaf", map.Id, target.X + 0.5f, target.Y - 0.5f);
        context.Sound("pick", map.Id, target.X, target.Y);
        player.Do(PlayerAct.Using, 0.4f);

        if (tree.Yield == context.State.World.Day)
        {
            return;
        }

        tree.Yield = context.State.World.Day;
        context.Touch(map, target);
        int roll = context.Random.Next(100);
        IReadOnlyList<string> finds = context.Catalog.ForageFinds[(int)context.State.World.Season];
        string? fallen = roll < 25 ? "sap" : roll < 45 ? SeedOf(tree.Item) : roll < 52 ? finds[context.Random.Next(finds.Count)] : null;

        if (fallen is not null)
        {
            context.Drop(fallen, 1, map.Id, target.X + 0.5f, target.Y + 1.4f);
        }
    }

    private void Chop(ISimContext context, PlayerState player, MapState map, Cell target, MapObject? found, int tier)
    {
        if (found is null || found.Kind is not (ObjectKind.Tree or ObjectKind.FruitTree or ObjectKind.Stump or ObjectKind.Bush or ObjectKind.Sapling or ObjectKind.Placed or ObjectKind.GiantCrop))
        {
            return;
        }

        if (found.Kind == ObjectKind.GiantCrop)
        {
            giants.Chop(context, player, map, found, 1 + tier);
            return;
        }

        if (found.Kind == ObjectKind.Placed)
        {
            Reclaim(context, player, map, target, found);
            return;
        }

        // The right half of a bush is kept on the tile to its left, and it is that tile that changes.
        target = map.Anchor(target);
        context.Sound("chop", map.Id, target.X, target.Y);

        // Leaves shake down from what has them, and splinters fly from what is wood.
        if (found.Kind != ObjectKind.Stump)
        {
            context.Effect("leaf", map.Id, target.X + (found.Kind == ObjectKind.Bush ? 1 : 0.5f), target.Y - 0.5f);
        }

        if (found.Kind is ObjectKind.Tree or ObjectKind.FruitTree or ObjectKind.Stump)
        {
            context.Effect("splinter", map.Id, target.X + 0.5f, target.Y + 0.6f);
        }

        found.Health -= 1 + tier;
        context.Touch(map, target);

        if (found.Health > 0)
        {
            return;
        }

        float x = target.X + 0.5f;
        float y = target.Y + 0.8f;

        switch (found.Kind)
        {
            case ObjectKind.Tree:
                map.Objects[map.Index(target)] = new MapObject { Kind = ObjectKind.Stump, Item = "stump", Health = 3 };
                machines.Felled(context, map, target);
                int wood = context.Random.Next(8, 13) + context.Bonus(player, GearEffect.WoodLuck) + (player.Perks.Contains("lumberjack") ? 5 : 0) + (context.Accompanied(player, CompanionKnack.Timber) ? 4 : 0);
                Gather(context, "wood", (player.Enchanted("heartwood") ? wood * 3 / 2 : wood) + context.Catalog.Lore(context.State.World, BookEffect.Timber), map, x, y);
                library.Seek(context, player, "almanac");
                skills.Practice(context, player, SkillKind.Foraging, 12);
                context.Windfall(map, ObjectKind.Tree, x, y);

                bool forester = player.Perks.Contains("forester");

                if (context.Random.Next(2) == 0 || forester)
                {
                    context.Drop("sap", forester ? 3 : 2, map.Id, x + 0.4f, y);
                }

                // Now and then there is something to sow from it.
                if (SeedOf(found.Item) is { } seed && (context.Random.Next(100) < 20 || forester))
                {
                    context.Drop(seed, 1, map.Id, x - 0.4f, y);
                }

                break;
            case ObjectKind.Stump:
                map.Objects.Remove(map.Index(target));
                Gather(context, "wood", 3, map, x, y);
                break;
            case ObjectKind.FruitTree:
                map.Objects.Remove(map.Index(target));
                Gather(context, "wood", 6, map, x, y);

                if (found.Fruit > 0)
                {
                    context.Drop(found.Item, found.Fruit, map.Id, x - 0.4f, y);
                }

                break;
            case ObjectKind.Bush:
                map.Objects.Remove(map.Index(target));
                Cut(context, "fiber", map, x + 0.5f, y, 3);

                if (context.State.World.Season != Season.Winter)
                {
                    context.Drop("blackberry", 2, map.Id, x - 0.4f, y);
                }

                break;
            default:
                map.Objects.Remove(map.Index(target));
                break;
        }
    }

    private void Mine(ISimContext context, PlayerState player, MapState map, Cell target, MapObject? found, int tier)
    {
        if (found is null)
        {
            if (map.SoilAt(target) is { Crop: null })
            {
                map.Soil.Remove(map.Index(target));
                context.Touch(map, target);
            }
            else if (map.SoilAt(target) is { Harvested: true } spent && !IsRipe(context, spent))
            {
                // A plant that keeps bearing would otherwise hold its tile for good.
                (spent.Crop, spent.Days, spent.Harvested) = (null, 0, false);
                (spent.Fertilized, spent.Mulched, spent.Fed) = (false, false, false);
                context.Sound("dig", map.Id, target.X, target.Y);
                context.Effect("leaf", map.Id, target.X + 0.5f, target.Y + 0.4f);
                context.Touch(map, target);
            }
            else if (map.SoilAt(target) is { Crop: { } crop } growing && !IsRipe(context, growing))
            {
                Uproot(context, player, map, target, growing, crop);
            }

            return;
        }

        if (found.Kind == ObjectKind.Placed)
        {
            Reclaim(context, player, map, target, found);
            return;
        }

        if (found.Kind is not (ObjectKind.Rock or ObjectKind.Ore))
        {
            return;
        }

        context.Sound("mine", map.Id, target.X, target.Y);
        context.Effect("chip", map.Id, target.X + 0.5f, target.Y + 0.3f);
        int keen = player.Keenness();

        // A starving farmer's blow glances off one time in three.
        found.Health -= player.Hunger == Hunger.Starving && player.Swings % 3 == 0 ? 0 : 1 + tier + keen;
        context.Touch(map, target);

        if (found.Health <= 0)
        {
            quarry.Break(context, player, map, target, found);
            context.Deed(player, "rocks");
        }
    }

    // It takes a few swings at the same plant, so that one stray blow of the pickaxe never costs a crop. What was spread on the soil stays for whatever is sown there next.
    private void Uproot(ISimContext context, PlayerState player, MapState map, Cell target, SoilState soil, string crop)
    {
        // Told apart by what grows there, or swings at one plant would count against the next one sown on the tile.
        string spot = $"{map.Id}:{target.X}:{target.Y}:{context.State.World.Day}:{crop}:{soil.Days}";
        player.Tugs = player.Tugging == spot ? player.Tugs + 1 : 1;
        player.Tugging = spot;
        context.Sound("dig", map.Id, target.X, target.Y);
        context.Effect("clods", map.Id, target.X + 0.5f, target.Y + 0.6f);

        if (player.Tugs == 1)
        {
            context.Toast(player.Id, $"Keep at it to pull up the {context.Catalog.Items[crop].Name.ToLowerInvariant()}.");
        }

        if (player.Tugs < tugsToUproot)
        {
            return;
        }

        (player.Tugging, player.Tugs) = (null, 0);
        (soil.Crop, soil.Days, soil.Fed) = (null, 0, false);
        context.Effect("leaf", map.Id, target.X + 0.5f, target.Y + 0.4f);
        context.Touch(map, target);
    }

    // An ornament steps through its looks, which everyone sees; taken up, it is as it was made again.
    private void Restyle(ISimContext context, MapState map, Cell target, MapObject ornament)
    {
        ornament.Look = (ornament.Look + 1) % context.Catalog.Looks[ornament.Item];
        context.Touch(map, target);
        context.Sound("pickup", map.Id, target.X, target.Y);
    }

    private void Reclaim(ISimContext context, PlayerState player, MapState map, Cell target, MapObject found)
    {
        if (found.Making is not null && found.Age == 0)
        {
            context.Toast(player.Id, "Take what it has made first.");
            return;
        }

        if (machines.IsBusy(context, found))
        {
            context.Toast(player.Id, "It is still working.");
            return;
        }

        if (found is { Item: "cauldron", Making: not null })
        {
            context.Toast(player.Id, "It is still bubbling.");
            return;
        }

        // What is left of a picnic comes up with the blanket, rather than having to be eaten first. What has dried in a vase is not worth keeping, and goes as the vase is taken up.
        if (found.Item != "picnic_blanket" && found.Contents is not null && found.Contents.Any(slot => slot is not null) && !(context.Catalog.Vases.ContainsKey(found.Item) && found.IsDried))
        {
            context.Toast(player.Id, found.Item switch { "harvest_golem" => "Take what the golem has gathered first.", "farm_stand" => "Take your goods off the stand first.", "aquarium" => "Take the fish out first.", "terrarium" => "Let the insects out first.", var other when context.Catalog.Vases.ContainsKey(other) => "Take the flowers out first.", _ => "Empty the chest first." });
            return;
        }

        if (context.Catalog.Fixtures.Contains(found.Item))
        {
            context.Toast(player.Id, "It is part of the house.");
            return;
        }

        if (found.Item.IsPedestal && found.Text is not null)
        {
            context.Toast(player.Id, "Take what is on show first.");
            return;
        }

        context.Touch(map, map.Remove(target));

        foreach (ItemStack dish in found.Item == "picnic_blanket" ? found.Contents?.OfType<ItemStack>() ?? [] : [])
        {
            context.Drop(dish.Item, dish.Count, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // The fish in a pond comes back out with it.
        if (found is { Item: "fish_pond", Making: { } roe })
        {
            context.Drop(roe["roe_".Length..], 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // So does the gem in a nursery.
        if (found is { Item: "gem_nursery", Making: { } gem })
        {
            context.Drop(gem, 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // A scarecrow does not take its borrowed hat with it.
        if (found is { Item: "scarecrow", Text: { } lent })
        {
            context.Drop(lent, 1, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // A cairn comes apart into its base and the stones balanced on it.
        if (found is { Item: "cairn", Look: > 0 })
        {
            context.Drop("stone", found.Look, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // What was in a feeder comes back out with it.
        if (found is { Item: "bird_feeder", Yield: > 0, Text: { } fed })
        {
            context.Drop(fed, found.Yield, map.Id, target.X + 0.5f, target.Y + 0.7f);
        }

        // Something taken out of the water is landed at the taker's feet, and what is taken off a wall comes down to the floor.
        bool afloat = map.GroundAt(target) == Ground.Water;
        float low = map.HangsAt(target) ? 1.5f : 0.7f;
        context.Drop(found.Item, 1, map.Id, afloat ? player.X : target.X + 0.5f, afloat ? player.Y : target.Y + low);

        // The dye is not wasted: its worth cannot be farmed by dyeing and taking up again, and the rare ones took a bred flower.
        if (found.Dye is { } dyed && context.Catalog.Dyes.FirstOrDefault(known => known.Id == dyed) is { } dye)
        {
            context.Drop(dye.Item, 1, map.Id, afloat ? player.X : target.X + 0.5f, afloat ? player.Y : target.Y + 0.7f);
        }

        context.Sound("chop", map.Id, target.X, target.Y);
    }

    private void Cut(ISimContext context, string item, MapState map, float x, float y, int count = 1)
    {
        if (item == "fiber")
        {
            context.State.World.Count("fiber", count);
        }

        context.Drop(item, count, map.Id, x, y);
    }

    private void Gather(ISimContext context, string item, int count, MapState map, float x, float y)
    {
        context.State.World.Count(item, count);
        context.Drop(item, count, map.Id, x, y);
    }

    private void Break(ISimContext context, MapState map, Cell target, string sound)
    {
        map.Objects.Remove(map.Index(target));
        context.Touch(map, target);
        context.Sound(sound, map.Id, target.X, target.Y);
        context.Effect("cut", map.Id, target.X + 0.5f, target.Y + 0.6f);
    }

    private void Plant(ISimContext context, PlayerState player, MapState map, Cell target, string crop)
    {
        if (map.SoilAt(target) is not { Crop: null } soil || map.ObjectAt(target) is not null)
        {
            return;
        }

        // Over the boiler house's warm pipes, the farm takes any seed at any time.
        if (map.Id != "greenhouse" && !context.State.World.Heated && !context.Catalog.Crops[crop].Seasons.Contains(context.State.World.Season))
        {
            context.Toast(player.Id, $"{context.Catalog.Crops[crop].Name} will not grow in {context.State.World.Season.ToString().ToLowerInvariant()}.");
            return;
        }

        player.Inventory.Remove(crop + "_seeds");
        library.Seek(context, player, "sower");
        context.State.World.Count("planted");
        soil.Crop = crop;
        soil.Days = 0;
        soil.Harvested = false;
        context.Touch(map, target);
        context.Sound("pick", map.Id, target.X, target.Y);
    }

    // Whether someone or something stands on a tile, so that nothing solid may be put there.
    private bool Taken(ISimContext context, MapState map, Cell target)
        => context.Active.Any(other => other.Map == map.Id && other.Stands(target))
            || context.State.HasVillagerOn(map, target)
            || context.State.Seek.Hiders.Any(hider => hider.Map == map.Id && hider.Spot == target)
            || (map.Id == "home" && context.State.World.Children.Any(child => new Cell((int)child.X, (int)child.Y) == target))
            || context.State.HasBeastOn(map, target);

    private void Place(ISimContext context, PlayerState player, MapState map, Cell target, string item)
    {
        if (map.Id == "reef")
        {
            context.Toast(player.Id, "Nothing stays put down here.");
            return;
        }

        if (map.Id == "arena")
        {
            context.Toast(player.Id, "Sable allows nothing to be left on her sand.");
            return;
        }

        if (map.AreaAt(target) == "volcano")
        {
            context.Toast(player.Id, "The ground here is too hot and restless to build on.");
            return;
        }

        // A painting hangs indoors, on the row of wall that meets the floor or standing on the floor itself.
        bool picture = context.Catalog.Paintings.ContainsKey(item);

        if (picture && !map.IsIndoors)
        {
            context.Toast(player.Id, "A painting would not last out of doors. Hang it indoors.");
            return;
        }

        bool hung = picture && map.HangsAt(target);

        // A crab pot goes in water that can be reached from the bank, and everything else on open ground.
        bool pot = context.Catalog.Pots.Contains(item);

        if (pot && (map.GroundAt(target) != Ground.Water || !((Cell[])[new(target.X - 1, target.Y), new(target.X + 1, target.Y), new(target.X, target.Y - 1), new(target.X, target.Y + 1)]).Any(cell => !map.IsBlocked(cell))))
        {
            context.Toast(player.Id, item == "crab_pot" ? "A crab pot goes in the water beside the bank." : "A pot goes in the water beside the bank.");
            return;
        }

        if (map.GroundAt(target) == Ground.Onsen)
        {
            context.Toast(player.Id, "Nothing is set down in the pool.");
            return;
        }

        if (item == "farm_stand" && map.AreaAt(target) != "settlement")
        {
            context.Toast(player.Id, "Neighbors only shop at a stand on the farm.");
            return;
        }

        MapObject placed = new() { Kind = ObjectKind.Placed, Item = item, Health = 1 };
        Cell anchor = placed.Footing(target, player.X);
        List<Cell> foot = [.. Enumerable.Range(0, placed.Width).Select(step => anchor with { X = anchor.X + step })];

        bool Occupied(Cell cell)
            => (!pot && !hung && map.IsBlocked(cell)) || (pot && map.BuildingAt(cell) is not null) || map.ObjectAt(cell) is not null || map.SoilAt(cell) is not null
                || map.Warps.Any(warp => Math.Abs(warp.From.X - cell.X) + Math.Abs(warp.From.Y - cell.Y) < 2)
                || (!item.IsWalkThrough && Taken(context, map, cell));

        if (map.Id.IsUnderground)
        {
            context.Toast(player.Id, "Nothing can be set down this far underground.");
            return;
        }

        if (foot.Any(Occupied))
        {
            // Aiming at an open tile with something beside it would otherwise seem to do nothing.
            if (placed.IsWide && !Occupied(target))
            {
                context.Toast(player.Id, $"That needs {(placed.Width == 2 ? "two" : "three")} open tiles.");
            }

            return;
        }

        if (!hung && !item.IsWalkThrough && foot.Any(cell => context.State.IsDoorway(map, cell) || map.GroundAt(cell) == Ground.Bridge))
        {
            context.Toast(player.Id, "That would block the way.");
            return;
        }

        player.Inventory.Remove(item);
        map.Objects[map.Index(anchor)] = placed;
        context.Touch(map, anchor);
        context.Sound("build", map.Id, target.X, target.Y);
    }
}
