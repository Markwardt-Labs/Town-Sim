namespace Markwardt.TownSim;

/// <summary>Tests of what neighbors ask before their homes are raised, and of lessons learned by talking.</summary>
internal sealed class VillagerRequestTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    private ISettlement Settlement
        => game.Services.Settlement;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>Every neighbor asks for something that exists at each of the three home levels.</summary>
    [Test]
    public void EveryNeighborAsksForSomethingAtEveryLevel()
    {
        ICatalog catalog = game.Services.Catalog;

        foreach (VillagerInfo info in catalog.Villagers)
        {
            catalog.VillagerRequests.Where(request => request.Villager == info.Id).Select(request => request.Level).Order().ToList().ShouldBe([0, 1, 2], info.Id);
        }

        catalog.VillagerRequests.Where(request => !catalog.Items.ContainsKey(request.Item) || request.Count <= 0).ShouldBeEmpty();
    }

    /// <summary>A request is taken from the pack up to what is asked, and the home plot waits until it is met.</summary>
    [Test]
    public void AHomeIsOfferedOnceTheRequestIsMet()
    {
        game.Arrive("rowan");
        VillagerRequestInfo request = Settlement.RequestOf(game.Context, "rowan")!;
        request.Level.ShouldBe(0);
        Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "upgrade_rowan");

        player.Inventory.Add(game.Services.Catalog.Items[request.Item], request.Count + 3);
        Settlement.Provide(game.Context, player, "rowan", 1);
        game.State.Villagers["rowan"].RequestGiven.ShouldBe(1);
        player.Inventory.CountOf(request.Item).ShouldBe(request.Count + 2);

        Settlement.Provide(game.Context, player, "rowan", 0);
        game.State.Villagers["rowan"].RequestGiven.ShouldBe(request.Count);
        player.Inventory.CountOf(request.Item).ShouldBe(3);
        Settlement.Plots(game.Context).ShouldContain(plot => plot.Id == "upgrade_rowan");

        Settlement.Provide(game.Context, player, "rowan", 0);
        player.Inventory.CountOf(request.Item).ShouldBe(3);
    }

    /// <summary>Raising the home clears what was given, and the next level asks for something else.</summary>
    [Test]
    public void AnUpgradeStartsTheNextRequest()
    {
        game.Arrive("rowan");
        game.Upgrade("rowan");

        VillagerState rowan = game.State.Villagers["rowan"];
        rowan.HomeTier.ShouldBe(1);
        rowan.RequestGiven.ShouldBe(0);
        Settlement.RequestOf(game.Context, "rowan")!.Level.ShouldBe(1);
        Settlement.Plots(game.Context).ShouldNotContain(plot => plot.Id == "upgrade_rowan");
    }

    /// <summary>Nothing is asked of a neighbor who has not moved in, or who has the finest home.</summary>
    [Test]
    public void OnlyResidentsWithRoomToGrowAsk()
    {
        Settlement.RequestOf(game.Context, "rowan").ShouldBeNull();

        game.Arrive("rowan");
        game.State.Villagers["rowan"].HomeTier = 3;
        Settlement.RequestOf(game.Context, "rowan").ShouldBeNull();
    }

    /// <summary>A recipe from a neighbor is unknown until the neighbor is talked to, and a better home means more to learn.</summary>
    [Test]
    public void RecipesAreLearnedByTalking()
    {
        game.Arrive("odile");
        player.Lessons.Clear();
        RecipeInfo first = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 0);
        RecipeInfo later = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 1);

        first.KnownBy(player).ShouldBeFalse();
        Settlement.Teaches(game.Context, player, "odile").ShouldBeTrue();
        Settlement.Learn(game.Context, player, "odile");
        first.KnownBy(player).ShouldBeFalse("a lesson needs a conversation");

        player.Conversation = new Conversation { Villager = "odile", Choices = ["Yes"] };
        Settlement.Learn(game.Context, player, "odile");
        first.KnownBy(player).ShouldBeTrue();
        later.KnownBy(player).ShouldBeFalse();
        player.Conversation.Choices.ShouldBeEmpty();
        player.Conversation.Line.ShouldContain("shows you how to make");
        Settlement.Teaches(game.Context, player, "odile").ShouldBeFalse();

        game.State.Villagers["odile"].HomeTier = 1;
        Settlement.Teaches(game.Context, player, "odile").ShouldBeTrue();
        Settlement.Lessons(game.Context, player, "odile").ShouldContain(later);
        Settlement.Learn(game.Context, player, "odile");
        later.KnownBy(player).ShouldBeTrue();
    }

    /// <summary>What one player learned is not known to another.</summary>
    [Test]
    public void LessonsBelongToEachPlayer()
    {
        game.Arrive("odile");
        PlayerState friend = game.Simulation.Join("Bo");
        friend.Lessons.Clear();
        RecipeInfo first = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 0);

        first.KnownBy(player).ShouldBeTrue();
        first.KnownBy(friend).ShouldBeFalse();
    }

    /// <summary>A dish cannot be made before the neighbor who knows it has shown how.</summary>
    [Test]
    public void CraftingNeedsTheLesson()
    {
        game.Arrive("rowan");
        RecipeInfo chest = game.Services.Catalog.Recipes.First(recipe => recipe.Output == "chest");
        player.Lessons.Clear();
        game.Bench(player);
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 30);

        game.Send(player, CommandKind.Craft, number: 1, text: "chest");
        player.Inventory.CountOf("chest").ShouldBe(0);

        player.Lessons["rowan"] = 1;
        game.Send(player, CommandKind.Craft, number: 1, text: "chest");
        player.Inventory.CountOf("chest").ShouldBe(1);
        chest.Teacher.ShouldBe("rowan");
    }
}
