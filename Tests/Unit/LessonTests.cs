namespace Markwardt.TownSim;

/// <summary>Tests of lessons learned by talking to neighbors.</summary>
internal sealed class LessonTests(Node testScene) : TestClass(testScene)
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
