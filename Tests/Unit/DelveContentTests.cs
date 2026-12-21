namespace Markwardt.TownSim;

/// <summary>Tests of the rooms of the dungeon floors, their toughened beasts and lesser masters, the crafts made from what they drop and the goals they feed.</summary>
internal sealed class DelveContentTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();
    private TestGame game = null!;
    private PlayerState player = null!;
    private IArt art = null!;

    /// <summary>Loads the sheet.</summary>
    /// <returns>A task for the loading.</returns>
    [SetupAll]
    public async Task Load()
        => art = (await TestScreens.Load()).Art;

    /// <summary>Starts a game.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>There are at least twenty rooms spread over the three dungeons, each depth tier and each hazard, and everything they name exists.</summary>
    [Test]
    public void FloorEventsCoverTheDepths()
    {
        List<FloorEventInfo> events = [.. catalog.FloorEvents];
        events.Count.ShouldBeGreaterThanOrEqualTo(20);
        events.Select(found => found.Id).ShouldBeUnique();
        events.Select(found => found.Floors).Distinct().ShouldBe(["mine", "barrow", "vault"], true);
        events.Where(found => found.Hazard is not null).Select(found => found.Hazard!).Distinct().ShouldBe(["heat", "cold", "dark"], true);

        foreach (FloorEventInfo found in events)
        {
            found.From.ShouldBeGreaterThanOrEqualTo(2, found.Id);
            found.To.ShouldBeGreaterThanOrEqualTo(found.From, found.Id);
            found.Weight.ShouldBePositive(found.Id);
            found.Sight.Length.ShouldBeGreaterThan(10);
            found.Sight.ShouldNotContain('\u2014');
            found.Beasts.ShouldAllBe(beast => catalog.Enemies.ContainsKey(beast.Kind) && beast.Count > 0, found.Id);
            found.Spawns.ShouldAllBe(spawn => spawn.Items.All(catalog.Items.ContainsKey) || spawn.Kind == ObjectKind.Ore || spawn.Kind == ObjectKind.DigSpot, found.Id);

            if (found.Hazard is "heat")
            {
                found.From.ShouldBeGreaterThanOrEqualTo(20, found.Id);
                found.To.ShouldBeLessThan(30, found.Id);
            }

            if (found.Hazard is "cold")
            {
                found.From.ShouldBeGreaterThanOrEqualTo(30, found.Id);
                found.To.ShouldBeLessThan(40, found.Id);
            }

            if (found.Hazard is "dark")
            {
                found.From.ShouldBeGreaterThanOrEqualTo(40, found.Id);
            }

            if (found.Fixture is { } fixture)
            {
                (fixture is "stele" or "lantern_alcove" or "hermit_pack" or "cursed_shrine" || found.Carries is not null).ShouldBeTrue(found.Id);

                foreach (string carried in found.Carries?.Split('|') ?? [])
                {
                    (catalog.Chronicle.Any(entry => entry.Id == carried) || catalog.Inscriptions.Any(inscription => inscription.Id == carried)).ShouldBeTrue($"{found.Id}: {carried}");
                }
            }
        }

        foreach ((string kind, int floor) in (ReadOnlySpan<(string, int)>)[("mine", 3), ("mine", 12), ("mine", 25), ("mine", 35), ("mine", 45), ("barrow", 3), ("barrow", 8), ("vault", 3), ("vault", 8)])
        {
            events.Count(found => found.Floors == kind && found.From <= floor && found.To >= floor && (found.Hazard is null || (found.Hazard == "heat" && floor is >= 20 and < 30) || (found.Hazard == "cold" && floor is >= 30 and < 40) || (found.Hazard == "dark" && floor >= 40))).ShouldBeGreaterThanOrEqualTo(4, $"{kind} {floor}");
        }
    }

    /// <summary>Every dungeon floor's draw is the same all day, matches its kind, depth and hazard, and a good share of days see every room.</summary>
    [Test]
    public void FloorsDrawTheirRoomsFromTheWorldSeed()
    {
        HashSet<string> seen = [];
        int rooms = 0;
        int floors = 0;

        for (int day = 1; day <= 40; day++)
        {
            game.World.Day = day;

            foreach (string id in (ReadOnlySpan<string>)["mine3", "mine12", "mine25", "mine35", "mine45", "barrow4", "barrow8", "vault4", "vault8"])
            {
                MapState floor = new() { Id = id };
                FloorEventInfo? found = game.Services.FloorEvents.Rolled(game.Context, floor);
                game.Services.FloorEvents.Rolled(game.Context, floor)?.Id.ShouldBe(found?.Id);
                floors++;

                if (found is not null)
                {
                    rooms++;
                    seen.Add(found.Id);
                    found.Floors.ShouldBe(id.IsMine ? "mine" : id.IsBarrow ? "barrow" : "vault");
                    id.FloorNumber.ShouldBeInRange(found.From, found.To);
                    (found.Hazard is null || found.Hazard == game.Services.Wards.HazardOf(id)).ShouldBeTrue(found.Id);
                }
            }
        }

        game.Services.FloorEvents.Rolled(game.Context, new MapState { Id = "mine1" }).ShouldBeNull("the first floor is plain");
        rooms.ShouldBeInRange(floors / 5, floors * 3 / 4);
        seen.Count.ShouldBeGreaterThanOrEqualTo(20);
    }

    /// <summary>Every room puts down what it promises on a floor of its own depth: chests, traps, spawns, a fixture or beasts, sleeping or not.</summary>
    [Test]
    public void EveryRoomIsLaidOnItsFloor()
    {
        foreach (FloorEventInfo found in catalog.FloorEvents)
        {
            int number = Math.Min(found.To, Math.Max(found.From, found.Hazard == "dark" ? 41 : found.From));
            string id = $"{found.Floors}{number}";
            MapState floor = game.Services.Actions.Map(game.Context, id);
            game.State.Enemies.RemoveAll(enemy => enemy.Map == id);
            int chests = floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Treasure);
            int traps = floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Trap);
            int fixtures = floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Fixture);
            int spawns = found.Spawns.Sum(spawn => floor.Objects.Values.Count(placed => placed.Kind == spawn.Kind && spawn.Items.Contains(placed.Item)));

            game.Services.FloorEvents.Apply(game.Context, floor, found).ShouldBeTrue(found.Id);

            floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Treasure).ShouldBeGreaterThanOrEqualTo(chests + found.Chests, found.Id);
            floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Trap).ShouldBeGreaterThanOrEqualTo(traps + found.Traps, found.Id);
            floor.Objects.Values.Count(placed => placed.Kind == ObjectKind.Fixture).ShouldBeGreaterThanOrEqualTo(fixtures + (found.Fixture is null ? 0 : 1), found.Id);
            found.Spawns.Sum(spawn => floor.Objects.Values.Count(placed => placed.Kind == spawn.Kind && spawn.Items.Contains(placed.Item))).ShouldBeGreaterThanOrEqualTo(spawns + found.Spawns.Sum(spawn => spawn.Count), found.Id);

            if (found.Fixture == "cursed_shrine")
            {
                game.State.Enemies.ShouldNotContain(enemy => enemy.Map == id, found.Id);
                continue;
            }

            foreach (HappeningBeast beast in found.Beasts)
            {
                game.State.Enemies.Count(enemy => enemy.Map == id && enemy.Kind == beast.Kind).ShouldBeGreaterThanOrEqualTo(beast.Count, found.Id);
            }

            if (found.Sleeping)
            {
                game.State.Enemies.Where(enemy => enemy.Map == id).ShouldContain(enemy => enemy.Dozing >= EnemyState.Guarding - 1, found.Id);
            }

            if (found.Fixture is not null)
            {
                floor.Objects.Values.Single(placed => placed.Kind == ObjectKind.Fixture && placed.Item == found.Fixture).Text.ShouldNotBeNull();
            }
        }
    }

    /// <summary>Beasts of a room on a deep floor are tougher than the same room higher up.</summary>
    [Test]
    public void DeepRoomsHitHarder()
    {
        FloorEventInfo found = catalog.FloorEvents.Single(known => known.Id == "gloom_hollow");
        MapState shallow = game.Services.Actions.Map(game.Context, "mine41");
        game.State.Enemies.Clear();
        game.Services.FloorEvents.Apply(game.Context, shallow, found);
        EnemyState near = game.State.Enemies.First(enemy => enemy.Kind == "gloom_shade");

        MapState deep = game.Services.Actions.Map(game.Context, "mine61");
        game.State.Enemies.Clear();
        game.Services.FloorEvents.Apply(game.Context, deep, found);
        EnemyState far = game.State.Enemies.First(enemy => enemy.Kind == "gloom_shade");

        far.Health.ShouldBeGreaterThan(near.Health);
        far.Fierce.ShouldBeGreaterThan(near.Fierce);
        near.Health.ShouldBeGreaterThan(catalog.Enemies["gloom_shade"].Health);
    }

    /// <summary>The fixtures of the rooms do their work: a stele is read once and counted, a lantern heals a few times, a keeper tells a page once and a hermit opens a shop.</summary>
    [Test]
    public void FixturesAreUsed()
    {
        MapState floor = game.Services.Actions.Map(game.Context, "mine6");
        Cell at = new(10, 10);

        MapObject stele = new() { Kind = ObjectKind.Fixture, Item = "stele", Health = 1, Text = "mine_stele_1" };
        game.Services.FloorEvents.Use(game.Context, player, floor, at, stele);
        game.Services.FloorEvents.Use(game.Context, player, floor, at, stele);
        game.World.Total("steles").ShouldBe(1);
        game.Messages.ShouldContain(catalog.Inscriptions.Single(inscription => inscription.Id == "mine_stele_1").Text);

        player.Health = 1;
        player.Fullness = 0;
        MapObject lantern = new() { Kind = ObjectKind.Fixture, Item = "lantern_alcove", Health = 2 };
        game.Services.FloorEvents.Use(game.Context, player, floor, at, lantern);
        player.Health.ShouldBe(player.MaxHealth);
        player.Fullness.ShouldBeGreaterThan(0);
        lantern.Health.ShouldBe(1);
        game.Services.FloorEvents.Use(game.Context, player, floor, at, lantern);
        game.Services.FloorEvents.Use(game.Context, player, floor, at, lantern);
        game.World.Total("alcoves").ShouldBe(2);

        int money = game.World.Money;
        MapObject ghost = new() { Kind = ObjectKind.Fixture, Item = "ghost_miner", Health = 1, Text = "miner_1" };
        game.Services.FloorEvents.Use(game.Context, player, floor, at, ghost);
        game.Services.FloorEvents.Use(game.Context, player, floor, at, ghost);
        game.World.Total("lore").ShouldBe(1);
        game.World.Lore.ShouldContain("miner_1");
        game.World.Money.ShouldBeGreaterThan(money);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.Learned && happened.Text == "Lore Found");

        game.Services.FloorEvents.Use(game.Context, player, floor, at, new MapObject { Kind = ObjectKind.Fixture, Item = "hermit_pack", Health = 1 });
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenShop && happened.Text == "hermit");
        catalog.HermitWares.ShouldAllBe(ware => catalog.Items.ContainsKey(ware.Item) && ware.Price >= catalog.Items[ware.Item].Price);
    }

    /// <summary>A player standing beside a fixture uses it by interacting, and cannot walk through it.</summary>
    [Test]
    public void AFixtureIsUsedFromTheFloor()
    {
        MapState floor = game.Services.Actions.Map(game.Context, "mine6");
        game.State.Enemies.Clear();
        Cell at = floor.OpenNear(new Cell(12, 12));
        Cell beside = floor.OpenNear(new Cell(at.X + 1, at.Y));
        floor.Objects[floor.Index(at)] = new MapObject { Kind = ObjectKind.Fixture, Item = "stele", Health = 1, Text = "mine_stele_2" };
        floor.IsBlocked(at).ShouldBeTrue();
        game.Stand(player, beside, "mine6");

        game.Send(player, CommandKind.Interact, at);

        game.World.Total("steles").ShouldBe(1);
        game.Messages.ShouldContain(catalog.Inscriptions.Single(inscription => inscription.Id == "mine_stele_2").Text);
    }

    /// <summary>A shrine is tried once: it blesses with luck and strength and a purse, or it curses with a harm and a brood, and both are counted.</summary>
    [Test]
    public void AShrineBlessesOrCurses()
    {
        MapState floor = game.Services.Actions.Map(game.Context, "mine12");
        game.Stand(player, new Cell(10, 10), "mine12");
        bool blessed = false;
        bool cursed = false;

        for (int attempt = 0; attempt < 40 && !(blessed && cursed); attempt++)
        {
            player.Health = player.MaxHealth;
            player.Buffs.Clear();
            int before = game.State.Enemies.Count;
            MapObject shrine = new() { Kind = ObjectKind.Fixture, Item = "cursed_shrine", Health = 1, Text = "skeleton" };
            game.Services.FloorEvents.Use(game.Context, player, floor, new Cell(10, 10), shrine);
            shrine.Health.ShouldBe(0);

            if (player.Potency(BuffKind.Fortune) > 0)
            {
                player.Potency(BuffKind.Might).ShouldBeGreaterThan(0);
                blessed = true;
            }
            else
            {
                player.Health.ShouldBeLessThan(player.MaxHealth);
                (game.State.Enemies.Count - before).ShouldBe(3);
                cursed = true;
            }

            game.Services.FloorEvents.Use(game.Context, player, floor, new Cell(10, 10), shrine);
        }

        blessed.ShouldBeTrue();
        cursed.ShouldBeTrue();
        game.World.Total("shrines").ShouldBeGreaterThan(1);
        game.World.Total("shrine_boons").ShouldBeGreaterThan(0);
    }

    /// <summary>There are twelve toughened kinds, each with an affix, drops of its own that exist, art, and a place among the rooms.</summary>
    [Test]
    public void EliteBeastsHaveAffixesAndDrops()
    {
        List<EnemyInfo> elites = Made<EnemyInfo>("EliteBeasts").Where(enemy => !catalog.MiniBosses.Any(boss => boss.Kind == enemy.Id)).ToList();
        elites.Count.ShouldBeGreaterThanOrEqualTo(12);
        HashSet<string> everyNew = [.. Made<EnemyInfo>("EliteBeasts").Select(enemy => enemy.Id)];
        elites.ShouldAllBe(enemy => catalog.Enemies.ContainsKey(enemy.Id));
        elites.Count(enemy => enemy.Armor > 0).ShouldBeGreaterThanOrEqualTo(3);
        elites.Count(enemy => enemy.Burst > 0).ShouldBeGreaterThanOrEqualTo(3);
        elites.Count(enemy => enemy.Mend > 0).ShouldBeGreaterThanOrEqualTo(3);
        elites.Count(enemy => enemy.Speed >= 3.5f).ShouldBeGreaterThanOrEqualTo(2);

        foreach (EnemyInfo enemy in elites)
        {
            enemy.Drops.ShouldNotBeEmpty(enemy.Id);
            enemy.Drops.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), enemy.Id);
            enemy.Drops.Keys.ShouldContain(item => !catalog.Enemies.Values.Where(other => other.Id != enemy.Id && !everyNew.Contains(other.Id)).Any(other => other.Drops.ContainsKey(item)), enemy.Id);
            enemy.Armor.ShouldBeLessThanOrEqualTo(60);
            (catalog.FloorEvents.Any(found => found.Beasts.Any(beast => beast.Kind == enemy.Id)) || catalog.FloorEvents.Any(found => found.Fixture == "cursed_shrine" && found.Beasts.Any(beast => beast.Kind == enemy.Id))).ShouldBeTrue(enemy.Id);
        }

        foreach ((string kind, string element) in (ReadOnlySpan<(string, string)>)[("slag_ram", "heat"), ("rime_stalker", "cold"), ("gloom_shade", "dark")])
        {
            catalog.Enemies[kind].Element.ShouldBe(element);
        }
    }

    /// <summary>Armor turns aside part of every sword blow, a mender recovers only when left alone, and a volatile beast bursts for those standing close.</summary>
    [Test]
    public void AffixesWorkInCombat()
    {
        Cell here = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        player.Facing = Direction.Right;

        game.Services.Combat.Spawn(game.Context, "plated_skeleton", game.Farm, new Cell(here.X + 1, here.Y));
        EnemyState plated = game.State.Enemies[^1];
        int before = plated.Health;
        game.Services.Combat.Wound(game.Context, player, plated, 100);
        Math.Abs((before - plated.Health) - (100 * (100 - catalog.Enemies["plated_skeleton"].Armor) / 100)).ShouldBeLessThanOrEqualTo(1);
        game.State.Enemies.Clear();

        game.Services.Combat.Spawn(game.Context, "lichen_spider", game.Farm, new Cell(here.X + 4, here.Y + 4));
        EnemyState spider = game.State.Enemies[^1];
        spider.Health = 10;
        spider.Hurt = 0;
        game.Services.Combat.Update(game.Context, 5);
        spider.Health.ShouldBeGreaterThan(10);

        int mended = spider.Health;
        spider.Hurt = 3;
        game.Services.Combat.Update(game.Context, 1);
        spider.Health.ShouldBe(mended, "a beast being hit does not mend");
        game.State.Enemies.Clear();

        game.Services.Combat.Spawn(game.Context, "powder_slime", game.Farm, new Cell(here.X + 1, here.Y));
        EnemyState powder = game.State.Enemies[^1];
        player.Health = 100;
        player.Invulnerable = 0;
        game.Services.Combat.Wound(game.Context, player, powder, 100000);
        player.Health.ShouldBeLessThan(100);

        game.Stand(player, new Cell(here.X, here.Y + 5));
        game.Services.Combat.Spawn(game.Context, "powder_slime", game.Farm, new Cell(here.X + 5, here.Y));
        player.Health = 100;
        game.Services.Combat.Wound(game.Context, player, game.State.Enemies[^1], 100000);
        player.Health.ShouldBe(100, "from afar the burst spares you");
    }

    /// <summary>A sleeping guard wakes when walked up to, and does not otherwise.</summary>
    [Test]
    public void GuardsWakeWhenApproached()
    {
        Cell here = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, here, 8);
        game.Stand(player, here);
        game.Services.Combat.Spawn(game.Context, "hardened_sentry", game.Farm, new Cell(here.X + 6, here.Y));
        EnemyState guard = game.State.Enemies[^1];
        guard.Dozing = EnemyState.Guarding;

        game.Services.Combat.Update(game.Context, 0.1f);
        guard.Dozing.ShouldBeGreaterThanOrEqualTo(EnemyState.Guarding - 1);

        guard.X = player.X + 1;
        guard.Y = player.Y;
        game.Services.Combat.Update(game.Context, 0.1f);
        guard.Dozing.ShouldBe(0);
    }

    /// <summary>Each lesser master lairs on its own floor, is no great beast, pays its purse and trophy once, and rests three days.</summary>
    [Test]
    public void LesserMastersLairAndFall()
    {
        catalog.MiniBosses.Count.ShouldBeGreaterThanOrEqualTo(3);
        catalog.MiniBosses.Select(boss => boss.Kind).Intersect(catalog.Bosses.Select(boss => boss.Kind)).ShouldBeEmpty();

        foreach (BossInfo lair in catalog.MiniBosses)
        {
            catalog.Enemies[lair.Kind].IsHeavy.ShouldBeTrue(lair.Kind);
            catalog.Enemies[lair.Kind].Health.ShouldBeLessThan(catalog.Enemies["barrow_king"].Health);
            catalog.Items.ShouldContainKey(lair.Trophy);
            catalog.Enemies[lair.Kind].Drops.ShouldContainKey(lair.Trophy);

            if (catalog.MiniBosses.Take(3).Contains(lair))
            {
                catalog.Recipes.ShouldContain(recipe => recipe.Ingredients.ContainsKey(lair.Trophy), lair.Trophy);
            }

            lair.Place.IsUnderground.ShouldBeTrue();

            game.State.Enemies.Clear();
            game.World.Totals.Remove("mini_day_" + lair.Kind);
            MapState floor = game.Services.Actions.Map(game.Context, lair.Place);
            game.State.Enemies.Count(enemy => enemy.Map == lair.Place && enemy.Kind == lair.Kind).ShouldBe(1, lair.Kind);

            EnemyState master = game.State.Enemies.First(enemy => enemy.Map == lair.Place && enemy.Kind == lair.Kind);
            game.Stand(player, new Cell((int)master.X - 2, (int)master.Y), lair.Place);
            int money = game.World.Money;
            game.Services.Combat.Wound(game.Context, player, master, 100000);

            game.World.Money.ShouldBe(money + lair.Purse);
            (player.Inventory.CountOf(lair.Trophy) + game.State.Drops.Where(drop => drop.Item == lair.Trophy).Sum(drop => drop.Count)).ShouldBeGreaterThanOrEqualTo(1);
            game.World.Total("slain_" + lair.Kind).ShouldBe(1);

            game.State.Enemies.RemoveAll(enemy => enemy.Map == lair.Place);
            game.State.Maps.Remove(lair.Place);
            game.Services.Actions.Map(game.Context, lair.Place);
            game.State.Enemies.ShouldNotContain(enemy => enemy.Map == lair.Place && enemy.Kind == lair.Kind, "it rests");
        }

        game.World.Total("mini_bosses").ShouldBe(catalog.MiniBosses.Count);
        game.World.Total("mini_kinds").ShouldBe(catalog.MiniBosses.Count);
        game.World.Day += 3;

        BossInfo again = catalog.MiniBosses[0];
        game.State.Enemies.RemoveAll(enemy => enemy.Map == again.Place);
        game.State.Maps.Remove(again.Place);
        game.Services.Actions.Map(game.Context, again.Place);
        game.State.Enemies.ShouldContain(enemy => enemy.Map == again.Place && enemy.Kind == again.Kind);
    }

    /// <summary>The crafts number twenty or more, every ingredient and every teacher exists, and every new material comes from a beast, a master, a room or another craft.</summary>
    [Test]
    public void CraftsAreReachable()
    {
        List<RecipeInfo> recipes = [.. Made<RecipeInfo>("GearRecipes"), .. Made<RecipeInfo>("DelveRecipes")];
        List<MachineRecipe> machines = Made<MachineRecipe>("DelveMachines");
        (recipes.Count + machines.Count).ShouldBeGreaterThanOrEqualTo(20);
        recipes.ShouldAllBe(recipe => catalog.Recipes.Any(known => known.Output == recipe.Output && known.Teacher == recipe.Teacher));
        machines.ShouldAllBe(machine => catalog.Machines.Contains(machine));

        HashSet<string> made = [.. catalog.Recipes.Select(recipe => recipe.Output), .. catalog.Machines.Select(machine => machine.Output)];
        HashSet<string> dropped = [.. catalog.Enemies.Values.SelectMany(enemy => enemy.Drops.Keys)];
        List<string> profitable = [];

        foreach (RecipeInfo recipe in recipes)
        {
            catalog.Items.ShouldContainKey(recipe.Output);
            catalog.Villager(recipe.Teacher!).ShouldNotBeNull(recipe.Output);
            recipe.Home.ShouldBeInRange(1, 3);
            recipe.Ingredients.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), recipe.Output);
            recipe.Ingredients.Keys.Where(item => new[] { "plate_scrap", "razor_wing", "powder_gel", "lichen_silk", "slag_plate", "rime_flake", "gloam_pearl", "tomb_gilt", "bloat_shell", "canopic_clay", "vault_plate", "vault_fuse", "gravel_heart", "tomb_censer", "furnace_core", "tempered_plate", "gilded_bar", "vault_alloy", "lichen_cloth", "slag_ingot", "frost_glass" }.Contains(item)).ShouldAllBe(item => dropped.Contains(item) || made.Contains(item), recipe.Output);
            if (catalog.Items[recipe.Output].Price > recipe.Ingredients.Sum(part => catalog.Items[part.Key].Price * part.Value))
            {
                profitable.Add($"{recipe.Output} {catalog.Items[recipe.Output].Price}>{recipe.Ingredients.Sum(part => catalog.Items[part.Key].Price * part.Value)}");
            }
        }

        profitable.ShouldBeEmpty();

        foreach (string material in new[] { "plate_scrap", "razor_wing", "powder_gel", "lichen_silk", "slag_plate", "rime_flake", "gloam_pearl", "tomb_gilt", "bloat_shell", "canopic_clay", "vault_plate", "vault_fuse" })
        {
            dropped.ShouldContain(material);
            (recipes.Any(recipe => recipe.Ingredients.ContainsKey(material)) || machines.Any(machine => machine.Input == material)).ShouldBeTrue(material);
        }
    }

    /// <summary>A craft of the delves is made at a bench by a player who has been taught it, and a story's teaching stands in for the teacher.</summary>
    [Test]
    public void CraftsAreMadeAtABench()
    {
        Cell here = TestAt.Of("settlement", 14, 34);
        game.Clear(game.Farm, here, 6);
        game.Stand(player, here);
        game.Farm.Objects[game.Farm.Index(new Cell(here.X + 1, here.Y))] = new MapObject { Kind = ObjectKind.Placed, Item = "workbench" };
        game.State.Villagers["bram"].Arrived = true;
        game.State.Villagers["bram"].HomeTier = 3;
        game.World.Lessons["bram"] = 4;

        RecipeInfo recipe = catalog.Recipes.Single(known => known.Output == "tempered_plate");
        foreach ((string item, int count) in recipe.Ingredients)
        {
            player.Inventory.Add(catalog.Items[item], count);
        }

        game.Send(player, CommandKind.Craft, number: 1, text: "tempered_plate");
        player.Inventory.CountOf("tempered_plate").ShouldBe(1);
        recipe.Ingredients.ShouldAllBe(part => player.Inventory.CountOf(part.Key) == 0);

        RecipeInfo vest = catalog.Recipes.Single(known => known.Output == "plated_vest");
        game.State.Villagers["bram"].HomeTier = 0;
        game.World.Lessons.Remove("bram");
        vest.Taught(game.State).ShouldBeFalse();
        game.World.Taught.Add("plated_vest");
        vest.Taught(game.State).ShouldBeTrue();
        vest.KnownBy(game.State).ShouldBeTrue();
    }

    /// <summary>Every new goal's counter is one the game counts, and the gift sent for it is a real item.</summary>
    [Test]
    public void GoalsAreReachableAndGiftsAreReal()
    {
        List<AchievementInfo> goals = [.. Made<AchievementInfo>("StoryGoals"), .. Made<AchievementInfo>("DeepGoals"), .. Made<AchievementInfo>("AlmanacGoals")];
        goals.Count.ShouldBeGreaterThanOrEqualTo(12);
        goals.Select(goal => goal.Id).ShouldBeUnique();
        goals.ShouldAllBe(goal => catalog.Achievements.Any(known => known.Id == goal.Id) && goal.Reward > 0 && goal.Gift != null && catalog.Items.ContainsKey(goal.Gift) && !goal.Description.Contains('\u2014'));
        goals.Select(goal => goal.Gift).ShouldBeUnique();

        string source = string.Concat(Directory.EnumerateFiles(Godot.ProjectSettings.GlobalizePath("res://Source"), "*.cs", SearchOption.AllDirectories).Where(file => !file.Contains("Content", StringComparison.Ordinal)).Select(File.ReadAllText));

        foreach (AchievementInfo goal in goals)
        {
            (source.Contains($"\"{goal.Total}\"", StringComparison.Ordinal) || source.Contains($"\"{goal.Total[..^1]}", StringComparison.Ordinal) || goal.Total.StartsWith("almanac", StringComparison.Ordinal)).ShouldBeTrue(goal.Id);
        }

        HashSet<string> lore = [.. catalog.Chronicle.Select(entry => entry.Id)];
        lore.ExceptWith(catalog.Arcs.Select(arc => $"{arc.Villager}_lore"));
        lore.ExceptWith(catalog.FloorEvents.SelectMany(found => found.Carries?.Split('|') ?? []));
        lore.ExceptWith(catalog.Secrets.Select(secret => "secret_" + secret.Id));
        lore.ExceptWith(catalog.Encounters.Select(found => "enc_" + found.Id));
        lore.ExceptWith(catalog.Episodes.Select(found => "ep_" + found.Id));
        lore.ExceptWith(catalog.Puzzles.Select(found => "puzzle_" + found.Id));
        lore.ExceptWith(catalog.Challenges.Select(found => "chal_" + found.Id));
        lore.ExceptWith(catalog.Fish.Where(fish => fish.Legendary).Select(fish => "legend_" + fish.Id));
        lore.RemoveWhere(id => id.StartsWith("shelf_", StringComparison.Ordinal));
        lore.ShouldBeEmpty("every page can be found");

        HashSet<string> carved = [.. catalog.Inscriptions.Select(inscription => inscription.Id)];
        carved.ExceptWith(catalog.FloorEvents.SelectMany(found => found.Carries?.Split('|') ?? []));
        carved.ExceptWith(catalog.Puzzles.Select(found => "puzzle_" + found.Id));
        carved.ShouldBeEmpty("every carving can be read");
    }

    /// <summary>Doing the Almanac's five kinds of work ten times in each season earns its pages and the whole Almanac, and a goal's gift comes by post.</summary>
    [Test]
    public void TheAlmanacAndGiftsPayOut()
    {
        foreach (string key in (ReadOnlySpan<string>)["harvest", "fish", "forage", "slain", "sold"])
        {
            for (int season = 0; season < 4; season++)
            {
                game.World.Day = 1 + (season * 28);
                game.World.Count(key, 9);
                game.World.Total($"almanac_{key}").ShouldBe(season, key);
                game.World.Count(key);
            }

            game.World.Total($"almanac_{key}").ShouldBe(4, key);
        }

        game.World.Total("almanac").ShouldBe(5);
        game.World.Total("harvest").ShouldBe(40);
        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("almanac_year");
        game.World.Achievements.ShouldContain("almanac_harvest");
        game.World.Letters.ShouldContain(letter => letter.Gift == "aquarium");
        game.World.Letters.ShouldContain(letter => letter.Gift == "flower_basket");
    }

    /// <summary>Walking each hazard under each strength of ward ticks the Ward Walker ladder, a rung at a time.</summary>
    [Test]
    public void WardWalkerClimbsByStrength()
    {
        foreach ((int strength, string[] floors) in (ReadOnlySpan<(int, string[])>)[(1, ["mine20", "mine30", "mine40"]), (2, ["mine21", "mine31", "mine41"]), (3, ["mine22", "mine32", "mine42"])])
        {
            foreach (string floor in floors)
            {
                game.Services.Actions.Map(game.Context, floor);
                game.Stand(player, new Cell(10, 10), floor);
                string hazard = game.Services.Wards.HazardOf(floor);

                for (int span = 0; span < 4; span++)
                {
                    player.Health = player.MaxHealth;
                    player.Fullness = player.MaxFullness;
                    player.Feed(game.Services.Wards.BuffOf(hazard), strength);
                    game.Services.Exposure.Update(game.Context, [player], 60);
                }
            }

            game.World.Total($"walker_{strength}").ShouldBe(3, $"strength {strength}");
        }

        game.Services.Achievements.Check(game.Context);
        game.World.Achievements.ShouldContain("walker_first");
        game.World.Achievements.ShouldContain("walker_second");
        game.World.Achievements.ShouldContain("walker_third");
    }

    /// <summary>Every new item has a name, a price and is not a money loop through its own craft.</summary>
    [Test]
    public void NewItemsAreSane()
    {
        List<ItemInfo> items = Made<ItemInfo>("DelveItems");
        items.Count.ShouldBeGreaterThanOrEqualTo(40);
        items.ShouldAllBe(item => catalog.Items.ContainsKey(item.Id) && item.Name.Length > 2 && item.Price > 0);
        items.Select(item => item.Id).ShouldBeUnique();
    }

    /// <summary>Every new beast, master, item and fixture has its picture on the sheet, and the beasts' two frames are of one size.</summary>
    [Test]
    public void NewThingsAreDrawn()
    {
        foreach (EnemyInfo enemy in Made<EnemyInfo>("EliteBeasts"))
        {
            art.Has($"enemy_{enemy.Id}").ShouldBeTrue(enemy.Id);
            (art.Region($"enemy_{enemy.Id}").Size.X % 2).ShouldBe(0, enemy.Id);
        }

        foreach (ItemInfo item in Made<ItemInfo>("DelveItems"))
        {
            art.Has($"item_{item.Id}").ShouldBeTrue(item.Id);
        }

        foreach (string fixture in catalog.FloorEvents.Select(found => found.Fixture).OfType<string>().Distinct())
        {
            art.Has($"fixture_{fixture}").ShouldBeTrue(fixture);
        }
    }

    private List<T> Made<T>(string method)
        => [.. ((IEnumerable<T>)typeof(Catalog).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(catalog, null)!)];
}
