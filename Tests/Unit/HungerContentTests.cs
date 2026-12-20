namespace Markwardt.TownSim;

/// <summary>Tests of the content written around hunger, meal effects and the wards: what villagers say, ask and write, the dishes, the happenings and the goals.</summary>
internal sealed class HungerContentTests(Node testScene) : TestClass(testScene)
{
    private readonly string[] states = ["hungry", "starving", "bare", "ring", "speed", "might", "angler", "miner", "guard", "vigor", "hearty", "fortune", "warmth", "coolness", "sight"];
    private TestGame game = null!;
    private Catalog catalog = null!;
    private PlayerState player = null!;

    /// <summary>Starts a game with every neighbor in town.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        catalog = game.Services.Catalog;
        player = game.Player;

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            game.Arrive(villager.Id);
        }
    }

    /// <summary>Every neighbor has words for being hungry and starving, for a meal's effects and for being ready or not, in their own voice.</summary>
    [Test]
    public void EveryNeighborHasLinesForHungerAndWards()
    {
        catalog.HungerLines.Select(line => line.State).Distinct().ShouldBeSubsetOf(states);
        catalog.HungerLines.Select(line => line.Text).ShouldBeUnique();

        foreach (VillagerInfo villager in catalog.Villagers)
        {
            List<HungerLine> mine = [.. catalog.HungerLines.Where(line => line.Villager == villager.Id)];
            mine.Count(line => line.State == "hungry").ShouldBeGreaterThanOrEqualTo(2, villager.Id);
            mine.Count(line => line.State == "starving").ShouldBeGreaterThanOrEqualTo(1, villager.Id);
            mine.Count(line => line.State is not ("hungry" or "starving" or "bare" or "ring")).ShouldBeGreaterThanOrEqualTo(2, villager.Id);
            mine.Count(line => line.State is "bare" or "ring").ShouldBeGreaterThanOrEqualTo(1, villager.Id);
            mine.ShouldAllBe(line => line.Text.Length > 20 && !line.Text.Contains('\u2014') && !line.Text.Contains("xxx"), villager.Id);
        }

        catalog.HungerLines.Select(line => line.Villager).Distinct().ShouldBe(catalog.Villagers.Select(villager => villager.Id), ignoreOrder: true);
    }

    /// <summary>A hungry farmer hears the hunger lines, a well fed one does not, and a running effect or a ring brings its own.</summary>
    [Test]
    public void TheirWordsFollowHowTheFarmerStands()
    {
        HashSet<string> Draw(string villager)
            => [.. Enumerable.Range(0, 160).Select(_ => game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = villager, Ticket = 1 }).Line)];

        HashSet<string> Said(string villager, string state)
            => [.. catalog.HungerLines.Where(line => line.Villager == villager && line.State == state).Select(line => line.Text)];

        player.Fullness = player.MaxFullness;
        Draw("juniper").Intersect(Said("juniper", "hungry")).ShouldBeEmpty();

        player.Fullness = player.MaxFullness / 5;
        player.Hunger.ShouldBe(Hunger.Hungry);
        Draw("juniper").Intersect(Said("juniper", "hungry")).ShouldNotBeEmpty();
        Draw("juniper").Intersect(Said("juniper", "starving")).ShouldBeEmpty();

        player.Fullness = 0;
        Draw("juniper").Intersect(Said("juniper", "starving")).ShouldNotBeEmpty();

        player.Fullness = player.MaxFullness;
        Draw("orrin").Intersect(Said("orrin", "bare")).ShouldNotBeEmpty();
        player.Feed(BuffKind.Warmth, 2, 5000, game.State.Minutes);
        Draw("orrin").Intersect(Said("orrin", "warmth")).ShouldNotBeEmpty();
        Draw("orrin").Intersect(Said("orrin", "bare")).ShouldBeEmpty();
        player.Ring = "ember_ring";
        Draw("pyra").Intersect(Said("pyra", "ring")).ShouldNotBeEmpty();
    }

    /// <summary>The new dishes and drinks exist, are taught by neighbors who can teach them, and fill each ward's ladder at all three strengths.</summary>
    [Test]
    public void TheNewDishesFillEachWardsLadder()
    {
        List<RecipeInfo> mine = [.. Recipes("HungerRecipes")];
        mine.Count.ShouldBeGreaterThanOrEqualTo(28);
        mine.Count(recipe => ((IReadOnlySet<string>)catalog.Drinks).Contains(recipe.Output)).ShouldBeGreaterThanOrEqualTo(8);
        mine.Select(recipe => recipe.Output).ShouldBeUnique();

        foreach (RecipeInfo recipe in mine)
        {
            catalog.Items.ShouldContainKey(recipe.Output);
            catalog.Items[recipe.Output].Buffs.ShouldNotBeEmpty(recipe.Output);
            catalog.Villager(recipe.Teacher!).ShouldNotBeNull(recipe.Output);
            recipe.Ingredients.Keys.ShouldAllBe(ingredient => catalog.Items.ContainsKey(ingredient), recipe.Output);
        }

        foreach (BuffKind ward in new[] { BuffKind.Warmth, BuffKind.Coolness, BuffKind.Sight })
        {
            foreach (int potency in new[] { 1, 2, 3 })
            {
                mine.Select(recipe => catalog.Items[recipe.Output]).ShouldContain(item => item.Buffs.Any(buff => buff.Kind == ward && buff.Potency == potency), $"{ward} {potency}");
            }
        }
    }

    /// <summary>Every request names a neighbor, asks for a dish that can be made and answered, and pays a fair sum.</summary>
    [Test]
    public void EveryDishRequestCanBeFilled()
    {
        catalog.DishRequests.Count.ShouldBeGreaterThanOrEqualTo(24);
        catalog.DishRequests.Select(request => request.Id).ShouldBeUnique();

        foreach (DishRequestInfo request in catalog.DishRequests)
        {
            catalog.Villager(request.Villager).ShouldNotBeNull(request.Id);
            request.Ask.Length.ShouldBeGreaterThan(40);
            request.Thanks.Length.ShouldBeGreaterThan(20);
            (request.Ask + request.Thanks).ShouldNotContain("\u2014");
            request.Potency.ShouldBeInRange(1, 3);
            request.Hearts.ShouldBeInRange(0, 10);
            request.Reward.ShouldBeInRange(100, 800);

            List<ItemInfo> dishes = [.. catalog.Items.Values.Where(request.Answers)];
            dishes.ShouldNotBeEmpty(request.Id);
            dishes.ShouldContain(dish => catalog.Recipes.Any(recipe => recipe.Output == dish.Id), request.Id);
        }

        catalog.DishRequests.Select(request => request.Buff).Distinct().Count().ShouldBeGreaterThanOrEqualTo(8);
        new[] { BuffKind.Warmth, BuffKind.Coolness, BuffKind.Sight, BuffKind.Hearty }.ShouldAllBe(kind => catalog.DishRequests.Any(request => request.Buff == kind));
    }

    /// <summary>A friend who hands over a dish that answers a request is paid once, and a dish that falls short is not taken.</summary>
    [Test]
    public void ADishAnswersARequestOnce()
    {
        DishRequestInfo request = catalog.DishRequests.First(known => known.Id == "orrin_warmth");
        game.Services.Errands.Request(catalog, player, "orrin").ShouldBeNull();

        player.Relationship("orrin").Level = 1;
        game.Services.Errands.Request(catalog, player, "orrin").ShouldBe(request);
        game.Services.Scripted.Talk(game.Context, new TalkRequest { Player = player.Id, Villager = "orrin", Said = "Do you need anything?", Ticket = 1 }).Line.ShouldBe(request.Ask);

        game.Hold(player, "bread", 1);
        game.Services.Errands.Grant(game.Context, player, "orrin").ShouldBeFalse();

        int money = game.World.Money;
        game.Hold(player, "pepper_porridge", 2);
        game.Services.Errands.Grant(game.Context, player, "orrin").ShouldBeTrue();
        game.World.Money.ShouldBe(money + request.Reward);
        player.Inventory.CountOf("pepper_porridge").ShouldBe(1);
        player.DishRequests.ShouldContain(request.Id);
        game.World.Total("dish_requests").ShouldBe(1);
        game.Services.Errands.Grant(game.Context, player, "orrin").ShouldBeFalse();
        game.Services.Errands.Request(catalog, player, "orrin")?.Id.ShouldNotBe(request.Id);
    }

    /// <summary>A dish too weak for what was asked is not taken.</summary>
    [Test]
    public void AWeakDishDoesNotAnswer()
    {
        DishRequestInfo request = catalog.DishRequests.First(known => known.Id == "soot_warmth");
        player.Relationship("soot").Level = 3;
        game.Hold(player, "pepper_porridge", 1);
        game.Services.Errands.Grant(game.Context, player, "soot").ShouldBeFalse();

        game.Hold(player, "caldera_feast", 1);
        game.Services.Errands.Grant(game.Context, player, "soot").ShouldBeTrue();
        player.DishRequests.ShouldContain(request.Id);
    }

    /// <summary>The new happenings, rumors, small talk, pages, bottled notes and passing remarks are all there and well formed.</summary>
    [Test]
    public void TheNewStoriesAreAllThere()
    {
        List<HappeningInfo> happenings = Made<HappeningInfo>("HungerHappenings");
        happenings.Count.ShouldBeGreaterThanOrEqualTo(30);
        happenings.ShouldAllBe(happening => catalog.Happenings.Any(known => known.Id == happening.Id));
        happenings.Select(happening => happening.Area).Distinct().Count().ShouldBeGreaterThanOrEqualTo(12);
        happenings.Count(happening => happening.Parcel is not null).ShouldBeGreaterThanOrEqualTo(6);
        happenings.Count(happening => happening.Spawns.Any(spawn => spawn.Items.Any(item => item is "ember_pepper" or "frostberry" or "glowcap" or "carrot" or "mint_herb" or "garlic" or "pine_nut"))).ShouldBeGreaterThanOrEqualTo(6);

        List<RumorInfo> rumors = Made<RumorInfo>("HungerRumors");
        rumors.Count.ShouldBeGreaterThanOrEqualTo(12);
        rumors.ShouldAllBe(rumor => catalog.Rumors.Any(known => known.Id == rumor.Id) && catalog.Villager(rumor.Resident!) != null);
        new[] { "ember ring", "frost ring", "abyss ring" }.ShouldAllBe(mention => rumors.Any(rumor => rumor.Text.Contains(mention, StringComparison.OrdinalIgnoreCase)));

        List<ChatInfo> chats = Made<ChatInfo>("HungerChats");
        chats.Count.ShouldBeGreaterThanOrEqualTo(12);
        chats.ShouldAllBe(chat => catalog.Chats.Contains(chat) && catalog.Villager(chat.Villager) != null);

        Made<string>("HungerPages").ShouldAllBe(page => catalog.Pages.Contains(page));
        Made<BottleInfo>("HungerBottles").ShouldAllBe(note => catalog.Bottles.Contains(note) && (note.Gift == null || catalog.Items.ContainsKey(note.Gift)));
        Made<HeldLine>("HungerHeldLines").ShouldAllBe(line => catalog.HeldLines.Contains(line));
        Made<WeatherLine>("HungerWeatherLines").ShouldAllBe(line => catalog.WeatherLines.Contains(line));
        Made<string>("HungerLanternLines").ShouldAllBe(line => catalog.LanternLines.Contains(line));

        (Made<string>("HungerPages").Count + Made<BottleInfo>("HungerBottles").Count + Made<HeldLine>("HungerHeldLines").Count + Made<WeatherLine>("HungerWeatherLines").Count + Made<string>("HungerLanternLines").Count + chats.Count).ShouldBeGreaterThanOrEqualTo(40);
    }

    /// <summary>The new achievements, honors and missions are tied to counters the game really keeps.</summary>
    [Test]
    public void TheNewGoalsAreCountedByTheGame()
    {
        List<AchievementInfo> goals = Made<AchievementInfo>("HungerAchievements");
        goals.Count.ShouldBeGreaterThanOrEqualTo(12);
        goals.ShouldAllBe(goal => catalog.Achievements.Any(known => known.Id == goal.Id) && goal.Goal > 0 && goal.Reward > 0);
        goals.Select(goal => goal.Id).ShouldBeUnique();

        List<PerkInfo> honors = Made<PerkInfo>("HungerPerks");
        honors.Count.ShouldBe(3);
        honors.ShouldAllBe(honor => goals.Any(goal => goal.Id == honor.Honor) && honor.Level == 10);

        List<MissionInfo> missions = Made<MissionInfo>("HungerMissions");
        missions.Count.ShouldBe(3);
        missions.ShouldAllBe(mission => catalog.Missions.Contains(mission));
        catalog.Missions[^1].Counter.ShouldBe("residents");
    }

    /// <summary>Eating counts what it gave, and a stomach run dry that is filled again is counted too.</summary>
    [Test]
    public void EatingIsCounted()
    {
        player.Fullness = 0;
        game.Services.Eating.Swallow(game.Context, player, catalog.Items["caldera_feast"]);
        game.World.Total("meal_warmth").ShouldBe(1);
        game.World.Total("meal_might").ShouldBe(1);
        game.World.Total("meal_guard").ShouldBe(1);
        game.World.Total("meal_wards").ShouldBe(1);
        game.World.Total("buff_kinds").ShouldBe(3);
        game.World.Total("buffed_meals").ShouldBe(1);
        game.World.Total("triple_meals").ShouldBe(1);
        game.World.Total("starved_fed").ShouldBe(1);

        player.Fullness = 100;
        game.Services.Eating.Swallow(game.Context, player, catalog.Items["caldera_feast"]);
        game.World.Total("buff_kinds").ShouldBe(3);
        game.World.Total("meal_warmth").ShouldBe(2);
        game.World.Total("starved_fed").ShouldBe(1);
    }

    /// <summary>The honors do what they say.</summary>
    [Test]
    public void TheHonorsWorkAsDescribed()
    {
        player.Fullness = 100;
        game.Services.Eating.Swallow(game.Context, player, catalog.Items["cucumber_chill_soup"]);
        player.Buffs[BuffKind.Coolness].Until.ShouldBeLessThan(1500);

        player.Perks.Add("hearthkeeper");
        player.Fullness = 100;
        game.Services.Eating.Swallow(game.Context, player, catalog.Items["cucumber_chill_soup"]);
        player.Buffs[BuffKind.Coolness].Until.ShouldBe(1560);

        player.Fullness = 0;
        float drag = player.Speed(game.State.Minutes);
        player.Perks.Add("leanwalker");
        player.Speed(game.State.Minutes).ShouldBeGreaterThan(drag);

        float strain = game.Services.Wards.Strain(player, "cinder", game.State.Minutes);
        player.Perks.Add("deepwalker");
        game.Services.Wards.Strain(player, "cinder", game.State.Minutes).ShouldBe(strain * 0.75f, 0.001f);
    }

    private List<T> Made<T>(string method)
        => [.. ((IEnumerable<T>)typeof(Catalog).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(catalog, null)!)];

    private IEnumerable<RecipeInfo> Recipes(string method)
        => Made<RecipeInfo>(method);
}
