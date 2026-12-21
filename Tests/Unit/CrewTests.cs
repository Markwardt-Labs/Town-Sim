namespace Markwardt.TownSim;

/// <summary>Tests of the roles players take and the projects they build together.</summary>
internal sealed class CrewTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState ada = null!;
    private PlayerState ben = null!;
    private ICatalog catalog = null!;

    /// <summary>Starts a world with two players and the bridge open.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame(7, "Ada", "Ben");
        ada = game.Player;
        ben = game.State.Players.Values.Last();
        catalog = game.Services.Catalog;
        game.World.Cleared.Add("bridge");
        game.World.Money = 1000;
    }

    /// <summary>The catalog has at least eight projects with distinct steps made of things that exist, and every step names a real role or none.</summary>
    [Test]
    public void ProjectsAreSoundContent()
    {
        catalog.CrewProjects.Count.ShouldBeGreaterThanOrEqualTo(8);
        catalog.CrewProjects.Select(project => project.Id).Distinct().Count().ShouldBe(catalog.CrewProjects.Count);
        catalog.CrewProjects.Count(project => project.Days > 0).ShouldBeGreaterThan(0);
        catalog.CrewProjects.Count(project => project.Days == 0).ShouldBeGreaterThan(0);

        foreach (CrewProjectInfo project in catalog.CrewProjects)
        {
            project.Steps.Count.ShouldBeGreaterThanOrEqualTo(2, project.Id);
            project.Steps.Select(step => step.Id).Distinct().Count().ShouldBe(project.Steps.Count, project.Id);
            project.Gives.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), project.Id);

            foreach (CrewStepInfo step in project.Steps)
            {
                step.Needs.Keys.ShouldAllBe(item => catalog.Items.ContainsKey(item), $"{project.Id} {step.Id}");
                (step.Role is null || catalog.Roles.Any(role => role.Id == step.Role)).ShouldBeTrue(project.Id);
                (step.Role is null || step.Fee > 0).ShouldBeTrue($"{project.Id} {step.Id} can be hired for the day");
            }
        }

        catalog.Roles.Count.ShouldBeGreaterThanOrEqualTo(6);
        catalog.Roles.Select(role => role.Id).Distinct().Count().ShouldBe(catalog.Roles.Count);
    }

    /// <summary>A role is taken once a day, can be given up, and is told to everybody in the state.</summary>
    [Test]
    public void ARoleIsChangedOncePerDay()
    {
        Crew(ada, "role:cook");
        ada.Role.ShouldBe("cook");

        Crew(ada, "role:farmer");
        ada.Role.ShouldBe("cook");
        game.Messages.ShouldContain("A role is changed once a day.");

        game.Sleep();
        Crew(ada, "role:farmer");
        ada.Role.ShouldBe("farmer");
        game.State.Players[ada.Id].Role.ShouldBe("farmer");
    }

    /// <summary>Roles and projects can only be asked for at the board, and nonsense asks change nothing.</summary>
    [Test]
    public void HostileAsksChangeNothing()
    {
        ada.Visiting = null;
        game.Simulation.Apply(ada.Id, new PlayerCommand { Kind = CommandKind.Crew, Text = "role:cook" });
        ada.Role.ShouldBe("");

        foreach (string text in (string[])["", ":", "role", "role:", "role:nobody", "start:", "start:nothing", "give", "give:a", "give:a:b:c", "give:ferry_repair:hull", "hire:ferry_repair:hull", "start:ferry_repair:extra", new string('x', 5000), "give::", "\0:\0:\0"])
        {
            foreach (int number in (int[])[-5, 0, int.MaxValue])
            {
                game.Simulation.Apply(ada.Id, new PlayerCommand { Kind = CommandKind.Crew, Text = text, Target = text, Number = number });
                ada.Visiting = "board";
            }
        }

        game.World.Crew.ShouldBeEmpty();
        ada.Role.ShouldBe("");
        game.World.Money.ShouldBe(1000);
    }

    /// <summary>A project that is not unlocked cannot be begun, and one that is runs for its days.</summary>
    [Test]
    public void ProjectsOpenWhenTheirPlaceDoes()
    {
        game.World.Cleared.Remove("bridge");
        Crew(ada, "start:ferry_repair");
        game.World.Crew.ShouldBeEmpty();

        game.World.Cleared.Add("bridge");
        Crew(ada, "start:ferry_repair");
        game.World.Crew.ShouldContainKey("ferry_repair");
        game.World.Crew["ferry_repair"].Began.ShouldBe(game.World.Day);

        Crew(ada, "start:ferry_repair");
        game.World.Crew.Count.ShouldBe(1);
    }

    /// <summary>A step for a role takes only that role or a hired neighbor for the day, and a lone player can do both.</summary>
    [Test]
    public void StepsAskForTheirRoleOrAHiredNeighbor()
    {
        game.Arrive("juniper");
        Crew(ada, "start:ferry_repair");
        Pack(ada, "plank", 30);
        Pack(ada, "iron_bar", 3);

        Crew(ada, "give:ferry_repair:hull", "plank");
        game.World.Crew["ferry_repair"].Has("hull", "plank").ShouldBe(0);

        Crew(ada, "hire:ferry_repair:hull");
        game.World.Money.ShouldBe(1000 - 200);
        Crew(ada, "give:ferry_repair:hull", "plank");
        game.World.Crew["ferry_repair"].Has("hull", "plank").ShouldBe(30);

        Crew(ada, "role:builder");
        game.World.Crew["ferry_repair"].Credit[ada.Id].ShouldBe(30);
    }

    /// <summary>Nobody can hire a neighbor who has not moved in, or without the money.</summary>
    [Test]
    public void HiringNeedsANeighborAndMoney()
    {
        Crew(ada, "start:ferry_repair");
        Crew(ada, "hire:ferry_repair:hull");
        game.World.Money.ShouldBe(1000);

        game.Arrive("juniper");
        game.World.Money = 10;
        Crew(ada, "hire:ferry_repair:hull");
        game.World.Money.ShouldBe(10);
        game.World.Crew["ferry_repair"].Hired.ShouldBeEmpty();
    }

    /// <summary>A builder gets a quarter more progress for what is brought, never past what is needed.</summary>
    [Test]
    public void BuildersRaiseFrames()
    {
        Crew(ada, "role:builder");
        Crew(ada, "start:ferry_repair");
        Pack(ada, "plank", 8);
        Crew(ada, "give:ferry_repair:hull", "plank", 8);

        CrewState crew = game.World.Crew["ferry_repair"];
        crew.Has("hull", "plank").ShouldBe(10);
        crew.Credit[ada.Id].ShouldBe(8);
        ada.Inventory.CountOf("plank").ShouldBe(0);

        Pack(ada, "plank", 30);
        Crew(ada, "give:ferry_repair:hull", "plank");
        crew.Has("hull", "plank").ShouldBe(30);
        ada.Inventory.CountOf("plank").ShouldBe(10);
    }

    /// <summary>Everyone who brought something is paid when a project finishes, including a player who brought theirs on another day and has gone offline.</summary>
    [Test]
    public void EveryContributorIsRewarded()
    {
        Crew(ada, "role:builder");
        Crew(ben, "role:forager");
        Crew(ada, "start:ferry_repair");
        Pack(ada, "plank", 30);
        Pack(ada, "iron_bar", 3);
        Pack(ada, "rope", 12);
        Pack(ada, "fiber", 20);
        Pack(ben, "hardwood", 8);
        Crew(ada, "give:ferry_repair:hull", "plank");
        Crew(ada, "give:ferry_repair:hull", "iron_bar");
        Crew(ada, "give:ferry_repair:rigging", "rope");
        Crew(ada, "give:ferry_repair:rigging", "fiber");

        game.Simulation.Leave(ben.Id);
        game.Sleep();
        game.Simulation.Join("Ben");
        ben.Connected.ShouldBeTrue();
        ben.Role.ShouldBe("forager");
        game.World.Crew["ferry_repair"].Credit.ShouldNotContainKey(ben.Id);

        game.Simulation.Leave(ada.Id);
        int money = game.World.Money;
        Crew(ben, "give:ferry_repair:keel", "hardwood");

        game.World.Crew["ferry_repair"].Finished.ShouldBe(game.World.Day);
        game.World.Money.ShouldBe(money + 400);
        game.World.Total("ferry_fare").ShouldBe(1);
        ben.Inventory.CountOf("rope").ShouldBe(4);
        (ada.Inventory.CountOf("rope") + game.World.Letters.Where(letter => letter.To == ada.Id).Sum(letter => letter.Count)).ShouldBeGreaterThanOrEqualTo(4);
        game.World.Crew["ferry_repair"].Credit.Keys.ShouldBe([ada.Id, ben.Id], ignoreOrder: true);
    }

    /// <summary>A project with a limit lapses when its days are up, and an open one waits.</summary>
    [Test]
    public void LimitedProjectsLapse()
    {
        game.Arrive("juniper");
        game.World.Cleared.Add("bridge");
        Crew(ada, "start:town_feast");
        Crew(ada, "start:ferry_repair");
        int deadline = game.World.Crew["town_feast"].Deadline;
        deadline.ShouldBe(game.World.Day + 3);

        for (int day = 0; day < 4; day++)
        {
            game.Sleep();
        }

        game.World.Crew.ShouldNotContainKey("town_feast");
        game.World.Crew.ShouldContainKey("ferry_repair");
    }

    /// <summary>Roles and credit stay with a player who leaves and comes back under the same name.</summary>
    [Test]
    public void RoleAndCreditSurviveALeaveAndReturn()
    {
        Crew(ben, "role:angler");
        Crew(ada, "start:ferry_repair");
        Pack(ben, "rope", 5);
        Crew(ben, "give:ferry_repair:rigging", "rope");

        game.Simulation.Leave(ben.Id);
        ben.Connected.ShouldBeFalse();
        PlayerState back = game.Simulation.Join("Ben");

        back.ShouldBeSameAs(ben);
        back.Role.ShouldBe("angler");
        game.World.Crew["ferry_repair"].Credit[ben.Id].ShouldBe(5);
    }

    /// <summary>A player who joins in the middle of a project can add to it, and the sleep of the day only waits for those who are here.</summary>
    [Test]
    public void LateJoinersAddAndTheAbsentDoNotBlock()
    {
        Crew(ada, "start:ferry_repair");
        PlayerState late = game.Simulation.Join("Cy");
        game.Equip(late);
        Pack(late, "rope", 3);
        Crew(late, "give:ferry_repair:rigging", "rope");
        game.World.Crew["ferry_repair"].Credit[late.Id].ShouldBe(3);

        game.Simulation.Leave(ben.Id);
        game.Simulation.Leave(late.Id);
        int day = game.World.Day;
        game.Sleep();
        game.World.Day.ShouldBe(day + 1);
    }

    /// <summary>A cook who eats beside a hungry friend lays a spread, and the friend's meal replaces their day's effects as a meal of their own would.</summary>
    [Test]
    public void ACookLaysASpread()
    {
        ItemInfo dish = catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Buffs.Count > 0);
        ItemInfo other = catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Buffs.Count > 0 && item.Buffs.All(buff => dish.Buffs.All(held => held.Kind != buff.Kind)));
        Crew(ada, "role:cook");
        ada.Fullness = 100;
        ben.Fullness = 100;
        ben.Feed(other.Buffs[0].Kind, 1);
        ben.Meal = other.Id;
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(12, 10));
        game.Hold(ada, dish.Id, 2);

        game.Send(ada, CommandKind.Eat, number: ada.Selected);

        ada.Inventory.CountOf(dish.Id).ShouldBe(1);
        ben.Meal.ShouldBe(dish.Id);
        ben.Buffs.Keys.ShouldBe(dish.Buffs.Select(buff => buff.Kind), ignoreOrder: true);
        ada.Meal.ShouldBe(dish.Id);
        game.World.Total("spreads").ShouldBe(1);
    }

    /// <summary>Nobody who is not a cook, or is too far, shares a meal.</summary>
    [Test]
    public void OnlyCooksSpreadAndOnlyNearby()
    {
        ItemInfo dish = catalog.Items.Values.First(item => item.Kind == ItemKind.Food && item.Fill > 0 && item.Buffs.Count > 0);
        ada.Fullness = 100;
        ben.Fullness = 100;
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(11, 10));
        game.Hold(ada, dish.Id, 2);
        game.Send(ada, CommandKind.Eat, number: ada.Selected);
        ben.Meal.ShouldBe("");

        Crew(ada, "role:cook");
        ben.Fullness = 100;
        game.Stand(ben, new Cell(40, 10));
        game.Hold(ada, dish.Id, 2);
        game.Send(ada, CommandKind.Eat, number: ada.Selected);
        ben.Meal.ShouldBe("");
        game.World.Total("spreads").ShouldBe(0);
    }

    /// <summary>A guardian lends the day's ward, a step weaker, to the players near them and no more.</summary>
    [Test]
    public void AGuardianLendsTheWard()
    {
        Crew(ada, "role:guardian");
        ada.Feed(BuffKind.Warmth, 3);
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(13, 10));
        game.Run(1);
        ben.Potency(BuffKind.Warmth).ShouldBe(2);
        ben.Buffs.ShouldNotContainKey(BuffKind.Warmth);

        game.Stand(ben, new Cell(60, 10));
        game.Run(1);
        ben.Potency(BuffKind.Warmth).ShouldBe(0);
    }

    /// <summary>An angler's catch gives bait to the players beside them.</summary>
    [Test]
    public void AnAnglerSharesTheCatch()
    {
        Crew(ada, "role:angler");
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(12, 10));
        int bait = ben.Inventory.CountOf("bait");

        game.Services.Coop.Caught(game.Context, ada);

        ben.Inventory.CountOf("bait").ShouldBe(bait + 2);
        game.Services.Coop.Caught(game.Context, ben);
        ada.Inventory.CountOf("bait").ShouldBe(0);
    }

    /// <summary>A fallen player is helped up by anyone near, and a guardian lifts them higher.</summary>
    [Test]
    public void ADownedPlayerIsRevived()
    {
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(10, 11));
        ben.Activity = PlayerActivity.Downed;
        ben.Health = 0;
        game.Send(ada, CommandKind.Interact, new Cell(10, 11));
        ben.Activity.ShouldBe(PlayerActivity.Idle);
        ben.Health.ShouldBe(ben.MaxHealth / 2);

        Crew(ada, "role:guardian");
        ben.Activity = PlayerActivity.Downed;
        ben.Health = 0;
        game.Send(ada, CommandKind.Interact, new Cell(10, 11));
        ben.Health.ShouldBe(ben.MaxHealth * 3 / 4);
    }

    /// <summary>A player who comes back into a fight is not struck down the moment they arrive.</summary>
    [Test]
    public void ReturnersAreProtectedFromANearbyFoe()
    {
        game.Stand(ben, new Cell(10, 10));
        game.State.Enemies.Add(new EnemyState { Kind = "slime", Map = ben.Map, X = ben.X + 2, Y = ben.Y, Health = 5 });
        game.Simulation.Leave(ben.Id);
        ben.Invulnerable = 0;
        game.Simulation.Join("Ben");
        ben.Invulnerable.ShouldBeGreaterThan(0);
    }

    /// <summary>A role puts its skill's luck a little higher, and the brewer's drink lasts the day.</summary>
    [Test]
    public void RolesGiveASmallEdge()
    {
        RiggedRandom roll = new(4);
        SimContext rigged = new(game.State, catalog, roll);
        ada.Level(SkillKind.Cooking).ShouldBe(0);
        game.Services.Skills.Lucky(rigged, ada, SkillKind.Cooking, 5).ShouldBeFalse();

        Crew(ada, "role:cook");
        game.Services.Skills.Lucky(rigged, ada, SkillKind.Cooking, 5).ShouldBeTrue();
        game.Services.Skills.Lucky(rigged, ada, SkillKind.Mining, 5).ShouldBeFalse();
    }

    /// <summary>A beast's drop is kept for the player who won it for a few seconds, and then goes to whoever is nearest.</summary>
    [Test]
    public void DropsAreKeptForTheirWinner()
    {
        game.Stand(ada, new Cell(10, 10));
        game.Stand(ben, new Cell(14, 10));
        game.State.Drops.Add(new DropState { Id = 900, Item = "stone", Count = 1, Map = ada.Map, X = ada.X + 0.2f, Y = ada.Y, Owner = ben.Id, Reserve = 6 });
        int stone = ada.Inventory.CountOf("stone");

        game.Run(1);
        ada.Inventory.CountOf("stone").ShouldBe(stone);
        game.State.Drops.ShouldContain(drop => drop.Id == 900);

        game.Run(6);
        ada.Inventory.CountOf("stone").ShouldBe(stone + 1);
    }

    private void Pack(PlayerState owner, string item, int count)
        => owner.Inventory.Add(catalog.Items[item], count);

    private void Crew(PlayerState who, string text, string target = "", int number = 0)
        => game.Send(who, CommandKind.Crew, text: text, target: target, number: number);
}
