namespace Markwardt.TownSim;

/// <summary>Tests of the days villagers are ill, the ferry errands that bring souvenirs, the barks of pets, and the hobbies and moods of a day.</summary>
internal sealed class VillagerDaysTests(Node testScene) : TestClass(testScene)
{
    private readonly Catalog catalog = new();

    /// <summary>An ill villager keeps to bed, is set right by the remedy they need and by nothing else, and is up again after three days.</summary>
    [Test]
    public void AnIllVillagerKeepsToBedUntilMended()
    {
        TestGame game = new(7, "Ada");
        PlayerState ada = game.Player;
        game.Arrive("rowan");
        game.World.Day = 40;
        game.World.Totals["sick_rowan"] = 40;
        game.Services.Villagers.Plan(game.Context);

        game.Context.Ill("rowan").ShouldBeTrue();
        game.State.Villagers["rowan"].Schedule.ShouldContain(entry => entry.Id == "sick_bed" && entry.Place == "home");
        game.Context.Holds(ada, game.State.Villagers["rowan"], "sick").ShouldBeTrue();
        game.Context.Voice("rowan", ada, VoiceKind.Greeting).ShouldNotBeNullOrWhiteSpace();

        string remedy = game.Context.Remedy("rowan");
        string wrong = new[] { "mushroom_soup", "mint_tea", "health_potion", "propolis_salve", "honey", "moss_poultice" }.First(item => item != remedy);
        game.Context.Mend(ada, "rowan", wrong).ShouldBeFalse();
        game.Context.Ill("rowan").ShouldBeTrue();
        game.Context.Mend(ada, "rowan", remedy).ShouldBeTrue();
        game.Context.Ill("rowan").ShouldBeFalse();
        game.World.Total("get_wells").ShouldBe(1);
        game.Context.Mend(ada, "rowan", remedy).ShouldBeFalse();

        game.World.Totals["sick_rowan"] = 41;
        game.World.Day = 44;
        game.Services.Villagers.Plan(game.Context);
        game.Context.Ill("rowan").ShouldBeFalse();
    }

    /// <summary>Handing the remedy over as a gift mends an ill villager and uses up the item.</summary>
    [Test]
    public void ARemedyGivenAsAGiftMends()
    {
        TestGame game = new(7, "Ada");
        PlayerState ada = game.Player;
        game.Arrive("rowan");
        game.World.Day = 40;
        game.World.Totals["sick_rowan"] = 40;
        string remedy = game.Context.Remedy("rowan");
        game.Hold(ada, remedy, 1);
        int before = ada.Inventory.CountOf(remedy);
        game.Services.Social.Give(game.Context, ada, "rowan");

        game.Context.Ill("rowan").ShouldBeFalse();
        ada.Inventory.CountOf(remedy).ShouldBe(before - 1);
    }

    /// <summary>A villager who went off on the ferry writes the next day with a souvenir, once.</summary>
    [Test]
    public void AFerryErrandComesBackWithASouvenir()
    {
        TestGame game = new(7, "Ada");
        game.Arrive("rowan");
        game.World.Day = 41;
        game.World.Totals["away_rowan"] = 40;
        game.Services.Villagers.Plan(game.Context);

        Letter letter = game.World.Letters.Last(known => known.From == catalog.Villager("rowan")!.Name);
        catalog.Tales.Souvenirs.Select(souvenir => souvenir.Text).ShouldContain(letter.Text);
        letter.Gift.ShouldNotBeNull();
        catalog.Items.ShouldContainKey(letter.Gift!);
        game.World.Total("souvenirs").ShouldBe(1);
        game.World.Total("away_rowan").ShouldBe(-1);
        game.Services.Villagers.Plan(game.Context);
        game.World.Total("souvenirs").ShouldBe(1);
    }

    /// <summary>Every kind of pet has barks that fit it, and petting goes round them rather than repeating one.</summary>
    [Test]
    public void EveryPetHasBarksOfItsOwn()
    {
        TestGame game = new(7, "Ada");

        foreach (PetInfo info in catalog.Pets)
        {
            catalog.Tales.Barks.Count(bark => bark.Kind == info.Kind).ShouldBeGreaterThanOrEqualTo(8, info.Kind);
            PetState pet = new() { Id = 99, Kind = info.Kind, Name = info.Name, Affection = 120 };
            string? first = game.Context.Bark(game.Player, pet);
            string? second = game.Context.Bark(game.Player, pet);

            first.ShouldNotBeNullOrWhiteSpace(info.Kind);
            first!.ShouldContain(info.Name);
            second.ShouldNotBe(first);
        }

        catalog.Tales.Barks.Select(bark => bark.Text).Distinct().Count().ShouldBe(catalog.Tales.Barks.Count);
        catalog.Tales.Barks.ShouldAllBe(bark => !bark.Text.Contains('\u2014'));
    }

    /// <summary>A pet that is hardly fond of the farmer has only the barks of a stranger.</summary>
    [Test]
    public void AShyPetBarksShyly()
    {
        TestGame game = new(7, "Ada");
        PetState pet = new() { Id = 98, Kind = "dog", Name = "Bracken", Affection = 0 };

        for (int turn = 0; turn < 12; turn++)
        {
            string text = game.Context.Bark(game.Player, pet)!;

            catalog.Tales.Barks.First(bark => bark.Text.Replace("{name}", "Bracken", StringComparison.Ordinal) == text).Affection.ShouldBe(0);
        }
    }

    /// <summary>The hobbies, chores and moods of the day are new activities that the planner can draw on, and the weather ones keep to their weather.</summary>
    [Test]
    public void HobbiesAndMoodsAreOnTheMenu()
    {
        string[] fresh = [.. catalog.Activities.Where(activity => activity.Id.StartsWith("hobby_", StringComparison.Ordinal) || activity.Id.StartsWith("chore_", StringComparison.Ordinal) || activity.Id.StartsWith("mood_", StringComparison.Ordinal)).Select(activity => activity.Id)];

        fresh.Length.ShouldBeGreaterThanOrEqualTo(30);
        catalog.Activities.Count(activity => activity.Id.StartsWith("mood_", StringComparison.Ordinal) && activity.Weathers.Count > 0).ShouldBe(catalog.Activities.Count(activity => activity.Id.StartsWith("mood_", StringComparison.Ordinal)));
        catalog.Activities.Single(activity => activity.Id == "sick_bed").Needs.ShouldNotBeEmpty();
        catalog.Activities.Single(activity => activity.Id == "ferry_away").Needs.ShouldNotBeEmpty();
    }
}
