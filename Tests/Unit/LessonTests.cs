namespace Markwardt.TownSim;

/// <summary>Tests of the events in which neighbors introduce themselves and show how to make things.</summary>
internal sealed class LessonTests(Node testScene) : TestClass(testScene)
{
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Starts a world.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
    }

    /// <summary>A new neighbor introduces themselves on the first talk and shows the first recipes, which then everyone knows.</summary>
    [Test]
    public void TheFirstTalkIsAnIntroductionThatTeachesEveryone()
    {
        Cell cell = Meet("odile");
        game.World.Lessons.Remove("odile");
        PlayerState friend = game.Simulation.Join("Bo");
        game.Stand(friend, new Cell(cell.X + 1, cell.Y));
        RecipeInfo first = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 0);
        RecipeInfo later = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 1);

        first.KnownBy(game.State).ShouldBeFalse();
        game.Send(player, CommandKind.Interact, cell);

        player.Conversation!.Staged.ShouldBeTrue();
        player.Conversation.Line.ShouldContain("Hello, I am Odile");
        friend.Conversation!.Staged.ShouldBeTrue();
        first.KnownBy(game.State).ShouldBeFalse("it is known once the event is over");

        Finish();

        first.KnownBy(game.State).ShouldBeTrue();
        later.KnownBy(game.State).ShouldBeFalse();
        player.Conversation.ShouldBeNull();
        friend.Conversation.ShouldBeNull();
        game.Services.Settlement.Waits(game.Context, "odile").ShouldBeFalse();
    }

    /// <summary>A better home gives a neighbor more to show, in an event of its own, and only once.</summary>
    [Test]
    public void ABetterHomeBringsAnotherLesson()
    {
        Cell cell = Meet("odile");
        RecipeInfo later = game.Services.Catalog.Recipes.First(recipe => recipe.Teacher == "odile" && recipe.Home == 1);

        game.World.Lessons["odile"] = 1;
        game.Services.Settlement.Waits(game.Context, "odile").ShouldBeFalse();
        game.State.Villagers["odile"].HomeTier = 1;
        game.Services.Settlement.Waits(game.Context, "odile").ShouldBeTrue();
        game.Services.Settlement.Lessons(game.Context, "odile").ShouldContain(later);

        game.Send(player, CommandKind.Interact, cell);
        player.Conversation!.Line.ShouldContain("my home is finished");
        Finish();

        later.KnownBy(game.State).ShouldBeTrue();
        game.Services.Settlement.Waits(game.Context, "odile").ShouldBeFalse();
    }

    /// <summary>A dish cannot be made before the neighbor who knows it has shown how.</summary>
    [Test]
    public void CraftingNeedsTheLesson()
    {
        game.Arrive("rowan");
        RecipeInfo chest = game.Services.Catalog.Recipes.First(recipe => recipe.Output == "chest");
        game.World.Lessons.Remove("rowan");
        game.Bench(player);
        player.Inventory.Add(game.Services.Catalog.Items["wood"], 30);

        game.Send(player, CommandKind.Craft, number: 1, text: "chest");
        player.Inventory.CountOf("chest").ShouldBe(0);

        game.World.Lessons["rowan"] = 1;
        game.Send(player, CommandKind.Craft, number: 1, text: "chest");
        player.Inventory.CountOf("chest").ShouldBe(1);
        chest.Teacher.ShouldBe("rowan");
    }

    private Cell Meet(string villager)
    {
        Cell cell = game.Meet(player, villager);
        game.Send(player, CommandKind.EndTalk);
        game.Hold(player, null);
        return cell;
    }

    private void Finish()
    {
        for (int step = 0; step < 20 && player.Conversation is { Staged: true }; step++)
        {
            game.Send(player, CommandKind.Reply, text: "Continue");
        }
    }
}
