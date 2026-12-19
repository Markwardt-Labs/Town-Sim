namespace Markwardt.TownSim;

/// <summary>Tests of what the islanders teach.</summary>
internal sealed class IslanderRecipeTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
        => game = new TestGame();

    /// <summary>Every islander teaches something from the first, and more as their home is raised.</summary>
    [Test]
    public void EveryIslanderTeachesMoreAsTheirHomeGrows()
    {
        Catalog catalog = (Catalog)game.Services.Catalog;

        foreach (VillagerInfo islander in catalog.Villagers.Where(villager => villager.Island is not null))
        {
            List<RecipeInfo> taught = [.. catalog.Recipes.Where(recipe => recipe.Teacher == islander.Id)];
            taught.Count.ShouldBeGreaterThanOrEqualTo(2, islander.Id);
            taught.ShouldContain(recipe => recipe.Home == 0, islander.Id);
            taught.Select(recipe => recipe.Home).Distinct().Count().ShouldBeGreaterThanOrEqualTo(2, islander.Id);
            islander.Lesson.ShouldNotBeNullOrWhiteSpace(islander.Id);
        }
    }

    /// <summary>A recipe is known only once its teacher lives here and has shown it.</summary>
    [Test]
    public void AnIslandersRecipesAreLearnedOnceTheyLiveHere()
    {
        RecipeInfo recipe = game.Services.Catalog.Recipes.First(found => found.Teacher == "mags" && found.Home == 0);

        recipe.Taught(game.State).ShouldBeFalse();
        game.Arrive("mags");
        game.World.Lessons.Remove("mags");
        recipe.Taught(game.State).ShouldBeTrue();
        recipe.KnownBy(game.State).ShouldBeFalse();
        game.World.Lessons["mags"] = 1;
        recipe.KnownBy(game.State).ShouldBeTrue();
        game.Services.Catalog.Recipes.First(found => found.Teacher == "mags" && found.Home == 3).KnownBy(game.State).ShouldBeFalse();
    }
}
