namespace Markwardt.TownSim;

/// <summary>Tests of travel between waystones and of crafting several at once.</summary>
internal sealed class WaystoneTests(Node testScene) : TestClass(testScene)
{
    private readonly Cell here = TestAt.Of("settlement", 14, 34);
    private readonly Cell near = TestAt.Of("settlement", 15, 34);
    private readonly Cell far = TestAt.Of("settlement", 25, 34);
    private TestGame game = null!;
    private PlayerState player = null!;

    /// <summary>Stands a player beside the first of two stones.</summary>
    [Setup]
    public void Setup()
    {
        game = new TestGame();
        player = game.Player;
        game.Clear(game.Farm, here, 5);
        game.Clear(game.Farm, far, 3);
        game.Stand(player, here);
        Raise(near);
        Raise(far);
        game.Context.Events.Clear();
    }

    /// <summary>Touching a stone asks where to go, and going sets the player beside the other.</summary>
    [Test]
    public void CarriesFromStoneToStone()
    {
        game.Send(player, CommandKind.Interact, near);
        game.Context.Events.ShouldContain(happened => happened.Kind == SimEventKind.OpenWaystone);

        Go("overworld", far);

        player.X.ShouldBe(far.X + 0.5f);
        player.Y.ShouldBe(far.Y + 1.6f);
    }

    /// <summary>Only a stone leads anywhere, and only from beside another.</summary>
    [Test]
    public void RefusesWhatIsNotAStone()
    {
        Go("overworld", TestAt.Of("settlement", 25, 36));
        Go("nowhere", far);
        Go("overworld", near);
        player.X.ShouldBe(here.X + 0.5f);

        game.Stand(player, new Cell(here.X - 4, here.Y));
        Go("overworld", far);
        player.X.ShouldBe(here.X - 3.5f);
    }

    /// <summary>Nobody is carried off from the middle of a talk.</summary>
    [Test]
    public void NoOneTravelsMidTalk()
    {
        player.Conversation = new Conversation { Villager = "rowan" };

        Go("overworld", far);

        player.X.ShouldBe(here.X + 0.5f);
    }

    /// <summary>A stone hemmed in on every side takes nobody.</summary>
    [Test]
    public void ACrowdedStoneTakesNobody()
    {
        foreach (Cell cell in (Cell[])[new(far.X - 1, far.Y), new(far.X + 1, far.Y), new(far.X, far.Y - 1), new(far.X, far.Y + 1)])
        {
            game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Rock, Item = "rock", Health = 1 };
        }

        Go("overworld", far);

        player.X.ShouldBe(here.X + 0.5f);
        game.Messages.ShouldContain("Something is crowding that stone.");
    }

    /// <summary>Several batches are made at once, as far as the ingredients go.</summary>
    [Test]
    public void CraftsSeveralAtOnce()
    {
        RecipeInfo recipe = game.Services.Catalog.Recipes.First(known => known.Teacher is null && !known.NeedsWorkbench
            && game.Services.Catalog.Items[known.Output].Kind != ItemKind.Food && !known.Output.EndsWith("_bar", StringComparison.Ordinal));

        for (int slot = 0; slot < player.Inventory.Count; slot++)
        {
            player.Inventory[slot] = null;
        }

        foreach ((string item, int count) in recipe.Ingredients)
        {
            player.Inventory.Add(game.Services.Catalog.Items[item], count * 3);
        }

        game.Send(player, CommandKind.Craft, number: 5, text: recipe.Output);

        player.Inventory.CountOf(recipe.Output).ShouldBe(recipe.Count * 3);
        recipe.Ingredients.Keys.ShouldAllBe(item => player.Inventory.CountOf(item) == 0);
    }

    private void Raise(Cell cell)
        => game.Farm.Objects[game.Farm.Index(cell)] = new MapObject { Kind = ObjectKind.Placed, Item = "waystone", Health = 1 };

    private void Go(string map, Cell stone)
        => game.Send(player, CommandKind.Waystone, stone, text: map);
}
